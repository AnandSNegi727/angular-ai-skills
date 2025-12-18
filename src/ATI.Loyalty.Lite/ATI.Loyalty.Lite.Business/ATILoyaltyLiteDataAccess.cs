using Ati.Buckets.Models.BO.CardPrint;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.DAL;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Data.TVPs;
using ATI.Loyalty.Common.Enrollment;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Business.Interface;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity.Enum;
using ATI.Loyalty.Lite.ScreenScraper;
using ATI.Loyalty.Models.BO.Balance;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using HALo.SideCar.Business;
using HALo.SideCar.Business.SideCarTableAdapters;
using HALo.SideCar.Business.SpyderService;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Transactions;
using System.Xml;
using System.Xml.Serialization;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using SharedEntity = ATI.Loyalty.Common.Shared.Entity;

namespace ATI.Loyalty.Lite.Business
{

    public class ATILoyaltyLiteDataAccess : IATILoyaltyLiteDataAccess
    {
        /// <summary>
        /// The first element
        /// </summary>
        private const Int32 FirstElement = 0;
        private const int DEFAULT_ALLOCATION_COUNT = 1;

        #region constraint Declaration
        /// <summary>
        /// The asynchronous call count
        /// </summary>
        private static int ASYNC_CALL_COUNT = 8;
        /// <summary>
        /// The bucket type comp
        /// </summary>
        private const int BUCKET_TYPE_COMP = 3;
        /// <summary>
        /// The usp uc pl disccomp balance
        /// </summary>
        private const string USP_UC_PL_DISCCOMP_BALANCE = "dbo.USP_UC_PL_DiscComp_Balance";
        /// <summary>
        /// The player identifier
        /// </summary>
        private const string PLAYER_ID = "@Playerid";
        /// <summary>
        /// The get comp
        /// </summary>
        private const string GET_COMP = "@getComp";
        /// <summary>
        /// The balance
        /// </summary>
        private const string BALANCE = "Balance";
        /// <summary>
        /// The usp uc pl compdetail update
        /// </summary>
        private const string USP_UC_PL_COMPDETAIL_UPDATE = "dbo.usp_UC_PL_CompDetail_Update";
        /// <summary>
        /// The comp detail identifier
        /// </summary>
        private const string Comp_Detail_ID = "@CompDetailID";
        /// <summary>
        /// The comp status
        /// </summary>
        private const string COMP_STATUS = "@CompStatus";
        /// <summary>
        /// The updated by
        /// </summary>
        private const string UPDATED_BY = "@UpdatedBy";
        /// <summary>
        /// The updated date
        /// </summary>
        private const string UPDATED_DATE = "@UpdatedDate";
        /// <summary>
        /// The c
        /// </summary>
        private const string C = "C";
        /// <summary>
        /// The d
        /// </summary>
        private const string D = "D";
        /// <summary>
        /// The side car
        /// </summary>
        private const string SIDE_CAR = "Sidecar";
        /// <summary>
        /// The loyaltylite
        /// </summary>
        private const string LOYALTYLITE = "LoyaltyLite";
        /// <summary>
        /// The event getdetail
        /// </summary>
        private const string EVENT_GETDETAIL = "EVT.USP_UC_PL_Event_GetDetail";
        /// <summary>
        /// The playerid
        /// </summary>
        private const string PLAYERID = "@PlayerId";
        /// <summary>
        /// The flag type name
        /// </summary>
        private const string FLAGTYPENAME = "@FlagTypeName";
        /// <summary>
        /// The eventid
        /// </summary>
        private const string EVENTID = "@EventID";
        /// <summary>
        /// The blockallocationid
        /// </summary>
        private const string BLOCKALLOCATIONID = "@BlockAllocationID";
        /// <summary>
        /// The event identifier
        /// </summary>
        private const string EVENT_ID = "EventID";
        /// <summary>
        /// The name
        /// </summary>
        private const string NAME = "Name";
        /// <summary>
        /// The startdatetime
        /// </summary>
        private const string STARTDATETIME = "StartDateTime";
        /// <summary>
        /// The enddatetime
        /// </summary>
        private const string ENDDATETIME = "EndDateTime";
        /// <summary>
        /// The eventtype
        /// </summary>
        private const string EVENTTYPE = "EventType";
        /// <summary>
        /// The property
        /// </summary>
        private const string PROPERTY = "Property";
        /// <summary>
        /// The code
        /// </summary>
        private const string CODE = "Code";
        /// <summary>
        /// The eventstatus
        /// </summary>
        private const string EVENTSTATUS = "EventStatus";
        /// <summary>
        /// The blockname
        /// </summary>
        private const string BLOCKNAME = "BlockName";
        /// <summary>
        /// The blockcode
        /// </summary>
        private const string BLOCKCODE = "BlockCode";
        /// <summary>
        /// The maxallowedperplayer
        /// </summary>
        private const string MAXALLOWEDPERPLAYER = "MaxAllowedPerPlayer";
        /// <summary>
        /// The allocationcount
        /// </summary>
        private const string ALLOCATIONCOUNT = "AllocationCount";
        /// <summary>
        /// The allocationstatusid
        /// </summary>
        private const string ALLOCATIONSTATUSID = "AllocationStatusID";
        /// <summary>
        /// The allocationstatus
        /// </summary>
        private const string ALLOCATIONSTATUS = "AllocationStatus";
        /// <summary>
        /// The eventscheduleblockid
        /// </summary>
        private const string EVENTSCHEDULEBLOCKID = "EventScheduleBlockID";
        /// <summary>
        /// The geteventschedule
        /// </summary>
        private const string GETEVENTSCHEDULE = "HALoSideCarDataAccess.GetEventSchedule";
        /// <summary>
        /// The blockallocationguest get
        /// </summary>
        private const string BLOCKALLOCATIONGUEST_GET = "EVT.USP_UC_PL_BlockAllocationGuest_Get";
        /// <summary>
        /// The playername
        /// </summary>
        private const string PLAYERNAME = "PlayerName";
        /// <summary>
        /// The uplayerid
        /// </summary>
        private const string UPLAYERID = "UPlayerID";
        /// <summary>
        /// The getguestlist
        /// </summary>
        private const string GETGUESTLIST = "HALoSideCarDataAccess.GetGuestList";
        /// <summary>
        /// The blockallocation update
        /// </summary>
        private const string BLOCKALLOCATION_UPDATE = "EVT.UC_PL_BlockAllocation_Update";
        /// <summary>
        /// The allocationstatusid parameter
        /// </summary>
        private const string ALLOCATIONSTATUSID_PARAM = "@AllocationStatusID";
        /// <summary>
        /// The allocationcount parameter
        /// </summary>
        private const string ALLOCATIONCOUNT_PARAM = "@AllocationCount";
        /// <summary>
        /// The propertyid parameter
        /// </summary>
        private const string PROPERTYID_PARAM = "@PropertyID";
        /// <summary>
        /// The uploadblockallocation
        /// </summary>
        private const string UPLOADBLOCKALLOCATION = "HALoSideCarDataAccess.UpdateBlockAllocation";
        /// <summary>
        /// The blockallocationguest delete
        /// </summary>
        private const string BLOCKALLOCATIONGUEST_DELETE = "EVT.UC_PL_BlockAllocationGuest_Delete";
        /// <summary>
        /// The deleteblockallocationguest
        /// </summary>
        private const string DELETEBLOCKALLOCATIONGUEST = "HALoSideCarDataAccess.DeleteBlockAllocationGuest";
        /// <summary>
        /// The checkplayerdailyprintlimit
        /// </summary>
        private const string CHECKPLAYERDAILYPRINTLIMIT = "USP_UC_PL_CheckPlayerDailyPrintLimit";
        /// <summary>
        /// The s playerid
        /// </summary>
        private const string S_PLAYERID = "PlayerId";
        /// <summary>
        /// The propertyid
        /// </summary>
        private const string PROPERTYID = "PropertyID";
        /// <summary>
        /// The reissue
        /// </summary>
        private const string REISSUE = "ReIssue";
        /// <summary>
        /// The chkdailylimit
        /// </summary>
        private const string CHKDAILYLIMIT = "CheckPlayerDailyPrintLimit";
        /// <summary>
        /// The printcarddal
        /// </summary>
        private const string PRINTCARDDAL = "PrintCardDAL";
        /// <summary>
        /// The checkplayerdailyprintlimit log
        /// </summary>
        private const string CHECKPLAYERDAILYPRINTLIMIT_LOG = "HALoSideCarDataAccess.CheckPlayerDailyPrintLimit";
        /// <summary>
        /// The inserttierpointdetailtheocalc
        /// </summary>
        private const string INSERTTIERPOINTDETAILTHEOCALC = "InsertTierPointDetailsTheoCalc";
        /// <summary>
        /// The usp uc pl player get by key
        /// </summary>
        private const string USP_UC_PL_PLAYER_GET_BY_KEY = "usp_UC_PL_Player_GetByKey";
        /// <summary>
        /// The playerid parameter
        /// </summary>
        private const string PLAYERID_PARAM = "@PlayerID";
        /// <summary>
        /// The gotuniversalplayerid message
        /// </summary>
        private const string GOTUNIVERSALPLAYERID_MESSAGE = "Got UniversalPlayerId: '{0}' from PlayerId: '{1}' with propertyCode: '{2}'";
        /// <summary>
        /// The matching universalplayerid message
        /// </summary>
        private const string MATCHING_UNIVERSALPLAYERID_MESSAGE = "Matching Universal Player ID to Player ID '{0}' index does not exist.";
        /// <summary>
        /// The sidecardataaccess insertpointdetail
        /// </summary>
        private const string SIDECARDATAACCESS_INSERTPOINTDETAIL = "HALoSideCarDataAccess.InsertTierPointDetailsTheoCalc";
        /// <summary>
        /// The usp uc pl tiercreditadjust sidecar
        /// </summary>
        private const string USP_UC_PL_TIERCREDITADJUST_SIDECAR = "USP_UC_PL_TierCreditAdjust_Sidecar";
        /// <summary>
        /// The univplayerid
        /// </summary>
        private const string UNIVPLAYERID = "@UnivPlayerID";
        /// <summary>
        /// The tierpoint parameter
        /// </summary>
        private const string TIERPOINT_PARAM = "@TierPoint";
        /// <summary>
        /// The createdby parameter
        /// </summary>
        private const string CREATEDBY_PARAM = "@CreatedBy";
        /// <summary>
        /// The propertycode parameter
        /// </summary>
        private const string PROPERTYCODE_PARAM = "@PropertyCode";
        /// <summary>
        /// The gamingdate parameter
        /// </summary>
        private const string GAMINGDATE_PARAM = "@GamingDate";
        /// <summary>
        /// The returnvalue parameter
        /// </summary>
        private const string RETURNVALUE_PARAM = "@returnvalue";
        /// <summary>
        /// The calling usp uc pl tiercreditadjust message
        /// </summary>
        private const string CALLING_USP_UC_PL_TIERCREDITADJUST_MESSAGE = "Calling USP_UC_PL_TierCreditAdjust_Sidecar with UnivPlayerId: '{0}', TierPoint: '{1}', CreatedBy: '{2}', UpdatedBy: '{3}', propertyCode '{4}'";
        /// <summary>
        /// The returnvalue
        /// </summary>
        private const string RETURNVALUE = "returnvalue";
        /// <summary>
        /// The call successfull
        /// </summary>
        private const string CALL_SUCCESSFULL = "Call to USP_UC_PL_TierCreditAdjust_Sidecar came back successful.";
        /// <summary>
        /// The proc offer redeem
        /// </summary>
        private const string PROC_OFFER_REDEEM = "OFR.usp_UC_PL_OfferRedeem_Redeem";
        /// <summary>
        /// The playerofferid
        /// </summary>
        private const string PLAYEROFFERID = "@PlayerOfferID";
        /// <summary>
        /// The redemptionamount
        /// </summary>
        private const string REDEMPTIONAMOUNT = "@RedemptionAmount";
        /// <summary>
        /// The outletid
        /// </summary>
        private const string OUTLETID = "@OutletId";
        /// <summary>
        /// The redeemedby
        /// </summary>
        private const string REDEEMEDBY = "@RedeemedBy";
        /// <summary>
        /// The redeempropertyid
        /// </summary>
        private const string REDEEMPROPERTYID = "@RedeemPropertyID";
        /// <summary>
        /// The memo
        /// </summary>
        private const string MEMO = "@Memo";
        /// <summary>
        /// The source
        /// </summary>
        private const string SOURCE = "@source";
        /// <summary>
        /// The sidecar hyphen
        /// </summary>
        private const string SIDECAR_HYPHEN = " - SIDECAR";
        /// <summary>
        /// The source propertyid
        /// </summary>
        private const string SOURCE_PROPERTYID = "@sourcePropertyID";
        /// <summary>
        /// The userid
        /// </summary>
        private const string USERID = "@userId";
        /// <summary>
        /// The authorizer identifier
        /// </summary>
        private const string AUTHORIZER_ID = "@authorizerID";
        /// <summary>
        /// The transactiondate
        /// </summary>
        private const string TRANSACTIONDATE = "@transactionDate";
        /// <summary>
        /// NON_US_CITIZENSHIP
        /// </summary>
        private const string NON_US_CITIZENSHIP = "@IsNonUSCitizen";
        /// <summary>
        /// The isdapoverride
        /// </summary>
        private const string ISDAPOVERRIDE = "@IsDAPOverride";
        /// <summary>
        /// The halosidecardataaccess redeemoffer
        /// </summary>
        private const string HALOSIDECARDATAACCESS_REDEEMOFFER = "HALoSideCarDataAccess.RedeemOffer";
        /// <summary>
        /// The ha lo side car data access get universal da pdetails
        /// </summary>
        private const string HALoSideCarDataAccess_GetUniversalDAPdetails = "HALoSideCarDataAccess.GetUniversalDAPdetails";
        /// <summary>
        /// The overridelog loginresult
        /// </summary>
        private const string OVERRIDELOG_LOGINRESULT = "HALoSideCarDataAccess.USP_UC_L_OverrideLog_LoginResult";
        /// <summary>
        /// The applicationname parameter
        /// </summary>
        private const string APPLICATIONNAME_PARAM = "@applicationName";
        /// <summary>
        /// The result parameter
        /// </summary>
        private const string RESULT_PARAM = "@result";
        /// <summary>
        /// The ipaddress parameter
        /// </summary>
        private const string IPADDRESS_PARAM = "@ipAddress";

        private const string ISLOGOUT_PARAM = "@IsLogoff";
        /// <summary>
        /// The overridelog insert proc
        /// </summary>
        private const string OVERRIDELOG_INSERT_PROC = "dbo.USP_UC_L_OverrideLog_LoginResult";

        /// <summary>
        /// The usp uc aud playeraccesslog
        /// </summary>
        private const string USP_UC_AUD_PLAYERACCESSLOG = "dbo.usp_UC_AUD_PlayerAccessLog_Insert";
        /// <summary>
        /// The logdatetime
        /// </summary>
        private const string LOGDATETIME = "LogDateTime";
        /// <summary>
        /// The universalplayerid
        /// </summary>
        private const string UNIVERSALPLAYERID = "UniversalPlayerID";
        /// <summary>
        /// The account status
        /// </summary>
        private const string ACCOUNT_STATUS = "AccountStatus";
        /// <summary>
        /// The failed attempt flag
        /// </summary>
        private const string FAILED_ATTEMPT_FLAG = "FailedAttemptFlag";
        /// <summary>
        /// The useraccesslog insert
        /// </summary>
        private const string USERACCESSLOG_INSERT = "userAccessLog_Insert";
        /// <summary>
        /// The accesscontrol dal
        /// </summary>
        private const string ACCESSCONTROL_DAL = "AccessControlDAL";
        /// <summary>
        /// The username
        /// </summary>
        private const string USERNAME = "UserName";
        /// <summary>
        /// The comments
        /// </summary>
        private const string COMMENTS = "Comments";
        /// <summary>
        /// The dataaccess insertplayeraccesslog
        /// </summary>
        private const string DATAACCESS_INSERTPLAYERACCESSLOG = "HALoSideCarDataAccess.insertPlayerAccessLog";
        /// <summary>
        /// The loyalylite
        /// </summary>
        private const string LOYALYLITE = "LoyaltyLite";
        /// <summary>
        /// The secondaryuserauthorization
        /// </summary>
        private const string SECONDARYUSERAUTHORIZATION = "SecondaryUserAuthorization";
        #endregion
        /// <summary>
        /// The accounttype
        /// </summary>
        private const string ACCOUNTTYPE = "ACCOUNTTYPE";
        /// <summary>
        /// The external flag l
        /// </summary>
        private const string EXTERNAL_FLAG_L = "L";
        /// <summary>
        /// The external flag c
        /// </summary>
        private const string EXTERNAL_FLAG_C = "C";
        /// <summary>
        /// The format zero n
        /// </summary>
        private const string FORMAT_ZERO_N = "{0:N0}";
        /// <summary>
        /// The format zero c
        /// </summary>
        private const string FORMAT_ZERO_C = "{0:C}";
        /// <summary>
        /// The accelerator flag
        /// </summary>
        private const string ACCELERATOR_FLAG = "ON";
        /// <summary>
        /// The comma with space
        /// </summary>
        private const string COMMA_WITH_SPACE = ", ";
        /// <summary>
        /// The discreet
        /// </summary>
        private const string DISCREET = "Discreet";
        /// <summary>
        /// The get account information
        /// </summary>
        private const string GET_ACCOUNT_INFO = "HALoSideCarDataAccess.getAccountInfo";

        /// <summary>
        /// The parameter adjustment date
        /// </summary>
        private const string PARAM_ADJUSTMENT_DATE = "@AdjustmentDate";
        /// <summary>
        /// The parameter property identifier
        /// </summary>
        private const string PARAM_PROPERTY_ID = "@PropertyID";
        /// <summary>
        /// The expires on
        /// </summary>
        private const string EXPIRES_ON = "ExpiresOn";
        /// <summary>
        /// The expiration not configured
        /// </summary>
        private const string EXPIRATION_NOT_CONFIGURED = "ExpirationNotConfigured";
        /// <summary>
        /// The get default promo expiration date
        /// </summary>
        private const string GET_DEFAULT_PROMO_EXPIRATION_DATE = "HALoSideCarDataAccess.GetDefaultPromoExpirationDate";
        /// <summary>
        /// The loyalty lite
        /// </summary>
        private const string LOYALTY_LITE = "LoyaltyLite";
        /// <summary>
        /// The transaction type identifier retrieved
        /// </summary>
        private const string TRANSACTION_TYPE_ID_RETRIEVED = "Transaction Type ID Retrieved is ";
        /// <summary>
        /// The retrieve bucket value information
        /// </summary>
        private const string ADJUST_BUCKET_VALUE = "AdjustBucketValue";
        /// <summary>
        /// The entered adjust bucketvalue method
        /// </summary>
        private const string ENTERED_ADJUST_BUCKETVALUE_METHOD = "Entered into adjustBucketValue Method";
        /// <summary>
        /// The bucket identifier retrieved
        /// </summary>
        private const string BUCKET_ID_RETRIEVED = "   Bucket ID Retrieved  =";
        /// <summary>
        /// The adjust bucket value
        /// </summary>
        private const string ADJUST_BUCKET_VALUE_METHOD = "HALoSideCarDataAccess.adjustBucketValue";
        /// <summary>
        /// The adjusted status
        /// </summary>
        private const string ADJUSTED_STATUS = " adjusted status:::";

        /// <summary>
        /// The parameter player identifier
        /// </summary>
        private const string PARAM_PLAYER_ID = "@PlayerID";
        /// <summary>
        /// The parameter bucket identifier
        /// </summary>
        private const string PARAM_BUCKET_ID = "@BucketID";
        /// <summary>
        /// The bucket balance
        /// </summary>
        private const string BUCKET_BALANCE = "BucketBalance";
        /// <summary>
        /// The get bucket balance
        /// </summary>
        private const string GET_BUCKET_BALANCE = "HALoSideCarDataAccess.GetBucketBalance";
        /// <summary>
        /// The promo
        /// </summary>
        private const string PROMO = "Promo";
        /// <summary>
        /// The deposit
        /// </summary>
        private const string DEPOSIT = "D";

        /// <summary>
        /// The propertyids parameter
        /// </summary>
        private const string PROPERTYIDS_PARAM = "@PropertyIds";
        /// <summary>
        /// The bucketname
        /// </summary>
        private const string BUCKETNAME = "@BucketName";
        /// <summary>
        /// The cashbackpoints
        /// </summary>
        private const string CASHBACKPOINTS = "CashbackPoints";
        /// <summary>
        /// The comps
        /// </summary>
        private const string COMPS = "Comps";
        /// <summary>
        /// The bucketawardsbalance
        /// </summary>
        private const string BUCKETAWARDSBALANCE = "BucketAwardsBalance";

        /// <summary>
        /// The parameter statuscode
        /// </summary>
        private const string PARAM_STATUSCODE = "@StatusCode";
        /// <summary>
        /// The parameter stopeffective
        /// </summary>
        private const string PARAM_STOPEFFECTIVE = "@stopEffective";
        /// <summary>
        /// The parameter stopactive
        /// </summary>
        private const string PARAM_STOPACTIVE = "@stopActive";
        /// <summary>
        /// The parameter createddate
        /// </summary>
        private const string PARAM_CREATEDDATE = "@CreatedDate";
        /// <summary>
        /// The parameter createdby
        /// </summary>
        private const string PARAM_CREATEDBY = "@CreatedBy";
        /// <summary>
        /// The parameter updateddate
        /// </summary>
        private const string PARAM_UPDATEDDATE = "@UpdatedDate";
        /// <summary>
        /// The parameter updatedby
        /// </summary>
        private const string PARAM_UPDATEDBY = "@UpdatedBy";
        /// <summary>
        /// The outboundadddapmessage
        /// </summary>
        private const string OUTBOUNDADDDAPMESSAGE = "OutboundAddDAPMessage";
        /// <summary>
        /// The outboundremovedapmessage
        /// </summary>
        private const string OUTBOUNDREMOVEDAPMESSAGE = "OutboundRemoveDAPMessage";
        /// <summary>
        /// The proc getotherplayerproperties
        /// </summary>
        private const string PROC_GETOTHERPLAYERPROPERTIES = "usp_UC_GetOther_Player_Properties";
        /// <summary>
        /// The parameter syssupportedname
        /// </summary>
        private const string PARAM_SYSSUPPORTEDNAME = "@SysSupportedName";
        /// <summary>
        /// The getotherplayerproperties
        /// </summary>
        private const string GETOTHERPLAYERPROPERTIES = "GetOtherPlayerProperties";
        /// <summary>
        /// The proc stopremoveatioutbound
        /// </summary>
        private const string PROC_STOPREMOVEATIOUTBOUND = "USP_UC_PL_Stop_Remove_ATI_OutBound";
        /// <summary>
        /// The proc stopremoveballyoutbound
        /// </summary>
        private const string PROC_STOPREMOVEBALLYOUTBOUND = "USP_UC_PL_Stop_Remove_BALLY_OutBound";
        /// <summary>
        /// The proc stopmodifyatioutbound
        /// </summary>
        private const string PROC_STOPMODIFYATIOUTBOUND = "USP_UC_PL_Stop_Modify_ATI_OutBound";
        /// <summary>
        /// The proc stopmodifyballyoutbound
        /// </summary>
        private const string PROC_STOPMODIFYBALLYOUTBOUND = "";

        private const string FLX_UC_PL_RatingOtherGames_getbyId = "FLX.UC_PL_RatingOtherGames_getbyId";
        private const string FLX_UC_PL_RatingHotel_getbyId = "FLX.UC_PL_RatingHotel_getbyId";
        private const string USP_UC_PL_PlayerHostDetail_Primary_Update = "dbo.USP_UC_PL_PlayerHostDetail_Primary_Update";
        private const string USP_PLAYERPINREPEATVALIDATE_SEL = "dbo.usp_PlayerPINRepeatValidate_sel";
        private const string USP_GroupTransactionToVoid_sel = "[Groups].[usp_GroupTransactionToVoid_sel]";
        private const string GroupTransactionIDParan = "@GroupTransactionID";
        private const string EBTransactionIDParam = "@EBTransactionID";

        /// <summary>
        /// The allicationlogger
        /// </summary>
        static LogDAL allicationlogger = new LogDAL();

        private const string RESULT = "RESULT";
        private const string OUTPUT_PARAM = "@Success";

        /// <summary>
        /// The player wallet account procedure
        /// </summary>
        private const string PLAYER_WALLET_ACCOUNT_PROCEDURE = "usp_PlayerWalletFlagValidate_sel";
        /// <summary>
        /// The parameter player wallet
        /// </summary>
        private const string PARAM_PLAYER_WALLET = "WalletFlagValue";

        #region DataAccess

        #region Public Variables
        /// <summary>
        /// Delegate getImg
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// System.Byte[].
        /// </returns>
        public delegate byte[] getImg(string playerId);
        /// <summary>
        /// Delegate getPlayerNameDel
        /// </summary>
        /// <param name="universalplayerid">The universalplayerid.</param>
        /// <returns>
        /// PlayerInf.
        /// </returns>
        public delegate PlayerInf getPlayerNameDel(string universalplayerid);

        /// <summary>
        /// Delegate getPlayerNameDel
        /// </summary>
        /// <param name="universalplayerid">The universalplayerid.</param>
        /// <returns>
        /// PlayerInf.
        /// </returns>
        public delegate PlayerInfo getPlayerInfoDel(string universalplayerid);
        /// <summary>
        /// Delegate getplayerStatusDel
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public delegate long getplayerStatusDel(string playerId);
        /// <summary>
        /// Delegate getPlayerPointsForAcctDel
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ignoreCorporateRewardRestriction">if set to <c>true</c> [ignore corporate restriction].</param>
        /// <returns>
        /// List&lt;PlayerPoints&gt;.
        /// </returns>
        public delegate List<PlayerPoints> getPlayerPointsForAcctDel(String PlayerId, long? propertyId, bool ignoreCorporateRewardRestriction);
        /// <summary>
        /// Delegate getplayerTierInfoDel
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        /// TierInfoPlayer.
        /// </returns>
        public delegate TierInfoPlayer getplayerTierInfoDel(String PlayerId);
        /// <summary>
        /// Delegate getmissinginfoDel
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public delegate string getmissinginfoDel(string PlayerId);
        /// <summary>
        /// Delegate getStatuscodeinfoDel
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public delegate string getStatuscodeinfoDel(string PlayerId);
        /// <summary>
        /// Delegate getLinkPlayerdel
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// List&lt;LinkPlayerinfo&gt;.
        /// </returns>
        public delegate List<LinkPlayerinfo> getLinkPlayerdel(string playerId);
        /// <summary>
        /// Delegate getAchieverDatedel
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// DateTime.
        /// </returns>
        public delegate DateTime getAchieverDatedel(string playerId);
        /// <summary>
        /// Delegate GetTodaysTierPointsDel
        /// </summary>
        /// <param name="universalplayerid">The universalplayerid.</param>
        /// <returns>
        /// System.Decimal.
        /// </returns>
        public delegate decimal GetTodaysTierPointsDel(string universalplayerid);
        /// <summary>
        /// Delegate GetTodaysCompDel
        /// </summary>
        /// <param name="universalplayerid">The universalplayerid.</param>
        /// <returns>
        /// System.Decimal.
        /// </returns>
        public delegate decimal GetTodaysCompDel(string universalplayerid);
        /// <summary>
        /// Delegate IsPlayerInterestDel
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public delegate bool IsPlayerInterestDel(String PlayerId);
        /// <summary>
        /// The completedactioncount
        /// </summary>
        private static int completedactioncount = 0;
        /// <summary>
        /// The asynchronous handler
        /// </summary>
        static EventWaitHandle AsyncHandler = new EventWaitHandle(false, EventResetMode.ManualReset);

        //Authenticate Delegates
        /// <summary>
        /// Delegate getADFuncDel
        /// </summary>
        /// <param name="GroupNames">The group names.</param>
        /// <returns>
        /// List&lt;ADGroupFunctions&gt;.
        /// </returns>
        public delegate List<ADGroupFunctions> getADFuncDel(String GroupNames);
        /// <summary>
        /// Delegate getPropListDel
        /// </summary>
        /// <param name="GroupNames">The group names.</param>
        /// <returns>
        /// List&lt;propertyIdDet&gt;.
        /// </returns>
        public delegate List<propertyIdDet> getPropListDel(string GroupNames);
        /// <summary>
        /// The completed a dactioncount
        /// </summary>
        private static int completedADactioncount = 0;

        #endregion
        /// <summary>
        /// Method to fetch all domains available
        /// </summary>
        /// <returns>
        /// A list of domain details
        /// </returns>
        public List<ATI.Loyalty.Lite.Entity.DomainInfo> getAllDomain()
        {
            List<ATI.Loyalty.Lite.Entity.DomainInfo> objDomaininfo = new List<ATI.Loyalty.Lite.Entity.DomainInfo>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.ADDomains_GetAllTableAdapter objAdptr = new HALo.SideCar.Business.SideCarTableAdapters.ADDomains_GetAllTableAdapter();
                SideCar.ADDomains_GetAllDataTable objADTble = new SideCar.ADDomains_GetAllDataTable();
                objAdptr.Fill(objADTble);

                foreach (var item in objADTble)
                {
                    ATI.Loyalty.Lite.Entity.DomainInfo objInfo = new ATI.Loyalty.Lite.Entity.DomainInfo();
                    objInfo.DomainId = item.ADDomainID;
                    objInfo.DomainName = item["ADDomainName"] == DBNull.Value ? "" : item.ADDomainName;
                    objDomaininfo.Add(objInfo);

                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objDomaininfo;

        }

        /// <summary>
        /// Method to list all the properties
        /// </summary>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.PropertyInfo&gt;.
        /// </returns>
        public static List<ATI.Loyalty.Lite.Entity.PropertyInfo> GetPropertyListActive()
        {
            List<ATI.Loyalty.Lite.Entity.PropertyInfo> objPorperty = new List<ATI.Loyalty.Lite.Entity.PropertyInfo>();
            try
            {

                HALo.SideCar.Business.SideCarTableAdapters.PropertyList_GetActiveTableAdapter objPropAdr = new HALo.SideCar.Business.SideCarTableAdapters.PropertyList_GetActiveTableAdapter();
                SideCar.PropertyList_GetActiveDataTable objPropertTbl = new SideCar.PropertyList_GetActiveDataTable();
                objPropAdr.Fill(objPropertTbl);

                foreach (var items in objPropertTbl)
                {
                    ATI.Loyalty.Lite.Entity.PropertyInfo objprop = new ATI.Loyalty.Lite.Entity.PropertyInfo();
                    objprop.Active = items.Active;
                    objprop.CalcComps = items.CalcComps;
                    objprop.CalcPoints = items.CalcPoints;

                    objprop.CalcTierPoints = items.CalcTierPoints;
                    objprop.CorpProp = items.CorpProp;
                    objprop.CorpPropMsg = items["CorpPropMsg"] == DBNull.Value ? string.Empty : items.CorpPropMsg;
                    objprop.PropertyId = items.PropertyID;
                    objprop.IncludeFreePlay = items.IncludeFreePlay;
                    objprop.PropertyDesc = items.PropertyDesc;
                    objprop.PropertyName = items.PropertyName;
                    objprop.Region = items.Region;
                    objprop.TimeZone = items.TimeZone;
                    objPorperty.Add(objprop);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objPorperty;
        }

        /// <summary>
        /// Gets the override types.
        /// </summary>
        /// <returns>
        /// List&lt;OverrideTypeInfo&gt;.
        /// </returns>
        public static List<OverrideTypeInfo> GetOverrideTypes()
        {
            List<OverrideTypeInfo> overrideTypeList = new List<OverrideTypeInfo>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_X_OverrideType_Get");

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new OverrideTypeInfo();

                        data.OverrideTypeId = DataParser.GetSafeLong(reader, "OverrideTypeId", 0);
                        data.OverrideType = DataParser.GetSafeString(reader, "OverrideType", string.Empty);
                        data.OverrideTypeDesc = DataParser.GetSafeString(reader, "OverrideTypeDesc", string.Empty);
                        data.UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty);
                        data.RequirePassword = DataParser.GetSafeBool(reader, "RequirePassword", false);
                        data.RequireComment = DataParser.GetSafeBool(reader, "RequireComment", false);
                        data.RequireReason = DataParser.GetSafeBool(reader, "RequireReason", false);
                        data.ShowPassword = DataParser.GetSafeBool(reader, "ShowPassword", false);
                        data.ShowComment = DataParser.GetSafeBool(reader, "ShowComment", false);
                        data.ShowReason = DataParser.GetSafeBool(reader, "ShowReason", false);
                        data.IsVisibleSecondaryUserAuthorization = DataParser.GetSafeBool(reader, "IsVisibleSecondaryUserAuthorization", false);
                        data.IsActiveSecondaryUserAuthorization = DataParser.GetSafeBool(reader, "IsActiveSecondaryUserAuthorization", false);
                        overrideTypeList.Add(data);
                    }
                    reader.Close();
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return overrideTypeList;
        }

        /// <summary>
        /// Ads the group maximum tier adjustment available tiers.
        /// </summary>
        /// <param name="adGroupIDs">The ad group i ds.</param>
        /// <returns>
        /// List&lt;TierInfo&gt;.
        /// </returns>
        public static List<TierInfo> ADGroupMaxTierAdjustmentAvailableTiers(string adGroupIDs)
        {
            List<TierInfo> retList = new List<TierInfo>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_ADGroupMaxTierAdjustment_GetAvailableTiers");

            try
            {
                db.AddInParameter(dbCommand, "@ADGroupIDs", DbType.String, adGroupIDs);

                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        TierInfo item = new TierInfo();

                        item.TierId = DataParser.GetSafeLong(reader, "TierID", 0);
                        item.TierName = DataParser.GetSafeString(reader, "TierName", string.Empty);
                        item.SortOrder = DataParser.GetSafeInt(reader, "SortOrder", 1);

                        retList.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return retList;
        }

        /// <summary>
        /// Method to get the Tier Info
        /// </summary>
        /// <param name="objTier">The object tier.</param>
        /// <returns>
        /// List&lt;TierInfo&gt;.
        /// </returns>
        public static List<TierInfo> GetTierInfo(TierInfo objTier)
        {
            List<TierInfo> objTierlist = new List<TierInfo>();
            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.Tier_GetTableAdapter objtierAdr = new HALo.SideCar.Business.SideCarTableAdapters.Tier_GetTableAdapter();
                SideCar.Tier_GetDataTable objTierTbl = new SideCar.Tier_GetDataTable();
                objtierAdr.Fill(objTierTbl, objTier.TierId, objTier.TierName, objTier.TierThreshold, objTier.AutoPromote, objTier.AutoDemote, objTier.InvitationOnly, objTier.Visible, objTier.Active, objTier.SortOrder, objTier.CreatedDate, objTier.CreatedBy, objTier.UpdatedDate, objTier.UpdatedBy);
                foreach (var item in objTierTbl)
                {
                    TierInfo objTie = new TierInfo();
                    objTie.Active = item.Active;
                    objTie.AutoDemote = item.AutoDemote;
                    objTie.AutoPromote = item.AutoPromote;
                    objTie.CreatedBy = item.CreatedBy;
                    if (!item.IsCreatedDateNull())
                        objTie.CreatedDate = item.CreatedDate;
                    objTie.InvitationOnly = item.InvitationOnly;
                    objTie.SortOrder = item.SortOrder;
                    objTie.TierId = item.TierID;
                    objTie.TierName = item.TierName;
                    objTie.TierThreshold = item.TierThreshold;
                    objTie.UpdatedBy = item.UpdatedBy;
                    if (!item.IsUpdatedDateNull())
                        objTie.UpdatedDate = item.UpdatedDate;
                    objTierlist.Add(objTie);

                }


            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objTierlist;

        }
        /// <summary>
        /// Method to get the Search results
        /// </summary>
        /// <param name="objInfo">The object information.</param>
        /// <returns>
        /// List&lt;PlayerSearch&gt;.
        /// </returns>
        public static List<PlayerSearch> SearchplayerInfo(PlayerInfo objInfo)
        {
            List<PlayerSearch> objPl = new List<PlayerSearch>();

            try
            {
                //Check the BirthDate is Min
                if (objInfo.DateOfBirth == DateTime.MinValue)
                {
                    objInfo.DateOfBirth = null;
                }
                if (objInfo.CurrentDate.DateTime == DateTime.MinValue)
                {
                    objInfo.CurrentDate = DateTimeOffset.Now;
                }

                DataSet ds = new DataSet();
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_PlayersSearch_sel");

                if (objInfo.UniversalPlayerId != "")
                    db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, objInfo.UniversalPlayerId);
                if (objInfo.FirstName != "")
                    db.AddInParameter(dbCommand, "@Name", DbType.String, objInfo.FirstName);
                if (objInfo.City != "")
                    db.AddInParameter(dbCommand, "@City", DbType.String, objInfo.City);
                if (objInfo.State != "")
                    db.AddInParameter(dbCommand, "@State", DbType.String, objInfo.State);
                if (objInfo.DateOfBirth != DateTime.MinValue)
                    db.AddInParameter(dbCommand, "@DateofBirth", DbType.DateTime, objInfo.DateOfBirth);
                if (objInfo.PropertyId != 0)
                    db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, objInfo.PropertyId);
                if (objInfo.EmailAddress != "")
                    db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, objInfo.EmailAddress);
                if (objInfo.PhoneNumber != "")
                    db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, objInfo.PhoneNumber);
                if (objInfo.InHouse != "-1")
                    db.AddInParameter(dbCommand, "@IsInHousePlayer", DbType.String, objInfo.InHouse);

                if (objInfo.RecordCount != 0)
                    db.AddInParameter(dbCommand, "@recordCount", DbType.Int32, objInfo.RecordCount);
                else
                    db.AddInParameter(dbCommand, "@recordCount", DbType.Int32, null);

                db.AddInParameter(dbCommand, "@TierId", DbType.Int64, objInfo.TierId);
                db.AddInParameter(dbCommand, "@IsArchived", DbType.String, objInfo.IncludeArchived);
                db.AddInParameter(dbCommand, "@Date", DbType.DateTime, objInfo.CurrentDate.DateTime);

                ds = db.ExecuteDataSet(dbCommand);
                foreach (DataRow item in ds.Tables[0].Rows)
                {
                    PlayerSearch objPlSearch = new PlayerSearch();
                    objPlSearch.UniversalPlayerId = (item["UniversalPlayerID"] is System.DBNull) ? String.Empty : item["UniversalPlayerID"].ToString();
                    objPlSearch.PlayerId = (item["PlayerId"] is System.DBNull) ? String.Empty : item["PlayerId"].ToString();
                    objPlSearch.HasDAPPlan = (item["HasDAPPlan"] is System.DBNull) ? false : Convert.ToBoolean(item["HasDAPPlan"]);
                    objPlSearch.LastName = (item["Lastname"] is System.DBNull) ? String.Empty : item["Lastname"].ToString();
                    objPlSearch.FirstName = (item["FirstName"] is System.DBNull) ? String.Empty : item["FirstName"].ToString();
                    objPlSearch.State = (item["State"] is System.DBNull) ? String.Empty : item["State"].ToString();
                    objPlSearch.DateOfBirth = (item["Birthday"] is System.DBNull) ? DateTime.MinValue : Convert.ToDateTime(item["Birthday"].ToString());
                    objPlSearch.MiddleName = (item["MiddleName"] is System.DBNull) ? String.Empty : item["MiddleName"].ToString();
                    objPlSearch.City = (item["City"] is System.DBNull) ? String.Empty : item["City"].ToString();
                    objPlSearch.StateCode = (item["StateCode"] is System.DBNull) ? String.Empty : item["StateCode"].ToString();
                    objPlSearch.PropertyName = (item["PropertyName"] is System.DBNull) ? String.Empty : item["PropertyName"].ToString();
                    objPlSearch.TierName = (item["TierName"] is System.DBNull) ? String.Empty : item["TierName"].ToString();
                    objPlSearch.IsPlayerMerged = (item["ISPlayerMerged"] is System.DBNull) ? false : Convert.ToBoolean(item["ISPlayerMerged"]);
                    objPlSearch.DiscreetMember = (item["Discreet"] is System.DBNull) ? false : Convert.ToBoolean(item["Discreet"]);
                    objPlSearch.HasCredit = (item["Credit"] is System.DBNull) ? false : Convert.ToBoolean(item["Credit"]);
                    objPlSearch.MemberSince = (item["MemberSince"] is System.DBNull) ? DateTime.MinValue : Convert.ToDateTime(item["MemberSince"].ToString());
                    objPlSearch.HasPropertyDAPPlan = (item["IsPropertyDap"] is System.DBNull) ? false : Convert.ToBoolean(item["IsPropertyDap"]);
                    objPlSearch.IsInHouse = (item["IsInHousePlayer"] is System.DBNull) ? String.Empty : item["IsInHousePlayer"].ToString();
                    objPlSearch.Archived = (item["Archived"] is System.DBNull) ? false : item["Archived"].ToString().Equals("1");
                    objPl.Add(objPlSearch);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objPl;
        }

        /// <summary>
        /// Method to get the Search results
        /// </summary>
        /// <param name="objInfo">The object information.</param>
        /// <returns>
        /// List&lt;PlayerSearch&gt;.
        /// </returns>
        public static PlayerInf GetPlayerNameInfo(string universalplayerid)
        {
            PlayerInf objInf = new PlayerInf();

            try
            {

                getPlayerNameDel obnm = new getPlayerNameDel(getPlayerName);
                IAsyncResult tagNm = obnm.BeginInvoke(universalplayerid, new AsyncCallback(NameCompleted), null);
                objInf = obnm.EndInvoke(tagNm);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objInf;
        }

        #region Authentication

        /// <summary>
        /// Users the authentication.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <param name="domainName">Name of the domain.</param>
        /// <param name="objprops">The objprops.</param>
        /// <param name="objFunctions">The object functions.</param>
        /// <param name="adGroups">The ad groups.</param>
        /// <param name="PWDExpInDays">The password exp in days.</param>
        /// <param name="isRestrictTransaction">if set to <c>true</c> [is restrict transaction].</param>
        /// <param name="clientIpAddress">The client ip address.</param>
        /// <returns></returns>
        public static bool userAuthentication(string userName, string password, string domainName, out List<propertyIdDet> objprops, out List<ADGroupFunctions> objFunctions, out List<string> adGroups, out long PWDExpInDays, out bool isRestrictTransaction, string clientIpAddress)
        {
            bool auth = false;
            objprops = null;
            objFunctions = null;
            adGroups = null;
            isRestrictTransaction = false;
            PWDExpInDays = 0;
            EventLogInfo objevent = new EventLogInfo();
            objevent.MethodName = "userAuthentication";
            objevent.Message = "Initiating the authentication";
            logEvent(objevent);
            List<ADGroupFunctions> ListFunctions = new List<ADGroupFunctions>();
            try
            {

                ADConfigSettingsInfo objConfigDetails = new ADConfigSettingsInfo();
                objConfigDetails = getADSettingsDetails(domainName);
                objevent.Message = "Initiating the authentication with Domain :" + domainName + " - LDAP Path :" + objConfigDetails.LDAPPaths + " - Group Filter :" + objConfigDetails.ADGroupFilter;
                logEvent(objevent);

                List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = new List<ActiveDirectoryGroupInfo>();
                lstActiveDirGrpInfo = getADUserGroup(objConfigDetails, userName, password);
                if (lstActiveDirGrpInfo == null)
                {
                    objevent.Message = "Authentication failed for username :" + userName;
                    logEvent(objevent);
                    auth = false;
                }
                else
                {

                    logEvent(objevent);
                    if (lstActiveDirGrpInfo != null)
                    {
                        if (lstActiveDirGrpInfo.Count != 0)
                        {
                            adGroups = lstActiveDirGrpInfo.Select(x => x.GroupName).ToList();
                            PWDExpInDays = lstActiveDirGrpInfo[0].PWDExpInDays;
                            List<propertyIdDet> propList = new List<propertyIdDet>();
                            string grouplist = string.Empty;
                            foreach (var itm in lstActiveDirGrpInfo)
                            {
                                grouplist += itm.GroupName + ",";
                            }
                            objevent.Message = "AD Groups Retrieved for User: " + grouplist;
                            logEvent(objevent);
                            if (grouplist != null)
                            {
                                ///Removing the last comma in a list
                                string StrgroupList = grouplist.Substring(0, grouplist.Length - 1);

                                #region PropertyID
                                // step 1: Get Default (of UserAdgroup) and all properties.
                                propList = getPropertyList(StrgroupList);
                                objevent.Message = "Count of properties assigned for user groups: " + propList.Count.ToString();
                                logEvent(objevent);

                                // Step 2: Get final Default property on the basis of Network Subnet Configuration. Also get if RestrictTransaction need to be used for the finalised default property.
                                propertyIdDet defaultOfUserGroup = propList.FirstOrDefault<propertyIdDet>(x => x.DefaultFlag);
                                IConfigurationBLL configuration = new ConfigurationBLL();
                                NetworkSubnetBLL networkSubnetObj = new NetworkSubnetBLL(configuration);
                                long finalPropertyId = networkSubnetObj.ValidateDefaultProperty(defaultOfUserGroup.PropertyID, out isRestrictTransaction, clientIpAddress);
                                propList.ForEach(x => x.DefaultFlag = false);
                                propList.FirstOrDefault(x => x.PropertyID == finalPropertyId).DefaultFlag = true;
                                objevent.Message = "Finalized Property for this login (on the basis of Network Subnet Configuration) is " + propList.FirstOrDefault(x => x.DefaultFlag).PropertyName;
                                logEvent(objevent);
                                #endregion

                                // Setp 3: Based on isRestrictTransaction flag, pull permissions accordingly.
                                #region ADFunctions
                                getADFuncDel objtier = isRestrictTransaction ? new getADFuncDel(getADFunctionsRestricted) : new getADFuncDel(getADFunctions);
                                objFunctions = objtier(StrgroupList);
                                objevent.Message = "Count of functions assigned for user groups: " + objFunctions.Count.ToString();
                                logEvent(objevent);
                                #endregion
                            }

                            objprops = propList;

                            //CODE TO GET THE DEFAULT PROPERTY ID

                            if (objprops.Exists(p => p.DefaultFlag))
                            {
                                var prop = objprops.First(p => p.DefaultFlag);
                                objevent.Message = "Default Property: " + prop.PropertyID.ToString() + " - Property Name: " + prop.PropertyName;
                                logEvent(objevent);
                            }

                            else
                            {
                                objevent.Message = "Default Property: Null";
                                logEvent(objevent);
                            }

                            auth = true;
                        }
                        else
                        {
                            objevent.Message = DateTime.Now.ToString() + "    Authentication failed for username :" + userName;
                            logEvent(objevent);
                            auth = false;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }


            if (auth == true)
            {
                objevent.Message = DateTime.Now.ToString() + "    Authentication Successfull for username :" + userName;
                logEvent(objevent);

                ATILoyaltyLiteDataAccess.AddUpdateUserLogin(domainName, userName);

            }
            return auth;
        }

        /// <summary>
        /// Method to get the AD Functions
        /// </summary>
        /// <param name="GroupNames">The group names.</param>
        /// <returns>
        /// List&lt;ADGroupFunctions&gt;.
        /// </returns>
        private static List<ADGroupFunctions> getADFunctions(String GroupNames)
        {
            List<ADGroupFunctions> ListFunctions = new List<ADGroupFunctions>();
            EventLogInfo objevent = new EventLogInfo();
            objevent.MethodName = "getADFunctions";
            objevent.Message = DateTime.Now.ToString() + "      Group Names :::::::::::::::::" + GroupNames;
            logEvent(objevent);


            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.ADGroupFunctions_GetAllTableAdapter objFadptr = new HALo.SideCar.Business.SideCarTableAdapters.ADGroupFunctions_GetAllTableAdapter();
                SideCar.ADGroupFunctions_GetAllDataTable objFTbl = new SideCar.ADGroupFunctions_GetAllDataTable();
                objFadptr.Fill(objFTbl, GroupNames);
                foreach (var ft in objFTbl)
                {
                    ADGroupFunctions objFn = new ADGroupFunctions();
                    objFn.ADFunctionID = ft["FunctionId"] == DBNull.Value ? 0 : ft.FunctionId;
                    objFn.ADGroupFunctionDesc = ft["FunctionName"] == DBNull.Value ? "" : ft.FunctionName;
                    objFn.ADGroupID = ft["ADGroupID"] == DBNull.Value ? 0 : ft.ADGroupID;
                    ListFunctions.Add(objFn);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }
            return ListFunctions;
        }

        /// <summary>
        /// Method to get the AD Functions
        /// </summary>
        /// <param name="GroupNames">The group names.</param>
        /// <returns>
        /// List&lt;ADGroupFunctions&gt;.
        /// </returns>
        private static List<ADGroupFunctions> getADFunctionsRestricted(String GroupNames)
        {
            List<ADGroupFunctions> ListFunctions = new List<ADGroupFunctions>();
            EventLogInfo objevent = new EventLogInfo();
            objevent.MethodName = "getADFunctions";
            objevent.Message = DateTime.Now.ToString() + "      Group Names :::::::::::::::::" + GroupNames;
            logEvent(objevent);


            try
            {

                HALo.SideCar.Business.SideCarTableAdapters.USP_UC_X_FunctionGroups_RestrcitedlstTableAdapter objFadptr = new HALo.SideCar.Business.SideCarTableAdapters.USP_UC_X_FunctionGroups_RestrcitedlstTableAdapter();
                SideCar.USP_UC_X_FunctionGroups_RestrcitedlstDataTable objFTbl = new SideCar.USP_UC_X_FunctionGroups_RestrcitedlstDataTable();
                objFadptr.Fill(objFTbl, GroupNames, string.Empty);
                foreach (var ft in objFTbl)
                {
                    ADGroupFunctions objFn = new ADGroupFunctions();
                    objFn.ADFunctionID = ft["FunctionId"] == DBNull.Value ? 0 : ft.FunctionId;
                    objFn.ADGroupFunctionDesc = ft["FunctionName"] == DBNull.Value ? "" : ft.FunctionName;
                    objFn.ADGroupID = ft["ADGroupID"] == DBNull.Value ? 0 : ft.ADGroupID;
                    ListFunctions.Add(objFn);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }
            return ListFunctions;
        }
        /// <summary>
        /// Method to return the property List
        /// </summary>
        /// <param name="GroupNames">The group names.</param>
        /// <returns>
        /// List&lt;propertyIdDet&gt;.
        /// </returns>
        private static List<propertyIdDet> getPropertyList(string GroupNames)
        {

            List<propertyIdDet> propList = new List<propertyIdDet>();


            EventLogInfo objevent = new EventLogInfo();
            objevent.MethodName = "getPropertyList";
            objevent.Message = DateTime.Now.ToString() + "   getPropertyList  Function    Group Names :::::::::::::::::" + GroupNames;
            logEvent(objevent);
            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_ADGroupPropXref_GetTableAdapter objadptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_ADGroupPropXref_GetTableAdapter();
                SideCar.usp_UC_X_ADGroupPropXref_GetDataTable objPropTbl = new SideCar.usp_UC_X_ADGroupPropXref_GetDataTable();
                objadptr.Fill(objPropTbl, null, GroupNames);

                foreach (var itms in objPropTbl)
                {
                    propertyIdDet objpr = new propertyIdDet();
                    objpr.PropertyName = itms["PropertyName"] == DBNull.Value ? "" : itms.PropertyName;
                    objpr.PBTPromoMethod = itms["PBTPromoMethod"] == DBNull.Value ? "" : itms.PBTPromoMethod;
                    objpr.PropertyID = itms["PropertyID"] == DBNull.Value ? 0 : itms.PropertyID;
                    objpr.DefaultFlag = itms["defaultFlag"] == DBNull.Value ? false : itms.defaultFlag;
                    propList.Add(objpr);

                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return propList;
        }

        /// <summary>
        /// Changes the password.
        /// </summary>
        /// <param name="_Username">The username.</param>
        /// <param name="_OldPassword">The old password.</param>
        /// <param name="_NewPassword">The new password.</param>
        /// <param name="_configdetailcode">The configdetailcode.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public string ChangePassword(string _Username, string _OldPassword, string _NewPassword, string _configdetailcode)
        {
            string msg = string.Empty;
            bool PasswordChanged = false;
            try
            {
                //_configdetailcode is used for getting list based on configdetailcode
                ADSHelper objADSHelper = CreateADSHelper(getADSettingsDetails(_configdetailcode));
                PasswordChanged = objADSHelper.ChangePassword(_Username, _OldPassword, _NewPassword);
                if (PasswordChanged)
                    msg = "Success";
                else
                    msg = "Logon Failure:  Unknown User ID or Bad Password.";
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
                if (ex.InnerException != null)
                    msg = ex.InnerException.ToString();
                else
                    msg = ex.ToString();
            }
            return msg;
        }

        /// <summary>
        /// Ads the completed.
        /// </summary>
        /// <param name="result">The result.</param>
        public static void ADCompleted(IAsyncResult result)
        {
            completedADactioncount = completedADactioncount + 1;
            if (completedADactioncount >= 2)
                AsyncHandler.Set();
        }
        /// <summary>
        /// Functions the completed.
        /// </summary>
        /// <param name="result">The result.</param>
        public static void FNCompleted(IAsyncResult result)
        {
            completedADactioncount = completedADactioncount + 1;
            if (completedADactioncount >= 2)
                AsyncHandler.Set();
        }
        #endregion

        #region UserAuthenticationPrivateMethods
        /// <summary>
        /// Gets the ad user group.
        /// </summary>
        /// <param name="objConfigDetails">The object configuration details.</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <returns>
        /// List&lt;ActiveDirectoryGroupInfo&gt;.
        /// </returns>
        private static List<ActiveDirectoryGroupInfo> getADUserGroup(ADConfigSettingsInfo objConfigDetails, string userName, string password)
        {
            List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = new List<ActiveDirectoryGroupInfo>();
            EventLogInfo objevent = new EventLogInfo();
            try
            {

                objevent.MethodName = "getADUserGroup";
                objevent.Message = "Retrieving active directory configuration details";
                logEvent(objevent);
                ADSHelper objADSHelper = CreateADSHelper(objConfigDetails);
                objevent.Message = "Initiating Active Directory Call";
                logEvent(objevent);
                lstActiveDirGrpInfo = objADSHelper.GetADUserGroup(userName, password); //GETTING ACTIVE DIRECTORY GROUP INFO
                if (lstActiveDirGrpInfo != null)
                {
                    objevent.MethodName = "getADUserGroup";
                    objevent.Message = DateTime.Now.ToString() + "AD call returned group count" + lstActiveDirGrpInfo.Count.ToString();
                    logEvent(objevent);
                }





            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }


            return lstActiveDirGrpInfo;
        }

        /// <summary>
        /// Creates the ads helper.
        /// </summary>
        /// <param name="objConfigDetails">The object configuration details.</param>
        /// <returns>
        /// ADSHelper.
        /// </returns>
        private static ADSHelper CreateADSHelper(ADConfigSettingsInfo objConfigDetails)
        {
            ADSHelper objHelper = null;
            EventLogInfo objevent1 = new EventLogInfo();
            objevent1.MethodName = "CreateADSHelper";
            objevent1.Message = DateTime.Now.ToString() + "   CreateADSHelper  Function    ADConfigSettingsInfo ::::::::::::::::: LDAPPATH" + objConfigDetails.LDAPPath + "AD LOG IN NAME  " + objConfigDetails.ADLoginName + ":: AD DOMAIN NAME" + objConfigDetails.ADDomains;
            logEvent(objevent1);
            try
            {
                objHelper = new ADSHelper()
                {
                    DirectoryPath = objConfigDetails.LDAPPaths,
                    UserName = objConfigDetails.ADLoginName,
                    Password = Cryptography.DecryptString(objConfigDetails.ADLoginPassword),
                    DomainName = objConfigDetails.ADDomains,
                    GroupPrefix = objConfigDetails.ADGroupFilter
                };
                EventLogInfo objevent = new EventLogInfo();

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }



            return objHelper;
        }

        /// <summary>
        /// Gets the ad settings details.
        /// </summary>
        /// <param name="DomainName">Name of the domain.</param>
        /// <returns>
        /// ADConfigSettingsInfo.
        /// </returns>
        private static ADConfigSettingsInfo getADSettingsDetails(String DomainName)
        {
            ADConfigSettingsInfo objConfigDetailsInfo = null;
            EventLogInfo objevent = new EventLogInfo();
            objevent.MethodName = "getADSettingsDetails";
            objevent.Message = DateTime.Now.ToString() + "   getADSettingsDetails  Function    DOMAIN Name :::::::::::::::::" + DomainName;
            logEvent(objevent);

            try
            {
                objConfigDetailsInfo = getADSettings();
                if (objConfigDetailsInfo != null)
                {
                    //_configdetailcode is used for getting list based on configdetailcode
                    objConfigDetailsInfo = getADSettingsDetails(objConfigDetailsInfo.ADDomain, DomainName); //CALLING DAL FUNCTION GETADSETTINGSDETAILS
                    if (objConfigDetailsInfo != null)
                    {
                        objevent.Message = DateTime.Now.ToString() + "   getADSettingsDetails  Function   Returns  ::::::::::::::::: Host Name :::" + objConfigDetailsInfo.HostName + "AD DOMAIN NAME   " + objConfigDetailsInfo.ADDomain + "AD LOG IN NAME::::  " + objConfigDetailsInfo.ADLoginName;
                        logEvent(objevent);
                    }

                }
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }

            return objConfigDetailsInfo;

        }

        /// <summary>
        /// Gets the ad settings details.
        /// </summary>
        /// <param name="_LDAPPath">The LDAP path.</param>
        /// <param name="DomainName">Name of the domain.</param>
        /// <returns>
        /// ADConfigSettingsInfo.
        /// </returns>
        private static ADConfigSettingsInfo getADSettingsDetails(string _LDAPPath, string DomainName)
        {
            List<ADConfigSettingsInfo> _subdomainlist = new List<ADConfigSettingsInfo>();
            EventLogInfo objevent = new EventLogInfo();
            objevent.MethodName = "getADUserGroup";
            objevent.Message = DateTime.Now.ToString() + "getADSettingsDetails of _LDAPPath   " + _LDAPPath + "  DomainName" + DomainName;
            logEvent(objevent);

            try
            {

                ADConfigSettings adSetting = new ADConfigSettings(System.Configuration.ConfigurationManager.ConnectionStrings[Constants.SIDECAR_DATABASE_CONNECTION_KEY].ConnectionString);
                List<ADConfigSettingsInfo> objADConfigSettingsInfolst = adSetting.GetConfigurationDetails("USP_UC_X_ConfigDetail_GetAllByConfigCode", _LDAPPath);

                //Filter  the object list based on selected config detail code drop down value;
                _subdomainlist = (objADConfigSettingsInfolst.Where(configsetting => configsetting.ADDomains == DomainName)).ToList<ADConfigSettingsInfo>();


            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }
            return _subdomainlist[0];
        }

        /// <summary>
        /// Gets the ad settings.
        /// </summary>
        /// <returns>
        /// ADConfigSettingsInfo.
        /// </returns>
        private static ADConfigSettingsInfo getADSettings()
        {
            ADConfigSettingsInfo objset = new ADConfigSettingsInfo();
            try
            {
                ADConfigSettings adSetting = new ADConfigSettings(System.Configuration.ConfigurationManager.ConnectionStrings[Constants.SIDECAR_DATABASE_CONNECTION_KEY].ConnectionString);
                objset = adSetting.Get("USP_UC_X_Config_Get");
                //USP_UC_X_Config_Get
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objset;

        }
        /// <summary>
        /// Gets the configvalues.
        /// </summary>
        /// <param name="ConfigCode">The configuration code.</param>
        /// <returns>
        /// SideCar.USP_UC_X_Config_GetDataTable.
        /// </returns>
        private static SideCar.USP_UC_X_Config_GetDataTable getConfigvalues(string ConfigCode)
        {


            USP_UC_X_Config_GetTableAdapter adptr = new USP_UC_X_Config_GetTableAdapter();
            SideCar.USP_UC_X_Config_GetDataTable dt = new SideCar.USP_UC_X_Config_GetDataTable();

            try
            {
                adptr.Fill(dt, null, ConfigCode, null, null, null, null, null, null, null);
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return dt;
        }

        public static DataSet GetConfigInfoByCode(string configcode)
        {
            DataSet dsConfig = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Get");
                db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, configcode);
                dsConfig = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            //DataTable dtConfig = dsConfig.Tables[0];
            return dsConfig;
        }

        /// <summary>
        /// Gets the timer interval.
        /// </summary>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int getTimerInterval()
        {
            int timerInterval = 0;

            try
            {
                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("ACSC_REFRESH_VALUE");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        timerInterval = Convert.ToInt32(dt[0].ConfigValue1);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }


            return timerInterval;
        }

        /// <summary>
        /// Gets the default comment expiration.
        /// </summary>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int getDefaultCommentExpiration()
        {
            int expirationDays = 365;

            try
            {
                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("DEFAULTCOMMENTEXPIRATION");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        expirationDays = Convert.ToInt32(dt[0].ConfigValue1);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return expirationDays;
        }

        /// <summary>
        /// Gets the reservation screen.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string getReservationScreen()
        {
            string ReservationScreenName = null;
            SideCar.USP_UC_X_Config_GetDataTable dt = null;

            try
            {
                dt = getConfigvalues("ReservationScreen");

                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        ReservationScreenName = Convert.ToString(dt[0].ConfigValue1);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ReservationScreenName;

        }

        /// <summary>
        /// Getsinglepropertymodes this instance.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool getsinglepropertymode()
        {
            bool singlepropertymode = false;
            SideCar.USP_UC_X_Config_GetDataTable dt = null;
            try
            {

                dt = getConfigvalues("singlepropertymode");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        if (Convert.ToString(dt[0].ConfigValue1) == "Y")
                        {
                            singlepropertymode = true;
                        }
                        else
                            singlepropertymode = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return singlepropertymode;
        }

        /// <summary>
        /// Gets the maximum comp qty.
        /// </summary>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int getMaxCompQty()
        {
            int maxCompQty = 10;
            SideCar.USP_UC_X_Config_GetDataTable dt = null;
            try
            {

                dt = getConfigvalues("MAXCOMPQTY");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        maxCompQty = Convert.ToInt32(dt[0].ConfigValue1);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return maxCompQty;
        }

        /// <summary>
        /// Getcorpprops this instance.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string getcorpprop()
        {
            string corpprop = "";
            SideCar.USP_UC_X_Config_GetDataTable dt = null;
            try
            {

                dt = getConfigvalues("corpprop");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        corpprop = Convert.ToString(dt[0].ConfigValue1);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return corpprop;
        }
        /// <summary>
        /// Determines whether [is encore search enabled].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is encore search enabled]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsEncoreSearchEnabled()
        {
            bool IsEncoreSearchEnabled = false;
            SideCar.USP_UC_X_Config_GetDataTable dt = null;
            try
            {
                dt = getConfigvalues("IsEncoreSearchEnabled");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        if (Convert.ToString(dt[0].ConfigValue1) == "Y")
                            IsEncoreSearchEnabled = true;
                        else
                            IsEncoreSearchEnabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return IsEncoreSearchEnabled;
        }

        /// <summary>
        /// Determines whether [is hybrid CMS enabled].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is hybrid CMS enabled]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsHybridCMSEnabled()
        {
            bool IsHybridCMSEnabled = false;
            SideCar.USP_UC_X_Config_GetDataTable dt = null;
            try
            {
                dt = getConfigvalues("HYBRID_CMS");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        if (Convert.ToString(dt[0].ConfigValue1) == "Y")
                            IsHybridCMSEnabled = true;
                        else
                            IsHybridCMSEnabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return IsHybridCMSEnabled;
        }
        /// <summary>
        /// Gets the nine digit player identifier.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool getNineDigitPlayerId()
        {
            bool nineDigitPlayerId = false;
            SideCar.USP_UC_X_Config_GetDataTable dt = null;
            try
            {
                dt = getConfigvalues("NineDigitPlayerId");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        if (Convert.ToString(dt[0].ConfigValue1) == "Y")
                        {
                            nineDigitPlayerId = true;
                        }
                        else
                            nineDigitPlayerId = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return nineDigitPlayerId;
        }

        /// <summary>
        /// Gets the password exp notify period.
        /// </summary>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long getPwdExpNotifyPeriod()
        {
            long pwdExpNotifyPeriod = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                string configCode = "PWDEXPNOTIFYPERIOD";
                string configValue1 = string.Empty;

                dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Get");

                db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, configCode);

                var reader = db.ExecuteReader(dbCommand);

                while (reader.Read())
                {
                    configValue1 = DataParser.GetSafeString(reader, "ConfigValue1", string.Empty);
                    pwdExpNotifyPeriod = Convert.ToInt64(configValue1);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return pwdExpNotifyPeriod;
        }

        /// <summary>
        /// Determines whether [is external balance active].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is external balance active]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsExternalBalanceActive()
        {
            try
            {
                SideCar.USP_UC_X_Config_GetDataTable dt = getConfigvalues("EXTERNAL_BALANCE_ACTIVE");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        return Convert.ToString(dt[0].ConfigValue1) == "Y";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return false;
        }


        #endregion

        #region ErrorLog
        /// <summary>
        /// The log error
        /// </summary>
        /// <value>
        /// The log error.
        /// </value>
        public static Action<ErrorLogInfo> LogError { get; set; } = (objError) =>
        {
            TraceInfo traceInfo = LoggingManager.GetTraceInfo(1);
            LoggingManager.WriteError($"LogDate: {objError.LogDate}, LogType: {objError.LogType}, SourceType: {objError.SourceType}, LogMessage: {objError.LogMessage}, Active: {objError.Active}", traceInfo.MethodInfo.Name, traceInfo.FileFullName, traceInfo.FileLineNumber);
        };

        /// <summary>
        /// Logs the error.
        /// </summary>
        /// <param name="err">The error.</param>
        void IATILoyaltyLiteDataAccess.LogError(ErrorLogInfo err)
        {
            TraceInfo traceInfo = LoggingManager.GetTraceInfo(1);
            LoggingManager.WriteError($"LogDate: {err.LogDate}, LogType: {err.LogType}, SourceType: {err.SourceType}, LogMessage: {err.LogMessage}, Active: {err.Active}", traceInfo.MethodInfo.Name, traceInfo.FileFullName, traceInfo.FileLineNumber);
        }
        #endregion

        #region AccountInfo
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
        public AccountDetailsInfo getAccountInfo(string PlayerId, string UniversalPlayerId, long propertyId, bool ignoreCorporateRewardRestriction)
        {
            AccountDetailsInfo objAcc = new AccountDetailsInfo();
            try
            {
                if (!string.IsNullOrEmpty(UniversalPlayerId))
                {
                    objAcc.UniversalId = UniversalPlayerId;
                }

                getplayerTierInfoDel objtier = new getplayerTierInfoDel(getplayerTierInfo);
                IAsyncResult tagTier = objtier.BeginInvoke(PlayerId, new AsyncCallback(TierCompleted), null);

                TierInfoPlayer objTierinfo = new TierInfoPlayer();

                getImg objimg = new getImg(getImage);
                IAsyncResult tag = objimg.BeginInvoke(PlayerId, new AsyncCallback(ImgCompleted), null);

                getPlayerNameDel obnm = new getPlayerNameDel(getPlayerName);
                IAsyncResult tagNm = obnm.BeginInvoke(UniversalPlayerId, new AsyncCallback(NameCompleted), null);

                List<PlayerPoints> objpoints = new List<PlayerPoints>();

                getmissinginfoDel objmiss = new getmissinginfoDel(getmissinginfo);
                IAsyncResult tagMiss = objmiss.BeginInvoke(PlayerId, new AsyncCallback(MissingCompleted), null);

                getStatuscodeinfoDel objStat = new getStatuscodeinfoDel(getStatusCodeinfo);
                IAsyncResult tagStat = objStat.BeginInvoke(PlayerId, new AsyncCallback(StatusCompleted), null);

                getLinkPlayerdel objlink = new getLinkPlayerdel(getlinkPlayers);
                IAsyncResult taglink = objlink.BeginInvoke(PlayerId, new AsyncCallback(LinkCompleted), null);

                getAchieverDatedel objAchieverDate = new getAchieverDatedel(getAchieverDateinfo);
                IAsyncResult tagAchieverDate = objAchieverDate.BeginInvoke(PlayerId, new AsyncCallback(AchieverDateCompleted), null);

                IsPlayerInterestDel objIntD = new IsPlayerInterestDel(IsPlayerInterestInfo);
                IAsyncResult tagIntD = objIntD.BeginInvoke(PlayerId, new AsyncCallback(IsInterestCompleted), null);

                AsyncHandler.WaitOne();

                objAcc.Image = objimg.EndInvoke(tag);

                #region PlayerInfo
                PlayerInf objInf = new PlayerInf();
                objInf = obnm.EndInvoke(tagNm);
                objAcc.PlayerName = objInf.PlayerName;
                objAcc.Status = objInf.TierName;
                objAcc.Title = objInf.Title;
                objAcc.FirstName = objInf.FirstName;
                objAcc.MiddleName = objInf.MiddleName;
                objAcc.LastName = objInf.LastName;
                objAcc.DiscreetPlayer = objInf.DiscreetPlayer;
                objAcc.EnrollmentName = objInf.EnrollmentName;
                objAcc.EnrollmentTypeMasterID = objInf.EnrollmentTypeMasterID;

                var playerFlags = this.GetPlayerExternalFlags(Convert.ToInt64(PlayerId));
                objAcc.IsCredit = !playerFlags.IsNullOrEmpty()
                    && playerFlags.Any(x => x.Equals(PlayerFlagType.Credit.GetDescription(), StringComparison.InvariantCultureIgnoreCase));
                objAcc.IsLimited = !playerFlags.IsNullOrEmpty()
                    && playerFlags.Any(x => x.Equals(PlayerFlagType.CreditLimited.GetDescription(), StringComparison.InvariantCultureIgnoreCase));

                #endregion

                objAcc.PointsToNextAchiever = getAchievementHorizonList(Convert.ToInt64(PlayerId));

                objAcc.AcceleratorFlag = ACCELERATOR_FLAG;

                objTierinfo = objtier.EndInvoke(tagTier);
                objAcc.IsPlayerIntrested = objIntD.EndInvoke(tagIntD);

                objAcc.PlayerId = objTierinfo.PlayerId;
                objAcc.PointsToNextTier = objTierinfo.PointsToNextTier;
                objAcc.CurrentTier = objTierinfo.CurrentTier;
                objAcc.NextTier = objTierinfo.NextTier;
                objAcc.ExpirationDate = objTierinfo.ExpirationDate;
                objAcc.PointsToRetainTier = objTierinfo.PointsToRetainTier;
                objAcc.MissingInfo = objmiss.EndInvoke(tagMiss);
                objAcc.Flag = objStat.EndInvoke(tagStat);

                List<LinkPlayerinfo> objLi = new List<LinkPlayerinfo>();
                objLi = objlink.EndInvoke(taglink);
                objAcc.Linkplayers = objLi;
                objAcc.UntilDate = objAchieverDate.EndInvoke(tagAchieverDate).ToString();

                Boolean includeCompBalanceLocally = GetIncludeCompBalanceLocally();


                if (objAcc.DiscreetPlayer)
                {
                    if (!String.IsNullOrEmpty(objAcc.Flag.Trim()))
                    {
                        objAcc.Flag += COMMA_WITH_SPACE;
                    }

                    objAcc.Flag += DISCREET;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objAcc;
        }

        /// <summary>
        /// Gets the s2 s money151.
        /// </summary>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long GetS2SMoney151()
        {
            long s2sMoney = 0;

            try
            {
                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("S2SMoney151");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        if (long.TryParse(dt[0].ConfigValue1, out s2sMoney))
                        {
                            return s2sMoney;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return 0;
        }

        /// <summary>
        /// Gets the player information service URL.
        /// </summary>
        /// <returns>
        /// String.
        /// </returns>
        public static String GetPlayerInfoServiceURL()
        {
            String result = String.Empty;

            try
            {
                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("PlayerInfoServiceURL");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        result = Convert.ToString(dt[0].ConfigValue1);

                        if (!String.IsNullOrEmpty(result))
                            return dt[0].ConfigValue1;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return String.Empty;
        }

        /// <summary>
        /// Gets the include comp balance locally.
        /// </summary>
        /// <returns>
        /// Boolean.
        /// </returns>
        public static Boolean GetIncludeCompBalanceLocally()
        {
            String result = String.Empty;

            try
            {
                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("RetrieveCompBalanceLocally");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        result = Convert.ToString(dt[0].ConfigValue1);
                        if (result.ToUpper() == "Y")
                            return true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return false;
        }

        /// <summary>
        /// Method to get the Image of Player
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// System.Byte[].
        /// </returns>
        private static byte[] getImage(string playerId)
        {
            byte[] img = null;
            string imageType = "I";
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_UC_X_Patronimages_Get");

                db.AddInParameter(dbCommand, "@PlayerId", DbType.String, playerId);
                db.AddInParameter(dbCommand, "@ImageType", DbType.String, imageType);

                using (IDataReader dbRead = db.ExecuteReader(dbCommand))
                {
                    if (dbRead.Read())
                    {
                        img = dbRead["IDImage"] != System.DBNull.Value ? (byte[])dbRead["IDImage"] : null;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }

            return img;
        }
        /// <summary>
        /// Method to Get the fullname of player
        /// </summary>
        /// <param name="universalplayerid">The universalplayerid.</param>
        /// <returns>
        /// PlayerInf.
        /// </returns>
        private static PlayerInf getPlayerName(string universalplayerid)
        {
            PlayerInf objInf = new PlayerInf();
            // string name = null;
            try
            {

                HALo.SideCar.Business.SideCarTableAdapters.PlayerBasic_GetTableAdapter imgAdptr = new HALo.SideCar.Business.SideCarTableAdapters.PlayerBasic_GetTableAdapter();
                SideCar.PlayerBasic_GetDataTable objNmeTbl = new SideCar.PlayerBasic_GetDataTable();
                imgAdptr.Fill(objNmeTbl, null, universalplayerid, null, null, null, null, null, null, null, null, null, null, null, null, null);
                foreach (var item in objNmeTbl)
                {
                    objInf.PlayerName = item.FullName;
                    objInf.Title = item["Title"] == DBNull.Value ? "" : item.Title;
                    objInf.TierName = item["TierName"] == DBNull.Value ? "" : item.TierName;
                    objInf.FirstName = item.FirstName;
                    objInf.MiddleName = item["MiddleName"] == DBNull.Value ? "" : item.MiddleName;
                    objInf.LastName = item.LastName;
                    objInf.DiscreetPlayer = item["IsDiscreet"] == DBNull.Value ? false : Convert.ToBoolean(item["IsDiscreet"]);
                    objInf.EnrollmentName = item[NAME].ToString();
                    objInf.EnrollmentTypeMasterID = item.EnrollmentTypeMasterID;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }

            return objInf;




        }
        /// <summary>
        /// Method to get the Status of Player
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        private static long getplayerStatus(string playerId)
        {
            long statusId = 0;
            long PlayerId;
            try
            {
                PlayerId = Convert.ToInt64(playerId);
                HALo.SideCar.Business.SideCarTableAdapters.PlayerStatus_GetAllTableAdapter imgAdptr = new HALo.SideCar.Business.SideCarTableAdapters.PlayerStatus_GetAllTableAdapter();
                SideCar.PlayerStatus_GetAllDataTable objNmeTbl = new SideCar.PlayerStatus_GetAllDataTable();
                imgAdptr.Fill(objNmeTbl, null, PlayerId, null, null, null, null, null);
                foreach (var item in objNmeTbl)
                {
                    statusId = item.PlayerStatusID;

                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }

            return statusId;
        }

        /// <summary>
        /// Tier Information of a player
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        /// TierInfoPlayer.
        /// </returns>
        private static TierInfoPlayer getplayerTierInfo(String PlayerId)
        {
            TierInfoPlayer objTier = new TierInfoPlayer();
            long playerId;
            try
            {
                playerId = Convert.ToInt64(PlayerId);
                HALo.SideCar.Business.SideCarTableAdapters.USP_UC_PL_TierProgress_getTableAdapter imgAdptr = new HALo.SideCar.Business.SideCarTableAdapters.USP_UC_PL_TierProgress_getTableAdapter();
                SideCar.USP_UC_PL_TierProgress_getDataTable objNmeTbl = new SideCar.USP_UC_PL_TierProgress_getDataTable();
                imgAdptr.Fill(objNmeTbl, playerId);
                foreach (var item in objNmeTbl)
                {
                    objTier.CurrentTier = item["Tier"] == DBNull.Value ? "" : item.Tier;
                    objTier.NextTier = item["NextTierName"] == DBNull.Value ? "" : item.NextTierName;
                    objTier.PointsToNextAchiever = item["PointsRequiredforNextTier"] == DBNull.Value ? 0 : item.PointsRequiredforNextTier;
                    objTier.PointsToNextTier = item.PointsToEarnNextTier;
                    objTier.PlayerId = item.PlayerID;
                    objTier.StatusPoints = item["TierPointBalance"] == DBNull.Value ? 0 : item.TierPointBalance;
                    objTier.ExpirationDate = item["Expirationdate"] == DBNull.Value ? DateTime.MinValue : item.Expirationdate;
                    objTier.PointsToRetainTier = item["PointsToRetainTier"] == DBNull.Value ? 0 : item.PointsToRetainTier;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }

            return objTier;

        }

        /// <summary>
        /// IsPlayerInterestInfo
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player interest information] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsPlayerInterestInfo(String PlayerId)
        {
            bool result = false;
            long playerId = 0;
            try
            {
                playerId = Convert.ToInt64(PlayerId);
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("usp_UC_X_Interest_GetSelected");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
                DataSet ds = db.ExecuteDataSet(dbCommand);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                        result = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;

        }

        /// <summary>
        /// Method to get the Missing info details
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        private static string getmissinginfo(string PlayerId)
        {
            string missing = "";
            long playerId = 0;
            try
            {
                if (!string.IsNullOrEmpty(PlayerId))
                {
                    playerId = Convert.ToInt64(PlayerId);
                }
                HALo.SideCar.Business.SideCarTableAdapters.PlayerMissingInfoTableAdapter PlyrAdptr = new HALo.SideCar.Business.SideCarTableAdapters.PlayerMissingInfoTableAdapter();
                SideCar.PlayerMissingInfoDataTable objPlTbl = new SideCar.PlayerMissingInfoDataTable();
                PlyrAdptr.Fill(objPlTbl, playerId);
                foreach (var item in objPlTbl)
                {
                    if (item.AddressMissing == true)
                        missing += "Address" + ", ";
                    ///Kishore - Commented the code as per change request to hide the cell phone
                    //if (item.CellPhoneMisisng == true)
                    //    missing += "Cell Phone" + ", ";
                    if (item.EMailMissing == true)
                        missing += "EMail" + ", ";
                    if (item.HomePhoneMissing == true)
                        missing += "Home Phone" + ", ";
                    if (item.PinMissing == true)
                        missing += "Pin Missing, ";
                }
                if (missing != "")
                {
                    missing = missing.Trim().Substring(0, missing.Length - 2);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }
            return missing;

        }
        /// <summary>
        /// Method to get the AchieverDate
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        /// DateTime.
        /// </returns>
        private static DateTime getAchieverDateinfo(string PlayerId)
        {
            DateTime AchieverDate = DateTime.MinValue;
            long playerId = 0;
            try
            {
                if (!string.IsNullOrEmpty(PlayerId))
                {
                    playerId = Convert.ToInt64(PlayerId);
                }
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_PL_ProgramAchieverHorizonList_GetTableAdapter PlyrAdptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_PL_ProgramAchieverHorizonList_GetTableAdapter();
                SideCar.usp_UC_PL_ProgramAchieverHorizonList_GetDataTable objPlTbl = new SideCar.usp_UC_PL_ProgramAchieverHorizonList_GetDataTable();
                PlyrAdptr.Fill(objPlTbl, playerId, 10);
                foreach (var item in objPlTbl)
                {
#if DEBUG
                    AchieverDate = item["ExpireDate"] == DBNull.Value ? DateTime.MinValue : item.ExpireDate;
#else
                    AchieverDate = item["ExpireDate"] == DBNull.Value ? DateTime.MinValue : item.ExpireDate;
#endif
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }
            return AchieverDate;

        }
        /// <summary>
        /// Method to get the Missing info details
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        private static string getStatusCodeinfo(string PlayerId)
        {
            string Status = "";
            long playerId = 0;
            try
            {
                if (!string.IsNullOrEmpty(PlayerId))
                {
                    playerId = Convert.ToInt64(PlayerId);
                }
                HALo.SideCar.Business.SideCarTableAdapters.StatusCode_GetAllTableAdapter PlyrAdptr = new HALo.SideCar.Business.SideCarTableAdapters.StatusCode_GetAllTableAdapter();
                SideCar.StatusCode_GetAllDataTable objPlTbl = new SideCar.StatusCode_GetAllDataTable();
                PlyrAdptr.Fill(objPlTbl, null, playerId, null, null, null, null, null, null, null, null, null, null);
                foreach (var item in objPlTbl)
                {
                    Status += item["Description"] == DBNull.Value ? "" : item["Description"] + ", ";
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }
            return Status;

        }
        /// <summary>
        /// Get a list of linked players
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        /// List&lt;LinkPlayerinfo&gt;.
        /// </returns>
        private static List<LinkPlayerinfo> getlinkPlayers(string PlayerId)
        {
            List<LinkPlayerinfo> linkPlayers = new List<LinkPlayerinfo>();

            long playerId = 0;
            try
            {
                if (!string.IsNullOrEmpty(PlayerId))
                {
                    playerId = Convert.ToInt64(PlayerId);
                }

                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_uc_Playerlink_get");
                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerId);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        LinkPlayerinfo objlink = new LinkPlayerinfo();
                        objlink.FullName = reader["FullNameWithReason"] as string;
                        objlink.PlayerId = reader["PlayerId"] == DBNull.Value
                            ? String.Empty
                            : reader["PlayerId"].ToString();
                        objlink.DiscreetPlayer = reader["DiscreetPlayer"] == DBNull.Value
                            ? false
                            : Convert.ToBoolean(reader["DiscreetPlayer"]);
                        string UniversalPlayerID = reader["UniversalPlayerid"] == DBNull.Value
                            ? String.Empty
                            : reader["UniversalPlayerid"] as string;

                        if (!string.IsNullOrEmpty(objlink.PlayerId) && !string.IsNullOrEmpty(UniversalPlayerID))
                        {
                            objlink.PlayerId = objlink.PlayerId + "," + UniversalPlayerID;
                        }

                        linkPlayers.Add(objlink);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return linkPlayers;
        }
        /// <summary>
        /// Imgs the completed.
        /// </summary>
        /// <param name="result">The result.</param>
        /// DelegateMethods
        public static void ImgCompleted(IAsyncResult result)
        {
            completedactioncount = completedactioncount + 1;
            if (completedactioncount >= ASYNC_CALL_COUNT)
                AsyncHandler.Set();
        }
        /// <summary>
        /// Names the completed.
        /// </summary>
        /// <param name="result">The result.</param>
        public static void NameCompleted(IAsyncResult result)
        {
            completedactioncount = completedactioncount + 1;
            if (completedactioncount >= ASYNC_CALL_COUNT)
                AsyncHandler.Set();

        }
        /// <summary>
        /// Tiers the completed.
        /// </summary>
        /// <param name="result">The result.</param>
        public static void TierCompleted(IAsyncResult result)
        {
            completedactioncount = completedactioncount + 1;

            if (completedactioncount >= ASYNC_CALL_COUNT)
                AsyncHandler.Set();
        }
        /// <summary>
        /// Missings the completed.
        /// </summary>
        /// <param name="result">The result.</param>
        public static void MissingCompleted(IAsyncResult result)
        {
            completedactioncount = completedactioncount + 1;

            if (completedactioncount >= ASYNC_CALL_COUNT)
                AsyncHandler.Set();
        }

        /// <summary>
        /// Achievers the date completed.
        /// </summary>
        /// <param name="result">The result.</param>
        public static void AchieverDateCompleted(IAsyncResult result)
        {
            completedactioncount = completedactioncount + 1;

            if (completedactioncount >= ASYNC_CALL_COUNT)
                AsyncHandler.Set();
        }
        /// <summary>
        /// Statuses the completed.
        /// </summary>
        /// <param name="result">The result.</param>
        public static void StatusCompleted(IAsyncResult result)
        {
            completedactioncount = completedactioncount + 1;

            if (completedactioncount >= ASYNC_CALL_COUNT)
                AsyncHandler.Set();
        }
        /// <summary>
        /// Links the completed.
        /// </summary>
        /// <param name="result">The result.</param>
        public static void LinkCompleted(IAsyncResult result)
        {
            completedactioncount = completedactioncount + 1;

            if (completedactioncount >= ASYNC_CALL_COUNT)
                AsyncHandler.Set();
        }

        /// <summary>
        /// Determines whether [is interest completed] [the specified result].
        /// </summary>
        /// <param name="result">The result.</param>
        public static void IsInterestCompleted(IAsyncResult result)
        {
            completedactioncount = completedactioncount + 1;

            if (completedactioncount >= ASYNC_CALL_COUNT)
                AsyncHandler.Set();
        }
        #endregion
        /// <summary>
        /// Method to get the Reason codes and their description
        /// </summary>
        /// <returns>
        /// a list of Reason Codes and description
        /// </returns>
        public static List<ReasonCodeInfo> reasonCodes()
        {
            List<ReasonCodeInfo> objRList = new List<ReasonCodeInfo>();
            long? id = null;
            try
            {

                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_ReasonCode_GetTableAdapter objReasnAdptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_ReasonCode_GetTableAdapter();
                SideCar.usp_UC_X_ReasonCode_GetDataTable objRsnTble = new SideCar.usp_UC_X_ReasonCode_GetDataTable();
                objReasnAdptr.Fill(objRsnTble, id);
                foreach (var item in objRsnTble)
                {
                    ReasonCodeInfo objRn = new ReasonCodeInfo();
                    objRn.ReasonCode = item.Code == null ? "" : item.Code;
                    objRn.ReasoncodeID = item["ID"] == null ? 0 : item.ID;
                    objRn.ReasonDesc = item.Description == null ? "" : item.Description;
                    objRList.Add(objRn);

                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }

            return objRList;
        }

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
        /// <param name="reasonCodeId">The reason code identifier.</param>
        /// <param name="passwordEntered">if set to <c>true</c> [password entered].</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue, string StrOriginalValue, long lnPlayerID, long? lnPropertyID, OverRideType lnOverrideTypeId, string StrCreatedBy, long? reasonCodeId, bool? passwordEntered, long transactionID = 0)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("UC_L_OverrideLog_Ins");
            try
            {

                db.AddInParameter(dbCommand, "@IPAddress", DbType.String, strIPAddress);
                db.AddInParameter(dbCommand, "@Comments", DbType.String, strComments);
                db.AddInParameter(dbCommand, "@SupervisorLogin", DbType.String, strSupervisorLogin);
                db.AddInParameter(dbCommand, "@LoginUserName", DbType.String, strLoginUserName);
                db.AddInParameter(dbCommand, "@NewValue", DbType.String, strNewValue);
                db.AddInParameter(dbCommand, "@OriginalValue", DbType.String, StrOriginalValue);
                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, lnPlayerID);
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, lnPropertyID);
                db.AddInParameter(dbCommand, "@OverrideTypeId", DbType.Int64, lnOverrideTypeId);
                db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, StrCreatedBy);
                db.AddInParameter(dbCommand, "@ReasonID", DbType.Int64, reasonCodeId);
                db.AddInParameter(dbCommand, "@PasswordUsed", DbType.Boolean, passwordEntered);
                if (transactionID != 0) db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, transactionID);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

                return 0;
            }
        }

        /// <summary>
        /// Method to adjust Player Tier point Details
        /// </summary>
        /// <param name="objStatus">The object status.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        /// <exception cref="System.Exception"></exception>
        public static bool InsertTierPointDetails(StatusPointInfo objStatus)
        {
            if (objStatus != null)
            {
                // Need to get the UniversalPlayerId from the PlayerId
                String universalPlayerId = String.Empty;
                String propertyCode = String.Empty;
                var objEvent = new EventLogInfo();
                objEvent.MethodName = "InsertTierPointDetails";

                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYER_GET_BY_KEY);
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, objStatus.PlayerID);

                try
                {
                    // Get the Universal Player ID
                    using (var reader = db.ExecuteReader(dbCommand))
                    {
                        if (reader.Read())
                        {
                            universalPlayerId = reader.GetString(1);
                            //don't use player's property code, we need adjuster's property code which is done later below
                            //if (universalPlayerId.Trim().Length == 11)
                            //    propertyCode = universalPlayerId.Substring(0, 2);
                            //else
                            //    throw new Exception(String.Format("Could not get property code."));
                            objEvent.Message =
                                String.Format(
                                    GOTUNIVERSALPLAYERID_MESSAGE,
                                    universalPlayerId, objStatus.PlayerID, propertyCode);
                            logEvent(objEvent);
                        }
                        else
                            throw new Exception(
                                String.Format("Matching Universal Player ID to Player ID '{0}' index does not exist.",
                                    objStatus.PlayerID));
                    }
                }
                catch (Exception ex)
                {
                    // Unable to get the player ID
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = ex.ToString();
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);

                    return false;
                }

                try
                {
                    PennUnivDBDB pudbdb = new PennUnivDBDB();

                    UC_X_Property property = pudbdb.usp_UC_X_Property_GetByKey(objStatus.PropertyID);

                    if (property != null)
                    {
                        propertyCode = property.CorpProp;
                    }
                }
                catch (Exception ex)
                {
                    // Unable to get the property code
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = ex.ToString();
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);

                    return false;
                }


                // Adjust the tier credit
                db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_TierCreditAdjust");
                db.AddInParameter(dbCommand, UNIVPLAYERID, DbType.String, universalPlayerId);
                db.AddInParameter(dbCommand, TIERPOINT_PARAM, DbType.Decimal, objStatus.TierPoint);
                db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, objStatus.CreatedBy);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objStatus.UpdatedBy);
                db.AddInParameter(dbCommand, PROPERTYCODE_PARAM, DbType.String, propertyCode);
                db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, objStatus.Source);
                db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, objStatus.PropertyID);
                db.AddInParameter(dbCommand, USERID, DbType.AnsiString, objStatus.UserID);
                db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, objStatus.AuthorizerID);
                db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, objStatus.LogTransactionDate);
                db.AddOutParameter(dbCommand, "@TierPointDetailID", DbType.Int64, 0);

                objEvent.Message = String.Format("Calling usp_uc_pl_tiercreditadjust with UnivPlayerId: '{0}', TierPoint: '{1}', CreatedBy: '{2}', UpdatedBy: '{3}', propertyCode '{4}'",
                                                 universalPlayerId, objStatus.TierPoint, objStatus.CreatedBy, objStatus.UpdatedBy, propertyCode);
                logEvent(objEvent);

                try
                {
                    long transactionId = 0;
                    db.ExecuteNonQuery(dbCommand);
                    transactionId = Convert.ToInt64(db.GetParameterValue(dbCommand, "@TierPointDetailID"));
                    if (transactionId > 0)
                    {
                        InsertOverridingLog(string.Empty, objStatus.ValidateComments, objStatus.LoggedInUser, objStatus.LoggedInUser, string.Empty, string.Empty, objStatus.PlayerID, objStatus.PropertyID, OverRideType.AdjustTierPoint, "Sidecar", objStatus.ReasonCodeId, objStatus.PasswordEntered, transactionId);
                        objEvent.Message = String.Format("Call to usp_uc_pl_tiercreditadjust came back successful.");
                        logEvent(objEvent);
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = ex.ToString();
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);
                }
            }

            return false;
        }

        /// <summary>
        /// Method to return the property List
        /// </summary>
        /// <param name="strPropertyList">The string property list.</param>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.PropertyInfo&gt;.
        /// </returns>
        public static List<ATI.Loyalty.Lite.Entity.PropertyInfo> GetAllProperties(string strPropertyList, bool isGlobal = false)
        {
            List<ATI.Loyalty.Lite.Entity.PropertyInfo> propList = new List<ATI.Loyalty.Lite.Entity.PropertyInfo>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_Get"); // SP is used same as in WebApp
                db.AddInParameter(dbCommand, "@PropertyList", DbType.String, strPropertyList);
                db.AddInParameter(dbCommand, "@Global", DbType.Boolean, isGlobal);
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        ATI.Loyalty.Lite.Entity.PropertyInfo objpr = new ATI.Loyalty.Lite.Entity.PropertyInfo();
                        objpr.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        objpr.PBTPromoMethod = DataParser.GetSafeString(reader, "PBTPromoMethod", string.Empty);
                        objpr.CorpProp = DataParser.GetSafeString(reader, "CorpProp", string.Empty);
                        objpr.PropertyId = DataParser.GetSafeLong(reader, "PropertyID", 0);
                        objpr.DiscComp = DataParser.GetSafeBool(reader, "DiscComp", false);
                        propList.Add(objpr);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return propList;
        }

        public static ATI.Loyalty.Lite.Entity.DuplicateEnrollmentCriteria GetDuplicateEnrollmentCriteria()
        {
            ATI.Loyalty.Lite.Entity.DuplicateEnrollmentCriteria duplicateEnrollmentCriteria = new ATI.Loyalty.Lite.Entity.DuplicateEnrollmentCriteria();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_EnrollmentDuplicateCriteria_GET"); // SP is used same as in WebApp

                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        duplicateEnrollmentCriteria.IsGenderRequired = DataParser.GetSafeBool(reader, "Gender", false);
                        duplicateEnrollmentCriteria.IsFirstNameRequired = DataParser.GetSafeBool(reader, "FirstName", false);
                        duplicateEnrollmentCriteria.IsLastNameRequired = DataParser.GetSafeBool(reader, "LastName", false);
                        duplicateEnrollmentCriteria.IsDOBRequired = DataParser.GetSafeBool(reader, "Birthday", false);
                        duplicateEnrollmentCriteria.IsCityRequired = DataParser.GetSafeBool(reader, "City", false);
                        duplicateEnrollmentCriteria.IsStateRequired = DataParser.GetSafeBool(reader, "State", false);
                        duplicateEnrollmentCriteria.IsAddreddRequired = DataParser.GetSafeBool(reader, "Address", false);
                        duplicateEnrollmentCriteria.IsIdentificationRequired = DataParser.GetSafeBool(reader, "Identification", false);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.Message;
                objErr.LogType = "getDuplicateEnrollmentCriteria";
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return duplicateEnrollmentCriteria;
        }

        /// <summary>
        /// Method to get the status point earnings of a player
        /// </summary>
        /// <param name="playerID">Player ID</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>
        /// List&lt;StatusPoint&gt;.
        /// </returns>
        public static List<StatusPoint> getStatusPointEarnings(long playerID, long? propertyId)
        {
            List<StatusPoint> objstatusEarnings = new List<StatusPoint>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_TierPointDetail_GetPlayerWise"); // SP is used same as in WebApp
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, playerID);
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new StatusPoint();
                        data.RowId = DataParser.GetSafeLong(reader, "Rowid", 0);
                        data.TransactionDate = DataParser.GetSafeString(reader, "TransactionDate", string.Empty);
                        data.Earnings = TruncateDecimal(DataParser.GetSafeDecimal(reader, "TierPoint", 0), 2);
                        data.BucketTypeId = DataParser.GetSafeLong(reader, "BucketTypeID", 0);
                        objstatusEarnings.Add(data);
                    }
                    reader.NextResult();

                    while (reader.Read())
                    {
                        var data = new StatusPointInfo();
                        data.TransDate = DataParser.GetSafeDateTime(reader, "TransDate", DateTime.MinValue);
                        data.TransactionDate = DataParser.GetSafeString(reader, "TransactionDate", string.Empty);
                        data.TransactionTypeName = DataParser.GetSafeString(reader, "TransactionTypeName", string.Empty);
                        data.TierPoint = TruncateDecimal(DataParser.GetSafeDecimal(reader, "TierPoint", 0), 2);
                        data.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        data.TierPointDetailId = DataParser.GetSafeLong(reader, "TierPointDetailId", 0);
                        data.BucketTypeId = DataParser.GetSafeLong(reader, "BucketTypeID", 0);
                        data.FlexRuleName = DataParser.GetSafeString(reader, "FlexRuleName", string.Empty);

                        if (objstatusEarnings.Exists(x => x.TransactionDate == data.TransactionDate))
                        {
                            var compEarning = objstatusEarnings.First(x => x.TransactionDate == data.TransactionDate);
                            if (compEarning.Transactions == null)
                                compEarning.Transactions = new List<StatusPointInfo>();
                            compEarning.Transactions.Add(data);
                        }
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objstatusEarnings;
        }
        /// <summary>
        /// Method to return the list of states
        /// </summary>
        /// <param name="countryCodeId">The country code identifier.</param>
        /// <returns>
        /// List&lt;StateDetails&gt;.
        /// </returns>
        public static List<StateDetails> getStatesDetails(long? countryCodeId = null)
        {
            List<StateDetails> states = new List<StateDetails>();
            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.StateCode_GetAllTableAdapter objstAdptr = new HALo.SideCar.Business.SideCarTableAdapters.StateCode_GetAllTableAdapter();
                SideCar.StateCode_GetAllDataTable stateTbl = new SideCar.StateCode_GetAllDataTable();
                objstAdptr.Fill(stateTbl, countryCodeId, null, null, null, null, null, null, null, null);


                foreach (var item in stateTbl)
                {
                    if (item.Active)
                    {
                        StateDetails objstates = new StateDetails();
                        objstates.StateCode = item["StateCode"] == DBNull.Value ? "" : item.StateCode;
                        objstates.StateCodeDesc = item["StateCodeDesc"] == DBNull.Value ? "" : item.StateCodeDesc;
                        objstates.StateCodeId = item.StateCodeID;
                        states.Add(objstates);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return states;


        }
        #region Adjust
        /// <summary>
        /// Method to get the available tiers
        /// </summary>
        /// <returns>
        /// List&lt;TierName&gt;.
        /// </returns>
        public static List<TierName> getTiers()
        {
            List<TierName> TierList = new List<TierName>();
            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.AdjustTier_GetTableAdapter objTrAdptr = new HALo.SideCar.Business.SideCarTableAdapters.AdjustTier_GetTableAdapter();
                SideCar.AdjustTier_GetDataTable TierTbl = new SideCar.AdjustTier_GetDataTable();
                objTrAdptr.Fill(TierTbl, null, null, null, null, null, null, null, null, null, null, null, null, null);
                foreach (var item in TierTbl)
                {

                    TierName objstates = new TierName();
                    objstates.Tiername = item["Tiername"] == DBNull.Value ? "" : item.TierName;
                    TierList.Add(objstates);
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return TierList;


        }
        /// <summary>
        /// method to get Reason codes
        /// </summary>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public static List<ReasonCodeInfo> getAdjustReasonCode()
        {
            List<ReasonCodeInfo> listResn = new List<ReasonCodeInfo>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.TIERREASON_GetTableAdapter objTrAdptr = new HALo.SideCar.Business.SideCarTableAdapters.TIERREASON_GetTableAdapter();
                SideCar.TIERREASON_GetDataTable TierTbl = new SideCar.TIERREASON_GetDataTable();
                objTrAdptr.Fill(TierTbl);
                foreach (var item in TierTbl)
                {

                    ReasonCodeInfo objRn = new ReasonCodeInfo();
                    objRn.ReasoncodeID = item["ID"] == DBNull.Value ? 0 : item.ID;
                    objRn.ReasonDesc = item["TierReason"] == DBNull.Value ? "" : item.TierReason;

                    listResn.Add(objRn);
                }




            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }


            return listResn;

        }
        /// <summary>
        /// Method to get the LockTypes
        /// </summary>
        /// <returns>
        /// List&lt;LockTypeInfo&gt;.
        /// </returns>
        public static List<LockTypeInfo> getAdjustLockType()
        {
            List<LockTypeInfo> lstLockType = new List<LockTypeInfo>();
            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.TIERLOCKTYPE_GetTableAdapter objTrAdptr = new HALo.SideCar.Business.SideCarTableAdapters.TIERLOCKTYPE_GetTableAdapter();
                SideCar.TIERLOCKTYPE_GetDataTable TierTbl = new SideCar.TIERLOCKTYPE_GetDataTable();
                objTrAdptr.Fill(TierTbl);
                foreach (var item in TierTbl)
                {

                    LockTypeInfo objlock = new LockTypeInfo();
                    objlock.TierLockType = item["TierLockType"] == DBNull.Value ? "" : item.TierLockType;
                    objlock.TierLockTypeID = item["ID"] == DBNull.Value ? 0 : item.ID;

                    lstLockType.Add(objlock);
                }




            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstLockType;
        }
        /// <summary>
        /// Method to adjust the player status
        /// </summary>
        /// <param name="objstatus">The objstatus.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static DataSet adjustplayerStatus(StatusInfo objstatus)
        {
            DataSet ret = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.SIDECAR_DATABASE_CONNECTION_KEY);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_TierManualAdjust_mrg");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, objstatus.PlayerId);
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, objstatus.TierID);
            if (objstatus.ReasonCodeId != 0) db.AddInParameter(dbCommand, "@TierReasonID", DbType.Int64, objstatus.ReasonCodeId);
            db.AddInParameter(dbCommand, "@TierLockTypeID", DbType.Int64, objstatus.TierLockTypeId);
            if (objstatus.TierGiftDate != null)
            {
                db.AddInParameter(dbCommand, "@GiftExpireDate", DbType.DateTime, objstatus.ExpireDate);
            }
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@Source", DbType.String, GlobalConstants.OasisLoyaltyLiteApp);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, objstatus.PropertyId);
            db.AddInParameter(dbCommand, "@UserName", DbType.String, objstatus.UserID);

            db.AddParameter(dbCommand, "@returnvalue", DbType.Int64, ParameterDirection.ReturnValue, string.Empty, DataRowVersion.Default, null);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    ret = db.ExecuteDataSet(dbCommand);
                    scope.Complete();
                }
                int tierid = Convert.ToInt32(ret.Tables[0].Rows[0][0]);
                if (tierid > 0)
                {
                    InsertOverridingLog(string.Empty, objstatus.Comment, objstatus.LoggedInUser, objstatus.LoggedInUser, objstatus.TierID.ToString(), objstatus.OriginalValue.ToString(), Convert.ToInt64(objstatus.PlayerId), objstatus.PropertyId, OverRideType.Adjustplayertier, LOYALTY_LITE, objstatus.ReasonCodeId, objstatus.PasswordEntered, tierid);
                }
               
            }
            catch (Exception ex)
            {
                ret = null;
                ErrorLogInfo objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }

            return ret;
        }

        #endregion

        #region Link
        /// <summary>
        /// Gets the link reason codes.
        /// </summary>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public static List<ReasonCodeInfo> getLinkReasonCodes(string reasonType)
        {
            List<ReasonCodeInfo> objLinkRsn = new List<ReasonCodeInfo>();
            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.LinkedPlayerReason_GetTableAdapter objLrsn = new HALo.SideCar.Business.SideCarTableAdapters.LinkedPlayerReason_GetTableAdapter();
                SideCar.LinkedPlayerReason_GetDataTable objTble = new SideCar.LinkedPlayerReason_GetDataTable();
                objLrsn.Fill(objTble, reasonType);
                foreach (var item in objTble)
                {

                    ReasonCodeInfo objRn = new ReasonCodeInfo();
                    objRn.ReasoncodeID = item["ID"] == DBNull.Value ? 0 : item.ID;
                    objRn.ReasonDesc = item["LinkPlayerReason"] == DBNull.Value ? "" : item.LinkPlayerReason;

                    objLinkRsn.Add(objRn);

                }



            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }

            return objLinkRsn;

        }

        /// <summary>
        /// Gets the reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public static List<ReasonCodeInfo> getReasonCodes(long OverrideTypeId)
        {
            List<ReasonCodeInfo> objLinkRsn = new List<ReasonCodeInfo>();
            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_OverrideReason_GetTableAdapter objLrsn = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_OverrideReason_GetTableAdapter();
                SideCar.usp_UC_X_OverrideReason_GetDataTable objTble = new SideCar.usp_UC_X_OverrideReason_GetDataTable();
                objLrsn.Fill(objTble, OverrideTypeId);
                foreach (var item in objTble)
                {

                    ReasonCodeInfo objRn = new ReasonCodeInfo();
                    objRn.ReasoncodeID = item["ID"] == DBNull.Value ? 0 : item.ID;
                    objRn.ReasonDesc = item["OverrideReason"] == DBNull.Value ? "" : item.OverrideReason;

                    objLinkRsn.Add(objRn);

                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }

            return objLinkRsn;

        }

        /// <summary>
        /// Uns the link player ins upd.
        /// </summary>
        /// <param name="objLinkinfo">The object linkinfo.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static DataSet AdjustPlayerLinking(LinkInfo objLinkinfo, OverRideType overRideType)
        {
            bool results = false;
            DataSet dsPlayersToForward = new DataSet();
            long transactionId = -1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.PennDB);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_PlayerLink_InsUpd"))
                    {
                        db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, objLinkinfo.PlayerId);
                        db.AddInParameter(dbCommand, "@LinkedPlayerID", DbType.Int64, objLinkinfo.LinkedPlayerID);
                        db.AddInParameter(dbCommand, "@LinkTypeID", DbType.Int64, objLinkinfo.LinkTypeID);
                        db.AddInParameter(dbCommand, "@active", DbType.Boolean, objLinkinfo.Active);
                        db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, objLinkinfo.LoggedInUser);
                        db.AddInParameter(dbCommand, "@source", DbType.String, objLinkinfo.Source);
                        db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, objLinkinfo.PropertyID);
                        db.AddInParameter(dbCommand, "@userId", DbType.String, objLinkinfo.LoggedInUser);
                        db.AddInParameter(dbCommand, "@authorizerID", DbType.String, objLinkinfo.LoggedInUser);
                        db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, objLinkinfo.TransactionDate);
                        dsPlayersToForward = db.ExecuteDataSet(dbCommand);
                    }

                    if (dsPlayersToForward != null && dsPlayersToForward.Tables.Count > 0)
                    {
                        transactionId = Convert.ToInt64(dsPlayersToForward.Tables[0].Rows[0][0]);
                        if (transactionId > 0)
                        {
                            results = true;
                        }
                    }
                    if (results)
                    {
                        InsertOverridingLog(string.Empty, objLinkinfo.Comment, objLinkinfo.LoggedInUser, objLinkinfo.LoggedInUser, string.Empty, string.Empty, objLinkinfo.PlayerId, objLinkinfo.PropertyID, overRideType, LOYALTY_LITE, objLinkinfo.ReasonCodeId, objLinkinfo.PasswordEntered, transactionId);
                    }

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return dsPlayersToForward;
        }


        #endregion

        #region Get

        /// <summary>
        /// Gets the status history.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        /// List&lt;StatusHistoryInfo&gt;.
        /// </returns>
        public static List<StatusHistoryInfo> getStatusHistory(long PlayerId)
        {
            List<StatusHistoryInfo> listStatus = new List<StatusHistoryInfo>();

            try
            {

                HALo.SideCar.Business.SideCarTableAdapters.usp_getTierStatusHistoryTableAdapter objgetStatusHistoryAdptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_getTierStatusHistoryTableAdapter();
                SideCar.usp_getTierStatusHistoryDataTable objStatusTbl = new SideCar.usp_getTierStatusHistoryDataTable();
                objStatusTbl.Clear();
                objStatusTbl.Rows.Clear();
                objStatusTbl.Columns.Clear();
                objgetStatusHistoryAdptr.Fill(objStatusTbl, PlayerId);

                foreach (var item in objStatusTbl)
                {
                    StatusHistoryInfo objPoint = new StatusHistoryInfo();
                    objPoint.PlayerTierHistID = DBUtil.Parse<long>(item["PlayerTierHistID"]);
                    objPoint.PlayerId = DBUtil.Parse<long>(item["PlayerId"]);
                    objPoint.UniversalPlayerId = DBUtil.Parse<string>(item["UniversalPlayerId"]);
                    objPoint.FromTier = DBUtil.Parse<string>(item["FromTier"]);
                    objPoint.ToTier = DBUtil.Parse<string>(item["ToTier"]);
                    objPoint.Date = DBUtil.Parse<string>(item["DATE"]);
                    objPoint.TransactionType = DBUtil.Parse<string>(item["TransactionType"]);
                    objPoint.Authorizer = DBUtil.Parse<string>(item["CreatedBy"]);
                    objPoint.Reason = DBUtil.Parse<string>(item["TierReason"]);
                    objPoint.LockType = DBUtil.Parse<string>(item["TierLockType"]);
                    objPoint.LockUntil = DBUtil.Parse<string>(item["LockUntil1"]);
                    objPoint.Comment = DBUtil.Parse<string>(item["Comments"]);
                    listStatus.Add(objPoint);
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }




            return listStatus;
        }

        /// <summary>
        /// Gets the tier history.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        /// List&lt;StatusHistoryInfo&gt;.
        /// </returns>
        public static List<StatusHistoryInfo> getTierHistory(long PlayerId)
        {
            List<StatusHistoryInfo> listStatus = new List<StatusHistoryInfo>();

            try
            {

                HALo.SideCar.Business.SideCarTableAdapters.USP_UC_PL_TierHist_GetTableAdapter objgetStatusHistoryAdptr = new HALo.SideCar.Business.SideCarTableAdapters.USP_UC_PL_TierHist_GetTableAdapter();
                SideCar.USP_UC_PL_TierHist_GetDataTable objStatusTbl = new SideCar.USP_UC_PL_TierHist_GetDataTable();
                objgetStatusHistoryAdptr.Fill(objStatusTbl, PlayerId);

                foreach (var item in objStatusTbl)
                {
                    StatusHistoryInfo objPoint = new StatusHistoryInfo();
                    objPoint.LockUntil = item["DATE"] == DBNull.Value ? "" : item.DATE;
                    objPoint.TransactionType = item["TransactionType"] == DBNull.Value ? "" : item.TransactionType;
                    objPoint.Authorizer = item["GiftedBy"] == DBNull.Value ? "" : item.GiftedBy;
                    objPoint.FromTier = item["PreviousTier"] == DBNull.Value ? "" : item.PreviousTier;
                    objPoint.ToTier = item["NewTier"] == DBNull.Value ? "" : item.NewTier;
                    listStatus.Add(objPoint);

                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }




            return listStatus;
        }

        #endregion

        #region GetResultForInsertion
        /// <summary>
        /// Method to check the return value of a Insertion method
        /// </summary>
        /// <param name="adapter">The adapter.</param>
        /// <param name="cmdName">Name of the command.</param>
        /// <returns>
        /// System.Nullable&lt;System.Int32&gt;.
        /// </returns>
        public static int? GetReturnValue(object adapter, string cmdName)
        {
            Type type = adapter.GetType();
            System.Reflection.PropertyInfo cmdCollectionProp = type.GetProperty("CommandCollection", BindingFlags.NonPublic | BindingFlags.Instance);

            if (cmdCollectionProp != null)
            {
                IDbCommand[] cmdCollection = (IDbCommand[])cmdCollectionProp.GetValue(adapter, null);
                int indexer = 0;
                //Search Collection for the Given Cmd
                foreach (var command in cmdCollection)
                {
                    if (command.CommandText.EndsWith(cmdName, StringComparison.OrdinalIgnoreCase))
                    {
                        //Need a second check to eliminate any ambiguity.
                        if (cmdName.Length == command.CommandText.Length ||
                            command.CommandText[command.CommandText.Length - cmdName.Length - 1] == '.')
                        {
                            //Found the Command
                            int index = command.Parameters.IndexOf("@RETURN_VALUE");
                            if (index >= 0)
                            {
                                SqlCommand sqlCommand = (SqlCommand)command;
                                object value = sqlCommand.Parameters[index].Value;
                                return value == null ? (int?)null : (int)value;
                            }
                            else
                            {
                                return null;
                            }
                        }
                    }

                    indexer++;
                }
            }
            return null;
        }
        #endregion

        /// <summary>
        /// Adjusts the length of the universal player identifier.
        /// </summary>
        /// <param name="strUnivPlayerId">The string univ player identifier.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string AdjustUniversalPlayerIdLength(string strUnivPlayerId)
        {
            string retString = strUnivPlayerId;
            string LeftPart = string.Empty;
            string RightPart = string.Empty;
            if (!string.IsNullOrEmpty(strUnivPlayerId))
            {
                LeftPart = strUnivPlayerId.Trim().Substring(0, 2);
                RightPart = strUnivPlayerId.Trim().Substring(2);
                if (RightPart.Length < 9)
                {
                    RightPart = RightPart.PadLeft(9, '0');

                }
                else if (RightPart.Length > 9)
                {
                    RightPart = RightPart.Substring(RightPart.Length - 9);
                }
                retString = LeftPart + RightPart;
            }
            return retString;
        }
        /// <summary>
        /// method for getting all the message codes and descriptions
        /// </summary>
        /// <returns>
        /// List&lt;AppMessages&gt;.
        /// </returns>
        public static List<AppMessages> getMessages()
        {

            List<AppMessages> objmessages = new List<AppMessages>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.SideCar_Messages_ListTableAdapter objstAdptr = new HALo.SideCar.Business.SideCarTableAdapters.SideCar_Messages_ListTableAdapter();
                SideCar.SideCar_Messages_ListDataTable msgTbl = new SideCar.SideCar_Messages_ListDataTable();
                objstAdptr.Fill(msgTbl, null, null);


                foreach (var item in msgTbl)
                {

                    AppMessages objmg = new AppMessages();
                    objmg.MsgCode = item["MessageCode"] == DBNull.Value ? "" : item.MessageCode;
                    objmg.MsgDesc = item["MessageDesc"] == DBNull.Value ? "" : item.MessageDesc;

                    objmessages.Add(objmg);
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objmessages;





        }

        /// <summary>
        /// Logs the event.
        /// </summary>
        /// <param name="objEvent"></param>
        /// <param name="callerMethodName"></param>
        /// <param name="FiilePath"></param>
        /// <param name="lineNumber"></param>
        public static void logEvent(EventLogInfo objEvent, [CallerMemberName] string callerMethodName = "", [CallerFilePath] string FiilePath = "", [CallerLineNumber] int lineNumber = 0)
        {
            LoggingManager.WriteInfo($"LogMessage: {objEvent.Message}, LogMethod: {objEvent.MethodName}", callerMethodName, FiilePath, lineNumber);
        }


        /// <summary>
        /// Gets the sreen definitions.
        /// </summary>
        /// <param name="spname">The spname.</param>
        /// <returns>
        /// List&lt;PageInfo&gt;.
        /// </returns>
        public static List<PageInfo> getSreenDefinitions(string spname)
        {

            ScreenScraperBL objScreenScrap = new ScreenScraperBL();
            List<PageInfo> objPageInfoList = null;
            try
            {
                objPageInfoList = objScreenScrap.GetScreenDef(spname);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objPageInfoList;
        }

        /// <summary>
        /// Gets the achievement horizon list.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int getAchievementHorizonList(long PlayerID)
        {
            int result = 0;

            int maxcount = GetAchieverMaxCount();

            try
            {
                List<AchievementHorizonInfo> AchievementHorizonInfoLst = new List<AchievementHorizonInfo>();
                try
                {
                    HALo.SideCar.Business.SideCarTableAdapters.usp_UC_PL_PersonalAchieverHorizonList_GetTableAdapter objstAdptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_PL_PersonalAchieverHorizonList_GetTableAdapter();
                    SideCar.usp_UC_PL_PersonalAchieverHorizonList_GetDataTable msgTbl = new SideCar.usp_UC_PL_PersonalAchieverHorizonList_GetDataTable();
                    msgTbl = objstAdptr.GetData(PlayerID, maxcount);

                    foreach (var item in msgTbl)
                    {

                        AchievementHorizonInfo objmg = new AchievementHorizonInfo();
                        objmg.AchieverId = item["AchieverID"] == DBNull.Value ? 0 : item.AchieverID;
                        objmg.Achievername = item["AchieverName"] == DBNull.Value ? "" : item.AchieverName;
                        objmg.Distance = item["Distance"] == DBNull.Value ? 0 : item.Distance;
                        objmg.ExpireDate = item["ExpireDate"] == DBNull.Value ? "" : Convert.ToString(item.ExpireDate);
                        objmg.Achieverdesc = item["AchieverDescription"] == DBNull.Value ? "" : item.AchieverDescription;
                        AchievementHorizonInfoLst.Add(objmg);
                    }

                }
                catch (Exception ex)
                {
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = ex.ToString();
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);
                }
                try
                {
                    HALo.SideCar.Business.SideCarTableAdapters.usp_UC_PL_ProgramAchieverHorizonList_GetTableAdapter objstAdptr2 = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_PL_ProgramAchieverHorizonList_GetTableAdapter();
                    SideCar.usp_UC_PL_ProgramAchieverHorizonList_GetDataTable msgTbl2 = new SideCar.usp_UC_PL_ProgramAchieverHorizonList_GetDataTable();
                    objstAdptr2.Fill(msgTbl2, PlayerID, maxcount);
                    foreach (var item in msgTbl2)
                    {

                        AchievementHorizonInfo objmg = new AchievementHorizonInfo();
                        objmg.AchieverId = item["AchieverID"] == DBNull.Value ? 0 : item.AchieverID;
                        objmg.Achievername = item["AchieverName"] == DBNull.Value ? "" : item.AchieverName;
                        objmg.Distance = item["Distance"] == DBNull.Value ? 0 : item.Distance;
                        objmg.ExpireDate = item["ExpireDate"] == DBNull.Value ? "" : Convert.ToString(item.ExpireDate);
                        objmg.Achieverdesc = item["AchieverDescription"] == DBNull.Value ? "" : item.AchieverDescription;
                        AchievementHorizonInfoLst.Add(objmg);
                    }
                }
                catch (Exception ex)
                {
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = ex.ToString();
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);
                }
                if (AchievementHorizonInfoLst != null && AchievementHorizonInfoLst.Count > 0)
                {
                    var least = AchievementHorizonInfoLst.Min(a => a.Distance);
                    result = (int)least;
                }

            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }


            return result;


        }

        /// <summary>
        /// Gets the achiever maximum count.
        /// </summary>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int GetAchieverMaxCount()
        {
            int AchieverMaxCount = 10;
            try
            {

                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("AchieverMaxCount");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        AchieverMaxCount = Convert.ToInt32(dt[0].ConfigValue1);


                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }
            return AchieverMaxCount;
        }
        #endregion

        #region ProxyCall
        /// <summary>
        /// The SSL enabled
        /// </summary>
        private static bool SSLEnabled = false;
        /// <summary>
        /// The SSL user identifier
        /// </summary>
        private static string SSLUserId = string.Empty;
        /// <summary>
        /// The SSL password
        /// </summary>
        private static string SSLPassword = string.Empty;
        /// <summary>
        /// Retrieves the choice credit information.
        /// </summary>
        /// <param name="objres">The objres.</param>
        /// <returns>
        /// List&lt;RedeemRoomRates&gt;.
        /// </returns>
        public static List<RedeemRoomRates> RetrieveChoiceCreditInformation(RetrieveReservationDetails objres)
        {
            //finalresult list
            List<RedeemRoomRates> resultRetrieveChoiceCreditInformation = new List<RedeemRoomRates>();

            EventLogInfo objevent = new EventLogInfo();
            objevent.MethodName = "RetrieveChoiceCreditInformation";
            objevent.Message = "SERVICE STARTED ------------------------------------------";
            logEvent(objevent);
            try
            {
                try
                {

                    string GatewayURl = "";
                    GatewayURl = getRetriveURL();

                    SeamlessShopAndBookClient objSeamlessShopAndBookClient = new SeamlessShopAndBookClient("SeamlessShopAndBookPort", GatewayURl);
                    // SeamlessShopAndBookClient objSeamlessShopAndBookClient = new SeamlessShopAndBookClient("SeamlessShopAndBookPort");

                    logEventData(LogLevel.INFO, GatewayURl.ToString());


                    SSLEnabled = getSSLEnabled();
                    if (SSLEnabled)
                    {
                        logEventData(LogLevel.INFO, GatewayURl.ToString());
                        objSeamlessShopAndBookClient.ClientCredentials.UserName.UserName = getUserID();
                        objSeamlessShopAndBookClient.ClientCredentials.UserName.Password = getPassword();

                    }


                    OTA_ReadRQ Objrequest = new OTA_ReadRQ();

                    Objrequest.UniqueID = new UniqueID_Type();

                    ///Objrequest.UniqueID.ID = objres.UniqueID;

                    if (objres.UniqueID != "")
                    {
                        Objrequest.UniqueID.ID = Convert.ToString(objres.UniqueID);
                        logEventData(LogLevel.INFO, "the UniqueID :::::::::::::::::::" + Objrequest.UniqueID.ID.ToString());
                    }
                    Objrequest.POS = new SourceType[1];
                    Objrequest.POS[0] = new SourceType();
                    Objrequest.POS[0].RequestorID = new SourceTypeRequestorID();



                    Objrequest.POS[0].RequestorID.ID = getRetriveuniqueID();

                    logEventData(LogLevel.INFO, "the request id:::::::::::::::::::" + Objrequest.POS[0].RequestorID.ID);


                    Objrequest.POS[0].RequestorID.Type = "14";


                    XmlDocument doc = new XmlDocument();
                    List<XmlElement> AnyXmlElement = new List<XmlElement>();
                    XmlElement _XmlElement = doc.CreateElement("AccountNumber");
                    _XmlElement.InnerText = objres.AccountNumber;
                    logEventData(LogLevel.INFO, "the AccountNumber :::::::::::::::::::" + objres.AccountNumber);

                    AnyXmlElement.Add(_XmlElement);

                    XmlElement _XmlElement1 = doc.CreateElement("PropertyID");
                    _XmlElement1.InnerText = objres.PropertyID;
                    logEventData(LogLevel.INFO, "the Property iD :::::::::::::::::::" + objres.PropertyID);
                    AnyXmlElement.Add(_XmlElement1);

                    XmlElement _XmlElement2 = doc.CreateElement("IncludeChoiceCredits");
                    _XmlElement2.InnerText = "true";

                    AnyXmlElement.Add(_XmlElement2);


                    //================================================================Input Log

                    objevent.Message = DateTime.Now.ToString() + "   Input string ::: UniqueID   " + Objrequest.UniqueID.ID + ":::: Request ID :::::::::" + Objrequest.POS[0].RequestorID.ID + ":::::AccountNumber    " + objres.AccountNumber + "::::PropertyId    " + objres.PropertyID + ":: choice credits Flag    " + _XmlElement2.InnerText;
                    logEvent(objevent);


                    //===========================================================End


                    //======================================================================



                    Objrequest.ReadRequests = new OTA_ReadRQReadRequests();

                    Objrequest.ReadRequests.HotelReadRequest = new OTA_ReadRQReadRequestsHotelReadRequest[1];
                    Objrequest.ReadRequests.HotelReadRequest[0] = new OTA_ReadRQReadRequestsHotelReadRequest();

                    Objrequest.ReadRequests.HotelReadRequest[0].TPA_Extensions = new TPA_ExtensionsType();

                    Objrequest.ReadRequests.HotelReadRequest[0].TPA_Extensions.Any = AnyXmlElement.ToArray<XmlElement>();


                    //OTA_ResRetrieveRS objresult = new OTA_ResRetrieveRS();
                    var objresult = objSeamlessShopAndBookClient.RetrieveReservations(new RetrieveReservations { OTA_ReadRQ = Objrequest });

                    if (objresult != null)
                    {






                        //  Console.WriteLine("Response received");
                        OTA_ResRetrieveRSReservationsList objRlist = new OTA_ResRetrieveRSReservationsList();
                        objRlist = objresult.OTA_ResRetrieveRS.ReservationsList;
                        if (objRlist != null)
                        {
                            HotelReservationType[] objType = objRlist.HotelReservation;



                            #region 1stLoop

                            if (objType != null && objType.Length > 0)
                            {

                                foreach (HotelReservationType objhotel in objType)
                                {

                                    string UniqueID = "";
                                    try
                                    {
                                        UniqueID = objhotel.UniqueID.FirstOrDefault().ID;
                                        objevent.Message = DateTime.Now.ToString() + "   Retrieved unique ID is --------------------" + UniqueID;
                                        logEvent(objevent);
                                    }
                                    catch (Exception ex)
                                    {
                                        ErrorLogInfo objErr = new ErrorLogInfo();
                                        objErr.Active = true;
                                        objErr.LogDate = DateTime.Now;
                                        objErr.LogMessage = ex.ToString() + "During retrieving Unique ID from External service resultset";
                                        objErr.LogType = MethodBase.GetCurrentMethod().Name;
                                        objErr.SourceType = LOYALTY_LITE;
                                        LogError(objErr);

                                    }
                                    //if (UniqueID != null)
                                    //{
                                    //    bool result = false;
                                    //    result = BucketRedeemHotel_ConfirmStatus(UniqueID, objres.PlayerID);
                                    //    Redeemed = result;
                                    //    //Redeem = false;

                                    //}


                                    RoomStaysTypeRoomStay[] objRes = new RoomStaysTypeRoomStay[0];
                                    objRes = objType[0].RoomStays;
                                    if (objRes != null)
                                    {
                                        RoomStayTypeRoomRates objroomrates = new RoomStayTypeRoomRates();
                                        objroomrates = objRes[0].RoomRates;

                                        if (objroomrates != null)
                                        {
                                            RoomStayTypeRoomRatesRoomRate[] objrates = objroomrates.RoomRate;
                                            //  int RoomRatCount = 0;
                                            if (objrates != null && objrates.Length > 0)
                                            {
                                                #region 2ndLoop
                                                foreach (RoomStayTypeRoomRatesRoomRate varitem in objrates)
                                                {

                                                    RateTypeRate[] objrattyperate = varitem.Rates;
                                                    if (objrattyperate.Length > 0)
                                                    {
                                                        RedeemRoomRates objRCC = new RedeemRoomRates();
                                                        objRCC.UniqueID = UniqueID;
                                                        objRCC.EffectiveDate = varitem.EffectiveDate;
                                                        objRCC.RoomTypeCode = varitem.RoomTypeCode;
                                                        objRCC.RatePlanCode = varitem.RatePlanCode;
                                                        objRCC.InvBlockCode = varitem.InvBlockCode;

                                                        objRCC.Redeemed = BucketRedeemHotel_RedemptionStatus(objres.PlayerID, objRCC.EffectiveDate, objRCC.UniqueID, objRCC.RatePlanCode, objRCC.InvBlockCode, objRCC.RoomTypeCode);


                                                        XmlElement[] tpa = objrattyperate[0].TPA_Extensions.Any;

                                                        string choicecredit;
                                                        decimal ResChoiceCred = 0;
                                                        foreach (XmlElement item in tpa)
                                                        {
                                                            switch (item.Name)
                                                            {
                                                                case "CurrentChoiceCredit":
                                                                    choicecredit = item.InnerText;
                                                                    if (choicecredit != null)
                                                                    {



                                                                        ResChoiceCred = Convert.ToDecimal(choicecredit);
                                                                        //ResChoiceCred = Convert.ToInt64(credits);
                                                                        //  cred = cred + Convert.ToDouble(choicecredit);
                                                                        logEventData(LogLevel.INFO, "the ChoiceCredits :::::::::::::::::::" + choicecredit);

                                                                    }

                                                                    break;
                                                                default:
                                                                    break;


                                                            }



                                                        }

                                                        objRCC.CurrentChoiceCredit = ResChoiceCred;
                                                        ResChoiceCred = 0;

                                                        resultRetrieveChoiceCreditInformation.Add(objRCC);

                                                    }

                                                    //objReservationRates.Add(objRedeemRoomRates);

                                                }
                                                #endregion
                                            }
                                        }



                                    }


                                }
                            }
                            else
                            {
                                objevent.Message = "Return Result set of HotelReservation  is null";
                                logEvent(objevent);

                            }
                            #endregion


                            if (resultRetrieveChoiceCreditInformation != null && resultRetrieveChoiceCreditInformation.Count > 0)
                            {
                                objevent.Message = DateTime.Now.ToString() + "   Reservation list  retrieved Successfully with items counts" + resultRetrieveChoiceCreditInformation.Count.ToString();
                                logEvent(objevent);
                            }
                            else
                            {
                                objevent.Message = DateTime.Now.ToString() + "   Reservation list  retrieved is null ";
                                logEvent(objevent);

                            }


                        }



                    }





                }
                catch (Exception ex)
                {
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = ex.ToString() + "During service access";
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);
                }


                //==========================================================================================


            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);


            }
            objevent.Message = "SERVICE ENDED ------------------------------------------";
            logEvent(objevent);
            return resultRetrieveChoiceCreditInformation;


        }

        #region FORMAT INPUT XML
        /// <summary>
        /// Formats the input XML.
        /// </summary>
        /// <param name="XML">The XML.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        private string formatInputXML(string XML)
        {
            string FormatedXML = XML;
            try
            {
                FormatedXML = FormatedXML.Replace("xmlns:pli1=\"http://www.gamingstandards.com/s2s/schemas/v1.2.6/pli\"", "");
                FormatedXML = FormatedXML.Replace("xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\"", "");
                FormatedXML = FormatedXML.Replace("xmlns:s2s=\"http://www.gamingstandards.com/s2s/schemas/v1.2.6/\"", "");
                FormatedXML = FormatedXML.Replace("xmlns:pli=\"http://services.business.mohegansun.com/v1.1.0/pli\"", "");
                FormatedXML = FormatedXML.Replace("xmlns:ms=\"http://services.business.mohegansun.com\"", "");
                FormatedXML = FormatedXML.Replace("      ", " ");
                FormatedXML = FormatedXML.Replace("c_getPlayerInfo", "pli:getPlayerInfo");
                FormatedXML = FormatedXML.Replace("validatePlayerPin1", "validatePlayerPin");
            }
            catch
            {
            }

            if (FormatedXML.Contains("pli:getPlayerInfo"))
            {
                FormatedXML = "<pli:getPlayerInfo>" + FormatedXML + "</pli:getPlayerInfo>";
            }
            return FormatedXML;
        }
        #endregion

        #region GET SECURITY HEADER
        /// <summary>
        /// Gets the security header tags.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        private string getSecurityHeaderTags()
        {
            StringBuilder Header = new StringBuilder();
            Header.Append("<soapenv:Header>");
            Header.Append("<wsse:Security xmlns:wsse=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd\" xmlns:wsu=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd\">");
            Header.Append("<wsse:UsernameToken wsu:Id=\"UsernameToken-2\">");
            Header.Append("<wsse:Username>" + ATILoyaltyLiteDataAccess.SSLUserId + "</wsse:Username>");
            Header.Append("<wsse:Password Type=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText\">" + ATILoyaltyLiteDataAccess.SSLPassword + "</wsse:Password>");
            Header.Append("</wsse:UsernameToken>");
            Header.Append("</wsse:Security>");
            Header.Append("</soapenv:Header>");
            return Header.ToString();
        }
        #endregion

        #region GET HEADER TAGS
        /// <summary>
        /// The name space
        /// </summary>
        private string NameSpace = string.Empty;
        /// <summary>
        /// Gets the header tags.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        private string getHeaderTags()
        {
            string HeaderTags = string.Empty;
            switch (this.NameSpace)
            {
                case "pli":
                    HeaderTags = "<soapenv:Envelope xmlns:s2s=\"http://www.gamingstandards.com/s2s/schemas/v1.2.6/\"  xmlns:pli=\"http://services.business.mohegansun.com/v1.1.0/pli\" xmlns:pli1=\"http://www.gamingstandards.com/s2s/schemas/v1.2.6/pli\" xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:ms=\"http://services.business.mohegansun.com\">";
                    break;
            }
            return HeaderTags;
        }
        #endregion

        /// <summary>
        /// Enum LogLevel
        /// </summary>
        public enum LogLevel
        {
            /// <summary>
            /// The critical
            /// </summary>
            CRITICAL = 1,
            /// <summary>
            /// The error
            /// </summary>
            ERROR = 2,
            /// <summary>
            /// The warn
            /// </summary>
            WARN = 3,
            /// <summary>
            /// The information
            /// </summary>
            INFO = 4,
            /// <summary>
            /// The debug
            /// </summary>
            DEBUG = 5,
            /// <summary>
            /// All
            /// </summary>
            ALL = 6,

        };
        /// <summary>
        /// Logs the event data.
        /// </summary>
        /// <param name="logLevel"></param>
        /// <param name="description"></param>
        /// <param name="callerMethodName"></param>
        /// <param name="FiilePath"></param>
        /// <param name="lineNumber"></param>
        public static void logEventData(LogLevel logLevel, string description, [CallerMemberName] string callerMethodName = "", [CallerFilePath] string FiilePath = "", [CallerLineNumber] int lineNumber = 0)
        {
            switch (logLevel)
            {
                case LogLevel.ERROR:
                case LogLevel.CRITICAL:
                    {
                        LoggingManager.WriteError(description, callerMethodName, FiilePath, lineNumber);
                    }
                    break;
                case LogLevel.INFO:
                    {
                        LoggingManager.WriteInfo(description, callerMethodName, FiilePath, lineNumber);
                    }
                    break;
                case LogLevel.WARN:
                    {
                        LoggingManager.WriteWarning(description, callerMethodName, FiilePath, lineNumber);
                    }
                    break;
                default:
                    {
                        LoggingManager.WriteDebug(description, callerMethodName, FiilePath, lineNumber);
                    }
                    break;
            }
        }
        #endregion

        /// <summary>
        /// Gets the retriveunique identifier.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns> 
        public static string getRetriveuniqueID()
        {
            string corpprop = "";
            try
            {

                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("RequestorID");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        corpprop = Convert.ToString(dt[0].ConfigValue1);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }
            return corpprop;
        }
        /// <summary>
        /// Gets the retrive URL.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string getRetriveURL()
        {
            string corpprop = "";
            try
            {

                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("ReservationServiceHost");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        corpprop = Convert.ToString(dt[0].ConfigValue1);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);


            }
            return corpprop;
        }
        /// <summary>
        /// Gets the SSL enabled.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool getSSLEnabled()
        {
            string corpprop = "";
            bool result = false;
            try
            {

                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("SSLEnabled");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        corpprop = Convert.ToString(dt[0].ConfigValue1);
                    }
                }


                if (corpprop == "Y")
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);


            }
            return result;
        }
        /// <summary>
        /// Gets the user identifier.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string getUserID()
        {
            string corpprop = "";
            try
            {

                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("GatewaySSLUserID");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        corpprop = Convert.ToString(dt[0].ConfigValue1);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);


            }
            return corpprop;
        }
        /// <summary>
        /// Gets the password.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string getPassword()
        {
            string corpprop = "";
            try
            {

                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("GatewaySSLPassword");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        corpprop = Convert.ToString(dt[0].ConfigValue1);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);


            }
            return corpprop;
        }
        /// <summary>
        /// Gets the transaction type identifier.
        /// </summary>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long getTransactionTypeID()
        {
            long TransactionTypeID = 0;
            string result = "";
            try
            {

                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("SideCar_AdjustChoiceCredits");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        result = Convert.ToString(dt[0].ConfigValue1);
                        TransactionTypeID = Convert.ToInt64(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);


            }
            return TransactionTypeID;
        }
        /// <summary>
        /// Gets the transaction type identifier redeem.
        /// </summary>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long getTransactionTypeIDRedeem()
        {
            long TransactionTypeID = 0;
            string result = "";
            try
            {

                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("SideCar_ChoiceCreditsRedeem");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        result = Convert.ToString(dt[0].ConfigValue1);
                        TransactionTypeID = Convert.ToInt64(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);


            }
            return TransactionTypeID;
        }

        /// <summary>
        /// Function to check the Presence of reservation in redeem choice credits
        /// </summary>
        /// <param name="Reservation">The reservation.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool BucketRedeemHotel_ConfirmStatus(string Reservation, long PlayerID)
        {
            EventLogInfo objevent = new EventLogInfo();
            objevent.MethodName = "BucketRedeemHotel_ConfirmStatus";
            objevent.Message = "Checking initiated for  BucketRedeemHotel_ConfirmStatus";
            logEvent(objevent);
            bool Result = false;

            if (Reservation != null || PlayerID != 0)
            {
                try
                {
                    HALo.SideCar.Business.SideCarTableAdapters.USP_UC_PL_BucketRedeemHotel_ConfirmStatusTableAdapter objgetStatusHistoryAdptr = new HALo.SideCar.Business.SideCarTableAdapters.USP_UC_PL_BucketRedeemHotel_ConfirmStatusTableAdapter();
                    SideCar.USP_UC_PL_BucketRedeemHotel_ConfirmStatusDataTable objStatusTbl = new SideCar.USP_UC_PL_BucketRedeemHotel_ConfirmStatusDataTable();
                    objgetStatusHistoryAdptr.Fill(objStatusTbl, Reservation, PlayerID);

                    foreach (var item in objStatusTbl)
                    {
                        Result = item["Result"] == DBNull.Value ? false : item.Result;

                    }

                }
                catch (Exception ex)
                {
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = ex.ToString();
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);
                }
            }
            else
            {
                EventLogInfo objevent2 = new EventLogInfo();
                objevent2.MethodName = "BucketRedeemHotel_ConfirmStatus";
                objevent2.Message = "  BucketRedeemHotel_ConfirmStatus Result of  " + Reservation + " ::::::::::::: is" + Result.ToString();
                logEvent(objevent2);


            }
            EventLogInfo objevent1 = new EventLogInfo();
            objevent1.MethodName = "BucketRedeemHotel_ConfirmStatus";
            objevent1.Message = "  BucketRedeemHotel_ConfirmStatus Result of  " + Reservation + " ::::::::::::: is" + Result.ToString();
            logEvent(objevent1);
            return Result;

        }

        /// <summary>
        /// Gets the ati screen definition.
        /// </summary>
        /// <returns>
        /// List&lt;ATIScreenDef&gt;.
        /// </returns>
        public static List<ATIScreenDef> getATIScreenDef()
        {
            List<ATIScreenDef> objATIScreenDef = new List<ATIScreenDef>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.UC_X_ATIScreenDef_getActiveTableAdapter objAdptr = new HALo.SideCar.Business.SideCarTableAdapters.UC_X_ATIScreenDef_getActiveTableAdapter();
                SideCar.UC_X_ATIScreenDef_getActiveDataTable objADTble = new SideCar.UC_X_ATIScreenDef_getActiveDataTable();
                objAdptr.Fill(objADTble);

                foreach (var item in objADTble)
                {
                    ATIScreenDef objInfo = new ATIScreenDef();
                    objInfo.ATIScreenDefid = item.ATIScreenDefid;
                    objInfo.ProcessName = item["ProcessName"] == DBNull.Value ? "" : item.ProcessName;
                    objInfo.ParentWindowTitle = item["ParentWindowTitle"] == DBNull.Value ? "" : item.ParentWindowTitle;
                    objInfo.PlayerIDRegEx = item["PlayerIDRegEx"] == DBNull.Value ? "" : item.PlayerIDRegEx;
                    objInfo.ClassName = item["ClassName"] == DBNull.Value ? "" : item.ClassName;
                    objInfo.WindowRoute = item["WindowRoute"] == DBNull.Value ? "" : item.WindowRoute;
                    objATIScreenDef.Add(objInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objATIScreenDef;
        }

        /// <summary>
        /// Gets the display name of the bucket.
        /// </summary>
        /// <returns>
        /// List&lt;BucketDisplayName&gt;.
        /// </returns>
        public static List<BucketDisplayName> GetBucketDisplayName()
        {
            List<BucketDisplayName> objBucketNames = new List<BucketDisplayName>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_BucketDisplayName_GetTableAdapter objAdptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_BucketDisplayName_GetTableAdapter();
                SideCar.usp_UC_X_BucketDisplayName_GetDataTable objADTble = new SideCar.usp_UC_X_BucketDisplayName_GetDataTable();
                objAdptr.Fill(objADTble, null);

                foreach (var item in objADTble)
                {
                    BucketDisplayName objBucketName = new BucketDisplayName();
                    objBucketName.ID = item["ID"] == DBNull.Value ? 0 : item.ID;
                    objBucketName.BucketTypeID = item["BucketTypeID"] == DBNull.Value ? 0 : item.BucketTypeID;
                    objBucketName.BucketName = item[NAME] == DBNull.Value ? "" : item.Name;
                    objBucketName.Description = item["Desc"] == DBNull.Value ? "" : item.Desc;
                    objBucketName.BucketTypeName = item["BucketTypeName"] == DBNull.Value ? "" : item.BucketTypeName;
                    objBucketName.Presentation = item["Presentation"] == DBNull.Value ? "" : item.Presentation;
                    objBucketName.Rounding = item["Rounding"] == DBNull.Value ? "" : item.Rounding;
                    objBucketName.Precision = item["Precision"] == DBNull.Value ? 2 : item.Precision;
                    objBucketNames.Add(objBucketName);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objBucketNames;
        }

        /// <summary>
        /// Buckets the redeem hotel redemption status.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="dateres">The dateres.</param>
        /// <param name="reservationId">The reservation identifier.</param>
        /// <param name="rateplancode">The rateplancode.</param>
        /// <param name="invBlockCode">The inv block code.</param>
        /// <param name="roomTypeCode">The room type code.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        private static bool BucketRedeemHotel_RedemptionStatus(long PlayerID, DateTime dateres, string reservationId, string rateplancode, string invBlockCode, string roomTypeCode)
        {

            EventLogInfo objevent = new EventLogInfo();
            objevent.MethodName = "BucketRedeemHotel_RedemptionStatus";
            objevent.Message = DateTime.Now.ToString() + "   Checking whether the Reservation ID is redeemed For PlayerID" + PlayerID.ToString() + "--ReservationID --" + reservationId.ToString() + "--Date--" + dateres.ToString();
            logEvent(objevent);


            bool Status = false;
            int result = 0;
            try
            {

                SideCar.USP_UC_PL_BucketRedeemDetailHotel_RedemptionStatusDataTable objtble = new SideCar.USP_UC_PL_BucketRedeemDetailHotel_RedemptionStatusDataTable();
                HALo.SideCar.Business.SideCarTableAdapters.USP_UC_PL_BucketRedeemDetailHotel_RedemptionStatusTableAdapter objadptr = new USP_UC_PL_BucketRedeemDetailHotel_RedemptionStatusTableAdapter();
                objadptr.Fill(objtble, PlayerID, dateres, reservationId, rateplancode, invBlockCode, roomTypeCode);
                foreach (var item in objtble)
                {
                    result = item["Redeemed"] == DBNull.Value ? 0 : item.Redeemed;

                }
                if (result > 0)
                {
                    Status = true;
                    objevent.Message = DateTime.Now.ToString() + "   RedeemStatus " + Status.ToString() + "-- For player ID" + PlayerID.ToString() + " and Reservation ID" + reservationId.ToString();
                    logEvent(objevent);

                }



            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);


            }
            return Status;


        }

        /// <summary>
        /// Gets the display name of the tier.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string getTierDisplayName()
        {
            string tierDisplayName = string.Empty;

            try
            {
                SideCar.USP_UC_X_Config_GetDataTable dt = null;

                dt = getConfigvalues("TierDisplayName");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        tierDisplayName = dt[0].ConfigValue1;
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }


            return tierDisplayName;
        }

        /// <summary>
        /// Gets the comment priority.
        /// </summary>
        /// <returns>
        /// List&lt;CommentPriority&gt;.
        /// </returns>
        public static List<CommentPriority> GetCommentPriority()
        {
            List<CommentPriority> objCommentPriorities = new List<CommentPriority>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_CommentPriority_GetAllTableAdapter objAdptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_CommentPriority_GetAllTableAdapter();
                SideCar.usp_UC_X_CommentPriority_GetAllDataTable objADTble = new SideCar.usp_UC_X_CommentPriority_GetAllDataTable();
                objAdptr.Fill(objADTble, null, null, null, null, null, null, null, null, null);

                foreach (var item in objADTble)
                {
                    CommentPriority objCommentPriority = new CommentPriority();
                    objCommentPriority.ID = item["ID"] == DBNull.Value ? 0 : item.ID;
                    objCommentPriority.Name = item[NAME] == DBNull.Value ? "" : item.Name;
                    objCommentPriority.Description = item["Description"] == DBNull.Value ? "" : item.Description;
                    objCommentPriority.SortOrder = item["SortOrder"] == DBNull.Value ? 0 : item.SortOrder;
                    objCommentPriority.Active = item["Active"] == DBNull.Value ? false : item.Active;
                    objCommentPriority.CreatedBy = item["CreatedBy"] == DBNull.Value ? "" : item.CreatedBy;
                    objCommentPriority.CreatedDate = item["CreatedDate"] == DBNull.Value ? DateTime.MinValue : item.CreatedDate;
                    objCommentPriority.UpdatedBy = item["UpdatedBy"] == DBNull.Value ? "" : item.UpdatedBy;
                    objCommentPriority.UpdatedDate = item["UpdatedDate"] == DBNull.Value ? DateTime.MinValue : item.UpdatedDate;
                    objCommentPriorities.Add(objCommentPriority);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objCommentPriorities;
        }

        /// <summary>
        /// Gets the comment types.
        /// </summary>
        /// <returns>
        /// List&lt;CommentType&gt;.
        /// </returns>
        public static List<CommentType> GetCommentTypes()
        {
            List<CommentType> result = new List<CommentType>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("dbo.usp_X_CommentType_GetAll");

                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        CommentType ct = new CommentType();

                        ct.ID = DataParser.GetSafeLong(reader, "ID", 0);
                        ct.Name = DataParser.GetSafeString(reader, NAME, string.Empty);
                        ct.Description = DataParser.GetSafeString(reader, "Description", string.Empty);
                        ct.HasOwner = DataParser.GetSafeBool(reader, "HasOwner", false);
                        ct.HasDueDate = DataParser.GetSafeBool(reader, "HasDueDate", false);
                        ct.Active = DataParser.GetSafeBool(reader, "Active", false);
                        ct.CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty);
                        ct.CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.MinValue);
                        ct.UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty);
                        ct.UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.MinValue);

                        result.Add(ct);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the ad group department xref.
        /// </summary>
        /// <param name="ADGroupIds">The ad group ids.</param>
        /// <returns>
        /// List&lt;ADGroupDepartmentXref&gt;.
        /// </returns>
        public static List<ADGroupDepartmentXref> GetADGroupDepartmentXref(string ADGroupIds)
        {
            List<ADGroupDepartmentXref> objADGroupDepartmentXrefs = new List<ADGroupDepartmentXref>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.USP_UC_X_ADGroupDepartmentXref_GetTableAdapter objAdptr = new HALo.SideCar.Business.SideCarTableAdapters.USP_UC_X_ADGroupDepartmentXref_GetTableAdapter();
                SideCar.USP_UC_X_ADGroupDepartmentXref_GetDataTable objADTble = new SideCar.USP_UC_X_ADGroupDepartmentXref_GetDataTable();
                objAdptr.Fill(objADTble, ADGroupIds, null);

                foreach (var item in objADTble)
                {
                    ADGroupDepartmentXref objADGroupDepartmentXref = new ADGroupDepartmentXref();
                    objADGroupDepartmentXref.DepartmentID = item["DepartmentID"] == DBNull.Value ? 0 : item.DepartmentID;
                    objADGroupDepartmentXref.Name = item[NAME] == DBNull.Value ? "" : item.Name;

                    objADGroupDepartmentXrefs.Add(objADGroupDepartmentXref);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objADGroupDepartmentXrefs;
        }

        /// <summary>
        /// Gets the comment.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="adGroupIDs">The ad group i ds.</param>
        /// <param name="user">The user.</param>
        /// <returns>
        /// List&lt;Comment&gt;.
        /// </returns>
        public static List<Comment> GetComment(long PlayerId, string adGroupIDs, string user)
        {
            List<Comment> objComments = new List<Comment>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_PL_Comment_GetActiveTableAdapter objAdptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_PL_Comment_GetActiveTableAdapter();
                SideCar.usp_UC_PL_Comment_GetActiveDataTable objADTble = new SideCar.usp_UC_PL_Comment_GetActiveDataTable();
                objAdptr.Fill(objADTble, PlayerId, adGroupIDs, user, "SIDECAR");

                foreach (var item in objADTble)
                {
                    Comment objComment = new Comment();
                    objComment.ID = item["ID"] == DBNull.Value ? 0 : item.ID;
                    objComment.PriorityID = item["PriorityID"] == DBNull.Value ? 0 : item.PriorityID;
                    objComment.DepartmentID = item["DepartmentID"] == DBNull.Value ? 0 : item.DepartmentID;
                    objComment.PropertyID = item["PropertyID"] == DBNull.Value ? 0 : item.PropertyID;
                    objComment.PlayerID = item["PlayerID"] == DBNull.Value ? 0 : item.PlayerID;
                    objComment.ExpireDate = item["ExpireDate"] == DBNull.Value ? DateTime.MinValue : item.ExpireDate;
                    objComment.CreatedBy = item["CreatedBy"] == DBNull.Value ? "" : item.CreatedBy;
                    objComment.CreatedDate = item["CreatedDate"] == DBNull.Value ? DateTime.MinValue : item.CreatedDate;
                    objComment.UpdatedBy = item["UpdatedBy"] == DBNull.Value ? "" : item.UpdatedBy;
                    objComment.UpdatedDate = item["UpdatedDate"] == DBNull.Value ? DateTime.MinValue : item.UpdatedDate;
                    objComment.Active = item["Active"] == DBNull.Value ? false : item.Active;
                    objComment.Preview = item["Preview"] == DBNull.Value ? "" : item.Preview;
                    objComment.TopPriority = item["TopPriority"] == DBNull.Value ? 0 : item.TopPriority;
                    objComment.CommentType = item["CommentType"] == DBNull.Value ? 0 : item.CommentType;
                    objComment.TypeDueDate = item["TypeDueDate"] == DBNull.Value ? (DateTime?)null : item.TypeDueDate;
                    objComment.TypeOwner = item["TypeOwner"] == DBNull.Value ? null : item.TypeOwner;
                    objComments.Add(objComment);

                    objComment.CommentEntry = GetCommentEntry(objComment.ID);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objComments;
        }

        /// <summary>
        /// Gets the comment entry.
        /// </summary>
        /// <param name="commentID">The comment identifier.</param>
        /// <returns>
        /// List&lt;CommentEntry&gt;.
        /// </returns>
        public static List<CommentEntry> GetCommentEntry(long commentID)
        {
            List<CommentEntry> objCommentEntries = new List<CommentEntry>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_PL_CommentEntry_GetByCommentTableAdapter objAdptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_PL_CommentEntry_GetByCommentTableAdapter();
                SideCar.usp_UC_PL_CommentEntry_GetByCommentDataTable objADTble = new SideCar.usp_UC_PL_CommentEntry_GetByCommentDataTable();
                objAdptr.Fill(objADTble, commentID);

                foreach (var item in objADTble)
                {
                    CommentEntry objCommentEntry = new CommentEntry();
                    objCommentEntry.ID = item["ID"] == DBNull.Value ? 0 : item.ID;
                    objCommentEntry.CommentID = item["CommentID"] == DBNull.Value ? 0 : item.CommentID;
                    objCommentEntry.CommentEntryDate = item["CommentEntryDate"] == DBNull.Value ? DateTime.MinValue : item.CommentEntryDate;
                    objCommentEntry.User = item["User"] == DBNull.Value ? "" : item.User;
                    objCommentEntry.Edited = item["Edited"] == DBNull.Value ? false : item.Edited;
                    objCommentEntry.Comment = item["Comment"] == DBNull.Value ? "" : item.Comment;
                    objCommentEntry.Active = item["Active"] == DBNull.Value ? false : item.Active;
                    objCommentEntry.CreatedBy = item["CreatedBy"] == DBNull.Value ? "" : item.CreatedBy;
                    objCommentEntry.CreatedDate = item["CreatedDate"] == DBNull.Value ? DateTime.MinValue : item.CreatedDate;
                    objCommentEntry.UpdatedBy = item["UpdatedBy"] == DBNull.Value ? "" : item.UpdatedBy;
                    objCommentEntry.UpdatedDate = item["UpdatedDate"] == DBNull.Value ? DateTime.MinValue : item.UpdatedDate;
                    objCommentEntry.IsOriginalComment = item["IsOriginalComment"] == DBNull.Value ? false : item.IsOriginalComment;
                    objCommentEntry.CommentType = item["CommentType"] == DBNull.Value ? 0 : item.CommentType;
                    objCommentEntry.TypeDueDate = item["TypeDueDate"] == DBNull.Value ? (DateTime?)null : item.TypeDueDate;
                    objCommentEntry.TypeOwner = item["TypeOwner"] == DBNull.Value ? null : item.TypeOwner;
                    objCommentEntries.Add(objCommentEntry);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objCommentEntries;
        }

        public static DataSet InsertComment(Comment objComment)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Comment_Create");
            db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, objComment.ExpireDate);
            if (objComment.PriorityID > 0)
                db.AddInParameter(dbCommand, "@PriorityID", DbType.Int64, objComment.PriorityID);
            if (objComment.DepartmentID > 0)
                db.AddInParameter(dbCommand, "@DepartmentID", DbType.Int64, objComment.DepartmentID);
            if (objComment.PropertyID > 0)
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, objComment.PropertyID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, objComment.PlayerID);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, objComment.CreatedBy);
            db.AddInParameter(dbCommand, "@User", DbType.AnsiString, objComment.User);
            db.AddInParameter(dbCommand, "@Comment", DbType.AnsiString, objComment.Comments);
            if (objComment.CommentType.HasValue)
                db.AddInParameter(dbCommand, "@CommentType", DbType.Int64, objComment.CommentType.Value);
            if (objComment.TypeDueDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@TypeDueDate", DbType.DateTime, objComment.TypeDueDate);
            db.AddInParameter(dbCommand, "@TypeOwner", DbType.String, objComment.TypeOwner);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    ds = db.ExecuteDataSet(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ds = null;
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;

        }

        /// <summary>
        /// Inserts the comment entry.
        /// </summary>
        /// <param name="objCommentEntry">The object comment entry.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static DataSet InsertCommentEntry(CommentEntry objCommentEntry)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_CommentEntry_Insert");
            _db.AddInParameter(dbCommand, "@CommentID", DbType.Int64, objCommentEntry.CommentID);
            _db.AddInParameter(dbCommand, "@Comment", DbType.AnsiString, objCommentEntry.Comment);
            _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, objCommentEntry.CreatedBy);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    ds = _db.ExecuteDataSet(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ds = null;
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Inserts the comment audit log.
        /// </summary>
        /// <param name="objCommentAuditLog">The object comment audit log.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool InsertCommentAuditLog(CommentAuditLog objCommentAuditLog)
        {
            bool mresult = false;
            try
            {

                HALo.SideCar.Business.SideCarTableAdapters.QueriesTableAdapter objCommentAdptr = new HALo.SideCar.Business.SideCarTableAdapters.QueriesTableAdapter();
                objCommentAdptr.usp_UC_X_CommentAuditLog_Insert(objCommentAuditLog.CommentID, objCommentAuditLog.AuditDate, objCommentAuditLog.User, objCommentAuditLog.Location, objCommentAuditLog.ViewActionID);

                int? result = GetReturnValue(objCommentAdptr, "usp_UC_X_CommentAuditLog_Insert");
                if (!result.HasValue || result.Value < 0)
                {
                    mresult = false;
                }
                else
                {
                    mresult = true;
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);


            }
            return mresult;



        }

        public static DataSet UpdateComment(Comment comment, CommentEntry commentEntry)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_Comment_Update");
            _db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, comment.ExpireDate);
            _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, comment.UpdatedDate);
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, comment.ID);
            _db.AddInParameter(dbCommand, "@CommentType", DbType.Int64, comment.CommentType.Value);
            _db.AddInParameter(dbCommand, "@TypeDueDate", DbType.DateTime, comment.TypeDueDate);
            _db.AddInParameter(dbCommand, "@TypeOwner", DbType.String, comment.TypeOwner);
            if (comment.PriorityID > 0)
                _db.AddInParameter(dbCommand, "@PriorityID", DbType.Int64, comment.PriorityID);
            if (comment.DepartmentID > 0)
                _db.AddInParameter(dbCommand, "@DepartmentID", DbType.Int64, comment.DepartmentID);
            if (comment.PropertyID > 0)
                _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, comment.PropertyID);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, comment.UpdatedBy);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, comment.Active);
            _db.AddInParameter(dbCommand, "@CommentEntryID", DbType.Int64, commentEntry.ID);
            _db.AddInParameter(dbCommand, "@User", DbType.AnsiString, comment.User);
            _db.AddInParameter(dbCommand, "@Comment", DbType.AnsiString, commentEntry.Comment);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    ds = _db.ExecuteDataSet(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ds = null;
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }
            return ds;

        }

        /// <summary>
        /// Updates the comment entry.
        /// </summary>
        /// <param name="objCommentEntry">The object comment entry.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static DataSet UpdateCommentEntry(CommentEntry commententry)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_CommentEntry_Update");
            _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, commententry.UpdatedDate);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, commententry.Active);
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, commententry.ID);
            _db.AddInParameter(dbCommand, "@CommentID", DbType.Int64, commententry.CommentID);
            _db.AddInParameter(dbCommand, "@Comment", DbType.AnsiString, commententry.Comment);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, commententry.UpdatedBy);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    ds = _db.ExecuteDataSet(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ds = null;
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Inserts the interest ins and update.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="interestList">The interest list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool InsertInterest_InsAndUpdate(long PlayerId, string interestList, string updatedBy)
        {
            bool mresult = false;
            try
            {

                HALo.SideCar.Business.SideCarTableAdapters.QueriesTableAdapter objCommentAdptr = new HALo.SideCar.Business.SideCarTableAdapters.QueriesTableAdapter();
                objCommentAdptr.USP_UC_PL_Interest_InsAndUpdate(PlayerId, interestList, updatedBy);
                int? result = GetReturnValue(objCommentAdptr, "USP_UC_PL_Interest_InsAndUpdate");
                if (!result.HasValue || result.Value < 0)
                {
                    mresult = false;
                }
                else
                {
                    mresult = true;
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);


            }
            return mresult;
        }

        /// <summary>
        /// Gets the player selected interest.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.Interest&gt;.
        /// </returns>
        public static List<ATI.Loyalty.Lite.Entity.Interest> GetPlayerSelectedInterest(long playerID)
        {
            List<ATI.Loyalty.Lite.Entity.Interest> objPlayerInterests = new List<ATI.Loyalty.Lite.Entity.Interest>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_Interest_GetSelectedTableAdapter objAdptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_Interest_GetSelectedTableAdapter();
                SideCar.usp_UC_X_Interest_GetSelectedDataTable objADTble = new SideCar.usp_UC_X_Interest_GetSelectedDataTable();
                objAdptr.Fill(objADTble, playerID);

                foreach (var item in objADTble)
                {
                    ATI.Loyalty.Lite.Entity.Interest objPlayerInterest = new ATI.Loyalty.Lite.Entity.Interest();
                    objPlayerInterest.ID = item["ID"] == DBNull.Value ? 0 : item.ID;
                    objPlayerInterest.InterestCategoryID = item["InterestCategoryID"] == DBNull.Value ? 0 : item.InterestCategoryID;
                    objPlayerInterest.Name = item[NAME] == DBNull.Value ? "" : item.Name;
                    objPlayerInterest.Active = item["Active"] == DBNull.Value ? false : item.Active;
                    objPlayerInterests.Add(objPlayerInterest);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objPlayerInterests;
        }

        /// <summary>
        /// Gets the player un selected interest.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        /// List&lt;Entity.Interest&gt;.
        /// </returns>
        public static List<ATI.Loyalty.Lite.Entity.Interest> GetPlayerUnSelectedInterest(long playerID)
        {
            List<ATI.Loyalty.Lite.Entity.Interest> objPlayerInterests = new List<ATI.Loyalty.Lite.Entity.Interest>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_Interest_GetUnSelectedTableAdapter objAdptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_Interest_GetUnSelectedTableAdapter();
                SideCar.usp_UC_X_Interest_GetUnSelectedDataTable objADTble = new SideCar.usp_UC_X_Interest_GetUnSelectedDataTable();
                objAdptr.Fill(objADTble, playerID);

                foreach (var item in objADTble)
                {
                    ATI.Loyalty.Lite.Entity.Interest objPlayerInterest = new ATI.Loyalty.Lite.Entity.Interest();
                    objPlayerInterest.ID = item["ID"] == DBNull.Value ? 0 : item.ID;
                    objPlayerInterest.InterestCategoryID = item["InterestCategoryID"] == DBNull.Value ? 0 : item.InterestCategoryID;
                    objPlayerInterest.Name = item[NAME] == DBNull.Value ? "" : item.Name;
                    objPlayerInterest.Active = item["Active"] == DBNull.Value ? false : item.Active;
                    objPlayerInterests.Add(objPlayerInterest);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objPlayerInterests;
        }

        /// <summary>
        /// Gets the player hosts by player identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// List&lt;PlayerHost&gt;.
        /// </returns>
        public static List<PlayerHost> GetPlayerHostsByPlayerId(long playerId)
        {
            List<PlayerHost> playerHosts = new List<PlayerHost>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.USP_UC_PL_PlayerHost_GetByPlayerIDTableAdapter objAdptr = new HALo.SideCar.Business.SideCarTableAdapters.USP_UC_PL_PlayerHost_GetByPlayerIDTableAdapter();
                SideCar.USP_UC_PL_PlayerHost_GetByPlayerIDDataTable objADTble = new SideCar.USP_UC_PL_PlayerHost_GetByPlayerIDDataTable();

                objAdptr.Fill(objADTble, playerId);

                foreach (var item in objADTble)
                {


                    PlayerHost objPlayerHost = new PlayerHost();
                    objPlayerHost.HostId = item["ID"] == DBNull.Value ? 0 : (int)item.ID;
                    objPlayerHost.HostFirstName = item["FirstName"] == DBNull.Value ? "" : item.FirstName;
                    objPlayerHost.HostType = item["HostType"] == DBNull.Value ? "" : item.HostType;
                    objPlayerHost.HostLocation = item["Location"] == DBNull.Value ? "" : item.Location;
                    objPlayerHost.HostPropertyId = item["PropertyID"] == DBNull.Value ? 0 : item.PropertyID;
                    objPlayerHost.HostTypeId = item["HostTypeID"] == DBNull.Value ? 0 : item.HostTypeID;
                    objPlayerHost.IsPrimary = item["IsPrimary"] == DBNull.Value ? false : item.IsPrimary;
                    objPlayerHost.CurrentStatus = item["IsPrimary"] == DBNull.Value ? false : item.IsPrimary;
                    playerHosts.Add(objPlayerHost);
                }
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return playerHosts;
            }

            return playerHosts;
        }

        /// <summary>
        /// Saving Player's primary host per host type
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="userId"></param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="playerHosts"></param>
        /// <returns></returns>
        public static long PlayerHostDetail_Primary_Update(long playerId, string userId, long? sourcePropertyID, List<PlayerHost> playerHosts)
        {
            var dtPrimaryHosts = new DataTable();
            dtPrimaryHosts.Columns.Add("HostTypeId", typeof(long));
            dtPrimaryHosts.Columns.Add("HostId", typeof(long));
            foreach (PlayerHost obj in playerHosts)
            {
                dtPrimaryHosts.Rows.Add(obj.HostTypeId, obj.HostId);
            }

            long returnResult = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PlayerHostDetail_Primary_Update);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@Source", DbType.String, LOYALTY_LITE);
            db.AddInParameter(dbCommand, "@SourcePropertyID", DbType.Int64, sourcePropertyID);
            db.AddInParameter(dbCommand, "@UserID", DbType.String, userId);
            db.AddInParameter(dbCommand, "@tvpPrimaryHosts", SqlDbType.Structured, dtPrimaryHosts);
            try
            {
                var obj = long.TryParse(Convert.ToString(db.ExecuteScalar(dbCommand)), out returnResult);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return returnResult;
            }
            return returnResult;
        }

        /// <summary>
        /// Gets the player host detail by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// PlayerHostDetail.
        /// </returns>
        public static PlayerHostDetail GetPlayerHostDetailById(long id)
        {
            PlayerHostDetail playerHostDetail = new PlayerHostDetail();

            HALo.SideCar.Business.SideCarTableAdapters.usp_UC_H_Host_GetByHostIDTableAdapter adptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_H_Host_GetByHostIDTableAdapter();
            SideCar.usp_UC_H_Host_GetByHostIDDataTable dt = new SideCar.usp_UC_H_Host_GetByHostIDDataTable();

            try
            {
                adptr.Fill(dt, id);
                if (dt.Count > 0)
                {
                    PlayerHost playerHost = new PlayerHost { HostFirstName = dt[0].FirstName, HostType = dt[0].HostType };

                    playerHostDetail.PlayerHost = playerHost;
                    playerHostDetail.MiddleName = dt[0].MiddleName;
                    playerHostDetail.LastName = dt[0].LastName;
                    playerHostDetail.Description = dt[0].Description;
                    playerHostDetail.Url = dt[0].URL;
                    playerHostDetail.MobileNumber = dt[0].MobileTelephone;
                    playerHostDetail.OfficeTelephoneNumber = dt[0].OfficeTelephone;
                    playerHostDetail.Extension = dt[0].OfficeTelephoneExtension;
                    playerHostDetail.Email = dt[0].Email;
                    playerHostDetail.Photo = dt[0].Photo;
                }
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return playerHostDetail;
        }

        /// <summary>
        /// Gets the exclusion plan detail.
        /// </summary>
        /// <param name="ExclusionPlanId">The exclusion plan identifier.</param>
        /// <returns></returns>
        public static DataSet GetExclusionPlanDetail(long? ExclusionPlanId)
        {
            DataSet dsExclusion = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ExclusionPlan_GetbyExclusionID");
            if (ExclusionPlanId != null)
                db.AddInParameter(dbCommand, "@ExclusionID", DbType.Int64, ExclusionPlanId);
            try
            {
                dsExclusion = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception)
            {
            }

            return dsExclusion;
        }
        /// <summary>
        /// Usps the uc l override log login result.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        public static void USP_UC_L_OverrideLog_LoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogout = false)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(OVERRIDELOG_INSERT_PROC);
            try
            {
                db.AddInParameter(dbCommand, USERID, DbType.String, userId);
                db.AddInParameter(dbCommand, APPLICATIONNAME_PARAM, DbType.String, applicationName);
                db.AddInParameter(dbCommand, RESULT_PARAM, DbType.String, result);
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, IPADDRESS_PARAM, DbType.String, ipAddress);
                db.AddInParameter(dbCommand, ISLOGOUT_PARAM, DbType.Boolean, isLogout);
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
        }

        #region Number Format

        /// <summary>
        /// Rounds the amount.
        /// </summary>
        /// <param name="amount">The amount.</param>
        /// <param name="RoundType">Type of the round.</param>
        /// <param name="precision">The precision.</param>
        /// <returns>
        /// Decimal.
        /// </returns>
        /// <exception cref="System.Exception"></exception>
        private static Decimal RoundAmount(Decimal amount, char? RoundType, int precision)
        {
            if (RoundType == 'R')
            {
                // Round up
                return Decimal.Round(amount, precision);
            }
            else if (RoundType == 'T')
            {
                // Truncate
                return Decimal.Floor((amount * (Decimal)Math.Pow(10, precision))) / (Decimal)Math.Pow(10, precision);
            }
            else
            {
                throw new Exception(String.Format("Received an invalid rounding type for amount '{0}'.", amount));
            }
        }

        /// <summary>
        /// Formats the specified amount.
        /// </summary>
        /// <param name="amount">The amount.</param>
        /// <param name="_presentation">The presentation.</param>
        /// <param name="_rounding">The rounding.</param>
        /// <param name="_precision">The precision.</param>
        /// <returns>
        /// Decimal.
        /// </returns>
        /// <exception cref="System.Exception"></exception>
        private static Decimal Format(Decimal amount, char? _presentation, char? _rounding, int? _precision)
        {
            Decimal formattedNumber = amount;
            string stringFormat = "{0:0.";

            switch (_presentation)
            {
                case 'C':   // Cash
                    {
                        _precision = _precision ?? 0;
                        break;
                    }
                case 'P':   // Points
                    {
                        _precision = _precision ?? 0;
                        break;
                    }
                case 'N':   // Numeric
                    {
                        _precision = 2;
                        break;
                    }
                default:
                    {
                        throw new Exception(String.Format("Received an invalid presentation type for amount '{0}'", amount));
                    }
            }
            // Precision is set from the switch statement, perform rounding/truncation
            formattedNumber = amount < 0 ? (-1) * RoundAmount(Math.Abs(amount), _rounding, (int)_precision) : RoundAmount(amount, _rounding, (int)_precision);

            for (int i = 1; i <= _precision; i++)
            {
                stringFormat += "0";
            }
            stringFormat += "}";

            return Convert.ToDecimal(String.Format(stringFormat, formattedNumber));
        }
        /// <summary>
        /// Formats the string.
        /// </summary>
        /// <param name="amount">The amount.</param>
        /// <param name="Precision">The precision.</param>
        /// <param name="Presentation">The presentation.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string FormatString(Decimal amount, int? Precision = 0, char? Presentation = 'C')
        {
            Decimal formattedNumber = amount;

            switch (Presentation)
            {
                case 'C':
                    return System.Globalization.RegionInfo.CurrentRegion.CurrencySymbol + formattedNumber.ToString("#,0." + new String('0', (int)Precision));
                case 'N':
                    return formattedNumber.ToString("#,0.00");
                case 'P':
                    return formattedNumber.ToString("#,0." + new String('0', (int)Precision));
            }
            return formattedNumber.ToString();

        }

        #endregion

        /// <summary>
        /// Gets the merge survivor.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// PlayerSurvivorInfo.
        /// </returns>
        public static PlayerSurvivorInfo GetMergeSurvivor(long playerId)
        {
            PlayerSurvivorInfo result = new PlayerSurvivorInfo();
            try
            {
                var adapter = new HALo.SideCar.Business.SideCarTableAdapters.USP_UC_PL_GetMergedSurvivorTableAdapter();
                var table = new SideCar.USP_UC_PL_GetMergedSurvivorDataTable();
                adapter.Fill(table, playerId);

                if (table.Rows.Count > 0)
                {
                    result.PlayerID = table[0].PlayerID;
                    result.UniversalPlayerID = table[0].UniversalPlayerID;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the hotel stay.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public static List<HotelStay> GetHotelStay(long playerID)
        {
            List<HotelStay> lstHotelStay = new List<HotelStay>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("HTL.usp_UC_PL_HotelStay_GetAll");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, playerID);

                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new HotelStay();

                        data.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        data.RoomNumber = DataParser.GetSafeString(reader, "RoomNumber", string.Empty);
                        data.RoomType = DataParser.GetSafeString(reader, "RoomType", string.Empty);
                        data.Adults = DataParser.GetSafeInt(reader, "Adults", 0);
                        data.Children = DataParser.GetSafeInt(reader, "Children", 0);
                        data.Arrival = DataParser.GetSafeDateTime(reader, "Arrival", DateTime.MinValue);
                        data.Departure = DataParser.GetSafeDateTime(reader, "Departure", DateTime.MinValue);
                        lstHotelStay.Add(data);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstHotelStay;
        }

        /// <summary>
        /// Gets the player promotions.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>
        /// List&lt;PlayerPromotion&gt;.
        /// </returns>
        public static List<PlayerPromotion> GetPlayerPromotions(string universalPlayerId)
        {
            List<PlayerPromotion> result = new List<PlayerPromotion>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("UPR.ACV_ListActivePromotion_GetByPlayerID");
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerId);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        PlayerPromotion pp = new PlayerPromotion();

                        pp.PromotionID = DataParser.GetSafeInt(reader, "PromotionID", 0);
                        pp.PromotionName = DataParser.GetSafeString(reader, "PromoName", string.Empty);
                        pp.PromoTypeID = DataParser.GetSafeInt(reader, "PromoTypeID", 0);
                        pp.FromDate = DataParser.GetSafeDateTime(reader, "FromDate", DateTime.MinValue);
                        pp.ToDate = DataParser.GetSafeDateTime(reader, "ToDate", DateTime.MinValue);

                        switch (pp.PromoTypeID)
                        {
                            case 1:
                                pp.PromotionType = "PickX";
                                break;
                            case 5:
                                pp.PromotionType = "Achiever";
                                break;
                            default:
                                pp.PromotionType = string.Empty;
                                break;
                        }

                        pp.FromToDateString = String.Format("{0} {1} - {2} {3}", pp.FromDate.ToShortDateString(),
                            pp.FromDate.ToShortTimeString(), pp.ToDate.ToShortDateString(),
                            pp.ToDate.ToShortTimeString());

                        pp.PrintOrVirtual = DataParser.GetSafeString(reader, "PrintOrVirtual", "V");

                        result.Add(pp);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the promotion event achiever.
        /// </summary>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>
        /// List&lt;PromotionEvent&gt;.
        /// </returns>
        public static List<PromotionEvent> GetPromotionEventAchiever(int promotionId, string universalPlayerId)
        {
            List<PromotionEvent> result = new List<PromotionEvent>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("UPR.acv_PromoEvents_GetbyPromotionID");
                db.AddInParameter(dbCommand, "@PMASTID", DbType.Int32, promotionId);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, universalPlayerId);
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        PromotionEvent pp = new PromotionEvent();

                        pp.PEIDAchiever = DataParser.GetSafeLong(reader, "PromoEventID", 0);
                        pp.PromotionID = DataParser.GetSafeInt(reader, "PMASTID", 0);
                        pp.EventName = DataParser.GetSafeString(reader, "EventName", string.Empty);
                        pp.EventType = "Achiever";
                        pp.FromDate = DataParser.GetSafeDateTime(reader, "FromDate", DateTime.MinValue);
                        pp.ToDate = DataParser.GetSafeDateTime(reader, "ToDate", DateTime.MinValue);

                        pp.FromToDateString = String.Format("{0} {1} - {2} {3}", pp.FromDate.ToShortDateString(),
                            pp.FromDate.ToShortTimeString(), pp.ToDate.ToShortDateString(),
                            pp.ToDate.ToShortTimeString());

                        result.Add(pp);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the promotion event achiever prize.
        /// </summary>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// List&lt;PromotionEventPrize&gt;.
        /// </returns>
        public static List<PromotionEventPrize> GetPromotionEventAchieverPrize(long promotionEventId, long playerId)
        {
            List<PromotionEventPrize> result = new List<PromotionEventPrize>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("UPR.acv_PromoEventPrizes_GetbyPromoEventID");
                db.AddInParameter(dbCommand, "@promoeventid", DbType.Int64, promotionEventId);
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        PromotionEventPrize pep = new PromotionEventPrize();

                        pep.PromotionEventPrizeID = DataParser.GetSafeLong(reader, "PromoEventPrizeID", 0);
                        pep.PromotionEventID = DataParser.GetSafeLong(reader, "PromoEventID", 0);
                        pep.PrizeName = DataParser.GetSafeString(reader, "PrizeName", string.Empty);
                        pep.PrizeTypeName = DataParser.GetSafeString(reader, "PrizeTypeName", string.Empty);
                        pep.Qualified = DataParser.GetSafeBool(reader, "Qualified", false);

                        result.Add(pep);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the promotion event achiever prize criteria.
        /// </summary>
        /// <param name="promotionEventPrizeId">The promotion event prize identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// List&lt;PromotionEventPrizeCriteria&gt;.
        /// </returns>
        public static List<PromotionEventPrizeCriteria> GetPromotionEventAchieverPrizeCriteria(long promotionEventPrizeId, long playerId)
        {
            List<PromotionEventPrizeCriteria> result = new List<PromotionEventPrizeCriteria>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("UPR.acv_PrizeCriteria_GetbyPromoEventPrizeID");
                db.AddInParameter(dbCommand, "@PromoEventPrizeID", DbType.Int64, promotionEventPrizeId);
                db.AddInParameter(dbCommand, "@playerID", DbType.Int64, playerId);

                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        PromotionEventPrizeCriteria pepc = new PromotionEventPrizeCriteria();

                        pepc.PrizeCriteriaID = DataParser.GetSafeLong(reader, "PrizeCriteriaXrefID", 0);
                        pepc.PrizeCriteriaName = DataParser.GetSafeString(reader, "CriteriaName", string.Empty);
                        pepc.CriteriaValue = DataParser.GetSafeDecimal(reader, "CriteriaValue", 0);
                        pepc.Qualified = DataParser.GetSafeBool(reader, "Qualified", false);
                        pepc.QualifiedString = pepc.Qualified ? "YES" : "NO";
                        pepc.Earned = DataParser.GetSafeDecimal(reader, "Earned", 0);
                        pepc.Remaining = DataParser.GetSafeDecimal(reader, "Remaining", 0);

                        result.Add(pepc);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the promotion event pick x.
        /// </summary>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>
        /// List&lt;PromotionEvent&gt;.
        /// </returns>
        public static List<PromotionEvent> GetPromotionEventPickX(int promotionId, string universalPlayerId)
        {
            List<PromotionEvent> result = new List<PromotionEvent>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("UPR.pr_PromoEvents_GetbyPromotionID");
                db.AddInParameter(dbCommand, "@PMASTID", DbType.Int32, promotionId);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, universalPlayerId);
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        PromotionEvent pp = new PromotionEvent();

                        pp.PEIDPickX = DataParser.GetSafeInt(reader, "PEID", 0);
                        pp.PromotionID = DataParser.GetSafeInt(reader, "PromoMasterID", 0);
                        pp.EventName = DataParser.GetSafeString(reader, "EventName", string.Empty);
                        pp.EventType = DataParser.GetSafeString(reader, EVENTTYPE, "PickX");
                        pp.FromDate = DataParser.GetSafeDateTime(reader, "FromDate", DateTime.MinValue);
                        pp.ToDate = DataParser.GetSafeDateTime(reader, "ToDate", DateTime.MinValue);
                        int IsNextEvent = DataParser.GetSafeInt(reader, "IsNextEvent", 0);
                        pp.IsNextEvent = (IsNextEvent == 1);

                        pp.FromToDateString = String.Format("{0} {1} - {2} {3}", pp.FromDate.ToShortDateString(),
                            pp.FromDate.ToShortTimeString(), pp.ToDate.ToShortDateString(),
                            pp.ToDate.ToShortTimeString());

                        result.Add(pp);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the promotion event entries detail.
        /// </summary>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// PromotionEventEntriesDetail.
        /// </returns>
        public static PromotionEventEntriesDetail GetPromotionEventEntriesDetail(int promotionEventId, long playerId)
        {
            PromotionEventEntriesDetail result = new PromotionEventEntriesDetail();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("UPR.pr_PromoEventEntries_GetbyPromoEventID");
                db.AddInParameter(dbCommand, "@PEID", DbType.Int32, promotionEventId);
                db.AddInParameter(dbCommand, "@playerID", DbType.Int64, playerId);

                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        result.Earned = DataParser.GetSafeInt(reader, "earned", 0);
                        result.Awarded = DataParser.GetSafeInt(reader, "awarded", 0);
                        result.TotalEntries = DataParser.GetSafeInt(reader, "totalentries", 0);
                        result.Activated = DataParser.GetSafeInt(reader, "activated", 0);
                        result.Remaining = DataParser.GetSafeInt(reader, "remaining", 0);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the available un assigned promotions.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// List&lt;PlayerPromotion&gt;.
        /// </returns>
        public static List<PlayerPromotion> GetAvailableUnAssignedPromotions(long playerId)
        {
            List<PlayerPromotion> result = new List<PlayerPromotion>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("[UPR].[acv_ListBasedPromotion_GetByPlayerID]");
                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerId);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        PlayerPromotion pp = new PlayerPromotion();

                        pp.PromotionID = DataParser.GetSafeInt(reader, "PromoMasterID", 0);
                        pp.PromotionName = DataParser.GetSafeString(reader, "PromotionName", string.Empty);
                        pp.FromDate = DataParser.GetSafeDateTime(reader, "FromDate", DateTime.MinValue);
                        pp.ToDate = DataParser.GetSafeDateTime(reader, "ToDate", DateTime.MinValue);
                        pp.PromotionType = DataParser.GetSafeString(reader, "PromotionTypeName", string.Empty);
                        pp.PromoTypeID = DataParser.GetSafeInt(reader, "PromotionTypeID", 0);
                        pp.WhiteList = DataParser.GetSafeBool(reader, "WhiteList", false);
                        pp.BlackList = DataParser.GetSafeBool(reader, "BlackList", false);
                        pp.FromToDateString = String.Format("{0} {1} - {2} {3}", pp.FromDate.ToShortDateString(),
                            pp.FromDate.ToShortTimeString(), pp.ToDate.ToShortDateString(),
                            pp.ToDate.ToShortTimeString());

                        result.Add(pp);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the available un assigned promotion events.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <returns>
        /// List&lt;PromotionEvent&gt;.
        /// </returns>
        public static List<PromotionEvent> GetAvailableUnAssignedPromotionEvents(long playerId, int promotionId)
        {
            List<PromotionEvent> result = new List<PromotionEvent>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("[UPR].[acv_ListBasedPromoEvent_GetByPlayerID]");
                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@PromotionID", DbType.Int32, promotionId);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        PromotionEvent pp = new PromotionEvent();

                        pp.PEIDAchiever = DataParser.GetSafeLong(reader, "PromoEventID", 0);
                        pp.PromotionID = promotionId;
                        pp.EventName = DataParser.GetSafeString(reader, "PromoEventName", string.Empty);
                        pp.EventType = DataParser.GetSafeString(reader, EVENTTYPE, "PickX");
                        pp.FromDate = DataParser.GetSafeDateTime(reader, "FromDate", DateTime.MinValue);
                        pp.ToDate = DataParser.GetSafeDateTime(reader, "ToDate", DateTime.MinValue);
                        pp.FromToDateString = String.Format("{0} {1} - {2} {3}", pp.FromDate.ToShortDateString(),
                            pp.FromDate.ToShortTimeString(), pp.ToDate.ToShortDateString(),
                            pp.ToDate.ToShortTimeString());
                        pp.IsBlackListed = DataParser.GetSafeInt(reader, "BlackList", 0) != 0;
                        pp.IsWhiteListed = DataParser.GetSafeInt(reader, "WhiteList", 0) != 0;

                        result.Add(pp);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Method to get add player to promotion reason codes
        /// </summary>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public static List<ReasonCodeInfo> GetPlayerPromotionsReasonCodes()
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("usp_UC_X_PromotionReason_GetAll");

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        ReasonCodeInfo reasonCode = new ReasonCodeInfo();
                        reasonCode.ReasoncodeID = DataParser.GetSafeLong(reader, "ID", 0);
                        reasonCode.ReasonDesc = DataParser.GetSafeString(reader, "Reason", string.Empty);

                        objReasonCodeInfo.Add(reasonCode);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }


            return objReasonCodeInfo;
        }

        /// <summary>
        /// Adds the pic x promotion to player.
        /// </summary>
        /// <param name="playerPromotion">The player promotion.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        private static bool AddPicXPromotionToPlayer(PlayerPromotion playerPromotion)
        {
            bool returnValue = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("[UPR].[usp_PR_PromotionMembers_Insert]");
                db.AddInParameter(dbCommand, "UniversalPlayerID", DbType.String, playerPromotion.UniversalPlayerId);
                db.AddInParameter(dbCommand, "PromoMasterID", DbType.Int32, playerPromotion.PromotionID);
                db.AddInParameter(dbCommand, "Blacklist", DbType.Boolean, playerPromotion.IsBlackListed);
                db.AddInParameter(dbCommand, "Active", DbType.Int32, 1);
                db.AddInParameter(dbCommand, "UpdatedBy", DbType.String, "SideCar");
                var insertedId = db.ExecuteScalar(dbCommand);
                if (insertedId != null)
                    returnValue = true;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Adds the acheiver promotion to player.
        /// </summary>
        /// <param name="playerPromotion">The player promotion.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        private static bool AddAcheiverPromotionToPlayer(PlayerPromotion playerPromotion)
        {
            bool returnValue = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("[UPR].[usp_ACV_InvitedPatrons_Insert]");
                db.AddInParameter(dbCommand, "PromotionID", DbType.Int64, playerPromotion.PromotionID);
                db.AddInParameter(dbCommand, "PlayerID", DbType.AnsiString, playerPromotion.UniversalPlayerId);
                db.AddInParameter(dbCommand, "InviteDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "BlackListed", DbType.Boolean, playerPromotion.IsBlackListed);
                db.AddInParameter(dbCommand, "AssignedPrizeCode", DbType.AnsiString, playerPromotion.PrizeCode);
                db.AddInParameter(dbCommand, "Hurdle", DbType.Decimal, playerPromotion.HurdleValue);
                db.AddInParameter(dbCommand, "HurdleBasis", DbType.Int64, playerPromotion.HurdleType);
                db.AddInParameter(dbCommand, "BarCode", DbType.AnsiString, playerPromotion.BarcodeValue);


                var insertedId = db.ExecuteScalar(dbCommand);
                if (insertedId != null)
                    returnValue = true;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Adds the promotion to player.
        /// </summary>
        /// <param name="playerPromotion">The player promotion.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool AddPromotionToPlayer(PlayerPromotion playerPromotion)
        {
            bool returnValue = false;
            try
            {
                if (playerPromotion.PromoTypeID == 1)
                    returnValue = AddPicXPromotionToPlayer(playerPromotion);
                else if (playerPromotion.PromoTypeID == 5)
                    returnValue = AddAcheiverPromotionToPlayer(playerPromotion);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Adds the promotion event to player.
        /// </summary>
        /// <param name="promotionEvent">The promotion event.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool AddPromotionEventToPlayer(PromotionEvent promotionEvent)
        {
            bool returnValue = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("[UPR].[usp_ACV_InvitedPatrons_Insert]");
                db.AddInParameter(dbCommand, "PromotionID", DbType.Int64, promotionEvent.PromotionID);
                db.AddInParameter(dbCommand, "PromoEventID", DbType.Int64, promotionEvent.PEIDAchiever);
                db.AddInParameter(dbCommand, "PlayerID", DbType.AnsiString, promotionEvent.UniversalPlayerId);
                db.AddInParameter(dbCommand, "InviteDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "BlackListed", DbType.Boolean, promotionEvent.IsBlackListed);
                db.AddInParameter(dbCommand, "AssignedPrizeCode", DbType.AnsiString, promotionEvent.PrizeCode);
                db.AddInParameter(dbCommand, "Hurdle", DbType.Decimal, promotionEvent.HurdleValue);
                db.AddInParameter(dbCommand, "HurdleBasis", DbType.Int64, promotionEvent.HurdleType);
                db.AddInParameter(dbCommand, "BarCode", DbType.AnsiString, promotionEvent.BarcodeValue);


                var insertedId = db.ExecuteScalar(dbCommand);
                if (insertedId != null)
                    returnValue = true;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Qualifies the player for award.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="prizeId">The prize identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool QualifyPlayerForAward(long playerId, long prizeId, string source)
        {
            bool returnValue = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("UPR.acv_QualifyPlayerForAward");
                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@PromoEventPrizeID", DbType.Int64, prizeId);
                db.AddInParameter(dbCommand, SOURCE, DbType.String, source);
                db.ExecuteNonQuery(dbCommand);
                returnValue = true;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Acvs the verify player for award redeem.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PromoEventPrizeID">The promo event prize identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet acv_VerifyPlayerForAwardRedeem(string PlayerID, long PromoEventPrizeID)
        {
            DataSet dsResult = new DataSet();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("[UPR].[usp_ACV_PromoEventPrizes_Validate]");
                db.AddInParameter(dbCommand, "PlayerID", DbType.AnsiString, PlayerID);
                db.AddInParameter(dbCommand, "PromoEventPrizeID", DbType.Int64, PromoEventPrizeID);
                dsResult = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return dsResult;
        }

        /// <summary>
        /// Activates the remaining entries.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool ActivateRemainingEntries(long playerId, int promotionEventId, string source)
        {
            bool returnValue = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("UPR.pr_ActivateRemaining");
                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@PromoEventID", DbType.Int32, promotionEventId);
                db.AddInParameter(dbCommand, SOURCE, DbType.String, source);

                int totalRedeemed = 0;
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        totalRedeemed = DataParser.GetSafeInt(reader, "totalredeemed", 0);
                    }
                    reader.Close();
                }
                returnValue = (totalRedeemed > 0);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return returnValue;
        }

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
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool AdjustActivatedEntries(long playerId, int promotionEventId, decimal amount, long propertyId, string comments, long reasonCodeId, string loggedInUser, bool isPasswordUsed)
        {
            bool returnValue = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("UPR.pr_AdjustActivated");
                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@PromoEventID", DbType.Int32, promotionEventId);
                db.AddInParameter(dbCommand, "@Amount", DbType.Decimal, amount);

                int returnValueInt = Convert.ToInt32(db.ExecuteScalar(dbCommand));
                if (returnValueInt > 0)
                {
                    InsertOverridingLog(string.Empty, comments, loggedInUser, loggedInUser, amount.ToString(), string.Empty, playerId, propertyId, OverRideType.AdjustActivated, "Sidecar", reasonCodeId, isPasswordUsed);
                }
                returnValue = (returnValueInt == 1);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return returnValue;
        }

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
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool AdjustAwardedEntries(long playerId, int promotionEventId, decimal amount, long propertyId, string comments, long reasonCodeId, string loggedInUser, bool isPasswordUsed)
        {
            bool returnValue = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("UPR.pr_AdjustAwarded");
                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@PromoEventID", DbType.Int32, promotionEventId);
                db.AddInParameter(dbCommand, "@Amount", DbType.Decimal, amount);

                int returnValueInt = Convert.ToInt32(db.ExecuteScalar(dbCommand));
                if (returnValueInt > 0)
                {
                    InsertOverridingLog(string.Empty, comments, loggedInUser, loggedInUser, amount.ToString(), string.Empty, playerId, propertyId, OverRideType.AdjustAwarded, "Sidecar", reasonCodeId, isPasswordUsed);
                }

                returnValue = (returnValueInt == 1);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the pick x entry print template.
        /// </summary>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string GetPickXEntryPrintTemplate(int promotionId)
        {
            string printTemplate = null;

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("[UPR].[USP_PR_GetPrintTemplate]");

                db.AddInParameter(dbCommand, "@PromotionID", DbType.Int64, promotionId);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        printTemplate = DataParser.GetSafeString(reader, "Form", "");
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return printTemplate;
        }

        /// <summary>
        /// Records the printed pick x entries.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <param name="entryCount">The entry count.</param>
        /// <param name="action">The action.</param>
        /// <param name="source">The source.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool RecordPrintedPickXEntries(long playerId, int promotionId, int entryCount, string action, string source, string loggedInUser)
        {
            bool returnValue = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("UPR.PR_PickXTicketPrint");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@PromotionID", DbType.Int32, promotionId);
                db.AddInParameter(dbCommand, "@EntriesPrinted", DbType.Decimal, entryCount);
                db.AddInParameter(dbCommand, "@Interface", DbType.String, source);
                db.AddInParameter(dbCommand, "@Action", DbType.String, action);
                db.AddInParameter(dbCommand, "@PrintedBy", DbType.String, loggedInUser);

                int returnValueInt = Convert.ToInt32(db.ExecuteScalar(dbCommand));

                returnValue = (returnValueInt == 1);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Prs the get entry activation fail message.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="promoId">The promo identifier.</param>
        /// <param name="ticketCount">The ticket count.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string pr_GetEntryActivationFailMessage(string universalPlayerId, long promoId, int ticketCount)
        {
            string message = "The entry activation period is not currently active. Entries cannot be adjusted.";

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("[UPR].[pr_GetActivateEntryErrorMessage]");
                db.AddInParameter(dbCommand, "UniversalPlayerID", DbType.AnsiString, universalPlayerId);
                db.AddInParameter(dbCommand, "PromotionID", DbType.Int64, promoId);
                db.AddInParameter(dbCommand, "TicketCount", DbType.Int32, ticketCount);
                message = db.ExecuteScalar(dbCommand).ToString();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return message;
        }

        /// <summary>
        /// Gets the ad group entry adjustment limits.
        /// </summary>
        /// <param name="adGroupIds">The ad group ids.</param>
        /// <returns>
        /// System.Decimal.
        /// </returns>
        public static decimal GetADGroupEntryAdjustmentLimits(string adGroupIds)
        {
            decimal adjustmentLimit = 0;
            List<HurdleType> hurdleTypes = new List<HurdleType>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("usp_UC_X_ADGroupEntryAdjustmentLimits_GetByADGroup");
                db.AddInParameter(dbCommand, "@ADGroupIdList", DbType.String, adGroupIds);
                var limit = db.ExecuteScalar(dbCommand);
                if (limit == null || limit is DBNull)
                    adjustmentLimit = decimal.MaxValue;
                else
                    adjustmentLimit = Convert.ToDecimal(limit);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return adjustmentLimit;
        }

        /// <summary>
        /// Gets the player offers.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyIds">The property ids.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <param name="statusList">The status list.</param>
        /// <param name="DapOverride">if set to <c>true</c> [dap override].</param>
        /// <returns>
        /// List&lt;Offer&gt;.
        /// </returns>
        public static List<Offer> GetPlayerOffers(long playerId, string propertyIds, long defaultPropertyID, string statusList = "1", string offerName = "", DateTime? validFromDate = null, DateTime? validToDate = null)
        {
            List<Offer> offersList = new List<Offer>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("OFR.usp_UC_PL_Offer_Get_ActiveByPlayer");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, propertyIds);
                db.AddInParameter(dbCommand, "@DefaultPropertyID", DbType.Int64, defaultPropertyID);
                db.AddInParameter(dbCommand, "@StatusList", DbType.String, statusList);
                if (!string.IsNullOrEmpty(offerName))
                    db.AddInParameter(dbCommand, "@OfferName", DbType.String, offerName);
                if (validFromDate != null)
                    db.AddInParameter(dbCommand, "@ValidFromDate", DbType.DateTime, validFromDate);
                if (validToDate != null)
                    db.AddInParameter(dbCommand, "@ValidToDate", DbType.DateTime, validToDate);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var objPlayerOffer = new Offer();
                        objPlayerOffer.PlayerOfferID = DataParser.GetSafeLong(reader, "playerofferid", 0);
                        objPlayerOffer.OfferMasterId = DataParser.GetSafeLong(reader, "OfferMasterId", 0);
                        objPlayerOffer.OfferName = DataParser.GetSafeString(reader, "offername", string.Empty);
                        objPlayerOffer.OfferType = DataParser.GetSafeString(reader, "offertypename", string.Empty);
                        string WebAppRedeemable = DataParser.GetSafeString(reader, "WebAppRedeemable", string.Empty);
                        objPlayerOffer.WebAppRedeemable = (WebAppRedeemable == String.Empty ? true : Convert.ToBoolean(WebAppRedeemable));
                        objPlayerOffer.Reservable = DataParser.GetSafeBool(reader, "Reservable", false);
                        objPlayerOffer.AllowPartialRedemption = DataParser.GetSafeString(reader, "AllowPartialRedemption", string.Empty);
                        objPlayerOffer.ToDate = DataParser.GetSafeDateTime(reader, "AvailableEndDate", DateTime.MinValue);
                        objPlayerOffer.FromDate = DataParser.GetSafeDateTime(reader, "AvailableStartDate", DateTime.MinValue);
                        objPlayerOffer.Status = DataParser.GetSafeString(reader, "Status", string.Empty);
                        objPlayerOffer.OfferCode = DataParser.GetSafeString(reader, "OfferCode", string.Empty);
                        int blackout = DataParser.GetSafeInt(reader, "blackout", 0);
                        objPlayerOffer.Restricted = blackout > 0 ? "R" : string.Empty;
                        objPlayerOffer.IsCurrentlyRestricted = Convert.ToInt64(blackout) == 1 && objPlayerOffer.Restricted == "R" ? true : false;
                        objPlayerOffer.Amount = DataParser.GetSafeDecimal(reader, "Amount", 0);
                        objPlayerOffer.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        objPlayerOffer.Kiosk = DataParser.GetSafeInt(reader, "IsKiosk", 0) == 0 ? "N" : "Y";
                        objPlayerOffer.PrivateOffer = DataParser.GetSafeBool(reader, "IsPrivate", false) == false ? "N" : "Y";
                        offersList.Add(objPlayerOffer);
                    }
                    reader.NextResult();

                    while (reader.Read())
                    {
                        var data = new OfferRedeemDetails();
                        data.PlayerOfferID = DataParser.GetSafeLong(reader, "PlayerOfferID", 0);
                        data.RedemptionDateTime = DataParser.GetSafeDateTime(reader, "RedemptionDateTime", DateTime.MinValue);
                        data.RedemptionAmount = DataParser.GetSafeDecimal(reader, "RedemptionAmount", 0);
                        data.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        data.OutletName = DataParser.GetSafeString(reader, "OutletName", string.Empty);
                        data.Voided = DataParser.GetSafeInt(reader, "IsVoided", 0) == 0 ? "N" : "Y";
                        if (offersList.Exists(x => x.PlayerOfferID == data.PlayerOfferID))
                        {
                            var offerDetail = offersList.First(x => x.PlayerOfferID == data.PlayerOfferID);
                            if (offerDetail.Details == null)
                                offerDetail.Details = new List<OfferRedeemDetails>();
                            offerDetail.Details.Add(data);
                        }
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return offersList;
        }

        /// <summary>
        /// Gets all active offers not associated to player.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <returns>
        /// List&lt;Offer&gt;.
        /// </returns>
        public static List<Offer> GetAllActiveOffersNotAssociatedToPlayer(long playerId, string propertyIDs, long defaultPropertyID, string offerName = null, DateTime? fromDate = null, DateTime? toDate = null, bool? isPrivate = false, int skip = 0, int top = 1000)
        {
            List<Offer> offersList = new List<Offer>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("OFR.usp_UC_PL_Offer_Get_NotAssignedByPlayer");
                if (playerId != 0)
                    db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
                if (!string.IsNullOrEmpty(propertyIDs))
                    db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, propertyIDs);
                if (defaultPropertyID != 0)
                    db.AddInParameter(dbCommand, "@DefaultPropertyID", DbType.Int64, defaultPropertyID);
                if (!string.IsNullOrWhiteSpace(offerName))
                    db.AddInParameter(dbCommand, "@OfferName", DbType.AnsiString, offerName);
                if (fromDate.HasValue)
                    db.AddInParameter(dbCommand, "@ValidFromDate", DbType.DateTime, fromDate.Value);
                if (toDate.HasValue)
                    db.AddInParameter(dbCommand, "@ValidToDate", DbType.DateTime, toDate.Value);
                if (isPrivate.HasValue)
                    db.AddInParameter(dbCommand, "@IsPrivate", DbType.Boolean, isPrivate.Value);

                db.AddInParameter(dbCommand, "@Skip", DbType.Int32, skip);
                db.AddInParameter(dbCommand, "@Top", DbType.Int32, top);
                db.AddInParameter(dbCommand, "@ExcludeIsBonusAndKiosk", DbType.Boolean, true);

                using (var dataSet = db.ExecuteDataSet(dbCommand))
                {
                    if (dataSet.HasData())
                    {
                        foreach (DataRow drow in dataSet.Tables[0].Rows)
                        {
                            Offer data = new Offer();
                            data.OfferMasterId = SafeDataUtil.SafeLong(drow["OfferMasterID"]);
                            data.OfferName = SafeDataUtil.SafeString(drow["OfferName"]);
                            data.OfferCode = SafeDataUtil.SafeString(drow["OfferCode"]);
                            data.OfferType = SafeDataUtil.SafeString(drow["OfferTypeName"]);
                            data.FromDate = SafeDataUtil.SafeDateTime(drow["AvailableStartDate"]);
                            data.ToDate = SafeDataUtil.SafeDateTime(drow["AvailableEndDate"]);
                            data.Amount = (SafeDataUtil.SafeDecimal(drow["Amount"]));
                            data.PropertyName = SafeDataUtil.SafeString(drow["PropertyName"]);
                            data.IsKiosk = SafeDataUtil.SafeBool(drow["IsKiosk"].ToString());
                            data.Restricted = SafeDataUtil.SafeInt(drow["BlackOut"]) > 0 ? "R" : string.Empty;
                            data.IsCurrentlyRestricted = SafeDataUtil.SafeInt(drow["BlackOut"]) == 1 && data.Restricted == "R" ? true : false;
                            data.PrivateOffer = SafeDataUtil.SafeBool(drow["IsPrivate"].ToString()) ? "Y" : "N";
                            offersList.Add(data);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return offersList;
        }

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
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long AssignOfferToPlayer(Offer offer, long playerId, long propertyId, string comments, long reasonCodeId, string loggedInUser, bool isPasswordUsed, string Source, long PropertyId, string AuthorizerId)
        {
            long result = -1;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                string conn = db.ConnectionString;
                using (SqlConnection objSqlCon = new SqlConnection(conn))
                {
                    objSqlCon.Open();
                    DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_PL_Offer_Insert");
                    db.AddInParameter(dbCommand, "@OfferMasterId", DbType.Int64, offer.OfferMasterId);
                    db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                    db.AddInParameter(dbCommand, "@OutletID", DbType.Int64, propertyId);
                    db.AddInParameter(dbCommand, "@PlayerMod", DbType.Int64, offer.PlayerModID);
                    db.AddInParameter(dbCommand, "@GamingDate", DbType.DateTime, null);
                    db.AddInParameter(dbCommand, "@TransactionDate", DbType.DateTime, DateTime.Now);
                    db.AddInParameter(dbCommand, "@Quantity", DbType.Int64, 1);
                    db.AddInParameter(dbCommand, "@GrossAmount", DbType.Decimal, offer.Amount);
                    db.AddInParameter(dbCommand, "@Memo", DbType.String, offer.Memo);
                    db.AddInParameter(dbCommand, "@Expiration", DbType.DateTime, null);
                    db.AddInParameter(dbCommand, "@Status", DbType.Int64, 1);
                    db.AddInParameter(dbCommand, "@UserID", DbType.String, loggedInUser);
                    db.AddInParameter(dbCommand, "@Barcode", DbType.String, null);
                    db.AddInParameter(dbCommand, "@source", DbType.String, Source);
                    db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, PropertyId);
                    db.AddInParameter(dbCommand, "@authorizerID", DbType.String, AuthorizerId);
                    using (var dataSet = db.ExecuteDataSet(dbCommand))
                    {
                        if (dataSet.HasData())
                        {
                            result = DBUtil.Parse<long>(dataSet.Tables[0].Rows[0]["Column1"]);
                        }
                    }
                }

                if (result > 0)
                {
                    InsertOverridingLog(string.Empty, comments, loggedInUser, loggedInUser, string.Empty, string.Empty, playerId, propertyId, OverRideType.AssignOffer, "Sidecar", reasonCodeId, isPasswordUsed, result);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the offer by identifier.
        /// </summary>
        /// <param name="OfferMasterId">The offer master identifier.</param>
        /// <param name="playerOfferId">The player offer identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns>
        /// Offer.
        /// </returns>
        public static Offer GetOfferById(long? OfferMasterId, long? playerOfferId, string propertyIDs)
        {
            Offer objPlayerOffer = null;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_PL_Offer_GetByPlayerOfferID");
                if (playerOfferId > 0)
                    db.AddInParameter(dbCommand, PLAYEROFFERID, DbType.Int64, playerOfferId);
                db.AddInParameter(dbCommand, "@OfferMasterId", DbType.Int64, OfferMasterId);
                db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, propertyIDs);
                var dataSet = db.ExecuteDataSet(dbCommand);
                if (dataSet.HasData())
                {
                    DataTable offersTable = dataSet.Tables[0].DefaultView.ToTable();
                    if(offersTable.Rows.Count > 0)
                    {
                        objPlayerOffer = new Offer();
                        objPlayerOffer.OfferName = DBUtil.Parse<string>(offersTable.Rows[0]["NAME"]);
                        objPlayerOffer.GamingDate = DBUtil.ParseWithGetNullIfDefault<DateTime>(offersTable.Rows[0]["GamingDate"]);
                        objPlayerOffer.TransactionDate = DBUtil.ParseWithGetNullIfDefault<DateTime>(offersTable.Rows[0]["TransactionDate"]);
                        objPlayerOffer.Quantity = DBUtil.Parse<long>(offersTable.Rows[0]["Quantity"]);
                        objPlayerOffer.Amount = DBUtil.ParseWithGetNullIfDefault<decimal>(offersTable.Rows[0]["GrossAmount"]);
                        objPlayerOffer.ExpirationDateTimeOffSet = DBUtil.ParseWithGetNullIfDefault<DateTimeOffset>(offersTable.Rows[0]["Expiration"]);
                        objPlayerOffer.ExpirationDate = objPlayerOffer.ExpirationDateTimeOffSet.HasValue ? objPlayerOffer.ExpirationDateTimeOffSet.GetValueOrDefault().DateTime : (Nullable<DateTime>)null;
                        objPlayerOffer.StatusID = DBUtil.Parse<long>(offersTable.Rows[0]["StatusId"]);
                        objPlayerOffer.Status = DBUtil.Parse<string>(offersTable.Rows[0]["Status"]);
                        objPlayerOffer.UserID = DBUtil.Parse<string>(offersTable.Rows[0]["UserId"]);
                        objPlayerOffer.RedeemedDate = DBUtil.ParseWithGetNullIfDefault<DateTime>(offersTable.Rows[0]["RedeemedDate"]);
                        objPlayerOffer.VoidedDate = DBUtil.ParseWithGetNullIfDefault<DateTime>(offersTable.Rows[0]["VoidedDate"]);
                        objPlayerOffer.Memo = DBUtil.Parse<string>(offersTable.Rows[0]["Memo"]);
                        objPlayerOffer.AvailableAmount = DBUtil.ParseWithGetNullIfDefault<decimal>(offersTable.Rows[0]["AvailableAmount"]);
                        objPlayerOffer.Printable = DBUtil.Parse<bool>(offersTable.Rows[0]["Printable"]);
                        objPlayerOffer.OfferStartDate = DBUtil.ParseWithGetNullIfDefault<DateTime>(offersTable.Rows[0]["OfferStartDate"]);
                        objPlayerOffer.RedemptionAmount = DBUtil.ParseWithGetNullIfDefault<decimal>(offersTable.Rows[0]["RedemptionAmount"]);
                        objPlayerOffer.IssuedAmount = DBUtil.ParseWithGetNullIfDefault<decimal>(offersTable.Rows[0]["GrossAmount"]);
                        objPlayerOffer.PropertyName = DBUtil.Parse<string>(offersTable.Rows[0]["PropertyNames"]);
                        objPlayerOffer.CampaignName = DBUtil.Parse<string>(offersTable.Rows[0]["CampaignName"]);
                        objPlayerOffer.SegmentName = DBUtil.Parse<string>(offersTable.Rows[0]["SegmentName"]);
                        objPlayerOffer.RedeemedProperty = DBUtil.Parse<string>(offersTable.Rows[0]["RedeemProperty"]);
                        objPlayerOffer.Location = DBUtil.Parse<string>(offersTable.Rows[0]["Location"]);
                        objPlayerOffer.Disclaimer = DBUtil.Parse<string>(offersTable.Rows[0]["Disclaimer"]);
                        objPlayerOffer.IsDateTimeConversionRequired = DBUtil.Parse<bool>(offersTable.Rows[0]["IsDateTimeConversionRequired"]);
                        objPlayerOffer.OfferType = DBUtil.Parse<string>(offersTable.Rows[0]["OfferType"]);
                        objPlayerOffer.PrivateOffer = DBUtil.Parse<bool>(offersTable.Rows[0]["IsPrivate"]) ? GlobalConstants.Yes : GlobalConstants.No;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objPlayerOffer;
        }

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
        public static void RemovePlayerOffer(long playerOfferID, string loggedInUser, string Source, long PropertyId, string UserId, string AuthorizerId, DateTime TransactionDate, long playerId, string comments, long? reasonCodeId, bool? isPasswordUsed)
        {
            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.QueriesTableAdapter objQueryApt = new HALo.SideCar.Business.SideCarTableAdapters.QueriesTableAdapter();
                objQueryApt.usp_UC_PL_Offer_RemoveOfferFromPlayer(playerOfferID, loggedInUser, Source, PropertyId, UserId, AuthorizerId, TransactionDate);
                // Insert overriding log                
                InsertOverridingLog(string.Empty, comments, loggedInUser, loggedInUser, string.Empty, string.Empty, playerId, PropertyId, OverRideType.DeleteOffer, "Sidecar", reasonCodeId, isPasswordUsed, playerOfferID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
        }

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
        /// <param name="passwordEntered">if set to <c>true</c> [password entered].</param>
        /// <param name="Source">The source.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="UserId">The user identifier.</param>
        /// <param name="AuthorizerId">The authorizer identifier.</param>
        /// <param name="TransactionDate">The transaction date.</param>
        public static void ReserverPlayerOffer(long playerOfferID, bool isReserve, string loggedInUser, string strComments, long playerId, long propertyId, long? reasonCodeId, bool? passwordEntered, string Source, long PropertyId, string UserId, string AuthorizerId, DateTime TransactionDate)
        {
            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.QueriesTableAdapter objQueryApt = new HALo.SideCar.Business.SideCarTableAdapters.QueriesTableAdapter();
                objQueryApt.usp_UC_PL_Offer_Reserve(playerOfferID, isReserve, loggedInUser, Source, PropertyId, UserId, AuthorizerId, TransactionDate);
                InsertOverridingLog(string.Empty, strComments, loggedInUser, loggedInUser, isReserve ? "Reserved" : "Active", isReserve ? "Active" : "Reserved", playerId, propertyId, OverRideType.ReserveOffer, "Sidecar", reasonCodeId, passwordEntered, playerOfferID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
        }

        /// <summary>
        /// method to get Reason codes
        /// </summary>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public static List<ReasonCodeInfo> getAssignOffersReasonCode()
        {
            List<ReasonCodeInfo> listResn = new List<ReasonCodeInfo>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_OfferReason_GetAllTableAdapter objOfferReasonCodeAdptr = new usp_UC_X_OfferReason_GetAllTableAdapter();
                SideCar.usp_UC_X_OfferReason_GetAllDataTable offerReasonCodeDataTable = new SideCar.usp_UC_X_OfferReason_GetAllDataTable();
                objOfferReasonCodeAdptr.Fill(offerReasonCodeDataTable, null, null, null, null, null, null, null, null);
                foreach (var item in offerReasonCodeDataTable)
                {

                    ReasonCodeInfo objRn = new ReasonCodeInfo();
                    objRn.ReasoncodeID = item["ID"] == DBNull.Value ? 0 : item.ID;
                    objRn.ReasonDesc = item["Reason"] == DBNull.Value ? "" : item.Reason;
                    listResn.Add(objRn);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }


            return listResn;

        }

        /// <summary>
        /// Gets the offer restrictions1.
        /// </summary>
        /// <param name="offerId">The offer identifier.</param>
        /// <returns>
        /// List&lt;OfferRestrictions&gt;.
        /// </returns>
        public static List<OfferRestrictions> GetOfferRestrictions1(long offerId)
        {
            List<OfferRestrictions> restrictionsList = new List<OfferRestrictions>();
            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.UC_X_OfferMasterExclusion_GetByOfferIdTableAdapter objOfrExclusionsAdptr = new HALo.SideCar.Business.SideCarTableAdapters.UC_X_OfferMasterExclusion_GetByOfferIdTableAdapter();
                SideCar.UC_X_OfferMasterExclusion_GetByOfferIdDataTable objOfrExlusionDataTable = new SideCar.UC_X_OfferMasterExclusion_GetByOfferIdDataTable();
                objOfrExclusionsAdptr.Fill(objOfrExlusionDataTable, offerId);

                if (objOfrExlusionDataTable != null && objOfrExlusionDataTable.Rows.Count > 0)
                {
                    foreach (var restriction in objOfrExlusionDataTable)
                    {
                        OfferRestrictions objRestriction = new OfferRestrictions();
                        objRestriction.Details = restriction.DateRange;
                        objRestriction.Description = restriction.IsDescriptionNull() ? string.Empty : restriction.Description;

                        restrictionsList.Add(objRestriction);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return restrictionsList;
        }

        /// <summary>
        /// Gets the offer restrictions.
        /// </summary>
        /// <param name="offerId">The offer identifier.</param>
        /// <returns>
        /// List&lt;OfferRestrictions&gt;.
        /// </returns>
        public static List<OfferRestrictions> GetOfferRestrictions(long offerId)
        {
            List<OfferRestrictions> restrictionsList = new List<OfferRestrictions>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("OFR.UC_X_OfferMasterExclusion_GetByOfferId");
                db.AddInParameter(dbCommand, "@offerMasterId", DbType.Int64, offerId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        OfferRestrictions objRestriction = new OfferRestrictions();
                        objRestriction.Details = DataParser.GetSafeString(reader, "DateRange", "");
                        objRestriction.Description = DataParser.GetSafeString(reader, "Description", "");
                        restrictionsList.Add(objRestriction);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return restrictionsList;
        }

        /// <summary>
        /// Gets the player bucket awards.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="statusList">The status list.</param>
        /// <param name="DapOverride">if set to <c>true</c> [dap override].</param>
        /// <returns>
        /// List&lt;BucketAward&gt;.
        /// </returns>
        public static List<BucketAward> GetPlayerBucketAwards(long playerId, string statusList = "A", bool? DapOverride = false, List<short> bucketViewId = null, List<int> propertyIds = null, string bucketAwardName = null)
        {
            List<BucketAward> bucketAwards = new List<BucketAward>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_BucketAward_Get_ActiveByPlayer");
                if (playerId != 0)
                    db.AddInParameter(dbCommand, "PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "iRecordSeed", DbType.Int32, 0);
                db.AddInParameter(dbCommand, "iRecordCount", DbType.Int32, 100000);
                db.AddInParameter(dbCommand, "StatusList", DbType.AnsiString, statusList);
                db.AddInParameter(dbCommand, "DAPOverRidePermission", DbType.Boolean, DapOverride);
                db.AddInParameter(dbCommand, "iSortDesc", DbType.Boolean, 0);

                if (!string.IsNullOrWhiteSpace(bucketAwardName))
                    db.AddInParameter(dbCommand, "BucketAwardName", DbType.AnsiString, bucketAwardName);

                if (bucketViewId != null && bucketViewId.Count > 0)
                {
                    var itemsToPass = bucketViewId.Select(b => new BucketViewIdDetail() { BucketViewId = b });
                    TVP_BucketViewId dataPointStatusTvp = new TVP_BucketViewId(ATI.Loyalty.Common.Shared.GlobalConstants.BucketViewId_TVP);
                    dataPointStatusTvp.AddRange(itemsToPass);
                    dbCommand.Parameters.Add(dataPointStatusTvp.GetInputParameter<BucketViewIdDetail>("@tBucketViewIDs", itemsToPass));
                }

                if (propertyIds != null && propertyIds.Count > 0)
                {
                    var itemsToPassProp = propertyIds.Select(b => new PropertyIdDetail() { PropertyId = b });
                    TVP_PropertyId dataPointStatusTvpProp = new TVP_PropertyId("tProperties");
                    dataPointStatusTvpProp.AddRange(itemsToPassProp);
                    dbCommand.Parameters.Add(dataPointStatusTvpProp.GetInputParameter<PropertyIdDetail>("@tProperties", itemsToPassProp));
                }

                var reader = db.ExecuteReader(dbCommand);
                while (reader.Read())
                {
                    BucketAward award = new BucketAward();
                    award.ID = Convert.ToInt64(reader["ID"]);
                    award.NAME = reader["NAME"].ToString();
                    award.StartDate = Convert.ToDateTime(reader["StartDate"]);
                    award.EndDate = Convert.ToDateTime(reader["EndDate"]);
                    award.STATUS = reader["Status"].ToString();
                    award.Amount = Convert.ToDecimal(reader["Amount"]);
                    award.Remaining = Convert.ToDecimal(reader["Remaining"]);
                    award.PropertyName = reader["PropertyName"].ToString();
                    award.Restricted = Convert.ToInt32(reader["BlackOut"]) == 1 ? "R" : string.Empty;
                    award.BucketAwardTypeID = Convert.ToInt64(reader["BucketAwardTypeId"]);
                    award.BucketView = reader["BucketView"].ToString();
                    award.SourceTransactionId = reader["SourceTransactionID"] == DBNull.Value ? 0 : Convert.ToInt64(reader["SourceTransactionID"]);
                    if (Convert.ToBoolean(reader["IsKiosk"]) == true)
                    {
                        award.IsKiosk = "Y";
                    }
                    else
                    {
                        award.IsKiosk = string.Empty;
                    }
                    award.PrivateAward = Convert.ToBoolean(reader["IsPrivate"]) == true ? "Y" : "N";
                    bucketAwards.Add(award);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return bucketAwards;
        }

        public static long VoidUploadedAwardBatch(long? batchId, long? bucketAwardID, long UpdatedBy, long userPropertyId, bool isDapOverrideGranted)
        {
            long processedCount = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DatabaseProviderFactory factory = new DatabaseProviderFactory();
                    Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_PlayerAward_Void"))
                    {
                        if (batchId.HasValue)
                            db.AddInParameter(dbCommand, "@BatchID", DbType.Int64, batchId);
                        db.AddInParameter(dbCommand, "@UpdatedBy", DbType.Int32, UpdatedBy);
                        if (bucketAwardID.HasValue)
                            db.AddInParameter(dbCommand, "@BucketAwardID", DbType.Int64, bucketAwardID);
                        db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, userPropertyId);
                        db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, isDapOverrideGranted);
                        db.AddOutParameter(dbCommand, "@ProcessedPlayerCount ", DbType.Int64, 0);
                        db.ExecuteScalar(dbCommand);
                        processedCount = Convert.ToInt64(dbCommand.Parameters[dbCommand.Parameters.Count - 1].Value);
                        scope.Complete();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return processedCount;
        }

        /// <summary>
        /// Usps the uc pl bucket award insert.
        /// </summary>
        /// <param name="bucketAwardTypeId">The bucket award type identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="defaultProperty">The default property.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static long usp_UC_PL_BucketAward_Insert(long bucketAwardTypeId, long playerId, int createdBy, long defaultProperty, DateTime? startDate, DateTime? endDate)
        {
            long transactionId = -1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_PL_BucketAward_Insert");
            try
            {
                db.AddInParameter(dbCommand, "@BucketAwardTypeID", DbType.Int64, bucketAwardTypeId);
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
                db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.Int32, createdBy);
                db.AddInParameter(dbCommand, "@DefaultPropertyID", DbType.Int64, defaultProperty);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, startDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, endDate);
                transactionId = Convert.ToInt64(db.ExecuteScalar(dbCommand));

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return transactionId;
        }

        /// <summary>
        /// Gets the player bucket awards by identifier.
        /// </summary>
        /// <param name="BucketAwardId">The bucket award identifier.</param>
        /// <param name="bucketTransId">The bucket trans identifier.</param>
        /// <returns>
        /// List&lt;BucketAwardDetail&gt;.
        /// </returns>
        public static List<BucketAwardDetail> GetPlayerBucketAwardsByID(long? BucketAwardId, long? bucketTransId)
        {
            List<BucketAwardDetail> bucketAwardList = new List<BucketAwardDetail>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_BucketAward_GetByBucketAwardID");

                if (BucketAwardId != null)
                    db.AddInParameter(dbCommand, "@BucketAwardId", DbType.Int64, BucketAwardId);
                if (bucketTransId != null)
                    db.AddInParameter(dbCommand, "@BucketAwardTransactionID", DbType.Int64, bucketTransId);
                using (var dataSet = db.ExecuteDataSet(dbCommand))
                {
                    if (dataSet.HasData())
                    {
                        DateTimeOffset? defaultRedeemedDate = null;

                        foreach (DataRow drow in dataSet.Tables[0].Rows)
                        {
                            BucketAwardDetail objPlayeBucketAward = new BucketAwardDetail();
                            objPlayeBucketAward.AwardName = SafeDataUtil.SafeString(drow["AwardName"]);
                            objPlayeBucketAward.StartDate = SafeDataUtil.SafeDateTime(drow["StartDate"]);
                            objPlayeBucketAward.EndDate = SafeDataUtil.SafeDateTime(drow["EndDate"]);
                            objPlayeBucketAward.IssuedAmount = SafeDataUtil.SafeDecimal(drow["IssuedAmount"]);
                            objPlayeBucketAward.UserID = SafeDataUtil.SafeString(drow["UserID"]);
                            objPlayeBucketAward.RedeemedAmount = SafeDataUtil.SafeDecimal(drow["RedeemedAmount"]);
                            objPlayeBucketAward.RedeemedDated = drow["RedeemedDated"] == DBNull.Value ? defaultRedeemedDate : DBUtil.Parse<DateTimeOffset>(drow["RedeemedDated"]);
                            objPlayeBucketAward.RedeemedProperty = SafeDataUtil.SafeString(drow["RedeemedProperty"]);
                            objPlayeBucketAward.RedeemedLocation = SafeDataUtil.SafeString(drow["RedeemedLocation"]);
                            objPlayeBucketAward.AvailableAmount = SafeDataUtil.SafeDecimal(drow["AvailableAmount"]);
                            objPlayeBucketAward.Properties = SafeDataUtil.SafeString(drow["Properties"]);
                            objPlayeBucketAward.VoidedDate = drow["VoidedDate"] == DBNull.Value ? defaultRedeemedDate : DBUtil.Parse<DateTimeOffset>(drow["VoidedDate"]);
                            objPlayeBucketAward.Memo = SafeDataUtil.SafeString(drow["Memo"]);
                            objPlayeBucketAward.Status = SafeDataUtil.SafeString(drow["Status"]);
                            bucketAwardList.Add(objPlayeBucketAward);
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return bucketAwardList;
        }

        /// <summary>
        /// Gets the bucket award blackout by type identifier.
        /// </summary>
        /// <param name="BucketAwardTypeId">The bucket award type identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// List&lt;BucketAwardBlackoutDetail&gt;.
        /// </returns>
        public static List<BucketAwardBlackoutDetail> GetBucketAwardBlackoutByTypeID(long? BucketAwardTypeId, long PlayerID)
        {
            List<BucketAwardBlackoutDetail> bucketBlackoutList = new List<BucketAwardBlackoutDetail>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("dbo.UC_X_BucketAwardExclusion_GetByBucketAwardTypeId");
                if (BucketAwardTypeId != null)
                    db.AddInParameter(dbCommand, "@BucketAwardTypeId", DbType.Int64, BucketAwardTypeId);
                if (PlayerID != 0)
                    db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);

                using (var dataSet = db.ExecuteDataSet(dbCommand))
                {
                    if (dataSet.HasData())
                    {
                        foreach (DataRow drow in dataSet.Tables[0].Rows)
                        {
                            BucketAwardBlackoutDetail bucketAwardBlackoutDetail = new BucketAwardBlackoutDetail();
                            bucketAwardBlackoutDetail.Name = SafeDataUtil.SafeString(drow["BlackOutName"]);
                            bucketAwardBlackoutDetail.StartDate = SafeDataUtil.SafeDateTime(drow["StartDate"]);
                            bucketAwardBlackoutDetail.EndDate = SafeDataUtil.SafeDateTime(drow["EndDate"]);
                            bucketAwardBlackoutDetail.DateRange = SafeDataUtil.SafeString(drow["DateRange"]);
                            bucketAwardBlackoutDetail.Type = SafeDataUtil.SafeString(drow["Type"]);
                            bucketAwardBlackoutDetail.Description = SafeDataUtil.SafeString(drow["Description"]);
                            bucketBlackoutList.Add(bucketAwardBlackoutDetail);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return bucketBlackoutList;
        }

        /// <summary>
        /// Gets the not assigned bucket award.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="statusList">The status list.</param>
        /// <returns>
        /// List&lt;BucketAward&gt;.
        /// </returns>
        public static List<BucketAward> GetNotAssignedBucketAward(long playerId, string statusList = "A", List<short> bucketViewId = null, List<int> propertyIds = null, string bucketAwardName = null, bool? IsPrivate = null)
        {
            List<BucketAward> bucketAwardList = new List<BucketAward>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_BucketAward_Get_NotAssignedByPlayer");
                if (playerId != 0)
                    db.AddInParameter(dbCommand, "PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "StatusList", DbType.String, statusList);
                db.AddInParameter(dbCommand, "iRecordSeed", DbType.Int32, 0);
                db.AddInParameter(dbCommand, "iRecordCount", DbType.Int32, 1000000);
                db.AddInParameter(dbCommand, "iSortDesc", DbType.Boolean, 0);

                if (!string.IsNullOrWhiteSpace(bucketAwardName))
                    db.AddInParameter(dbCommand, "BucketAwardName", DbType.AnsiString, bucketAwardName);

                if (bucketViewId != null && bucketViewId.Count > 0)
                {
                    var itemsToPass = bucketViewId.Select(b => new BucketViewIdDetail() { BucketViewId = b });
                    TVP_BucketViewId dataPointStatusTvp = new TVP_BucketViewId(ATI.Loyalty.Common.Shared.GlobalConstants.BucketViewId_TVP);
                    dataPointStatusTvp.AddRange(itemsToPass);
                    dbCommand.Parameters.Add(dataPointStatusTvp.GetInputParameter<BucketViewIdDetail>("@tBucketViewIDs", itemsToPass));
                }

                if (propertyIds != null && propertyIds.Count > 0)
                {
                    var itemsToPassProp = propertyIds.Select(b => new PropertyIdDetail() { PropertyId = b });
                    TVP_PropertyId dataPointStatusTvpProp = new TVP_PropertyId("tProperties");
                    dataPointStatusTvpProp.AddRange(itemsToPassProp);
                    dbCommand.Parameters.Add(dataPointStatusTvpProp.GetInputParameter<PropertyIdDetail>("@tProperties", itemsToPassProp));
                }
                if (IsPrivate.HasValue)
                    db.AddInParameter(dbCommand, "@IsPrivate", DbType.Boolean, IsPrivate.Value);
                var reader = db.ExecuteReader(dbCommand);
                while (reader.Read())
                {
                    BucketAward award = new BucketAward();
                    award.ID = Convert.ToInt64(reader["ID"]);
                    award.NAME = reader["NAME"].ToString();
                    award.StartDate = Convert.ToDateTime(reader["StartDate"]);
                    award.EndDate = Convert.ToDateTime(reader["EndDate"]);
                    award.Amount = Convert.ToDecimal(reader["Amount"]);
                    award.PropertyName = reader["PropertyName"].ToString();
                    award.BucketView = reader["BucketView"].ToString();
                    award.STATUS = reader["Status"].ToString();
                    award.BucketViewID = Convert.ToInt16(reader["BucketViewID"]);
                    if (Convert.ToBoolean(reader["IsKiosk"]) == true)
                    {
                        award.IsKiosk = "Y";
                    }
                    else
                    {
                        award.IsKiosk = string.Empty;
                    }
                    award.PrivateAward = Convert.ToBoolean(reader["IsPrivate"]) == true ? "Y" : "N";
                    bucketAwardList.Add(award);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return bucketAwardList;
        }

        /// <summary>
        /// Gets the link types.
        /// </summary>
        /// <returns>
        /// List&lt;LinkTypeInfo&gt;.
        /// </returns>
        public static List<LinkTypeInfo> GetLinkTypes()
        {
            List<LinkTypeInfo> listLinkType = new List<LinkTypeInfo>();
            bool active = true;
            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_PlayerLinkType_GetAllTableAdapter objLinkTypesAdptr = new usp_UC_X_PlayerLinkType_GetAllTableAdapter();
                SideCar.usp_UC_X_PlayerLinkType_GetAllDataTable playerLinkTypesDataTable = new SideCar.usp_UC_X_PlayerLinkType_GetAllDataTable();
                objLinkTypesAdptr.Fill(playerLinkTypesDataTable, null, null, null, active, null, null, null, null, null, null, null, null, null);
                foreach (var item in playerLinkTypesDataTable)
                {

                    LinkTypeInfo objLinkType = new LinkTypeInfo();
                    objLinkType.ID = item["ID"] == DBNull.Value ? 0 : item.ID;
                    objLinkType.Name = item[NAME] == DBNull.Value ? "" : item.Name;
                    listLinkType.Add(objLinkType);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return listLinkType;

        }

        /// <summary>
        /// Verifies the player linking.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="linkedplayerID">The linkedplayer identifier.</param>
        /// <param name="PlayerLinkType">Type of the player link.</param>
        /// <returns>
        /// List&lt;System.String&gt;.
        /// </returns>
        public static List<string> VerifyPlayerLinking(long playerID, long linkedplayerID, long PlayerLinkType)
        {
            List<string> listLinkRules = new List<string>();
            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_PL_PlayerLink_IsValidTableAdapter objIsValidLinkAdptr = new usp_UC_PL_PlayerLink_IsValidTableAdapter();
                SideCar.usp_UC_PL_PlayerLink_IsValidDataTable isValidLinkDataTable = new SideCar.usp_UC_PL_PlayerLink_IsValidDataTable();
                objIsValidLinkAdptr.Fill(isValidLinkDataTable, playerID, linkedplayerID, PlayerLinkType);
                foreach (var item in isValidLinkDataTable)
                {

                    string linkRule = string.Empty;
                    linkRule = item["QualifiedRules"] == DBNull.Value ? string.Empty : item.QualifiedRules;
                    listLinkRules.Add(linkRule);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return listLinkRules;

        }

        /// <summary>
        /// Gets the cash back earning history.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        /// List&lt;CashBackEarning&gt;.
        /// </returns>
        public static List<CashBackEarning> GetCashBackEarningHistory(long PlayerId)
        {
            List<CashBackEarning> runningBalances = new List<CashBackEarning>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_PointEarningDetail_GetPlayerWise");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, PlayerId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new CashBackEarning();
                        data.RowId = DataParser.GetSafeLong(reader, "ROWId", 0);
                        data.TransactionDate = DataParser.GetSafeString(reader, "TransactionDate", string.Empty);
                        data.Earned = TruncateDecimal(DataParser.GetSafeDecimal(reader, "Earned", 0), 2);
                        data.BucketTypeID = DataParser.GetSafeLong(reader, "BucketTypeID", 0);
                        runningBalances.Add(data);
                    }
                    reader.NextResult();

                    while (reader.Read())
                    {
                        var data = new CashBackEarningTransactions();

                        data.TransDate = DataParser.GetSafeDateTime(reader, "TransDate", DateTime.MinValue);
                        data.TransactionDate = DataParser.GetSafeString(reader, "TransactionDate", string.Empty);
                        data.TransactionTypeName = DataParser.GetSafeString(reader, "TransactionTypeName", string.Empty);
                        data.Earned = TruncateDecimal(DataParser.GetSafeDecimal(reader, "Earned", 0), 2);
                        data.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        data.BucketTypeID = DataParser.GetSafeLong(reader, "BucketTypeID", 0);
                        data.DetailID = DataParser.GetSafeLong(reader, "DetailID", 0);
                        data.FlexRuleName = DataParser.GetSafeString(reader, "FlexRuleName", string.Empty);

                        if (runningBalances.Exists(x => x.TransactionDate == data.TransactionDate))
                        {
                            var runningB = runningBalances.First(x => x.TransactionDate == data.TransactionDate);
                            if (runningB.Transactions == null)
                                runningB.Transactions = new List<CashBackEarningTransactions>();
                            runningB.Transactions.Add(data);
                        }
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return runningBalances;
        }

        /// <summary>
        /// Truncates the decimal.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="precision">The precision.</param>
        /// <returns>
        /// System.Decimal.
        /// </returns>
        public static decimal TruncateDecimal(decimal value, int precision)
        {
            decimal step = (decimal)Math.Pow(10, precision);
            long tmp = (long)Math.Truncate(step * value);
            return tmp / step;
        }

        #region Issue Comp
        /// <summary>
        /// Gets the type of the outlet.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns>
        /// List&lt;TypeInfo&gt;.
        /// </returns>
        public static List<ATI.Loyalty.Lite.Entity.TypeInfo> GetOutletType(long ID = 0)
        {
            var lstOutletType = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                var objAdapter = new usp_UC_X_OutletType_GetAllTableAdapter();
                var objTable = new SideCar.usp_UC_X_OutletType_GetAllDataTable();
                objAdapter.Fill(objTable, ID, string.Empty);
                lstOutletType.AddRange(Enumerable.Select(objTable, item => new ATI.Loyalty.Lite.Entity.TypeInfo
                {
                    TypeID = item.OutletTypeId,
                    TypeName = item.OutletType,
                    TypeDesc = item.OutletTypeDesc,
                    Active = item.Active
                }));
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }
            return lstOutletType;
        }

        /// <summary>
        /// Gets the type of the comp items by outlet.
        /// </summary>
        /// <param name="CompTypeId">The comp type identifier.</param>
        /// <param name="ADGroupList">The ad group list.</param>
        /// <returns>
        /// List&lt;CompItemInfo&gt;.
        /// </returns>
        public static List<CompItemInfo> GetCompItemsByOutletType(long CompTypeId, string ADGroupList)
        {
            var lstCompItems = new List<CompItemInfo>();
            try
            {
                var objAdapter = new Usp_LoadCompItemsByCompTypeTableAdapter();
                var objTable = new SideCar.Usp_LoadCompItemsByCompTypeDataTable();
                objAdapter.Fill(objTable, CompTypeId, ADGroupList);
                lstCompItems.AddRange(Enumerable.Select(objTable, item => new CompItemInfo
                {
                    OutletID = item.OutletId,
                    CompItemID = item.CompItemID,
                    FormID = item.FormId,
                    CompItem = item.CompName,
                    CompValue = item.CompValue,
                    CompDollarLImit = item.CompDollarLImit,
                    AutoSettle = item.AutoSettle
                }));
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }
            return lstCompItems;
        }

        public static List<OutletInfo> GetOutlets(long outletId, string outletName, bool active)
        {
            var lstOutletInfo = new List<OutletInfo>();
            try
            {
                var objAdapter = new usp_UC_X_Outlet_GetTableAdapter();
                var objTable = new SideCar.usp_UC_X_Outlet_GetDataTable();
                objAdapter.Fill(objTable, outletId, string.IsNullOrEmpty(outletName) ? null : outletName, active);
                lstOutletInfo.AddRange(Enumerable.Select(objTable, item => new OutletInfo
                {
                    OutletID = item.OutletID,
                    OutletName = item.OutletName,
                    OutletDesc = item.OutletDesc,
                    PropertyID = item.PropertyID,
                    Active = item.Active
                }));
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = "Loyalty Lite"
                };
                LogError(objErr);
            }
            return lstOutletInfo;
        }

        /// <summary>
        /// Validates the user for issue comp.
        /// </summary>
        /// <param name="OutletId">The outlet identifier.</param>
        /// <param name="ADGroupList">The ad group list.</param>
        /// <returns>
        /// List&lt;OutletInfo&gt;.
        /// </returns>
        public static List<OutletInfo> ValidateUserForIssueComp(long OutletId, string ADGroupList)
        {
            var lstIssueCompUserDtl = new List<OutletInfo>();
            try
            {
                var objAdapter = new Usp_ValidateUserForIssueCompTableAdapter();
                var objTable = new SideCar.Usp_ValidateUserForIssueCompDataTable();
                objAdapter.Fill(objTable, OutletId, ADGroupList);
                lstIssueCompUserDtl.AddRange(Enumerable.Select(objTable, item => new OutletInfo
                {
                    OutletName = item.ADGroupId,
                    CompDollarLimit = item.CompDollarLImit
                }));
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }
            return lstIssueCompUserDtl;
        }

        #region Audit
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
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool InsertCompDetailsAUDIT(long lnPlayerId, DateTime dtGamingDate, DateTime dtActualDateTime, string strPlayerCompID,
           string strAccountID, decimal decPlayerCompBalance, string strCompItemId, string strCompName, string strCompDesc, decimal decCompQuantity,
           decimal decCompGross, decimal decCompAmount, string strCompAutoRedeem, string strCompStatus)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_AUD_IssueCompDetailAudit_Insert");
            try
            {

                if (lnPlayerId != 0)
                    db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, lnPlayerId);
                db.AddInParameter(dbCommand, GAMINGDATE_PARAM, DbType.DateTime, dtGamingDate);
                db.AddInParameter(dbCommand, "@ActualDateTime", DbType.DateTime, dtActualDateTime);
                db.AddInParameter(dbCommand, "@PlayerCompID", DbType.String, strPlayerCompID);
                db.AddInParameter(dbCommand, "@AccountID", DbType.String, strAccountID);
                db.AddInParameter(dbCommand, "@PlayerCompBalance", DbType.Decimal, decPlayerCompBalance);
                db.AddInParameter(dbCommand, "@CompItemId", DbType.String, strCompItemId);
                db.AddInParameter(dbCommand, "@CompName", DbType.String, strCompName);
                db.AddInParameter(dbCommand, "@CompDesc", DbType.String, strCompDesc);
                db.AddInParameter(dbCommand, "@CompQuantity", DbType.Decimal, decCompQuantity);
                db.AddInParameter(dbCommand, "@CompGross", DbType.Decimal, decCompGross);
                db.AddInParameter(dbCommand, "@CompAmount", DbType.Decimal, decCompAmount);
                db.AddInParameter(dbCommand, "@CompAutoRedeem", DbType.String, strCompAutoRedeem);
                db.AddInParameter(dbCommand, "@CompStatus", DbType.String, strCompStatus);
                long iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                if (iret >= 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return false;
            }
        }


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
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int InsertCompIssuanceLog(long lnPlayerID, long lnPropertyID,
         long lnCompdetailID, string strIssuedBy, string strIssuedIP, string strSupervisor, string strSupervisorComments)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("UC_L_CompIssuanceLog_ins");
            try
            {

                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, lnPlayerID);
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, lnPropertyID);
                db.AddInParameter(dbCommand, "@CompDetailId", DbType.Int64, lnCompdetailID);
                db.AddInParameter(dbCommand, "@IssuedBy", DbType.String, strIssuedBy);
                db.AddInParameter(dbCommand, "@IssuedIP", DbType.String, strIssuedIP);
                db.AddInParameter(dbCommand, "@Supervisor", DbType.String, strSupervisor);
                db.AddInParameter(dbCommand, "@SupervisorComments", DbType.String, strSupervisorComments);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return 0;
            }
        }

        /// <summary>
        /// Inserts the comp exception log.
        /// </summary>
        /// <param name="lnCompDetailID">The ln comp detail identifier.</param>
        /// <param name="lnReasonCodeID">The ln reason code identifier.</param>
        /// <param name="strExceptionLog">The string exception log.</param>
        /// <param name="strCreatedBy">The string created by.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int InsertCompExceptionLog(long lnCompDetailID, long lnReasonCodeID,
        string strExceptionLog, string strCreatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_PL_CompException_Insert");
            try
            {

                db.AddInParameter(dbCommand, "@CompDetailID", DbType.Int64, lnCompDetailID);
                db.AddInParameter(dbCommand, "@ReasonCodeID", DbType.Int64, lnReasonCodeID);
                db.AddInParameter(dbCommand, "@ExceptionLog", DbType.String, strExceptionLog);
                db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, strCreatedBy);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, strCreatedBy);
                db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DateTime.Now);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return 0;
            }
        }
        #endregion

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
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet InsertCompDetails(long lnPlayerId, long lnPropId, long lnCompTransID, long lnOutletID, long lnCompItemID, decimal decCompAmount,
            decimal decCompGross, int intCompQuantity, string strCompStatus, DateTime dtTransactionDate, DateTime dtGamingDate, string strCompDesc,
            string strTransStation, decimal decPlayerCompBalance, string strCreatedBy, DateTime dtCreateddate, string strTransEmployee, long adGroupId)
        {
            DataSet dsResult = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dtCreateddate = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, lnPropId);
            dbCommand = db.GetStoredProcCommand("usp_UC_PL_CompDetail_Insert");
            try
            {

                if (lnPlayerId != 0)
                    db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, lnPlayerId);
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, lnPropId);
                db.AddInParameter(dbCommand, "@CompTransID", DbType.Int64, lnCompTransID);
                db.AddInParameter(dbCommand, "@OutletID", DbType.Int64, lnOutletID);
                db.AddInParameter(dbCommand, "@CompItemID", DbType.Int64, lnCompItemID);
                db.AddInParameter(dbCommand, "@CompAmount", DbType.Decimal, decCompAmount);
                db.AddInParameter(dbCommand, "@CompGross", DbType.Decimal, decCompGross);
                db.AddInParameter(dbCommand, "@CompQuantity", DbType.Decimal, intCompQuantity);
                db.AddInParameter(dbCommand, "@CompStatus", DbType.String, strCompStatus);
                db.AddInParameter(dbCommand, "@TransactionDate", DbType.DateTime, dtTransactionDate);
                db.AddInParameter(dbCommand, GAMINGDATE_PARAM, DbType.DateTime, dtGamingDate);
                db.AddInParameter(dbCommand, "@CompDesc", DbType.String, strCompDesc);
                db.AddInParameter(dbCommand, "@TransStation", DbType.String, strTransStation);
                db.AddInParameter(dbCommand, "@PlayerCompBalance", DbType.Decimal, decPlayerCompBalance);
                db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, strCreatedBy);
                db.AddInParameter(dbCommand, "@Createddate", DbType.DateTime, dtCreateddate);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, strCreatedBy);
                db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, dtCreateddate);
                db.AddInParameter(dbCommand, "@TransEmployee", DbType.String, strTransEmployee);
                db.AddInParameter(dbCommand, "@IsManualDate", DbType.Boolean, true);
                if (adGroupId > 0)
                    db.AddInParameter(dbCommand, "@ADGroupID", DbType.Int64, adGroupId);
                dsResult = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return dsResult;
            }
            return dsResult;
        }

        /// <summary>
        /// Gets the comp details by identifier.
        /// </summary>
        /// <param name="lnCompDetailId">The ln comp detail identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetCompDetailsById(long lnCompDetailId)
        {
            DataSet dsResult = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_getCompIssuedetailForPrint");
            try
            {

                if (lnCompDetailId != 0)
                    db.AddInParameter(dbCommand, "@CompDetailId", DbType.Int64, lnCompDetailId);
                dsResult = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return dsResult;
            }
            return dsResult;
        }

        /// <summary>
        /// Gets the comp issue details.
        /// </summary>
        /// <param name="CompDetailid">The comp detailid.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetCompIssueDetails(long CompDetailid)
        {
            DataSet dsComp = new DataSet();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_getCompIssuedetailForPrint");

            if (CompDetailid != 0)
            {
                db.AddInParameter(dbCommand, "@CompDetailid", DbType.Int64, CompDetailid);
            }
            try
            {
                dsComp = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }
            return dsComp;

        }

        /// <summary>
        /// Gets the forms.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns>
        /// List&lt;TypeInfo&gt;.
        /// </returns>
        public static List<ATI.Loyalty.Lite.Entity.TypeInfo> GetForms(long ID = 0)
        {
            var lstForm = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                var objAdapter = new usp_UC_X_Form_GetTableAdapter();
                var objTable = new SideCar.usp_UC_X_Form_GetDataTable();
                if (ID == 0)
                    objAdapter.Fill(objTable, null);
                else
                    objAdapter.Fill(objTable, ID);
                lstForm.AddRange(Enumerable.Select(objTable, item => new ATI.Loyalty.Lite.Entity.TypeInfo
                {
                    TypeID = item.FormId,
                    TypeName = item.FormName,
                    TypeDesc = item.IsFormDescNull() ? "" : item.FormDesc,
                    FormXML = item.IsFormXMLNull() ? "" : item.FormXML,
                    Active = item.activeFlag
                }));
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }
            return lstForm;
        }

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
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue,
         string StrOriginalValue, long lnPlayerID, long lnPropertyID, OverRideType lnOverrideTypeId, string StrCreatedBy, long transactionID, long? reasonID, long? passwordUsed)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("UC_L_OverrideLog_Ins");
            try
            {

                db.AddInParameter(dbCommand, "@IPAddress", DbType.String, strIPAddress);
                db.AddInParameter(dbCommand, "@Comments", DbType.String, strComments);
                db.AddInParameter(dbCommand, "@SupervisorLogin", DbType.String, strSupervisorLogin);
                db.AddInParameter(dbCommand, "@LoginUserName", DbType.String, strLoginUserName);
                db.AddInParameter(dbCommand, "@NewValue", DbType.String, strNewValue);
                db.AddInParameter(dbCommand, "@OriginalValue", DbType.String, StrOriginalValue);
                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, lnPlayerID);
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, lnPropertyID);
                db.AddInParameter(dbCommand, "@OverrideTypeId", DbType.Int64, Convert.ToInt64(lnOverrideTypeId));
                db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, StrCreatedBy);
                if (transactionID != 0) db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, transactionID);
                if (reasonID != null) db.AddInParameter(dbCommand, "@ReasonID", DbType.Int64, reasonID);
                if (passwordUsed != null) db.AddInParameter(dbCommand, "@PasswordUsed", DbType.Boolean, passwordUsed);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return 0;
            }
        }

        /// <summary>
        /// Validates the property configuration.
        /// </summary>
        /// <param name="StrPropertyList">The string property list.</param>
        /// <param name="lnPlayerId">The ln player identifier.</param>
        /// <param name="StrConfigCode">The string configuration code.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool ValidatePropertyConfig(string StrPropertyList, long lnPlayerId, string StrConfigCode)
        {
            DataSet dsPropertyPlay = new DataSet();
            bool blFlag = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand Dbcmd = db.GetStoredProcCommand("USP_UC_X_PROPCONFIG_VALIDATE");
            db.AddInParameter(Dbcmd, "PropertyList", DbType.String, StrPropertyList);
            db.AddInParameter(Dbcmd, "PlayerId", DbType.Int64, lnPlayerId);
            db.AddInParameter(Dbcmd, "ConfigCode", DbType.String, StrConfigCode);
            try
            {
                dsPropertyPlay = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }
            blFlag = Convert.ToBoolean(dsPropertyPlay.Tables[0].Rows[0][0]);
            return Convert.ToBoolean(dsPropertyPlay.Tables[0].Rows[0][0]);
        }
        #endregion

        /// <summary>
        /// Gets the player optin types.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// List&lt;PlayerOptin&gt;.
        /// </returns>
        public static List<PlayerOptin> GetPlayerOptinTypes(long playerId)
        {
            List<PlayerOptin> listOptinTypes = new List<PlayerOptin>();

            try
            {
                HALo.SideCar.Business.SideCarTableAdapters.usp_UC_PL_Optin_GetCurrentTableAdapter objOptinTypeAdptr = new usp_UC_PL_Optin_GetCurrentTableAdapter();
                SideCar.usp_UC_PL_Optin_GetCurrentDataTable optinTypeDataTable = new SideCar.usp_UC_PL_Optin_GetCurrentDataTable();
                objOptinTypeAdptr.Fill(optinTypeDataTable, playerId);
                foreach (var item in optinTypeDataTable)
                {
                    PlayerOptin type = new PlayerOptin();
                    type.OptinTypeId = item.OptinTypeID;
                    type.OptinType = item.OptinType;
                    try
                    {
                        type.OptinId = item.OptinID;
                    }
                    catch { }
                    type.OptinTypeDesc = item.OptinTypeDesc;
                    type.Active = item.Active;

                    listOptinTypes.Add(type);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }


            return listOptinTypes;
        }

        /// <summary>
        /// Inserts the player optins.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="optinTypeId">The optin type identifier.</param>
        /// <param name="flag">if set to <c>true</c> [flag].</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool InsertPlayerOptins(string universalPlayerId, int optinTypeId, bool flag)
        {
            bool returnValue = true;
            try
            {
                //SideCarTableAdapters.USP_UC_PL_RegistrationOptins_InsertTableAdapter objOptinInsertAdptr = new USP_UC_PL_RegistrationOptins_InsertTableAdapter();
                //SideCar.USP_UC_PL_RegistrationOptins_InsertDataTable optinTypeInsertDataTable = new SideCar.USP_UC_PL_RegistrationOptins_InsertDataTable();
                //objOptinInsertAdptr.Fill(optinTypeInsertDataTable, universalPlayerId, optinTypeId, flag);
                HALo.SideCar.Business.SideCarTableAdapters.QueriesTableAdapter objQery = new HALo.SideCar.Business.SideCarTableAdapters.QueriesTableAdapter();
                objQery.USP_UC_PL_RegistrationOptins_Insert(universalPlayerId, optinTypeId, flag);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

                returnValue = false;
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the earning table ratings by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public static List<EarningRatingTableDetail> GetEarningTableRatingsById(long iRatingId)
        {
            var objList = new List<EarningRatingTableDetail>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("UC_PL_RatingTableGames_getbyId");
            try
            {
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, iRatingId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        var data = new EarningRatingTableDetail();
                        {
                            data.PlayerId = reader.GetInt64(reader.GetOrdinal("PlayerId"));
                            data.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                            data.RatingType = DataParser.GetSafeString(reader, "RatingType", string.Empty);
                            data.GameDate = DataParser.GetSafeDateTime(reader, "GameDate", DateTime.MinValue);
                            data.LocationID = DataParser.GetSafeString(reader, "LocationID", string.Empty);
                            data.GameID = DataParser.GetSafeString(reader, "GameID", string.Empty);
                            data.DeptID = DataParser.GetSafeString(reader, "DeptID", string.Empty);
                            data.AreaID = DataParser.GetSafeString(reader, "AreaID", string.Empty);
                            data.TimePlayed = DataParser.GetSafeInt(reader, "TimePlayed", 0);

                            data.MarkerBuyIn = DataParser.GetSafeDecimal(reader, "MarkerBuyIn", 0);
                            data.CpvBuyIn = DataParser.GetSafeDecimal(reader, "CpvBuyIn", 0);
                            data.OtherBuyIn = DataParser.GetSafeDecimal(reader, "OtherBuyIn", 0);
                            data.TotalBuyIn = DataParser.GetSafeDecimal(reader, "TotalBuyIn", 0);
                            data.CashBuyIn = DataParser.GetSafeDecimal(reader, "CashBuyIn", 0);
                            data.MoneyBuyIn = DataParser.GetSafeDecimal(reader, "MoneyBuyIn", 0);

                            data.ChipIn = DataParser.GetSafeDecimal(reader, "ChipIn", 0);
                            data.ChipOut = DataParser.GetSafeDecimal(reader, "ChipOut", 0);
                            data.RedeemCash = DataParser.GetSafeDecimal(reader, "RedeemCash", 0);
                            data.RedeemChip = DataParser.GetSafeDecimal(reader, "RedeemChip", 0);
                            data.RatedBy = DataParser.GetSafeDecimal(reader, "RatedBy", 0);
                            data.CalcTheoPct = DataParser.GetSafeDecimal(reader, "CalcTheoPct", 0);
                            data.TableAveBet = DataParser.GetSafeDecimal(reader, "TableAveBet", 0);
                            data.TableActualwin = DataParser.GetSafeDecimal(reader, "TableActualwin", 0);
                            data.TableTheoWin = DataParser.GetSafeDecimal(reader, "TableTheoWin", 0);
                            data.UniversalPlayerID = DataParser.GetSafeString(reader, "UniversalPlayerID", string.Empty);
                            data.RatingSourceID = DataParser.GetSafeString(reader, "RatingSourceID", string.Empty);
                        }
                        ;
                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return objList;
            }
            return objList;
        }

        /// <summary>
        /// Gets the earning slot rating by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public static List<EarningRatingSlotDetail> GetEarningSlotRatingById(long iRatingId)
        {
            var objList = new List<EarningRatingSlotDetail>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("UC_PL_RatingSlotGames_getbyId");
            try
            {
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, iRatingId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        var data = new EarningRatingSlotDetail();

                        data.PlayerId = reader.GetInt64(reader.GetOrdinal("PlayerId"));
                        data.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        data.RatingType = DataParser.GetSafeString(reader, "RatingType", string.Empty);
                        data.GameDate = DataParser.GetSafeDateTime(reader, "GameDate", DateTime.MinValue);
                        data.AssetNumber = DataParser.GetSafeString(reader, "AssetNumber", string.Empty);
                        data.GameID = DataParser.GetSafeString(reader, "GameID", string.Empty);
                        data.DenomId = DataParser.GetSafeDecimal(reader, "DenomId", 0);
                        data.TimePlayed = DataParser.GetSafeInt(reader, "TimePlayed", 0);

                        data.EftIn = DataParser.GetSafeDecimal(reader, "EftIn", 0);
                        data.WatIn = DataParser.GetSafeDecimal(reader, "WatIn", 0);
                        data.PromoIn = DataParser.GetSafeDecimal(reader, "PromoIn", 0);
                        data.TotalBuyIn = DataParser.GetSafeDecimal(reader, "TotalBuyIn", 0);
                        data.JackpotsWon = DataParser.GetSafeDecimal(reader, "JackpotsWon", 0);
                        data.CalcTheoPct = DataParser.GetSafeDecimal(reader, "CalcTheoPct", 0);

                        data.SlotAvgBet = DataParser.GetSafeDecimal(reader, "SlotAvgBet", 0);
                        data.SlotActualwin = DataParser.GetSafeDecimal(reader, "SlotActualwin", 0);
                        data.SlotTheoWin = DataParser.GetSafeDecimal(reader, "SlotTheoWin", 0);
                        data.ThemeID = DataParser.GetSafeString(reader, "ThemeID", string.Empty);

                        data.PlayedDenomInMoney = DataParser.GetSafeString(reader, "PlayedDenomInMoney", string.Empty);
                        data.GameParPercentage = DataParser.GetSafeDecimal(reader, "GameParPercentage", 0);
                        data.SubGameNumber = DataParser.GetSafeInt(reader, "SubGameNumber", 0);
                        data.SubGameDescription = DataParser.GetSafeString(reader, "SubGameDescription", string.Empty);
                        data.MGMDEnabled = DataParser.GetSafeString(reader, "MgMDEnabled", string.Empty);

                        data.SessionID = (DataParser.GetSafeLong(reader, "SessionID", 0) > 0) ? DataParser.GetSafeLong(reader, "SessionID", 0).ToString() : string.Empty;
                        data.GameSequence = (DataParser.GetSafeInt(reader, "GameSequence", 0) > 0) ? DataParser.GetSafeInt(reader, "GameSequence", 0).ToString() : string.Empty;
                        data.PayTableID = DataParser.GetSafeString(reader, "PayTableID", string.Empty);
                        data.AdditionalGameID = DataParser.GetSafeString(reader, "AdditionalGameID", string.Empty);
                        data.MeterDenomination = (DataParser.GetSafeDecimal(reader, "MeterDenomination", 0) > 0) ? DataParser.GetSafeDecimal(reader, "MeterDenomination", 0).ToString() : string.Empty;
                        data.SlotSubGameThemeID = DataParser.GetSafeString(reader, "SlotSubGameThemeID", string.Empty);

                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return objList;
            }
            return objList;
        }

        /// <summary>
        /// Gets the earning retail rating by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public static List<EarningRetailRatingDetail> GetEarningRetailRatingById(long iRatingId)
        {
            var objList = new List<EarningRetailRatingDetail>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("usp_UC_PL_RatingRetail_Get");
            try
            {
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, iRatingId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        var data = new EarningRetailRatingDetail();
                        {

                            data.CheckNumber = DataParser.GetSafeString(reader, "CheckNumber", string.Empty);
                            data.RetailOutletID = DataParser.GetSafeString(reader, "RetailOutletID", string.Empty);
                            data.IssueEmployee = DataParser.GetSafeString(reader, "IssueEmployee", string.Empty);
                            data.StoreDescription = DataParser.GetSafeString(reader, "StoreDescription", string.Empty);
                            data.RoomAmount = DataParser.GetSafeDecimal(reader, "RoomAmount", 0);
                            data.FoodAmount = DataParser.GetSafeDecimal(reader, "FoodAmount", 0);
                            data.BeverageAmount = DataParser.GetSafeDecimal(reader, "BeverageAmount", 0);
                            data.TransportationAmount = DataParser.GetSafeDecimal(reader, "TransportationAmount", 0);
                            data.SpaAmount = DataParser.GetSafeDecimal(reader, "SpaAmount", 0);
                            data.RetailAmount = DataParser.GetSafeDecimal(reader, "RetailAmount", 0);
                            data.MiscAmount = DataParser.GetSafeDecimal(reader, "MiscAmount", 0);
                            data.Tax = DataParser.GetSafeDecimal(reader, "Tax", 0);
                            data.Tip = DataParser.GetSafeDecimal(reader, "Tip", 0);

                        }
                        ;
                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return objList;
            }
            return objList;
        }


        /// <summary>
        /// Gets the offer reason.
        /// </summary>
        /// <returns>
        /// List&lt;OfferReasonCode&gt;.
        /// </returns>
        public static List<OfferReasonCode> GetOfferReason()
        {
            List<OfferReasonCode> reasons = new List<OfferReasonCode>();
            try
            {
                DataSet ds = new DataSet();
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferReason_Get");
                ds = db.ExecuteDataSet(dbCommand);
                foreach (DataRow drow in ds.Tables[0].Rows)
                {
                    reasons.Add(new OfferReasonCode { ReasonCodeId = Convert.ToInt64(drow["ID"]), Reason = drow["Reason"].ToString() });
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return reasons;

        }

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
        /// <param name="isDapOverride">if set to <c>true</c> [is dap override].</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static long RedeemOffer(long playerofferId, decimal redemptionAmount, string redeemedBy, long? OutletId, long RedeemPropertyID, string overrideBy = null, long? playerId = null, long? propertyId = null, long? reasonCodeId = null, string source = null, long? sourcePropertyID = null, string authorizerID = null, bool? isDapOverride = false)
        {
            long mresult = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            var currDefaultPropertyTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, RedeemPropertyID);
            dbCommand = db.GetStoredProcCommand(PROC_OFFER_REDEEM);
            try
            {
                db.AddInParameter(dbCommand, PLAYEROFFERID, DbType.Int64, playerofferId);
                db.AddInParameter(dbCommand, REDEMPTIONAMOUNT, DbType.Decimal, redemptionAmount);
                if (OutletId != null)
                {
                    db.AddInParameter(dbCommand, OUTLETID, DbType.Int64, OutletId);
                }
                db.AddInParameter(dbCommand, REDEEMEDBY, DbType.String, redeemedBy);
                db.AddInParameter(dbCommand, REDEEMPROPERTYID, DbType.Int64, RedeemPropertyID);
                db.AddInParameter(dbCommand, MEMO, DbType.AnsiString, redeemedBy + SIDECAR_HYPHEN);
                db.AddInParameter(dbCommand, SOURCE, DbType.String, source);
                db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, sourcePropertyID);
                db.AddInParameter(dbCommand, USERID, DbType.String, redeemedBy);
                db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.String, authorizerID);
                db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, currDefaultPropertyTime);
                db.AddInParameter(dbCommand, ISDAPOVERRIDE, DbType.Boolean, isDapOverride);
                long transactionId = 0;
                transactionId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                mresult = transactionId;
                if (transactionId > 0)
                {
                    if (overrideBy != null)
                    {
                        InsertOverridingLog(string.Empty, string.Empty, overrideBy, redeemedBy, string.Empty, string.Empty, playerId.Value, propertyId, OverRideType.RedeemOffer, "Sidecar", reasonCodeId, true, transactionId);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return mresult;
        }

        /// <summary>
        /// Gets the name of the offer printer.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string GetOfferPrinterName()
        {
            string sCardPrinterName = "OfferXPS";
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_GetOfferPrintername");

            try
            {
                sCardPrinterName = db.ExecuteScalar(dbCommand).ToString();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return sCardPrinterName;
        }

        public static long GetTransactionTypeId(string transactionTypeName)
        {
            long transactionTypeId = 0;

            HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_TransactionType_GetFirstTableAdapter adptr = new HALo.SideCar.Business.SideCarTableAdapters.usp_UC_X_TransactionType_GetFirstTableAdapter();
            SideCar.usp_UC_X_TransactionType_GetFirstDataTable dt = new SideCar.usp_UC_X_TransactionType_GetFirstDataTable();

            try
            {
                adptr.Fill(dt, null, null, transactionTypeName, null, null, null, null, null, null);
                if (dt.Count > 0)
                {
                    transactionTypeId = dt[0].TransactionTypeID;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return transactionTypeId;
        }

        /// <summary>
        /// Method to adjust Player Tier point Details
        /// </summary>
        /// <param name="objStatus">The object status.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        /// <exception cref="System.Exception"></exception>
        public static bool InsertTierPointDetailsTheoCalc(StatusPointInfo objStatus)
        {
            if (objStatus != null)
            {
                // Need to get the UniversalPlayerId from the PlayerId
                String universalPlayerId = String.Empty;
                String propertyCode = String.Empty;
                var objEvent = new EventLogInfo();
                objEvent.MethodName = INSERTTIERPOINTDETAILTHEOCALC;

                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYER_GET_BY_KEY);
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, objStatus.PlayerID);

                try
                {
                    // Get the Universal Player ID
                    using (var reader = db.ExecuteReader(dbCommand))
                    {
                        if (reader.Read())
                        {
                            universalPlayerId = reader.GetString(1);
                            objEvent.Message =
                                String.Format(
                                    GOTUNIVERSALPLAYERID_MESSAGE,
                                    universalPlayerId, objStatus.PlayerID, propertyCode);
                            logEvent(objEvent);
                        }
                        else
                            throw new Exception(
                                String.Format(MATCHING_UNIVERSALPLAYERID_MESSAGE,
                                    objStatus.PlayerID));
                    }
                }
                catch (Exception ex)
                {
                    // Unable to get the player ID
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = ex.ToString();
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);

                    return false;
                }

                try
                {
                    PennUnivDBDB pudbdb = new PennUnivDBDB();

                    UC_X_Property property = pudbdb.usp_UC_X_Property_GetByKey(objStatus.PropertyID);

                    if (property != null)
                    {
                        propertyCode = property.CorpProp;
                    }
                }
                catch (Exception ex)
                {
                    // Unable to get the property code
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = ex.ToString();
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);

                    return false;
                }


                // Adjust the tier credit
                db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                dbCommand = db.GetStoredProcCommand(USP_UC_PL_TIERCREDITADJUST_SIDECAR);
                db.AddInParameter(dbCommand, UNIVPLAYERID, DbType.String, universalPlayerId);
                db.AddInParameter(dbCommand, TIERPOINT_PARAM, DbType.Decimal, objStatus.TierPoint);
                db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, objStatus.CreatedBy);
                db.AddInParameter(dbCommand, UPDATED_BY, DbType.String, objStatus.UpdatedBy);
                db.AddInParameter(dbCommand, PROPERTYCODE_PARAM, DbType.String, propertyCode);
                db.AddInParameter(dbCommand, GAMINGDATE_PARAM, DbType.DateTime, objStatus.LogTransactionDate);
                db.AddOutParameter(dbCommand, "@TierPointDetailID", DbType.Int64, 0);

                objEvent.Message = String.Format(CALLING_USP_UC_PL_TIERCREDITADJUST_MESSAGE,
                                                 universalPlayerId, objStatus.TierPoint, objStatus.CreatedBy, objStatus.UpdatedBy, propertyCode);
                logEvent(objEvent);

                try
                {
                    long transactionId = 0;
                    db.ExecuteNonQuery(dbCommand);
                    transactionId = Convert.ToInt64(db.GetParameterValue(dbCommand, "@TierPointDetailID"));
                    if (transactionId > 0)
                    {
                        InsertOverridingLog(string.Empty, objStatus.ValidateComments, objStatus.LoggedInUser, objStatus.LoggedInUser, string.Empty, string.Empty, objStatus.PlayerID, objStatus.PropertyID, OverRideType.AdjustTierPoint, SIDE_CAR, objStatus.ReasonCodeId, objStatus.PasswordEntered, transactionId);
                        objEvent.Message = String.Format(CALL_SUCCESSFULL);
                        logEvent(objEvent);
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = ex.ToString();
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);
                }
            }

            return false;
        }

        /// <summary>
        /// Method to insert the cashback point details of a player.
        /// </summary>
        /// <param name="objCashbackPoint">The object cashback point.</param>
        /// <returns>
        /// true or false
        /// </returns>
        public static bool InsertCashbackPointsAdjustmentTheoCalc(CashbackPointInfo objCashbackPoint)
        {
            bool mresult = false;
            long transactionId = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PointAdjustment_Insert_Sidecar");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, objCashbackPoint.PlayerID);
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, objCashbackPoint.PropertyID);
                db.AddInParameter(dbCommand, "@Adjustmentdate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, GAMINGDATE_PARAM, DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "@AdjustmentAmount", DbType.Decimal, Math.Abs(objCashbackPoint.Earned ?? 0));
                db.AddInParameter(dbCommand, "@AdjustmentAction", DbType.String, ((objCashbackPoint.Earned ?? 0) > 0) ? "D" : "W");
                db.AddInParameter(dbCommand, "@TransEmployee", DbType.String, objCashbackPoint.LoggedInUser);
                db.AddInParameter(dbCommand, "@Transstation", DbType.String, "Oasis Loyalty Lite");
                db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, objCashbackPoint.LoggedInUser);
                db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objCashbackPoint.LoggedInUser);
                db.AddInParameter(dbCommand, "@transactionType", DbType.String, objCashbackPoint.TransactionType);
                var ret = db.ExecuteScalar(dbCommand);
                transactionId = Convert.ToInt64(ret);

                if (transactionId > 0)
                {
                    InsertOverridingLog(string.Empty, objCashbackPoint.ValidateComments, objCashbackPoint.LoggedInUser, objCashbackPoint.LoggedInUser, string.Empty, string.Empty, objCashbackPoint.PlayerID, objCashbackPoint.PropertyID, OverRideType.AdjustCashbackPoints, GlobalConstants.OasisLoyaltyLiteApp, objCashbackPoint.ReasonCodeId, objCashbackPoint.PasswordEntered, transactionId);
                    mresult = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return mresult;
        }

        /// <summary>
        /// Redeems the comp.
        /// </summary>
        /// <param name="CompDetailID">The comp detail identifier.</param>
        /// <param name="CompAmount">The comp amount.</param>
        /// <param name="CompGross">The comp gross.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="CompStatus">The comp status.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool RedeemComp(long CompDetailID, decimal CompAmount, decimal CompGross, string UpdatedBy, string CompStatus, long PropertyID)
        {
            bool mresult = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_PL_CompDetail_RedeemComp");
            try
            {
                db.AddInParameter(dbCommand, "@CompDetailID", DbType.Int64, CompDetailID);
                db.AddInParameter(dbCommand, "@CompAmount", DbType.Decimal, CompAmount);
                db.AddInParameter(dbCommand, "@CompGross", DbType.Decimal, CompGross);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);
                db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, PropertyID));
                db.AddInParameter(dbCommand, "@CompStatus", DbType.String, CompStatus);
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, PropertyID);
                db.AddInParameter(dbCommand, GAMINGDATE_PARAM, DbType.DateTime, DateTime.Now);

                long transactionId = 0;
                transactionId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                if (transactionId > 0)
                {
                    mresult = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return mresult;
        }

        public bool RecoverIdVerified(long playerId)
        {
            bool idVerified;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("usp_PlayerArchivingRecoverIDVerifiedFlag_Sel");

            try
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                db.AddOutParameter(dbCommand, "@RecoverIDVerifiedFlagValue", DbType.Boolean, 1);
                db.ExecuteDataSet(dbCommand);
                idVerified = Convert.ToBoolean(dbCommand.Parameters["@RecoverIDVerifiedFlagValue"].Value);
            }
            catch (Exception ex)
            {
                idVerified = true;
                ErrorLogInfo objErr = new ErrorLogInfo()
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }
            return idVerified;
        }

        /// <summary>
        /// Get Disc Comp Balance
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="getComp">if set to <c>true</c> [get comp].</param>
        /// <returns>
        /// System.Decimal.
        /// </returns>
        public static decimal GetDiscCompBalance(long playerId, bool getComp)
        {
            decimal retValue = 0;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand(USP_UC_PL_DISCCOMP_BALANCE);

            try
            {
                if (playerId > 0)
                {
                    db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerId);
                    db.AddInParameter(dbCommand, GET_COMP, DbType.Boolean, getComp);
                }

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        retValue = DataParser.GetSafeDecimal(reader, BALANCE, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return retValue;
        }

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
        public static bool VoidComp(long CompDetailID, string CompStatus, string UpdatedBy, string CompType, long PlayerId, long PropertyId, string Comments = "", long? ReasonCodeID = null)
        {
            bool mresult = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            decimal beforeBalance = 0;

            beforeBalance = GetDiscCompBalance(PlayerId, true);

            dbCommand = db.GetStoredProcCommand(USP_UC_PL_COMPDETAIL_UPDATE);
            try
            {
                db.AddInParameter(dbCommand, Comp_Detail_ID, DbType.Int64, CompDetailID);
                db.AddInParameter(dbCommand, COMP_STATUS, DbType.String, CompStatus);
                db.AddInParameter(dbCommand, UPDATED_BY, DbType.String, UpdatedBy);
                db.AddInParameter(dbCommand, UPDATED_DATE, DbType.DateTime, ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, PropertyId));

                long transactionId = 0;
                transactionId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                if (transactionId > 0)
                {
                    mresult = true;
                }
                if ((CompType.ToUpper() == C || CompType.ToUpper() == D) && (PlayerId != 0) && (transactionId > 0))
                {
                    decimal afterBalance = 0;
                    afterBalance = GetDiscCompBalance(PlayerId, true);
                    InsertOverridingLog(string.Empty, Comments, UpdatedBy, UpdatedBy, afterBalance.ToString(), beforeBalance.ToString(), PlayerId, PropertyId, OverRideType.VoidBucketBalance, LOYALTYLITE, ReasonCodeID, true, transactionId);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return mresult;
        }

        /// <summary>
        /// Updates the pending earning status.
        /// </summary>
        /// <param name="playerlID">The playerl identifier.</param>
        /// <param name="earningTypeID">The earning type identifier.</param>
        /// <param name="earningID">The earning identifier.</param>
        /// <param name="status">The status.</param>
        /// <param name="updatedby">The updatedby.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool UpdatePendingEarningStatus(long pendingEarningId, string status, int userId, long propertyId, long interfaceID)
        {
            bool mresult = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("EB.usp_PendingEarnings_upd");
                db.AddInParameter(dbCommand, "@PendingEarningID", DbType.Int64, pendingEarningId);
                db.AddInParameter(dbCommand, "@Status", DbType.AnsiStringFixedLength, status);
                db.AddInParameter(dbCommand, "@UserID", DbType.Int32, userId);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, "@InterfaceID", DbType.Int16, interfaceID);
                using (TransactionScope scope = new TransactionScope())
                {
                    db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                    mresult = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return mresult;
        }

        /// <summary>
        /// Usps the uc x property current datetime.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns>
        /// DateTime.
        /// </returns>
        public static DateTime usp_UC_X_Property_CurrentDatetime(long propertyID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_Property_CurrentDatetime");
            try
            {
                db.AddInParameter(dbCommand, "@propertyID", DbType.Int64, propertyID);

                DateTime iret = Convert.ToDateTime(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
                return DateTime.Now;
            }
        }
        /// <summary>
        /// Gets the player contact information.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>
        /// ContactInformatio.
        /// </returns>
        public static ContactInformatio GetPlayerContactInfo(string universalPlayerId, long PlayerId)
        {
            ContactInformatio _contact = new ContactInformatio();
            _contact.LstPlayerAddresses = getPlayerAddress(universalPlayerId);
            _contact.LstPlayerEmail = GetAllEmail(universalPlayerId);
            _contact.LstPlayerPhone = getPlayerPhone(universalPlayerId);
            _contact.LstContactSocial = getPlayerSocial(PlayerId);
            _contact.LstContactSMS = getPlayerSMS(PlayerId);
            _contact.playerContactFlagInfo = GetPlayerContactFlags(PlayerId);
            return _contact;
        }
        /// <summary>
        /// Gets the player address.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns>
        /// List&lt;PlayerAddress&gt;.
        /// </returns>
        public static List<PlayerAddress> getPlayerAddress(string str_UniversalPlayerID)
        {
            List<PlayerAddress> lstObjPlayerAddressInfo = new List<PlayerAddress>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_Address_Get");
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        PlayerAddress objPlayerAddressInfo = new PlayerAddress();
                        objPlayerAddressInfo.ID = DataParser.GetSafeLong(reader, "PlayerAddrID", 0);
                        objPlayerAddressInfo.Address1 = DataParser.GetSafeString(reader, "Address1", string.Empty);
                        objPlayerAddressInfo.Address2 = DataParser.GetSafeString(reader, "Address2", string.Empty);
                        objPlayerAddressInfo.Address3 = DataParser.GetSafeString(reader, "Address3", string.Empty);
                        objPlayerAddressInfo.City = DataParser.GetSafeString(reader, "City", string.Empty);
                        objPlayerAddressInfo.ZipCode = DataParser.GetSafeString(reader, "ZipCode", string.Empty);
                        objPlayerAddressInfo.ZipPlusFour = DataParser.GetSafeString(reader, "ZipPlusFour", string.Empty);
                        objPlayerAddressInfo.CountryCode = DataParser.GetSafeString(reader, "CountryCodeID",
                            string.Empty);
                        objPlayerAddressInfo.CountryCodeID = DataParser.GetSafeLong(reader, "CountryCodeID1", 0);
                        objPlayerAddressInfo.StateCode = DataParser.GetSafeString(reader, "StateCode", string.Empty);
                        objPlayerAddressInfo.StateCodeID = DataParser.GetSafeLong(reader, "StateCodeID", 0);
                        objPlayerAddressInfo.AddressTypeID = DataParser.GetSafeLong(reader, "AddressTypeID", 0);
                        objPlayerAddressInfo.AddressType = DataParser.GetSafeString(reader, "AddressType", string.Empty);
                        objPlayerAddressInfo.Primary = DataParser.GetSafeBool(reader, "Primary", false);
                        objPlayerAddressInfo.Preferred = DataParser.GetSafeBool(reader, "Preferred", false);
                        objPlayerAddressInfo.Active = DataParser.GetSafeBool(reader, "Active", false);
                        objPlayerAddressInfo.GlobalPrefrence = DataParser.GetSafeBool(reader, "GlobalPrefrence", false);
                        objPlayerAddressInfo.OptIn = DataParser.GetSafeBool(reader, "OptIn", false);
                        objPlayerAddressInfo.BadAddress = DataParser.GetSafeBool(reader, "BadAddress", false);
                        objPlayerAddressInfo.PropertyId = DataParser.GetSafeLong(reader, "PropertyId", 0);
                        objPlayerAddressInfo.TempAddressStartDateTime = DataParser.GetSafeDateTime(reader,
                            "ValidFrom", DateTime.MinValue);
                        objPlayerAddressInfo.TempAddressEndDateTime = DataParser.GetSafeDateTime(reader,
                            "ValidTo", DateTime.MinValue);
                        objPlayerAddressInfo.IsTempAddress = (DataParser.GetSafeDateTime(reader,
                            "ValidFrom", DateTime.MinValue) != DateTime.MinValue);
                        objPlayerAddressInfo.PlayerId = DataParser.GetSafeLong(reader, "PlayerID", 0);
                        objPlayerAddressInfo.UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now);
                        if (objPlayerAddressInfo.Active)
                            lstObjPlayerAddressInfo.Add(objPlayerAddressInfo);
                        objPlayerAddressInfo.ContactVerificationStatusID = DataParser.GetSafeByte(reader, "ContactVerificationStatusID", 1);
                    }

                    reader.Close();
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstObjPlayerAddressInfo;
        }
        /// <summary>
        /// Gets all email.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns>
        /// List&lt;PlayerEmail&gt;.
        /// </returns>
        public static List<PlayerEmail> GetAllEmail(string str_UniversalPlayerID)
        {
            List<PlayerEmail> lstObjPlayerEmailInfo = new List<PlayerEmail>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_GetEmailByUnivPlayer_ID");
                db.AddInParameter(dbCommand, UNIVPLAYERID, DbType.String, str_UniversalPlayerID);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var objPlayerEmailInfo = new PlayerEmail
                        {
                            ID = DataParser.GetSafeLong(reader, "PLayerEmailID", 0),
                            EmailAddress = DataParser.GetSafeString(reader, "EmailAddress1", string.Empty),
                            EmailTypeID = DataParser.GetSafeLong(reader, "EmailTypeID", 0),
                            EmailTypeDesc = DataParser.GetSafeString(reader, "EmailTypeDesc", string.Empty),
                            Primary = DataParser.GetSafeBool(reader, "Primary", false),
                            Preferred = DataParser.GetSafeBool(reader, "Preferred", false),
                            Active = DataParser.GetSafeBool(reader, "Active", false),
                            GlobalPrefrence = DataParser.GetSafeBool(reader, "GlobalPrefrence", false),
                            OptIn = DataParser.GetSafeBool(reader, "OptIn", false),
                            BadEmail = DataParser.GetSafeBool(reader, "BadEmail", false),
                            ContactStatusTypeID = DataParser.GetSafeLong(reader, "ContactStatusTypeID", 0),
                            ContactStatusDesc = DataParser.GetSafeString(reader, "Description", string.Empty),
                            PlayerId = DataParser.GetSafeLong(reader, "PlayerID", 0),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now),
                            ContactVerificationStatusID = DataParser.GetSafeByte(reader, "ContactVerificationStatusID", 1)
                        };
                        if (objPlayerEmailInfo.Active)
                            lstObjPlayerEmailInfo.Add(objPlayerEmailInfo);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstObjPlayerEmailInfo;
        }
        /// <summary>
        /// Gets the player phone.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns>
        /// List&lt;PlayerPhone&gt;.
        /// </returns>
        public static List<PlayerPhone> getPlayerPhone(string str_UniversalPlayerID)
        {
            List<PlayerPhone> lstObjPlayerPhoneInfo = new List<PlayerPhone>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_Phone_Get");
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var objPlayerAddressInfo = new PlayerPhone
                        {
                            PhoneNumber = DataParser.GetSafeString(reader, "PhoneNumber1", string.Empty),
                            PhoneTypeID = DataParser.GetSafeLong(reader, "PhoneTypeID", 0),
                            Primary = DataParser.GetSafeBool(reader, "Primary", false),
                            Preferred = DataParser.GetSafeBool(reader, "Preferred", false),
                            ID = DataParser.GetSafeLong(reader, "PlayerPhoneID", 0),
                            PhoneAreaCode = DataParser.GetSafeString(reader, "PhoneAreaCode", string.Empty),
                            PhoneCountry = DataParser.GetSafeString(reader, "PhoneCountry", string.Empty),
                            Active = DataParser.GetSafeBool(reader, "Active", false),
                            GlobalPrefrence = DataParser.GetSafeBool(reader, "GlobalPrefrence", false),
                            OptIn = DataParser.GetSafeBool(reader, "OptIn", false),
                            PhoneTypeDesc = DataParser.GetSafeString(reader, "PhoneTypeDesc", string.Empty),
                            BadPhone = DataParser.GetSafeBool(reader, "BadPhone", false),
                            ContactStatusTypeID = DataParser.GetSafeLong(reader, "ContactStatusTypeID", 0),
                            ContactStatusDesc = DataParser.GetSafeString(reader, "Description", string.Empty),
                            PlayerId = DataParser.GetSafeLong(reader, "PlayerID", 0),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now)

                        };
                        if (objPlayerAddressInfo.Active)
                            lstObjPlayerPhoneInfo.Add(objPlayerAddressInfo);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstObjPlayerPhoneInfo;
        }
        /// <summary>
        /// Gets the player social.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// List&lt;ContactSocial&gt;.
        /// </returns>
        public static List<ContactSocial> getPlayerSocial(long PlayerID)
        {
            List<ContactSocial> lstPlayerSocialInfo = new List<ContactSocial>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("usp_UC_PL_SOCIAL_GetAll");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, PlayerID);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        ContactSocial objPlayerSocial = new ContactSocial();
                        objPlayerSocial.PlayerSocialID = DataParser.GetSafeLong(reader, "PlayerSocialID", 0);
                        objPlayerSocial.AccountIdentifier = DataParser.GetSafeString(reader, "AccountIdentifier", string.Empty);
                        objPlayerSocial.Preferred = DataParser.GetSafeBool(reader, "Preferred", false);
                        objPlayerSocial.Primary = DataParser.GetSafeBool(reader, "Primary", false);
                        objPlayerSocial.SocialTypeID = DataParser.GetSafeLong(reader, "SocialTypeID", 0);
                        objPlayerSocial.Status = DataParser.GetSafeBool(reader, "Active", false);
                        objPlayerSocial.Type = DataParser.GetSafeString(reader, "SocialType", string.Empty);
                        objPlayerSocial.GlobalPreferences = DataParser.GetSafeBool(reader, "GlobalPrefrence", false);
                        objPlayerSocial.OptIn = DataParser.GetSafeBool(reader, "OptIn", false);
                        objPlayerSocial.BadSocial = DataParser.GetSafeBool(reader, "BadSocial", false);
                        objPlayerSocial.ContactStatusTypeID = DataParser.GetSafeLong(reader, "ContactStatusTypeID", 0);
                        objPlayerSocial.ContactStatusDesc = DataParser.GetSafeString(reader, "Description", string.Empty);
                        objPlayerSocial.PlayerID = DataParser.GetSafeLong(reader, "PlayerID", 0);
                        objPlayerSocial.UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now);
                        lstPlayerSocialInfo.Add(objPlayerSocial);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstPlayerSocialInfo;
        }
        /// <summary>
        /// Gets the player SMS.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// List&lt;ContactSMS&gt;.
        /// </returns>
        public static List<ContactSMS> getPlayerSMS(long PlayerID)
        {
            List<ContactSMS> lstPlayerSMSInfo = new List<ContactSMS>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("usp_UC_PL_SMS_GetAll");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, PlayerID);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        ContactSMS objPlayerSMS = new ContactSMS();
                        objPlayerSMS.PlayerSMSID = DataParser.GetSafeLong(reader, "PlayerSmsID", 0);
                        objPlayerSMS.Number = DataParser.GetSafeString(reader, "SmsNumber", string.Empty);
                        objPlayerSMS.SmsTypeID = DataParser.GetSafeLong(reader, "SmsTypeID", 0);
                        objPlayerSMS.Primary = DataParser.GetSafeBool(reader, "Primary", false);
                        objPlayerSMS.Preferred = DataParser.GetSafeBool(reader, "Preferred", false);
                        objPlayerSMS.Status = DataParser.GetSafeBool(reader, "Active", false);
                        objPlayerSMS.Type = DataParser.GetSafeString(reader, "SmsType", string.Empty);
                        objPlayerSMS.GlobalPreferences = DataParser.GetSafeBool(reader, "GlobalPrefrence", false);
                        objPlayerSMS.OptIn = DataParser.GetSafeBool(reader, "OptIn", false);
                        objPlayerSMS.BadSMS = DataParser.GetSafeBool(reader, "BadSMS", false);
                        objPlayerSMS.ContactStatusTypeID = DataParser.GetSafeLong(reader, "ContactStatusTypeID", 0);
                        objPlayerSMS.ContactStatusDesc = DataParser.GetSafeString(reader, "Description", string.Empty);
                        objPlayerSMS.PlayerID = DataParser.GetSafeLong(reader, "PlayerID", 0);
                        objPlayerSMS.UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now);
                        lstPlayerSMSInfo.Add(objPlayerSMS);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstPlayerSMSInfo;
        }
        /// <summary>
        /// Gets the player contact flags.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// PlayerContactFlagInfo.
        /// </returns>
        public static PlayerContactFlagInfo GetPlayerContactFlags(long playerId)
        {
            PlayerContactFlagInfo lstObjPlayerContactFlagInfo = new PlayerContactFlagInfo();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_Player_Flags_Get");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, playerId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        lstObjPlayerContactFlagInfo.MailOK = DataParser.GetSafeBool(reader, "MailOK", false);
                        lstObjPlayerContactFlagInfo.EmailOK = DataParser.GetSafeBool(reader, "EmailOK", false);
                        lstObjPlayerContactFlagInfo.CallOK = DataParser.GetSafeBool(reader, "CallOK", false);
                        lstObjPlayerContactFlagInfo.SMSOK = DataParser.GetSafeBool(reader, "SMSOK", false);
                        lstObjPlayerContactFlagInfo.SocialOK = DataParser.GetSafeBool(reader, "SocialOK", false);

                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstObjPlayerContactFlagInfo;
        }


        /// <summary>
        /// Gets the incomplete profile flags.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// List&lt;IncompleteProfileFlags&gt;.
        /// </returns>
        public static List<IncompleteProfileFlags> GetIncompleteProfileFlags(long PlayerID)
        {
            List<IncompleteProfileFlags> flagsDataList = new List<IncompleteProfileFlags>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Player_IncompleteProfile_Get");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, PlayerID);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {

                        IncompleteProfileFlags data = new IncompleteProfileFlags();

                        data.BadTelephoneNumber = DataParser.GetSafeBool(reader, "BabPhone", false);
                        data.BadEmailAddress = DataParser.GetSafeBool(reader, "BadEmail", false);
                        data.BadSocialNetwork = DataParser.GetSafeBool(reader, "BadSocial", false);
                        data.BadPhysicalAddress = DataParser.GetSafeBool(reader, "BadAddress", false);
                        data.BadSMS = DataParser.GetSafeBool(reader, "BadSMS", false);

                        flagsDataList.Add(data);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return flagsDataList;
        }

        /// <summary>
        /// Checks the do not contact flag.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool CheckDoNotContactFlag(long PlayerID)
        {
            bool result = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Player_CheckDoNotContactFlag");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, PlayerID);
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
                return result;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Checks the deceased flag.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool CheckDeceasedFlag(long PlayerID)
        {
            bool result = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Player_CheckDeceasedFlag");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, PlayerID);
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
                return result;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Determines whether [is temporary player] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is temporary player] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsTempPlayer(long PlayerID)
        {
            bool result = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_CheckTempPlayer");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, PlayerID);
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
                return result;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return result;
        }


        /// <summary>
        /// Buckets the conversion get by bucket property.
        /// </summary>
        /// <param name="BucketTypeID">The bucket type identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet BucketConversion_GetByBucketProperty(long bucketViewId, long PropertyID)
        {
            DataSet result = new DataSet();
            try
            {

                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_X_BUcketConversion_GetByBucketProperty");
                db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int16, bucketViewId);
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, PropertyID);
                result = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Earnings the overflow reassign.
        /// </summary>
        /// <param name="EarningOverflowID">The earning overflow identifier.</param>
        /// <param name="BucketConversionID">The bucket conversion identifier.</param>
        /// <param name="userName">Name of the user.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long EarningOverflow_Reassign(long EarningOverflowID, long BucketConversionID, string userName)
        {
            long returnValue = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("USP_UC_PL_EarningOverflow_Reassign");
                db.AddInParameter(dbCommand, "EarningOverflowID", DbType.String, EarningOverflowID);
                db.AddInParameter(dbCommand, "BucketConversionID", DbType.Int32, BucketConversionID);
                db.AddInParameter(dbCommand, "CreatedBy", DbType.String, userName);
                var insertedId = db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Earnings the overflow reinstate.
        /// </summary>
        /// <param name="EarningOverflowID">The earning overflow identifier.</param>
        /// <param name="UserName">Name of the user.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long EarningOverflow_Reinstate(long EarningOverflowID, string UserName)
        {
            long returnValue = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;

                dbCommand = db.GetStoredProcCommand("USP_UC_PL_EarningOverflow_Reinstate");
                db.AddInParameter(dbCommand, "EarningOverflowID", DbType.String, EarningOverflowID);
                db.AddInParameter(dbCommand, "CreatedBy", DbType.String, UserName);
                var insertedId = db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return returnValue;
        }
        /// <summary>
        /// Gets the overflow earning detail get by identifier.
        /// </summary>
        /// <param name="detailId">The detail identifier.</param>
        /// <returns>
        /// List&lt;OveflowEarningsDet&gt;.
        /// </returns>
        public static List<OveflowEarningsDet> GetOverflowEarningDetailGetById(long detailId)
        {
            var objList = new List<OveflowEarningsDet>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("USP_UC_PL_EarningOverflow_GetByKey");
            try
            {
                db.AddInParameter(dbCommand, "@EarningOverflowId", DbType.Int64, detailId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        OveflowEarningsDet data = new OveflowEarningsDet();
                        data.TransDate = reader.GetDateTime(reader.GetOrdinal("TransDate"));
                        data.TransactionDate = reader.GetString(reader.GetOrdinal("TransactionDate"));
                        data.Earning = TruncateDecimal(DataParser.GetSafeDecimal(reader, "Earning", 0), 2);
                        data.TransactionType = reader.GetString(reader.GetOrdinal("TransactionType"));
                        data.PropertyName = reader.GetString(reader.GetOrdinal("PropertyName"));
                        data.BucketTypeID = reader.GetInt64(reader.GetOrdinal("BucketTypeID"));
                        data.BucketTypeName = reader.GetString(reader.GetOrdinal("BucketTypeName"));
                        data.EarningOverFlowID = reader.GetInt64(reader.GetOrdinal("EarningOverFlowID"));
                        data.RatingID = reader.GetInt64(reader.GetOrdinal("RatingID"));


                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return objList;
            }
            return objList;
        }

        public static void UpdateEarningStatus(long earningOverflowId, bool active, long? bucketConversionId, int userId, short interfaceId, long propertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UCPLEarningOverFlow_upd");
            db.AddInParameter(dbCommand, "@EarningOverFlowID", DbType.Int64, earningOverflowId);
            db.AddInParameter(dbCommand, "@BucketConversionID", DbType.Int64, bucketConversionId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
            db.AddInParameter(dbCommand, "@UserID", DbType.Int32, userId);
            db.AddInParameter(dbCommand, "@InterfaceID", DbType.Int16, interfaceId);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }

        }
        /// <summary>
        /// Gets the ha lo connection string.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string GetLoyaltyConnectionString()
        {
            return ATI.Loyalty.Common.Authentication.Cryptography.EncryptString(System.Configuration.ConfigurationManager.ConnectionStrings[Constants.SIDECAR_DATABASE_CONNECTION_KEY].ConnectionString);
        }
        /// <summary>
        /// Reads the player tier information.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns>
        /// List&lt;PlayerInfo&gt;.
        /// </returns>
        private static List<PlayerInfo> ReadPlayerTierInfo(IDataReader dataReader)
        {
            List<PlayerInfo> lstPlayerTierInfo = new List<PlayerInfo>();
            if (dataReader != null)
            {
                while (dataReader.Read())
                {
                    PlayerInfo objPlayerTierInfo = new PlayerInfo();
                    objPlayerTierInfo.TITLE = DataParser.GetSafeString(dataReader, "TierName", string.Empty);
                    objPlayerTierInfo.TierId = DataParser.GetSafeLong(dataReader, "TierID", 0);
                    objPlayerTierInfo.DisplayExpirationDate = DataParser.GetSafeBool(dataReader, "DiaplayExpiration", true);
                    objPlayerTierInfo.PrintExpirationDate = DataParser.GetSafeBool(dataReader, "PrintExpirationDate", true);
                    lstPlayerTierInfo.Add(objPlayerTierInfo);
                }
            }
            return lstPlayerTierInfo;
        }

        /// <summary>
        /// Gets the player tier information.
        /// </summary>
        /// <param name="strUniversalPlayerId">The string universal player identifier.</param>
        /// <returns>
        /// List&lt;PlayerInfo&gt;.
        /// </returns>
        public static List<PlayerInfo> GetPlayerTierInfo(string strUniversalPlayerId)
        {
            List<PlayerInfo> lstObjPlayerInfo = new List<PlayerInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Tier_Name_Get");
            if (strUniversalPlayerId != "")
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, strUniversalPlayerId);
            }

            try
            {

                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerTierInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstObjPlayerInfo;
        }

        /// <summary>
        /// Gets the tier image information by tier identifier.
        /// </summary>
        /// <param name="TierID">The tier identifier.</param>
        /// <returns></returns>
        public static TierImageInfo GetTierImageInfoByTierID(long TierID)
        {
            TierImageInfo objTierImageInfo = null;
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("MOB.USP_UC_X_CardTierImage_GetByKey");

            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, TierID);

            try
            {

                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        objTierImageInfo = new TierImageInfo()
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            TierID = DataParser.GetSafeLong(reader, "TierID", 0),
                            BigImage = DataParser.GetSafeBytes(reader, "BigImage", null),
                            SmallImage = DataParser.GetSafeBytes(reader, "SmallImage", null),

                        };
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }
            return objTierImageInfo;
        }
        /// <summary>
        /// Checks the player daily print limit.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="IsReIssue">if set to <c>true</c> [is re issue].</param>
        /// <returns></returns>
        public static int CheckPlayerDailyPrintLimit(long PlayerId, long PropertyId, bool IsReIssue = false)
        {
            DataSet dsPrintCardLimit = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand Dbcmd = db.GetStoredProcCommand(CHECKPLAYERDAILYPRINTLIMIT);
            if (PlayerId > 0)
                db.AddInParameter(Dbcmd, S_PLAYERID, DbType.Int64, PlayerId);
            else
                db.AddInParameter(Dbcmd, S_PLAYERID, DbType.Int64, DBNull.Value);
            if (PropertyId > 0)
                db.AddInParameter(Dbcmd, PROPERTYID, DbType.Int64, PropertyId);
            else
                db.AddInParameter(Dbcmd, PROPERTYID, DbType.Int64, DBNull.Value);
            db.AddInParameter(Dbcmd, REISSUE, DbType.Boolean, IsReIssue);
            try
            {
                dsPrintCardLimit = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return Convert.ToInt32(dsPrintCardLimit.Tables[0].Rows[0][0]);

        }
        /// <summary>
        /// Gets the system messages.
        /// </summary>
        /// <param name="MessageConfigID">The message configuration identifier.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string GetSystemMessages(long MessageConfigID)
        {
            string StrMessage = "";
            DataSet dsPrintCardLimit = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand Dbcmd = db.GetStoredProcCommand("usp_UC_X_SystemMessage_GetFirst");
            if (MessageConfigID > 0)
                db.AddInParameter(Dbcmd, "MessageConfigID", DbType.Int64, MessageConfigID);
            else
                db.AddInParameter(Dbcmd, "PlayerId", DbType.Int64, DBNull.Value);
            try
            {
                dsPrintCardLimit = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            if (dsPrintCardLimit.Tables.Count > 0)
            {
                if (dsPrintCardLimit.Tables[0].Rows.Count > 0)
                {
                    StrMessage = Convert.ToString(dsPrintCardLimit.Tables[0].Rows[0]["SystemMessage"]);
                }
            }
            return StrMessage;
        }
        /// <summary>
        /// Gets the address type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="AddressTypeID">The address type identifier.</param>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.AddressType&gt;.
        /// </returns>
        public static List<ATI.Loyalty.Lite.Entity.AddressType> GetAddressTypeList(long? propertyId = null, long? AddressTypeID = null)
        {
            List<ATI.Loyalty.Lite.Entity.AddressType> objList = new List<ATI.Loyalty.Lite.Entity.AddressType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_AddressType_GetAll_ByPropertyID");

            db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, AddressTypeID);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        ATI.Loyalty.Lite.Entity.AddressType data = new ATI.Loyalty.Lite.Entity.AddressType();
                        data.AddressTypeID = reader.GetInt64(reader.GetOrdinal("AddressTypeID"));
                        data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        data.AddressTypeName = reader.GetString(reader.GetOrdinal("AddressType"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        data.AddressTypeMasterID = reader.GetInt64(reader.GetOrdinal("AddressTypeMasterID"));

                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }

            return objList;

        }
        /// <summary>
        /// Gets the country code list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="CountryCodeId">The country code identifier.</param>
        /// <returns>
        /// List&lt;CountryCode&gt;.
        /// </returns>
        public static List<CountryCode> GetCountryCodeList(long? propertyId = null, long? CountryCodeId = null, string countryCode = "")
        {
            List<CountryCode> objList = new List<CountryCode>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CountryCode_GetAllByCountryCode");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@CountryCodeID", DbType.Int64, CountryCodeId);
            if (!string.IsNullOrEmpty(countryCode))
                db.AddInParameter(dbCommand, "@CountryCode", DbType.String, countryCode);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        CountryCode data = new CountryCode();
                        data.CountryCodeID = reader.GetInt64(reader.GetOrdinal("CountryCodeID"));
                        data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        data.CountryCodeName = reader.GetString(reader.GetOrdinal("CountryCode"));
                        data.CountryName = reader.GetString(reader.GetOrdinal("CountryName"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        data.CountryCodeMasterID = reader.GetInt64(reader.GetOrdinal("CountryCodeMasterID"));
                        data.DefaultCountry = reader.GetInt32(reader.GetOrdinal("DefaultCountry"));
                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objList;

        }

        #region PlayerStatusFlags
        /// <summary>
        /// Gets the player status flags list.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <returns>
        /// List&lt;FlagType&gt;.
        /// </returns>
        public static List<FlagType> GetPlayerStatusFlagsList(long playerid)
        {
            List<FlagType> objList = new List<FlagType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_FlagType_GetAll");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerid);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        FlagType data = new FlagType();
                        data.FlagTypeID = reader.GetInt64(reader.GetOrdinal("FlagTypeID"));
                        data.FlagTypeName = reader.GetString(reader.GetOrdinal("FlagTypeName"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));

                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objList;

        }

        /// <summary>
        /// Updates the player status flags.
        /// </summary>
        /// <param name="playerStatusFlag">The player status flag.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long UpdatePlayerStatusFlags(PlayerStatusFlags playerStatusFlag)
        {
            long flagTypeId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerFlagType_InsUpd");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerStatusFlag.PlayerId);
            db.AddInParameter(dbCommand, "@FlagTypeID", DbType.Int64, playerStatusFlag.FlagTypeID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, playerStatusFlag.Active);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, playerStatusFlag.CreatedBy);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, playerStatusFlag.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, playerStatusFlag.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, playerStatusFlag.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, playerStatusFlag.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, playerStatusFlag.TransactionDate);

            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    flagTypeId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                }
                catch (Exception ex)
                {
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = ex.ToString();
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);
                }
                scope.Complete();
            }
            return flagTypeId;
        }

        public DataSet GetPlayerFlagsDetail(long playerid, int flagTypeId, bool fetchHistory)
        {
            DataSet dsPlayerFlagDetails = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_PlayerFlagType_sel");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerid);
            db.AddInParameter(dbCommand, "@FlagTypeID", DbType.Int64, flagTypeId);
            db.AddInParameter(dbCommand, "@PlayerHistoryFlag", DbType.Boolean, fetchHistory);
            try
            {
                dsPlayerFlagDetails = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return dsPlayerFlagDetails;
        }


        # endregion

        #region Address
        /// <summary>
        /// Updates the contact information address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long UpdateContactInformationAddress(PlayerAddress address, bool enableContactVerification)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Update");
            db.AddInParameter(dbCommand, "@PlayerAddrID", DbType.Int64, address.ID);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, address.PlayerId);
            if (address.AddressTypeID != 0)
                db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, address.AddressTypeID);
            db.AddInParameter(dbCommand, "@Address1", DbType.String, address.Address1);
            db.AddInParameter(dbCommand, "@Address2", DbType.String, address.Address2);
            db.AddInParameter(dbCommand, "@City", DbType.String, address.City);
            db.AddInParameter(dbCommand, "@StateCodeID", DbType.String, address.StateCodeID);
            db.AddInParameter(dbCommand, "@ZipCode", DbType.String, address.ZipCode);
            db.AddInParameter(dbCommand, "@ZipPlusFour", DbType.String, address.ZipPlusFour);
            if (address.CountryCodeID != 0)
                db.AddInParameter(dbCommand, "@CountryCodeID", DbType.String, address.CountryCodeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            if (address.GlobalPrefrence != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, address.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, address.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, address.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, address.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadAddress", DbType.Boolean, address.BadAddress);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, address.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, address.Preferred);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, address.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, address.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, address.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, address.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, address.TransactionDate);
            db.AddInParameter(dbCommand, "@ContactVerificationStatusID", DbType.Byte, address.ContactVerificationStatusID);
            db.AddInParameter(dbCommand, "@EnableContactVerificationFlag", DbType.Boolean, enableContactVerification);
            if (address.IsTempAddress)
            {
                db.AddInParameter(dbCommand, "@IsTemporary", DbType.String, address.IsTempAddress);
                db.AddInParameter(dbCommand, "@ValidFrom", DbType.String, address.TempAddressStartDateTime);
                db.AddInParameter(dbCommand, "@ValidTo", DbType.String, address.TempAddressEndDateTime);
            }
            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return addressId;
        }

        /// <summary>
        /// Inserts the contact information address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long InsertContactInformationAddress(PlayerAddress address, bool enableContactVerification)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Insert");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, address.PlayerId);
            db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, address.AddressTypeID);
            db.AddInParameter(dbCommand, "@Address1", DbType.String, address.Address1);
            db.AddInParameter(dbCommand, "@Address2", DbType.String, address.Address2);
            db.AddInParameter(dbCommand, "@City", DbType.String, address.City);
            db.AddInParameter(dbCommand, "@StateCodeID", DbType.String, address.StateCodeID);
            db.AddInParameter(dbCommand, "@ZipCode", DbType.String, address.ZipCode);
            db.AddInParameter(dbCommand, "@ZipPlusFour", DbType.String, address.ZipPlusFour);
            db.AddInParameter(dbCommand, "@CountryCodeID", DbType.String, address.CountryCodeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, address.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, address.Active);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, address.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, address.CreatedDate);
            db.AddInParameter(dbCommand, "@BadAddress", DbType.Boolean, address.BadAddress);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, address.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, address.Preferred);
            db.AddInParameter(dbCommand, "@ContactVerificationStatusID", DbType.Byte, address.ContactVerificationStatusID);
            db.AddInParameter(dbCommand, "@EnableContactVerificationFlag", DbType.Boolean, enableContactVerification);
            if (address.IsTempAddress)
            {
                db.AddInParameter(dbCommand, "@IsTemporary", DbType.String, address.IsTempAddress);
                db.AddInParameter(dbCommand, "@ValidFrom", DbType.DateTime, Convert.ToString(address.TempAddressStartDateTime).ToString(CultureInfo.InvariantCulture));
                db.AddInParameter(dbCommand, "@ValidTo", DbType.DateTime, Convert.ToString(address.TempAddressEndDateTime).ToString(CultureInfo.InvariantCulture));
            }
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, address.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, address.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, address.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, address.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, address.TransactionDate);
            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return addressId;
        }

        //private static List<PlayerAddress> ReadAddress(IDataReader dataReader)
        //{
        //    List<PlayerAddress> lstPlayerAddressInfo = new List<PlayerAddress>();
        //    try
        //    {
        //        if (dataReader != null)
        //        {
        //            while (dataReader.Read())
        //            {
        //                PlayerAddress objPlayerAddressInfo = new PlayerAddress();
        //                objPlayerAddressInfo.ID = DataParser.GetSafeLong(dataReader, "PlayerAddrID", 0);
        //                objPlayerAddressInfo.Address1 = DataParser.GetSafeString(dataReader, "Address1", string.Empty);
        //                objPlayerAddressInfo.Address2 = DataParser.GetSafeString(dataReader, "Address2", string.Empty);
        //                objPlayerAddressInfo.Address3 = DataParser.GetSafeString(dataReader, "Address3", string.Empty);
        //                objPlayerAddressInfo.AddressTypeID = DataParser.GetSafeLong(dataReader, "AddressTypeID", 0);
        //                objPlayerAddressInfo.Primary = DataParser.GetSafeBool(dataReader, "Primary", false);
        //                objPlayerAddressInfo.Active = DataParser.GetSafeBool(dataReader, "Active", false);
        //                objPlayerAddressInfo.GlobalPrefrence = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false);
        //                objPlayerAddressInfo.City = DataParser.GetSafeString(dataReader, "City", string.Empty);
        //                objPlayerAddressInfo.ZipCode = DataParser.GetSafeString(dataReader, "ZipCode", string.Empty);
        //                objPlayerAddressInfo.ZipPlusFour = DataParser.GetSafeString(dataReader, "ZipPlusFour", string.Empty);
        //                objPlayerAddressInfo.StateCodeID = DataParser.GetSafeLong(dataReader, "stateCodeID", 0);
        //                objPlayerAddressInfo.CountryCodeID = DataParser.GetSafeLong(dataReader, "CountryCodeID1", 0);
        //                objPlayerAddressInfo.Bad = DataParser.GetSafeBool(dataReader, "BadAddress", false);
        //                objPlayerAddressInfo.OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false);
        //                lstPlayerAddressInfo.Add(objPlayerAddressInfo);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLoggerDAL.ErrorLog("ReadPlayerAddressInfo", "PlayerDAL", ex.ToString());
        //    }
        //    return lstPlayerAddressInfo;
        //}
        #endregion

        #region Email
        /// <summary>
        /// update contact information for Email logic:sunil
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>

        public static long UpdateContactInformationEmail(PlayerEmail email, bool enableContactVerification)
        {
            long emailId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Email_Update");
            db.AddInParameter(dbCommand, "@PlayerEmailID", DbType.Int64, email.ID);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, email.PlayerId);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, email.EmailAddress);
            if (email.EmailTypeID != 0)
                db.AddInParameter(dbCommand, "@EmailTypeID", DbType.String, email.EmailTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, email.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, email.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, email.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, email.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadEmail", DbType.String, email.BadEmail);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, email.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, email.Preferred);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, email.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, email.PropertyID);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, email.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, email.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, email.TransactionDate);
            db.AddInParameter(dbCommand, "@ContactVerificationStatusID", DbType.Byte, email.ContactVerificationStatusID);
            db.AddInParameter(dbCommand, "@EnableContactVerificationFlag", DbType.Boolean, enableContactVerification);

            if (email.ContactStatusTypeID == 0)
            {
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, null);
            }
            else
            {
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, email.ContactStatusTypeID);
            }

            try
            {
                emailId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return emailId;
        }
        /// <summary>
        /// Inserts the contact information email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long InsertContactInformationEmail(PlayerEmail email, bool enableContactVerification)
        {
            long emailId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Email_Insert");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, email.PlayerId);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, email.EmailAddress);
            db.AddInParameter(dbCommand, "@EmailTypeID", DbType.String, email.EmailTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, email.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, email.Active);
            //db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, email.UpdatedBy);
            //db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, email.UpdatedDate);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, email.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, email.CreatedDate);
            db.AddInParameter(dbCommand, "@BadEmail", DbType.String, email.BadEmail);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, email.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, email.Preferred);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, email.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, email.PropertyID);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, email.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, email.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, email.TransactionDate);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, email.ContactStatusTypeID);
            db.AddInParameter(dbCommand, "@ContactVerificationStatusID", DbType.Byte, email.ContactVerificationStatusID);
            db.AddInParameter(dbCommand, "@EnableContactVerificationFlag", DbType.Boolean, enableContactVerification);

            try
            {
                emailId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return emailId;
        }

        /// <summary>
        /// Gets the email type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="EmailTypeID">The email type identifier.</param>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.EmailType&gt;.
        /// </returns>
        public static List<ATI.Loyalty.Lite.Entity.EmailType> GetEmailTypeList(long? propertyId = null, long? EmailTypeID = null)
        {
            List<ATI.Loyalty.Lite.Entity.EmailType> objList = new List<ATI.Loyalty.Lite.Entity.EmailType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EmailType_GetAll");
            db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@" + GlobalConstants.EMAIL_TYPE_ID, DbType.Int64, EmailTypeID);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        ATI.Loyalty.Lite.Entity.EmailType data = new ATI.Loyalty.Lite.Entity.EmailType();
                        data.EmailTypeID = reader.GetInt64(reader.GetOrdinal(GlobalConstants.EMAIL_TYPE_ID));
                        data.EmailTypeName = reader.GetString(reader.GetOrdinal(GlobalConstants.EMAIL_TYPE));
                        data.EmailTypeDesc = reader.GetString(reader.GetOrdinal(GlobalConstants.EMAIL_TYPE_DESC));
                        data.EmailTypeMasterID = reader.GetInt64(reader.GetOrdinal(GlobalConstants.EMAIL_TYPE_MASTER_ID));
                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objList;

        }

        # endregion Email

        #region Telephone
        /// <summary>
        /// Gets the phone type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="phoneTypeID">The phone type identifier.</param>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.PhoneType&gt;.
        /// </returns>
        public static List<ATI.Loyalty.Lite.Entity.PhoneType> GetPhoneTypeList(long? propertyId = null, long? phoneTypeID = null)
        {
            List<ATI.Loyalty.Lite.Entity.PhoneType> objList = new List<ATI.Loyalty.Lite.Entity.PhoneType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_PhoneType_GetAll");
            db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phoneTypeID);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        ATI.Loyalty.Lite.Entity.PhoneType data = new ATI.Loyalty.Lite.Entity.PhoneType();
                        data.PhoneTypeID = reader.GetInt64(reader.GetOrdinal(GlobalConstants.PHONE_TYPE_ID));
                        data.PhoneTypeDesc = reader.GetString(reader.GetOrdinal(GlobalConstants.PHONE_TYPE_DESC));
                        data.PhoneTypeMasterID = reader.GetInt64(reader.GetOrdinal(GlobalConstants.PHONE_TYPE_MASTER_ID));
                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objList;

        }

        /// <summary>
        /// Updates the player phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long UpdatePlayerPhone(PlayerPhone phone)
        {
            long phoneId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_Update");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, phone.PlayerId);
            db.AddInParameter(dbCommand, "@PlayerPhoneID", DbType.Int64, phone.ID);
            db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, phone.PhoneNumber);
            if (phone.PhoneAreaCode != null)
            {
                db.AddInParameter(dbCommand, "@PhoneAreaCode", DbType.String, phone.PhoneAreaCode);
            }
            if (phone.PhoneTypeID != 0)
                db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phone.PhoneTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, phone.Preferred);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, phone.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, phone.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, phone.UpdatedDate);
            if (phone.GlobalPrefrence != null)
            {
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, phone.GlobalPrefrence);
            }
            db.AddInParameter(dbCommand, "@BadPhone", DbType.Boolean, phone.BadPhone);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, phone.OptIn);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, phone.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, phone.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, phone.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, phone.AuthorizerId);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, phone.TransactionDate);
            if (phone.ContactStatusTypeID == 0)
            {
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, null);
            }
            else
            {
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, phone.ContactStatusTypeID);
            }

            try
            {
                phoneId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return phoneId;
        }

        /// <summary>
        /// Inserts the player phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long InsertPlayerPhone(PlayerPhone phone)
        {
            long phoneId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_Insert");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, phone.PlayerId);
            db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, phone.PhoneNumber);
            db.AddInParameter(dbCommand, "@PhoneAreaCode", DbType.String, phone.PhoneAreaCode);
            db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phone.PhoneTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, phone.Preferred);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, phone.Active);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, phone.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, phone.CreatedDate);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, phone.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@BadPhone", DbType.Boolean, phone.BadPhone);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, phone.OptIn);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, phone.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, phone.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, phone.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, phone.AuthorizerId);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, phone.TransactionDate);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, phone.ContactStatusTypeID);

            try
            {
                phoneId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return phoneId;
        }

        #endregion

        #region Social
        /// <summary>
        /// Updates the contact information social.
        /// </summary>
        /// <param name="ContactSocial">The contact social.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static long UpdateContactInfoSocial(ContactSocial ContactSocial)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_Social_Update]");
            db.AddInParameter(dbCommand, "@PlayerSocialID", DbType.Int64, ContactSocial.PlayerSocialID);
            if (ContactSocial.SocialTypeID != 0)
                db.AddInParameter(dbCommand, "@SocialTypeID", DbType.Int64, ContactSocial.SocialTypeID);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, ContactSocial.PlayerID);
            db.AddInParameter(dbCommand, "@AccountIdentifier", DbType.String, ContactSocial.AccountIdentifier);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ContactSocial.Status);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, ContactSocial.Preferred);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, ContactSocial.GlobalPreferences);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, ContactSocial.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, ContactSocial.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadSocial", DbType.String, ContactSocial.BadSocial);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, ContactSocial.OptIn);
            if (ContactSocial.ContactStatusTypeID == 0)
            {
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, null);
            }
            else
            {
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, ContactSocial.ContactStatusTypeID);
            }

            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return saved;
        }

        /// <summary>
        /// Inserts the contact information social.
        /// </summary>
        /// <param name="ContactSocial">The contact social.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static long InsertContactInfoSocial(ContactSocial ContactSocial)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_Social_Insert]");
            db.AddInParameter(dbCommand, "@SocialTypeID", DbType.Int64, ContactSocial.SocialTypeID);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, ContactSocial.PlayerID);
            db.AddInParameter(dbCommand, "@AccountIdentifier", DbType.String, ContactSocial.AccountIdentifier);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ContactSocial.Status);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, ContactSocial.Preferred);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, ContactSocial.GlobalPreferences);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, ContactSocial.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, ContactSocial.CreatedDate);
            db.AddInParameter(dbCommand, "@BadSocial", DbType.String, ContactSocial.BadSocial);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, ContactSocial.OptIn);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, ContactSocial.ContactStatusTypeID);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return saved;
        }

        /// <summary>
        /// Gets the social type list.
        /// </summary>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.SocialType&gt;.
        /// </returns>
        public static List<ATI.Loyalty.Lite.Entity.SocialType> GetSocialTypeList()
        {
            List<ATI.Loyalty.Lite.Entity.SocialType> objList = new List<ATI.Loyalty.Lite.Entity.SocialType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_X_SocialType_GetAll]");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        ATI.Loyalty.Lite.Entity.SocialType data = new ATI.Loyalty.Lite.Entity.SocialType();
                        data.SocialTypeID = reader.GetInt64(reader.GetOrdinal("SocialTypeID"));
                        data.SocialTypeName = reader.GetString(reader.GetOrdinal("SocialType"));
                        data.SocialTypeDesc = reader.GetString(reader.GetOrdinal("SocialTypeDesc"));
                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objList;
        }
        #endregion

        #region SMS
        /// <summary>
        /// Updates the contact information SMS.
        /// </summary>
        /// <param name="ContactSMS">The contact SMS.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static long UpdateContactInfoSMS(ContactSMS ContactSMS)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_Sms_Update]");
            db.AddInParameter(dbCommand, "@PLayerSmsID", DbType.Int64, ContactSMS.PlayerSMSID);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, ContactSMS.PlayerID);
            db.AddInParameter(dbCommand, "@SmsNumber", DbType.String, ContactSMS.Number);
            if (ContactSMS.SmsTypeID != 0)
                db.AddInParameter(dbCommand, "@SmsTypeID", DbType.Int64, ContactSMS.SmsTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ContactSMS.Status);
            if (ContactSMS.GlobalPreferences != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, ContactSMS.GlobalPreferences);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, ContactSMS.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, ContactSMS.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadSMS", DbType.String, ContactSMS.BadSMS);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, ContactSMS.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, ContactSMS.Preferred);
            if (ContactSMS.ContactStatusTypeID > 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, ContactSMS.ContactStatusTypeID);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return saved;
        }

        /// <summary>
        /// Inserts the contact information SMS.
        /// </summary>
        /// <param name="ContactSMS">The contact SMS.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static long InsertContactInfoSMS(ContactSMS ContactSMS)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_Sms_Insert]");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, ContactSMS.PlayerID);
            db.AddInParameter(dbCommand, "@SmsNumber", DbType.String, ContactSMS.Number);
            db.AddInParameter(dbCommand, "@SmsTypeID", DbType.Int64, ContactSMS.SmsTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ContactSMS.Status);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, ContactSMS.GlobalPreferences);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, ContactSMS.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, ContactSMS.CreatedDate);
            db.AddInParameter(dbCommand, "@BadSMS", DbType.String, ContactSMS.BadSMS);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, ContactSMS.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, ContactSMS.Preferred);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, ContactSMS.ContactStatusTypeID);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return saved;
        }

        /// <summary>
        /// Gets the SMS type list.
        /// </summary>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.SmsType&gt;.
        /// </returns>
        public static List<ATI.Loyalty.Lite.Entity.SmsType> GetSMSTypeList()
        {
            List<ATI.Loyalty.Lite.Entity.SmsType> objList = new List<ATI.Loyalty.Lite.Entity.SmsType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_X_SmsType_GetAll]");
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        ATI.Loyalty.Lite.Entity.SmsType data = new ATI.Loyalty.Lite.Entity.SmsType();
                        data.SmsTypeID = reader.GetInt64(reader.GetOrdinal("SmsTypeID"));
                        data.SmsTypeName = reader.GetString(reader.GetOrdinal("SmsType"));
                        data.SmsTypeDesc = reader.GetString(reader.GetOrdinal("SmsTypeDesc"));
                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objList;

        }
        #endregion


        /// <summary>
        /// Assigneds the offer by barcode.
        /// </summary>
        /// <param name="barCode">The bar code.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="_lnPropId">The ln property identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns>
        /// AssignedOffer.
        /// </returns>
        public static AssignedOffer AssignedOfferByBarcode(string barCode, long PlayerID, string UserID, long _lnPropId, string propertyIDs, bool hasAssignPrivateOfferPermission)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            AssignedOffer objAssignedOffer = new AssignedOffer();
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_PL_AssignedOfferByBarcode");
                db.AddInParameter(dbCommand, "@barcode", DbType.String, barCode);
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, PlayerID);
                db.AddInParameter(dbCommand, "@UserID", DbType.String, UserID);
                db.AddInParameter(dbCommand, "@DefaultPropertyID", DbType.Int64, _lnPropId);
                db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, propertyIDs);
                db.AddInParameter(dbCommand, "@HasPrivateOfferPermission", DbType.Boolean, hasAssignPrivateOfferPermission);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        objAssignedOffer.AutoRedeem = DataParser.GetSafeBool(reader, "AutoRedeem", false);
                        objAssignedOffer.AvailableStartDate = DataParser.GetSafeDateTime(reader, "AvailableStartDate",
                            DateTime.MinValue);
                        objAssignedOffer.OfferName = DataParser.GetSafeString(reader, "OfferName", string.Empty);
                        objAssignedOffer.OfferValue = DataParser.GetSafeDecimal(reader, "OfferValue", 0);
                        objAssignedOffer.PartialRedeem = DataParser.GetSafeBool(reader, "PartialRedeem", false);
                        objAssignedOffer.PlayerName = DataParser.GetSafeString(reader, PLAYERNAME, string.Empty);
                        objAssignedOffer.PlayerOfferID = DataParser.GetSafeLong(reader, "PlayerOfferID", 0);
                        objAssignedOffer.ResponseMessage = DataParser.GetSafeString(reader, "ResponseMessage",
                            string.Empty);
                        objAssignedOffer.UniversalPlayerID = DataParser.GetSafeString(reader, "UniversalPlayerID",
                            string.Empty);
                        objAssignedOffer.OfferMasterId = DataParser.GetSafeLong(reader, "OfferMasterID", 0);
                        objAssignedOffer.OfferType = DataParser.GetSafeString(reader, "OfferType", string.Empty);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objAssignedOffer;
        }
        #region Get

        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns>
        /// List&lt;PreferenceProperty&gt;.
        /// </returns>
        public static List<PreferenceProperty> ADGroupUserPropertyAccess(string groupList)
        {
            List<PreferenceProperty> lstProperty = new List<PreferenceProperty>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            //DataSet DSProperty = new DataSet();
            dbCommand = db.GetStoredProcCommand("USP_UC_X_ADGROUP_GETUSERPROPACCESS");
            db.AddInParameter(dbCommand, "@UserGroupList", DbType.String, groupList);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var _Property = new PreferenceProperty
                        {
                            PropertyID = Convert.ToInt64(DataParser.GetSafeInt(reader, "PropertyID", 0)),
                            PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty)
                        };
                        lstProperty.Add(_Property);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstProperty;
        }

        /// <summary>
        /// Gets all active property.
        /// </summary>
        /// <returns>
        /// List&lt;PreferenceProperty&gt;.
        /// </returns>
        public static List<PreferenceProperty> GetAllActiveProperty()
        {
            List<PreferenceProperty> lstProperty = new List<PreferenceProperty>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_GetAll");
                db.AddInParameter(dbCommand, "@active", DbType.Boolean, true);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var _Property = new PreferenceProperty
                        {
                            PropertyID = DataParser.GetSafeLong(reader, "PropertyID", 0),
                            PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty),
                            CorpProp = DataParser.GetSafeString(reader, "CorpProp", string.Empty)
                        };
                        lstProperty.Add(_Property);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstProperty;
        }

        /// <summary>
        /// Gets the category by property identifier.
        /// </summary>
        /// <param name="PropertyId">The property identifier.</param>
        /// <returns>
        /// List&lt;PreferenceCategory&gt;.
        /// </returns>
        public static List<PreferenceCategory> GetCategoryByPropertyID(long? PropertyId)
        {
            List<PreferenceCategory> lstPreferenceCategory = new List<PreferenceCategory>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PreferenceCategory_GetByPropertyID");
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, PropertyId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var _Category = new PreferenceCategory
                        {
                            CategoryID = DataParser.GetSafeLong(reader, "ID", 0),
                            CategoryName = DataParser.GetSafeString(reader, NAME, string.Empty)
                        };
                        lstPreferenceCategory.Add(_Category);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstPreferenceCategory;

        }

        /// <summary>
        /// Gets the preference entry by key.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetPreferenceEntryByKey(long ID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PreferenceEntry_GetByKey");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the by key.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetByKey(long ID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Preference_GetByKey");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="PreferenceCategoryID">The preference category identifier.</param>
        /// <param name="GroupList">The group list.</param>
        /// <param name="User">The user.</param>
        /// <param name="ADGroup">if set to <c>true</c> [ad group].</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetActive(long PlayerID, long? PropertyID, long? PreferenceCategoryID, string GroupList, string User, bool ADGroup = false)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Preference_GetActive");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, PlayerID);
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, PropertyID);
                db.AddInParameter(dbCommand, "@PreferenceCategoryID", DbType.Int64, PreferenceCategoryID);
                db.AddInParameter(dbCommand, "@ADGroup", DbType.Boolean, ADGroup);
                db.AddInParameter(dbCommand, "@UserGroupList", DbType.String, GroupList);

                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the preference entry by preference.
        /// </summary>
        /// <param name="PreferenceID">The preference identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetPreferenceEntryByPreference(long PreferenceID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PreferenceEntry_GetByPreference");
                db.AddInParameter(dbCommand, "@PreferenceID", DbType.Int64, PreferenceID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        #endregion

        #region Insert/Update/Delete

        /// <summary>
        /// Updates the preference entry.
        /// </summary>
        /// <param name="Preferencesentry">The preferencesentry.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long UpdatePreferenceEntry(CurrentPreferenceDetails Preferencesentry)
        {
            long saved = 1;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PreferenceEntry_Update");
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, Preferencesentry.UpdatedDate);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Preferencesentry.Active);
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, Preferencesentry.PreferenceEntryID);
            db.AddInParameter(dbCommand, "@PreferenceID", DbType.Int64, Preferencesentry.PreferenceID);
            db.AddInParameter(dbCommand, "@Preference", DbType.AnsiString, Preferencesentry.Preference);
            db.AddInParameter(dbCommand, "@User", DbType.AnsiString, Preferencesentry.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, Preferencesentry.UpdatedBy);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
                saved = 0;
            }
            return saved;
        }

        /// <summary>
        /// Updates the preference.
        /// </summary>
        /// <param name="Preference">The preference.</param>
        /// <param name="PreferenceCategoryID">The preference category identifier.</param>
        /// <param name="isOriginal">if set to <c>true</c> [is original].</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long Update_Preference(CurrentPreferenceDetails Preference, long? PreferenceCategoryID, bool isOriginal)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_Preference_Update");
            _db.AddInParameter(dbCommand, "@PreferenceCategoryID", DbType.Int64, PreferenceCategoryID);
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, Preference.PreferenceID);
            _db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, Preference.PropertyID);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, Preference.UpdatedBy);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Preference.Active);
            if (isOriginal)
            {
                _db.AddInParameter(dbCommand, "@PreferenceEntryID", DbType.Int64, Preference.PreferenceEntryID);
                _db.AddInParameter(dbCommand, "@User", DbType.AnsiString, Preference.User);
                _db.AddInParameter(dbCommand, "@Preference", DbType.AnsiString, Preference.Preference);
            }

            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
                saved = 0;
            }
            return saved;
        }

        /// <summary>
        /// Inserts the preference entry.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long InsertPreferenceEntry(CurrentPreferenceDetails entity)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_PreferenceEntry_Insert");
            _db.AddInParameter(dbCommand, "@PreferenceID", DbType.Int64, entity.PreferenceID);
            _db.AddInParameter(dbCommand, "@Preference", DbType.AnsiString, entity.Preference);
            _db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.AnsiString, entity.CreatedBy);
            _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
            _db.AddInParameter(dbCommand, "@PreferenceEntryDate", DbType.DateTime, DateTime.Now);
            _db.AddInParameter(dbCommand, "@User", DbType.AnsiString, entity.CreatedBy);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
                saved = 0;
            }
            return saved;
        }

        /// <summary>
        /// Creates the preference.
        /// </summary>
        /// <param name="preferenceEntity">The preference entity.</param>
        /// <param name="User">The user.</param>
        /// <param name="Preference">The preference.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long Create_Preference(PreferenceEntity preferenceEntity, string User, string Preference)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_Preference_Create");
            _db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, preferenceEntity.PlayerID);
            _db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, preferenceEntity.PropertyID);
            _db.AddInParameter(dbCommand, "@PreferenceCategoryID", DbType.Int64, preferenceEntity.PreferenceCategoryID);
            _db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.AnsiString, preferenceEntity.CreatedBy);
            _db.AddInParameter(dbCommand, "@User", DbType.AnsiString, User);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            _db.AddInParameter(dbCommand, "@Preference", DbType.AnsiString, Preference);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
                saved = 0;
            }
            return saved;
        }
        #endregion

        /// <summary>
        /// Gets the configuration details by configuration value.
        /// </summary>
        /// <param name="StrCode">The string code.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string GetConfigDetailsByConfigValue(string StrCode)
        {
            string configValue2 = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ConfigDetail_GetAll");
            db.AddInParameter(dbCommand, "@ConfigValue1", DbType.String, StrCode);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            configValue2 = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return configValue2;
        }

        /// <summary>
        /// Get config detail by config id
        /// </summary>
        /// <param name="configID">config id</param>
        /// <returns>
        /// return config detail
        /// </returns>
        public List<ConfigDetailValues> GetConfigDetailsListById(long configID)
        {
            List<ConfigDetailValues> list = new List<ConfigDetailValues>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            //Database db = DatabaseFactory.CreateDatabase(XCCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ConfigDetail_GetAll");

            db.AddInParameter(dbCommand, "@ConfigID", DbType.Int64, configID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        ConfigDetailValues objInfoDetails = new ConfigDetailValues();
                        objInfoDetails.ConfigValue1 = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                        objInfoDetails.ConfigValue2 = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                        objInfoDetails.ConfigValue3 = DataParser.GetSafeString(dataReader, "ConfigValue3", string.Empty);
                        objInfoDetails.ConfigValue4 = DataParser.GetSafeString(dataReader, "ConfigValue4", string.Empty);
                        objInfoDetails.ConfigValue5 = DataParser.GetSafeString(dataReader, "ConfigValue5", string.Empty);
                        objInfoDetails.ConfigValue6 = DataParser.GetSafeString(dataReader, "ConfigValue6", string.Empty);
                        list.Add(objInfoDetails);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return list;

        }

        /// <summary>
        /// Gets the universal player identifier.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string GetUniversalPlayerID(long PlayerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PLAYER_GET_BY_KEY);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, PlayerID);
            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    return (string)ds.Tables[0].Rows[0]["UniversalPlayerID"];
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }
            return "";
        }
        /// <summary>
        /// Gets the player hexadecimal value by identifier.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public static string GetPlayerHexValueByID(long PlayerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Player_GetByKey");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    return (string)ds.Tables[0].Rows[0]["HexValue"];
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }
            return "";
        }

        /// <summary>
        /// Gets the dap description.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public static string GetDAPDescription(long PlayerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_DAPPlan_GetAll_BydefaultProp");
            db.AddInParameter(dbCommand, "@DAPPlanID", DbType.Int64, PlayerID);
            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    return (string)ds.Tables[0].Rows[0]["DAPPlanDesc"];
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }
            return "";
        }
        #region spyder

        /// <summary>
        /// Serializes the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns>
        /// String.
        /// </returns>
        public static String Serialize(Object obj)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(obj.GetType());
                StringBuilder sb = new StringBuilder();
                StringWriter writer = new StringWriter(sb);
                serializer.Serialize(writer, obj);
                return sb.ToString();
            }
            catch
            {
                return String.Empty;
            }
        }

        /// <summary>
        /// Gets the external balance.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// PointBalanceInfo.
        /// </returns>
        public static PointBalanceInfo GetExternalBalance(long PlayerID)
        {
            string UniversalPlayerID = GetUniversalPlayerID(PlayerID);

            string configValue2URL = GetConfigDetailsByConfigValue("EXTERNAL_SERVICE_URL");

            PointBalanceInfo pointBalanceInfo = new PointBalanceInfo();
            PointBalanceRequest request = new PointBalanceRequest();
            request.Parameters = new PointBalanceNotification();
            PointBalanceResponse response = new PointBalanceResponse();
            response.ResultCode = new SpyderResultCode();
            response.ResultData = new PointBalanceReturn();
            response.ResultData.PointBalance = new PointsBalanceData();
            response.ErrorDetails = new HaloSpyderException();
            HaloSpyderException resp = new HaloSpyderException();
            SpyderResultCode ResultCode = new SpyderResultCode();
            PointBalanceReturn BalanceReturn = new PointBalanceReturn();

            try
            {
                int intCustomerID;
                if (int.TryParse(UniversalPlayerID, out intCustomerID))
                {
                    request.Parameters.CustomerID = intCustomerID;
                    SpyderHaloServiceClient client = new SpyderHaloServiceClient("BasicHttpBinding_SpyderHaloService",
                        configValue2URL);

                    // request Log
                    var requestSerialized = Serialize(request);
                    allicationlogger.InsertLog(LogType.Trace, "GETEXTERNALBALANCE()", "REQUEST", requestSerialized);

                    resp = client.GetCustomerCurrentPoints(request.Parameters, out ResultCode, out BalanceReturn);
                    response.ResultCode = ResultCode;
                    response.ResultData.CustomerID = intCustomerID;

                    if (SpyderResultCode.SUCCESS == ResultCode)
                    {
                        response.ResultData.PointBalance.CardScore = BalanceReturn.PointBalance.CardScore;
                        response.ResultData.PointBalance.SlotPoints = BalanceReturn.PointBalance.SlotPoints;
                        response.ResultData.PointBalance.TableGamesPoints = BalanceReturn.PointBalance.TableGamesPoints;

                        pointBalanceInfo = new PointBalanceInfo();
                        pointBalanceInfo.TierPoints = BalanceReturn.PointBalance.CardScore;
                        pointBalanceInfo.CashbackPoints = BalanceReturn.PointBalance.SlotPoints;
                        pointBalanceInfo.CompPoints = BalanceReturn.PointBalance.TableGamesPoints;
                    }
                    else
                    {
                        response.ResultData.PointBalance.CardScore = 0;
                        response.ResultData.PointBalance.SlotPoints = 0;
                        response.ResultData.PointBalance.TableGamesPoints = 0;
                        response.ErrorDetails.InnerException = resp.InnerException.InnerException;
                        response.ErrorDetails.Message = resp.Message;

                        pointBalanceInfo = new PointBalanceInfo();
                        pointBalanceInfo.TierPoints = 0;
                        pointBalanceInfo.CashbackPoints = 0;
                        pointBalanceInfo.CompPoints = 0;
                    }
                    // response Log
                    var responseSerialized = Serialize(response);
                    allicationlogger.InsertLog(LogType.Trace, "GETEXTERNALBALANCE()", "RESPONSE", responseSerialized);
                }
                else
                {
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = String.Format("{0} : Invalid UniversalplayerID", UniversalPlayerID);
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return pointBalanceInfo;
        }


        #endregion spyder

        #region ENROLL Player
        #region DropDown / Comman
        /// <summary>
        /// Gets the identification type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetIdentificationTypeList(long? propertyId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_IdentificationType_GetAll");
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, propertyId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the prefix list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetPrefixList(long? propertyId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Title_Get");
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, propertyId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }
        /// <summary>
        /// Gets the suffix list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetSuffixList(long? propertyId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Suffix_GetAll");
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }
        /// <summary>
        /// Gets the enrollment type list.
        /// </summary>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="enrollmentTypeId">The enrollment type identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetEnrollmentTypeList(bool active, long? PropertyID, long? enrollmentTypeId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EnrollmentType_Get");
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, PropertyID);
                db.AddInParameter(dbCommand, "@EnrollmentTypeID", DbType.Int64, enrollmentTypeId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the enrollment default list.
        /// </summary>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="enrollmentTypeId">The enrollment type identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public DataSet GetEnrollmentDefaultList()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_EnrollmentDefaults_sel");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the type of the gender.
        /// </summary>
        /// <returns>
        /// List&lt;TypeInfo&gt;.
        /// </returns>
        public static List<ATI.Loyalty.Lite.Entity.TypeInfo> GetGenderType()
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> genders = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_Gender_Get");
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            genders.Add(new ATI.Loyalty.Lite.Entity.TypeInfo
                            {
                                TypeName = DataParser.GetSafeString(dataReader, "GenderName", string.Empty),
                                TypeDesc = DataParser.GetSafeString(dataReader, "GenderCode", string.Empty)

                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return genders;
        }

        /// <summary>
        /// Gets the next univeral player identifier.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string GetNextUniveralPlayerId()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_GetNextUniveralPlayerID");

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    return ds.Tables[0].Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return "";

        }
        /// <summary>
        /// Gets the state code list.
        /// </summary>
        /// <param name="countryCodeId">The country code identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetStateCodeList(long? countryCodeId = null, string stateCode = "")
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("USP_UC_X_StateCode_GetAll");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@CountryCodeId", DbType.Int64, countryCodeId);
            if (!string.IsNullOrEmpty(stateCode))
                db.AddInParameter(dbCommand, "@StateCode", DbType.String, stateCode);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the nationality list.
        /// </summary>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetNationalityList()
        {
            DataSet dsSysnc = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Nationality_GetAll");

            try
            {
                dsSysnc = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return dsSysnc;
        }
        #endregion


        #region Player Identity

        /// <summary>
        /// Reads the spider configuration.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool ReadSpiderConfig()
        {
            bool isSpyderServiceEnabled = false;
            var dsConfig = getConfigvalues("SpyderService");
            if (dsConfig != null && dsConfig.Count > 0)
            {
                isSpyderServiceEnabled = dsConfig.First().ConfigValue1 == "Y" ? true : false;
            }
            return isSpyderServiceEnabled;
        }

        /// <summary>
        /// Updates the player.
        /// </summary>
        /// <param name="playerInfo">The player information.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long UpdatePlayer(PlayerEnrollmentInfo playerInfo)
        {
            long playerId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Player_Update"))
                    {
                        db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerInfo.PlayerId);
                        db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, playerInfo.UniversalPlayerId);
                        db.AddInParameter(dbCommand, "@FirstName", DbType.String, playerInfo.FIRSTNAME);
                        db.AddInParameter(dbCommand, "@MiddleName", DbType.String, playerInfo.MIDDLENAME);
                        db.AddInParameter(dbCommand, "@LastName", DbType.String, playerInfo.LASTNAME);
                        if (playerInfo.Suffix != "")
                            db.AddInParameter(dbCommand, "@Suffix", DbType.String, playerInfo.Suffix);
                        db.AddInParameter(dbCommand, "@PreferredName", DbType.String, playerInfo.Preffered);
                        db.AddInParameter(dbCommand, "@FullName", DbType.String, playerInfo.DisplayName);
                        db.AddInParameter(dbCommand, "@PlayerVIP", DbType.Boolean, playerInfo.IsPlayerVIP);
                        db.AddInParameter(dbCommand, "@Hosted", DbType.Boolean, playerInfo.IsHosted);
                        db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, playerInfo.CreatedBy);
                        db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, playerInfo.UpdatedDate);
                        db.AddInParameter(dbCommand, "@HexValue", DbType.String, playerInfo.HexValue);
                        if (playerInfo.DATEOFBIRTH != DateTime.MinValue)
                            db.AddInParameter(dbCommand, "@BirthDate", DbType.DateTime, playerInfo.DATEOFBIRTH);
                        if (playerInfo.TitleId > 0)
                            db.AddInParameter(dbCommand, "@TitleID", DbType.Int64, playerInfo.TitleId);
                        if (playerInfo.Gender != "0")
                            db.AddInParameter(dbCommand, "@Gender", DbType.String, playerInfo.Gender);
                        db.AddInParameter(dbCommand, "@EnrollmentTypeId", DbType.Int64, playerInfo.EnrollmentTypeId);
                        if (playerInfo.EnrollmentPropertyId > 0)
                        {
                            db.AddInParameter(dbCommand, "@propertyID", DbType.Int64, playerInfo.EnrollmentPropertyId);
                        }
                        db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, playerInfo.Source);
                        db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, playerInfo.SourcePropertyID);
                        db.AddInParameter(dbCommand, USERID, DbType.AnsiString, playerInfo.UserID);
                        db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, playerInfo.AuthorizerID);
                        db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, playerInfo.TransactionDate);
                        db.AddInParameter(dbCommand, "@Occupation", DbType.String, playerInfo.Occupation);
                        playerId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                        playerInfo.PlayerId = playerId;
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return playerId;
        }

        /// <summary>
        /// Inserts the player.
        /// </summary>
        /// <param name="playerInfo">The player information.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>
        /// EnrollmentSpyder.
        /// </returns>
        public static EnrollmentSpyder InsertPlayer(PlayerEnrollmentInfo playerInfo, out string universalPlayerId)
        {
            universalPlayerId = string.Empty;
            string connectionString = ConfigurationManager.ConnectionStrings["HALo.SideCar.Business.Properties.Settings.HALOCOREDEVConnectionString"].ConnectionString;
            EnrollmentSpyder objEnrollmentSpyder = new EnrollmentSpyder();
            bool isSpyderServiceEnabled = false;
            string spyderServiceUrl = string.Empty;
            var dsConfig = getConfigvalues("SpyderService");
            if (dsConfig != null && dsConfig.Count > 0)
            {
                isSpyderServiceEnabled = dsConfig.First().ConfigValue1 == "Y" ? true : false;
                spyderServiceUrl = dsConfig.First().ConfigValue2;
            }

            bool isAccountDigitConversionEnabled = false;
            DataSet dsAccountConfig = GetConfigInfoByCode("ACCOUNT_DIGIT_CONVERSION");
            if (dsAccountConfig != null && dsAccountConfig.Tables[0].Rows.Count > 0)
                isAccountDigitConversionEnabled = dsAccountConfig.Tables[0].Rows[0]["ConfigValue1"].ToString() == "Y" ? true : false;
            if (isAccountDigitConversionEnabled)
            {
                isSpyderServiceEnabled = isSpyderServiceEnabled ? CheckIfPropertyHasSypderMode(playerInfo.EnrollmentPropertyId) : isSpyderServiceEnabled;
            }
            IPlayerEnrollment playerEnroll = new EnrollFactory().CreateInstance(isSpyderServiceEnabled, spyderServiceUrl, connectionString);
            EnrollRequest request = new EnrollRequest();
            //Assembla Ticket #7684 - BOYD: WebApp / Batch Card Print : Enrollmentment- Spyder accept only 10 character for UserID and SystemUserID - So take take right 10 character if length is greater than 10.
            request.CreatedBy = playerInfo.CreatedBy.Length > 10 ? playerInfo.CreatedBy.Substring(playerInfo.CreatedBy.Length - 10) : playerInfo.CreatedBy;
            request.DOB = playerInfo.DATEOFBIRTH;
            request.EnrollmentTypeId = playerInfo.EnrollmentTypeId.ToString();
            request.FirstName = playerInfo.FIRSTNAME;
            request.FullName = playerInfo.FullName;
            request.Gender = playerInfo.Gender;
            request.Hosted = playerInfo.IsHosted;
            request.LastName = playerInfo.LASTNAME;
            request.MiddleName = string.IsNullOrEmpty(playerInfo.MIDDLENAME) ? string.Empty : playerInfo.MIDDLENAME.Substring(0, 1);
            request.NamePrefix = playerInfo.TITLE;
            request.NameSuffix = playerInfo.Suffix;
            request.PlayerVIP = playerInfo.IsPlayerVIP;
            request.Occupation = playerInfo.Occupation;
            request.IsAccountDigitConversionEnabled = isAccountDigitConversionEnabled;
            request.SourcePropertyID = playerInfo.SourcePropertyID;
            if (isSpyderServiceEnabled)//If SpyderService is enabled, Fetch Borrowed property ID for enrolling
            {
                request.PropertyId = FetchEnrollmentPropertyID(playerInfo.EnrollmentPropertyId);
            }
            else
            {
                request.PropertyId = playerInfo.EnrollmentPropertyId;
            }
            request.TitleId = playerInfo.TitleId;

            objEnrollmentSpyder.IsSpyderServiceEnabled = isSpyderServiceEnabled;
            objEnrollmentSpyder.EnrolledPropertyId = playerInfo.EnrollmentPropertyId;
            objEnrollmentSpyder.BorrowedPropertyId = request.PropertyId;
            try
            {
                EnrollResponse response = playerEnroll.EnrollPlayer(request);
                if (response.ResultCode == ResultCode.Success)
                {
                    playerInfo.PlayerId = response.PlayerId;
                    playerInfo.UniversalPlayerId = response.UniversalPlayerID;
                    universalPlayerId = response.UniversalPlayerID;

                    objEnrollmentSpyder.PlayerId = response.PlayerId;
                    objEnrollmentSpyder.UniversalPlayerID = response.UniversalPlayerID;
                    objEnrollmentSpyder.ErrorDescription = response.ErrorDescription;

                    if (playerInfo.UniversalPlayerId != null && playerInfo.UniversalPlayerId.Length < 9)
                    {
                        playerInfo.UniversalPlayerId = playerInfo.UniversalPlayerId.PadLeft(9, '0');
                    }
                    string key = getEncryptionKey();
                    string HexValue = ATI.Loyalty.Common.Shared.Utilities.EncryptionUtil.Encrypt(objEnrollmentSpyder.UniversalPlayerID, key);
                    UpdatePlayerHex(objEnrollmentSpyder.PlayerId, HexValue);

                    //Update 
                    if (isSpyderServiceEnabled && request.PropertyId != playerInfo.EnrollmentPropertyId) // Spyder service is enabled and borrowed property is not same as hybrid property
                    {
                        UpdatePlayerEnrollmentPropertyId(playerInfo.PlayerId, playerInfo.EnrollmentPropertyId); //Update EnrollmentPropertyID  to Hybrid PropertyID 
                    }
                    //processing player tier bonus
                    var playerBLL = new PlayerBLL();
                    var processTierBonusRequest = new ProcessTierBonusRequest();
                    processTierBonusRequest.PlayerId = response.PlayerId;
                    processTierBonusRequest.UserId = playerInfo.LoggedInUserId;
                    processTierBonusRequest.DefaultPropertyId = playerInfo.EnrollmentPropertyId;
                    processTierBonusRequest.InterfacesEnum = Ati.Buckets.Models.Enums.InterfacesEnum.LoyaltyLite;
                    playerBLL.ProcessTierBonus(processTierBonusRequest);

                    //Generate new OCR based on ENABLEMAXCARD configuration
                    playerBLL.GenerateNewOCR(processTierBonusRequest.PlayerId);

                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objEnrollmentSpyder;
        }
        /// <summary>
        /// Fetches the enrollment property identifier.
        /// </summary>
        /// <param name="EnrollmentPropertyId">The enrollment property identifier.</param>
        /// <returns></returns>
        public static long FetchEnrollmentPropertyID(long EnrollmentPropertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_CheckAltSpyEnrollment_Get");
            long borrowProperty = EnrollmentPropertyId;
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, EnrollmentPropertyId);
            db.AddOutParameter(dbCommand, "@Result", DbType.Int64, 4);
            try
            {
                borrowProperty = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return borrowProperty;
        }
        /// <summary>
        /// Updates the player hexadecimal.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="hexValue">The hexadecimal value.</param>
        public static void UpdatePlayerHex(long playerId, string hexValue)
        {
            PlayerInfo objPlayerInfo = new PlayerInfo();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Player_Update_Hex");
            if (playerId != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@HexValue", DbType.String, hexValue);
            }

            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
        }

        /// <summary>
        /// Updates the player enrollment property identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="EnrollmentPropertyId">The enrollment property identifier.</param>
        public static void UpdatePlayerEnrollmentPropertyId(long playerId, long EnrollmentPropertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_EnrollmentPropertyID_Update");
            if (playerId != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@EnrollmentPropertyID", DbType.Int64, EnrollmentPropertyId);
                db.AddOutParameter(dbCommand, "@ModifiedPlayerId", DbType.Int64, 0);
            }
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
        }

        /// <summary>
        /// Synchronizes the player after enrollment.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="transEmployee">The trans employee.</param>
        /// <param name="sourceProperty">The source property.</param>
        public static void SyncPlayerAfterEnrollment(long playerID, string universalPlayerID, long propertyId, long userId, string transEmployee, long? sourceProperty = null)
        {
            try
            {
                new System.Threading.Thread(() =>
                {
                    try
                    {
                        if (playerID > 0)
                        {
                            BUSINESS.SyncPlayer.SyncPlayerData syncPlayer = new BUSINESS.SyncPlayer.SyncPlayerData(playerID, universalPlayerID, "", transEmployee, 0, true, true, true, true, false, true, true);
                            syncPlayer.EnrollForeignPlayer(propertyId, userId, universalPlayerID, sourceProperty);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLogInfo objErr = new ErrorLogInfo();
                        objErr.Active = true;
                        objErr.LogDate = DateTime.Now;
                        objErr.LogMessage = ex.ToString();
                        objErr.LogType = MethodBase.GetCurrentMethod().Name;
                        objErr.SourceType = LOYALTY_LITE;
                        LogError(objErr);
                    }
                }).Start();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
        }
        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// PlayerEnrollmentInfo.
        /// </returns>
        public PlayerEnrollmentInfo GetPlayerInfo(long playerId)
        {
            PlayerEnrollmentInfo objPlayerInfo = new PlayerEnrollmentInfo();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Player_Get");
            if (playerId != 0)
            {
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    objPlayerInfo = ReadPlayerEnrollmentInfo(dataReader);
                }

                var playerFlags = this.GetPlayerExternalFlags(objPlayerInfo.PlayerId);
                objPlayerInfo.IsCredit = !playerFlags.IsNullOrEmpty()
                    && playerFlags.Any(f => f.Equals(PlayerFlagType.Credit.GetDescription(), StringComparison.InvariantCultureIgnoreCase));
                objPlayerInfo.IsLimited = !playerFlags.IsNullOrEmpty()
                    && playerFlags.Any(f => f.Equals(PlayerFlagType.CreditLimited.GetDescription(), StringComparison.InvariantCultureIgnoreCase));

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objPlayerInfo;
        }

        /// <summary>
        /// Gets the player external flags.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="flagType">Type of the flag.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public List<string> GetPlayerExternalFlags(long playerId)
        {
            var playerFlags = new List<string>();
            try
            {
                var _playerFlagDAL = new PlayerFlagDAL();
                playerFlags = _playerFlagDAL.GetPlayerFlagTypes(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return playerFlags;
        }

        /// <summary>
        /// Reads the player enrollment information.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns>
        /// PlayerEnrollmentInfo.
        /// </returns>
        private static PlayerEnrollmentInfo ReadPlayerEnrollmentInfo(IDataReader dataReader)
        {
            PlayerEnrollmentInfo playerInfo = new PlayerEnrollmentInfo();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        playerInfo.PlayerId = DataParser.GetSafeLong(dataReader, "PlayerID", 0);
                        playerInfo.UniversalPlayerId = DataParser.GetSafeString(dataReader, "UniversalPlayerID", string.Empty);
                        playerInfo.EnrollmentName = DataParser.GetSafeString(dataReader, "EnrollmentName", string.Empty);
                        playerInfo.FIRSTNAME = DataParser.GetSafeString(dataReader, "FirstName", string.Empty);
                        playerInfo.MIDDLENAME = DataParser.GetSafeString(dataReader, "MiddleName", string.Empty);
                        playerInfo.LASTNAME = DataParser.GetSafeString(dataReader, "LastName", string.Empty);
                        playerInfo.DATEOFBIRTH = DataParser.GetSafeDateTime(dataReader, "BirthDate", DateTime.MinValue);
                        playerInfo.EnrollmentPropertyId = DataParser.GetSafeLong(dataReader, "EnrollmentPropertyId", 0);
                        playerInfo.EnrollmentTypeId = DataParser.GetSafeLong(dataReader, "EnrollmentTypeID", 0);
                        playerInfo.Suffix = DataParser.GetSafeString(dataReader, "Suffix", string.Empty);
                        playerInfo.TitleId = DataParser.GetSafeLong(dataReader, "TitleID", 0);
                        playerInfo.Gender = DataParser.GetSafeString(dataReader, "GenderType", string.Empty);
                        playerInfo.EnrollmentTypeMasterId = DataParser.GetSafeLong(dataReader, "EnrollmentTypeMasterID", 0);
                        playerInfo.IsPlayerMerged = DataParser.GetSafeBool(dataReader, "IsMergedPayer", false);
                        playerInfo.EncoreID = DataParser.GetSafeString(dataReader, "EnrollCoreID", string.Empty);
                        playerInfo.Occupation = DataParser.GetSafeString(dataReader, "Occupation", string.Empty);
                        playerInfo.EnrollmentName = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return playerInfo;
        }

        #endregion

        # region Address
        /// <summary>
        /// Deletes the address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long DeleteAddress(PlayerAddress address)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Update");
            db.AddInParameter(dbCommand, "@PlayerAddrID", DbType.Int64, address.ID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, address.Active);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, address.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, address.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, address.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, address.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, address.TransactionDate);
            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return addressId;
        }
        /// <summary>
        /// Updates the address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long UpdateAddress(PlayerAddress address, bool enableContactVerification)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Update");
            db.AddInParameter(dbCommand, "@PlayerAddrID", DbType.Int64, address.ID);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, address.PlayerId);

            if (address.AddressTypeID != 0)
                db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, address.AddressTypeID);

            db.AddInParameter(dbCommand, "@Address1", DbType.String, address.Address1);
            db.AddInParameter(dbCommand, "@Address2", DbType.String, address.Address2);
            db.AddInParameter(dbCommand, "@City", DbType.String, address.City);
            if (address.StateCodeID > 0)
                db.AddInParameter(dbCommand, "@StateCodeID", DbType.String, address.StateCodeID);

            if (address.CountryCodeID > 0)
                db.AddInParameter(dbCommand, "@CountryCodeID", DbType.String, address.CountryCodeID);

            db.AddInParameter(dbCommand, "@ZipCode", DbType.String, address.ZipCode);
            db.AddInParameter(dbCommand, "@ZipPlusFour", DbType.String, address.ZipPlusFour);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, address.Preferred);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, address.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, address.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, address.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadAddress", DbType.Boolean, address.BadAddress);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, address.OptIn);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, address.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, address.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, address.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, address.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, address.TransactionDate);
            db.AddInParameter(dbCommand, "@ContactVerificationStatusID", DbType.Byte, address.ContactVerificationStatusID);
            db.AddInParameter(dbCommand, "@EnableContactVerificationFlag", DbType.Boolean, enableContactVerification);
            if (address.IsTempAddress)
            {
                db.AddInParameter(dbCommand, "@IsTemporary", DbType.String, address.IsTempAddress);
                db.AddInParameter(dbCommand, "@ValidFrom", DbType.String, address.TempAddressStartDateTime);
                db.AddInParameter(dbCommand, "@ValidTo", DbType.String, address.TempAddressEndDateTime);
            }

            if (address.GlobalPrefrence != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, address.GlobalPrefrence);

            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return addressId;
        }

        /// <summary>
        /// Inserts the address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long InsertAddress(PlayerAddress address, bool enableContactVerification)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Insert");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, address.PlayerId);
            db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, address.AddressTypeID);
            db.AddInParameter(dbCommand, "@Address1", DbType.String, address.Address1);
            db.AddInParameter(dbCommand, "@Address2", DbType.String, address.Address2);
            db.AddInParameter(dbCommand, "@City", DbType.String, address.City);

            if (address.StateCodeID > 0)
                db.AddInParameter(dbCommand, "@StateCodeID", DbType.String, address.StateCodeID);

            db.AddInParameter(dbCommand, "@ZipCode", DbType.String, address.ZipCode);
            db.AddInParameter(dbCommand, "@ZipPlusFour", DbType.String, address.ZipPlusFour);
            if (address.CountryCodeID > 0)
                db.AddInParameter(dbCommand, "@CountryCodeID", DbType.String, address.CountryCodeID);

            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, address.Preferred);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, address.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, address.Active);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, address.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, address.CreatedDate);
            db.AddInParameter(dbCommand, "@BadAddress", DbType.Boolean, address.BadAddress);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, address.OptIn);
            db.AddInParameter(dbCommand, "@IsTemporary", DbType.String, address.IsTempAddress);
            db.AddInParameter(dbCommand, "@ValidFrom", DbType.String, address.TempAddressStartDateTime);
            db.AddInParameter(dbCommand, "@ValidTo", DbType.String, address.TempAddressEndDateTime);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, address.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, address.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, address.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, address.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, address.TransactionDate);
            db.AddInParameter(dbCommand, "@ContactVerificationStatusID", DbType.Byte, address.ContactVerificationStatusID);
            db.AddInParameter(dbCommand, "@EnableContactVerificationFlag", DbType.Boolean, enableContactVerification);
            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return addressId;
        }

        /// <summary>
        /// Gets the address.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerAddressId">The player address identifier.</param>
        /// <returns>
        /// List&lt;PlayerAddress&gt;.
        /// </returns>
        public static List<PlayerAddress> GetAddress(long playerId, long? playerAddressId)
        {
            var lstObjPlayerInfo = new List<PlayerAddress>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("USP_UC_PL_Address_Get");

            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            if (playerAddressId != null)
                db.AddInParameter(dbCommand, "@PlayerAddrID", DbType.Int64, playerAddressId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadAddress(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstObjPlayerInfo;
        }
        /// <summary>
        /// Reads the address.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns>
        /// List&lt;PlayerAddress&gt;.
        /// </returns>
        private static List<PlayerAddress> ReadAddress(IDataReader dataReader)
        {
            var lstPlayerAddressInfo = new List<PlayerAddress>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerAddressInfo = new PlayerAddress
                        {
                            ID = DataParser.GetSafeLong(dataReader, "PlayerAddrID", 0),
                            Address1 = DataParser.GetSafeString(dataReader, "Address1", string.Empty),
                            Address2 = DataParser.GetSafeString(dataReader, "Address2", string.Empty),
                            Address3 = DataParser.GetSafeString(dataReader, "Address3", string.Empty),
                            AddressTypeID = DataParser.GetSafeLong(dataReader, "AddressTypeID", 0),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            GlobalPrefrence = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            City = DataParser.GetSafeString(dataReader, "City", string.Empty),
                            ZipCode = DataParser.GetSafeString(dataReader, "ZipCode", string.Empty),
                            ZipPlusFour = DataParser.GetSafeString(dataReader, "ZipPlusFour", string.Empty),
                            StateCodeID = DataParser.GetSafeLong(dataReader, "stateCodeID", 0),
                            CountryCodeID = DataParser.GetSafeLong(dataReader, "CountryCodeID1", 0),
                            BadAddress = DataParser.GetSafeBool(dataReader, "BadAddress", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            TempAddressStartDateTime = DataParser.GetSafeDateTime(dataReader, "ValidFrom", DateTime.MinValue),
                            TempAddressEndDateTime = DataParser.GetSafeDateTime(dataReader, "ValidTo", DateTime.MinValue),
                            ContactVerificationStatusID = DataParser.GetSafeByte(dataReader, "ContactVerificationStatusID", 1)
                        };
                        lstPlayerAddressInfo.Add(objPlayerAddressInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstPlayerAddressInfo;
        }
        #endregion

        #region Identification
        /// <summary>
        /// Deletes the identification.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long DeleteIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Identification_Update");
            db.AddInParameter(dbCommand, "@PlayerIdentificationID", DbType.Int64, identity.ID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, false);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, identity.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, identity.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, identity.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, identity.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, identity.TransactionDate);
            try
            {
                identificationId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return identificationId;
        }

        /// <summary>
        /// Inserts the identification.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long InsertIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Identification_Insert");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, identity.PlayerId);
            db.AddInParameter(dbCommand, "@IDNumber", DbType.String, identity.IDNumber);
            if (identity.ExpireDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, identity.ExpireDate);
            else
                db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, (DateTime)SqlDateTime.MaxValue);
            db.AddInParameter(dbCommand, "@IdentificationTypeID", DbType.Int64, identity.IdentificationTypeId);
            if (identity.Gender != "-1")
                db.AddInParameter(dbCommand, "@Gender", DbType.AnsiString, identity.Gender);
            if (identity.CountryCodeId > 0)
                db.AddInParameter(dbCommand, "@CountryCodeID", DbType.Int64, identity.CountryCodeId);
            if (identity.StateCodeId > 0)
                db.AddInParameter(dbCommand, "@StateCodeID", DbType.Int64, identity.StateCodeId);
            db.AddInParameter(dbCommand, "@IDVerify", DbType.Boolean, identity.IDVerify);
            if (identity.IDVerifyDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@IDVerifyDate", DbType.DateTime, identity.IDVerifyDate);

            if (identity.BirthDay != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@BirthDay", DbType.DateTime, identity.BirthDay);

            if (identity.NationalityId > 0)
                db.AddInParameter(dbCommand, "@NationalityID", DbType.Int64, identity.NationalityId);

            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, identity.Primary);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, identity.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, identity.CreatedDate);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, identity.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, identity.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, identity.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, identity.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, identity.TransactionDate);
            db.AddInParameter(dbCommand, NON_US_CITIZENSHIP, DbType.Boolean, identity.NonUSCitizen);
            try
            {
                identificationId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return identificationId;
        }

        /// <summary>
        /// Updates the identification.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long UpdateIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Identification_Update");
            db.AddInParameter(dbCommand, "@PlayerIdentificationID", DbType.Int64, identity.ID);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, identity.PlayerId);
            db.AddInParameter(dbCommand, "@IDNumber", DbType.String, identity.IDNumber);
            if (identity.ExpireDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, identity.ExpireDate);
            else
                db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, (DateTime)SqlDateTime.MaxValue);
            db.AddInParameter(dbCommand, "@IdentificationTypeID", DbType.Int64, identity.IdentificationTypeId);
            if (identity.Gender != "-1")
                db.AddInParameter(dbCommand, "@Gender", DbType.AnsiString, identity.Gender);
            if (identity.CountryCodeId > 0)
                db.AddInParameter(dbCommand, "@CountryCodeID", DbType.Int64, identity.CountryCodeId);
            if (identity.StateCodeId > 0)
                db.AddInParameter(dbCommand, "@StateCodeID", DbType.Int64, identity.StateCodeId);
            db.AddInParameter(dbCommand, "@IDVerify", DbType.Boolean, identity.IDVerify);
            if (identity.IDVerifyDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@IDVerifyDate", DbType.DateTime, identity.IDVerifyDate);

            if (identity.BirthDay != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@BirthDay", DbType.DateTime, identity.BirthDay);

            if (identity.NationalityId > 0)
                db.AddInParameter(dbCommand, "@NationalityID", DbType.Int64, identity.NationalityId);

            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, identity.Primary);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Bad", DbType.Boolean, identity.Bad);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, identity.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, identity.UpdatedDate);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, identity.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, identity.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, identity.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, identity.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, identity.TransactionDate);
            db.AddInParameter(dbCommand, NON_US_CITIZENSHIP, DbType.Boolean, identity.NonUSCitizen);
            if (identity.IDImage != null)
                db.AddInParameter(dbCommand, "@IDImage", DbType.Binary, identity.IDImage);


            try
            {
                identificationId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return identificationId;
        }

        /// <summary>
        /// Gets the identification.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerIdentificationId">The player identification identifier.</param>
        /// <returns>
        /// List&lt;PlayerIdentification&gt;.
        /// </returns>
        public static List<PlayerIdentification> GetIdentification(long playerId, long? playerIdentificationId)
        {
            var lstObjPlayerInfo = new List<PlayerIdentification>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Identification_Get");

            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            if (playerIdentificationId != null)
                db.AddInParameter(dbCommand, "@PlayerIdentificationID", DbType.Int64, playerIdentificationId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadIdentification(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstObjPlayerInfo;
        }

        /// <summary>
        /// Reads the identification.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns>
        /// List&lt;PlayerIdentification&gt;.
        /// </returns>
        private static List<PlayerIdentification> ReadIdentification(IDataReader dataReader)
        {
            var lstPlayerInfo = new List<PlayerIdentification>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerInfo = new PlayerIdentification
                        {
                            ID = DataParser.GetSafeLong(dataReader, "PLayerIdentificationID", 0),
                            PlayerId = DataParser.GetSafeLong(dataReader, "PLayerID", 0),
                            IDNumber = DataParser.GetSafeString(dataReader, "IDNumber", ""),
                            ExpireDate = DataParser.GetSafeDateTime(dataReader, "ExpireDate", DateTime.MinValue),
                            IdentificationTypeId = DataParser.GetSafeLong(dataReader, "IdentificationTypeID", 0),
                            CountryCodeId = DataParser.GetSafeLong(dataReader, "CountryCodeID", 0),
                            StateCodeId = DataParser.GetSafeLong(dataReader, "StateCodeID", 0),
                            IDVerify = DataParser.GetSafeBool(dataReader, "IDVerify", false),
                            IDVerifyDate = DataParser.GetSafeDateTime(dataReader, "IDVerifyDate", DateTime.Now),
                            BirthDay = DataParser.GetSafeDateTime(dataReader, "BirthDay", DateTime.MinValue),
                            NationalityId = DataParser.GetSafeLong(dataReader, "NationalityID", 0),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            Bad = DataParser.GetSafeBool(dataReader, "Bad", false),
                            Gender = DataParser.GetSafeString(dataReader, "Gender", ""),
                            PropertyId = DataParser.GetSafeLong(dataReader, "PropertyID", 0),
                            NonUSCitizen = DataParser.GetSafeBool(dataReader, "IsNonUSCitizen", false),
                            IsSSN = DataParser.GetSafeBool(dataReader, "IsSSN", false)
                        };

                        lstPlayerInfo.Add(objPlayerInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstPlayerInfo;
        }
        #endregion

        #region Email
        /// <summary>
        /// Deletes the email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long DeleteEmail(PlayerEmail email)
        {
            long emailId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Email_Update");
            db.AddInParameter(dbCommand, "@PlayerEmailID", DbType.Int64, email.ID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, email.Active);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, email.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, email.PropertyID);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, email.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, email.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, email.TransactionDate);
            try
            {
                emailId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return emailId;
        }
        /// <summary>
        /// Updates the email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long UpdateEmail(PlayerEmail email, bool enableContactVerification)
        {
            long emailId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Email_Update");
            db.AddInParameter(dbCommand, "@PlayerEmailID", DbType.Int64, email.ID);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, email.PlayerId);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, email.EmailAddress);
            if (email.EmailTypeID != 0)
                db.AddInParameter(dbCommand, "@EmailTypeID", DbType.String, email.EmailTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            if (email.GlobalPrefrence != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, email.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, email.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, email.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, email.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadEmail", DbType.String, email.BadEmail);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, email.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, email.Preferred);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, email.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, email.PropertyID);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, email.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, email.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, email.TransactionDate);
            db.AddInParameter(dbCommand, "@ContactVerificationStatusID", DbType.Byte, email.ContactVerificationStatusID);
            db.AddInParameter(dbCommand, "@EnableContactVerificationFlag", DbType.Boolean, enableContactVerification);

            if (email.ContactStatusTypeID != 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, email.ContactStatusTypeID);
            try
            {
                emailId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return emailId;
        }

        /// <summary>
        /// Inserts the email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long InsertEmail(PlayerEmail email, bool enableContactVerification)
        {
            long emailId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Email_Insert");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, email.PlayerId);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, email.EmailAddress);
            db.AddInParameter(dbCommand, "@EmailTypeID", DbType.String, email.EmailTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, email.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, email.Active);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, email.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, email.CreatedDate);
            db.AddInParameter(dbCommand, "@BadEmail", DbType.String, email.BadEmail);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, email.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, email.Preferred);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, email.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, email.PropertyID);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, email.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, email.AuthorizerID);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, email.TransactionDate);
            db.AddInParameter(dbCommand, "@ContactVerificationStatusID", DbType.Byte, email.ContactVerificationStatusID);
            db.AddInParameter(dbCommand, "@EnableContactVerificationFlag", DbType.Boolean, enableContactVerification);
            if (email.ContactStatusTypeID != 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, email.ContactStatusTypeID);
            try
            {
                emailId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return emailId;
        }

        /// <summary>
        /// Gets the email.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerEmailId">The player email identifier.</param>
        /// <returns>
        /// List&lt;PlayerEmail&gt;.
        /// </returns>
        public static List<PlayerEmail> GetEmail(long playerId, long? playerEmailId)
        {
            var lstObjPlayerInfo = new List<PlayerEmail>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Email_Get");

            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            if (playerEmailId != null)
                db.AddInParameter(dbCommand, "@PlayerEmailID", DbType.Int64, playerEmailId);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadEmail(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstObjPlayerInfo;
        }
        /// <summary>
        /// Reads the email.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns>
        /// List&lt;PlayerEmail&gt;.
        /// </returns>
        private static List<PlayerEmail> ReadEmail(IDataReader dataReader)
        {
            var lstPlayerEmailInfo = new List<PlayerEmail>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerEmailInfo = new PlayerEmail
                        {
                            ID = DataParser.GetSafeLong(dataReader, "PLayerEmailID", 0),
                            EmailAddress = DataParser.GetSafeString(dataReader, "EmailAddress", string.Empty),
                            EmailTypeID = DataParser.GetSafeLong(dataReader, "EmailTypeID", 0),
                            //EmailTypeDesc = DataParser.GetSafeString(dataReader, "EmailTypeDesc", string.Empty),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            GlobalPrefrence = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            BadEmail = DataParser.GetSafeBool(dataReader, "BadEmail", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0),
                            ContactVerificationStatusID = DataParser.GetSafeByte(dataReader, "ContactVerificationStatusID", 1)
                        };

                        lstPlayerEmailInfo.Add(objPlayerEmailInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstPlayerEmailInfo;
        }
        #endregion

        #region Telephone
        /// <summary>
        /// Deletes the phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long DeletePhone(PlayerPhone phone)
        {
            long phoneId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_Update");
            db.AddInParameter(dbCommand, "@PlayerPhoneID", DbType.String, phone.ID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, phone.Active);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, phone.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, phone.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, phone.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, phone.AuthorizerId);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, phone.TransactionDate);
            try
            {
                phoneId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return phoneId;
        }
        /// <summary>
        /// Updates the phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long UpdatePhone(PlayerPhone phone)
        {
            long phoneId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_Update");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, phone.PlayerId);
            db.AddInParameter(dbCommand, "@PlayerPhoneID", DbType.Int64, phone.ID);
            db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, phone.PhoneNumber);
            db.AddInParameter(dbCommand, "@PhoneAreaCode", DbType.String, phone.PhoneAreaCode);
            if (phone.PhoneTypeID != 0)
                db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phone.PhoneTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, phone.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, phone.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, phone.UpdatedDate);
            if (phone.GlobalPrefrence != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, phone.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@BadPhone", DbType.Boolean, phone.BadPhone);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, phone.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, phone.Preferred);
            if (phone.ContactStatusTypeID != 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, phone.ContactStatusTypeID);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, phone.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, phone.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, phone.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, phone.AuthorizerId);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, phone.TransactionDate);
            try
            {
                phoneId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return phoneId;
        }

        /// <summary>
        /// Inserts the phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long InsertPhone(PlayerPhone phone)
        {
            long phoneId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_Insert");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, phone.PlayerId);
            db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, phone.PhoneNumber);
            db.AddInParameter(dbCommand, "@PhoneAreaCode", DbType.String, phone.PhoneAreaCode);
            db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phone.PhoneTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, phone.Active);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, phone.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, phone.CreatedDate);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, phone.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@BadPhone", DbType.Boolean, phone.BadPhone);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, phone.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, phone.Preferred);
            if (phone.ContactStatusTypeID != 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, phone.ContactStatusTypeID);
            db.AddInParameter(dbCommand, SOURCE, DbType.AnsiString, phone.Source);
            db.AddInParameter(dbCommand, SOURCE_PROPERTYID, DbType.Int64, phone.PropertyId);
            db.AddInParameter(dbCommand, USERID, DbType.AnsiString, phone.UserID);
            db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.AnsiString, phone.AuthorizerId);
            db.AddInParameter(dbCommand, TRANSACTIONDATE, DbType.DateTime, phone.TransactionDate);
            try
            {
                phoneId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return phoneId;
        }

        /// <summary>
        /// Gets the phone.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerPhoneId">The player phone identifier.</param>
        /// <returns>
        /// List&lt;PlayerPhone&gt;.
        /// </returns>
        public static List<PlayerPhone> GetPhone(long playerId, long? playerPhoneId)
        {
            var lstObjPlayerInfo = new List<PlayerPhone>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Phone_Get");

            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            if (playerPhoneId != null)
                db.AddInParameter(dbCommand, "@PlayerPhoneID", DbType.Int64, playerPhoneId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPhone(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstObjPlayerInfo;
        }
        /// <summary>
        /// Reads the phone.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns>
        /// List&lt;PlayerPhone&gt;.
        /// </returns>
        private static List<PlayerPhone> ReadPhone(IDataReader dataReader)
        {
            var lstPlayerAddressInfo = new List<PlayerPhone>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerAddressInfo = new PlayerPhone
                        {
                            PhoneNumber = DataParser.GetSafeString(dataReader, "PhoneNumber1", string.Empty),
                            PhoneTypeID = DataParser.GetSafeLong(dataReader, "PhoneTypeID", 0),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            ID = DataParser.GetSafeLong(dataReader, "PlayerPhoneID", 0),
                            PhoneAreaCode = DataParser.GetSafeString(dataReader, "PhoneAreaCode", string.Empty),
                            PhoneCountry = DataParser.GetSafeString(dataReader, "PhoneCountry", string.Empty),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            GlobalPrefrence = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            PhoneTypeDesc = DataParser.GetSafeString(dataReader, "PhoneTypeDesc", string.Empty),
                            ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0)
                        };
                        lstPlayerAddressInfo.Add(objPlayerAddressInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstPlayerAddressInfo;
        }
        #endregion

        #region SMS
        /// <summary>
        /// Deletes the SMS.
        /// </summary>
        /// <param name="contactSms">The contact SMS.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static long DeleteSms(ContactSMS contactSms)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Sms_Update");
            db.AddInParameter(dbCommand, "@PLayerSmsID", DbType.Int64, contactSms.PlayerSMSID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, contactSms.Status);

            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return saved;
        }
        /// <summary>
        /// Updates the SMS.
        /// </summary>
        /// <param name="contactSms">The contact SMS.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int UpdateSms(ContactSMS contactSms)
        {
            int saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Sms_Update");
            db.AddInParameter(dbCommand, "@PLayerSmsID", DbType.Int64, contactSms.PlayerSMSID);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, contactSms.PlayerID);
            db.AddInParameter(dbCommand, "@SmsNumber", DbType.String, contactSms.Number);
            if (contactSms.SmsTypeID != 0)
                db.AddInParameter(dbCommand, "@SmsTypeID", DbType.Int64, contactSms.SmsTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);

            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, contactSms.Status);
            if (contactSms.GlobalPreferences != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, contactSms.GlobalPreferences);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, contactSms.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, contactSms.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadSMS", DbType.String, contactSms.BadSMS);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, contactSms.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, contactSms.Preferred);
            if (contactSms.ContactStatusTypeID != 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, contactSms.ContactStatusTypeID);

            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt32(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return saved;
        }

        /// <summary>
        /// Inserts the SMS.
        /// </summary>
        /// <param name="contactSms">The contact SMS.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int InsertSms(ContactSMS contactSms)
        {
            int saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Sms_Insert");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, contactSms.PlayerID);
            db.AddInParameter(dbCommand, "@SmsNumber", DbType.String, contactSms.Number);
            db.AddInParameter(dbCommand, "@SmsTypeID", DbType.Int64, contactSms.SmsTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, contactSms.Status);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, contactSms.GlobalPreferences);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, contactSms.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, contactSms.CreatedDate);
            db.AddInParameter(dbCommand, "@BadSMS", DbType.String, contactSms.BadSMS);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, contactSms.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, contactSms.Preferred);
            if (contactSms.ContactStatusTypeID != 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, contactSms.ContactStatusTypeID);

            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt32(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return saved;
        }

        /// <summary>
        /// Gets the SMS.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerSmsid">The player smsid.</param>
        /// <returns>
        /// List&lt;ContactSMS&gt;.
        /// </returns>
        public static List<ContactSMS> GetSms(long playerId, long? playerSmsid)
        {
            var lstObjPlayerInfo = new List<ContactSMS>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_SMS_GetAll");

            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, playerId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            if (playerSmsid != null)
                db.AddInParameter(dbCommand, "@PlayerSmsID", DbType.String, playerSmsid);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadSms(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstObjPlayerInfo;
        }
        /// <summary>
        /// Reads the SMS.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns>
        /// List&lt;ContactSMS&gt;.
        /// </returns>
        private static List<ContactSMS> ReadSms(IDataReader dataReader)
        {
            var lstObjPlayerInfo = new List<ContactSMS>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerSms = new ContactSMS
                        {
                            PlayerSMSID = DataParser.GetSafeLong(dataReader, "PlayerSmsID", 0),
                            Number = DataParser.GetSafeString(dataReader, "SmsNumber", string.Empty),
                            SmsTypeID = DataParser.GetSafeLong(dataReader, "SmsTypeID", 0),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            Status = DataParser.GetSafeBool(dataReader, "Active", false),
                            Type = DataParser.GetSafeString(dataReader, "SmsType", string.Empty),
                            GlobalPreferences = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            BadSMS = DataParser.GetSafeBool(dataReader, "BadSMS", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0)
                        };
                        lstObjPlayerInfo.Add(objPlayerSms);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstObjPlayerInfo;
        }
        #endregion

        #region Social Information
        /// <summary>
        /// Deletes the social.
        /// </summary>
        /// <param name="contactSocial">The contact social.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static long DeleteSocial(ContactSocial contactSocial)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Social_Update");
            db.AddInParameter(dbCommand, "@PlayerSocialID", DbType.Int64, contactSocial.PlayerSocialID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, contactSocial.Status);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return saved;
        }
        /// <summary>
        /// Updates the social.
        /// </summary>
        /// <param name="contactSocial">The contact social.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int UpdateSocial(ContactSocial contactSocial)
        {
            int saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Social_Update");
            db.AddInParameter(dbCommand, "@PlayerSocialID", DbType.Int64, contactSocial.PlayerSocialID);
            if (contactSocial.SocialTypeID != 0)
                db.AddInParameter(dbCommand, "@SocialTypeID", DbType.Int64, contactSocial.SocialTypeID);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, contactSocial.PlayerID);
            db.AddInParameter(dbCommand, "@AccountIdentifier", DbType.String, contactSocial.AccountIdentifier);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, contactSocial.Status);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            if (contactSocial.GlobalPreferences != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, contactSocial.GlobalPreferences);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, contactSocial.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, contactSocial.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadSocial", DbType.String, contactSocial.BadSocial);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, contactSocial.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, contactSocial.Preferred);
            if (contactSocial.ContactStatusTypeID != 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, contactSocial.ContactStatusTypeID);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt32(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return saved;
        }

        /// <summary>
        /// Inserts the social.
        /// </summary>
        /// <param name="contactSocial">The contact social.</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int InsertSocial(ContactSocial contactSocial)
        {
            int saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Social_Insert");
            db.AddInParameter(dbCommand, "@SocialTypeID", DbType.Int64, contactSocial.SocialTypeID);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, contactSocial.PlayerID);
            db.AddInParameter(dbCommand, "@AccountIdentifier", DbType.String, contactSocial.AccountIdentifier);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, contactSocial.Status);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, contactSocial.GlobalPreferences);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, contactSocial.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, contactSocial.CreatedDate);
            db.AddInParameter(dbCommand, "@BadSocial", DbType.String, contactSocial.BadSocial);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, contactSocial.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, contactSocial.Preferred);
            if (contactSocial.ContactStatusTypeID != 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, contactSocial.ContactStatusTypeID);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt32(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return saved;
        }

        /// <summary>
        /// Gets the social.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerSocialId">The player social identifier.</param>
        /// <returns>
        /// List&lt;ContactSocial&gt;.
        /// </returns>
        public static List<ContactSocial> GetSocial(long playerId, long? playerSocialId)
        {
            var lstObjPlayerInfo = new List<ContactSocial>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_SOCIAL_GetAll");

            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, playerId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            if (playerSocialId != null)
                db.AddInParameter(dbCommand, "@PlayerSocialID", DbType.String, playerSocialId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadSocial(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstObjPlayerInfo;
        }
        /// <summary>
        /// Reads the social.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns>
        /// List&lt;ContactSocial&gt;.
        /// </returns>
        private static List<ContactSocial> ReadSocial(IDataReader dataReader)
        {
            var lstObjPlayerInfo = new List<ContactSocial>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerSms = new ContactSocial
                        {
                            PlayerSocialID = DataParser.GetSafeLong(dataReader, "PlayerSocialID", 0),
                            AccountIdentifier = DataParser.GetSafeString(dataReader, "AccountIdentifier", string.Empty),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            SocialTypeID = DataParser.GetSafeLong(dataReader, "SocialTypeID", 0),
                            Status = DataParser.GetSafeBool(dataReader, "Active", false),
                            Type = DataParser.GetSafeString(dataReader, "SocialType", string.Empty),
                            GlobalPreferences = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            BadSocial = DataParser.GetSafeBool(dataReader, "BadSocial", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0)
                        };
                        lstObjPlayerInfo.Add(objPlayerSms);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstObjPlayerInfo;
        }
        #endregion

        #region Player PIN
        /// <summary>
        /// Inses the upd pin.
        /// </summary>
        /// <param name="pinInfo">The pin information.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long InsUpdPin(EnrollPlayerPin pinInfo)
        {
            long playerId = 0;

            return playerId;
        }

        /// <summary>
        /// Gets the encryption key.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string getEncryptionKey()
        {
            string EncryptionKey = string.Empty;
            SideCar.USP_UC_X_Config_GetDataTable dt = null;
            try
            {
                dt = getConfigvalues("PIN_ENCRYPTION_KEY");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        EncryptionKey = Convert.ToString(dt[0].ConfigValue1);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return EncryptionKey;
        }
        /// <summary>
        /// Adds the pin.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="EncryptionKey">The encryption key.</param>
        /// <param name="DefaultProprtyId">The default proprty identifier.</param>
        /// <param name="Pin">The pin.</param>
        /// <param name="UserHostAddress">The user host address.</param>
        /// <param name="LoginName">Name of the login.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public static bool AddPin(long PlayerId, string EncryptionKey, long DefaultProprtyId, string Pin, string UserHostAddress, string LoginName)
        {
            bool result = false;
            try
            {
                var objPin = new ATI.Loyalty.PlayerPin.PlayerPin();
                objPin.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings[Constants.SIDECAR_DATABASE_CONNECTION_KEY].ConnectionString;
                objPin.PlayerID = PlayerId;
                objPin.EncryptionKey = EncryptionKey;
                objPin.PropertyID = DefaultProprtyId;
                objPin.Pin = Pin;
                objPin.TransStation = UserHostAddress;
                objPin.TransEmployee = LoginName;
                objPin.ModifiedBy = LoginName;

                result = objPin.AddPin();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }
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
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetDuplicateAccount(string firstName, string lastName, DateTime? birthDate, string gender, string city, string state, string address, string identificationType, string identificationId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Enroll_GetDuplicate");

            if (!string.IsNullOrEmpty(firstName) && firstName.Trim() != "")
                db.AddInParameter(dbCommand, "@FirstName", DbType.String, firstName);
            if (!string.IsNullOrEmpty(lastName) && lastName.Trim() != "")
                db.AddInParameter(dbCommand, "@LastName", DbType.String, lastName);
            if (birthDate != null)
                db.AddInParameter(dbCommand, "@BirthdDate", DbType.DateTime, birthDate);
            if (!string.IsNullOrEmpty(gender) && gender.Trim() != "")
                db.AddInParameter(dbCommand, "@Gender", DbType.String, gender);
            if (!string.IsNullOrEmpty(city) && city.Trim() != "")
                db.AddInParameter(dbCommand, "@City", DbType.String, city);
            if (!string.IsNullOrEmpty(state) && state.Trim() != "" && state.Trim() != "0")
                db.AddInParameter(dbCommand, "@State", DbType.String, state);
            if (!string.IsNullOrEmpty(address) && address.Trim() != "")
                db.AddInParameter(dbCommand, "@Address", DbType.String, address);
            if (!string.IsNullOrEmpty(identificationType) && identificationType.Trim() != "")
                db.AddInParameter(dbCommand, "@TypeID", DbType.String, identificationType);
            if (!string.IsNullOrEmpty(identificationId) && identificationId.Trim() != "")
                db.AddInParameter(dbCommand, "@IdentificationID", DbType.String, identificationId);

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }
        /// <summary>
        /// Gets the duplicate account detail.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetDuplicateAccountDetail(long playerId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Enroll_GetDuplicateAccountDetail");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }
        /// <summary>
        /// Gets the property play.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetPropertyPlay(long playerId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_PropPlay_GetByPlayerId");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }
        #endregion

        #region Status
        /// <summary>
        /// Gets the contact type status.
        /// </summary>
        /// <returns>
        /// DataSet.
        /// </returns>
        public static DataSet GetContactTypeStatus()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ContactTypeStatus_GetAll");

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }
        #endregion

        #region Get Required field

        /// <summary>
        /// Gets the enrollment required field.
        /// </summary>
        /// <param name="EnrollmentTypeID">The enrollment type identifier.</param>
        /// <returns>
        /// EnrollmentTypeCriteria.
        /// </returns>
        public static EnrollmentTypeCriteria GetEnrollmentRequiredField(long? EnrollmentTypeID)
        {
            EnrollmentTypeCriteria enrollCriteria = new EnrollmentTypeCriteria();
            enrollCriteria.EnrollmentTypeFieldList = new List<EnrollmentTypeField>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EnrollmentTypeCriteria_Get");
            db.AddInParameter(dbCommand, "@EnrollmentTypeID", DbType.Int64, EnrollmentTypeID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            if (enrollCriteria.EnrollmentTypeData == null)
                            {
                                enrollCriteria.EnrollmentTypeData = new EnrollmentType();
                                enrollCriteria.EnrollmentTypeData.EnrollmentTypeID = DataParser.GetSafeLong(dataReader, "TypeID", 0);
                                enrollCriteria.EnrollmentTypeData.EnrollmentName = DataParser.GetSafeString(dataReader, "TypeName", string.Empty);
                            }
                            EnrollmentTypeField enrollmentTypeField = new EnrollmentTypeField();
                            enrollmentTypeField.EnrollmentTypeFieldID = DataParser.GetSafeLong(dataReader, "TypeFieldID", 0);
                            enrollmentTypeField.EnrollmentTypeCriteriaID = DataParser.GetSafeLong(dataReader, "TypeCriteriaID", 0);
                            enrollmentTypeField.Name = DataParser.GetSafeString(dataReader, "TypeFieldName", string.Empty);
                            enrollmentTypeField.FieldName = DataParser.GetSafeString(dataReader, "FieldName", string.Empty);
                            enrollmentTypeField.IsRequired = DataParser.GetSafeBool(dataReader, "IsRequired", false);
                            enrollmentTypeField.IsOptional = DataParser.GetSafeBool(dataReader, "IsOptional", false);
                            enrollmentTypeField.IsNotVisible = DataParser.GetSafeBool(dataReader, "IsNotVisible", false);
                            enrollCriteria.EnrollmentTypeFieldList.Add(enrollmentTypeField);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return enrollCriteria;
        }

        /// <summary>
        /// Gets the other criteria.
        /// </summary>
        /// <returns>
        /// OtherCriteria.
        /// </returns>
        public static OtherCriteria GetOtherCriteria()
        {
            OtherCriteria otherCriteria = new OtherCriteria();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentOtherCriteria_GET");
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        otherCriteria.EnrollmentOtherCriteriaID = DataParser.GetSafeLong(reader,
                            "EnrollmentOtherCriteriaID", 0);
                        otherCriteria.EnableContactPreference = DataParser.GetSafeBool(reader, "EnableContactPreference",
                            false);
                        otherCriteria.PromptDefault = DataParser.GetSafeBool(reader, "PromptDefault", false);
                        otherCriteria.DefaultCount = DataParser.GetSafeInt(reader, "DefaultCount", 0);
                        otherCriteria.PromptUserDefined = DataParser.GetSafeBool(reader, "PromptUserDefined", false);
                        otherCriteria.DisplaySSN = DataParser.GetSafeBool(reader, "DisplaySSN", false);
                        otherCriteria.EnableDuplicateCheck = DataParser.GetSafeBool(reader, "EnableDuplicateCheck",
                            false);
                        otherCriteria.DisablePOBoxFor = DataParser.GetSafeBool(reader, "DisablePOBox", false);
                        otherCriteria.DefaultEnrollmentCountry = DataParser.GetSafeLong(reader,
                            "DefaultEnrollmentCountry", 0);
                        otherCriteria.EnableTempAddress = DataParser.GetSafeBool(reader, "EnableTempAddress", false);
                        otherCriteria.MinEnrollmentAge = DataParser.GetSafeInt(reader, "MinEnrollmentAge", 0);
                        otherCriteria.ExceptionCount = DataParser.GetSafeInt(reader, "ExceptionCount", 0);
                        otherCriteria.POBox = DataParser.GetSafeString(reader, "POBox", string.Empty);
                        otherCriteria.DefaultOptIn = DataParser.GetSafeBool(reader, "DefaultOptIn", false);
                        otherCriteria.MaxActiveCards = DataParser.GetSafeInt(reader, "MaxActiveCards", 0);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return otherCriteria;
        }

        /// <summary>
        /// Gets the enrollment exception.
        /// </summary>
        /// <returns>
        /// List&lt;EnrollmentException&gt;.
        /// </returns>
        public static List<EnrollmentException> GetEnrollmentException()
        {
            List<EnrollmentException> enrollmentExceptionlst = new List<EnrollmentException>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {

                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentException_GET");
                IDataReader dataReader = db.ExecuteReader(dbCommand);
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        EnrollmentException enrollmentException = new EnrollmentException();
                        enrollmentException.PropertyID = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                        enrollmentException.Age = DataParser.GetSafeInt(dataReader, "Age", 0);
                        enrollmentExceptionlst.Add(enrollmentException);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return enrollmentExceptionlst;
        }

        /// <summary>
        /// Gets the identification fields.
        /// </summary>
        /// <param name="IdentificationMasterID">The identification master identifier.</param>
        /// <returns>
        /// List&lt;IdentificationTypeField&gt;.
        /// </returns>
        public static List<IdentificationTypeField> GetIdentificationFields(long IdentificationMasterID)
        {
            List<IdentificationTypeField> lstIdentificationTypeField = new List<IdentificationTypeField>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_IdentificationType_GET");
                db.AddInParameter(dbCommand, "@IdentificationTypeMasterID", DbType.Int64, IdentificationMasterID);
                IDataReader dataReader = db.ExecuteReader(dbCommand);
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        IdentificationTypeField identificationField = new IdentificationTypeField();
                        identificationField.FieldName = DataParser.GetSafeString(dataReader, "FieldName", string.Empty);
                        identificationField.IsRequired = DataParser.GetSafeBool(dataReader, "IsRequired", false);
                        identificationField.IsOptional = DataParser.GetSafeBool(dataReader, "IsOptional", false);
                        identificationField.IsNotVisible = DataParser.GetSafeBool(dataReader, "IsNotVisible", false);
                        lstIdentificationTypeField.Add(identificationField);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstIdentificationTypeField;
        }
        #endregion Get Required field

        #region GetIdentificationDetails and Flags
        /// <summary>
        /// Gets the indentification validation check.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public DataSet GetIndentificationValidationCheck(long playerId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_IDENTIFICATION_CHECKEXPIRE");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Checks the temporary account.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool CheckTempAccount(long PlayerID)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_CheckTempPlayer");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.String, PlayerID);
            try
            {
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
                return result;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Checks the temporary address flag.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool CheckTempAddressFlag(long PlayerID)
        {
            bool result = false;
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Address_TempAddress_Flag");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, PlayerID);
                ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return result;
        }
        #endregion

        #endregion

        /// <summary>
        /// Gets the scan data by key.
        /// </summary>
        /// <param name="ScanDataKey">The scan data key.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public DataSet GetScanDataByKey(string ScanDataKey, long propertyId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_ScanData_Get");
                db.AddInParameter(dbCommand, "@ScanDataKey", DbType.String, ScanDataKey);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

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
        public bool IsTimeFrameOverlap(long playerId, long playerAddrId, DateTime startDate, DateTime endDate)
        {
            bool _return = true;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_TimeFrameOverlap");
            db.AddInParameter(dbCommand, "@PlayerAddrID", DbType.Int64, playerAddrId);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, startDate);
            db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, endDate);
            try
            {
                _return = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return _return;
        }

        #region SideCarAutoUpdater
        /// <summary>
        /// Gets the current version details.
        /// </summary>
        /// <returns>
        /// GetCurrentVersionResponse.
        /// </returns>
        public static GetCurrentVersionResponse GetCurrentVersionDetails()
        {
            GetCurrentVersionResponse response = new GetCurrentVersionResponse();

            var autoUpdateConfig = getConfigvalues("ENABLESIDECARAUTOUPDATE");
            if (autoUpdateConfig != null && autoUpdateConfig.Count > 0)
            {
                response.IsAutoUpdateEnabled = autoUpdateConfig.FirstOrDefault().ConfigValue1.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
            }

            var currentVersionConfig = getConfigvalues("SIDECARVERSIONNUMBER");
            if (currentVersionConfig != null && currentVersionConfig.Count > 0)
            {
                response.SideCarClientVersion = currentVersionConfig.FirstOrDefault().ConfigValue1;
            }

            var downloadUrlConfig = getConfigvalues("SIDECARCLIENTDOWNLOADURL");
            if (downloadUrlConfig != null && downloadUrlConfig.Count > 0)
            {
                response.UpdateDownloadURL = downloadUrlConfig.FirstOrDefault().ConfigValue1;
            }

            return response;
        }

        /// <summary>
        /// Gets the secondary user authorization configuration.
        /// </summary>
        /// <returns></returns>
        public bool GetSecondaryUserAuthorizationConfig()
        {
            bool result = false;
            var SecondaryUserAuthorizationConfig = getConfigvalues(SECONDARYUSERAUTHORIZATION);
            if (SecondaryUserAuthorizationConfig != null && SecondaryUserAuthorizationConfig.Count > 0)
            {
                result = SecondaryUserAuthorizationConfig.FirstOrDefault().ConfigValue1.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
            }
            return result;
        }
        /// <summary>
        /// Sets the client version.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string SetClientVersion(SetClientVersionRequest request)
        {
            string errorMsg = string.Empty;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_SidecarClient_Update");
            db.AddInParameter(dbCommand, "@ClientIPAddress", DbType.String, request.ClientIPAddress);
            db.AddInParameter(dbCommand, "@WorkstationID", DbType.String, request.ClientWorkstationId);
            db.AddInParameter(dbCommand, "@SidecarClientVersion", DbType.String, request.ClientVersion);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, "HALoSideCarService");
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, "HALoSideCarService");

            try
            {
                db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = errorMsg = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return errorMsg;
        }
        #endregion

        #region EventBlocks

        /// <summary>
        /// Gets the event blocks.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="statusList">The status list.</param>
        /// <returns>
        /// List&lt;EventBlocks&gt;.
        /// </returns>
        public static List<EventBlocks> GetEventBlocks(long playerid, string statusList)
        {
            List<EventBlocks> objList = new List<EventBlocks>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_PL_BlockAllocation_Get");
            db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerid);
            db.AddInParameter(dbCommand, "@statusList", DbType.String, statusList);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventBlocks data = new EventBlocks();
                        data.EventID = DataParser.GetSafeLong(reader, EVENT_ID, 0);
                        data.BlockAllocationID = DataParser.GetSafeLong(reader, "BlockAllocationID", 0);
                        data.EventName = DataParser.GetSafeString(reader, "EventName", string.Empty);
                        data.EventBlockName = DataParser.GetSafeString(reader, BLOCKNAME, string.Empty);
                        data.StartDate = DataParser.GetSafeDateTime(reader, "StartDate", DateTime.MinValue);
                        DateTime dt = DataParser.GetSafeDateTime(reader, "StartDate", DateTime.MinValue);
                        data.StartTime = dt.ToString("hh:mm tt");
                        data.Status = DataParser.GetSafeString(reader, ALLOCATIONSTATUS, string.Empty);
                        data.Type = DataParser.GetSafeString(reader, EVENTTYPE, string.Empty);
                        data.BucketViewId = DataParser.GetSafeInt16(reader, "BucketViewID", 0);
                        objList.Add(data);
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objList;
        }
        /// <summary>
        /// Gets the event schedule.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="ADUserGroup">The ad user group.</param>
        /// <returns>
        /// List&lt;EventSchedule&gt;.
        /// </returns>
        public static List<EventSchedule> GetEventSchedule(long playerid, String ADUserGroup)
        {
            List<EventSchedule> objList = new List<EventSchedule>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_PL_Event_GetNotAssignedByPlayer");
            db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerid);
            db.AddInParameter(dbCommand, "@UserGroupList", DbType.String, ADUserGroup);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventSchedule data = new EventSchedule();
                        data.EventScheduleId = DataParser.GetSafeLong(reader, EVENT_ID, 0);
                        data.Name = DataParser.GetSafeString(reader, NAME, string.Empty);
                        data.StartDateTime = DataParser.GetSafeDateTime(reader, STARTDATETIME, DateTime.MinValue);
                        data.EndDateTime = DataParser.GetSafeDateTime(reader, ENDDATETIME, DateTime.MinValue);
                        data.EventType = DataParser.GetSafeString(reader, EVENTTYPE, string.Empty); reader.GetString(reader.GetOrdinal(EVENTTYPE));
                        data.Property = DataParser.GetSafeString(reader, PROPERTY, string.Empty); reader.GetString(reader.GetOrdinal(PROPERTY));
                        data.Code = DataParser.GetSafeString(reader, CODE, string.Empty); reader.GetString(reader.GetOrdinal(CODE));
                        data.Status = DataParser.GetSafeString(reader, EVENTSTATUS, string.Empty); reader.GetString(reader.GetOrdinal(EVENTSTATUS));
                        objList.Add(data);
                    }
                    #endregion
                    reader.NextResult();

                    while (reader.Read())
                    {
                        var data = new EventSheduleBlock();
                        data.EventID = DataParser.GetSafeLong(reader, EVENT_ID, 0);
                        data.EventScheduleBlockID = DataParser.GetSafeLong(reader, EVENTSCHEDULEBLOCKID, 0);
                        data.BlockName = DataParser.GetSafeString(reader, BLOCKNAME, string.Empty);
                        data.BlockCode = DataParser.GetSafeString(reader, BLOCKCODE, string.Empty);
                        data.MaxAllowedPerPlayer = DataParser.GetSafeInt(reader, MAXALLOWEDPERPLAYER, 0);
                        if (objList.Exists(x => x.EventScheduleId == data.EventID))
                        {
                            var SheduleBlock = objList.First(x => x.EventScheduleId == data.EventID);
                            if (SheduleBlock.Transactions == null)
                                SheduleBlock.Transactions = new List<EventSheduleBlock>();
                            SheduleBlock.Transactions.Add(data);
                        }
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objList;
        }
        /// <summary>
        /// Gets the event schedule by event.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="eventid">The eventid.</param>
        /// <param name="BlockAllocationID">The block allocation identifier.</param>
        /// <returns>
        /// List&lt;EventSchedule&gt;.
        /// </returns>
        public static List<EventSchedule> GetEventScheduleByEvent(long playerid, long eventid, long BlockAllocationID)
        {
            List<EventSchedule> objList = new List<EventSchedule>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(EVENT_GETDETAIL);
            db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerid);
            db.AddInParameter(dbCommand, EVENTID, DbType.Int64, eventid);
            db.AddInParameter(dbCommand, BLOCKALLOCATIONID, DbType.Int64, BlockAllocationID);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventSchedule data = new EventSchedule();
                        data.EventScheduleId = DataParser.GetSafeLong(reader, EVENT_ID, 0);
                        data.Name = DataParser.GetSafeString(reader, NAME, string.Empty);
                        data.StartDateTime = DataParser.GetSafeDateTime(reader, STARTDATETIME, DateTime.MinValue);
                        data.EndDateTime = DataParser.GetSafeDateTime(reader, ENDDATETIME, DateTime.MinValue);
                        data.EventType = DataParser.GetSafeString(reader, EVENTTYPE, string.Empty);
                        data.Property = DataParser.GetSafeString(reader, PROPERTY, string.Empty);
                        data.Code = DataParser.GetSafeString(reader, CODE, string.Empty);
                        data.Status = DataParser.GetSafeString(reader, EVENTSTATUS, string.Empty);
                        objList.Add(data);
                    }
                    reader.NextResult();

                    while (reader.Read())
                    {
                        var data = new EventSheduleBlock();
                        data.EventID = DataParser.GetSafeLong(reader, EVENT_ID, 0);
                        data.TransactionId = DataParser.GetSafeLong(reader, "TransactionID", 0);
                        data.BlockName = DataParser.GetSafeString(reader, BLOCKNAME, string.Empty);
                        data.BlockCode = DataParser.GetSafeString(reader, BLOCKCODE, string.Empty);
                        data.MaxAllowedPerPlayer = DataParser.GetSafeInt(reader, MAXALLOWEDPERPLAYER, 0);
                        data.AllocationCount = DataParser.GetSafeInt(reader, ALLOCATIONCOUNT, 0);
                        data.AllocationStatusID = DataParser.GetSafeLong(reader, ALLOCATIONSTATUSID, 0);
                        data.Status = DataParser.GetSafeString(reader, ALLOCATIONSTATUS, string.Empty);
                        data.AllocationStatus = GetBlockAllocationStatus();
                        data.EventScheduleBlockID = DataParser.GetSafeLong(reader, EVENTSCHEDULEBLOCKID, 0);
                        if (objList.Exists(x => x.EventScheduleId == data.EventID))
                        {
                            var SheduleBlock = objList.First(x => x.EventScheduleId == data.EventID);
                            if (SheduleBlock.Transactions == null)
                                SheduleBlock.Transactions = new List<EventSheduleBlock>();
                            SheduleBlock.Transactions.Add(data);
                        }
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objList;
        }
        /// <summary>
        /// Gets the guest list.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="blockAllocationId">The block allocation identifier.</param>
        /// <returns>
        /// List&lt;GuestList&gt;.
        /// </returns>
        public static List<GuestList> GetGuestList(long playerID, long eventId, long blockAllocationId)
        {
            List<GuestList> objList = new List<GuestList>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(BLOCKALLOCATIONGUEST_GET);
            db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, playerID);
            db.AddInParameter(dbCommand, EVENTID, DbType.Int64, eventId);
            db.AddInParameter(dbCommand, BLOCKALLOCATIONID, DbType.Int64, blockAllocationId);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        GuestList data = new GuestList();
                        data.PlayerName = reader.GetString(reader.GetOrdinal(PLAYERNAME));
                        data.UniversalPlayerID = reader.GetString(reader.GetOrdinal(UPLAYERID));
                        objList.Add(data);
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objList;
        }

        /// <summary>
        /// Gets the event shedule block.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <returns>
        /// List&lt;EventSheduleBlock&gt;.
        /// </returns>
        public static List<EventSheduleBlock> GetEventSheduleBlock(long eventId)
        {
            List<EventSheduleBlock> objList = new List<EventSheduleBlock>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_PL_EventSheduleBlock_Get");
            db.AddInParameter(dbCommand, EVENTID, DbType.Int64, eventId);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventSheduleBlock data = new EventSheduleBlock();
                        data.EventScheduleBlockID = reader.GetInt64(reader.GetOrdinal(EVENTSCHEDULEBLOCKID));
                        data.BlockName = reader.GetString(reader.GetOrdinal(BLOCKNAME));
                        data.BlockCode = reader.GetString(reader.GetOrdinal(BLOCKCODE));
                        data.MaxAllowedPerPlayer = reader.IsDBNull(reader.GetOrdinal(MAXALLOWEDPERPLAYER)) ? 0 : Convert.ToInt32(reader.GetValue(reader.GetOrdinal(MAXALLOWEDPERPLAYER)));
                        data.AllocationStatus = GetBlockAllocationStatus();
                        objList.Add(data);
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objList;
        }


        /// <summary>
        /// Gets the block allocation status.
        /// </summary>
        /// <returns>
        /// List&lt;BlockAllocationStatus&gt;.
        /// </returns>
        public static List<BlockAllocationStatus> GetBlockAllocationStatus()
        {
            List<BlockAllocationStatus> objList = new List<BlockAllocationStatus>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.UC_X_AllocationStatus_GetALL");
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        BlockAllocationStatus data = new BlockAllocationStatus();
                        data.AllocationStatusID = reader.GetInt64(reader.GetOrdinal(ALLOCATIONSTATUSID));
                        data.AllocationStatus = reader.GetString(reader.GetOrdinal(ALLOCATIONSTATUS));
                        objList.Add(data);
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objList;
        }

        /// <summary>
        /// Updates the block allocation.
        /// </summary>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <param name="allocationStatusID">The allocation status identifier.</param>
        /// <param name="allocationCount">The allocation count.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public decimal UpdateBlockAllocation(long blockallocationId, long allocationStatusId, int allocationCount, string updatedBy, long? transactionId = null)
        {
            decimal pickedUpAmount = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("EVT.usp_UCPLBlockAllocation_upd");
                    db.AddInParameter(dbCommand, "@TransactionID ", DbType.Int64, transactionId);
                    db.AddInParameter(dbCommand, "@BlockAllocationID", DbType.Int64, blockallocationId);
                    db.AddInParameter(dbCommand, "@AllocationStatusID", DbType.Int64, allocationStatusId);
                    db.AddInParameter(dbCommand, "@AllocationCount", DbType.Int16, allocationCount);
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
                    string amountVal = db.ExecuteScalar(dbCommand).ToString();
                    pickedUpAmount = (allocationStatusId.Equals(2) || !string.IsNullOrEmpty(amountVal)) ? Math.Round(Convert.ToDecimal(amountVal), 3) : 0;
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return pickedUpAmount;
        }

        /// <summary>
        /// Inserts the block allocation.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="EventScheduleBlockID">The event schedule block identifier.</param>
        /// <param name="allocationStatusID">The allocation status identifier.</param>
        /// <param name="allocationCount">The allocation count.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public static long InsertBlockAllocation(long playerid, long EventScheduleBlockID, long allocationStatusID, int allocationCount, string CreatedBy, long defaultPropertyID)
        {
            long id = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.UC_PL_BlockAllocation_Insert");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerid);
            db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, EventScheduleBlockID);
            db.AddInParameter(dbCommand, ALLOCATIONSTATUSID_PARAM, DbType.Int64, allocationStatusID);
            db.AddInParameter(dbCommand, ALLOCATIONCOUNT_PARAM, DbType.Int16, allocationCount);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, CreatedBy);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, defaultPropertyID);
            try
            {
                id = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return id;
        }

        /// <summary>
        /// Inserts the block allocation guest.
        /// </summary>
        /// <param name="playeid">The playeid.</param>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long InsertBlockAllocationGuest(long playeid, long BlockallocationID, string CreatedBy)
        {
            long id = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.UC_PL_BlockAllocationGuest_Insert");
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playeid);
            db.AddInParameter(dbCommand, BLOCKALLOCATIONID, DbType.Int64, BlockallocationID);
            db.AddInParameter(dbCommand, CREATEDBY_PARAM, DbType.String, CreatedBy);
            try
            {
                id = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return id;
        }

        /// <summary>
        /// Gets the event block count.
        /// </summary>
        /// <param name="evenScheduleBlocktId">The even schedule blockt identifier.</param>
        /// <returns>
        /// EventBlockCount.
        /// </returns>
        public static EventBlockCount GetEventBlockCount(long evenScheduleBlocktId)
        {
            EventBlockCount objList = new EventBlockCount();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_EventBlockCount_Get");
            db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, evenScheduleBlocktId);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventBlockCount data = new EventBlockCount();
                        data.BlockAllocated = reader.GetInt32(reader.GetOrdinal("BlockAllocated"));
                        data.EventBlockLimit = reader.GetInt32(reader.GetOrdinal("EventBlockLimit"));
                        objList = data;
                    }
                    #endregion
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objList;
        }
        /// <summary>
        /// Gets the maximum name of the lengthfor player first and last.
        /// </summary>
        /// <returns>
        /// List&lt;System.String&gt;.
        /// </returns>
        public List<string> GetMaxLengthforPlayerFirstAndLastName()
        {
            List<string> result = new List<string>();
            try
            {
                SideCar.USP_UC_X_Config_GetDataTable dt = null;
                dt = getConfigvalues("PLAYERNAMELENGTH");
                if (dt != null)
                {
                    result.Add(dt.Rows[0]["ConfigValue1"].ToString());
                    result.Add(dt.Rows[0]["ConfigValue2"].ToString());
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }
        /// <summary>
        /// Deletes the block allocation guest.
        /// </summary>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long DeleteBlockAllocationGuest(long BlockallocationID)
        {
            long id = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(BLOCKALLOCATIONGUEST_DELETE);
            db.AddInParameter(dbCommand, BLOCKALLOCATIONID, DbType.Int64, BlockallocationID);
            try
            {
                id = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return id;
        }


        public (long, decimal) GetTransactionToVoid(long? GroupTransactionID, long? EBTransactionID)
        {
            long id = 0;
            decimal amount = 0;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_GroupTransactionToVoid_sel);
            db.AddInParameter(dbCommand, EBTransactionIDParam, DbType.Int64, EBTransactionID);
            db.AddInParameter(dbCommand, GroupTransactionIDParan, DbType.Int64, GroupTransactionID);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        id = reader.GetInt64(reader.GetOrdinal("TransactionID"));
                        amount = reader.GetDecimal(reader.GetOrdinal("Amount"));
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return (id, amount);
        }

        #endregion

        /// <summary>
        /// Determines whether [has scheduled tours] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [has scheduled tours] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public static bool HasScheduledTours(long PlayerID)
        {
            bool result = false;
            try
            {
                PennUnivDBDB pudbdb = new PennUnivDBDB();

                result = pudbdb.HasScheduledTours(PlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Gets the scheduled tours by player identifier.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="ActiveStatus">if set to <c>true</c> [active status].</param>
        /// <returns>
        /// List&lt;Tour&gt;.
        /// </returns>
        public List<Tour> GetScheduledToursByPlayerId(long PlayerID, bool? ActiveStatus = null)
        {
            List<Tour> objList = new List<Tour>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetScheduledToursByPlayerId]");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ActiveStatus);
            db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, PlayerID);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {

                        Tour tour = new Tour();
                        tour.AgreementID = DataParser.GetSafeLong(reader, "AgreementID", 0);
                        tour.Status = DataParser.GetSafeString(reader, "Status", String.Empty);
                        tour.ConfirmationNumber = DataParser.GetSafeLong(reader, "ConfirmationNumber", 0);
                        tour.ScheduleName = DataParser.GetSafeString(reader, "ScheduleName", String.Empty);
                        tour.OperatorName = DataParser.GetSafeString(reader, "OperatorName", String.Empty);
                        tour.CarrierName = DataParser.GetSafeString(reader, "CarrierName", String.Empty);
                        tour.TourArrival = GetSafeTimeSpan(reader, "TourArrival", TimeSpan.Zero);
                        tour.TourDepart = GetSafeTimeSpan(reader, "TourDepart", TimeSpan.Zero);
                        tour.StartDate = DataParser.GetSafeDateTime(reader, "ArrivalTime", DateTime.MinValue);
                        tour.EndDate = DataParser.GetSafeDateTime(reader, "DepartTime", DateTime.MaxValue);
                        tour.FirstOfferName = DataParser.GetSafeString(reader, "OfferName", String.Empty);
                        objList.Add(tour);

                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objList;

        }

        /// <summary>
        /// Add function for read timespan value using Idatareader
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="strField">The string field.</param>
        /// <param name="timeSpanDefaultValue">The time span default value.</param>
        /// <returns>
        /// TimeSpan.
        /// </returns>
        public static TimeSpan GetSafeTimeSpan(IDataReader reader, string strField, TimeSpan timeSpanDefaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return timeSpanDefaultValue;

            try
            {
                int iOrdinal = reader.GetOrdinal(strField);
                return (reader.IsDBNull(iOrdinal) ? timeSpanDefaultValue : (TimeSpan)reader[strField]);
            }
            catch (IndexOutOfRangeException)
            {
                return timeSpanDefaultValue;
            }
        }

        /// <summary>
        /// Gets the property dap plan.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public DataSet GetPropertyDapPlan(long PlayerID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_PropertyDap_Get");
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, PlayerID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }
        /// <summary>
        /// Gets the property da pby player identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// List&lt;PropertyDAPPlayerPlans&gt;.
        /// </returns>
        public List<PropertyDAPPlayerPlans> GetPropertyDAPbyPlayerID(long playerId)
        {
            List<PropertyDAPPlayerPlans> objList = new List<PropertyDAPPlayerPlans>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_GetPropertyDap");

            try
            {
                db.AddInParameter(dbCommand, PLAYERID_PARAM, DbType.Int64, playerId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        PropertyDAPPlayerPlans item = new PropertyDAPPlayerPlans();
                        item.PlayerStatusCodeId = DataParser.GetSafeLong(reader, "PlayerStatusCodeId", 0);
                        item.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        item.DAPPlan = DataParser.GetSafeString(reader, "Description", string.Empty);
                        item.EffectiveDate = DataParser.GetSafeDateTime(reader, "EffectiveDate", DateTime.MinValue);
                        item.ExpirationDate = DataParser.GetSafeDateTime(reader, "ExpirationDate", DateTime.MinValue);
                        item.PropertyID = DataParser.GetSafeLong(reader, "PropertyID", 0);
                        objList.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objList;
        }

        /// <summary>
        /// Method to get the User Transaction Log
        /// </summary>
        /// <param name="userID">The user identifier.</param>
        /// <param name="CorpPropCode">The corp property code.</param>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="TranID">The tran identifier.</param>
        /// <returns>
        /// ObservableCollection&lt;PlayerTransactionLogs&gt;.
        /// </returns>
        public ObservableCollection<PlayerTransactionLogs> getUserTransactionLog(string userID = null, string CorpPropCode = null, DateTime? fromDate = null, DateTime? toDate = null, long? TranID = null)
        {
            ObservableCollection<PlayerTransactionLogs> objTransactionLogsUser = new ObservableCollection<PlayerTransactionLogs>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_TransactionLog_GetByUser");
                dbCommand.CommandTimeout = 300;

                if (!string.IsNullOrEmpty(userID)) db.AddInParameter(dbCommand, "@UserID", DbType.String, userID);
                if (!string.IsNullOrEmpty(CorpPropCode)) db.AddInParameter(dbCommand, "@PropertyID", DbType.String, CorpPropCode);
                if (fromDate.HasValue) db.AddInParameter(dbCommand, "@FromDate", DbType.Date, fromDate);
                if (toDate.HasValue) db.AddInParameter(dbCommand, "@ToDate", DbType.Date, toDate);
                db.AddInParameter(dbCommand, "@TranID", DbType.Int64, TranID);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new PlayerTransactionLogs();
                        data.UserTransactionLogId = DataParser.GetSafeLong(reader, "ID", 0);
                        data.TransactionDate = DataParser.GetSafeDateTime(reader, "TransactionDate", DateTime.MinValue);
                        data.PlayerId = DataParser.GetSafeString(reader, "PlayerID", string.Empty);
                        data.Transaction = DataParser.GetSafeString(reader, "Transaction", string.Empty);
                        data.UserId = DataParser.GetSafeString(reader, "UserID", string.Empty);
                        data.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        data.HasChild = DataParser.GetSafeBool(reader, "HasChild", false);
                        if (data.HasChild)
                        {
                            ObservableCollection<PlayerTransactionLogDetails> objUserTransList = new ObservableCollection<PlayerTransactionLogDetails>();
                            objUserTransList.Add(new PlayerTransactionLogDetails());
                            data.Transactions = objUserTransList;
                        }
                        objTransactionLogsUser.Add(data);
                    }
                    reader.NextResult();

                    while (reader.Read())
                    {
                        var data = new PlayerTransactionLogDetails();
                        data.From = DataParser.GetSafeString(reader, "From", string.Empty);
                        data.To = DataParser.GetSafeString(reader, "To", string.Empty);
                        data.ApprovedBy = DataParser.GetSafeString(reader, "ApprovedBy", string.Empty);
                        var logdetails = objTransactionLogsUser.First();
                        if (logdetails.Transactions == null)
                            logdetails.Transactions = new ObservableCollection<PlayerTransactionLogDetails>();

                        logdetails.Transactions.RemoveAt(0);
                        logdetails.Transactions.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objTransactionLogsUser;
        }

        /// <summary>
        /// Method to get the Distinct TransactionLogUserID
        /// </summary>
        /// <returns>
        /// List&lt;PlayerTransactionLogs&gt;.
        /// </returns>
        public List<PlayerTransactionLogs> getTransactionLogUserID()
        {
            List<PlayerTransactionLogs> objTransactionLogsUser = new List<PlayerTransactionLogs>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_X_UserTransactionLog_GetUserID");
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new PlayerTransactionLogs();
                        data.UserId = DataParser.GetSafeString(reader, "UserID", string.Empty);
                        objTransactionLogsUser.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objTransactionLogsUser;
        }

        /// <summary>
        /// Method to get the Player Transaction Log
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="TranID">The tran identifier.</param>
        /// <returns>
        /// ObservableCollection&lt;PlayerTransactionLogs&gt;.
        /// </returns>
        public ObservableCollection<PlayerTransactionLogs> getPlayerTransactionLog(long PlayerID, long? TranID = null)
        {
            ObservableCollection<PlayerTransactionLogs> objTransactionLogsUser = new ObservableCollection<PlayerTransactionLogs>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_TransactionLog_GetByPlayer");
                db.AddInParameter(dbCommand, PLAYERID, DbType.Int64, PlayerID);
                db.AddInParameter(dbCommand, "@TranID", DbType.Int64, TranID);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new PlayerTransactionLogs();
                        data.UserTransactionLogId = DataParser.GetSafeLong(reader, "ID", 0);
                        data.TransactionDate = DataParser.GetSafeDateTime(reader, "TransactionDate", DateTime.MinValue);
                        data.PlayerId = DataParser.GetSafeString(reader, "PlayerID", string.Empty);
                        data.Transaction = DataParser.GetSafeString(reader, "Transaction", string.Empty);
                        data.UserId = DataParser.GetSafeString(reader, "UserID", string.Empty);
                        data.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        data.HasChild = DataParser.GetSafeBool(reader, "HasChild", false);
                        if (data.HasChild)
                        {
                            ObservableCollection<PlayerTransactionLogDetails> objUserTransList = new ObservableCollection<PlayerTransactionLogDetails>();
                            objUserTransList.Add(new PlayerTransactionLogDetails());
                            data.Transactions = objUserTransList;
                        }
                        objTransactionLogsUser.Add(data);
                    }
                    reader.NextResult();

                    while (reader.Read())
                    {
                        var data = new PlayerTransactionLogDetails();
                        data.From = DataParser.GetSafeString(reader, "From", string.Empty);
                        data.To = DataParser.GetSafeString(reader, "To", string.Empty);
                        data.ApprovedBy = DataParser.GetSafeString(reader, "ApprovedBy", string.Empty);
                        var TransactionLogsUser = objTransactionLogsUser.First();
                        if (TransactionLogsUser.Transactions == null)
                            TransactionLogsUser.Transactions = new System.Collections.ObjectModel.ObservableCollection<PlayerTransactionLogDetails>();

                        TransactionLogsUser.Transactions.RemoveAt(0);
                        TransactionLogsUser.Transactions.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return objTransactionLogsUser;
        }
        /// <summary>
        /// Inserts the card track data.
        /// </summary>
        /// <param name="TrackData">The track data.</param>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="strlogin">The strlogin.</param>
        /// <returns></returns>
        public long InsertCardTrackData(string TrackData, long playerID, string strlogin)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            try
            {
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_ExternalID_CardTrackIns");
                db.AddInParameter(dbCommand, "@TrackData", DbType.String, TrackData);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, strlogin);

                long iret = 0;
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
                return 0;
            }
        }

        public static long InsertCustomerBusinessData(string ExternalId, long playerID, string strlogin)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            try
            {
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_ExternalID_EncoreIdIns");
                db.AddInParameter(dbCommand, "@ExternalID", DbType.String, ExternalId);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, strlogin);

                long iret = 0;
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
                return 0;
            }
        }
        /// <summary>
        /// Add or Update User Login to the application
        /// </summary>
        /// <param name="domain">The domain.</param>
        /// <param name="userName">Name of the user.</param>
        public static void AddUpdateUserLogin(string domain, string userName)
        {
            try
            {
                IUserLoginDAL userLoginDAL = new UserLoginDAL("HALo.SideCar.Business.Properties.Settings.HALOCOREDEVConnectionString");
                List<UserLoginDataStore> userLogins = new List<UserLoginDataStore>();
                UserLoginDataStore userLogin = new UserLoginDataStore();
                userLogin.Domain = domain;
                userLogin.UserName = userName;
                userLogins.Add(userLogin);
                userLoginDAL.AddUpdateUserLogin(userLogins);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
        }
        public UserLoginDataStore GetLoginDetails(string domain, string userName)
        {
            UserLoginDataStore objLogin = new UserLoginDataStore();
            try
            {
                IUserLoginDAL userLoginDAL = new UserLoginDAL("HALo.SideCar.Business.Properties.Settings.HALOCOREDEVConnectionString");
                objLogin = userLoginDAL.GetLoginDetails(domain, userName);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objLogin;
        }

        /// <summary>
        /// Gets the universal player by encore identifier.
        /// </summary>
        /// <param name="EncoreID">The encore identifier.</param>
        /// <returns></returns>
        public string GetUniversalPlayerByEncoreID(string EncoreID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            string Result = string.Empty;
            try
            {
                DataSet ds = null;
                dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_ExternalID_GetUniversalPlayerByEncoreID");
                db.AddInParameter(dbCommand, "@ExternalID", DbType.String, EncoreID);
                ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    Result = ds.Tables[0].Rows[0]["UniversalPlayerID"].ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
                return "";
            }

            return Result;
        }

        /// <summary>
        /// Checks the duplicate encore identifier.
        /// </summary>
        /// <param name="EncoreID">The encore identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="CardString">The card string.</param>
        /// <returns></returns>
        public DataSet CheckDuplicateEncoreID(string EncoreID, long PlayerID, string CardString)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            DataSet ds = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_CheckDuplicateEncoreID");

                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
                db.AddInParameter(dbCommand, "@EncoreID", DbType.String, EncoreID);
                db.AddInParameter(dbCommand, "@CardString", DbType.String, CardString);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return ds;
        }
        /// <summary>
        /// Gets the buckets.
        /// </summary>
        /// <returns>
        /// List&lt;BucketDisplayName&gt;.
        /// </returns>
        public List<BucketDisplayName> GetBuckets()
        {
            List<BucketDisplayName> bucketTypes = new List<BucketDisplayName>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_X_RunningBalance_BucketTypeFilter_Get");
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new BucketDisplayName();
                        data.BucketTypeID = Convert.ToInt32(reader["BucketTypeID"]);
                        data.BucketTypeName = Convert.ToString(reader["BucketDisplayName"]);
                        bucketTypes.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return bucketTypes;
        }

        /// <summary>
        /// Determines whether [is player promotion balance freeze] [the specified player identifier].
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player promotion balance freeze] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public bool IsPlayerPromotionBalanceFreeze(long playerId)
        {
            IBalanceDAL balanceDAL = new BalanceDAL(GlobalConstants.PennDB);
            return balanceDAL.IsPlayerPromotionBalanceFreeze(playerId);
        }

        /// <summary>
        /// Gets the frozen bucket balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="bucketType">Type of the bucket.</param>
        /// <returns></returns>
        public List<BucketBalanceDataStore> GetFrozenBucketBalance(long playerID, BucketType bucketType)
        {
            IBalanceDAL balanceDAL = new BalanceDAL(GlobalConstants.PennDB);
            return balanceDAL.GetFrozenBucketBalance(playerID, bucketType);
        }

        #region Private Methods

        /// <summary>
        /// Uns the freeze bucket balance.
        /// </summary>
        /// <param name="frozenBucketBalanceList">The frozen bucket balance list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <exception cref="System.NotImplementedException"></exception>
        public void UnFreezeBucketBalance(List<BucketBalanceDataStore> frozenBucketBalanceList, string updatedBy, long propertyId)
        {
            IBalanceDAL balanceDAL = new BalanceDAL(GlobalConstants.PennDB);
            balanceDAL.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId);
        }

        #endregion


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
        public bool insertPlayerAccessLog(DateTime LogDateTime, string UniversalPlayerID, string UserName, long PropertyID, string AccountStatus, bool FailedAttemptFlag, string Comments)
        {
            int ret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_AUD_PLAYERACCESSLOG);
            using (DbConnection con = db.CreateConnection())
            {
                con.Open();
                DbTransaction transaction = con.BeginTransaction();
                try
                {
                    db.AddInParameter(dbCommand, LOGDATETIME, DbType.DateTime, LogDateTime);
                    db.AddInParameter(dbCommand, UNIVERSALPLAYERID, DbType.String, UniversalPlayerID);
                    db.AddInParameter(dbCommand, USERNAME, DbType.String, UserName);
                    db.AddInParameter(dbCommand, PROPERTYID, DbType.Int64, PropertyID);
                    db.AddInParameter(dbCommand, ACCOUNT_STATUS, DbType.String, AccountStatus);
                    db.AddInParameter(dbCommand, FAILED_ATTEMPT_FLAG, DbType.Boolean, FailedAttemptFlag);
                    db.AddInParameter(dbCommand, COMMENTS, DbType.String, Comments);
                    ret = db.ExecuteNonQuery(dbCommand, transaction);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ErrorLogInfo objErr = new ErrorLogInfo();
                    objErr.Active = true;
                    objErr.LogDate = DateTime.Now;
                    objErr.LogMessage = ex.ToString();
                    objErr.LogType = MethodBase.GetCurrentMethod().Name;
                    objErr.SourceType = LOYALTY_LITE;
                    LogError(objErr);

                }
                transaction = null;
            }
            return (ret > 0);
        }

        /// <summary>
        /// Search for configurations
        /// </summary>
        /// <param name="searchCriteria"></param>
        /// <returns></returns>
        public List<LoyaltyConfiguration> SearchConfiguration(LoyaltyConfiguration searchCriteria)
        {
            List<LoyaltyConfiguration> configs = new List<LoyaltyConfiguration>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Get");

            if (searchCriteria.ID > 0)
            {
                db.AddInParameter(dbCommand, "@ConfigID", DbType.Int64, searchCriteria.ID);
            }
            if (!string.IsNullOrEmpty(searchCriteria.Code))
            {
                db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, searchCriteria.Code);
            }
            if (!string.IsNullOrEmpty(searchCriteria.Description))
            {
                db.AddInParameter(dbCommand, "@ConfigDescription", DbType.String, searchCriteria.Description);
            }
            if (!string.IsNullOrEmpty(searchCriteria.ConfigValue1))
            {
                db.AddInParameter(dbCommand, "@ConfigValue1", DbType.String, searchCriteria.ConfigValue1);
            }
            if (!string.IsNullOrEmpty(searchCriteria.ConfigValue2))
            {
                db.AddInParameter(dbCommand, "@ConfigValue2", DbType.String, searchCriteria.ConfigValue2);
            }
            if (searchCriteria.GroupFalg)
            {
                db.AddInParameter(dbCommand, "GroupFlag", DbType.Boolean, searchCriteria.GroupFalg);
            }
            if (!string.IsNullOrEmpty(searchCriteria.GroupDictionary))
            {
                db.AddInParameter(dbCommand, "@GroupDictionary", DbType.String, searchCriteria.GroupDictionary);
            }
            if (!string.IsNullOrEmpty(searchCriteria.UpdateBy))
            {
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, searchCriteria.UpdateBy);
            }

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        LoyaltyConfiguration config = new LoyaltyConfiguration();
                        config.ID = DataParser.GetSafeLong(reader, "ConfigID", 0);
                        config.Code = DataParser.GetSafeString(reader, "ConfigCode", string.Empty);
                        config.Description = DataParser.GetSafeString(reader, "ConfigDescription", string.Empty);
                        config.ConfigValue1 = DataParser.GetSafeString(reader, "ConfigValue1", string.Empty);
                        config.ConfigValue2 = DataParser.GetSafeString(reader, "ConfigValue2", string.Empty);
                        config.GroupFalg = DataParser.GetSafeBool(reader, "GroupFlag", false);
                        config.GroupDictionary = DataParser.GetSafeString(reader, "GroupDictionary", string.Empty);
                        config.UpdateDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.MinValue);
                        config.UpdateBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty);

                        configs.Add(config);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return configs;
        }

        #region GetSubBucketBalance

        /// <summary>
        /// Gets the player comp base balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public decimal GetPlayerCompBaseBalance(long playerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            decimal result = 0;
            try
            {
                dbCommand = db.GetSqlStringCommand("SELECT dbo.fn_getPlayerCompBaseBalance(" + playerID + ")");
                result = Convert.ToDecimal(db.ExecuteScalar(dbCommand));

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return result;

        }

        /// <summary>
        /// Gets the player comp bonus balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public decimal GetPlayerCompBonusBalance(long playerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            decimal result = 0;
            try
            {
                dbCommand = db.GetSqlStringCommand("SELECT dbo.fn_getPlayerCompBonusBalance(" + playerID + ")");
                result = Convert.ToDecimal(db.ExecuteScalar(dbCommand));

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return result;

        }

        /// <summary>
        /// Gets the player comp promo balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public decimal GetPlayerCompPromoBalance(long playerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            decimal result = 0;
            try
            {
                dbCommand = db.GetSqlStringCommand("SELECT dbo.fn_getPlayerCompPromoBalance(" + playerID + ")");
                result = Convert.ToDecimal(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;

        }

        /// <summary>
        /// Gets the player cash back point base balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public decimal GetPlayerCashBackPointBaseBalance(long playerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            decimal result = 0;
            try
            {
                dbCommand = db.GetSqlStringCommand("SELECT dbo.fn_getPlayerCashBackPointBaseBalance(" + playerID + ")");
                result = Convert.ToDecimal(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return result;

        }

        /// <summary>
        /// Gets the player cash back point bonus balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public decimal GetPlayerCashBackPointBonusBalance(long playerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            decimal result = 0;
            try
            {
                dbCommand = db.GetSqlStringCommand("SELECT dbo.fn_getPlayerCashBackPointBonusBalance(" + playerID + ")");
                result = Convert.ToDecimal(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return result;

        }

        /// <summary>
        /// Gets the player cash back point promo balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public decimal GetPlayerCashBackPointPromoBalance(long playerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            decimal result = 0;
            try
            {
                dbCommand = db.GetSqlStringCommand("SELECT dbo.fn_getPlayerCashBackPointPromoBalance(" + playerID + ")");
                result = Convert.ToDecimal(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;

        }
        #endregion


        /// <summary>
        /// Atis the outbound add dap message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="stopEffectiveDate">The stop effective date.</param>
        /// <param name="stopActive">if set to <c>true</c> [stop active].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        public DataSet ATIOutboundAddDeceasedMessage(long playerID, long propertyID, string StatusCode, DateTime stopEffectiveDate, bool stopActive, string CreatedBy, DateTime CreatedDate)
        {
            return OutboundAddDeceasedMessage(playerID, propertyID, StatusCode, stopEffectiveDate, stopActive, CreatedBy, CreatedDate, PROC_STOPMODIFYATIOUTBOUND);
        }

        /// <summary>
        /// Ballies the outbound add dap message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="stopEffectiveDate">The stop effective date.</param>
        /// <param name="stopActive">if set to <c>true</c> [stop active].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        public DataSet BALLYOutboundAddDeceasedMessage(long playerID, long propertyID, string StatusCode, DateTime stopEffectiveDate, bool stopActive, string CreatedBy, DateTime CreatedDate)
        {
            return OutboundAddDeceasedMessage(playerID, propertyID, StatusCode, stopEffectiveDate, stopActive, CreatedBy, CreatedDate, PROC_STOPMODIFYBALLYOUTBOUND);
        }

        /// <summary>
        /// Outbounds the add dap message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="stopEffectiveDate">The stop effective date.</param>
        /// <param name="stopActive">if set to <c>true</c> [stop active].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <param name="procName">Name of the proc.</param>
        /// <returns></returns>
        private DataSet OutboundAddDeceasedMessage(long playerID, long propertyID, string StatusCode, DateTime stopEffectiveDate, bool stopActive, string CreatedBy, DateTime CreatedDate, string procName)
        {
            DataSet ds = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database database = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = database.GetStoredProcCommand(procName);
            database.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, playerID);
            database.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int64, propertyID);
            database.AddInParameter(dbCommand, PARAM_STATUSCODE, DbType.String, StatusCode);
            database.AddInParameter(dbCommand, PARAM_STOPEFFECTIVE, DbType.DateTime, stopEffectiveDate);
            database.AddInParameter(dbCommand, PARAM_STOPACTIVE, DbType.Boolean, stopActive);
            database.AddInParameter(dbCommand, PARAM_CREATEDDATE, DbType.DateTime, CreatedDate);
            database.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, CreatedBy);
            database.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, CreatedDate);
            database.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, CreatedBy);
            try
            {
                ds = database.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Atis the outbound remove dap message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        public DataSet ATIOutboundRemoveDeceasedMessage(long playerID, long propertyID, string StatusCode, string CreatedBy, DateTime CreatedDate)
        {
            return OutboundRemoveDeceasedMessage(playerID, propertyID, StatusCode, CreatedBy, CreatedDate, PROC_STOPREMOVEATIOUTBOUND);
        }

        /// <summary>
        /// Ballies the outbound remove dap message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        public DataSet BALLYOutboundRemoveDeceasedMessage(long playerID, long propertyID, string StatusCode, string CreatedBy, DateTime CreatedDate)
        {
            return OutboundRemoveDeceasedMessage(playerID, propertyID, StatusCode, CreatedBy, CreatedDate, PROC_STOPREMOVEBALLYOUTBOUND);
        }

        /// <summary>
        /// Outbounds the remove dap message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <param name="procName">Name of the proc.</param>
        /// <returns></returns>
        private DataSet OutboundRemoveDeceasedMessage(long playerID, long propertyID, string StatusCode, string CreatedBy, DateTime CreatedDate, string procName)
        {
            DataSet ds = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database database = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = database.GetStoredProcCommand(procName);
            database.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, playerID);
            database.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int64, propertyID);
            database.AddInParameter(dbCommand, PARAM_STATUSCODE, DbType.String, StatusCode);
            database.AddInParameter(dbCommand, PARAM_CREATEDDATE, DbType.DateTime, CreatedDate);
            database.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, CreatedBy);
            database.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, CreatedDate);
            database.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, CreatedBy);
            try
            {
                ds = database.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the other player properties.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="SysSupportedName">Name of the system supported.</param>
        /// <returns></returns>
        public List<long> GetOtherPlayerProperties(long? PropertyID = null, long? PlayerID = null, string SysSupportedName = null)
        {
            List<long> propertyList = new List<long>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(PROC_GETOTHERPLAYERPROPERTIES);
            db.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, PlayerID);
            db.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int64, PropertyID);
            db.AddInParameter(dbCommand, PARAM_SYSSUPPORTEDNAME, DbType.String, SysSupportedName);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                            propertyList.Add(Convert.ToInt64(dataReader[nameof(PropertyID)]));
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return propertyList;
        }

        public bool IsAccountDigitConversionEnabled()
        {
            bool IsAccountDigitConversion = false;
            SideCar.USP_UC_X_Config_GetDataTable dt = null;
            try
            {
                dt = getConfigvalues("ACCOUNT_DIGIT_CONVERSION");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        if (Convert.ToString(dt[0].ConfigValue1) == "Y")
                            IsAccountDigitConversion = true;
                        else
                            IsAccountDigitConversion = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return IsAccountDigitConversion;
        }

        public static string ConvertFromNineDigitPlayerID(string strUnivPlayerId)
        {
            string universalId = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_ConvertFromNineDigitPlayerID");

            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, strUnivPlayerId);

            try
            {
                universalId = Convert.ToString(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return universalId;
        }

        public static bool CheckIfPropertyHasSypderMode(long propertyId)
        {
            bool isSpyderMode = true;
            DataSet dsEnrollmentConfigDetail = GetPropertyEnrollmentConfigDetail(propertyId);
            if (dsEnrollmentConfigDetail != null && dsEnrollmentConfigDetail.Tables[0].Rows.Count > 0)
            {
                isSpyderMode = Convert.ToBoolean(dsEnrollmentConfigDetail.Tables[0].Rows[0]["EnrollmentMode"]) ? true : false;
            }

            return isSpyderMode;
        }

        public static DataSet GetPropertyEnrollmentConfigDetail(long propertyId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentConfig_GetByPropertyID");
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return ds;
        }

        /// <summary>
        /// Gets the player hotel is checked in.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public bool GetPlayerHotel_IsCheckedIN(long playerID, string groupList)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetSqlStringCommand("SELECT dbo.fn_IsPlayerCheckedIn(" + playerID + "," + "'" + groupList + "'" + ")");
            try
            {
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }

            return result;
        }
        /// <summary>
        /// Determines whether [is player in house] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player in house] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerInHouse(long playerID, long propertyID)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetSqlStringCommand("SELECT dbo.fn_IsPlayerInHouse(" + playerID + "," + propertyID + ")");
            try
            {
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Determines whether passed player contains the passed player flag type or not
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="flagType">The player flag type identifier.</param>
        /// <returns>
        ///   <c>true</c> if player has the passed in player flag type; otherwise, <c>false</c>.
        /// </returns>
        public bool GetPlayer_ValidatePlayerFlagType(long playerID, PlayerFlagType flagType)
        {
            bool result = false;
            try
            {
                if (playerID != 0)
                {
                    var playerFlags = this.GetPlayerExternalFlags(Convert.ToInt64(playerID));
                    result = !playerFlags.IsNullOrEmpty()
                        && playerFlags.Any(x => x.Equals(flagType.GetDescription(), StringComparison.InvariantCultureIgnoreCase));
                }
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Gets the event block details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public List<EventSheduleBlock> GetEventBlockDetails(long playerId)
        {
            List<EventSheduleBlock> eventBlocks = new List<EventSheduleBlock>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("EVT.usp_UC_PL_PlayerEventBlock_Get");
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        EventSheduleBlock data = new EventSheduleBlock
                        {
                            EventScheduleBlockID = DataParser.GetSafeLong(reader, "EventScheduleBlockID", 0),
                            EventScheduleId = DataParser.GetSafeLong(reader, "EventScheduleID", 0),
                            EventID = DataParser.GetSafeLong(reader, "EventId", 0),
                            EventName = DataParser.GetSafeString(reader, "EventName", string.Empty),
                            BucketViewID = (int)DataParser.GetSafeInt16(reader, "BucketViewID", 0),
                            BlockName = DataParser.GetSafeString(reader, "BlockName", string.Empty),
                            ScheduleStartDateTime = DataParser.GetSafeDateTime(reader, "ScheduleStartTime", DateTime.MinValue),
                            ScheduleEndDateTime = DataParser.GetSafeDateTime(reader, "ScheduleEndTime", DateTime.MinValue),
                            ReservationStartDateTime = DataParser.GetSafeDateTime(reader, "ReservationStartDateTime", DateTime.MinValue),
                            ReservationEndDateTime = DataParser.GetSafeDateTime(reader, "ReservationEndDateTime", DateTime.MinValue),
                            Status = DataParser.GetSafeLong(reader, "AllocationStatusID", 0).ToString(),
                            BlockAllocationID = DataParser.GetSafeLong(reader, "BlockAllocationID", 0),
                            AllocationCount = DataParser.GetSafeInt(reader, "AllocationCount", 0),
                            MaxAllowedPerPlayer = DataParser.GetSafeInt(reader, "MaxAllowedPerPlayer", 0)
                        };
                        eventBlocks.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }
            return eventBlocks;
        }
        public List<EventSheduleBlock> GetEventBlockDetail(long eventScheduleBlockId)
        {
            List<EventSheduleBlock> objList = new List<EventSheduleBlock>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.usp_UC_X_EventScheduleBlock_sel");
            db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, eventScheduleBlockId);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventSheduleBlock data = new EventSheduleBlock
                        {
                            Available = DataParser.GetSafeInt(reader, "Available", 0),
                            MaxAllowedPerPlayer = DataParser.GetSafeInt(reader, "MaxAllowedPerPlayer", 0),
                            EventID = DataParser.GetSafeLong(reader, "EventId", 0),
                            EventName = DataParser.GetSafeString(reader, "EventName", string.Empty),
                            BlockName = DataParser.GetSafeString(reader, "BlockName", string.Empty),
                            ReservationStartDateTime = DataParser.GetSafeDateTime(reader, "ReservationStartDateTime", DateTime.MinValue),
                            ReservationEndDateTime = DataParser.GetSafeDateTime(reader, "ReservationEndDateTime", DateTime.MinValue),
                            ScheduleStartDateTime = DataParser.GetSafeDateTime(reader, "ScheduleStartTime", DateTime.MinValue),
                            ScheduleEndDateTime = DataParser.GetSafeDateTime(reader, "ScheduleEndTime", DateTime.MinValue),
                            EventScheduleBlockID = DataParser.GetSafeLong(reader, "EventScheduleBlockID", 0),
                            BlockCode = DataParser.GetSafeString(reader, "BlockCode", string.Empty),
                            BucketViewID = (int)DataParser.GetSafeInt16(reader, "BucketViewID", 0),
                            OfferId = (long)DataParser.GetSafeLong(reader, "OfferId", 0)
                        };

                        objList.Add(data);
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return objList;
        }

        /// <summary>
        /// Gets the earning hotel rating get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public List<EarningHotelRating> GetEarningHotelRatingById(long iRatingId)
        {
            var objList = new List<EarningHotelRating>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand(FLX_UC_PL_RatingHotel_getbyId);
            try
            {
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, iRatingId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        var data = new EarningHotelRating()
                        {

                            PlayerId = DataParser.GetSafeLong(reader, "PlayerId", 0),
                            PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty),
                            RatingType = DataParser.GetSafeString(reader, "RatingType", string.Empty),
                            GameDate = DataParser.GetSafeDateTime(reader, "GameDate", DateTime.MinValue),
                            ReservationID = DataParser.GetSafeString(reader, "ReservationID", string.Empty),
                            EntertainmentAmount = DataParser.GetSafeDecimal(reader, "EntertainmentAmount", 0),
                            TotalAmount = DataParser.GetSafeDecimal(reader, "TotalAmount", 0),
                            BeverageAmount = DataParser.GetSafeDecimal(reader, "BeverageAmount", 0),
                            FoodAmount = DataParser.GetSafeDecimal(reader, "FoodAmount", 0),
                            MiscAmount = DataParser.GetSafeDecimal(reader, "MiscAmount", 0),
                            RetailAmount = DataParser.GetSafeDecimal(reader, "RetailAmount", 0),
                            RoomAmount = DataParser.GetSafeDecimal(reader, "RoomAmount", 0),
                            TransportationAmount = DataParser.GetSafeDecimal(reader, "TransportationAmount", 0),
                            SpaAmount = DataParser.GetSafeDecimal(reader, "SpaAmount", 0)
                        };
                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return objList;
            }
            return objList;
        }



        /// <summary>
        /// Gets the earning parimutuel rating get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public List<EarningParimutuelRating> GetEarningParimutuelRatingById(long iRatingId)
        {
            var objList = new List<EarningParimutuelRating>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand(FLX_UC_PL_RatingOtherGames_getbyId);
            try
            {
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, iRatingId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        var data = new EarningParimutuelRating()
                        {
                            PlayerId = DataParser.GetSafeLong(reader, "PlayerId", 0),
                            PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty),
                            RatingType = DataParser.GetSafeString(reader, "RatingType", string.Empty),
                            ParimutuelActualWin = DataParser.GetSafeDecimal(reader, "ParimutuelActualWin", 0),
                            ParimutuelHandle = DataParser.GetSafeDecimal(reader, "ParimutuelHandle", 0),
                            ParimutuelTheoWin = DataParser.GetSafeDecimal(reader, "ParimutuelTheoWin", 0),
                            ParimutuelGames = DataParser.GetSafeInt(reader, "ParimutuelGames", 0),
                            RFactor = DataParser.GetSafeDecimal(reader, "RFactor", 0)
                        };
                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return objList;
            }
            return objList;
        }

        public static List<EarningRatingOtherDetail> GetEarningOtherRatingById(long iRatingId)
        {
            var objList = new List<EarningRatingOtherDetail>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand(FLX_UC_PL_RatingOtherGames_getbyId);
            try
            {
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, iRatingId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        var data = new EarningRatingOtherDetail()
                        {
                            RatingID = DataParser.GetSafeLong(reader, "RatingID", 0),
                            Handle = DataParser.GetSafeDecimal(reader, "Handle", 0),
                            Winnings = DataParser.GetSafeDecimal(reader, "Winnings", 0),
                            BetCount = DataParser.GetSafeInt(reader, "BetCount", 0),
                            TotalTheoWin = DataParser.GetSafeDecimal(reader, "TotalTheoWin", 0)
                        };
                        objList.Add(data);
                    }

                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return objList;
            }
            return objList;
        }

        /// <summary>
        /// Gets the player pin.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="encryptionKey">The encryption key.</param>
        /// <returns></returns>
        public static ATI.Loyalty.PlayerPin.PlayerPin GetPlayerPin(long playerID, string encryptionKey)
        {
            ATI.Loyalty.PlayerPin.PlayerPin objPin = new ATI.Loyalty.PlayerPin.PlayerPin();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                objPin.ConnectionString = db.ConnectionString;
                objPin.PlayerID = playerID;
                objPin.EncryptionKey = encryptionKey;
                objPin.GetPin();
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                return objPin;
            }
            return objPin;

        }

        /// <summary>
        /// Gets the pin change configuration.
        /// </summary>
        /// <returns></returns>
        public static long getPinChangeConfiguration()
        {
            long pinChangeConfiguration = 0;
            SideCar.USP_UC_X_Config_GetDataTable dt = null;
            try
            {
                dt = getConfigvalues("PINCHANGEVERIFY");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        string pinVerify = Convert.ToString(dt[0].ConfigValue1);
                        if (!string.IsNullOrEmpty(pinVerify))
                        {
                            pinChangeConfiguration = Convert.ToInt32(pinVerify);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return pinChangeConfiguration;
        }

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
        public static DataSet ProcessPINCreateUpdateUniverse(string str_PlayerCode, string str_PropertyIDCode,
           string str_PlayerPIN, string str_CreatedUpdatedBy, long str_sourcePropertyID, string str_userId, string str_authorizerID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_ProcessPINCreateUpdate_Universe");
            if (str_PlayerCode != "")
                db.AddInParameter(dbCommand, "@PlayerCode", DbType.String, str_PlayerCode);
            if (str_PropertyIDCode != "")
                db.AddInParameter(dbCommand, "@PropertyIDCode", DbType.String, str_PropertyIDCode);
            if (str_PlayerPIN != "")
                db.AddInParameter(dbCommand, "@PlayerPIN", DbType.String, str_PlayerPIN);
            db.AddInParameter(dbCommand, "@PINActive", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@TransDateTime", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@GamingDateTime", DbType.DateTime, DateTime.Now);

            if (str_CreatedUpdatedBy != "")
            {
                db.AddInParameter(dbCommand, "@CreatedUpdatedBy", DbType.String, str_CreatedUpdatedBy);
                db.AddInParameter(dbCommand, "@TransEmployee", DbType.String, str_CreatedUpdatedBy);
            }

            db.AddInParameter(dbCommand, "@StartDateTime", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@source", DbType.String, "Oasis Loyalty Lite Application");
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, str_sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, str_userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, str_authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the patron logix mod configuration.
        /// </summary>
        /// <returns></returns>
        public static int getPatrinLogixModConfig()
        {
            int lawsModConfig = 0;
            SideCar.USP_UC_X_Config_GetDataTable dt = null;
            try
            {
                dt = getConfigvalues("LAWS_ENGINE_TOTAL_PLAYERMOD");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        string lawsConfig = Convert.ToString(dt[0].ConfigValue1);
                        if (!string.IsNullOrEmpty(lawsConfig))
                        {
                            lawsModConfig = Convert.ToInt32(lawsConfig);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lawsModConfig;
        }

        public static int getBadPinLimitValidate()
        {
            int badPinValidateLimit = 0;
            SideCar.USP_UC_X_Config_GetDataTable dt = null;
            try
            {
                dt = getConfigvalues("BadPinValidateLimit");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        string badLimit = Convert.ToString(dt[0].ConfigValue1);
                        if (!string.IsNullOrEmpty(badLimit))
                        {
                            badPinValidateLimit = Convert.ToInt32(badLimit);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return badPinValidateLimit;
        }

        /// <summary>
        /// Gets the type.
        /// </summary>
        /// <param name="str_TransactionType">Type of the string transaction.</param>
        /// <returns></returns>
        public static List<ATI.Loyalty.Lite.Entity.TypeInfo> GetType(string str_TransactionType)
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> lstTypeInfo = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_InboundTransactionType_GetAll");
            if (str_TransactionType != "")
                db.AddInParameter(dbCommand, "@TransactionType", DbType.String, str_TransactionType);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstTypeInfo = ReadTransactionTypeInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstTypeInfo;
        }

        /// <summary>
        /// Reads the transaction type information.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private static List<ATI.Loyalty.Lite.Entity.TypeInfo> ReadTransactionTypeInfo(IDataReader dataReader)
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> lstTypeInfo = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        ATI.Loyalty.Lite.Entity.TypeInfo objTypeInfo = new ATI.Loyalty.Lite.Entity.TypeInfo();
                        objTypeInfo.TypeName = DataParser.GetSafeString(dataReader, "TransactionType", string.Empty);
                        objTypeInfo.Value = DataParser.GetSafeInt(dataReader, "Priority", 0);
                        lstTypeInfo.Add(objTypeInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstTypeInfo;
        }

        /// <summary>
        /// Gets the universe property code.
        /// </summary>
        /// <param name="IsUniverse">if set to <c>true</c> [is universe].</param>
        /// <returns></returns>
        public static List<ATI.Loyalty.Lite.Entity.TypeInfo> GetUniversePropCode(bool IsUniverse)
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> lstTypeInfo = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Host_GetAll");
            db.AddInParameter(dbCommand, "@IsUniverse", DbType.Boolean, IsUniverse);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstTypeInfo = ReadUniversePropCode(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstTypeInfo;
        }

        /// <summary>
        /// Reads the universe property code.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private static List<ATI.Loyalty.Lite.Entity.TypeInfo> ReadUniversePropCode(IDataReader dataReader)
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> lstTypeInfo = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        ATI.Loyalty.Lite.Entity.TypeInfo objTypeInfo = new ATI.Loyalty.Lite.Entity.TypeInfo();
                        objTypeInfo.TypeName = DataParser.GetSafeString(dataReader, "HostName", string.Empty);
                        objTypeInfo.ln_Value = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                        lstTypeInfo.Add(objTypeInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstTypeInfo;
        }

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
        public static DataSet TransactionInsert(long ln_MessageID, long ln_PropertyID, long ln_PlayerID,
            int int_PlayerMod, string str_MessageVersion, string str_TransactionType,
            string str_CreatedBy, string str_UniversalPlayerID, string str_PropertyCode, int int_Priority)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_ST_Transaction_Insert");
            if (ln_MessageID != 0)
                db.AddInParameter(dbCommand, "@MessageID", DbType.Int64, ln_MessageID);
            if (ln_PropertyID != 0)
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, ln_PropertyID);
            if (ln_PlayerID != 0)
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, ln_PlayerID);
            db.AddInParameter(dbCommand, "@PlayerMod", DbType.Int32, int_PlayerMod);

            db.AddInParameter(dbCommand, "@TransactionDateTime", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@GameDateTime", DbType.DateTime, DateTime.Now);
            if (str_MessageVersion != "")
                db.AddInParameter(dbCommand, "@MessageVersion", DbType.String, str_MessageVersion);
            if (str_TransactionType != "")
                db.AddInParameter(dbCommand, "@TransactionType", DbType.String, str_TransactionType);
            if (str_CreatedBy != "")
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, str_CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
            if (str_UniversalPlayerID != "")
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
            if (str_PropertyCode != "")
                db.AddInParameter(dbCommand, "@PropertyCode", DbType.String, str_PropertyCode);
            db.AddInParameter(dbCommand, "@Priority", DbType.Int32, int_Priority);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Transactions the control insert.
        /// </summary>
        /// <param name="ln_TransactionID">The ln transaction identifier.</param>
        /// <returns></returns>
        public static DataSet TransactionControlInsert(long ln_TransactionID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_uc_st_transactioncontrol_insert");
            if (ln_TransactionID != 0)
                db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, ln_TransactionID);
            db.AddInParameter(dbCommand, "@RowStatus", DbType.String, "O");
            db.AddInParameter(dbCommand, "@TransactionDateTime", DbType.DateTime, DateTime.Now);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the property by property identifier.
        /// </summary>
        /// <param name="lnPropId">The ln property identifier.</param>
        /// <returns></returns>
        public static DataSet GetPropertyByPropID(long lnPropId)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_GetByKey");
            if (lnPropId != 0)
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, lnPropId);
            }

            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return dsProperty;

        }

        /// <summary>
        /// Enrolls the foreign player.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="pushEnrollmentPropertyID">The push enrollment property identifier.</param>
        /// <param name="userID">The user identifier.</param>
        public static void EnrollForeignPlayer(long playerID, string universalPlayerID, long pushEnrollmentPropertyID, long userID)
        {
            PennUnivDBDB penndb = new PennUnivDBDB();
            try
            {
                if (penndb.usp_UC_PL_PropPlay_GetAll(null, pushEnrollmentPropertyID, playerID).Count > 0)
                    return;
                SyncPlayerAfterEnrollment(playerID, universalPlayerID, pushEnrollmentPropertyID, userID, "");
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

        }

        /// <summary>
        /// Determines whether [is player pin locked] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player pin locked] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsPlayerPinLocked(long playerID)
        {
            DataSet dsPlayerPin = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_PlayerPin_IsLocked");
            if (playerID != 0)
            {
                db.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, playerID);
            }
            try
            {
                dsPlayerPin = db.ExecuteDataSet(dbCommand);
                return (dsPlayerPin.Tables.Count > 0) && (dsPlayerPin.Tables[0].Rows.Count > 0);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return false;
        }

        public static List<Ati.Buckets.Models.BO.BalanceExpiration> IsPlayerBucketBalanceExceptionApplied(long playerID)
        {
            List<Ati.Buckets.Models.BO.BalanceExpiration> lstBucketExceptions = new List<Ati.Buckets.Models.BO.BalanceExpiration>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_BalanceExpirationExceptions_sel");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        Ati.Buckets.Models.BO.BalanceExpiration balanceExpiration = new Ati.Buckets.Models.BO.BalanceExpiration()
                        {
                            PlayerId = ATI.Loyalty.Common.Authentication.DataParser.GetSafeLong(dataReader, "PlayerID", 0),
                            DisplayName = ATI.Loyalty.Common.Authentication.DataParser.GetSafeString(dataReader, "BucketViewDisplayName", string.Empty)
                        };
                        lstBucketExceptions.Add(balanceExpiration);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstBucketExceptions;
        }

        public KioskUrl GetKioskUrl(string userName, string domainName)
        {
            KioskUrl kioskUrl = new KioskUrl();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbcommand = db.GetStoredProcCommand("OLKG.usp_UC_X_LookupURLs_Sel");

            db.AddInParameter(dbcommand, "@UserName", DbType.String, userName);
            db.AddInParameter(dbcommand, "@DomainName", DbType.String, domainName);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbcommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            kioskUrl.Browser = DataParser.GetSafeString(dataReader, "Browser", string.Empty);
                            kioskUrl.EncryptedUrl = DataParser.GetSafeString(dataReader, "EncryptedURL", string.Empty);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}";
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return kioskUrl;
        }

        public void UpdateBadPinCount(long pinID, string universalPlayerID, string updatedBy, int badPinCount, long propertyID, string source, string userID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_BadPinValidate_upd");

            try
            {
                db.AddInParameter(dbCommand, "@PlayerPINID", DbType.Int64, pinID);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerID);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
                db.AddInParameter(dbCommand, "@BadPinCount", DbType.Int32, badPinCount);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                db.AddInParameter(dbCommand, "@Source", DbType.String, source);
                db.AddInParameter(dbCommand, "@UserID", DbType.String, userID);
                db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}";
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
        }

        /// <summary>
        /// Validate player pin repeat process
        /// </summary>
        /// <param name="playerID"></param>
        /// <param name="playerPIN"></param>
        /// <returns></returns>
        public bool ProcessPINRepeatValidate(long playerID, string playerPIN)
        {
            bool isPlayerPinValid = true;
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_PLAYERPINREPEATVALIDATE_SEL);

            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            db.AddInParameter(dbCommand, "@PlayerPIN", DbType.String, playerPIN);
            db.AddOutParameter(dbCommand, "@IsPlayerPinValid", DbType.Boolean, 1);

            try
            {
                db.ExecuteDataSet(dbCommand);
                isPlayerPinValid = Convert.ToBoolean(dbCommand.Parameters["@IsPlayerPinValid"].Value);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}";
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return isPlayerPinValid;
        }

        public List<ATI.Loyalty.Lite.Entity.ExclusionPlan> GetAllConfigurableExclusion(long? exclusionId = null, bool isIncludeRestrictedList = false, bool? active = null, string adGroups = "", long patronId = 0)
        {
            List<ATI.Loyalty.Lite.Entity.ExclusionPlan> lstExclusionPlan = new List<ATI.Loyalty.Lite.Entity.ExclusionPlan>();
            long configurableExclusionId = exclusionId.HasValue ? exclusionId.Value : 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_StatusCode_Get");
            if (exclusionId > 0)
                db.AddInParameter(dbCommand, "@ExclusionId", DbType.Int64, exclusionId);
            if (!string.IsNullOrEmpty(adGroups))
                db.AddInParameter(dbCommand, "@AdGroups", DbType.String, adGroups);
            if (patronId > 0)
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, patronId);
            db.AddInParameter(dbCommand, "@IsIncludeRestrictedList", DbType.Boolean, isIncludeRestrictedList);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
            try
            {
                using (DataSet dsExclusionPlans = db.ExecuteDataSet(dbCommand))
                {
                    if (dsExclusionPlans != null && dsExclusionPlans.Tables != null && dsExclusionPlans.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsExclusionPlans.Tables[0].Rows)
                        {
                            lstExclusionPlan.Add(new ATI.Loyalty.Lite.Entity.ExclusionPlan()
                            {
                                ExclusionPlanId = DBUtil.Parse<long>(row["StatusCodeId"], 0),
                                Property = DBUtil.Parse<string>(row["Property"], string.Empty),
                                ExclusionPlanName = DBUtil.Parse<string>(row["StatusCode"], string.Empty),
                                ExclusionPlanDescription = DBUtil.Parse<string>(row["StatusCodeDesc"], string.Empty),
                                Active = DBUtil.Parse<bool>(row["Active"], false),
                                TimePeriodId = DBUtil.Parse<long>(row["TimePeriodId"], 0),
                                TimePeriod = DBUtil.Parse<string>(row["TimePeriod"], string.Empty),
                                TimeValue = DBUtil.Parse<long>(row["TimeValue"], 0)
                            });
                        }

                        ATI.Loyalty.Lite.Entity.ExclusionPlan plan = lstExclusionPlan.FirstOrDefault(x => x.ExclusionPlanId == configurableExclusionId);

                        if (dsExclusionPlans != null && dsExclusionPlans.Tables != null && dsExclusionPlans.Tables.Count > 1 && plan != null)
                        {
                            plan.Restrictions = new List<Restriction>();
                            foreach (DataRow row in dsExclusionPlans.Tables[1].Rows)
                            {
                                plan.Restrictions.Add(new Restriction()
                                {
                                    Id = DBUtil.Parse<long>(row["RestrictionID"], 0)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstExclusionPlan;
        }

        public long AssignExclusionToPatron(ATI.Loyalty.Lite.Entity.ExclusionPlan exclusionPlan, long patronId, DateTime startDate, DateTime? endDate)
        {
            string output = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_StatusCode_Mrg");

            db.AddInParameter(dbCommand, "PlayerId", DbType.Int64, patronId);
            db.AddInParameter(dbCommand, "StatusCodeId", DbType.Int64, exclusionPlan.ExclusionPlanId);
            db.AddInParameter(dbCommand, "StartDate", DbType.DateTime, startDate);
            db.AddInParameter(dbCommand, "EndDate", DbType.DateTime, endDate);
            db.AddInParameter(dbCommand, "Active", DbType.Boolean, exclusionPlan.Active);
            db.AddInParameter(dbCommand, "CreatedBy", DbType.String, exclusionPlan.CreatedBy);
            db.AddInParameter(dbCommand, "ApprovedBy", DbType.String, exclusionPlan.Authorizer);
            db.AddInParameter(dbCommand, "UpdatedBy", DbType.String, exclusionPlan.UpdatedBy);
            db.AddInParameter(dbCommand, "Source", DbType.String, exclusionPlan.Source);
            db.AddInParameter(dbCommand, "Operation", DbType.String, exclusionPlan.Operation);
            db.AddInParameter(dbCommand, "DefaultPropertyId", DbType.String, exclusionPlan.CreatedPropertyID.Value);
            db.AddInParameter(dbCommand, "IsEdit", DbType.Boolean, exclusionPlan.IsEdit);
            db.AddInParameter(dbCommand, "ExclusionPlanNameIds", DbType.String, exclusionPlan.ExclusionPlanNameIds);
            db.AddInParameter(dbCommand, "Reason", DbType.String, exclusionPlan.Comment);
            db.AddInParameter(dbCommand, "TransactionDTO", DbType.DateTimeOffset, ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyTimeZoneDate(exclusionPlan.CreatedPropertyID.Value, DateTimeOffset.Now));
            if (exclusionPlan.ExclusionPlanNameId != null)
            {
                db.AddInParameter(dbCommand, "PlanNameId", DbType.Int16, exclusionPlan.ExclusionPlanNameId);
            }
            db.AddOutParameter(dbCommand, OUTPUT_PARAM, DbType.Int64, 1);
            try
            {
                db.ExecuteScalar(dbCommand);
                output = db.GetParameterValue(dbCommand, OUTPUT_PARAM).ToString();
                if (Convert.ToInt64(output) > 0 && exclusionPlan.Active == true)
                {
                    InsertOverridingLog(string.Empty, exclusionPlan.ValidateComments, exclusionPlan.CreatedBy, exclusionPlan.CreatedBy, string.Empty, string.Empty, patronId, exclusionPlan.CreatedPropertyID, OverRideType.AddConfigExclusion, GlobalConstants.OasisLoyaltyLiteApp, exclusionPlan.ReasonCodeId, exclusionPlan.PasswordEntered, Convert.ToInt64(output));
                }
                else if (Convert.ToInt64(output) > 0 && exclusionPlan.Active == false)
                {
                    InsertOverridingLog(string.Empty, exclusionPlan.ValidateComments, exclusionPlan.CreatedBy, exclusionPlan.CreatedBy, string.Empty, exclusionPlan.ExclusionPlanId.ToString(), patronId, exclusionPlan.CreatedPropertyID, OverRideType.RemoveConfigExclusion, GlobalConstants.OasisLoyaltyLiteApp, exclusionPlan.ReasonCodeId, exclusionPlan.PasswordEntered, Convert.ToInt64(output));
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return string.IsNullOrEmpty(output) ? -1 : Convert.ToInt64(output);
        }

        public List<ATI.Loyalty.Lite.Entity.ExclusionPlan> GetPatronExclusions(long patronId, DateTime currentDate, string userGroup, bool active = true, bool isIncludeRestrictedList = false)
        {
            List<ATI.Loyalty.Lite.Entity.ExclusionPlan> lstExclusionPlan = new List<ATI.Loyalty.Lite.Entity.ExclusionPlan>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_StatusCode_Get");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, patronId);
            db.AddInParameter(dbCommand, "@CurrentDateTime", DbType.DateTime, currentDate);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
            db.AddInParameter(dbCommand, "@AdGroups", DbType.String, userGroup);
            try
            {
                using (DataSet dsExclusionPlans = db.ExecuteDataSet(dbCommand))
                {
                    if (dsExclusionPlans != null && dsExclusionPlans.Tables != null && dsExclusionPlans.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsExclusionPlans.Tables[0].Rows)
                        {
                            lstExclusionPlan.Add(new ATI.Loyalty.Lite.Entity.ExclusionPlan()
                            {
                                ExclusionPlanId = DBUtil.Parse<long>(row["StatusCodeId"], 0),
                                Property = DBUtil.Parse<string>(row["PropertyName"], string.Empty),
                                ExclusionPlanName = DBUtil.Parse<string>(row["StatusCode"], string.Empty),
                                StartDate = row["StartDate"] == DBNull.Value ? string.Empty : DBUtil.Parse<DateTime>(row["StartDate"]).ToString(GlobalConstants.MM_DD_YYYY_DateFormat),
                                EndDate = row["EndDate"] == DBNull.Value ? "NA" : DBUtil.Parse<DateTime>(row["EndDate"]).ToString(GlobalConstants.MM_DD_YYYY_DateFormat),
                                Active = DBUtil.Parse<bool>(row["Active"], false),
                                IsRemovable = DBUtil.Parse<bool>(row["IsExclusionRemove"], false),
                                Comment = DBUtil.Parse<string>(row["Comments"], string.Empty),
                                ExclusionPlanDescription = DBUtil.Parse<string>(row["StatusCodeDesc"], string.Empty),
                                ExclusionPlanNameId = DBUtil.Parse<short>(row["ExclusionPlanIds"], 0),
                                ExclusionPlanNameString = DBUtil.Parse<string>(row["ExclusionPlanName"], string.Empty),
                                ExcludedPropertyIds = DBUtil.Parse<string>(row["GroupList"], string.Empty),
                                TransactionDTO = DBUtil.Parse<DateTimeOffset>(row["TransactionDTO"]),
                                StatusCode = DBUtil.Parse<string>(row["StatusCode"], string.Empty)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstExclusionPlan;
        }

        public DataSet InsertIntoPlayerArchivingDetailsMassUpload(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);
            DataSet ds = new DataSet();
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_PlayerArchivingDetailsMassUpload_ins"))
                    {
                        database.AddInParameter(dbCommand, "@PlayerArchivalData", SqlDbType.Structured, playerArchivalData);
                        database.AddInParameter(dbCommand, "@OperationType", DbType.String, operationType);
                        database.AddInParameter(dbCommand, "@UserID", DbType.Int32, userId);
                        database.AddInParameter(dbCommand, "@source", DbType.String, source);
                        database.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerId);
                        database.AddInParameter(dbCommand, "@ResultSet", DbType.Int32, 0);
                        ds = database.ExecuteDataSet(dbCommand);
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        public bool UpdatePlayerArchivingDetailsStopStatusCode(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId, DataTable propertiesGamingDates = null)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);
            bool updateStatus = false;
            try
            {
                using (TransactionScope transScope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_PlayerArchivingDetailsStopCodeStatus_upd"))
                    {
                        database.AddInParameter(dbCommand, "@UniversalPlayerIDs", SqlDbType.Structured, playerArchivalData);
                        database.AddInParameter(dbCommand, "@StopCodeStatus", DbType.String, stopCodeStatus);
                        database.AddInParameter(dbCommand, "@FromStopCodeStatus", DbType.String, fromStopCodeStatus);
                        database.AddInParameter(dbCommand, "@IsUniverse", DbType.Int32, isUniverse);
                        database.AddInParameter(dbCommand, "@ArchiveFlag", DbType.Int32, archiveFlag);
                        database.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                        database.AddInParameter(dbCommand, "@source", DbType.String, source);
                        database.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerId);
                        database.AddInParameter(dbCommand, "@UserID", DbType.Int32, userId);
                        database.AddInParameter(dbCommand, "@OperationType", DbType.String, operationType);
                        database.AddInParameter(dbCommand, "@PropertyGamingDate", SqlDbType.Structured, propertiesGamingDates);
                        var result = database.ExecuteNonQuery(dbCommand);
                        updateStatus = result == -1 ? true : false;
                        transScope.Complete();
                        transScope.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
                updateStatus = false;
            }

            return updateStatus;
        }

        /// <summary>Get player's last activity.</summary>        
        /// <param name="playerId">The Player identifier.</param>
        /// <returns></returns>
        public DataTable FetchPlayerArchivalStatus(long playerId)
        {
            var dtArchivePlayer = new DataTable();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_PlayerLastActivity_sel");
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                dtArchivePlayer = db.ExecuteDataSet(dbCommand).Tables[0];
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return dtArchivePlayer;
        }

        /// <summary>Get player's last activity.</summary>        
        /// <param name="playerId">The Player identifier.</param>
        /// <param name="defaultPropertyId">The User Default Property identifier.</param>
        /// <returns></returns>
        public DataTable FetchPlayerArchivalStatusActivity(long playerId, long defaultPropertyId = 0)
        {
            var dtArchivePlayer = new DataTable();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_PlayerLastActivity_sel");
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, defaultPropertyId);
                dtArchivePlayer = db.ExecuteDataSet(dbCommand).Tables[0];
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return dtArchivePlayer;
        }

        /// <summary>Update a player as "Not Archived".</summary>
        /// <param name="PlayerArchive">The Player Archive Data.</param>             
        /// <param name="OperationType">The Operation Type identifier.</param>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="Source">The source identifier.</param>
        /// <param name="AuthorizerID">The authorizer identifier.</param>
        /// <param name="FromStopCodeStatus">The From Stop code status identifier.</param>
        /// <returns></returns>
        public bool UpdateNotArchivePlayer(PlayerUnArchive unArchive)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);
            bool updateNotArchiveStatus = false;
            int result = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_PlayerFlagType_InsUpd"))
                    {
                        database.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, unArchive.PlayerID);
                        database.AddInParameter(dbCommand, "@FlagTypeID", DbType.Int32, unArchive.FlagTypeId);
                        database.AddInParameter(dbCommand, "@Active", DbType.Int32, unArchive.Active);
                        database.AddInParameter(dbCommand, "@CreatedBy", DbType.String, unArchive.CreatedBy);
                        database.AddInParameter(dbCommand, "@source", DbType.String, unArchive.Source);
                        database.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int32, unArchive.SourcePropertyID);
                        database.AddInParameter(dbCommand, "@userId", DbType.String, unArchive.UserId);
                        database.AddInParameter(dbCommand, "@authorizerID", DbType.String, unArchive.AuthorizerID);
                        database.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, unArchive.TransactionDate);
                        result = database.ExecuteNonQuery(dbCommand);
                        updateNotArchiveStatus = result == -1 ? true : false;
                        scope.Complete();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
                updateNotArchiveStatus = false;
            }
            return updateNotArchiveStatus;
        }

        public bool UpdateIdVerificationStatus(bool idVerified, long playerId, long loggedInUser)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);
            bool success = false;
            int result = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_PlayerArchivingRecoverIDVerifiedFlag_Upd"))
                    {
                        database.AddInParameter(dbCommand, "@PlayerID ", DbType.Int64, playerId);
                        database.AddInParameter(dbCommand, "@RecoverIDVerifiedFlagValue", DbType.Boolean, idVerified);
                        database.AddInParameter(dbCommand, "@UserID", DbType.Int64, loggedInUser);
                        result = database.ExecuteNonQuery(dbCommand);
                        success = result == -1 ? true : false;
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo()
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = MethodBase.GetCurrentMethod().Name,
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
                success = false;
            }
            return success;
        }

        public List<BucketViewAdGroup> GetAllBucketViewAdGroup(long? adGroupId)
        {
            List<BucketViewAdGroup> bucketViewAdGroups = new List<BucketViewAdGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_ADGroupBucketViewPermissions_sel");
            db.AddInParameter(dbCommand, "@ADGroupID", DbType.Int64, DBNull.Value);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        int.TryParse(Convert.ToString(reader["BucketViewID"]), out int bucketViewId);
                        bool.TryParse(Convert.ToString(reader["IsActive"]), out bool isActive);
                        BucketViewAdGroup bucketViewAdGroup = new BucketViewAdGroup
                        {
                            AdGroupId = (reader["ADGroupID"] == DBNull.Value) ? null : (long?)long.Parse(Convert.ToString(reader["ADGroupID"])),
                            BucketViewId = bucketViewId,
                            IsActive = isActive
                        };
                        bucketViewAdGroups.Add(bucketViewAdGroup);
                    }
                }

                if (adGroupId.HasValue && bucketViewAdGroups.Any())
                {
                    bucketViewAdGroups = bucketViewAdGroups.Where(x => x.AdGroupId == adGroupId.Value).ToList();
                }

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return bucketViewAdGroups;
        }

        public static int ApplyExceptions(long playerId, long userId, long propertyId, short InterfaceId, List<short> bucketViewIds)
        {
            int returnResult = -1;
            using (TransactionScope scope = new TransactionScope())
            {
                DataTable tvpDatatable = new DataTable();
                tvpDatatable.Columns.Add("BucketViewID", typeof(short));
                if (bucketViewIds != null && bucketViewIds.Count > 0)
                {
                    foreach (var bucket in bucketViewIds)
                    {
                        tvpDatatable.Rows.Add(bucket);
                    }
                }

                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_BalanceExpirationExceptions_mrg");
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.String, propertyId);
                db.AddInParameter(dbCommand, "@UserId", DbType.Int64, userId);
                db.AddInParameter(dbCommand, "@InterfaceID", DbType.Int16, InterfaceId);
                db.AddInParameter(dbCommand, "@ExceptionBucketViews", SqlDbType.Structured, tvpDatatable);
                try
                {
                    db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                    returnResult = 1;
                }
                catch (Exception ex)
                {
                    var objErr = new ErrorLogInfo
                    {
                        Active = true,
                        LogDate = DateTime.Now,
                        LogMessage = ex.ToString(),
                        LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                        SourceType = LOYALTY_LITE
                    };
                    LogError(objErr);
                }
            }
            return returnResult;
        }

        public static int GetInterfaceID(string interfaceName)
        {
            int returnResult = -1;
            try
            {
                List<Ati.Buckets.Models.BO.BucketStore.EBInterfaces> lstInterfaces = new List<Ati.Buckets.Models.BO.BucketStore.EBInterfaces>();
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_Interfaces_sel");
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        Ati.Buckets.Models.BO.BucketStore.EBInterfaces interfaceDetail = new Ati.Buckets.Models.BO.BucketStore.EBInterfaces();

                        interfaceDetail.InterfaceName = Convert.ToString(reader["InterfaceName"]);
                        interfaceDetail.InterfaceID = Convert.ToInt32(reader["InterfaceID"]);
                        lstInterfaces.Add(interfaceDetail);
                    }
                }

                if (lstInterfaces != null && lstInterfaces.Any())
                {
                    returnResult = lstInterfaces.Where(x => x.InterfaceName == interfaceName).FirstOrDefault().InterfaceID;
                }
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = LOYALTY_LITE
                };
                LogError(objErr);
            }
            return returnResult;
        }

        public List<ADGroup> GetPlayerCompLimits(long playerId, List<long> adGroupIDs, int bucketViewId, DateTime gamingDate, long userId)
        {
            List<ADGroup> adgroupDetails = new List<ADGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                string conn = db.ConnectionString;
                using (SqlConnection objSqlCon = new SqlConnection(conn))
                {
                    objSqlCon.Open();
                    SqlCommand sqlComm = new SqlCommand("usp_UCXAdGroupCompLimitsXref_sel", objSqlCon);
                    sqlComm.Parameters.Add(new SqlParameter() { ParameterName = "@PlayerID", Direction = ParameterDirection.Input, DbType = DbType.Int64, Value = playerId });

                    var parameter = new SqlParameter()
                    {
                        ParameterName = "@tADGroupID",
                        Direction = ParameterDirection.Input,
                        SqlDbType = SqlDbType.Structured,
                        Value = GetADGroupTVP(adGroupIDs)
                    };

                    sqlComm.Parameters.Add(parameter);

                    sqlComm.Parameters.Add(new SqlParameter() { ParameterName = "@BucketViewID", Direction = ParameterDirection.Input, DbType = DbType.Int32, Value = bucketViewId });
                    sqlComm.Parameters.Add(new SqlParameter() { ParameterName = "@GamingDate", Direction = ParameterDirection.Input, DbType = DbType.DateTime, Value = gamingDate });
                    sqlComm.Parameters.Add(new SqlParameter() { ParameterName = "@UserID", Direction = ParameterDirection.Input, DbType = DbType.Int64, Value = userId });
                    sqlComm.CommandType = CommandType.StoredProcedure;
                    using (DataSet dataSet = db.ExecuteDataSet(sqlComm))
                    {
                        this.ReadAdGroupsDataSet(adgroupDetails, dataSet);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

            }

            return adgroupDetails;
        }

        private DataTable GetADGroupTVP(List<long> adGroupIDs)
        {
            DataTable tvpDatatable = new DataTable();
            tvpDatatable.Columns.Add("ADGroupID", typeof(short));
            if (adGroupIDs != null && adGroupIDs.Count > 0)
            {
                foreach (var adGroupID in adGroupIDs)
                {
                    tvpDatatable.Rows.Add(adGroupID);
                }
            }


            return tvpDatatable;
        }

        private void ReadAdGroupsDataSet(List<ADGroup> adgroupDetails, DataSet dataSet)
        {
            if (dataSet.HasData())
            {
                for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                {
                    ADGroup adGroupItem = new ADGroup();
                    adGroupItem.AdGroupCompLimitXrefID = DBUtil.Parse<long>(dataSet.Tables[0].Rows[i]["AdGroupCompLimitXrefID"]);
                    adGroupItem.ID = DBUtil.Parse<long>(dataSet.Tables[0].Rows[i]["AdGroupID"]);
                    adGroupItem.CompDollarLimit = DBUtil.Parse<decimal>(dataSet.Tables[0].Rows[i]["LimitsPerTransaction"]);
                    adGroupItem.CompDollarUserLimit = DBUtil.Parse<decimal>(dataSet.Tables[0].Rows[i]["LimitsPerUser"]);
                    adGroupItem.CompDollarGuestLimit = DBUtil.Parse<decimal>(dataSet.Tables[0].Rows[i]["LimitsPerGuest"]);
                    adGroupItem.CompDollarNegativeLimit = DBUtil.Parse<decimal>(dataSet.Tables[0].Rows[i]["MaxNegativeLimits"]);
                    adGroupItem.CompDollarLimitOverride = DBUtil.Parse<bool>(dataSet.Tables[0].Rows[i]["OverrideLimitsPerTransaction"]);
                    adGroupItem.CompDollarUserLimitOverride = DBUtil.Parse<bool>(dataSet.Tables[0].Rows[i]["OverrideLimitsPerUser"]);
                    adGroupItem.CompDollarGuestLimitOverride = DBUtil.Parse<bool>(dataSet.Tables[0].Rows[i]["OverrideLimitsPerGuest"]);
                    adGroupItem.CompDollarNegativeLimitOverride = DBUtil.Parse<bool>(dataSet.Tables[0].Rows[i]["OverrideMaxNegativeLimits"]);
                    adgroupDetails.Add(adGroupItem);
                }
            }
        }

        public List<ActiveDirectoryGroupInfo> GetActiveDirectoryGroups()
        {
            var adGroupList = new List<ActiveDirectoryGroupInfo>();
            DataSet dsADUserGroups = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                string conn = db.ConnectionString;
                using (SqlConnection objSqlCon = new SqlConnection(conn))
                {
                    objSqlCon.Open();
                    SqlCommand sqlComm = new SqlCommand("USP_UC_U_ADGroup_Get", objSqlCon);
                    dsADUserGroups = db.ExecuteDataSet(sqlComm);
                }

                if (dsADUserGroups.HasData(0))
                {
                    foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                    {
                        ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                        groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                        groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                        adGroupList.Add(groupInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return adGroupList;

        }

        public static DataSet GetBucketAwardTransaction(long bucketAwardId)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_BucketAwardTransaction_Get");
                if (bucketAwardId != 0)
                    db.AddInParameter(dbCommand, "BucketAwardID", DbType.Int64, bucketAwardId);
                ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    ds.Tables[0].DefaultView.Sort = "TransactionDateTime asc";
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return ds;

        }

        public static List<CompItemSearch> GetCompItemDetails(string compItemName, string assignedProperties)
        {
            List<CompItemSearch> lstCompItemSearch = new List<CompItemSearch>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                using (var objSqlCon = new SqlConnection(db.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("dbo.usp_CompItem_sel", objSqlCon);
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.Parameters.AddWithValue("@CompName", compItemName);

                    DataTable tvpDatatable = new DataTable();
                    tvpDatatable.Columns.Add("PropertyID", typeof(long));
                    if (!string.IsNullOrEmpty(assignedProperties))
                    {
                        string[] lstProperties = assignedProperties.Split(',');
                        foreach (var property in lstProperties)
                        {
                            tvpDatatable.Rows.Add(property);
                        }
                    }
                    SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@Properties", tvpDatatable);
                    tvpParam.SqlDbType = SqlDbType.Structured;

                    if (objSqlCon.State != ConnectionState.Open)
                        objSqlCon.Open();
                    using (IDataReader dataReader = sqlCommand.ExecuteReader())
                    {
                        while (dataReader.Read())
                        {
                            CompItemSearch compItemSearch = new CompItemSearch();
                            compItemSearch.BucketName = Convert.ToString(dataReader["BucketViewName"]);
                            compItemSearch.BucketViewId = Convert.ToInt32(dataReader["BucketViewID"]);
                            compItemSearch.CompItemId = Convert.ToInt64(dataReader["CompItemID"]);
                            compItemSearch.CompItemName = Convert.ToString(dataReader["CompName"]);
                            compItemSearch.CompType = Convert.ToString(dataReader["OutletType"]);
                            compItemSearch.CompTypeId = Convert.ToInt64(dataReader["OutletTypeId"]);
                            compItemSearch.OutletName = Convert.ToString(dataReader["OutletName"]);
                            compItemSearch.OutletId = Convert.ToInt64(dataReader["OutletID"]);
                            compItemSearch.PropertyId = Convert.ToInt64(dataReader["PropertyID"]);
                            compItemSearch.PropertyName = Convert.ToString(dataReader["PropertyName"]);
                            lstCompItemSearch.Add(compItemSearch);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstCompItemSearch;
        }

        public List<TransactionTypes> GetTransactionInitiators()
        {
            List<TransactionTypes> lstTransactionType = new List<TransactionTypes>();
            IDataReader reader = null;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_TransactionInitiators_sel");
                reader = db.ExecuteReader(dbCommand);
                using (reader)
                {
                    while (reader.Read())
                    {
                        TransactionTypes type = new TransactionTypes();
                        type.TransactionTypeID = Convert.ToInt32(reader["TransactionInitiatorID"]);
                        type.Name = (reader["Name"] == DBNull.Value) ? string.Empty : Convert.ToString(reader["Name"]);
                        type.Description = (reader["Description"] == DBNull.Value) ? string.Empty : Convert.ToString(reader["Description"]);
                        type.IsVisible = (reader["IsVisible"] == DBNull.Value) ? false : Convert.ToBoolean(reader["IsVisible"]);
                        lstTransactionType.Add(type);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return lstTransactionType;
        }

        public List<SharedEntity.Rule> GetRules(bool? activeFlag, bool? editableFlag, bool? viewableFlag, int pageSize, int pageIndex)
        {
            List<SharedEntity.Rule> result = null;

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("flx.usp_UC_RE_SEL_Rules");

                db.AddInParameter(dbCommand, "@ActiveFlag", DbType.Boolean, activeFlag);
                db.AddInParameter(dbCommand, "@EditableFlag", DbType.Boolean, editableFlag);
                db.AddInParameter(dbCommand, "@ViewableFlag", DbType.Boolean, viewableFlag);
                db.AddInParameter(dbCommand, "@PageSize", DbType.Int32, pageSize);
                db.AddInParameter(dbCommand, "@PageIndex", DbType.Int32, pageIndex);

                result = new List<SharedEntity.Rule>();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var rule = new SharedEntity.Rule();
                        rule.RuleID = SafeDataUtil.SafeLong(reader["RuleID"]);
                        rule.RuleName = SafeDataUtil.SafeString(reader["RuleName"]);
                        rule.ActivationDate = SafeDataUtil.SafeDateTime(reader["ActivationDate"]);
                        rule.DeactivationDate = SafeDataUtil.SafeDateTime(reader["DeActivationDate"]);
                        rule.CreatedDate = SafeDataUtil.SafeDateTime(reader["CreatedDate"]);
                        rule.CombinableFlag = SafeDataUtil.SafeBool(reader["CombinableFlag"].ToString());
                        rule.RuleString = SafeDataUtil.SafeString(reader["RuleString"]);

                        result.Add(rule);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;

        }

        public DataSet GetPlayerEarnedTodayBalance(long playerId, long propertyId, DateTime propertyDateTime, int tierBucketId, int promoBucketId, List<int> bucketViewIds, bool hasDapOverridePermission)
        {
            var dtBucketViews = new DataTable();
            dtBucketViews.Columns.Add("BucketViewID", typeof(int));
            if (bucketViewIds != null)
            {
                dtBucketViews.Rows.Clear();
                bucketViewIds.ForEach(bv => { dtBucketViews.Rows.Add(bv); });
            }

            var ds = new DataSet();
            int timeout = 1200; // 20 minutes CommandTimeOut as bulkupload might take time.
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("EB.usp_BucketBalanceEarnedToday_sel");
                dbCommand.CommandTimeout = timeout;
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, "@Date", DbType.Date, propertyDateTime);
                db.AddInParameter(dbCommand, "@ConfigValue", DbType.Boolean, IsTodaysTierPointEnabled());
                db.AddInParameter(dbCommand, "@TierBucketID", DbType.Int32, tierBucketId);
                db.AddInParameter(dbCommand, "@PromoBucketID", DbType.Int32, promoBucketId);
                db.AddInParameter(dbCommand, "@BucketViews", SqlDbType.Structured, dtBucketViews);
                db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, hasDapOverridePermission);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        public List<PlayerBucketBalanceInfo> GetPlayerBucketBalances(long playerId, long propertyId, DateTime propertyDateTime, int tierBucketId, int promoBucketId, List<int> bucketViewIds, bool hasDapOverridePermission)
        {
            var dtBucketViews = new DataTable();
            dtBucketViews.Columns.Add("BucketViewID", typeof(int));
            if (bucketViewIds != null)
            {
                dtBucketViews.Rows.Clear();
                bucketViewIds.ForEach(bv => { dtBucketViews.Rows.Add(bv); });
            }

            List<PlayerBucketBalanceInfo> lstPlayerBucketBalance = new List<PlayerBucketBalanceInfo>();
            int timeout = 1200; // 20 minutes CommandTimeOut as bulkupload might take time.
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EB.usp_PlayerBucketBalanceDashboard_sel");
            dbCommand.CommandTimeout = timeout;
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@PropertyDateTime", DbType.Date, propertyDateTime);
            db.AddInParameter(dbCommand, "@TierBucketID", DbType.Int32, tierBucketId);
            db.AddInParameter(dbCommand, "@PromoBucketID", DbType.Int32, promoBucketId);
            db.AddInParameter(dbCommand, "@BucketViews", SqlDbType.Structured, dtBucketViews);
            db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, hasDapOverridePermission);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstPlayerBucketBalance = ReadPlayerBalance(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstPlayerBucketBalance;

        }

        private bool IsTodaysTierPointEnabled()
        {
            int value = 0;
            SideCar.USP_UC_X_Config_GetDataTable dt = null;
            try
            {
                dt = getConfigvalues("TodaysTierPoint");
                if (dt != null)
                {
                    if (dt.Count > 0)
                    {
                        string badLimit = Convert.ToString(dt[0].ConfigValue2);
                        if (!string.IsNullOrEmpty(badLimit))
                        {
                            value = Convert.ToInt32(badLimit);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);

                //LoggingManager.WriteDebug($"'TodaysTierPoint' value is null so considering it disabled. Error: {ex.ToString()}");
            }
            return (value.Equals(1)) ? true : false;
        }

        private List<PlayerBucketBalanceInfo> ReadPlayerBalance(IDataReader dataReader)
        {
            List<PlayerBucketBalanceInfo> lstPlayerInfo = new List<PlayerBucketBalanceInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        lstPlayerInfo.Add(new PlayerBucketBalanceInfo()
                        {
                            BucketId = DataParser.GetSafeInt16(dataReader, "BucketID", 0),
                            BucketBalance = DataParser.GetSafeDecimal(dataReader, "BucketBalance", 0),
                            BucketAwardBalance = DataParser.GetSafeDecimal(dataReader, "BucketAwardBalance", 0),
                            BucketOfferBalance = DataParser.GetSafeDecimal(dataReader, "BucketOfferBalance", 0),
                            UniversalPromoAwardBalance = DataParser.GetSafeDecimal(dataReader, "UniversalPromoAwardBalance", 0)
                        });

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstPlayerInfo;
        }
        public long GetUserTransactionLogTypeId(string userTransactionLogType)
        {
            long userTransactionLogTypeId = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UserTransactionLogType_sel");
                List<Ati.Buckets.Models.BO.UserTransactionLogType> userLogTransactionTypes = new List<Ati.Buckets.Models.BO.UserTransactionLogType>();
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        Ati.Buckets.Models.BO.UserTransactionLogType userLogTransactionType = new Ati.Buckets.Models.BO.UserTransactionLogType();
                        userLogTransactionType.ID = SafeDataUtil.SafeLong(reader["ID"]);
                        userLogTransactionType.Name = SafeDataUtil.SafeString(reader["Name"]);
                        userLogTransactionTypes.Add(userLogTransactionType);
                    }

                    if (userLogTransactionTypes != null && userLogTransactionTypes.Any())
                    {
                        userTransactionLogTypeId = userLogTransactionTypes.Where(x => x.Name == userTransactionLogType).FirstOrDefault().ID;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return userTransactionLogTypeId;
        }
        public void AddUserPlayerTransactionLog(long userTransactionTypeId, long propertyId, int weekNo, IEnumerable<Ati.Buckets.Models.TVParameters.UserTransactionLogDetail> userTransactionLogDetail, string userId)
        {
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);

                using (var objSqlCon = new SqlConnection(db.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("dbo.usp_UC_X_UserTransactionLog_Insert", objSqlCon);
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@UserTransactionLogDetail", CreateSqlDataRecords(userTransactionLogDetail));
                    tvpParam.SqlDbType = SqlDbType.Structured;

                    sqlCommand.Parameters.AddWithValue("@WeekNo", weekNo);
                    sqlCommand.Parameters.AddWithValue("@PropertyID", propertyId);
                    sqlCommand.Parameters.AddWithValue("@UserID", userId);
                    sqlCommand.Parameters.AddWithValue("@UserTransactionTypeID", userTransactionTypeId);

                    if (objSqlCon.State != ConnectionState.Open)
                        objSqlCon.Open();
                    sqlCommand.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
        }
        /// <summary>
        /// Process tier of player
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="propertyId"></param>
        /// <param name="bucketId"></param>
        /// <param name="isDemoteOnRecalc"></param>
        public void ProcessTierEvaluation(long playerId, long propertyId, int bucketId, bool isDemoteOnRecalc)
        {

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.PennDB);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_TierPromoteDemote_mrg"))
                    {
                        db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                        db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);
                        db.AddInParameter(dbCommand, "@BucketID", DbType.Int32, bucketId);
                        db.AddInParameter(dbCommand, "@DemoteOnRecalFlag", DbType.Boolean, isDemoteOnRecalc);
                        db.AddInParameter(dbCommand, "@source", DbType.String, LOYALTY_LITE);

                        db.ExecuteScalar(dbCommand);
                    }

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }


        }

        /// <summary>
        /// ImageToDatabase
        /// </summary>
        /// <param name="playerID"></param>
        /// <param name="playerImage"></param>
        /// <param name="IDimage"></param>
        /// <returns></returns>
        public int ImageToDatabase(long playerID, byte[] playerImage, byte[] IDimage)
        {

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_UC_X_Patronimages_Insert");
            int result = 0;

            db.AddInParameter(dbCommand, "@Createdby", DbType.String, LOYALTY_LITE);
            db.AddInParameter(dbCommand, "@Updatedby", DbType.String, LOYALTY_LITE);
            db.AddInParameter(dbCommand, "@PlayerId", DbType.String, playerID);

            if (playerImage.Length > 0)
                db.AddInParameter(dbCommand, "@PlayerImage", DbType.Binary, playerImage);

            if (IDimage.Length > 0)
                db.AddInParameter(dbCommand, "@IDImage", DbType.Binary, IDimage);
            dbCommand.CommandTimeout = 120;
            try
            {
                result = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return result;

        }

        private static IEnumerable<SqlDataRecord> CreateSqlDataRecords(IEnumerable<Ati.Buckets.Models.TVParameters.UserTransactionLogDetail> userTransactionLogDetails)
        {
            var sqlMetaData = new[]
           {
                new SqlMetaData("LogDetailID", SqlDbType.BigInt, true,false, System.Data.SqlClient.SortOrder.Unspecified, -1),
                new SqlMetaData("FieldName", SqlDbType.VarChar, SqlMetaData.Max),
                new SqlMetaData("From", SqlDbType.VarChar, SqlMetaData.Max),
                new SqlMetaData("To", SqlDbType.VarChar, SqlMetaData.Max),
                new SqlMetaData("PlayerID", SqlDbType.BigInt),
            };

            foreach (var value in userTransactionLogDetails ?? Enumerable.Empty<Ati.Buckets.Models.TVParameters.UserTransactionLogDetail>())
            {
                var record = new SqlDataRecord(sqlMetaData);
                record.SetInt64(0, value.LogDetailId);
                record.SetString(1, value.FieldName);
                record.SetString(2, value.From);
                record.SetString(3, value.To);
                record.SetInt64(4, value.PlayerId);
                yield return record;
            }
        }

        /// <summary>
        /// Retrieves the list of player flag related properties
        /// </summary>
        /// <param name="playerId">Passed in player ID of which we need to retrive list of related properties</param>
        /// <param name="playerFlagTypeName">Passed in player flag type for which we need the list of properties</param>
        /// <returns>Dataset of properties related to the passed in player and flag type name</returns>
        public DataSet GetAllPlayerRelatedProperties(long playerId, string playerFlagTypeName)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_PlayerFlagProperties_sel");
            var ds = new DataSet();
            db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerId);
            db.AddInParameter(dbCommand, FLAGTYPENAME, DbType.String, playerFlagTypeName);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }


        /// <summary>
        /// Get Player Cards By PlayerId
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public List<UC_PL_Card> GetPlayerCardsByPlayerId(long playerId)
        {
            var lstPlayerCards = new List<UC_PL_Card>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Card_GetByPlayerID");
            var ds = new DataSet();
            db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerId);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.HasData(0))
                {
                    lstPlayerCards = ConversionHelper.ConvertDataTableToList<UC_PL_Card>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstPlayerCards;
        }


        /// <summary>
        /// Get All Player Card Seeds By PlayerId
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public List<PlayerCardSeeds> PlayerCardSeedsGetAll(long playerId)
        {
            var lstPlayerCardSeeds = new List<PlayerCardSeeds>();
            try
            {
                var pudbdb = new PennUnivDBDB();
                lstPlayerCardSeeds = pudbdb.PlayerCardSeedsGetAll(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstPlayerCardSeeds;
        }

        /// <summary>
        /// Gets the id corresponding to the passed in contact status
        /// </summary>
        /// <param name="contactStatus">the contact status</param>
        /// <returns>Returns the id corresponding to the passed in contact status</returns>
        public long GetContactStatusId(ContactStatusTypeEnum contactStatus)
        {
            long result = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_GetContactStatusId");
            db.AddInParameter(dbCommand, "@contactStatus", DbType.String, contactStatus.GetDisplayShortName());
            try
            {
                result = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                return result;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// insert an offer aginst multiple plaers
        /// </summary>
        /// <param name="patronOffer"></param>
        /// <returns></returns>
        public DataSet PlayerOfferBulkUploadInsert(PatronOffer patronOffer)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database database = factory.Create(GlobalConstants.PennDB);
            SqlDatabase db = new SqlDatabase(database.ConnectionString);

            DbCommand dbCommand = null;
            DataSet ds = new DataSet();
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    dbCommand = db.GetStoredProcCommand("OFR.USP_PlayerOfferBulkUpload_Ins");
                    db.AddInParameter(dbCommand, "@OfferMasterId", DbType.Int64, patronOffer.OfferMasterId);
                    db.AddInParameter(dbCommand, "@PlayerIDs", SqlDbType.Structured, patronOffer.PlayerIds);
                    db.AddInParameter(dbCommand, "@PlayerMod", DbType.Int32, patronOffer.PlayerMode);
                    db.AddInParameter(dbCommand, "@OutletID", DbType.Int64, patronOffer.OutletId);
                    db.AddInParameter(dbCommand, "@GamingDate", DbType.Date, patronOffer.GamingDate);
                    db.AddInParameter(dbCommand, "@TransactionDate", DbType.DateTime, patronOffer.TransactionDate);
                    db.AddInParameter(dbCommand, "@Quantity", DbType.Int64, patronOffer.Quantity);
                    db.AddInParameter(dbCommand, "@GrossAmount", DbType.Decimal, patronOffer.Amount);
                    db.AddInParameter(dbCommand, "@Memo", DbType.AnsiString, patronOffer.Memo);
                    db.AddInParameter(dbCommand, "@Status", DbType.Int64, patronOffer.Status);
                    db.AddInParameter(dbCommand, "@UserID", DbType.AnsiString, patronOffer.UserId);
                    db.AddInParameter(dbCommand, "@Source", DbType.String, StaticGlobalInfo.StaticGlobalValues._source);
                    db.AddInParameter(dbCommand, "@AssignmentSource", DbType.String, patronOffer.AssignmentSource);
                    db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, patronOffer.SourcePropertyId);
                    db.AddInParameter(dbCommand, "@AuthorizerID", DbType.String, patronOffer.AuthorizerId);
                    db.AddInParameter(dbCommand, "@NewValue", DbType.String, "");
                    db.AddInParameter(dbCommand, "@OriginalValue", DbType.String, "");
                    db.AddInParameter(dbCommand, "@IPAddress", DbType.String, patronOffer.IPAddress);
                    db.AddInParameter(dbCommand, "@Comments", DbType.String, patronOffer.Comments);
                    db.AddInParameter(dbCommand, "@OverrideTypeId", DbType.Int64, Convert.ToInt64(patronOffer.OverrideTypeId));
                    if (patronOffer.ReasonId != null && patronOffer.ReasonId != 0) db.AddInParameter(dbCommand, "@ReasonID", DbType.Int64, patronOffer.ReasonId);
                    db.AddInParameter(dbCommand, "@PasswordUsed", DbType.Boolean, patronOffer.PasswordUsed);
                    db.AddInParameter(dbCommand, "@SupervisorLogin", DbType.String, "");

                    ds = db.ExecuteDataSet(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        public DataSet PlayerOfferBulkUpdate(long? offerMasterId, DataTable playerIds, string updatedBy, long? sourcePropertyID, string authorizerID, string assignmentSource, string ipAddress, string comment, long? reasonId, long overrideTypeId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database database = factory.Create(GlobalConstants.PennDB);
            SqlDatabase db = new SqlDatabase(database.ConnectionString);

            DbCommand dbCommand = null;
            DataSet ds = new DataSet();
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    dbCommand = db.GetStoredProcCommand("OFR.USP_PlayerOfferBulk_upd");

                    db.AddInParameter(dbCommand, "@PlayerIDs", SqlDbType.Structured, playerIds);
                    db.AddInParameter(dbCommand, "@OfferMasterID", DbType.Int64, offerMasterId);
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
                    db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalInfo.StaticGlobalValues._source);
                    db.AddInParameter(dbCommand, "@sourcePropertyId", DbType.Int64, sourcePropertyID);
                    db.AddInParameter(dbCommand, "@userID", DbType.String, updatedBy);
                    db.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerID);
                    db.AddInParameter(dbCommand, "@assignmentSource", DbType.String, assignmentSource);

                    db.AddInParameter(dbCommand, "@NewValue", DbType.String, "");
                    db.AddInParameter(dbCommand, "@OriginalValue", DbType.String, "");
                    db.AddInParameter(dbCommand, "@IPAddress", DbType.String, ipAddress);
                    db.AddInParameter(dbCommand, "@Comments", DbType.String, comment);
                    db.AddInParameter(dbCommand, "@OverrideTypeId", DbType.Int64, Convert.ToInt64(overrideTypeId));
                    if (reasonId != null && reasonId != 0) db.AddInParameter(dbCommand, "@ReasonID", DbType.Int64, reasonId);
                    db.AddInParameter(dbCommand, "@PasswordUsed", DbType.Boolean, true);
                    db.AddInParameter(dbCommand, "@SupervisorLogin", DbType.String, "");

                    ds = db.ExecuteDataSet(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return ds;
        }

        public static List<ContactVerificationStatus> GetContactVerificationStatus()
        {
            List<ContactVerificationStatus> lstObjContactVerificationStatus = new List<ContactVerificationStatus>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("dbo.usp_ContactVerificationStatus_sel");
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var objContactVerificationStatus = new ContactVerificationStatus
                        {
                            ContactVerificationStatusID = DataParser.GetSafeByte(reader, "ContactVerificationStatusID", 1),
                            ContactVerificationStatusName = DataParser.GetSafeString(reader, "ContactVerificationStatusName", string.Empty),
                            ContactVerificationStatusDescription = DataParser.GetSafeString(reader, "ContactVerificationStatusDescription", string.Empty)
                        };
                        lstObjContactVerificationStatus.Add(objContactVerificationStatus);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return lstObjContactVerificationStatus;
        }

        public List<BucketBalanceExpiration> GetBucketBalanceExpirationByPlayerId(long playerid)
        {
            List<BucketBalanceExpiration> propList = new List<BucketBalanceExpiration>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("EB.usp_BucketBalanceExpiry_sel");
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerid);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        BucketBalanceExpiration objpr = new BucketBalanceExpiration();                                                                    

                        objpr.ExpirationDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(DBUtil.Parse<DateTimeOffset>(reader["ExpirationDateTime"], DateTimeOffset.MinValue).UtcDateTime), TimeZoneInfo.Local);                         
                        objpr.BucketViewDisplayName = DBUtil.Parse<string>(reader["BucketViewName"], string.Empty);
                        objpr.ExpiredAmount = DBUtil.Parse<decimal>(reader["ExpiredAmount"], 0).ToString();
                        propList.Add(objpr);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }
            return propList;
        }


    }
}