using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Cache.Limits;
using Ati.Buckets.Models.BO.CardPrint;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Dcomp;
using Ati.Buckets.Models.BO.Earnings;
using Ati.Buckets.Models.BO.Outlet;
using Ati.Buckets.Models.BO.Point;
using Ati.Buckets.Models.BO.Transactions;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.Messages.Request.Transactions;
using Ati.Buckets.Models.SearchOptions;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Data.Helper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.BusinessObjects.Exclusion;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.Lite.Business.Enums;
using ATI.Loyalty.Lite.Client.AppCode;
using ATI.Loyalty.Lite.Client.Common;
using ATI.Loyalty.Lite.Client.Connection;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity.ServiceInterface;
using ATI.Loyalty.Lite.ScreenScraper;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using CommonAuthentication = ATI.Loyalty.Common.Authentication;
using BO = Ati.Buckets.Models.BO;
using EbBucketStore = Ati.Buckets.Models.BO.BucketStore;
using EbBucketView = Ati.Buckets.Models.BO.BucketView;
using Model = ATI.Loyalty.Common.Shared.WPFCommonSupport.Models;
using PropertyInfo = ATI.Loyalty.Lite.Entity.PropertyInfo;
using SharedEntity = ATI.Loyalty.Common.Shared.Entity;
using ATI.EAPI.Entities.Verification;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.BO.Filter.Group;
using GroupsAndRewards = ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.Models.BO.Balance;
using System.ServiceModel.Channels;

namespace ATI.Loyalty.Lite.Client.Manager
{
    public class ClientManager : IClientManager
    {
        #region Constants
        public static bool IsPendingEarningActivated { get; set; }
        public static List<CompItemSearch> CompItemSearchList { get; set; }
        public static CompItemSearch SelectedCompItemSearch { get; set; } = null;
        private const string COLON_SEPERATOR = " : ";
        /// <summary>
        /// The transaction
        /// </summary>
        private const string TRANSACTION = "Transactions";
        /// <summary>
        /// The point transaction tab name
        /// </summary>
        private const string POINT_TRANSACTION_TAB_NAME = "Points Transaction";
        public static bool IsDupeCheckDone { get; set; } = false;
        public static PlayerInfo LatestDuplicatePlayerInfo { get; set; } = new PlayerInfo();
        /// <summary>
        /// The cashback points
        /// </summary>
        private const string CASHBACK_POINTS = "CASHBACK POINTS";
        /// <summary>
        /// The error get promo default expiration date
        /// </summary>
        private const string ERROR_GET_PROMO_DEFAULT_EXPIRATION_DATE = "Error in Client Manager GetPromoDefaultExpirationDate:: ";
        /// <summary>
        /// The adjust bucket balance execute successfull
        /// </summary>
        private const string ADJUST_BUCKET_BALANCE_EXEC_SUCCESSFULL = "Client Manager {0} execution successful.";
        /// <summary>
        /// The error get bucket balance
        /// </summary>
        private const string ERROR_GET_BUCKET_BALANCE = "Error in Client Manager GetBucketBalance:: ";
        /// <summary>
        /// The Loyalty Lite
        /// </summary>
        private const string ATI_Loyalty_Lite = "Loyalty Lite";
        /// <summary>
        /// The confirmation
        /// </summary>
        private const string CONFIRMATION = "Confirmation";
        /// <summary>
        /// The validate user for issue successful
        /// </summary>
        private const string VALIDATE_USER_FOR_ISSUE_SUCCESSFUL = "Client Manager ValidateUserForIssueComp execution successful.";
        /// <summary>
        /// The validate user for issue failed
        /// </summary>
        private const string VALIDATE_USER_FOR_ISSUE_FAILED = "Error in Client Manager ValidateUserForIssueComp:: ";

        private const string GET_PLAYER_COMP_LIMITS_SUCCESS = "Client Manager GetPlayerCompLimits execution successful.";

        private const string GET_PLAYER_COMP_LIMITS_FAILURE = "Error in Client Manager GetPlayerCompLimits. ";

        /// <summary>
        /// The client manager error
        /// </summary>
        private const string CLIENT_MANAGER_ERROR = "Error in Client Manager RedeemComp :: ";
        /// <summary>
        /// The error redeemoffer
        /// </summary>
        private const string ERROR_REDEEMOFFER = "Error in Client Manager RedeemOffer :: ";
        /// <summary>
        /// The usp uc l overridelog loginresult successful
        /// </summary>
        private const string USP_UC_L_OVERRIDELOG_LOGINRESULT_SUCCESSFUL = "Client Manager USP_UC_L_OverrideLog_LoginResult execution successful.";
        /// <summary>
        /// The usp uc l overridelog loginresult failed
        /// </summary>
        private const string USP_UC_L_OVERRIDELOG_LOGINRESULT_FAILED = "Error in Client Manager USP_UC_L_OverrideLog_LoginResult:: ";
        /// <summary>
        /// The getbucketawardbalance successfull
        /// </summary>
        private const string GETBUCKETAWARDBALANCE_SUCCESSFULL = "Client Manager GetBucketAwardBalance execution successful.";
        /// <summary>
        /// The getbucketawardbalance failed
        /// </summary>
        private const string GETBUCKETAWARDBALANCE_FAILED = "Error in Client Manager GetBucketAwardBalance :: ";

        /// <summary>
        /// The dap override
        /// </summary>
        internal const string DAP_OVERRIDE = "SC_DAPOVERRIDE";
        /// <summary>
        /// Not Applicable
        /// </summary>
        private const string NOT_APPLICABLE = "N/A";
        private const string PLAYERIDENTIFICATIONNUMBER = "IDNumber";
        private const string Primary = "Primary";

        private const string YES = "Y";
        #endregion

        private static List<EbBucketStore.Currencies> _currencyCollection;
        private static List<EbBucketStore.BucketInfo> _bucketInfoCollection;
        private static List<EbBucketView.BucketViewInfo> _bucketViewInfoCollection;
        private static List<EbBucketView.BucketViewInfo> _defaultAndConsolidatedBucketViewInfoCollection;
        private static List<EbBucketView.BucketViewInfo> _allBucketViews;
        private static List<EbBucketView.BucketViewInfo> _dCompBucketViews;
        private static List<BO.Transactions.PlayerFrozenBucket> _frozenBuckets;
        private static List<BO.Transactions.GroupFrozenBucket> _frozenGroups;
        private static List<GroupType> _groupTypes;

        public static void ResetCache()
        {
            _currencyCollection = null;
            _bucketInfoCollection = null;
            _bucketViewInfoCollection = null;
            _defaultAndConsolidatedBucketViewInfoCollection = null;
            _allBucketViews = null;
            _dCompBucketViews = null;
            _compItems = null;
            _compLimits = null;
            _outlets = null;
            _frozenBuckets = null;
            _frozenGroups = null;
            _groupTypes = null;
        }

        /// <summary>
        /// Set _frozenBuckets to null value.
        /// </summary>
        public static void ResetFrozenBuckets()
        {
            _frozenBuckets = null;
        }

        /// <summary>
        /// Set _frozenGroups to null value.
        /// </summary>
        public static void ResetFrozenGroups()
        {
            _frozenGroups = null;
        }

        private static List<UC_X_Config> _allConfigs;
        private static int _interfaceID = -1;
        /// <summary>
        /// Gets or sets the object player search.
        /// </summary>
        /// <value>
        /// The object player search.
        /// </value>
        public static PlayerSearch objPlayerSearch { get; set; } = new PlayerSearch();
        /// <summary>
        /// Gets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public static string Source
        {
            get { return ATI_Loyalty_Lite; }
        }

        public static bool IsEnrollClicked { get; set; } = false;

        public static int InterfaceId
        {
            get
            {
                if (_interfaceID == -1)
                {
                    _interfaceID = ATILoyaltyLiteService.getInterfaceId(InterfacesEnum.LoyaltyLite.Description());
                }
                return _interfaceID;
            }
        }

        public static bool showAdjustmentDetailsOnly { get; set; } = false;
        public static bool IsRescanClicked { get; set; } = false;
        /// <summary>
        /// Gets or sets a value indicating whether this instance has dap override permission granted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has dap override permission granted; otherwise, <c>false</c>.
        /// </value>
        internal static bool HasDapOverridePermissionGranted { get; set; }

        public static decimal ConversionRatio { get; set; }
        /// <summary>
        /// The profitability utility
        /// </summary>
        private static ProfitabilityUtil _profitabilityUtil;
        /// <summary>
        /// The object screen scrap
        /// </summary>
        private static ScreenScraperBL objScreenScrap = new ScreenScraperBL();
        /// <summary>
        /// The account details
        /// </summary>
        private static AccountDetailsInfo accountDetails = new AccountDetailsInfo();

        /// <summary>
        /// Occurs when [insert completed].
        /// </summary>
        public static event EventHandler InsertCompleted;
        /// <summary>
        /// Occurs when [confirm].
        /// </summary>
        public static event EventHandler Confirm;
        /// <summary>
        /// Delegate ScreenScrapdelegete
        /// </summary>
        /// <param name="Dict">The dictionary.</param>
        public delegate void ScreenScrapdelegete(Dictionary<string, string> Dict);
        /// <summary>
        /// Occurs when [manual screen scrap].
        /// </summary>
        public event ScreenScrapdelegete ManualScreenScrap;
        /// <summary>
        /// Occurs when [manual screen scrap error].
        /// </summary>
        public event EventHandler ManualScreenScrapError;
        /// <summary>
        /// The h alo service
        /// </summary>
        static IATILoyaltyLiteService ATILoyaltyLiteService = ServiceClientConnection.Connection;
        /// <summary>
        /// Gets or sets the void comp amount.
        /// </summary>
        /// <value>
        /// The void comp amount.
        /// </value>
        public static string VoidCompAmount { get; set; }
        /// <summary>
        /// Gets or sets the void outlet desc.
        /// </summary>
        /// <value>
        /// The void outlet desc.
        /// </value>
        public static string VoidOutletDesc { get; set; }
        /// <summary>
        /// Gets or sets the void transaction date.
        /// </summary>
        /// <value>
        /// The void transaction date.
        /// </value>
        public static string VoidTransactionDate { get; set; }
        /// <summary>
        /// Gets or sets the void comp desc.
        /// </summary>
        /// <value>
        /// The void comp desc.
        /// </value>
        public static string VoidCompDesc { get; set; }
        /// <summary>
        /// Gets or sets the confirm void update message.
        /// </summary>
        /// <value>
        /// The confirm void update message.
        /// </value>
        public static string ConfirmVoidUpdateMessage { get; set; }

        /// <summary>
        /// Gets or sets the pixels per dip.
        /// </summary>
        /// <value>
        /// The pixels per dip.
        /// </value>
        public static double PixelsPerDip { get; set; }
        /// <summary>
        /// Gets or sets the confirm update message.
        /// </summary>
        /// <value>
        /// The confirm update message.
        /// </value>
        public static string ConfirmUpdateMessage { get; set; }
        /// <summary>
        /// Gets or sets the confirm reason code.
        /// </summary>
        /// <value>
        /// The confirm reason code.
        /// </value>
        public static string ConfirmReasonCode { get; set; }
        /// <summary>
        /// Gets or sets the validate comments.
        /// </summary>
        /// <value>
        /// The validate comments.
        /// </value>
        public static string ValidateComments { get; set; }
        /// <summary>
        /// Gets or sets the confirm reason code identifier.
        /// </summary>
        /// <value>
        /// The confirm reason code identifier.
        /// </value>
        public static long? ConfirmReasonCodeId { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="ClientManager" /> is check.
        /// </summary>
        /// <value>
        ///   <c>true</c> if check; otherwise, <c>false</c>.
        /// </value>
        public static bool check { get; set; } = true;
        /// <summary>
        /// Gets or sets a value indicating whether [show priority comments].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show priority comments]; otherwise, <c>false</c>.
        /// </value>
        public static bool ShowPriorityComments { get; set; } = false;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is top priority.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is top priority; otherwise, <c>false</c>.
        /// </value>
        public static bool IsTopPriority { get; set; } = false;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is scanning enabled.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is scanning enabled; otherwise, <c>false</c>.
        /// </value>
        public static bool IsScanningEnabled { get; set; } = false;
        /// <summary>
        /// Gets or sets the loged in user.
        /// </summary>
        /// <value>
        /// The loged in user.
        /// </value>
        public static string LogedInUser { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the secondary authentication user.
        /// </summary>
        /// <value>
        /// The secondary authentication user.
        /// </value>
        public static string SecondaryAuthUser { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the prefernce entry identifier.
        /// </summary>
        /// <value>
        /// The prefernce entry identifier.
        /// </value>
        public static long PrefernceEntryID { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [preview property identifier].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [preview property identifier]; otherwise, <c>false</c>.
        /// </value>
        public static bool PreviewPropertyID { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [preview category identifier].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [preview category identifier]; otherwise, <c>false</c>.
        /// </value>
        public static bool PreviewCategoryID { get; set; }
        /// <summary>
        /// Gets or sets the prefernce identifier.
        /// </summary>
        /// <value>
        /// The prefernce identifier.
        /// </value>
        public static long PrefernceID { get; set; }

        /// <summary>
        /// The allowed properties
        /// </summary>
        /// <value>
        /// The allowed properties.
        /// </value>
        public static List<propertyIdDet> allowedProperties { get; set; } = new List<propertyIdDet>();

        /// <summary>
        /// Gets or sets the allowed permissions.
        /// </summary>
        /// <value>
        /// The allowed permissions.
        /// </value>
        public static List<ADGroupFunctions> allowedPermissions { get; set; } = new List<ADGroupFunctions>();
        /// <summary>
        /// Gets or sets the ad group available tier information list.
        /// </summary>
        /// <value>
        /// The ad group available tier information list.
        /// </value>
        public static List<TierInfo> AdGroupAvailableTierInfoList { get; set; } = new List<TierInfo>();
        /// <summary>
        /// Gets or sets the ad group i ds.
        /// </summary>
        /// <value>
        /// The ad group i ds.
        /// </value>
        public static string adGroupIDs { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the ad groups.
        /// </summary>
        /// <value>
        /// The ad groups.
        /// </value>
        public static string adGroups { get; set; } = string.Empty;
        public static List<BucketConversion> ReassignData { get; set; } = new List<BucketConversion>();

        public static long? BucketConversionId { get; set; } = null;
        /// <summary>
        /// Gets or sets the current selected promotion identifier.
        /// </summary>
        /// <value>
        /// The current selected promotion identifier.
        /// </value>
        public static int CurrentSelectedPromotionId { get; set; }
        /// <summary>
        /// Gets or sets the current selected promo achiever event identifier.
        /// </summary>
        /// <value>
        /// The current selected promo achiever event identifier.
        /// </value>
        public static long CurrentSelectedPromoAchieverEventId { get; set; }
        /// <summary>
        /// Gets or sets the current selected promo achiever event prize identifier.
        /// </summary>
        /// <value>
        /// The current selected promo achiever event prize identifier.
        /// </value>
        public static long CurrentSelectedPromoAchieverEventPrizeId { get; set; }
        /// <summary>
        /// Gets or sets the current selected promo pick x event identifier.
        /// </summary>
        /// <value>
        /// The current selected promo pick x event identifier.
        /// </value>
        public static int CurrentSelectedPromoPickXEventId { get; set; }
        /// <summary>
        /// Gets or sets the current selected promotion type identifier.
        /// </summary>
        /// <value>
        /// The current selected promotion type identifier.
        /// </value>
        public static int CurrentSelectedPromotionTypeId { get; set; }
        /// <summary>
        /// Gets or sets the name of the current selected promotion.
        /// </summary>
        /// <value>
        /// The name of the current selected promotion.
        /// </value>
        public static string CurrentSelectedPromotionName { get; set; }
        /// <summary>
        /// Gets or sets the name of the current selected promotion event.
        /// </summary>
        /// <value>
        /// The name of the current selected promotion event.
        /// </value>
        public static string CurrentSelectedPromotionEventName { get; set; }
        /// <summary>
        /// Gets or sets the name of the current selected promotion event prize.
        /// </summary>
        /// <value>
        /// The name of the current selected promotion event prize.
        /// </value>
        public static string CurrentSelectedPromotionEventPrizeName { get; set; }
        /// <summary>
        /// Gets or sets the current selected player promotion.
        /// </summary>
        /// <value>
        /// The current selected player promotion.
        /// </value>
        public static PlayerPromotion CurrentSelectedPlayerPromotion { get; set; }
        /// <summary>
        /// Gets or sets the current selected promotion event.
        /// </summary>
        /// <value>
        /// The current selected promotion event.
        /// </value>
        public static PromotionEvent CurrentSelectedPromotionEvent { get; set; }
        /// <summary>
        /// Gets or sets the adjust entries.
        /// </summary>
        /// <value>
        /// The adjust entries.
        /// </value>
        public static int? AdjustEntries { get; set; }
        /// <summary>
        /// Gets the account details.
        /// </summary>
        /// <value>
        /// The account details.
        /// </value>
        public static AccountDetailsInfo AccountDetails
        {
            get { return ClientManager.accountDetails; }

        }
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public static long PropertyID { get; set; }
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public static string PropertyName { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [confirm status].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [confirm status]; otherwise, <c>false</c>.
        /// </value>
        public static bool ConfirmStatus { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is confirm.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is confirm; otherwise, <c>false</c>.
        /// </value>
        public static bool IsConfirm { get; set; } = true;
        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public static string Message { get; set; }
        public static string Title { get; set; }
        /// <summary>
        /// Gets or sets the promotion status title.
        /// </summary>
        /// <value>
        /// The promotion status title.
        /// </value>
        public static string PromotionStatusTitle { get; set; }
        /// <summary>
        /// Gets or sets the offer status title.
        /// </summary>
        /// <value>
        /// The offer status title.
        /// </value>
        public static string OfferStatusTitle { get; set; }
        /// <summary>
        /// Gets or sets the validate password entered.
        /// </summary>
        /// <value>
        /// The validate password entered.
        /// </value>
        public static bool? ValidatePasswordEntered { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [view discreet player enabled].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [view discreet player enabled]; otherwise, <c>false</c>.
        /// </value>
        public static bool ViewDiscreetPlayerEnabled { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is application locked.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is application locked; otherwise, <c>false</c>.
        /// </value>
        public static bool IsAppLocked { get; set; }
        /// <summary>
        /// Gets or sets the last width of the main window.
        /// </summary>
        /// <value>
        /// The last width of the main window.
        /// </value>
        public static int lastMainWindowWidth { get; set; } = 0;
        /// <summary>
        /// Gets or sets the current selected offer master identifier.
        /// </summary>
        /// <value>
        /// The current selected offer master identifier.
        /// </value>
        public static long? CurrentSelectedOfferMasterId { get; set; }
        /// <summary>
        /// Gets or sets the name of the current selected offer.
        /// </summary>
        /// <value>
        /// The name of the current selected offer.
        /// </value>
        public static string CurrentSelectedOfferName { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the current selected player offer identifier.
        /// </summary>
        /// <value>
        /// The current selected player offer identifier.
        /// </value>
        public static long? CurrentSelectedPlayerOfferId { get; set; }
        /// <summary>
        /// Gets or sets the current selected player comp identifier.
        /// </summary>
        /// <value>
        /// The current selected player comp identifier.
        /// </value>
        public static long CurrentSelectedPlayerCompId { get; set; } = 0;
        /// <summary>
        /// Gets or sets the current selected comp status.
        /// </summary>
        /// <value>
        /// The current selected comp status.
        /// </value>
        public static string CurrentSelectedCompStatus { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the current selected player comp amount.
        /// </summary>
        /// <value>
        /// The current selected player comp amount.
        /// </value>
        public static decimal CurrentSelectedPlayerCompAmount { get; set; } = 0;

        public static BO.PlayerCompTransaction CurrentSelectedCompTransaction { get; set; }

        public static int CurrentSelectedBucketViewId { get; set; } = 0;
        /// <summary>
        /// Current Selected bucket view Name
        /// </summary>
        public static string CurrentSelectedBucketViewName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the current load control.
        /// </summary>
        /// <value>
        /// The current load control.
        /// </value>
        public static string CurrentLoadControl { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the dcomps.
        /// </summary>
        /// <value>
        /// The dcomps.
        /// </value>
        public static DiscretionaryComps Dcomps { get; set; } = new DiscretionaryComps();
        /// <summary>
        /// Gets or sets the comps.
        /// </summary>
        /// <value>
        /// The comps.
        /// </value>
        public static ChoiceCompTransactions Comps { get; set; } = new ChoiceCompTransactions();
        /// <summary>
        /// Gets or sets a value indicating whether [single property mode].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [single property mode]; otherwise, <c>false</c>.
        /// </value>
        public static bool SinglePropertyMode { get; set; } = false;
        /// <summary>
        /// Gets or sets the corp property.
        /// </summary>
        /// <value>
        /// The corp property.
        /// </value>
        public static string CorpProp { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the current selected award identifier.
        /// </summary>
        /// <value>
        /// The current selected award identifier.
        /// </value>
        public static long? CurrentSelectedAwardId { get; set; }
        /// <summary>
        /// Gets or sets the name of the current selected award.
        /// </summary>
        /// <value>
        /// The name of the current selected award.
        /// </value>
        public static string CurrentSelectedAwardName { get; set; }
        /// <summary>
        /// Gets or sets the current selected un assigned award identifier.
        /// </summary>
        /// <value>
        /// The current selected un assigned award identifier.
        /// </value>
        public static long? CurrentSelectedUnAssignedAwardId { get; set; }
        /// <summary>
        /// Gets or sets the currently selected blackout identifier.
        /// </summary>
        /// <value>
        /// The currently selected blackout identifier.
        /// </value>
        public static long CurrentlySelectedBlackoutId { get; set; }
        /// <summary>
        /// Gets or sets the player address type identifier.
        /// </summary>
        /// <value>
        /// The player address type identifier.
        /// </value>
        public static long? PlayerAddressTypeID { get; set; }
        /// <summary>
        /// Gets or sets the country code identifier.
        /// </summary>
        /// <value>
        /// The country code identifier.
        /// </value>
        public static long? CountryCodeId { get; set; }
        /// <summary>
        /// Gets or sets the earning status.
        /// </summary>
        /// <value>
        /// The earning status.
        /// </value>
        public static PlayerEarningTransactions earningStatus { get; set; } = new PlayerEarningTransactions();
        /// <summary>
        /// Gets or sets the oveflow earning status.
        /// </summary>
        /// <value>
        /// The oveflow earning status.
        /// </value>
        public static PlayerEarningTransactions oveflowEarningStatus { get; set; } = new PlayerEarningTransactions();
        public static CompDetail playerCompTransaction { get; set; } = new CompDetail();
        /// <summary>
        /// Gets or sets the assigned to.
        /// </summary>
        /// <value>
        /// The assigned to.
        /// </value>
        public static string AssignedTo { get; set; }
        /// <summary>
        /// Gets or sets the confirm title message.
        /// </summary>
        /// <value>
        /// The confirm title message.
        /// </value>
        public static string ConfirmTitleMessage { get; set; } = CONFIRMATION;
        /// <summary>
        /// Gets or sets a value indicating whether [nine digit player identifier].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [nine digit player identifier]; otherwise, <c>false</c>.
        /// </value>
        public static bool NineDigitPlayerId { get; set; } = false;

        /// <summary>
        /// The is encore search
        /// </summary>
        public static bool IsEncoreSearch { get; set; } = false;

        /// <summary>
        /// The is hybrid CMS
        /// </summary>
        public static bool IsHybridCms { get; set; } = false;

        public static bool IsAccountDigitConversion { get; set; } = false;

        /// <summary>
        /// Gets or sets the enrollment error messages.
        /// </summary>
        /// <value>
        /// The enrollment error messages.
        /// </value>       
        public static string EnrollmentErrorMessages { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the enrollment mode.
        /// </summary>
        /// <value>
        /// The enrollment mode.
        /// </value>
        public static string EnrollmentMode { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the identifier expired.
        /// </summary>
        /// <value>
        /// The identifier expired.
        /// </value>
        public static string IDExpired { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets a value indicating whether [temporary account].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [temporary account]; otherwise, <c>false</c>.
        /// </value>
        public static bool TempAccount { get; set; } = false;
        /// <summary>
        /// Gets or sets the duplicate account list.
        /// </summary>
        /// <value>
        /// The duplicate account list.
        /// </value>
        public static List<PlayerDuplicateAccount> duplicateAccountList { get; set; } = new List<PlayerDuplicateAccount>();
        /// <summary>
        /// Gets or sets the enrollment player search.
        /// </summary>
        /// <value>
        /// The enrollment player search.
        /// </value>
        public static string EnrollmentPlayerSearch { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the encryption key.
        /// </summary>
        /// <value>
        /// The encryption key.
        /// </value>
        public static string EncryptionKey { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the tot enrollment entity.
        /// </summary>
        /// <value>
        /// The tot enrollment entity.
        /// </value>
        public static Dictionary<string, object> TotEnrollmentEntity { get; set; } = new Dictionary<string, object>();
        /// <summary>
        /// Gets or sets the enroll print status.
        /// </summary>
        /// <value>
        /// The enroll print status.
        /// </value>
        public static string EnrollPrintStatus { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the enrollmentaddress identifier.
        /// </summary>
        /// <value>
        /// The enrollmentaddress identifier.
        /// </value>
        public static long EnrollmentaddressId { get; set; } = 0;
        /// <summary>
        /// Gets or sets the enrollmentemail identifier.
        /// </summary>
        /// <value>
        /// The enrollmentemail identifier.
        /// </value>
        public static long EnrollmentemailId { get; set; } = 0;
        /// <summary>
        /// Gets or sets the enrollmenttelephone identifier.
        /// </summary>
        /// <value>
        /// The enrollmenttelephone identifier.
        /// </value>
        public static long EnrollmenttelephoneId { get; set; } = 0;
        /// <summary>
        /// Gets or sets the enrollmentsocial identifier.
        /// </summary>
        /// <value>
        /// The enrollmentsocial identifier.
        /// </value>
        public static long EnrollmentsocialId { get; set; } = 0;
        public static DuplicateEnrollmentCriteria DuplicateEnrollmentCriteria { get; set; } = new DuplicateEnrollmentCriteria();
        /// <summary>
        /// Gets or sets the enrollmentsms identifier.
        /// </summary>
        /// <value>
        /// The enrollmentsms identifier.
        /// </value>
        public static long EnrollmentsmsId { get; set; } = 0;
        /// <summary>
        /// Gets or sets the enrollmentidentification identifier.
        /// </summary>
        /// <value>
        /// The enrollmentidentification identifier.
        /// </value>
        public static long EnrollmentidentificationId { get; set; } = 0;
        /// <summary>
        /// Gets or sets the enrollmentnew player identifier.
        /// </summary>
        /// <value>
        /// The enrollmentnew player identifier.
        /// </value>
        public static long EnrollmentnewPlayerId { get; set; } = 0;
        /// <summary>
        /// Gets or sets the enrollmentnew universal player identifier.
        /// </summary>
        /// <value>
        /// The enrollmentnew universal player identifier.
        /// </value>
        public static string EnrollmentnewUniversalPlayerId { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the delete identity count.
        /// </summary>
        /// <value>
        /// The delete identity count.
        /// </value>
        public static long DelIdentityCount { get; set; } = 0;
        /// <summary>
        /// Gets or sets the delete address count.
        /// </summary>
        /// <value>
        /// The delete address count.
        /// </value>
        public static long DelAddressCount { get; set; } = 0;
        /// <summary>
        /// Gets or sets the delete telephone count.
        /// </summary>
        /// <value>
        /// The delete telephone count.
        /// </value>
        public static long DelTelephoneCount { get; set; } = 0;
        /// <summary>
        /// Gets or sets the delete email count.
        /// </summary>
        /// <value>
        /// The delete email count.
        /// </value>
        public static long DelEmailCount { get; set; } = 0;
        /// <summary>
        /// Gets or sets the delete social count.
        /// </summary>
        /// <value>
        /// The delete social count.
        /// </value>
        public static long DelSocialCount { get; set; } = 0;
        /// <summary>
        /// Gets or sets the delete SMS count.
        /// </summary>
        /// <value>
        /// The delete SMS count.
        /// </value>
        public static long DelSmsCount { get; set; } = 0;
        /// <summary>
        /// Gets or sets the delete address tagvalue.
        /// </summary>
        /// <value>
        /// The delete address tagvalue.
        /// </value>
        public static long DelAddressTagvalue { get; set; } = 0;
        /// <summary>
        /// Gets or sets the event schedule detail.
        /// </summary>
        /// <value>
        /// The event schedule detail.
        /// </value>
        public static EventSchedule EventScheduleDetail { get; set; }
        /// <summary>
        /// Gets or sets the event guest player i ds.
        /// </summary>
        /// <value>
        /// The event guest player i ds.
        /// </value>
        public static string EventGuestPlayerIDs { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public static long EventID { get; set; } = 0;
        public static int EventBucketViewId { get; set; } = 0;
        /// <summary>
        /// Gets or sets the event detail move.
        /// </summary>
        /// <value>
        /// The event detail move.
        /// </value>
        public static string EventDetailMove { get; set; } = string.Empty;
        public static string EventStatus { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the block allocation identifier.
        /// </summary>
        /// <value>
        /// The block allocation identifier.
        /// </value>
        public static long BlockAllocationID { get; set; } = 0;
        /// <summary>
        /// Gets or sets the player date of birth enrollment.
        /// </summary>
        /// <value>
        /// The player date of birth enrollment.
        /// </value>
        public static DateTime? PlayerDateOfBirthEnrollment { get; set; } = null;
        /// <summary>
        /// Gets or sets the maximum length of the player first name.
        /// </summary>
        /// <value>
        /// The maximum length of the player first name.
        /// </value>
        public static int PlayerFirstNameMaxLength { get; set; } = 0;
        /// <summary>
        /// Gets or sets the maximum length of the player last name.
        /// </summary>
        /// <value>
        /// The maximum length of the player last name.
        /// </value>
        public static int PlayerLastNameMaxLength { get; set; } = 0;
        /// <summary>
        /// Gets or sets the is enroll type changed.
        /// </summary>
        /// <value>
        /// The is enroll type changed.
        /// </value>
        public static long IsEnrollTypeChanged { get; set; } = 0;
        /// <summary>
        /// Gets or sets the enroll type identifier.
        /// </summary>
        /// <value>
        /// The enroll type identifier.
        /// </value>
        public static long EnrollTypeID { get; set; } = 0;
        /// <summary>
        /// Gets or sets the Exclusion is for readonly or we can add
        /// </summary>
        public static bool IsReadOnlyExclusion { get; set; }

        /// <summary>
        /// Gets or sets the IsCompViewDetails.
        /// </summary>
        /// <value>
        /// The IsCompViewDetails.
        /// </value>
        public static bool IsCompViewDetails { get; set; }


        /// <summary>
        /// The card identifier
        /// </summary>
        public static string CardID { get; set; } = "";
        /// <summary>
        /// The encore identifier
        /// </summary>
        public static string EncoreID { get; set; } = "";
        /// <summary>
        /// The is confirm encore identifier
        /// </summary>
        public static bool IsConfirmEncoreID { get; set; } = false;
        /// <summary>
        /// Gets or sets the type of the override.
        /// </summary>
        /// <value>
        /// The type of the override.
        /// </value>
        public static OverRideType OverrideType { get; set; }

        /// <summary>
        /// Gets or sets the secondary authentication operation.
        /// </summary>
        /// <value>
        /// The secondary authentication operation.
        /// </value>
        public static string SecondaryAuthOperation { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the secondary authentication default property.
        /// </summary>
        /// <value>
        /// The secondary authentication default property.
        /// </value>
        public static propertyIdDet SecondaryAuthDefaultProperty { get; set; } = null;

        public static int LoggedInUserId { get; set; } = 0;

        public static string IpAddress { get; set; } = string.Empty;

        /// <summary>
        /// It holds state of Offer type checkboxes available on page uctlPlayerAssignedOffers.xaml
        /// </summary>
        public static OfferTypeFilter PlayerOffersFilterState { get; set; }

        public static string TierPointBucketDisplayName { get; set; }

        public static string TierPointBucketBalance { get; set; }

        public static string TierPointBucketEarnedTodaysBalance { get; set; }

        public static string PromoBucketDisplayName { get; set; }

        public static string PromoBucketBalance { get; set; }

        public static string PromoBuckeAwardtBalance { get; set; }

        public static string CompOnOasisBucketDisplayName { get; set; }
        public static string CompOnOasisBucketBalance { get; set; }
        public static string CompOnOasisBucketEarnedToday { get; set; }
        public static string CompOnOasisBucketAwards { get; set; }
        public static bool IsCompOnOasisConsolidatedBucket { get; set; }

        public static string PrimaryPointBucketDisplayName { get; set; }
        public static string PrimaryPointBucketBalance { get; set; }
        public static string PrimaryPointBucketEarnedToday { get; set; }
        public static string PrimaryPointBucketAwards { get; set; }
        public static bool IsPrimaryPointConsolidatedBucket { get; set; }
        /// <summary>
        /// Gets or sets the current selected Private award
        /// </summary>
        /// <value>
        /// The current Private award.
        /// </value>
        public static string CurrentSelectedPrivateAward { get; set; }

        public static List<PopupBucketBalanceInfo> PrimaryPointsSubBuckets { get; set; }

        public static List<PopupBucketBalanceInfo> CompOnOasisSubBuckets { get; set; }

        public static List<EbBucketStore.Currencies> CurrencyCollection
        {
            get
            {
                if (_currencyCollection.IsNullOrEmpty())
                {
                    _currencyCollection = ATILoyaltyLiteService.GetBucketCurrencies(LoggedInUserId);
                }

                return _currencyCollection;
            }
        }

        public static List<EbBucketStore.BucketInfo> BucketInfoCollection
        {
            get
            {
                if (_bucketInfoCollection.IsNullOrEmpty())
                {
                    _bucketInfoCollection = ATILoyaltyLiteService.GetAllExtendedBuckets(LoggedInUserId);
                }

                return _bucketInfoCollection;
            }
        }

        public static List<EbBucketView.BucketViewInfo> AllBucketViews
        {
            get
            {
                if (_allBucketViews.IsNullOrEmpty())
                {
                    _allBucketViews = ATILoyaltyLiteService.GetAllBucketViews(LoggedInUserId);
                }

                return _allBucketViews;
            }
        }

        public static List<BO.Transactions.PlayerFrozenBucket> FrozenBuckets
        {
            get
            {
                if (_frozenBuckets.IsNullOrEmpty())
                {
                    _frozenBuckets = ATILoyaltyLiteService.GetPlayerFrozenBuckets(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), LoggedInUserId).ToList();
                }

                return _frozenBuckets;
            }
        }

        public static List<BO.Transactions.GroupFrozenBucket> FrozenGroups
        {
            get
            {
                if (_frozenGroups.IsNullOrEmpty())
                {
                    _frozenGroups = ATILoyaltyLiteService.GetPlayerFrozenGroups(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), LoggedInUserId).ToList();
                }

                return _frozenGroups;
            }
        }

        public static List<EbBucketView.BucketViewInfo> BucketViewInfoCollection
        {
            get
            {
                if (_bucketViewInfoCollection.IsNullOrEmpty())
                {
                    ClientManager clientManager = new ClientManager();
                    _bucketViewInfoCollection = clientManager.ValidateBucketViews();
                }

                return _bucketViewInfoCollection;
            }
        }

        public static List<EbBucketView.BucketViewInfo> DefaultAndConsolidatedBucketViewInfoCollection
        {
            get
            {
                if (_defaultAndConsolidatedBucketViewInfoCollection.IsNullOrEmpty())
                {
                    ClientManager clientManager = new ClientManager();
                    var bucketViewsList = ClientManager.AllBucketViews?.Where(b => b.IsActive).ToList();
                    _defaultAndConsolidatedBucketViewInfoCollection = clientManager.ValidateBucketViews(bucketViewsList);
                }

                return _defaultAndConsolidatedBucketViewInfoCollection;
            }
        }

        public static List<Ati.Buckets.Models.BO.PlayerCompTransaction> PlayerTransaction(long playerId, PlayerTransactionSearchOption playerTransactionSearch)
        {
            List<Ati.Buckets.Models.BO.PlayerCompTransaction> playerTransactions = new List<Ati.Buckets.Models.BO.PlayerCompTransaction>();
            try
            {
                playerTransactions = ATILoyaltyLiteService.PlayerTransaction(ClientManager.LoggedInUserId, playerId, playerTransactionSearch);
                return playerTransactions;
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerTransactionDetails :: " + ex.ToString());
            }

            return playerTransactions;

        }

        public static List<Ati.Buckets.Models.BO.PlayerCompTransactionDetail> PlayerTransactionDetail(long transactionId)
        {
            List<Ati.Buckets.Models.BO.PlayerCompTransactionDetail> playerTransactions = new List<Ati.Buckets.Models.BO.PlayerCompTransactionDetail>();
            try
            {
                playerTransactions = ATILoyaltyLiteService.PlayerTransactionDetail(transactionId, ClientManager.LoggedInUserId);
                return playerTransactions;
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerTransactionDetails :: " + ex.ToString());
            }

            return playerTransactions;

        }

        public static Dictionary<long, bool> FreePlayBucketViews = new Dictionary<long, bool>();

        public static Dictionary<long, bool> AuthorisationBucketViews = new Dictionary<long, bool>();

        public static bool IsBucketFunctionEnabled { get; set; } = false;

        private static IEnumerable<Outlet> _outlets;
        public static IEnumerable<Outlet> Outlets
        {
            get
            {
                if (_outlets.IsNullOrEmpty())
                {
                    _outlets = ATILoyaltyLiteService.GetEBOutlets(LoggedInUserId)?.Where((outlet => outlet.Active))?.ToList();
                }

                return _outlets;
            }
        }

        private static List<CompLimits> _compLimits;
        public static IEnumerable<CompLimits> CompLimits
        {
            get
            {
                if (_compLimits.IsNullOrEmpty())
                {
                    _compLimits = new List<CompLimits>();
                    foreach (var adgroup in (new ClientManager()).GetAdgroupIds())
                    {
                        var compLimits = ATILoyaltyLiteService.GetCompLimits(LoggedInUserId, adgroup)?.CompLimitsList;
                        _compLimits.AddRange(compLimits);
                    }
                }

                return _compLimits;
            }
        }

        private static List<CompItem> _compItems;
        public static List<CompItem> CompItems
        {
            get
            {
                if (_compItems.IsNullOrEmpty())
                {
                    _compItems = ATILoyaltyLiteService.GetCompItems(LoggedInUserId);
                }

                return _compItems;
            }
        }

        private static List<AllBucketLimits> _allBucketLimits;
        public static List<AllBucketLimits> AllBucketLimits
        {
            get
            {
                if (_allBucketLimits.IsNullOrEmpty())
                {
                    _allBucketLimits = ATILoyaltyLiteService.GetAllBucketLimits(LoggedInUserId);
                }

                return _allBucketLimits;
            }
        }

        public static int MaxAllowedComps()
        {
            return 0;
        }

        public static List<UC_X_Config> AllConfigurations
        {
            get
            {
                if (_allConfigs.IsNullOrEmpty())
                {
                    _allConfigs = new List<UC_X_Config>();
                    _allConfigs.AddRange(ATILoyaltyLiteService.LoadAllConfiguration());
                }

                return _allConfigs;
            }
        }

        public static List<PlayerGroupParticipationFlags> PlayerGroupParticipationFlags { get; set; } = new List<PlayerGroupParticipationFlags>();

        public static List<ATI.Loyalty.Models.BO.Balance.BucketBalanceExpiration> BucketBalanceExpirationList { get; set; } = new List<ATI.Loyalty.Models.BO.Balance.BucketBalanceExpiration>();

        #region " Contact Verification "

        public static List<PlayerAddress> PlayerAddresses { get; set; } = new List<PlayerAddress>();
        public static List<PlayerEmail> PlayerEmails { get; set; } = new List<PlayerEmail>();
        public static List<ContactVerificationResponse> ContactVerificationResponses { get; set; } = new List<ContactVerificationResponse>();

        #endregion

        #region  // Enum OverRideType 
        /// <summary>
        /// Enum OverRideType
        /// </summary>
        public enum OverRideType
        {
            /// <summary>
            /// The adjust tier point
            /// </summary>
            AdjustTierPoint = 1,
            /// <summary>
            /// The adjustplayertier
            /// </summary>
            Adjustplayertier = 2,
            /// <summary>
            /// The adjust comp earning
            /// </summary>
            AdjustCompEarning = 3,
            /// <summary>
            /// The issue comp
            /// </summary>
            IssueComp = 4,
            /// <summary>
            /// The adjust choice credit
            /// </summary>
            AdjustChoiceCredit = 5,
            /// <summary>
            /// The adjust gift points
            /// </summary>
            AdjustGiftPoints = 20021,
            /// <summary>
            /// The linkplayer
            /// </summary>
            Linkplayer = 6,
            /// <summary>
            /// The unlinkplayer
            /// </summary>
            Unlinkplayer = 7,
            /// <summary>
            /// The redeem choice credit
            /// </summary>
            RedeemChoiceCredit = 8,
            /// <summary>
            /// The reset tier
            /// </summary>
            ResetTier = 9,
            /// <summary>
            /// The add player promotion
            /// </summary>
            AddPlayerPromotion = 12,
            /// <summary>
            /// The assign offer
            /// </summary>
            AssignOffer = 15,
            /// <summary>
            /// The delete offer
            /// </summary>
            DeleteOffer = 16,
            /// <summary>
            /// The adjust cashback point
            /// </summary>
            AdjustCashbackPoint = 17,
            /// <summary>
            /// The adjust awarded
            /// </summary>
            AdjustAwarded = 10015,
            /// <summary>
            /// The adjust activated
            /// </summary>
            AdjustActivated = 10016,
            /// <summary>
            /// The adjust theo earning
            /// </summary>
            AdjustTheoEarning = 20022,
            /// <summary>
            /// The reserve offer
            /// </summary>
            ReserveOffer = 20023,
            /// <summary>
            /// The edit pending earning status
            /// </summary>
            EditPendingEarningStatus = 20024,
            /// <summary>
            /// The overflow earnings reinstate
            /// </summary>
            OverflowEarningsReinstate = 30026,
            /// <summary>
            /// The overflow earnings reassign
            /// </summary>
            OverflowEarningsReassign = 30027,
            /// <summary>
            /// The event block
            /// </summary>
            EventBlock = 40055,
            /// <summary>
            /// 
            /// </summary>
            EBMUpdateStatus = 40056,
            /// <summary>
            /// The redeem offer
            /// </summary>
            RedeemOffer = 20018,
            /// <summary>
            /// The void point comp
            /// </summary>
            VoidPointComp = 40001,
            /// <summary>
            /// The loyalty lite theo earning
            /// </summary>
            LoyaltyLiteTheoEarning = 60001,

            /// <summary>
            /// The adjust promo dollars
            /// </summary>
            AdjustPromoDollars = 80000,

            /// <summary>
            /// The secondary user authorization
            /// </summary>
            SecondaryUserAuthorization = 60002,

            /// <summary>
            /// The pin update
            /// </summary>
            PinUpdate = 11,
            AddConfigExclusion = 60060,
            RemoveConfigExclusion = 60059,
            AdjustBucketBalance = 61000,
            VoidBucketBalance = 61001,
            ManualPlayerArchive = 80001,
            ManualPlayerRecovery = 80002
        }
        #endregion

        public static long ExclusionID { get; set; } = 0;
        public static short ExclusionPlanNameID { get; set; } = 0;
        public static bool IsEditExclusion { get; set; } = false;

        public static Ati.Buckets.Models.BO.PlayerCompTransaction playerEBTransaction { get; set; } = new Ati.Buckets.Models.BO.PlayerCompTransaction();

        public static Ati.Buckets.Models.BO.PlayerCompTransactionDetail playerCompTransactionDetail { get; set; } = new Ati.Buckets.Models.BO.PlayerCompTransactionDetail();

        public static bool IsIdImageScanEnabled { get; set; } = false;

        public static List<Offer> allOffer { get; set; }

        public static List<GroupModel> allGroup { get; set; }

        public static List<GroupType> groupTypes
        {
            get
            {
                if (_groupTypes.IsNullOrEmpty())
                {
                    ClientManager clientManager = new ClientManager();
                    _groupTypes = clientManager.GetGroupTypes(new Models.BO.Filter.Group.GroupTypeFilter() { Active = true });
                }
                return _groupTypes;
            }
        }

        /// <summary>
        /// Initializes the <see cref="ClientManager" /> class.
        /// </summary>
        static ClientManager()
        {
            _profitabilityUtil = new ProfitabilityUtil();
        }
        /// <summary>
        /// Gets the maximum name of the lengthfor player first and last.
        /// </summary>
        /// <returns>
        /// List&lt;System.String&gt;.
        /// </returns>
        public List<string> GetMaxLengthforPlayerFirstAndLastName()
        {
            List<string> returnValue = new List<string>();
            try
            {
                returnValue = ATILoyaltyLiteService.GetMaxLengthforPlayerFirstAndLastName();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetMaxLengthforPlayerFirstAndLastName :: " + ex.ToString());
            }

            return returnValue;
        }
        /// <summary>
        /// Gets the domain.
        /// </summary>
        /// <returns>
        /// List&lt;DomainInfo&gt;.
        /// </returns>
        public List<DomainInfo> getDomain()
        {

            List<DomainInfo> Domain = new List<DomainInfo>();
            try
            {
                Domain = ATILoyaltyLiteService.getADDomain().ToList();
                logEvent(LogLevel.INFO, "Client Manager getDomain execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getDomain :: " + ex.ToString());
            }
            return Domain;
        }

        /// <summary>
        /// Validates the user.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <param name="domainName">Name of the domain.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool validateUser(string userName, string password, string domainName)
        {
            bool UserValidated = false;

            try
            {
                List<propertyIdDet> vAllowedProperties;
                List<ADGroupFunctions> vObjFunctions;
                List<string> lstADGroups;
                long PWDExpInDays = 0;
                bool isRestrictTransaction;
                int userId = 0;
                UserValidated = ATILoyaltyLiteService.authenticateUser(userName, password, domainName, out vAllowedProperties, out vObjFunctions, out lstADGroups, out PWDExpInDays, out isRestrictTransaction, out userId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.INFO, "Client Manager validateUser was unable to validate user " + userName + " Error : " + ex.ToString());
            }

            return UserValidated;
        }

        /// <summary>
        /// Validates the override user.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <param name="domainName">Name of the domain.</param>
        /// <param name="vAllowedProperties">The v allowed properties.</param>
        /// <param name="vObjFunctions">The v object functions.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool validateOverrideUser(string userName, string password, string domainName, out List<propertyIdDet> vAllowedProperties, out List<ADGroupFunctions> vObjFunctions, out List<string> adGroups, out int sessionUserId)
        {
            bool UserValidated = false;
            long PWDExpInDays = 0;
            adGroups = new List<string>();
            bool isRestrictTransaction;
            sessionUserId = 0;
            try
            {
                UserValidated = ATILoyaltyLiteService.authenticateUser(userName, password, domainName, out vAllowedProperties, out vObjFunctions, out adGroups, out PWDExpInDays, out isRestrictTransaction, out sessionUserId);
                if (UserValidated)
                {
                    SecondaryAuthDefaultProperty = vAllowedProperties.Find(new Predicate<propertyIdDet>((x) => { return x.DefaultFlag == true; }));
                }
            }
            catch (Exception)
            {
                vAllowedProperties = new List<propertyIdDet>();
                vObjFunctions = new List<ADGroupFunctions>();
                logEvent(LogLevel.INFO, "Client Manager validateOverrideUser was unable to validate user " + userName);
            }
            return UserValidated;
        }

        /// <summary>
        /// Method to authenticate a user
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <param name="domainName">Name of the domain.</param>
        /// <param name="defaultProperty">The default property.</param>
        /// <param name="objFunctions">The object functions.</param>
        /// <param name="AssignedProperty">The assigned property.</param>
        /// <param name="PWDExpInDays">The password exp in days.</param>
        /// <param name="isRestrictTransaction">The restrict transaction status.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool authenticateUser(string userName, string password, string domainName, out propertyIdDet defaultProperty, out List<ADGroupFunctions> objFunctions, out List<propertyIdDet> AssignedProperty, out long PWDExpInDays, out bool isRestrictTransaction)
        {
            bool UserAuthenticated;
            isRestrictTransaction = false;
            try
            {
                defaultProperty = null;
                objFunctions = null;
                List<string> lstADGroups = null;
                AssignedProperty = null;
                PWDExpInDays = 0;
                List<propertyIdDet> properties;
                int userId = 0;

                UserAuthenticated = ATILoyaltyLiteService.authenticateUser(userName, password, domainName, out properties, out objFunctions, out lstADGroups, out PWDExpInDays, out isRestrictTransaction, out userId);
                allowedProperties = properties;

                if (UserAuthenticated)
                {
                    logEvent(LogLevel.INFO, "Client Manager authenticateUser successfully authenticated user " + userName);

                    StringBuilder sb = new StringBuilder();
                    List<long> adGroupIDList = objFunctions.Select(x => x.ADGroupID).Distinct().ToList();
                    foreach (var item in adGroupIDList) { sb.AppendFormat("{0},", item); }
                    adGroupIDs = sb.ToString().TrimEnd(',');
                    adGroups = string.Join(",", lstADGroups);

                    allowedPermissions = objFunctions;
                    HasDapOverridePermissionGranted = !ClientManager.allowedPermissions.IsNullOrEmpty() && ClientManager.allowedPermissions.Any(a => a.ADGroupFunctionDesc.Equals(ClientManager.DAP_OVERRIDE, StringComparison.InvariantCultureIgnoreCase));
                    LogedInUser = userName.ToLower();
                    LoggedInUserId = userId;
                    defaultProperty = allowedProperties.Find(new Predicate<propertyIdDet>((x) => { return x.DefaultFlag == true; }));
                    AssignedProperty = allowedProperties;
                    AdGroupAvailableTierInfoList = ADGroupMaxTierAdjustmentAvailableTiers(adGroupIDs);
                    EncryptionKey = getEncryptionKey();
                    SinglePropertyMode = getsinglepropertymode();
                    CorpProp = getcorpprop();
                    NineDigitPlayerId = getNineDigitPlayerId();
                    IsEncoreSearch = IsEncoreSearchEnabled();
                    IsHybridCms = IsHybridCMSEnabled();
                    IsAccountDigitConversion = IsAccountDigitConversionEnabled();
                    App.PinEntryMode = getPinChangeConfiguration();
                    App.DecimalScalingLength = Convert.ToInt32(AllConfigurations.FirstOrDefault(x => x.ConfigCode.ToUpper().Equals("DECIMALSCALINGVALUE"))?.ConfigValue1 ?? "4");
                }
                else
                    logEvent(LogLevel.INFO, "Client Manager authenticateUser was unable to authenticate user " + userName);

                logEvent(LogLevel.INFO, "Client Manager authenticateUser execution completed.");
            }
            catch (Exception ex)
            {
                UserAuthenticated = false;
                objFunctions = null;
                defaultProperty = null;
                AssignedProperty = null;
                PWDExpInDays = 0;
                logEvent(LogLevel.ERROR, "Error in Client Manager authenticateUser :: " + ex.ToString());
            }
            return UserAuthenticated;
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
            string PasswordChanged = string.Empty;
            try
            {
                PasswordChanged = ATILoyaltyLiteService.ChangePassword(_Username, _OldPassword, _NewPassword, _configdetailcode);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ChangePassword :: " + ex.ToString());
            }
            return PasswordChanged;
        }

        /// <summary>
        /// Method to get link reason codes
        /// </summary>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public List<ReasonCodeInfo> getLinkReasonCodes(string reasonType)
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                objReasonCodeInfo = ATILoyaltyLiteService.getLinkReasonCodes(reasonType);
                logEvent(LogLevel.INFO, "Client Manager getLinkReasonCodes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getLinkReasonCodes :: " + ex.ToString());
            }


            return objReasonCodeInfo;
        }

        public List<CompItemSearch> GetCompItemsByCompName(string compItemName, string assignedProperties)
        {
            List<CompItemSearch> lstCompItemSearch = new List<CompItemSearch>();
            try
            {
                lstCompItemSearch = ATILoyaltyLiteService.GetCompItemDetails(compItemName, assignedProperties);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetCompItemsbyCompName" + ex.ToString());
            }
            return lstCompItemSearch;
        }
        /// <summary>
        /// Method to get link reason codes
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public List<ReasonCodeInfo> getOverrideReasonCodes(long OverrideTypeId)
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                //TODO:
                objReasonCodeInfo = ATILoyaltyLiteService.getOverrideReasonCodes(OverrideTypeId);
                logEvent(LogLevel.INFO, "Client Manager getLinkReasonCodes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getLinkReasonCodes :: " + ex.ToString());
            }


            return objReasonCodeInfo;
        }

        /// <summary>
        /// Gets the universe player identifier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string GetUniversePlayerID(int playerID)
        {
            string universePlayerID = string.Empty;
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["WinOasisConnection"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("[Patron].[usp_ExternalIDNameByPlayerID_sel]", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@iPlayerID", playerID);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable objDataTable = new DataTable();
                    adapter.Fill(objDataTable);
                    if (objDataTable.Rows.Count > 0)
                    {
                        universePlayerID = objDataTable.Rows[0]["ExternalID"].ToString();
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetUniversePlayerID :: " + ex.ToString());

            }

            return universePlayerID;
        }

        /// <summary>
        /// Gets the player pin.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="encryptionID">The encryption identifier.</param>
        /// <returns></returns>
        public ATI.Loyalty.PlayerPin.PlayerPin GetPlayerPin(long playerID, string encryptionID)
        {
            PlayerPin.PlayerPin objPlayerPin = new PlayerPin.PlayerPin();
            try
            {
                objPlayerPin = ATILoyaltyLiteService.GetPlayerPin(playerID, encryptionID);
                logEvent(LogLevel.INFO, "Client Manager GetPlayerPin execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerPin :: " + ex.ToString());
            }

            return objPlayerPin;
        }

        /// <summary>
        /// Method to Search a player Details
        /// </summary>
        /// <param name="Player">The player.</param>
        /// <returns>
        /// List&lt;PlayerSearch&gt;.
        /// </returns>
        public List<PlayerSearch> searchPlayer(PlayerInfo Player)
        {
            List<PlayerSearch> PlayerSearchList = new List<PlayerSearch>();
            try
            {
                PlayerSearchList = ATILoyaltyLiteService.searchPlayer(Player).ToList();
                if (!ViewDiscreetPlayerEnabled)
                {
                    int count = PlayerSearchList.RemoveAll(a => a.DiscreetMember == true);
                    logEvent(LogLevel.INFO, String.Format("Removed '{0}' discreet members.", count));
                }
                logEvent(LogLevel.INFO, "Client Manager searchPlayer execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager searchPlayer :: " + ex.ToString());
            }
            return PlayerSearchList;
        }

        public PlayerInf GetPlayerName(string universalplayerid)
        {
            PlayerInf Player = new PlayerInf();
            try
            {
                Player = ATILoyaltyLiteService.GetPlayerName(universalplayerid);
                logEvent(LogLevel.INFO, "Client Manager GetPlayerName execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerName :: " + ex.ToString());
            }
            return Player;
        }

        /// <summary>
        /// Methood to get the LockTypes
        /// </summary>
        /// <returns>
        /// List&lt;LockTypeInfo&gt;.
        /// </returns>

        public List<LockTypeInfo> getLockTypes()
        {
            List<LockTypeInfo> objLockList = new List<LockTypeInfo>();
            try
            {
                objLockList = ATILoyaltyLiteService.getLockTypes();
                logEvent(LogLevel.INFO, "Client Manager getLockTypes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getLockTypes :: " + ex.ToString());
            }
            return objLockList;

        }
        /// <summary>
        /// Method To Validate Decimal Numbers
        /// </summary>
        /// <param name="str">The string.</param>
        /// <returns>
        ///   <c>true</c> if [is text numeric] [the specified string]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsTextNumeric(string str)
        {
            try
            {
                decimal obj;
                string trStr = str.Trim();
                if (decimal.TryParse(trStr, out obj))
                {
                    if (obj == 0)
                    {
                        logEvent(LogLevel.INFO, "Client Manager IsTextNumeric execution not successful. Value parsed to 0.");
                        return false;
                    }
                    System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex("^-?[0-9]{0,7}(\\.[0-9]{0,2})?$");

                    logEvent(LogLevel.INFO, String.Format("Value parsed to a decimal. Value:{0} Value regex match:{1}", str, reg.IsMatch(trStr)));

                    return reg.IsMatch(trStr);
                }
                else
                {
                    logEvent(LogLevel.INFO, "Client Manager IsTextNumeric execution not successful. Value can not be parsed to a decimal. Value: " + str);
                    return false;
                }

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager IsTextNumeric :: " + ex.ToString());
                return false;
            }

        }

        /// <summary>
        /// Method to get the Property details
        /// </summary>
        /// <returns>
        /// List&lt;PropertyInfo&gt;.
        /// </returns>
        public List<PropertyInfo> getPropertyList()
        {
            List<PropertyInfo> PropertyList = new List<PropertyInfo>();
            try
            {
                PropertyList = ATILoyaltyLiteService.getPropertyList().ToList();
                logEvent(LogLevel.INFO, "Client Manager getPropertyList execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getPropertyList :: " + ex.ToString());
            }
            return PropertyList;
        }

        /// <summary>
        /// Retrieves the list of player flag related properties
        /// </summary>
        /// <param name="playerId">Passed in player ID of which we need to retrive list of related properties</param>
        /// <param name="playerFlagTypeName">Passed in player flag type for which we need the list of properties</param>
        /// <returns>Dataset of properties related to the passed in player and flag type name</returns>
        public static List<PropertyPlayerFlags> GetAllPlayerRelatedProperties(long playerID, string playerFlagTypeName)
        {
            var lstPropertyPlayerFlagInfo = new List<PropertyPlayerFlags>();
            try
            {
                var ds = ATILoyaltyLiteService.GetAllPlayerRelatedProperties(playerID, playerFlagTypeName);
                if (ds != null && ds.HasData(0))
                {
                    lstPropertyPlayerFlagInfo = ConversionHelper.ConvertDataTableToList<PropertyPlayerFlags>(ds.Tables[0]);
                    lstPropertyPlayerFlagInfo = lstPropertyPlayerFlagInfo.Where(x => x.Active).ToList();
                }
                logEvent(LogLevel.INFO, "Client Manager getPropertyList execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getPropertyList :: " + ex.ToString());
            }
            return lstPropertyPlayerFlagInfo;
        }

        /// <summary>
        /// Method to get the Tier info
        /// </summary>
        /// <param name="adGroupIds">The ad group ids.</param>
        /// <returns>
        /// List&lt;TierInfo&gt;.
        /// </returns>
        public List<TierInfo> ADGroupMaxTierAdjustmentAvailableTiers(string adGroupIds)
        {
            List<TierInfo> AvailableTierList = new List<TierInfo>();
            try
            {
                AvailableTierList = ATILoyaltyLiteService.ADGroupMaxTierAdjustmentAvailableTiers(adGroupIds);
                logEvent(LogLevel.INFO, "Client Manager ADGroupMaxTierAdjustmentAvailableTiers execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ADGroupMaxTierAdjustmentAvailableTiers :: " + ex.ToString());
            }
            return AvailableTierList;
        }

        /// <summary>
        /// Method to get the Tier info
        /// </summary>
        /// <param name="objTier">The object tier.</param>
        /// <returns>
        /// List&lt;TierInfo&gt;.
        /// </returns>
        public List<TierInfo> getTierList(TierInfo objTier)
        {
            List<TierInfo> TierList = new List<TierInfo>();
            try
            {
                TierList = ATILoyaltyLiteService.getTierList(objTier).ToList();
                logEvent(LogLevel.INFO, "Client Manager getTierList execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getTierList :: " + ex.ToString());
            }
            return TierList;
        }

        /// <summary>
        /// Method to get the Host details
        /// </summary>
        /// <returns>
        /// List&lt;ExecHostInfo&gt;.
        /// </returns>
        public List<ExecHostInfo> getExecHostList()
        {
            List<ExecHostInfo> ExecHostList = new List<ExecHostInfo>();
            try
            {
                ExecHostList =
                    ATILoyaltyLiteService.getExecHostList().ToList();
                logEvent(LogLevel.INFO, "Client Manager getExecHostList execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getExecHostList :: " + ex.ToString());
            }
            return ExecHostList;
        }

        public string PostPromoAdjustment(PromoAdjustmentRequestMessage requestMessage)
        {
            string res = string.Empty;
            try
            {
                res = ATILoyaltyLiteService.PostPromoAdjustment(LoggedInUserId, requestMessage);
                logEvent(LogLevel.INFO, string.Format(ADJUST_BUCKET_BALANCE_EXEC_SUCCESSFULL, nameof(PostPromoAdjustment)));
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager  {nameof(PostPromoAdjustment)} :: " + ex.ToString());
            }
            return res;
        }

        public string PostAdjustment(AdjustmentRequestMessage requestMessage)
        {
            string res = string.Empty;
            try
            {
                res = ATILoyaltyLiteService.PostAdjustment(LoggedInUserId, requestMessage);
                logEvent(LogLevel.INFO, string.Format(ADJUST_BUCKET_BALANCE_EXEC_SUCCESSFULL, nameof(PostAdjustment)));
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager  {nameof(PostAdjustment)} :: " + ex.ToString());
            }
            return res;
        }

        /// <summary>
        /// Method to get the account details
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="UniversalPlayerId">The universal player identifier.</param>
        /// <param name="ignoreCorporateRewardRestriction">if set to <c>true</c> [ignore corporate reward restriction].</param>
        /// <returns>
        /// AccountDetailsInfo.
        /// </returns>
        public AccountDetailsInfo getAccountDetails(string PlayerId, string UniversalPlayerId, bool ignoreCorporateRewardRestriction = false)
        {
            try
            {
                accountDetails = ATILoyaltyLiteService.getAccountDetails(PlayerId, UniversalPlayerId, PropertyID, ignoreCorporateRewardRestriction);
                if (accountDetails == null)
                {
                    logEvent(LogLevel.INFO, "Client Manager getAccountDetails accountDetails null.");
                }
                else
                {
                    if (!ViewDiscreetPlayerEnabled)
                    {
                        if (accountDetails.DiscreetPlayer)
                        {
                            accountDetails = new AccountDetailsInfo();
                            logEvent(LogLevel.INFO, "Player is a discreet player. Not returning account details.");
                        }
                        else
                        {
                            if (accountDetails.Linkplayers != null)
                            {
                                int count = accountDetails.Linkplayers.RemoveAll(a => a.DiscreetPlayer == true);
                                logEvent(LogLevel.INFO, String.Format("Found '{0}' linked discreet player/s. Not returning linked player info.", count));
                            }
                            else
                            {
                                logEvent(LogLevel.INFO, String.Format("Found '{0}' linked discreet player/s.", 0));
                            }
                        }
                    }
                }

                logEvent(LogLevel.INFO, "Client Manager getAccountDetails execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getAccountDetails :: " + ex.ToString());
            }
            return accountDetails;
        }

        /// <summary>
        /// Method to get the status types
        /// </summary>
        /// <returns>
        /// List&lt;StatusInfo&gt;.
        /// </returns>
        public List<StatusInfo> getStatusTypes()
        {
            List<StatusInfo> StatusTypes = new List<StatusInfo>();
            try
            {
                StatusTypes = ATILoyaltyLiteService.getStatusTypes().ToList();
                logEvent(LogLevel.INFO, "Client Manager getStatusTypes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getStatusTypes :: " + ex.ToString());
            }
            return StatusTypes;
        }

        public DuplicateEnrollmentCriteria getDuplicateEnrollmentCriteria()
        {
            DuplicateEnrollmentCriteria enrollmentCriteria = new DuplicateEnrollmentCriteria();
            try
            {
                enrollmentCriteria = ATILoyaltyLiteService.getDuplicateEnrollmentCriteria();
                logEvent(LogLevel.INFO, "Client Manager getDuplicateEnrollmentCriteria execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getDuplicateEnrollmentCriteria :: " + ex.Message);
            }
            return enrollmentCriteria;
        }

        /// <summary>
        /// Method to get the reason codes
        /// </summary>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public List<ReasonCodeInfo> getReasonCodes()
        {
            List<ReasonCodeInfo> ReasonCodes = new List<ReasonCodeInfo>();
            try
            {
                ReasonCodes = ATILoyaltyLiteService.getReasonCodes().ToList();
                logEvent(LogLevel.INFO, "Client Manager getReasonCodes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getReasonCodes :: " + ex.ToString());
            }
            return ReasonCodes;
        }

        /// <summary>
        /// Method to get the override types
        /// </summary>
        /// <returns>
        /// List&lt;OverrideTypeInfo&gt;.
        /// </returns>
        public List<OverrideTypeInfo> getOverrideTypes()
        {
            List<OverrideTypeInfo> OverrideTypes = new List<OverrideTypeInfo>();
            try
            {
                OverrideTypes = ATILoyaltyLiteService.GetOverrideTypes().ToList();
                logEvent(LogLevel.INFO, "Client Manager GetOverrideTypes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetOverrideTypes :: " + ex.ToString());
            }
            return OverrideTypes;
        }

        /// <summary>
        /// Gets all ati screen definition.
        /// </summary>
        /// <returns>
        /// List&lt;ATIScreenDef&gt;.
        /// </returns>
        public List<ATIScreenDef> getAllATIScreenDef()
        {
            List<ATIScreenDef> aTIScreenDefinitions = new List<ATIScreenDef>();
            try
            {
                aTIScreenDefinitions = ATILoyaltyLiteService.getAllATIScreenDef().ToList();
                logEvent(LogLevel.INFO, "Client Manager getAllATIScreenDef execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getAllATIScreenDef :: " + ex.ToString());
            }
            return aTIScreenDefinitions;
        }

        /// <summary>
        /// Gets the bucket display name definition.
        /// </summary>
        /// <returns>
        /// List&lt;BucketDisplayName&gt;.
        /// </returns>
        public List<BucketDisplayName> getBucketDisplayNameDef()
        {
            List<BucketDisplayName> bucketDisplayNameDefinitions = new List<BucketDisplayName>();
            try
            {
                bucketDisplayNameDefinitions = ATILoyaltyLiteService.GetBucketDisplayName().ToList();
                logEvent(LogLevel.INFO, "Client Manager getBucketDisplayNameDef execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getBucketDisplayNameDef :: " + ex.ToString());
            }
            return bucketDisplayNameDefinitions;
        }

        public List<BucketViewInfo> GetAllBucketViews()
        {
            List<BucketViewInfo> result = new List<BucketViewInfo>();
            try
            {
                result = ATILoyaltyLiteService.GetAllBucketViews(LoggedInUserId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetAllBucketViews :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Gets the display name of the tier.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public string getTierDisplayName()
        {
            string tierDisplayName = string.Empty;
            try
            {
                tierDisplayName = ATILoyaltyLiteService.getTierDisplayName();
                logEvent(LogLevel.INFO, "Client Manager getTierDisplayName execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getTierDisplayName :: " + ex.ToString());
            }
            return tierDisplayName;
        }

        /// <summary>
        /// Method to get the reason codes for AdjustPlayerStatus
        /// </summary>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public List<ReasonCodeInfo> getReasonAdjust()
        {
            List<ReasonCodeInfo> ReasonCodes = new List<ReasonCodeInfo>();
            try
            {
                ReasonCodes = ATILoyaltyLiteService.getReasonAdjust().ToList();
                logEvent(LogLevel.INFO, "Client Manager getReasonAdjust execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getReasonAdjust :: " + ex.ToString());
            }
            return ReasonCodes;
        }


        /// <summary>
        /// Method to adjust the player status
        /// </summary>
        /// <param name="objstatus">The objstatus.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public DataSet adjustPlayerStatus(StatusInfo objstatus)
        {
            DataSet PlayerStatus = new DataSet();
            try
            {
                PlayerStatus = ATILoyaltyLiteService.adjustPlayerStatus(objstatus);
                logEvent(LogLevel.INFO, "Client Manager adjustPlayerStatus execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager adjustPlayerStatus :: " + ex.ToString());
            }
            return PlayerStatus;
        }

        /// <summary>
        /// Method to adjust the status point
        /// </summary>
        /// <param name="objStatus">The object status.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool adjustStatusPoints(StatusPointInfo objStatus)
        {
            bool StatusPoints = false;
            try
            {
                StatusPoints = ATILoyaltyLiteService.adjustStatusPoints(objStatus);
                logEvent(LogLevel.INFO, "Client Manager adjustStatusPoints execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager adjustStatusPoints :: " + ex.ToString());
            }
            return StatusPoints;
        }

        /// <summary>
        /// Insertcompleteds this instance.
        /// </summary>
        public static void Insertcompleted()
        {
            try
            {
                if (InsertCompleted != null)
                    InsertCompleted(new object(), new EventArgs());
                logEvent(LogLevel.INFO, "Client Manager Insertcompleted execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager Insertcompleted :: " + ex.ToString());
            }
        }

        /// <summary>
        /// Confirms this instance.
        /// </summary>
        public static void confirm()
        {
            try
            {

                if (Confirm != null)
                    Confirm(new object(), new EventArgs());
                logEvent(LogLevel.INFO, "Client Manager confirm execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager confirm :: " + ex.ToString());
            }
        }

        /// <summary>
        /// Manuals the screen scrap.
        /// </summary>
        /// <param name="Dict">The dictionary.</param>
        public void manualScreenScrap(Dictionary<string, string> Dict)
        {
            try
            {

                if (ManualScreenScrap != null)
                    ManualScreenScrap(Dict);
                logEvent(LogLevel.INFO, "Client Manager manualScreenScrap execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager manualScreenScrap :: " + ex.ToString());
            }
        }
        /// <summary>
        /// Manuals the screen scrap error.
        /// </summary>
        public void manualScreenScrapError()
        {
            try
            {

                if (ManualScreenScrapError != null)
                    ManualScreenScrapError(new object(), new EventArgs());
                logEvent(LogLevel.INFO, "Client Manager manualScreenScrapError execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager manualScreenScrapError :: " + ex.ToString());
            }
        }

        /// <summary>
        /// Method to adjust the link player
        /// </summary>
        /// <param name="objLinkinfo">The object linkinfo.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public DataSet AdjustPlayerLinking(LinkInfo objLinkinfo, OverRideType overrideType)
        {
            DataSet dsPlayersToForward = new DataSet();
            try
            {
                dsPlayersToForward = ATILoyaltyLiteService.AdjustPlayerLinking(objLinkinfo, (ATI.Loyalty.Lite.Entity.Enum.OverRideType)overrideType);
                logEvent(LogLevel.INFO, "Client Manager AdjustPlayerLinking execution successful.");
            }
            catch (Exception ex)
            {
                dsPlayersToForward = null;
                logEvent(LogLevel.ERROR, "Error in Client Manager AdjustPlayerLinking :: " + ex.ToString());
            }
            return dsPlayersToForward;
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
            try
            {
                ATILoyaltyLiteService.ProcessTierEvaluation(playerId, propertyId, bucketId, isDemoteOnRecalc);
                logEvent(LogLevel.INFO, "Client Manager ProcessTierEvaluation execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ProcessTierEvaluation :: " + ex.ToString());
            }
        }

        /// <summary>
        /// Method to get the status history
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// List&lt;StatusHistoryInfo&gt;.
        /// </returns>
        public List<StatusHistoryInfo> getStatusHistory(long PlayerID)
        {
            List<StatusHistoryInfo> StatusHistory = new List<StatusHistoryInfo>();
            try
            {
                StatusHistory = ATILoyaltyLiteService.getStatusHistory(PlayerID).ToList();
                logEvent(LogLevel.INFO, "Client Manager getStatusHistory execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getStatusHistory :: " + ex.ToString());
            }
            return StatusHistory;
        }

        /// <summary>
        /// Method to get the Status point earnings
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>
        /// List&lt;StatusPoint&gt;.
        /// </returns>
        public List<StatusPoint> getStatusPointEarnings(long PlayerID, long? propertyId)
        {
            List<StatusPoint> StatusPointEarnings = new List<StatusPoint>();
            try
            {
                StatusPointEarnings = ATILoyaltyLiteService.getStatusPointEarnings(PlayerID, propertyId).ToList();
                logEvent(LogLevel.INFO, "Client Manager getStatusPointEarnings execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getStatusPointEarnings :: " + ex.ToString());
            }
            return StatusPointEarnings;
        }

        /// <summary>
        /// Method to get the Status point earnings
        /// </summary>
        /// <returns>
        /// List&lt;PropertyInfo&gt;.
        /// </returns>
        public List<PropertyInfo> GetProperties(string propertyIds, bool isGlobal = false)
        {
            List<PropertyInfo> PropertyList = new List<PropertyInfo>();
            try
            {
                PropertyList = ATILoyaltyLiteService.GetProperties(propertyIds, isGlobal);
                logEvent(LogLevel.INFO, "Client Manager getPropertyListTierPoint execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getPropertyListTierPoint :: " + ex.ToString());
            }
            return PropertyList;
        }


        /// <summary>
        /// Method to retrieve the States
        /// </summary>
        /// <param name="countryCodeId">The country code identifier.</param>
        /// <returns>
        /// List&lt;StateDetails&gt;.
        /// </returns>
        public List<StateDetails> getStates(long? countryCodeId)
        {
            List<StateDetails> objStates = new List<StateDetails>();
            try
            {
                objStates = ATILoyaltyLiteService.getStates(countryCodeId).OrderBy(s=>s.StateCodeDesc).ToList();
                logEvent(LogLevel.INFO, "Client Manager getStates execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getStates :: " + ex.ToString());
            }
            return objStates;
        }
        /// <summary>
        /// Method to get all SideCar messages
        /// </summary>
        /// <returns>
        /// List&lt;AppMessages&gt;.
        /// </returns>
        public List<AppMessages> getMessages()
        {

            List<AppMessages> objAppMessages = new List<AppMessages>();
            try
            {
                objAppMessages = ATILoyaltyLiteService.getMessages();
                logEvent(LogLevel.INFO, "Client Manager getMessages execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getMessages :: " + ex.ToString());
            }
            return objAppMessages;

        }

        /// <summary>
        /// Logouts this instance.
        /// </summary>
        public static void Logout()
        {
            try
            {
                objPlayerSearch = new PlayerSearch();
                accountDetails = new AccountDetailsInfo();
                logEvent(LogLevel.INFO, "Client Manager Logout execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager Logout :: " + ex.ToString());
            }
        }



        /// <summary>
        /// Gets the sreen definitions.
        /// </summary>
        /// <returns>
        /// List&lt;PageInfo&gt;.
        /// </returns>
        public static List<PageInfo> getSreenDefinitions()
        {
            List<PageInfo> objPageInfoList = null;
            string spname = "UC_X_ACSCScreenDef_getActive";
            try
            {
                objPageInfoList = ATILoyaltyLiteService.getSreenDefinitions(spname);
                logEvent(LogLevel.INFO, "Client Manager getSreenDefinitions execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getSreenDefinitions :: " + ex.ToString());
            }
            return objPageInfoList;
        }

        /// <summary>
        /// Gets the manual sreen data.
        /// </summary>
        /// <param name="objPageinfo">The object pageinfo.</param>
        public void getManualSreenData(List<PageInfo> objPageinfo)
        {
            Dictionary<string, string> ScreenDataDict = new Dictionary<string, string>();

            try
            {
                if (objScreenScrap == null)
                {
                    objScreenScrap = new ScreenScraperBL();
                }
                var ManualPageInfo = objPageinfo.Where(p => p.ScreenHandle == App.ScreenManualDef && p.AutomaticScraping == false);
                foreach (PageInfo _objPageinfo in ManualPageInfo)
                {
                    string Screendata = objScreenScrap.GetManualScreenData(_objPageinfo);
                    if (Screendata.Length > 9)
                    {
                        if (_objPageinfo.FieldName == "PlayerId")
                        {
                            string PlayerIdPart = string.Empty;
                            string PropCropPart = string.Empty;
                            if (!ATILoyaltyLiteService.getsinglepropertymode())
                            {

                                PropCropPart = Screendata.Substring(0, 2);
                                PlayerIdPart = Screendata.Substring(3);

                            }
                            else
                            {
                                PlayerIdPart = Screendata;
                                PropCropPart = ATILoyaltyLiteService.getcorpprop();

                            }
                            PlayerIdPart = PlayerIdPart.Trim();
                            PlayerIdPart = PlayerIdPart.PadLeft(9, '0');
                            Screendata = PropCropPart + PlayerIdPart;
                        }
                        ScreenDataDict.Add(_objPageinfo.FieldName, Screendata);
                    }
                }
                manualScreenScrap(ScreenDataDict);
                //logEvent(LogLevel.INFO, "Client Manager getManualScreendata execution successful.");
            }
            catch (Exception)
            {
                App.ScreenManualDef = string.Empty;
                //logEvent(LogLevel.INFO, "Client Manager getManualScreendata failed. "+ex.ToString());
            }

        }
        /// <summary>
        /// Gets the screendata.
        /// </summary>
        /// <param name="objPageinfo">The object pageinfo.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string getScreendata(List<PageInfo> objPageinfo)
        {

            string Screendata = string.Empty;
            try
            {
                if (objScreenScrap == null)
                {
                    objScreenScrap = new ScreenScraperBL();
                }
                List<PageInfo> _AutomaticPageInfo = objPageinfo.Where(p => p.AutomaticScraping == true).ToList<PageInfo>();
                Screendata = objScreenScrap.GetScreenData(_AutomaticPageInfo);
                if (Screendata.Length > 9)
                {
                    string PlayerIdPart = string.Empty;
                    string PropCropPart = string.Empty;
                    if (!ATILoyaltyLiteService.getsinglepropertymode())
                    {

                        PropCropPart = Screendata.Substring(0, 2);
                        PlayerIdPart = Screendata.Substring(3);

                    }
                    else
                    {
                        PlayerIdPart = Screendata;
                        PropCropPart = ATILoyaltyLiteService.getcorpprop();

                    }
                    PlayerIdPart = PlayerIdPart.Trim();
                    //logEvent(LogLevel.INFO, "PlayerIdPart : " + PlayerIdPart);
                    PlayerIdPart = PlayerIdPart.PadLeft(9, '0');
                    Screendata = PropCropPart + PlayerIdPart;
                }
                //logEvent(LogLevel.INFO, "Client Manager getScreendata execution successful.");
            }
            catch (Exception)
            {
                App.ScreenManualDef = string.Empty;
                //logEvent(LogLevel.ERROR, "Error in Client Manager getScreendata :: " + ex.ToString());
            }

            return Screendata;
        }
        /// <summary>
        /// Getsinglepropertymodes this instance.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool getsinglepropertymode()
        {
            bool singlepropertymode = true;
            try
            {
                singlepropertymode = ATILoyaltyLiteService.getsinglepropertymode();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getsinglepropertymode :: " + ex.ToString());
            }

            return singlepropertymode;
        }
        /// <summary>
        /// Gets the maximum comp qty.
        /// </summary>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public int getMaxCompQty()
        {
            int maxCompQty = 10;
            try
            {
                maxCompQty = ATILoyaltyLiteService.getMaxCompQty();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getMaxCompQty :: " + ex.ToString());
            }

            return maxCompQty;
        }
        /// <summary>
        /// Getcorpprops this instance.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public string getcorpprop()
        {
            string corpprop = "";
            try
            {
                corpprop = ATILoyaltyLiteService.getcorpprop();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getcorpprop :: " + ex.ToString());
            }

            return corpprop;
        }

        /// <summary>
        /// Gets the nine digit player identifier.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool getNineDigitPlayerId()
        {
            bool nineDigitPlayerId = true;
            try
            {
                nineDigitPlayerId = ATILoyaltyLiteService.getNineDigitPlayerId();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getcorpprop :: " + ex.ToString());
            }

            return nineDigitPlayerId;
        }

        /// <summary>
        /// Determines whether [is encore search enabled].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is encore search enabled]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEncoreSearchEnabled()
        {
            bool adjustUniversalPlayerIdLength = true;
            try
            {
                adjustUniversalPlayerIdLength = ATILoyaltyLiteService.IsEncoreSearchEnabled();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager IsEncoreSearchEnabled :: " + ex.ToString());
            }

            return adjustUniversalPlayerIdLength;
        }

        /// <summary>
        /// Determines whether [is hybrid CMS enabled].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is hybrid CMS enabled]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsHybridCMSEnabled()
        {
            bool adjustUniversalPlayerIdLength = true;
            try
            {
                adjustUniversalPlayerIdLength = ATILoyaltyLiteService.IsHybridCMSEnabled();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager IsEncoreSearchEnabled :: " + ex.ToString());
            }

            return adjustUniversalPlayerIdLength;
        }

        /// <summary>
        /// Gets the password exp notify period.
        /// </summary>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long getPwdExpNotifyPeriod()
        {
            long pwdExpNotifyPeriod = 0;
            try
            {
                pwdExpNotifyPeriod = ATILoyaltyLiteService.getPwdExpNotifyPeriod();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getcorpprop :: " + ex.ToString());
            }

            return pwdExpNotifyPeriod;
        }

        /// <summary>
        /// Connects the host.
        /// </summary>
        public static void ConnectHost()
        {
            try
            {
                if (objScreenScrap == null)
                {
                    objScreenScrap = new ScreenScraperBL();
                }
                Process P = new Process();
                Process[] processes = Process.GetProcessesByName(Win32Native.TARGET_WINDOW_CLASS);
                bool connectstatus = false;
                if (processes != null)
                {

                    if (processes.Length > 0 && App.AdjustScreenEnabled == false)
                    {
                        if (processes.Length == 1)
                        {
                            connectstatus = objScreenScrap.ConnectHost(App.AcscSessionID);
                            App.ScreenScrapEnabled = true;
                        }
                    }

                    logEvent(LogLevel.INFO, "Client Manager ConnectHost execution successful.");
                }
                App.AdjustScreenEnabled = connectstatus;
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ConnectHost :: " + ex.ToString());
            }
        }
        /// <summary>
        /// Dises the connect host.
        /// </summary>
        public static void DisConnectHost()
        {
            try
            {
                if (objScreenScrap == null)
                {
                    objScreenScrap = new ScreenScraperBL();
                }
                objScreenScrap.DisConnectHost();
                ClientManager.ClearSession();
                logEvent(LogLevel.INFO, "Client Manager DisConnectHost execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager DisConnectHost :: " + ex.ToString());
            }
        }

        private static void ClearSession()
        {
            ClientManager._allConfigs?.Clear();
            ClientManager._currencyCollection?.Clear();
            ClientManager._bucketInfoCollection?.Clear();
            ClientManager._defaultAndConsolidatedBucketViewInfoCollection?.Clear();
            ClientManager._bucketViewInfoCollection?.Clear();
            ClientManager._allBucketViews?.Clear();
        }

        /// <summary>
        /// The process
        /// </summary>
        /// <value>
        /// The process.
        /// </value>
        public Process process { get; set; } = new Process();


        /// <summary>
        /// Loads the process.
        /// </summary>
        /// <param name="hWndNewParent">The h WND new parent.</param>
        public void LoadProcess(IntPtr hWndNewParent)
        {
            try
            {
                Process P = new Process();
                P.StartInfo = new ProcessStartInfo();
                P.StartInfo.FileName = @"D:\demowpf\demowpf\bin\Debug\demowpf.exe";
                P.Start();
                process = P;
                if (process != null)
                {
                    App.MainWindow.AllowsTransparency = false;
                    process.WaitForInputIdle();
                    process.EnableRaisingEvents = true;
                    process.Exited += new EventHandler(ProcessExited);
                    System.Threading.Thread.Sleep(400);
                    Win32Native.childHandle = process.MainWindowHandle;
                    Win32Native.SetWindowPos(Win32Native.childHandle, 0, 40, 170, 0, 0, Win32Native.SWP_NOZORDER | Win32Native.SWP_NOSIZE | Win32Native.SWP_SHOWWINDOW);
                    UInt32 oldStyle = Win32Native.GetWindowLong(Win32Native.childHandle, Win32Native.GWL_STYLE);
                    Win32Native.SetWindowLong(Win32Native.childHandle, Win32Native.GWL_STYLE, (oldStyle | Win32Native.WS_CHILD));
                    Win32Native.SetParent(Win32Native.childHandle, hWndNewParent);
                }
                logEvent(LogLevel.INFO, "Client Manager LoadProcess(IntPtr hWndNewParent) execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager LoadProcess(IntPtr hWndNewParent) :: " + ex.ToString());
            }
        }

        /// <summary>
        /// Loads the process.
        /// </summary>
        public void LoadProcess()
        {
            try
            {
                Process P = new Process();
                Process[] processes = Process.GetProcessesByName(Win32Native.TARGET_WINDOW_CLASS);
                if (processes.Length > 0)
                {
                    process = processes[0];
                    if (process != null)
                    {

                        IntPtr hWnd = process.MainWindowHandle;
                        if (Win32Native.IsIconic(hWnd))
                        {
                            Win32Native.ShowWindowAsync(hWnd, Win32Native.SW_RESTORE);
                        }
                        Win32Native.SetForegroundWindow(hWnd);
                        App.ScreenScrapEnabled = true;
                    }
                }
                logEvent(LogLevel.INFO, "Client Manager LoadProcess() execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager LoadProcess() :: " + ex.ToString());
            }
        }

        /// <summary>
        /// Gets the timer interval.
        /// </summary>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public static int getTimerInterval()
        {
            int timerInterval = 5;
            try
            {
                timerInterval = ATILoyaltyLiteService.getTimerInterval();
                logEvent(LogLevel.INFO, "Client Manager getTimerInterval execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getTimerInterval :: " + ex.ToString());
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
                expirationDays = ATILoyaltyLiteService.getDefaultCommentExpiration();
                logEvent(LogLevel.INFO, "Client Manager getDefaultCommentExpiration execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getDefaultCommentExpiration :: " + ex.ToString());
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
            try
            {
                ReservationScreenName = ATILoyaltyLiteService.getReservationScreen();
            }
            catch (Exception)
            {
                App.ScreenManualDef = string.Empty;
            }
            return ReservationScreenName;
        }
        /// <summary>
        /// Processes the exited.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs" /> instance containing the event data.</param>
        private void ProcessExited(object sender, System.EventArgs e)
        {
            try
            {
                process = null;
                System.Windows.Application.Current.Shutdown(0);
                logEvent(LogLevel.INFO, "Client Manager ProcessExited execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ProcessExited :: " + ex.ToString());
            }

        }

        /// <summary>
        /// Logs the event.
        /// </summary>
        /// <param name="logLevel">The log level.</param>
        /// <param name="description">The description.</param>
        public static void logEvent(LogLevel logLevel, string description, [CallerMemberName] string callerMethodName = "", [CallerFilePath] string FiilePath = "", [CallerLineNumber] int lineNumber = 0)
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

        /// <summary>
        /// function to log the errors occoured during offer assignment 
        /// </summary>
        /// <param name="dsResult"></param>
        public static void LogPlayerOfferInsertErrors(DataSet dsResult)
        {
            long playerId = 0;
            long campaignId = 0;
            bool isDuplicateOffer = false;
            bool isSameCampaignOffer = false;
            string offerName = string.Empty;
            foreach (DataRow row in dsResult.Tables[0].Rows)
            {
                playerId = (long)row["PlayerID"];
                campaignId = (long)row["CampaignID"];
                isDuplicateOffer = (bool)row["DuplicateOffer"];
                isSameCampaignOffer = (bool)row["CampaignOffer"];
                offerName = (string)row["OfferName"];
                if (isDuplicateOffer)
                {
                    LoggingManager.WriteInfo(string.Format("For playerid:{0} Offer '{1}' can not be assigned as the same offer already exists.;", playerId, offerName));
                }
                else if (isSameCampaignOffer)
                {
                    LoggingManager.WriteInfo(string.Format("For playerid:{0} Offer '{1}' can not be assigned as another offer of campaginId {2} already exists.;", playerId, offerName, campaignId));
                }
            }
        }

        /// <summary>
        /// function to log the erros occoured while removing the offers.
        /// </summary>
        /// <param name="dsResult"></param>
        public static void LogPlayerOfferRemovalErrors(DataSet dsResult, long? offerId)
        {
            long playerId = 0;

            foreach (DataRow row in dsResult.Tables[0].Rows)
            {
                playerId = (long)row["PlayerID"];
                LoggingManager.WriteInfo(string.Format("For playerid:{0} Offer '{1}' can not be removed as the offer is either not active or offer is not assigned form the same source;", playerId, offerId));

            }
        }

        /// <summary>
        /// Method to log all errors
        /// </summary>
        /// <param name="objError">The object error.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public bool LogError(ErrorLogInfo objError)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// RetrieveReservationsChoiceCredits
        /// </summary>
        /// <param name="objrequest">The objrequest.</param>
        /// <returns>
        /// List&lt;RedeemRoomRates&gt;.
        /// </returns>
        public List<RedeemRoomRates> RetrieveReservationsChoiceCredits(RetrieveReservationDetails objrequest)
        {
            List<RedeemRoomRates> objRedeemRoomRates = new List<RedeemRoomRates>();
            try
            {
                objRedeemRoomRates = ATILoyaltyLiteService.RetrieveReservationsChoiceCredits(objrequest);
                logEvent(LogLevel.INFO, "Client Manager RetrieveReservationsChoiceCredits execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager RetrieveReservationsChoiceCredits :: " + ex.ToString());
            }
            return objRedeemRoomRates;

        }

        /// <summary>
        /// Reedems the choice credits confirm.
        /// </summary>
        /// <param name="reservation">The reservation.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool ReedemChoiceCreditsConfirm(string reservation, long PlayerID)
        {
            bool status = false;
            try
            {
                status = ATILoyaltyLiteService.RedeemChoiceCreditConfirm(reservation, PlayerID);
                logEvent(LogLevel.INFO, "Client Manager ReedemChoiceCreditsConfirm execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ReedemChoiceCreditsConfirm :: " + ex.ToString());
            }
            return status;

        }

        /// <summary>
        /// Gets the player information synchronize data.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>
        /// PlayerInfoSyncData.
        /// </returns>
        public PlayerInfoSyncData GetPlayerInformationSyncData(string universalPlayerId)
        {
            PlayerInfoSyncData data = null;

            try
            {
                data = ATILoyaltyLiteService.GetPlayerInformationSyncData(universalPlayerId);
                logEvent(LogLevel.INFO, "Client Manager GetPlayerInformationSyncData execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerInformationSyncData :: " + ex.ToString());
            }

            return data;
        }

        /// <summary>
        /// Gets the comment priority.
        /// </summary>
        /// <returns>
        /// List&lt;CommentPriority&gt;.
        /// </returns>
        public List<CommentPriority> GetCommentPriority()
        {
            List<CommentPriority> data = null;

            try
            {
                data = ATILoyaltyLiteService.GetCommentPriority();
                logEvent(LogLevel.INFO, "Client Manager GetCommentPriority execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetCommentPriority :: " + ex.ToString());
            }

            return data;
        }

        /// <summary>
        /// Gets the comment types.
        /// </summary>
        /// <returns>
        /// List&lt;CommentType&gt;.
        /// </returns>
        public List<CommentType> GetCommentTypes()
        {
            List<CommentType> data = null;

            try
            {
                data = ATILoyaltyLiteService.GetCommentTypes();
                logEvent(LogLevel.INFO, "Client Manager GetCommentTypes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetCommentTypes :: " + ex.ToString());
            }

            return data;
        }


        /// <summary>
        /// Gets the ad group department xref.
        /// </summary>
        /// <returns>
        /// List&lt;ADGroupDepartmentXref&gt;.
        /// </returns>
        public List<ADGroupDepartmentXref> GetADGroupDepartmentXref()
        {
            List<ADGroupDepartmentXref> data = null;

            try
            {
                data = ATILoyaltyLiteService.GetADGroupDepartmentXref(ClientManager.adGroupIDs);
                logEvent(LogLevel.INFO, "Client Manager GetADGroupDepartmentXref execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetADGroupDepartmentXref :: " + ex.ToString());
            }

            return data;
        }

        public bool RecoverIdVerified(long playerId)
        {
            try
            {
                return ATILoyaltyLiteService.RecoverIdVerified(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
                return true;
            }
        }

        public bool UpdateIdVerificationStatus(bool idVerified, long playerId)
        {
            try
            {
                return ATILoyaltyLiteService.UpdateIdVerificationStatus(idVerified, playerId, LoggedInUserId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
                return false;
            }
        }

        /// <summary>
        /// Gets the comment.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        /// List&lt;Comment&gt;.
        /// </returns>
        public List<Comment> GetComment(string playerID)
        {
            List<Comment> data = null;

            try
            {
                long playerIDInt = 0;
                if (long.TryParse(playerID, out playerIDInt))
                {
                    data = ATILoyaltyLiteService.GetComment(playerIDInt, ClientManager.adGroups, ClientManager.LogedInUser);

                    logEvent(LogLevel.INFO, "Client Manager GetADGroupDepartmentXref execution successful.");
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetADGroupDepartmentXref :: " + ex.ToString());
            }

            return data;
        }

        /// <summary>
        /// Inserts the comment.
        /// </summary>
        /// <param name="objComment">The object comment.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool InsertComment(Comment objComment)
        {
            bool result = false;
            try
            {

                result = ATILoyaltyLiteService.InsertComment(objComment, ClientManager.LoggedInUserId);

                logEvent(LogLevel.INFO, "Client Manager InsertComment execution successful.");

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertComment :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Inserts the comment entry.
        /// </summary>
        /// <param name="objCommentEntry">The object comment entry.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool InsertCommentEntry(CommentEntry objCommentEntry)
        {
            bool result = false;
            try
            {

                result = ATILoyaltyLiteService.InsertCommentEntry(objCommentEntry, ClientManager.LoggedInUserId);

                logEvent(LogLevel.INFO, "Client Manager InsertCommentEntry execution successful.");

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertComment :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Updates the comment.
        /// </summary>
        /// <param name="objComment">The object comment.</param>
        /// <param name="objCommentEntry">The object comment entry.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool UpdateComment(Comment objComment, CommentEntry objCommentEntry)
        {
            bool result = false;
            try
            {

                result = ATILoyaltyLiteService.UpdateComment(objComment, objCommentEntry, ClientManager.LoggedInUserId);

                logEvent(LogLevel.INFO, "Client Manager UpdateComment execution successful.");

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateComment :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Updates the comment entry.
        /// </summary>
        /// <param name="objCommentEntry">The object comment entry.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool UpdateCommentEntry(CommentEntry objCommentEntry)
        {
            bool result = false;
            try
            {

                result = ATILoyaltyLiteService.UpdateCommentEntry(objCommentEntry, ClientManager.LoggedInUserId);

                logEvent(LogLevel.INFO, "Client Manager UpdateComment execution successful.");

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateComment :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Inserts the comment audit log.
        /// </summary>
        /// <param name="commentAuditLog">The comment audit log.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool InsertCommentAuditLog(CommentAuditLog commentAuditLog)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteService.InsertCommentAuditLog(commentAuditLog);

                logEvent(LogLevel.INFO, "Client Manager InsertCommentAuditLog execution successful.");

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertCommentAuditLog :: " + ex.ToString());
            }

            return result;
        }




        /// <summary>
        /// Gets the player selected interest.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// List&lt;Entity.Interest&gt;.
        /// </returns>
        public List<ATI.Loyalty.Lite.Entity.Interest> GetPlayerSelectedInterest(string playerId)
        {
            List<ATI.Loyalty.Lite.Entity.Interest> data = null;

            try
            {
                int playerIDInt;
                if (int.TryParse(playerId, out playerIDInt))
                {
                    data = ATILoyaltyLiteService.GetPlayerSelectedInterest(playerIDInt);
                }
                logEvent(LogLevel.INFO, "Client Manager GetPlayerSelectedInterest execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerSelectedInterest :: " + ex.ToString());
            }

            return data;
        }

        /// <summary>
        /// Gets the player un selected interest.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// List&lt;Entity.Interest&gt;.
        /// </returns>
        public List<ATI.Loyalty.Lite.Entity.Interest> GetPlayerUnSelectedInterest(string playerId)
        {
            List<ATI.Loyalty.Lite.Entity.Interest> data = null;

            try
            {
                int playerIDInt;
                if (int.TryParse(playerId, out playerIDInt))
                {
                    data = ATILoyaltyLiteService.GetPlayerUnSelectedInterest(playerIDInt);
                }

                logEvent(LogLevel.INFO, "Client Manager GetPlayerUnSelectedInterest execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerUnSelectedInterest :: " + ex.ToString());
            }

            return data;
        }

        /// <summary>
        /// Saves the player interest.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="interestList">The interest list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool SavePlayerInterest(long playerID, string interestList, string updatedBy)
        {
            bool status = false;

            try
            {
                status = ATILoyaltyLiteService.InsertInterest_InsAndUpdate(playerID, interestList, updatedBy);
                logEvent(LogLevel.INFO, "Client Manager SavePlayerInterest execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager SavePlayerInterest :: " + ex.ToString());
            }

            return status;
        }

        /// <summary>
        /// Synchronizes the player.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="properties">The properties.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool SyncPlayer(string universalPlayerID, List<propertyIdDet> properties, int userId)
        {
            bool status = false;

            try
            {
                status = ATILoyaltyLiteService.SyncPlayer(universalPlayerID, properties, userId);
                logEvent(LogLevel.INFO, "Client Manager SyncPlayer execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager SyncPlayer :: " + ex.ToString());
            }

            return status;
        }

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
        public void SyncPlayerPin(string PlayerPin, long DefaultPropId, long playerId, string universalPlayerId, string transStation, string transEmployee, long propertyId, bool profileChanged, bool addressChanged, bool emailChanged, bool identChanged, bool stopChanged, bool phoneChanged, bool clubChanged)
        {
            try
            {
                ATILoyaltyLiteService.SyncPlayerPin(PlayerPin, DefaultPropId, playerId, universalPlayerId, transStation, transEmployee, propertyId, profileChanged, addressChanged, emailChanged, identChanged, stopChanged, phoneChanged, clubChanged, LoggedInUserId);
                logEvent(LogLevel.INFO, "Client Manager SyncPlayerPin execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager SyncPlayerPin :: " + ex.ToString());
            }
        }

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
        public void SyncPlayerAfterUpdate(long playerId, string universalPlayerId, string transStation, string transEmployee, long propertyId, bool profileChanged, bool addressChanged, bool emailChanged, bool identChanged, bool stopChanged, bool phoneChanged, bool clubChanged)
        {
            try
            {
                ATILoyaltyLiteService.SyncPlayerAfterUpdate(playerId, universalPlayerId, transStation, transEmployee, propertyId, profileChanged, addressChanged, emailChanged, identChanged, stopChanged, phoneChanged, clubChanged, LoggedInUserId);
                logEvent(LogLevel.INFO, "Client Manager SyncPlayerAfterUpdate execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager SyncPlayer :: " + ex.ToString());
            }
        }

        /// <summary>
        /// Gets the push enrollment data.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>
        /// PushEnrollmentData.
        /// </returns>
        public PushEnrollmentData GetPushEnrollmentData(string universalPlayerId)
        {
            PushEnrollmentData data = null;

            try
            {
                data = ATILoyaltyLiteService.GetDeliveryEnrollmentData(universalPlayerId);
                logEvent(LogLevel.INFO, "Client Manager GetPushEnrollmentData execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPushEnrollmentData :: " + ex.ToString());
            }

            return data;
        }

        /// <summary>
        /// Pushes the enrollment.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="property">The property.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public void PushEnrollment(string universalPlayerID, string playerIdString, List<propertyIdDet> properties)
        {
            try
            {
                long.TryParse(playerIdString, out long playerId);

                ATILoyaltyLiteService.PushEnrollment(universalPlayerID, playerId, properties, ClientManager.LoggedInUserId);
                logEvent(LogLevel.INFO, "Client Manager PushEnrollment execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager PushEnrollment :: " + ex.ToString());
            }
        }
        public void AddUserPlayerTransactionLog(string propertyIds, long playerId)
        {
            try
            {
                var userTransactionLogDetail = new List<Ati.Buckets.Models.TVParameters.UserTransactionLogDetail>()
                {
                    new Ati.Buckets.Models.TVParameters.UserTransactionLogDetail()
                    {
                        FieldName = "Push Player",
                        From = string.Empty,
                        PlayerId = playerId,
                        To =$"Property Id(s): {propertyIds}"
                    }
            };

                int weekNo = GetWeekNo();
                long userTransactionTypeLogId = ATILoyaltyLiteService.GetUserTransactionLogTypeId("Push Player Enrollment- Update");
                ATILoyaltyLiteService.AddUserPlayerTransactionLog(userTransactionTypeLogId, ClientManager.PropertyID, weekNo, userTransactionLogDetail, ClientManager.LogedInUser);

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager AddUserPlayerTransactionLog :: " + ex.ToString());
            }
        }

        private int GetWeekNo()
        {
            CultureInfo cul = CultureInfo.CurrentCulture;

            return cul.Calendar.GetWeekOfYear(
                DateTime.Now,
                CalendarWeekRule.FirstDay,
                DayOfWeek.Monday);
        }

        /// <summary>
        /// Gets the player hosts by player identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// List&lt;PlayerHost&gt;.
        /// </returns>
        public List<PlayerHost> GetPlayerHostsByPlayerId(long playerId)
        {
            IEnumerable<PlayerHost> result = new List<PlayerHost>();
            try
            {
                result = ATILoyaltyLiteService.GetPlayerHostsByPlayerId(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerHostsByPlayerId :: " + ex.ToString());
            }
            return result.ToList();
        }

        /// <summary>
        /// Saving Player's primary host per host type
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="userId"></param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="playerHosts"></param>
        /// <returns></returns>
        public long PlayerHostDetail_Primary_Update(long playerId, string userId, long? sourcePropertyID, List<PlayerHost> playerHosts)
        {
            long resultId = 0;
            try
            {
                resultId = ATILoyaltyLiteService.PlayerHostDetail_Primary_Update(playerId, userId, sourcePropertyID, playerHosts);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager PlayerHostDetail_Primary_Update :: " + ex.ToString());
            }
            return resultId;
        }

        /// <summary>
        /// Gets the hotel stay.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public List<HotelStay> GetHotelStay(long playerId)
        {
            List<HotelStay> result = new List<HotelStay>();
            try
            {
                result = ATILoyaltyLiteService.GetHotelStay(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetHotelStay :: " + ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Gets the player host detail by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// PlayerHostDetail.
        /// </returns>
        public PlayerHostDetail GetPlayerHostDetailById(long id)
        {
            PlayerHostDetail result = new PlayerHostDetail();
            try
            {
                result = ATILoyaltyLiteService.GetPlayerHostDetailById(id);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerHostDetailById :: " + ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Gets the player comp transactions.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// List&lt;ChoiceCompTransactions&gt;.
        /// </returns>
        public List<Ati.Buckets.Models.BO.PlayerCompTransaction> GetPlayerCompTransactions(long playerId, PlayerTransactionSearchOption playerTransactionSearchOption)
        {
            List<Ati.Buckets.Models.BO.PlayerCompTransaction> result = new List<Ati.Buckets.Models.BO.PlayerCompTransaction>();
            try
            {
                result = ATILoyaltyLiteService.GetPlayerCompTransactions(playerId, LoggedInUserId, playerTransactionSearchOption);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerTransactions :: " + ex.ToString());
            }

            return result;
        }

        public List<Ati.Buckets.Models.BO.PlayerNonCompTransaction> GetPlayerNonCompTransactions(long playerId, PlayerTransactionSearchOption playerTransactionSearchOption)
        {
            List<Ati.Buckets.Models.BO.PlayerNonCompTransaction> result = new List<Ati.Buckets.Models.BO.PlayerNonCompTransaction>();
            try
            {
                result = ATILoyaltyLiteService.GetPlayerNonCompTransactions(playerId, LoggedInUserId, playerTransactionSearchOption);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerTransactions :: " + ex.ToString());
            }

            return result;
        }

        public Ati.Buckets.Models.BO.PlayerCompTransactionDetail GetPlayerCompTransactionsDetail(long transactionId)
        {
            Ati.Buckets.Models.BO.PlayerCompTransactionDetail result = new Ati.Buckets.Models.BO.PlayerCompTransactionDetail();
            try
            {
                result = ATILoyaltyLiteService.GetPlayerCompTransactionsDetail(transactionId, LoggedInUserId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerCompTransactionsDetail :: " + ex.ToString());
            }

            return result;
        }

        public Ati.Buckets.Models.BO.PlayerNonCompTransactionDetail GetPlayerNonCompTransactionsDetail(long transactionId)
        {
            Ati.Buckets.Models.BO.PlayerNonCompTransactionDetail result = new Ati.Buckets.Models.BO.PlayerNonCompTransactionDetail();
            try
            {
                result = ATILoyaltyLiteService.GetPlayerNonCompTransactionsDetail(transactionId, LoggedInUserId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerNonCompTransactionsDetail :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Gets the merge survivor.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// PlayerSurvivorInfo.
        /// </returns>
        public PlayerSurvivorInfo GetMergeSurvivor(long playerId)
        {
            PlayerSurvivorInfo result = null;
            try
            {
                result = ATILoyaltyLiteService.GetMergeSurvivor(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetMergeSurvivor :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Gets the player promotions.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>
        /// List&lt;PlayerPromotion&gt;.
        /// </returns>
        public List<PlayerPromotion> GetPlayerPromotions(string universalPlayerId)
        {
            List<PlayerPromotion> result = new List<PlayerPromotion>();

            try
            {
                result = ATILoyaltyLiteService.GetPlayerPromotions(universalPlayerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerPromotions :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Gets the promotion event.
        /// </summary>
        /// <param name="promotionid">The promotionid.</param>
        /// <param name="promotionTypeId">The promotion type identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>
        /// List&lt;PromotionEvent&gt;.
        /// </returns>
        public List<PromotionEvent> GetPromotionEvent(int promotionid, int promotionTypeId, string universalPlayerId)
        {
            List<PromotionEvent> result = new List<PromotionEvent>();

            try
            {
                if (promotionTypeId == 1)
                {
                    result = ATILoyaltyLiteService.GetPromotionEventPickX(promotionid, universalPlayerId);
                }
                else if (promotionTypeId == 5)
                {
                    result = ATILoyaltyLiteService.GetPromotionEventAchiever(promotionid, universalPlayerId);
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPromotionEvent :: " + ex.ToString());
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
        public List<PromotionEventPrize> GetPromotionEventAchieverPrize(long promotionEventId, long playerId)
        {
            List<PromotionEventPrize> result = new List<PromotionEventPrize>();

            try
            {
                result = ATILoyaltyLiteService.GetPromotionEventAchieverPrize(promotionEventId, playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPromotionEventAchieverPrize :: " + ex.ToString());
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
        public List<PromotionEventPrizeCriteria> GetPromotionEventAchieverPrizeCriteria(long promotionEventPrizeId, long playerId)
        {
            List<PromotionEventPrizeCriteria> result = new List<PromotionEventPrizeCriteria>();

            try
            {
                result = ATILoyaltyLiteService.GetPromotionEventAchieverPrizeCriteria(promotionEventPrizeId, playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPromotionEventAchieverPrizeCriteria :: " + ex.ToString());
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
        public PromotionEventEntriesDetail GetPromotionEventEntriesDetail(int promotionEventId, long playerId)
        {
            PromotionEventEntriesDetail result = new PromotionEventEntriesDetail();

            try
            {
                result = ATILoyaltyLiteService.GetPromotionEventEntriesDetail(promotionEventId, playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPromotionEventEntriesDetail :: " + ex.ToString());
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
        public List<PlayerPromotion> GetAvailableUnAssignedPromotions(int playerId)
        {
            List<PlayerPromotion> result = new List<PlayerPromotion>();

            try
            {
                result = ATILoyaltyLiteService.GetAvailableUnAssignedPromotions(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPromotionEvent :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Method to get add player to promotion reason codes
        /// </summary>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public List<ReasonCodeInfo> getPlayerPromotionsReasonCodes()
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                objReasonCodeInfo = ATILoyaltyLiteService.GetPlayerPromotionsReasonCodes();
                logEvent(LogLevel.INFO, "Client Manager getPlayerPromotionsReasonCodes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getPlayerPromotionsReasonCodes :: " + ex.ToString());
            }


            return objReasonCodeInfo;
        }

        /// <summary>
        /// Adds the promotion to player.
        /// </summary>
        /// <param name="playerPromotion">The player promotion.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool addPromotionToPlayer(PlayerPromotion playerPromotion)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteService.AddPromotionToPlayer(playerPromotion);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager addPromotionToPlayer :: " + ex.ToString());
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
        public bool addPromotionEventToPlayer(PromotionEvent promotionEvent)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteService.AddPromotionEventToPlayer(promotionEvent);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager addPromotionToPlayer :: " + ex.ToString());
            }

            return returnValue;
        }

        /// <summary>
        /// Qualifies the player for award.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="prizeCriteriaXrefId">The prize criteria xref identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool QualifyPlayerForAward(long playerId, long prizeCriteriaXrefId, string source)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteService.QualifyPlayerForAward(playerId, prizeCriteriaXrefId, source);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager QualifyPlayerForAward :: " + ex.ToString());
            }

            return returnValue;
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
        public bool ActivateRemainingEntries(long playerId, int promotionEventId, string source)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteService.ActivateRemainingEntries(playerId, promotionEventId, source);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ActivateRemainingEntries :: " + ex.ToString());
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
        public bool AdjustActivatedEntries(long playerId, int promotionEventId, decimal amount, long propertyId, string comments, long reasonCodeId, string loggedInUser, bool isPasswordUsed)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteService.AdjustActivatedEntries(playerId, promotionEventId, amount, propertyId, comments, reasonCodeId, loggedInUser, isPasswordUsed);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager AdjustActivatedEntries :: " + ex.ToString());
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
        public bool AdjustAwardedEntries(long playerId, int promotionEventId, decimal amount, long propertyId, string comments, long reasonCodeId, string loggedInUser, bool isPasswordUsed)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteService.AdjustAwardedEntries(playerId, promotionEventId, amount, propertyId, comments, reasonCodeId, loggedInUser, isPasswordUsed);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager AdjustAwardedEntries :: " + ex.ToString());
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
        public string GetPickXEntryPrintTemplate(int promotionId)
        {
            string returnValue = null;

            try
            {
                returnValue = ATILoyaltyLiteService.GetPickXEntryPrintTemplate(promotionId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPickXEntryPrintTemplate :: " + ex.ToString());
            }

            return returnValue;
        }

        /// <summary>
        /// Records the printed pick x entries.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <param name="entryCount">The entry count.</param>
        /// <param name="action">The action.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool RecordPrintedPickXEntries(long playerId, int promotionId, int entryCount, string action, string loggedInUser)
        {
            bool returnValue = false;

            try
            {
                returnValue = ATILoyaltyLiteService.RecordPrintedPickXEntries(playerId, promotionId, entryCount, action, loggedInUser);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager RecordPrintedPickXEntries :: " + ex.ToString());
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the available un assigned promotion events.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <returns>
        /// List&lt;PromotionEvent&gt;.
        /// </returns>
        public List<PromotionEvent> GetAvailableUnAssignedPromotionEvents(long playerId, int promotionId)
        {
            List<PromotionEvent> result = new List<PromotionEvent>();

            try
            {
                result = ATILoyaltyLiteService.GetAvailableUnAssignedPromotionEvents(playerId, promotionId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetAvailableUnAssignedPromotionEvents :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Gets the player offers.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <param name="statusList">The status list.</param>
        /// <param name="DapOverride">The dap override.</param>
        /// <returns>
        /// List&lt;Offer&gt;.
        /// </returns>
        public List<Offer> GetPlayerOffers(long playerId, long defaultPropertyID, string propertyIds = null, string statusList = "1", string offerName = "", DateTime? validFromDate = null, DateTime? validToDate = null)
        {
            List<Offer> playerOffersList = new List<Offer>();
            try
            {
                playerOffersList = ATILoyaltyLiteService.GetPlayerOffers(playerId, string.IsNullOrEmpty(propertyIds) ? App.AssignedPropertyIDs : propertyIds, defaultPropertyID, statusList, offerName, validFromDate, validToDate);
                if (!playerOffersList.IsNullOrEmpty())
                {
                    playerOffersList.ForEach(ofr =>
                    {
                        ofr.AmountPresentation = this.GetFormatedOfferBalance(ofr.OfferType, ofr.Amount.GetValueOrDefault());
                        if (!ofr.Details.IsNullOrEmpty())
                        {
                            ofr.Details.ForEach(ofrD =>
                            {
                                ofrD.RedemptionAmountPresentation = this.GetFormatedOfferBalance(ofr.OfferType, ofrD.RedemptionAmount.GetValueOrDefault());
                                ofrD.RedemptionDateTime = (ofrD.RedemptionDateTime == DateTime.MinValue) ? ofrD.RedemptionDateTime : Convert.ToDateTime(ATI.Loyalty.Lite.Client.BusinessLogics.CommonBusiness.ConvertToLocalDateTime(ofrD.RedemptionDateTime));
                            });
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager GetPlayerOffers :: {ex.ToString()}");
            }

            return playerOffersList;
        }

        /// <summary>
        /// Gets all active offers not associated to player.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <returns>
        /// List&lt;Offer&gt;.
        /// </returns>
        public List<Offer> GetAllActiveOffersNotAssociatedToPlayer(long playerId, long defaultPropertyID, string propertyIds = null, string offerName = null, DateTime? fromDate = null, DateTime? toDate = null, bool? isPrivate = false, int skip = 0, int top = 1000)
        {
            List<Offer> allActiveOffers = new List<Offer>();

            try
            {
                allActiveOffers = ATILoyaltyLiteService.GetAllActiveOffersNotAssociatedToPlayer(playerId, string.IsNullOrEmpty(propertyIds) ? App.AssignedPropertyIDs : propertyIds, defaultPropertyID, offerName, fromDate, toDate, isPrivate, skip: skip, top: top);
                if (!allActiveOffers.IsNullOrEmpty())
                {
                    allActiveOffers.ForEach(ofr =>
                    {
                        ofr.AmountPresentation = this.GetFormatedOfferBalance(ofr.OfferType, ofr.Amount.GetValueOrDefault());
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager GetAllActiveOffersNotAssociatedToPlayer :: {ex.ToString()}");
            }
            return allActiveOffers;
        }

        /// <summary>
        /// Gets the offer details.
        /// </summary>
        /// <param name="OfferMasterId">The offer master identifier.</param>
        /// <param name="playerOfferId">The player offer identifier.</param>
        /// <returns>
        /// Offer.
        /// </returns>
        public Offer GetOfferDetails(long? OfferMasterId, long? playerOfferId)
        {
            Offer objOffer = new Offer();
            try
            {
                objOffer = ATILoyaltyLiteService.GetOfferDetails(OfferMasterId, playerOfferId, App.AssignedPropertyIDs);
                if(objOffer != null)
                {
                    objOffer.AmountPresentation = this.GetFormatedOfferBalance(objOffer.OfferType, objOffer.Amount.GetValueOrDefault());
                    objOffer.AvailableAmountPresentation = this.GetFormatedOfferBalance(objOffer.OfferType, objOffer.AvailableAmount.GetValueOrDefault());
                    objOffer.RedemptionAmountPresentation = this.GetFormatedOfferBalance(objOffer.OfferType, objOffer.RedemptionAmount.GetValueOrDefault());
                    objOffer.IssuedAmountPresentation = this.GetFormatedOfferBalance(objOffer.OfferType, objOffer.IssuedAmount.GetValueOrDefault());
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager GetAllActiveOffersNotAssociatedToPlayer :: {ex.ToString()}");
            }

            return objOffer;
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
        public long AssignOfferToPlayer(Offer offer, long playerId, long propertyId, string comments, long reasonCodeId, string loggedInUser, bool isPasswordUsed, string Source, long PropertyId, string AuthorizerId)
        {
            long result = 0;
            try
            {
                long totalMods;
                var config = ClientManager.AllConfigurations.FirstOrDefault(x => x.ConfigCode.Equals("LAWS_ENGINE_TOTAL_PLAYERMOD"));
                offer.PlayerModID = config != null && Int64.TryParse(config.ConfigValue1, out totalMods) ? playerId % totalMods : 0;
                result = ATILoyaltyLiteService.AssignOfferToPlayer(offer, playerId, propertyId, comments, reasonCodeId, loggedInUser, isPasswordUsed, Source, PropertyId, AuthorizerId, ClientManager.LoggedInUserId, ClientManager.HasDapOverridePermissionGranted);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager AssignOfferToPlayer :: " + ex.ToString());
            }

            return result;
        }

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
        public AssignedOffer AssignedOfferByBarcode(string barCode, long PlayerID, string UserID, long _lnPropId, string propertyIDs, bool hasAssignPrivateOfferPermission)
        {
            AssignedOffer result = new AssignedOffer();
            try
            {
                result = ATILoyaltyLiteService.AssignedOfferByBarcode(barCode, PlayerID, UserID, _lnPropId, propertyIDs, hasAssignPrivateOfferPermission);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager AssignedOfferByBarcode :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Gets the assign offers reason code.
        /// </summary>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public List<ReasonCodeInfo> GetAssignOffersReasonCode()
        {
            List<ReasonCodeInfo> result = new List<ReasonCodeInfo>();
            try
            {
                result = ATILoyaltyLiteService.getAssignOffersReasonCode();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getAssignOffersReasonCode :: " + ex.ToString());
            }

            return result;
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
            List<OfferRestrictions> restrictions = new List<OfferRestrictions>();
            try
            {
                restrictions = ATILoyaltyLiteService.GetOfferRestrictions(offerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetOfferRestrictions :: " + ex.ToString());
            }

            return restrictions;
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
        internal void RemovePlayerOffer(long playerOfferID, string loggedInUser, string Source, long PropertyId, string UserId, string AuthorizerId, DateTime TransactionDate, string offerType, long playerId, string comments, long? reasonCodeId, bool? isPasswordUsed)
        {
            try
            {
                ATILoyaltyLiteService.RemovePlayerOffer(playerOfferID, loggedInUser, Source, PropertyId, UserId, AuthorizerId, TransactionDate, offerType, ClientManager.LoggedInUserId, playerId, comments, reasonCodeId, isPasswordUsed);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager GetPlayerOptins :: {ex.ToString()}");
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
        /// <param name="passwordEntered">The password entered.</param>
        /// <param name="Source">The source.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="UserId">The user identifier.</param>
        /// <param name="AuthorizerId">The authorizer identifier.</param>
        /// <param name="TransactionDate">The transaction date.</param>
        internal void ReserverPlayerOffer(long playerOfferID, bool isReserve, string loggedInUser, string strComments, long playerId, long propertyId, long? reasonCodeId, bool? passwordEntered, string Source, long PropertyId, string UserId, string AuthorizerId, DateTime TransactionDate)
        {
            try
            {
                ATILoyaltyLiteService.ReserverPlayerOffer(playerOfferID, isReserve, loggedInUser, strComments, playerId, propertyId, reasonCodeId, passwordEntered, Source, PropertyId, UserId, AuthorizerId, TransactionDate);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ReserverPlayerOffer :: " + ex.ToString());
            }
        }

        /// <summary>
        /// Gets the player bucket awards.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="statusList">The status list.</param>
        /// <param name="DapOverride">The dap override.</param>
        /// <returns>
        /// List&lt;BucketAward&gt;.
        /// </returns>
        public List<BucketAward> GetPlayerBucketAwards(long playerId, string statusList = "A", bool? DapOverride = false, List<short> bucketViewId = null, List<int> propertyIds = null, string bucketAwardName = null)
        {
            List<BucketAward> playerBucketAwardList = new List<BucketAward>();
            try
            {
                playerBucketAwardList = ATILoyaltyLiteService.GetPlayerBucketAwards(playerId, statusList, DapOverride, bucketViewId, propertyIds, bucketAwardName);
                foreach (var bucketAward in playerBucketAwardList)
                {
                    if (bucketAward.STATUS.ToUpper() == "ACTIVE" || bucketAward.STATUS.ToUpper() == "REDEEMED" || bucketAward.STATUS.ToUpper() == "EXPIRED")
                    {
                        DataSet ds = ATILoyaltyLiteService.GetBucketAwardTransaction(bucketAward.ID.Value);
                        bucketAward.BucketAwardTransactions = GetBucketAwardTransactions(ds.Tables[0], bucketAward.BucketView);
                    }
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerBucketAwards :: " + ex.ToString());
            }

            return playerBucketAwardList;
        }

        private List<BucketAwardTransactions> GetBucketAwardTransactions(DataTable dataTable, string bucketViewName)
        {
            List<BucketAwardTransactions> transactions = new List<BucketAwardTransactions>();
            foreach (DataRow row in dataTable.Rows)
            {
                BucketAwardTransactions bucketAwardTransaction = new BucketAwardTransactions();
                bucketAwardTransaction.ID = Convert.ToInt64(row["ID"].ToString());
                bucketAwardTransaction.Amount = GetFormatedBalance(Convert.ToDecimal(row["Amount"]), bucketViewName);
                bucketAwardTransaction.EGM = Convert.ToBoolean(row["EGM"]);
                bucketAwardTransaction.GamingDate = Convert.ToDateTime(row["GamingDate"]);
                bucketAwardTransaction.Location = row["Location"].ToString();
                bucketAwardTransaction.PropertyName = row["PropertyName"].ToString();
                bucketAwardTransaction.TransactionDateTime = Convert.ToDateTime(row["TransactionDateTime"].ToString());
                transactions.Add(bucketAwardTransaction);
            }
            return transactions;
        }

        public DataSet GetBucketAwardTransaction(long bucketAwardId)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.GetBucketAwardTransaction(bucketAwardId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetBucketAwardTransaction :: " + ex.ToString());
            }

            return ds;
        }

        /// <summary>
        /// Voids the by bucket award identifier.
        /// </summary>
        /// <param name="BucketAwardId">The bucket award identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="defaultProperty">The default property.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public string VoidByBucketAwardId(long playerId, long BucketAwardId, long UpdatedBy, long defaultProperty)
        {
            string result = string.Empty;
            try
            {

                ATILoyaltyLiteService.VoidUploadedAwardBatch(null, BucketAwardId, UpdatedBy, ClientManager.PropertyID, ClientManager.HasDapOverridePermissionGranted);
                result = ATILoyaltyLiteService.USP_UC_X_BucketAward_VoidByBucketAwardId(BucketAwardId, UpdatedBy, defaultProperty, playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager VoidByBucketAwardId :: " + ex.ToString());
            }

            return result;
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
        public long usp_UC_PL_BucketAward_Insert(long bucketAwardTypeId, long playerId, int createdBy, long defaultProperty, DateTime? startDate, DateTime? endDate)
        {
            long result = -1;
            try
            {
                result = ATILoyaltyLiteService.usp_UC_PL_BucketAward_Insert(bucketAwardTypeId, playerId, createdBy, defaultProperty, startDate, endDate);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager VoidByBucketAwardId :: " + ex.ToString());
            }

            return result;
        }

        public string AddPlayerAward(long playerId, long bucketAwardId, int bucketViewId = 0)
        {
            string result = string.Empty;
            try
            {
                result = ATILoyaltyLiteService.AddPlayerAward(playerId, bucketAwardId, LoggedInUserId, ClientManager.PropertyID, ClientManager.HasDapOverridePermissionGranted, bucketViewId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager AddPlayerAward :: " + ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Gets the player bucket awards by identifier.
        /// </summary>
        /// <param name="BucketAwardId">The bucket award identifier.</param>
        /// <param name="bucketTransId">The bucket trans identifier.</param>
        /// <returns>
        /// List&lt;BucketAwardDetail&gt;.
        /// </returns>
        public List<BucketAwardDetail> GetPlayerBucketAwardsByID(long? BucketAwardId, long? bucketTransId)
        {
            List<BucketAwardDetail> playerBucketAwardList = new List<BucketAwardDetail>();
            try
            {
                playerBucketAwardList = ATILoyaltyLiteService.GetPlayerBucketAwardsByID(BucketAwardId, bucketTransId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerBucketAwards :: " + ex.ToString());
            }

            return playerBucketAwardList;
        }

        /// <summary>
        /// Gets the bucket award blackout by type identifier.
        /// </summary>
        /// <param name="BucketAwardBlackoutId">The bucket award blackout identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// List&lt;BucketAwardBlackoutDetail&gt;.
        /// </returns>
        public List<BucketAwardBlackoutDetail> GetBucketAwardBlackoutByTypeID(long BucketAwardBlackoutId, long PlayerID)
        {
            List<BucketAwardBlackoutDetail> bucketAwardBlackoutList = new List<BucketAwardBlackoutDetail>();
            try
            {
                bucketAwardBlackoutList = ATILoyaltyLiteService.GetBucketAwardBlackoutByTypeID(BucketAwardBlackoutId, PlayerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerBucketAwards :: " + ex.ToString());
            }

            return bucketAwardBlackoutList;
        }

        /// <summary>
        /// Gets the not assigned bucket award.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="statusList">The status list.</param>
        /// <returns>
        /// List&lt;BucketAward&gt;.
        /// </returns>
        public List<BucketAward> GetNotAssignedBucketAward(long playerId, string statusList = "A", List<short> bucketViewId = null, List<int> propertyIds = null, string bucketAwardName = null, bool? IsPrivate = null)
        {
            List<BucketAward> playerBucketAwardList = new List<BucketAward>();
            try
            {
                playerBucketAwardList = ATILoyaltyLiteService.GetNotAssignedBucketAward(playerId, statusList, bucketViewId, propertyIds, bucketAwardName, IsPrivate);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerBucketAwards :: " + ex.ToString());
            }

            return playerBucketAwardList;
        }

        /// <summary>
        /// Gets the link types.
        /// </summary>
        /// <returns>
        /// List&lt;LinkTypeInfo&gt;.
        /// </returns>
        public List<LinkTypeInfo> GetLinkTypes()
        {
            List<LinkTypeInfo> objLinkTypeInfo = new List<LinkTypeInfo>();
            try
            {
                objLinkTypeInfo = ATILoyaltyLiteService.getLinkTypes();
                logEvent(LogLevel.INFO, "Client Manager GetLinkTypes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetLinkTypes :: " + ex.ToString());
            }


            return objLinkTypeInfo;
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
        public List<string> VerifyPlayerLinking(long playerID, long linkedplayerID, long PlayerLinkType)
        {
            List<string> objLinkRule = new List<string>();
            try
            {
                objLinkRule = ATILoyaltyLiteService.VerifyPlayerLinking(playerID, linkedplayerID, PlayerLinkType);
                logEvent(LogLevel.INFO, "Client Manager VerifyPlayerLinking execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager VerifyPlayerLinking :: " + ex.ToString());
            }
            return objLinkRule;
        }

        /// <summary>
        /// Gets the ad group entry adjustment limits.
        /// </summary>
        /// <param name="adGroupIds">The ad group ids.</param>
        /// <returns>
        /// System.Decimal.
        /// </returns>
        public decimal GetADGroupEntryAdjustmentLimits(string adGroupIds)
        {
            decimal limit = 0;
            try
            {
                limit = ATILoyaltyLiteService.GetADGroupEntryAdjustmentLimits(adGroupIds);
                logEvent(LogLevel.INFO, "Client Manager GetADGroupEntryAdjustmentLimits execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetADGroupEntryAdjustmentLimits :: " + ex.ToString());
            }
            return limit;
        }

        /// <summary>
        /// Gets the player running balances.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="bucketTypeId">The bucket type identifier.</param>
        /// <returns>
        /// List&lt;RunningBalance&gt;.
        /// </returns>
        public List<Ati.Buckets.Models.BO.RunningBalance> GetPlayerRunningBalances(short bucketViewId, long playerId, DateTimeOffset? fromDTO, DateTimeOffset? toDTO)
        {
            List<Ati.Buckets.Models.BO.RunningBalance> balances = null;
            try
            {
                balances = ATILoyaltyLiteService.GetPlayerRunningBalances(bucketViewId, playerId, fromDTO, toDTO, LoggedInUserId);
                if (!balances.IsNullOrEmpty())
                {
                    foreach (var balance in balances)
                    {
                        balance.RunningBalanceDetails = ATILoyaltyLiteService.GetPlayerRunningBalanceDetails(bucketViewId, playerId, balance.GamingDate, LoggedInUserId);
                        if (balance.RunningBalanceDetails != null && balance.RunningBalanceDetails.Any())
                        {
                            balance.RunningBalanceDetails = balance.RunningBalanceDetails.OrderByDescending(x => x.TransactionDTO).ThenByDescending(x => x.TransactionId).ToList();
                        }
                    }
                }
                else
                {
                    balances = new List<BO.RunningBalance>();
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerRunningBalances :: " + ex.ToString());
            }
            return balances;
        }


        /// <summary>
        /// Gets the cash back earning history.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// List&lt;CashBackEarning&gt;.
        /// </returns>
        public List<CashBackEarning> GetCashBackEarningHistory(long PlayerID)
        {
            List<CashBackEarning> cashbackEarnings = null;
            try
            {
                cashbackEarnings = ATILoyaltyLiteService.GetCashBackEarningHistory(PlayerID);
                logEvent(LogLevel.INFO, "Client Manager GetCashBackEarningHistory execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetCashBackEarningHistory :: " + ex.ToString());
            }
            return cashbackEarnings;
        }

        /// <summary>
        /// Gets the outlet types.
        /// </summary>
        /// <returns>
        /// List&lt;TypeInfo&gt;.
        /// </returns>
        public List<ATI.Loyalty.Lite.Entity.TypeInfo> GetOutletTypes()
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> outlets = null;
            try
            {
                outlets = ATILoyaltyLiteService.GetOutletType(0);
                logEvent(LogLevel.INFO, "Client Manager GetOutletTypes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetOutletTypes :: " + ex.ToString());
            }
            return outlets;
        }

        /// <summary>
        /// Gets the comp items by outlet.
        /// </summary>
        /// <param name="CompTypeId">The comp type identifier.</param>
        /// <param name="ADGroupList">The ad group list.</param>
        /// <returns>
        /// List&lt;CompItemInfo&gt;.
        /// </returns>
        public List<CompItemInfo> GetCompItemsByOutlet(long CompTypeId, string ADGroupList)
        {
            List<CompItemInfo> compItems = null;
            try
            {
                compItems = ATILoyaltyLiteService.GetCompItemsByOutletType(CompTypeId, ADGroupList);
                logEvent(LogLevel.INFO, "Client Manager GetCompItemsByOutlet execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetCompItemsByOutlet :: " + ex.ToString());
            }
            return compItems;
        }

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
        public DataSet InsertCompDetails(long lnPlayerId, long lnPropId, long lnCompTransID, long lnOutletID, long lnCompItemID, decimal decCompAmount, decimal decCompGross, int intCompQuantity, string strCompStatus, DateTime dtTransactionDate, DateTime dtGamingDate, string strCompDesc, string strTransStation, decimal decPlayerCompBalance, string strCreatedBy, DateTime dtCreateddate, string strTransEmployee, long adGroupId)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.InsertCompDetails(lnPlayerId, lnPropId, lnCompTransID, lnOutletID, lnCompItemID, decCompAmount, decCompGross, intCompQuantity, strCompStatus, dtTransactionDate, dtGamingDate, strCompDesc, strTransStation, decPlayerCompBalance, strCreatedBy, dtCreateddate, strTransEmployee, adGroupId);

                logEvent(LogLevel.INFO, "Client Manager InsertCompDetails execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertCompDetails :: " + ex.ToString());
            }

            return ds;
        }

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
        public bool InsertCompDetailsAUDIT(long lnPlayerId, DateTime dtGamingDate, DateTime dtActualDateTime, string strPlayerCompID, string strAccountID, decimal decPlayerCompBalance, string strCompItemId, string strCompName, string strCompDesc, decimal decCompQuantity, decimal decCompGross, decimal decCompAmount, string strCompAutoRedeem, string strCompStatus)
        {
            bool retValue = false;

            try
            {
                retValue = ATILoyaltyLiteService.InsertCompDetailsAUDIT(lnPlayerId, dtGamingDate, dtActualDateTime, strPlayerCompID, strAccountID, decPlayerCompBalance, strCompItemId, strCompName, strCompDesc, decCompQuantity, decCompGross, decCompAmount, strCompAutoRedeem, strCompStatus);

                logEvent(LogLevel.INFO, "Client Manager InsertCompDetailsAUDIT execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertCompDetailsAUDIT :: " + ex.ToString());
            }

            return retValue;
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
        public int InsertCompIssuanceLog(long lnPlayerID, long lnPropertyID,
         long lnCompdetailID, string strIssuedBy, string strIssuedIP, string strSupervisor, string strSupervisorComments)
        {
            int retValue = 0;

            try
            {
                retValue = ATILoyaltyLiteService.InsertCompIssuanceLog(lnPlayerID, lnPropertyID, lnCompdetailID, strIssuedBy, strIssuedIP, strSupervisor, strSupervisorComments);

                logEvent(LogLevel.INFO, "Client Manager InsertCompIssuanceLog execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertCompIssuanceLog :: " + ex.ToString());
            }

            return retValue;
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
        public int InsertCompExceptionLog(long lnCompDetailID, long lnReasonCodeID, string strExceptionLog, string strCreatedBy)
        {
            int retValue = 0;

            try
            {
                retValue = ATILoyaltyLiteService.InsertCompExceptionLog(lnCompDetailID, lnReasonCodeID, strExceptionLog, strCreatedBy);

                logEvent(LogLevel.INFO, "Client Manager InsertCompExceptionLog execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertCompExceptionLog :: " + ex.ToString());
            }

            return retValue;
        }

        /// <summary>
        /// Gets the comp details by identifier.
        /// </summary>
        /// <param name="lnCompDetailId">The ln comp detail identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public DataSet GetCompDetailsById(long lnCompDetailId)
        {
            DataSet ds = new DataSet();

            try
            {
                ds = ATILoyaltyLiteService.GetCompDetailsById(lnCompDetailId);

                logEvent(LogLevel.INFO, "Client Manager GetCompDetailsById execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetCompDetailsById :: " + ex.ToString());
            }

            return ds;
        }

        /// <summary>
        /// Gets the forms.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns>
        /// List&lt;TypeInfo&gt;.
        /// </returns>
        public List<ATI.Loyalty.Lite.Entity.TypeInfo> GetForms(long ID = 0)
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> list = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                list = ATILoyaltyLiteService.GetForms(ID);

                logEvent(LogLevel.INFO, "Client Manager GetForms execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetForms :: " + ex.ToString());
            }
            return list;
        }

        /// <summary>
        /// Validates the property configuration.
        /// </summary>
        /// <param name="propertyIds">The property ids.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="configCode">The configuration code.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool ValidatePropertyConfig(string propertyIds, long playerId, string configCode)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteService.ValidatePropertyConfig(propertyIds, playerId, configCode);

                logEvent(LogLevel.INFO, "Client Manager ValidatePropertyConfig execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ValidatePropertyConfig :: " + ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Gets the player optin types.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// List&lt;PlayerOptin&gt;.
        /// </returns>
        public static List<PlayerOptin> GetPlayerOptinTypes(long playerId)
        {
            List<PlayerOptin> optinTypes = new List<PlayerOptin>();
            try
            {
                optinTypes = ATILoyaltyLiteService.GetPlayerOptinTypes(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerOptinTypes :: " + ex.ToString());
            }
            return optinTypes;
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
                returnValue = ATILoyaltyLiteService.InsertPlayerOptins(universalPlayerId, optinTypeId, flag);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertPlayerOptins :: " + ex.ToString());

                returnValue = false;
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the earning table ratings by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public List<EarningRatingTableDetail> GetEarningTableRatingsById(long iRatingId)
        {
            var output = new List<EarningRatingTableDetail>();

            try
            {
                output = ATILoyaltyLiteService.GetEarningTableRatingsById(iRatingId);

                logEvent(LogLevel.INFO, "Client Manager GetEarningTableRatingsById execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEarningTableRatingsById :: " + ex.ToString());
            }

            return output;
        }

        /// <summary>
        /// Gets the earning slot rating by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public List<EarningRatingSlotDetail> GetEarningSlotRatingById(long iRatingId)
        {
            var output = new List<EarningRatingSlotDetail>();

            try
            {
                output = ATILoyaltyLiteService.GetEarningSlotRatingById(iRatingId);

                logEvent(LogLevel.INFO, "Client Manager GetEarningSlotRatingById execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEarningSlotRatingById :: " + ex.ToString());
            }

            return output;
        }

        /// <summary>
        /// Gets the earning retail rating by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public List<EarningRetailRatingDetail> GetEarningRetailRatingById(long iRatingId)
        {
            var output = new List<EarningRetailRatingDetail>();

            try
            {
                output = ATILoyaltyLiteService.GetEarningRetailRatingById(iRatingId);

                logEvent(LogLevel.INFO, "Client Manager GetEarningRetailRatingById execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEarningRetailRatingById :: " + ex.ToString());
            }

            return output;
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
        /// <param name="isDapOverride">The is dap override.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public long RedeemOffer(long playerofferId, decimal redemptionAmount, string redeemedBy, long? OutletId, long RedeemPropertyID, string overrideBy = null, long? playerId = null, long? propertyId = null, long? reasonCodeId = null, string source = null, long? sourcePropertyID = null, string authorizerID = null, bool? isDapOverride = false)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.RedeemOffer(playerofferId, redemptionAmount, redeemedBy, OutletId, RedeemPropertyID, overrideBy, playerId, propertyId, reasonCodeId, source, sourcePropertyID, authorizerID, isDapOverride);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, ERROR_REDEEMOFFER + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Method to get the redeem offer reason codes
        /// </summary>
        /// <returns>
        /// List&lt;OfferReasonCode&gt;.
        /// </returns>
        public List<OfferReasonCode> getOfferReasonCodes()
        {
            List<OfferReasonCode> ReasonCodes = new List<OfferReasonCode>();
            try
            {
                ReasonCodes = ATILoyaltyLiteService.GetOfferReason().ToList();
                logEvent(LogLevel.INFO, "Client Manager getReasonCodes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getReasonCodes :: " + ex.ToString());
            }
            return ReasonCodes;
        }


        /// <summary>
        /// Gets the name of the offer printer.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public string GetOfferPrinterName()
        {
            string printerName = "OfferXPS";
            try
            {
                printerName = ATILoyaltyLiteService.GetOfferPrinterName();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetOfferPrinterName :: " + ex.ToString());
            }

            return printerName;
        }

        #region Theo Calc

        /// <summary>
        /// Gets the theo earning reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public List<ReasonCodeInfo> getTheoEarningReasonCodes(long OverrideTypeId)
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                objReasonCodeInfo = ATILoyaltyLiteService.GetTheoEarningReasonCodes(OverrideTypeId);
                logEvent(LogLevel.INFO, "Client Manager getLinkReasonCodes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getLinkReasonCodes :: " + ex.ToString());
            }


            return objReasonCodeInfo;
        }

        /// <summary>
        /// Gets the secondary user authorization reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        public List<ReasonCodeInfo> getSecondaryUserAuthorizationReasonCodes(long OverrideTypeId)
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                objReasonCodeInfo = ATILoyaltyLiteService.GetSecondaryUserAuthorizationReasonCodes(OverrideTypeId);
                logEvent(LogLevel.INFO, "Client Manager getLinkReasonCodes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getLinkReasonCodes :: " + ex.ToString());
            }


            return objReasonCodeInfo;
        }
        /// <summary>
        /// Get TransactionTypeId
        /// </summary>
        /// <param name="transactionTypeName">Name of the transaction type.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long GetTransactionTypeId(string transactionTypeName)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.GetTransactionTypeId(transactionTypeName);
                logEvent(LogLevel.INFO, "Client Manager GetTransactionTypeId execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetTransactionTypeId :: " + ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Method to adjust the status point
        /// </summary>
        /// <param name="objStatus">The object status.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool adjustStatusPointsTheoCalc(StatusPointInfo objStatus)
        {
            bool StatusPoints = false;
            try
            {
                StatusPoints = ATILoyaltyLiteService.adjustStatusPointsTheoCalc(objStatus);
                logEvent(LogLevel.INFO, "Client Manager adjustStatusPoints execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager adjustStatusPointsTheoCalc :: " + ex.ToString());
            }
            return StatusPoints;
        }

        /// <summary>
        /// Method to adjust the moment dollars
        /// </summary>
        /// <param name="objCashbackPoints">The object cashback points.</param>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool adjustCashbackPointsTheoCalc(CashbackPointInfo objCashbackPoints)
        {
            bool CashbackPoints = false;
            try
            {
                CashbackPoints = ATILoyaltyLiteService.adjustCashbackPointsTheoCalc(objCashbackPoints);
                logEvent(LogLevel.INFO, "Client Manager adjustCashbackPoints execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager adjustCashbackPointsTheoCalc :: " + ex.ToString());
            }
            return CashbackPoints;
        }

        #endregion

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
        /// 
        public bool RedeemComp1(int bucketViewId, long playerId, long transactionId, decimal CompAmount, long PropertyID, ref string errorMessage)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteService.RedeemComp1(bucketViewId, playerId, ClientManager.LoggedInUserId, transactionId, CompAmount, PropertyID, ref errorMessage);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager RedeemComp :: " + ex.ToString());
            }

            return result;
        }
        public bool RedeemComp(long CompDetailID, decimal CompAmount, decimal CompGross, string UpdatedBy, string CompStatus, long PropertyID)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteService.RedeemComp(CompDetailID, CompAmount, CompGross, UpdatedBy, CompStatus, PropertyID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager RedeemComp :: " + ex.ToString());
            }

            return result;
        }



        /// <summary>
        /// Voids the comp.
        /// </summary>
        /// <param name="CompDetailID">The comp detail identifier.</param>
        /// <param name="Status">The status.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="CompType">Type of the comp.</param>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="Comments">The comments.</param>
        /// <param name="ReasonCodeID">The reason code identifier.</param>
        /// <returns></returns>
        /// 
        public bool EBVoidComp(int bucketViewId, decimal compValue, long PlayerId, long PropertyId, long transactionId, string Comments, long? ReasonCodeID, ref string errorMessage)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteService.EBVoidComp(bucketViewId, compValue, PlayerId, PropertyId, transactionId, ClientManager.LoggedInUserId, Comments, ReasonCodeID, ref errorMessage);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, CLIENT_MANAGER_ERROR + ex.ToString());
            }

            return result;
        }
        public bool VoidComp(long CompDetailID, string Status, string UpdatedBy, string CompType, long PlayerId, long PropertyID, string Comments = "", long? ReasonCodeID = null)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteService.VoidComp(CompDetailID, Status, UpdatedBy, CompType, PlayerId, PropertyID, Comments, ReasonCodeID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, CLIENT_MANAGER_ERROR + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Gets the void comp reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns>
        /// List&lt;ReasonCodeInfo&gt;.
        /// </returns>
        public List<ReasonCodeInfo> GetVoidCompReasonCodes(long OverrideTypeId)
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                objReasonCodeInfo = ATILoyaltyLiteService.GetVoidCompReasonCodes(OverrideTypeId);
                logEvent(LogLevel.INFO, "Client Manager getLinkReasonCodes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getLinkReasonCodes :: " + ex.ToString());
            }
            return objReasonCodeInfo;
        }
        /// <summary>
        /// Acvs the verify player for award redeem.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="prizeCriteriaXrefId">The prize criteria xref identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public DataSet acv_VerifyPlayerForAwardRedeem(string playerId, long prizeCriteriaXrefId)
        {
            DataSet returnValue = new DataSet();
            try
            {
                returnValue = ATILoyaltyLiteService.acv_VerifyPlayerForAwardRedeem(playerId, prizeCriteriaXrefId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager QualifyPlayerForAward :: " + ex.ToString());
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the player pending earning.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="bucketViewId">The bucket type identifier.</param>
        /// <returns>
        /// List&lt;PendingEarning&gt;.
        /// </returns>
        public List<PendingEarning> GetPlayerPendingEarning(long playerId, long? propertyId, int bucketViewId, int? transactionInitiatorId, DateTime? fromDate, DateTime? toDate)
        {
            List<PendingEarning> balances = new List<PendingEarning>();
            try
            {
                List<Ati.Buckets.Models.BO.Earnings.PlayerEarnings> playerEarnings = ATILoyaltyLiteService.GetPlayerPendingEarning(playerId, bucketViewId, propertyId, transactionInitiatorId, fromDate, toDate, LoggedInUserId);
                if (playerEarnings != null && playerEarnings.Any())
                {
                    foreach (var playerEarning in playerEarnings)
                    {
                        balances.Add(new PendingEarning
                        {
                            EarningDate = playerEarning.GamingDate,
                            PointEarning = FormatUtility.GetFormattedAmount(playerEarning.Amount, playerEarning.DataPrecision, playerEarning.CurrencySymbol),
                            Transaction = ATILoyaltyLiteService.GetPlayerPendingEarningTransactions(playerId, bucketViewId, propertyId, LoggedInUserId, playerEarning.GamingDate),
                            DataPrecision = playerEarning.DataPrecision,
                            CurrencySymbol = playerEarning.CurrencySymbol
                        });
                    }

                    if (balances != null && balances.Any())
                    {
                        foreach (var balance in balances)
                        {
                            if (balance.Transaction != null && balance.Transaction.Any())
                            {
                                balance.Transaction = balance.Transaction.OrderByDescending(x => x.TransactionDTO).ThenByDescending(x => x.TransactionID).ToList();
                                foreach (var transaction in balance.Transaction)
                                {
                                    transaction.Action = string.IsNullOrEmpty(transaction.Action) ? "NA" : transaction.Action;
                                    transaction.Status = transaction.Status == "V" ? "Inactive" : "Pending";
                                    transaction.TransactionDateTime = transaction.EarnedOn = transaction.TransactionDTO.LocalDateTime;
                                    transaction.FormattedAmount = FormatUtility.GetFormattedAmount(transaction.Amount, transaction.DataPrecision, transaction.CurrencySymbol);
                                }
                            }
                        }
                    }
                }
                logEvent(LogLevel.INFO, "Client Manager GetPlayerRunningBalances execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerRunningBalances :: " + ex.ToString());
            }
            return balances;
        }

        private string GetFormattedAmount(decimal amount, short precision, string currencySymbol)
        {
            string formattedAmount = string.Empty;
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            amount = (Math.Truncate(step * amount)) / step;
            if (amount >= 0)
            {
                formattedAmount = string.Format("{0}{1}", currencySymbol?.ToString() ?? string.Empty, amount.ToString(decimalFormat));
            }
            else
            {
                amount = -amount;
                formattedAmount = string.Format("({0}{1})", currencySymbol?.ToString() ?? string.Empty, amount.ToString(decimalFormat));
            }
            return formattedAmount;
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
        public bool UpdatePendingEarningStatus(long pendingEarningId, string status, int userId, long propertyId, long interfaceID)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteService.UpdatePendingEarningStatus(pendingEarningId, status, userId, propertyId, interfaceID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager RedeemComp :: " + ex.ToString());
            }

            return result;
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

            try
            {
                return ATILoyaltyLiteService.usp_UC_X_Property_CurrentDatetime(propertyID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager usp_UC_X_Property_CurrentDatetime :: " + ex.ToString());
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
            ContactInformatio contactInfo = null;
            try
            {
                contactInfo = ATILoyaltyLiteService.GetPlayerContactInfo(universalPlayerId, PlayerId);
                logEvent(LogLevel.INFO, "Client Manager GetPlayerContactInfo execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerPendingEarning :: " + ex.ToString());
            }
            return contactInfo;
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
            List<IncompleteProfileFlags> result = new List<IncompleteProfileFlags>();

            try
            {
                result = ATILoyaltyLiteService.GetIncompleteProfileFlags(PlayerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetIncompleteProfileFlags :: " + ex.ToString());
            }

            return result;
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
                result = ATILoyaltyLiteService.CheckDoNotContactFlag(PlayerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetIncompleteProfileFlags :: " + ex.ToString());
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
                result = ATILoyaltyLiteService.CheckDeceasedFlag(PlayerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetIncompleteProfileFlags :: " + ex.ToString());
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
                result = ATILoyaltyLiteService.IsTempPlayer(PlayerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager IsTempPlayer :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Determines whether [is archived player] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is archived player] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsArchivedPlayer(long PlayerID)
        {
            bool result = false;
            if (PlayerID > 0)
            {
                try
                {
                    DataTable archivePlayer = ATILoyaltyLiteService.GetPlayerArchivalActivity(PlayerID);
                    result = Convert.ToBoolean(archivePlayer.Rows[0]["Archived"]);
                    //Boolean.TryParse(archivePlayer.Rows[0]["Archived"].ToString(), out result);
                }
                catch (Exception ex)
                {
                    logEvent(LogLevel.ERROR, "Error in Client Manager IsTempPlayer :: " + ex.ToString());
                }
            }
            return result;
        }

        /// <summary>
        /// Overflows the earning detail get player wise.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="BucketTypeId">The bucket type identifier.</param>
        /// <returns>
        /// List&lt;OveflowEarning&gt;.
        /// </returns>
        public List<OveflowEarning> OverflowEarningDetail_GetPlayerWise(long PlayerID, long? PropertyId, int BucketViewId, int? transactionInitiatorId, DateTime? fromDate, DateTime? toDate)
        {
            List<OveflowEarning> balances = new List<OveflowEarning>();
            try
            {
                List<Ati.Buckets.Models.BO.Earnings.PlayerEarnings> playerEarnings = ATILoyaltyLiteService.GetPlayerOverflowEarning(PlayerID, BucketViewId, PropertyId, transactionInitiatorId, fromDate, toDate, LoggedInUserId);
                if (playerEarnings != null && playerEarnings.Any())
                {
                    foreach (var playerEarning in playerEarnings)
                    {
                        balances.Add(new OveflowEarning
                        {
                            TransactionDate = playerEarning.GamingDate,
                            OverflowEarning = GetFormattedAmount(playerEarning.Amount, playerEarning.DataPrecision, playerEarning.CurrencySymbol),
                            Transactions = ATILoyaltyLiteService.GetPlayerOverflowEarningTransactions(PlayerID, BucketViewId, LoggedInUserId, playerEarning.GamingDate, PropertyID),
                            DataPrecision = playerEarning.DataPrecision,
                            CurrencySymbol = playerEarning.CurrencySymbol
                        });
                    }

                    if (balances.Any())
                    {
                        foreach (var balance in balances)
                        {
                            if (balance.Transactions != null && balance.Transactions.Any())
                            {
                                balance.Transactions = balance.Transactions.OrderByDescending(x => x.TransactionDTO).ThenByDescending(x => x.TransactionID).ToList();
                                foreach (var transaction in balance.Transactions)
                                {
                                    transaction.Action = string.IsNullOrEmpty(transaction.Action) ? "NA" : transaction.Action;
                                    transaction.TransactionDateTime = transaction.EarnedOn = transaction.TransactionDTO.LocalDateTime;
                                    transaction.FormattedAmount = GetFormattedAmount(transaction.Amount, transaction.DataPrecision, transaction.CurrencySymbol);
                                }
                            }
                        }
                    }
                }
                logEvent(LogLevel.INFO, "Client Manager GetPlayerRunningBalances execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerRunningBalances :: " + ex.ToString());
            }
            return balances;
        }

        public List<OveflowEarning> PlayerEarnings_GetPlayerWise(long PlayerId, long? PropertyId, int BucketViewId, long? ruleId, int? transactionInitiatorId, DateTime? fromGamingDate, DateTime? toGamingDate)
        {
            List<OveflowEarning> balances = new List<OveflowEarning>();
            try
            {
                List<Ati.Buckets.Models.BO.Earnings.PlayerEarnings> playerEarnings = ATILoyaltyLiteService.GetPlayerEarnings(PlayerId, BucketViewId, PropertyId, ruleId, transactionInitiatorId, fromGamingDate, toGamingDate, LoggedInUserId);
                if (playerEarnings != null && playerEarnings.Any())
                {
                    foreach (var playerEarning in playerEarnings)
                    {
                        balances.Add(new OveflowEarning
                        {
                            TransactionDate = playerEarning.GamingDate,
                            OverflowEarning = GetFormattedAmount(playerEarning.Amount, playerEarning.DataPrecision, playerEarning.CurrencySymbol),
                            Transactions = ATILoyaltyLiteService.GetPlayerEarningTransactions(PlayerId, BucketViewId, LoggedInUserId, playerEarning.GamingDate, PropertyId),
                            DataPrecision = playerEarning.DataPrecision,
                            CurrencySymbol = playerEarning.CurrencySymbol
                        });
                    }

                    if (balances.Any())
                    {
                        foreach (var balance in balances)
                        {
                            if (balance.Transactions != null && balance.Transactions.Any())
                            {
                                balance.Transactions = balance.Transactions.OrderByDescending(x => x.TransactionDTO).ThenByDescending(x => x.TransactionID).ToList();
                                foreach (var transaction in balance.Transactions)
                                {
                                    transaction.Action = string.IsNullOrEmpty(transaction.Action) ? NOT_APPLICABLE : transaction.Action;
                                    transaction.TransactionDateTime = transaction.EarnedOn = transaction.TransactionDTO.LocalDateTime;
                                    transaction.FormattedAmount = GetFormattedAmount(transaction.Amount, transaction.DataPrecision, transaction.CurrencySymbol);
                                    transaction.RuleName = string.IsNullOrEmpty(transaction.RuleName) ? NOT_APPLICABLE : transaction.RuleName;

                                    if (transaction.TransactionType.HasValue() && transaction.TransactionType.Equals(ATI.Loyalty.Lite.Entity.Enums.TransactionType.Reward.ToString(), StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        transaction.RuleName = transaction.InterfaceName;
                                        transaction.Action = transaction.Action.IsIn("Void") ? transaction.Action : NOT_APPLICABLE;
                                        transaction.TransactionInitiator = transaction.TransactionType;
                                    }
                                    if (transaction.InterfaceName.HasValue() && transaction.InterfaceName.Equals(InterfacesEnum.MassImport.GetDescription(), StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        transaction.RuleName = transaction.InterfaceName;
                                    }
                                }
                            }
                        }
                    }
                }
                logEvent(LogLevel.INFO, "Client Manager GetPlayerEarnings execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerEarnings :: " + ex.ToString());
            }
            return balances;
        }

        public List<PlayerEarningTransactions> GetPlayerEarningTransactions(long playerId, int bucketViewId, DateTime gamingDate)
        {
            List<PlayerEarningTransactions> playerEarningTransactions = new List<PlayerEarningTransactions>();
            try
            {
                playerEarningTransactions = ATILoyaltyLiteService.GetPlayerEarningTransactions(playerId, bucketViewId, LoggedInUserId, gamingDate, PropertyID);
                if (playerEarningTransactions != null && playerEarningTransactions.Any())
                {
                    foreach (var transaction in playerEarningTransactions)
                    {
                        transaction.Action = string.IsNullOrEmpty(transaction.Action) ? "NA" : transaction.Action;
                        transaction.TransactionDateTime = transaction.EarnedOn = transaction.TransactionDTO.LocalDateTime;
                        transaction.FormattedAmount = GetFormattedAmount(transaction.Amount, transaction.DataPrecision, transaction.CurrencySymbol);
                        transaction.RuleName = string.IsNullOrEmpty(transaction.RuleName) ? "NA" : transaction.RuleName;
                        transaction.TransactionInitiator = transaction.TransactionType;
                    }
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerEarningTransactions :: " + ex.ToString());
            }
            return playerEarningTransactions;
        }

        /// <summary>
        /// Buckets the conversion get by bucket property.
        /// </summary>
        /// <param name="BucketTypeID">The bucket type identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns>
        /// List&lt;BucketConversion&gt;.
        /// </returns>
        public DataSet BucketConversion_GetByBucketProperty(long bucketViewId, long PropertyID)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.BucketConversion_GetByBucketProperty(bucketViewId, PropertyID);
                logEvent(LogLevel.INFO, "Client Manager BucketConversion_GetByBucketProperty execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager BucketConversion_GetByBucketProperty :: " + ex.ToString());
            }

            return ds;
        }
        /// <summary>
        /// Earnings the overflow reassign.
        /// </summary>
        /// <param name="EarningOverflowID">The earning overflow identifier.</param>
        /// <param name="BucketConversionID">The bucket conversion identifier.</param>
        /// <param name="UserName">Name of the user.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long EarningOverflow_Reassign(long EarningOverflowID, long BucketConversionID, string UserName)
        {
            long ds = 0;

            try
            {
                ds = ATILoyaltyLiteService.EarningOverflow_Reassign(EarningOverflowID, BucketConversionID, UserName);

                logEvent(LogLevel.INFO, "Client Manager BucketConversion_GetByBucketProperty execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager BucketConversion_GetByBucketProperty :: " + ex.ToString());
            }

            return ds;
        }
        /// <summary>
        /// Earnings the overflow reinstate.
        /// </summary>
        /// <param name="EarningOverflowID">The earning overflow identifier.</param>
        /// <param name="UserName">Name of the user.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public string EarningOverflow_ReinstateOrReassign(long playerId, Ati.Buckets.Models.Messages.Request.EarningRequestMessage earningRequestMessage)
        {
            string errorMessage = string.Empty;

            try
            {
                errorMessage = ATILoyaltyLiteService.EarningOverflow_ReinstateOrReassign(playerId, earningRequestMessage, LoggedInUserId);

                logEvent(LogLevel.INFO, "Client Manager EarningOverflow_ReinstateOrReassign execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager EarningOverflow_ReinstateOrReassign :: " + ex.ToString());
            }

            return errorMessage;
        }

        public string PendingEarning_Activate(long playerId, List<Ati.Buckets.Models.Messages.Request.PendingEarningActivateRequestMessage> earningRequestMessage)
        {
            string errorMessage = string.Empty;

            try
            {
                errorMessage = ATILoyaltyLiteService.PendingEarning_Activate(playerId, earningRequestMessage, LoggedInUserId);

                logEvent(LogLevel.INFO, "Client Manager PendingEarning_Activate execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager PendingEarning_Activate :: " + ex.ToString());
            }

            return errorMessage;
        }



        public void UpdateEarningStatus(long earningOverflowId, bool active, long? bucketConversionId, long propertyId)
        {
            try
            {
                ATILoyaltyLiteService.UpdateEarningStatus(earningOverflowId, active, bucketConversionId, LoggedInUserId, propertyId);
                logEvent(LogLevel.INFO, "Client Manager UpdateEarningStatus execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager EarningOverflow_ReinstateOrReassign :: " + ex.ToString());
            }
        }
        /// <summary>
        /// Gets the overflow earning detail get by identifier.
        /// </summary>
        /// <param name="detailId">The detail identifier.</param>
        /// <returns>
        /// List&lt;OveflowEarningsDet&gt;.
        /// </returns>
        public List<OveflowEarningsDet> GetOverflowEarningDetailGetById(long detailId)
        {
            var output = new List<OveflowEarningsDet>();
            try
            {
                output = ATILoyaltyLiteService.GetOverflowEarningDetailGetById(detailId);

                logEvent(LogLevel.INFO, "Client Manager GetOverflowEarningDetailGetById execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetOverflowEarningDetailGetById :: " + ex.ToString());
            }

            return output;
        }
        /// <summary>
        /// Gets the ha lo connection string.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public string GetLoyaltyConnectionString()
        {
            return ATILoyaltyLiteService.GetLoyaltyConnectionString();
        }
        /// <summary>
        /// Gets the player tier information.
        /// </summary>
        /// <param name="strUniversalPlayerId">The string universal player identifier.</param>
        /// <returns>
        /// List&lt;PlayerInfo&gt;.
        /// </returns>
        public List<PlayerInfo> GetPlayerTierInfo(string strUniversalPlayerId)
        {

            List<PlayerInfo> retvalue = new List<PlayerInfo>();
            try
            {
                retvalue = ATILoyaltyLiteService.GetPlayerTierInfo(strUniversalPlayerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerTierInfo :: " + ex.ToString());

            }

            return retvalue;
        }

        /// <summary>
        /// Loads the tier image.
        /// </summary>
        /// <param name="TierID">The tier identifier.</param>
        /// <returns></returns>
        public TierImageInfo LoadTierImage(long TierID)
        {
            TierImageInfo retvalue = new TierImageInfo();
            try
            {
                retvalue = ATILoyaltyLiteService.LoadTierImageData(TierID);
            }
            catch (Exception ex)
            {

                logEvent(LogLevel.ERROR, "Error in Client Manager LoadTierImage :: " + ex.ToString());
            }

            return retvalue;
        }

        /// <summary>
        /// Checks the player daily print limit.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="IsReIssue">if set to <c>true</c> [is re issue].</param>
        /// <returns>
        /// System.Int32.
        /// </returns>
        public int CheckPlayerDailyPrintLimit(long PlayerId, long PropertyId, bool IsReIssue = false)
        {
            int result = 0;
            try
            {
                result = ATILoyaltyLiteService.CheckPlayerDailyPrintLimit(PlayerId, PropertyId, IsReIssue);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerTierInfo :: " + ex.ToString());
            }
            return result;
        }
        /// <summary>
        /// Gets the player address.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns>
        /// List&lt;PlayerAddress&gt;.
        /// </returns>
        public List<PlayerAddress> getPlayerAddress(string str_UniversalPlayerID)
        {
            List<PlayerAddress> playeraddress = new List<PlayerAddress>();
            try
            {
                playeraddress = ATILoyaltyLiteService.getPlayerAddress(str_UniversalPlayerID);

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerAddress :: " + ex.ToString());
            }
            return playeraddress;
        }
        /// <summary>
        /// Gets all email.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns>
        /// List&lt;PlayerEmail&gt;.
        /// </returns>
        public List<PlayerEmail> GetAllEmail(string str_UniversalPlayerID)
        {
            List<PlayerEmail> playeremail = new List<PlayerEmail>();
            try
            {
                playeremail = ATILoyaltyLiteService.GetAllEmail(str_UniversalPlayerID);

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerEmail :: " + ex.ToString());
            }
            return playeremail;
        }
        /// <summary>
        /// Gets the player phone.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns>
        /// List&lt;PlayerPhone&gt;.
        /// </returns>
        public List<PlayerPhone> getPlayerPhone(string str_UniversalPlayerID)
        {
            List<PlayerPhone> playerPhone = new List<PlayerPhone>();
            try
            {
                playerPhone = ATILoyaltyLiteService.getPlayerPhone(str_UniversalPlayerID);

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerPhone :: " + ex.ToString());
            }
            return playerPhone;
        }
        /// <summary>
        /// Gets the player social.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// List&lt;ContactSocial&gt;.
        /// </returns>
        public List<ContactSocial> getPlayerSocial(long PlayerID)
        {
            List<ContactSocial> social = new List<ContactSocial>();
            try
            {
                social = ATILoyaltyLiteService.getPlayerSocial(PlayerID);

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerSocial :: " + ex.ToString());
            }
            return social;
        }
        /// <summary>
        /// Gets the player SMS.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// List&lt;ContactSMS&gt;.
        /// </returns>
        public List<ContactSMS> getPlayerSMS(long PlayerID)
        {
            List<ContactSMS> playerSMS = new List<ContactSMS>();
            try
            {
                playerSMS = ATILoyaltyLiteService.getPlayerSMS(PlayerID);

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerSMS :: " + ex.ToString());
            }
            return playerSMS;
        }
        /// <summary>
        /// Updates the contact information address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long UpdateContactInformationAddress(PlayerAddress address)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.UpdateContactInformationAddress(address, GetEnableContactVerification());
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInformationAddress :: " + ex.ToString());
            }
            return result;
        }
        /// <summary>
        /// Inserts the contact information address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long InsertContactInformationAddress(PlayerAddress address)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.InsertContactInformationAddress(address, GetEnableContactVerification());
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertContactInformationAddress :: " + ex.ToString());
            }
            return result;
        }

        private static bool GetEnableContactVerification()
        {
            bool isEnabled = false;
            var enableContactVerification = ClientManager.AllConfigurations.FirstOrDefault(x => x.ConfigCode.ToUpper().Equals(Constants.ContactVerificationConstant.ENABLECONTACTVERIFICATION));
            if (enableContactVerification != null
                && enableContactVerification.ConfigValue1.Equals(YES, StringComparison.InvariantCultureIgnoreCase))
            {
                isEnabled = true;
            }
            return isEnabled;
        }

        /// <summary>
        /// Updates the contact information email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long UpdateContactInformationEmail(PlayerEmail email)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.UpdateContactInformationEmail(email, GetEnableContactVerification());
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInformationEmail :: " + ex.ToString());
            }
            return result;
        }
        /// <summary>
        /// Inserts the contact information email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long InsertContactInformationEmail(PlayerEmail email)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.InsertContactInformationEmail(email, GetEnableContactVerification());
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertContactInformationEmail :: " + ex.ToString());
            }
            return result;
        }
        /// <summary>
        /// Updates the player phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long UpdatePlayerPhone(PlayerPhone phone)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.UpdatePlayerPhone(phone);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdatePlayerPhone :: " + ex.ToString());
            }
            return result;
        }
        /// <summary>
        /// Inserts the player phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long InsertPlayerPhone(PlayerPhone phone)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.InsertPlayerPhone(phone);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertPlayerPhone :: " + ex.ToString());
            }
            return result;
        }
        /// <summary>
        /// Updates the contact information social.
        /// </summary>
        /// <param name="contactSocial">The contact social.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long UpdateContactInfoSocial(ContactSocial contactSocial)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.UpdateContactInfoSocial(contactSocial);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSocial :: " + ex.ToString());
            }
            return result;
        }
        /// <summary>
        /// Inserts the contact information social.
        /// </summary>
        /// <param name="contactSocial">The contact social.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long InsertContactInfoSocial(ContactSocial contactSocial)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.InsertContactInfoSocial(contactSocial);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertContactInfoSocial :: " + ex.ToString());
            }
            return result;
        }
        /// <summary>
        /// Updates the contact information SMS.
        /// </summary>
        /// <param name="contactSMS">The contact SMS.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long UpdateContactInfoSMS(ContactSMS contactSMS)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.UpdateContactInfoSMS(contactSMS);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSMS :: " + ex.ToString());
            }
            return result;
        }
        /// <summary>
        /// Inserts the contact information SMS.
        /// </summary>
        /// <param name="contactSMS">The contact SMS.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long InsertContactInfoSMS(ContactSMS contactSMS)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.InsertContactInfoSMS(contactSMS);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertContactInfoSMS :: " + ex.ToString());
            }
            return result;
        }
        /// <summary>
        /// Gets the address type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="AddressTypeID">The address type identifier.</param>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.AddressType&gt;.
        /// </returns>
        public List<ATI.Loyalty.Lite.Entity.AddressType> GetAddressTypeList(long? propertyId, long? AddressTypeID)
        {
            List<ATI.Loyalty.Lite.Entity.AddressType> dsAddressType = new List<ATI.Loyalty.Lite.Entity.AddressType>();
            try
            {
                dsAddressType = ATILoyaltyLiteService.GetAddressTypeList(propertyId, AddressTypeID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetAddressTypeList :: " + ex.ToString());
            }
            return dsAddressType;
        }
        /// <summary>
        /// Gets the country code list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="CountryCodeId">The country code identifier.</param>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.CountryCode&gt;.
        /// </returns>
        public List<ATI.Loyalty.Lite.Entity.CountryCode> GetCountryCodeList(long? propertyId, long? CountryCodeId, string countryCode = "")
        {
            List<ATI.Loyalty.Lite.Entity.CountryCode> dsCountryType = new List<ATI.Loyalty.Lite.Entity.CountryCode>();
            try
            {
                dsCountryType = ATILoyaltyLiteService.GetCountryCodeList(propertyId, CountryCodeId, countryCode);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetCountryCodeList :: " + ex.ToString());
            }
            return dsCountryType;
        }
        /// <summary>
        /// Gets the email type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="EmailTypeID">The email type identifier.</param>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.EmailType&gt;.
        /// </returns>
        public List<ATI.Loyalty.Lite.Entity.EmailType> GetEmailTypeList(long? propertyId, long? EmailTypeID)
        {
            List<ATI.Loyalty.Lite.Entity.EmailType> dsEmailType = new List<ATI.Loyalty.Lite.Entity.EmailType>();
            try
            {
                dsEmailType = ATILoyaltyLiteService.GetEmailTypeList(propertyId, EmailTypeID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEmailTypeList :: " + ex.ToString());
            }
            return dsEmailType;
        }
        /// <summary>
        /// Gets the phone type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="phoneTypeID">The phone type identifier.</param>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.PhoneType&gt;.
        /// </returns>
        public List<ATI.Loyalty.Lite.Entity.PhoneType> GetPhoneTypeList(long? propertyId, long? phoneTypeID)
        {
            List<ATI.Loyalty.Lite.Entity.PhoneType> dsPhoneType = new List<ATI.Loyalty.Lite.Entity.PhoneType>();
            try
            {
                dsPhoneType = ATILoyaltyLiteService.GetPhoneTypeList(propertyId, phoneTypeID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPhoneTypeList :: " + ex.ToString());
            }
            return dsPhoneType;
        }
        /// <summary>
        /// Gets the social type list.
        /// </summary>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.SocialType&gt;.
        /// </returns>
        public List<ATI.Loyalty.Lite.Entity.SocialType> GetSocialTypeList()
        {
            List<ATI.Loyalty.Lite.Entity.SocialType> dsSocialType = new List<ATI.Loyalty.Lite.Entity.SocialType>();
            try
            {
                dsSocialType = ATILoyaltyLiteService.GetSocialTypeList();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetSocialTypeList :: " + ex.ToString());
            }
            return dsSocialType;
        }
        /// <summary>
        /// Gets the SMS type list.
        /// </summary>
        /// <returns>
        /// List&lt;ATI.Loyalty.Lite.Entity.SmsType&gt;.
        /// </returns>
        public List<ATI.Loyalty.Lite.Entity.SmsType> GetSMSTypeList()
        {
            List<ATI.Loyalty.Lite.Entity.SmsType> dsSMSType = new List<ATI.Loyalty.Lite.Entity.SmsType>();
            try
            {
                dsSMSType = ATILoyaltyLiteService.GetSMSTypeList();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetSMSTypeList :: " + ex.ToString());
            }
            return dsSMSType;
        }
        /// <summary>
        /// GetPlayerStatusFlagsList
        /// </summary>
        /// <param name="playerid"></param>
        /// <param name="getAllFlag"></param>
        /// <returns></returns>
        public List<ATI.Loyalty.Lite.Entity.FlagType> GetPlayerStatusFlagsList(long playerid, bool getAllFlag = false)
        {
            List<ATI.Loyalty.Lite.Entity.FlagType> dsPhoneType = new List<ATI.Loyalty.Lite.Entity.FlagType>();
            try
            {
                dsPhoneType = ATILoyaltyLiteService.GetPlayerStatusFlagsList(playerid);

                if (!dsPhoneType.IsNullOrEmpty() && !getAllFlag)
                {
                    dsPhoneType = dsPhoneType.Where(dp => !dp.FlagTypeName.Trim().Equals("Do Not Archive") && !dp.FlagTypeName.Trim().Equals("Merge Error")).ToList();
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerStatusFlagsList :: " + ex.ToString());
            }
            return dsPhoneType;
        }

        public List<ATI.Loyalty.Models.BO.Flag.PlayerFlag> GetPlayerFlags(long playerid)
        {
            return ATILoyaltyLiteService.GetPlayerFlags(playerid);
        }

        /// <summary>
        /// Updates the player status flags.
        /// </summary>
        /// <param name="playerStatusFlag">The player status flag.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long UpdatePlayerStatusFlags(PlayerStatusFlags playerStatusFlag)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.UpdatePlayerStatusFlags(playerStatusFlag);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdatePlayerStatusFlags :: " + ex.ToString());
            }
            return result;
        }


        /// <summary>
        /// Get the player status flag details.
        /// </summary>
        /// <param name="playerid"></param>
        /// <param name="flagTypeId"></param>
        /// <param name="fetchHistory"></param>
        /// <returns></returns>
        public List<PlayerFlag> GetPlayerFlagsDetail(long playerid, int flagTypeId, bool fetchHistory)
        {
            List<PlayerFlag> flagDetails = new List<PlayerFlag>();
            try
            {
                var respone = ATILoyaltyLiteService.GetPlayerFlagsDetail(playerid, flagTypeId, fetchHistory);
                flagDetails = ConversionHelper.ConvertDataTableToList<PlayerFlag>(respone.Tables[0]);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerFlagsDetail :: " + ex.ToString());
            }
            return flagDetails;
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
        public string pr_GetEntryActivationFailMessage(string universalPlayerId, long promoId, int ticketCount)
        {
            string result = string.Empty;
            try
            {
                result = ATILoyaltyLiteService.pr_GetEntryActivationFailMessage(universalPlayerId, promoId, ticketCount);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager pr_GetEntryActivationFailMessage :: " + ex.ToString());
            }
            return result;
        }
        #region Prefer

        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns>
        /// List&lt;PreferenceProperty&gt;.
        /// </returns>
        public List<PreferenceProperty> ADGroupUserPropertyAccess(string groupList)
        {
            List<PreferenceProperty> result = new List<PreferenceProperty>();

            try
            {
                result = ATILoyaltyLiteService.ADGroupUserPropertyAccess(groupList);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSMS :: " + ex.ToString());
            }

            return result;
        }


        /// <summary>
        /// Gets all active property.
        /// </summary>
        /// <returns>
        /// List&lt;PreferenceProperty&gt;.
        /// </returns>
        public List<PreferenceProperty> GetAllActiveProperty()
        {
            List<PreferenceProperty> result = new List<PreferenceProperty>();

            try
            {
                result = ATILoyaltyLiteService.GetAllActiveProperty();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSMS :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Gets the category by property identifier.
        /// </summary>
        /// <param name="PropertyId">The property identifier.</param>
        /// <returns>
        /// List&lt;PreferenceCategory&gt;.
        /// </returns>
        public List<PreferenceCategory> GetCategoryByPropertyID(long? PropertyId)
        {
            DataSet ds = new DataSet();
            List<PreferenceCategory> preferenceCategory = new List<PreferenceCategory>();
            try
            {
                preferenceCategory = ATILoyaltyLiteService.GetCategoryByPropertyID(PropertyId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSMS :: " + ex.ToString());
            }

            return preferenceCategory;
        }


        /// <summary>
        /// Gets the preference entry by key.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public DataSet GetPreferenceEntryByKey(long ID)
        {
            DataSet returnValue = new DataSet();
            try
            {
                returnValue = ATILoyaltyLiteService.GetPreferenceEntryByKey(ID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSMS :: " + ex.ToString());
            }

            return returnValue;
        }


        /// <summary>
        /// Gets the by key.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public DataSet GetByKey(long ID)
        {
            DataSet returnValue = new DataSet();
            try
            {
                returnValue = ATILoyaltyLiteService.GetByKey(ID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSMS :: " + ex.ToString());
            }

            return returnValue;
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
        /// List&lt;PreferenceEntity&gt;.
        /// </returns>
        public List<PreferenceEntity> GetActive(long PlayerID, long? PropertyID, long? PreferenceCategoryID, string GroupList, string User, bool ADGroup = false)
        {
            DataSet ds = new DataSet();
            List<PreferenceEntity> preferenceEntity = new List<PreferenceEntity>();
            try
            {
                ds = ATILoyaltyLiteService.GetActive(PlayerID, PropertyID, PreferenceCategoryID, GroupList, User, ADGroup);

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    preferenceEntity.Add(new PreferenceEntity
                    {
                        ID = Convert.ToInt64(row["ID"]),
                        PropertyID = row["PropertyID"] == DBNull.Value ? 0 : Convert.ToInt64(row["PropertyID"]),
                        PreferenceCategoryID = row["PreferenceCategoryID"] == DBNull.Value ? 0 : Convert.ToInt64(row["PreferenceCategoryID"]),
                        PlayerID = Convert.ToInt64(row["PlayerID"]),
                        CreatedBy = Convert.ToString(row["CreatedBy"]),
                        CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                        UpdatedBy = Convert.ToString(row["UpdatedBy"]),
                        UpdatedDate = row["UpdatedDate"] == DBNull.Value ? System.DateTime.Now : Convert.ToDateTime(row["UpdatedDate"]),
                        Active = Convert.ToBoolean(row["Active"]),
                        Preview = Convert.ToString(row["Preview"]),
                        CurrentPreferenceDetails = GetPreferenceEntryByPreference(Convert.ToInt64(row["ID"]))
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSMS :: " + ex.ToString());
            }

            return preferenceEntity;
        }


        /// <summary>
        /// Gets the preference entry by preference.
        /// </summary>
        /// <param name="PreferenceID">The preference identifier.</param>
        /// <returns>
        /// List&lt;CurrentPreferenceDetails&gt;.
        /// </returns>
        public List<CurrentPreferenceDetails> GetPreferenceEntryByPreference(long PreferenceID)
        {
            DataSet ds = new DataSet();
            List<CurrentPreferenceDetails> currentPreferenceDetails = new List<CurrentPreferenceDetails>();
            try
            {
                ds = ATILoyaltyLiteService.GetPreferenceEntryByPreference(PreferenceID);
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    currentPreferenceDetails.Add(new CurrentPreferenceDetails
                    {
                        PreferenceID = Convert.ToInt64(row["PreferenceID"]),
                        PropertyID = row["PropertyID"] == DBNull.Value ? 0 : Convert.ToInt64(row["PropertyID"]),
                        PreferenceEntryID = row["ID"] == DBNull.Value ? 0 : Convert.ToInt64(row["ID"]),
                        CreatedBy = Convert.ToString(row["CreatedBy"]),
                        CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                        UpdatedBy = Convert.ToString(row["UpdatedBy"]),
                        UpdatedDate = row["UpdatedDate"] == DBNull.Value ? System.DateTime.Now : Convert.ToDateTime(row["UpdatedDate"]),
                        Active = Convert.ToBoolean(row["Active"]),
                        PreferenceEntryDate = row["UpdatedDate"] == DBNull.Value ? System.DateTime.Now : Convert.ToDateTime(row["UpdatedDate"]),
                        User = Convert.ToString(row["UserID"]),
                        Edited = Convert.ToBoolean(row["Edited"]),
                        Preference = Convert.ToString(row["Preference"]),
                        IsOriginalPreference = Convert.ToBoolean(row["IsOriginalPreference"])
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSMS :: " + ex.ToString());
            }

            return currentPreferenceDetails;
        }


        /// <summary>
        /// Updates the preference entry.
        /// </summary>
        /// <param name="Preferencesentry">The preferencesentry.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long UpdatePreferenceEntry(CurrentPreferenceDetails Preferencesentry)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.UpdatePreferenceEntry(Preferencesentry);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSMS :: " + ex.ToString());
            }

            return result;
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
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.Update_Preference(Preference, PreferenceCategoryID, isOriginal);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSMS :: " + ex.ToString());
            }

            return result;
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
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.InsertPreferenceEntry(entity);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSMS :: " + ex.ToString());
            }

            return result;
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
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.Create_Preference(preferenceEntity, User, Preference);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateContactInfoSMS :: " + ex.ToString());
            }

            return result;
        }

        #endregion

        #region EnrollPlayer

        /// <summary>
        /// Reads the spider configuration.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if XXXX, <c>false</c> otherwise.
        /// </returns>
        public bool ReadSpiderConfig()
        {
            bool isSpyderServiceEnabled = false;
            try
            {
                isSpyderServiceEnabled = ATILoyaltyLiteService.ReadSpiderConfig();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ReadSpiderConfig :: " + ex.ToString());
            }
            return isSpyderServiceEnabled;
        }

        #region DropDown/Comman
        /// <summary>
        /// Gets the identification type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>
        /// List&lt;IdentificationType&gt;.
        /// </returns>
        public List<IdentificationType> GetIdentificationTypeList(long? propertyId)
        {
            DataSet ds = new DataSet();
            List<IdentificationType> identificationType = new List<IdentificationType>();
            try
            {
                ds = ATILoyaltyLiteService.GetIdentificationTypeList(propertyId);
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    identificationType.Add(new IdentificationType
                    {
                        IdentificationTypeID = Convert.ToInt64(row["IdentificationTypeID"]),
                        IdentificationTypeData = Convert.ToString(row["IdentificationType"]),
                        IsSSN = Convert.ToBoolean(row["IsSSN"]),
                        IdentificationTypeMasterId = Convert.ToInt64(row["IdentificationTypeMasterID"])
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetIdentificationTypeList :: " + ex.ToString());
            }

            return identificationType;
        }
        /// <summary>
        /// Gets the prefix list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>
        /// List&lt;Prefix&gt;.
        /// </returns>
        public List<Prefix> GetPrefixList(long? propertyId)
        {
            DataSet ds = new DataSet();
            List<Prefix> prefix = new List<Prefix>();
            try
            {
                ds = ATILoyaltyLiteService.GetPrefixList(propertyId);
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    prefix.Add(new Prefix
                    {
                        TitleID = Convert.ToInt64(row["TitleID"]),
                        TitleDesc = Convert.ToString(row["Title"])
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetIdentificationTypeList :: " + ex.ToString());
            }

            return prefix;
        }
        /// <summary>
        /// Gets the suffix list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>
        /// List&lt;Suffix&gt;.
        /// </returns>
        public List<Suffix> GetSuffixList(long? propertyId)
        {
            DataSet ds = new DataSet();
            List<Suffix> suffix = new List<Suffix>();
            try
            {
                ds = ATILoyaltyLiteService.GetSuffixList(propertyId);
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    suffix.Add(new Suffix
                    {
                        SuffixID = Convert.ToString(row["Suffix"]),
                        SuffixDesc = Convert.ToString(row["Suffix"])
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetGenderList :: " + ex.ToString());
            }

            return suffix;
        }

        /// <summary>
        /// Gets the enrollment type list.
        /// </summary>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="enrollmentTypeId">The enrollment type identifier.</param>
        /// <returns>
        /// List&lt;EnrollmentType&gt;.
        /// </returns>
        public List<EnrollmentType> GetEnrollmentTypeList(bool active, long? PropertyID, long? enrollmentTypeId)
        {
            DataSet ds = new DataSet();
            List<EnrollmentType> enrollmentType = new List<EnrollmentType>();
            try
            {
                ds = ATILoyaltyLiteService.GetEnrollmentTypeList(active, PropertyID, enrollmentTypeId);
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    enrollmentType.Add(new EnrollmentType
                    {
                        EnrollmentTypeID = Convert.ToInt64(row["ID"]),
                        EnrollmentName = Convert.ToString(row["Name"]),
                        EnrollmentTypeMasterId = Convert.ToInt64(row["AccountTypeMasterID"]),
                        Default = Convert.ToBoolean(row["Default"]),
                        Credit = Convert.ToBoolean(row["Credit"]),
                        Limited = Convert.ToBoolean(row["Limited"]),
                        Temporary = Convert.ToBoolean(row["Temporary"]),
                        PropertyId = Convert.ToInt64(row["PropertyID"]),
                        AccountTypeMasterID = Convert.ToInt64(row["AccountTypeMasterID"]),
                        IsEnrollmentDefault = Convert.ToBoolean(row[GlobalConstants.IS_ENROLLMENT_DEFAULT])
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEnrollmentTypeList :: " + ex.ToString());
            }

            return enrollmentType;
        }

        /// <summary>
        /// This method returns enrollment defaults list set by user.
        /// </summary>
        /// <returns></returns>
        public List<EnrollmentDefault> GetEnrollmentDefaultList()
        {
            DataSet ds;
            List<EnrollmentDefault> enrollmentDefaultList = new List<EnrollmentDefault>();
            try
            {
                ds = ATILoyaltyLiteService.GetEnrollmentDefaultList();
                if (ds.HasData())
                {
                    enrollmentDefaultList = ConversionHelper.ConvertDataTableToList<EnrollmentDefault>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            return enrollmentDefaultList;
        }

        /// <summary>
        /// Gets the gender list.
        /// </summary>
        /// <returns>
        /// List&lt;TypeInfo&gt;.
        /// </returns>
        public List<ATI.Loyalty.Lite.Entity.TypeInfo> GetGenderList()
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> genders = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                genders = ATILoyaltyLiteService.GetGenderType();

            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetGenderList :: " + ex.ToString());
            }
            return genders;
        }
        /// <summary>
        /// Gets the nationality list.
        /// </summary>
        /// <returns>
        /// List&lt;Nationality&gt;.
        /// </returns>
        public List<Nationality> GetNationalityList()
        {
            DataSet ds = new DataSet();
            List<Nationality> nationality = new List<Nationality>();
            try
            {
                ds = ATILoyaltyLiteService.GetNationalityList();
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    nationality.Add(new Nationality
                    {
                        NationalityID = Convert.ToInt64(row["NationalityID"]),
                        Name = Convert.ToString(row["Name"])
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetGenderList :: " + ex.ToString());
            }

            return nationality;
        }

        /// <summary>
        /// Gets the state code list.
        /// </summary>
        /// <param name="countryCodeId">The country code identifier.</param>
        /// <returns>
        /// List&lt;StateCodeList&gt;.
        /// </returns>
        public List<StateCodeList> GetStateCodeList(long? countryCodeId = null, string stateCode = "")
        {
            DataSet ds = new DataSet();
            List<StateCodeList> stateCodeList = new List<StateCodeList>();
            try
            {
                ds = ATILoyaltyLiteService.GetStateCodeList(countryCodeId, stateCode);
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    stateCodeList.Add(new StateCodeList
                    {
                        StateCodeId = Convert.ToInt64(row["StateCodeId"]),
                        StateCodeDesc = Convert.ToString(row["StateCodeDesc"])
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetStateCodeList :: " + ex.ToString());
            }

            return stateCodeList;
        }

        /// <summary>
        /// Gets the next univeral player identifier.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public string GetNextUniveralPlayerId()
        {
            string ds = "";
            try
            {
                ds = ATILoyaltyLiteService.GetNextUniveralPlayerId();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetNextUniveralPlayerId :: " + ex.ToString());
            }
            return ds;
        }
        #endregion

        #region Player Identity

        /// <summary>
        /// Updates the player.
        /// </summary>
        /// <param name="playerInfo">The player information.</param>
        /// <returns>
        /// System.Int64.
        /// </returns>
        public long UpdatePlayer(PlayerEnrollmentInfo playerInfo)
        {
            long playerId = 0;
            try
            {
                playerId = ATILoyaltyLiteService.UpdatePlayer(playerInfo);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdatePlayer :: " + ex.ToString());
            }
            return playerId;
        }

        /// <summary>
        /// Inserts the player.
        /// </summary>
        /// <param name="playerInfo">The player information.</param>
        /// <returns>
        /// EnrollmentSpyder.
        /// </returns>
        public EnrollmentSpyder InsertPlayer(PlayerEnrollmentInfo playerInfo)
        {
            string universalPlayerId = string.Empty;
            EnrollmentSpyder objEnrollmentSpyder = new EnrollmentSpyder();
            try
            {
                objEnrollmentSpyder = ATILoyaltyLiteService.InsertPlayer(playerInfo, out universalPlayerId);
                ClientManager.EnrollmentnewUniversalPlayerId = universalPlayerId;
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertPlayer :: " + ex.ToString());
            }
            return objEnrollmentSpyder;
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
            var lstObjPlayerInfo = new PlayerEnrollmentInfo();
            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteService.GetPlayerInfo(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerInfo :: " + ex.ToString());
            }
            return lstObjPlayerInfo;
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
        public long DeleteAddress(PlayerAddress address)
        {
            long addressId = 0;
            try
            {
                addressId = ATILoyaltyLiteService.DeleteAddress(address);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager DeleteAddress :: " + ex.ToString());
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
        public long UpdateAddress(PlayerAddress address)
        {
            long addressId = 0;
            try
            {
                addressId = ATILoyaltyLiteService.UpdateAddress(address, GetEnableContactVerification());
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateAddress :: " + ex.ToString());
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
        public long InsertAddress(PlayerAddress address)
        {
            long addressId = 0;
            try
            {
                addressId = ATILoyaltyLiteService.InsertAddress(address, GetEnableContactVerification());
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertAddress :: " + ex.ToString());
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
        public List<PlayerAddress> GetAddress(long playerId, long? playerAddressId)
        {
            var lstObjPlayerInfo = new List<PlayerAddress>();
            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteService.GetAddress(playerId, playerAddressId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetAddress :: " + ex.ToString());
            }

            return lstObjPlayerInfo;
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
        public long DeleteIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            try
            {
                identificationId = ATILoyaltyLiteService.DeleteIdentification(identity);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager DeleteIdentification :: " + ex.ToString());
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
        public long InsertIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            try
            {
                identificationId = ATILoyaltyLiteService.InsertIdentification(identity);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertIdentification :: " + ex.ToString());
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
        public long UpdateIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            try
            {
                identificationId = ATILoyaltyLiteService.UpdateIdentification(identity);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateIdentification :: " + ex.ToString());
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
        public List<PlayerIdentification> GetIdentification(long playerId, long? playerIdentificationId)
        {
            var lstObjPlayerInfo = new List<PlayerIdentification>();
            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteService.GetIdentification(playerId, playerIdentificationId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetIdentification :: " + ex.ToString());
            }

            return lstObjPlayerInfo;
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
        public long DeleteEmail(PlayerEmail email)
        {
            long emailId = 0;
            try
            {
                emailId = ATILoyaltyLiteService.DeleteEmail(email);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager DeleteEmail :: " + ex.ToString());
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
        public long UpdateEmail(PlayerEmail email)
        {
            long emailId = 0;
            try
            {
                emailId = ATILoyaltyLiteService.UpdateEmail(email, GetEnableContactVerification());
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateEmail :: " + ex.ToString());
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
        public long InsertEmail(PlayerEmail email)
        {
            long emailId = 0;
            try
            {
                emailId = ATILoyaltyLiteService.InsertEmail(email, GetEnableContactVerification());
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertEmail :: " + ex.ToString());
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
        public List<PlayerEmail> GetEmail(long playerId, long? playerEmailId)
        {
            var lstObjPlayerInfo = new List<PlayerEmail>();

            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteService.GetEmail(playerId, playerEmailId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEmail :: " + ex.ToString());
            }

            return lstObjPlayerInfo;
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
        public long DeletePhone(PlayerPhone phone)
        {
            long phoneId = 0;
            try
            {
                phoneId = ATILoyaltyLiteService.DeletePhone(phone);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager DeletePhone :: " + ex.ToString());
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
        public long UpdatePhone(PlayerPhone phone)
        {
            long phoneId = 0;
            try
            {
                phoneId = ATILoyaltyLiteService.UpdatePhone(phone);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdatePhone :: " + ex.ToString());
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
        public long InsertPhone(PlayerPhone phone)
        {
            long phoneId = 0;
            try
            {
                phoneId = ATILoyaltyLiteService.InsertPhone(phone);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertPhone :: " + ex.ToString());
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
        public List<PlayerPhone> GetPhone(long playerId, long? playerPhoneId)
        {
            var lstObjPlayerInfo = new List<PlayerPhone>();
            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteService.GetPhone(playerId, playerPhoneId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPhone :: " + ex.ToString());
            }

            return lstObjPlayerInfo;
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
        public long DeleteSms(ContactSMS contactSms)
        {
            long saved = 0;
            try
            {
                saved = ATILoyaltyLiteService.DeleteSms(contactSms);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager DeleteSms :: " + ex.ToString());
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
        public int UpdateSms(ContactSMS contactSms)
        {
            int saved = 0;
            try
            {
                saved = ATILoyaltyLiteService.UpdateSms(contactSms);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateSms :: " + ex.ToString());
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
        public int InsertSms(ContactSMS contactSms)
        {
            int saved = 0;

            try
            {
                saved = ATILoyaltyLiteService.InsertSms(contactSms);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertSms :: " + ex.ToString());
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
        public List<ContactSMS> GetSms(long playerId, long? playerSmsid)
        {
            var lstObjPlayerInfo = new List<ContactSMS>();

            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteService.GetSms(playerId, playerSmsid);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetSms :: " + ex.ToString());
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
        public long DeleteSocial(ContactSocial contactSocial)
        {
            long saved = 0;
            try
            {
                saved = ATILoyaltyLiteService.DeleteSocial(contactSocial);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager DeleteSocial :: " + ex.ToString());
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
        public int UpdateSocial(ContactSocial contactSocial)
        {
            int saved = 0;
            try
            {
                saved = ATILoyaltyLiteService.UpdateSocial(contactSocial);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateSocial :: " + ex.ToString());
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
        public int InsertSocial(ContactSocial contactSocial)
        {
            int saved = 0;

            try
            {
                saved = ATILoyaltyLiteService.InsertSocial(contactSocial);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertSocial :: " + ex.ToString());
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
        public List<ContactSocial> GetSocial(long playerId, long? playerSocialId)
        {
            var lstObjPlayerInfo = new List<ContactSocial>();
            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteService.GetSocial(playerId, playerSocialId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetSocial :: " + ex.ToString());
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
        public long InsUpdPin(EnrollPlayerPin pinInfo)
        {
            long playerId = 0;
            try
            {
                playerId = ATILoyaltyLiteService.InsUpdPin(pinInfo);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsUpdPin :: " + ex.ToString());
            }
            return playerId;
        }

        /// <summary>
        /// Gets the encryption key.
        /// </summary>
        /// <returns>
        /// System.String.
        /// </returns>
        public string getEncryptionKey()
        {
            string encryptionKey = string.Empty;
            try
            {
                encryptionKey = ATILoyaltyLiteService.getEncryptionKey();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getNineDigitPlayerId :: " + ex.ToString());
            }

            return encryptionKey;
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
        public bool AddPin(long PlayerId, string EncryptionKey, long DefaultProprtyId, string Pin, string UserHostAddress, string LoginName)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteService.AddPin(PlayerId, EncryptionKey, DefaultProprtyId, Pin, UserHostAddress, LoginName);
            }
            catch (Exception ex)
            {

                logEvent(LogLevel.ERROR, "Error in Client Manager getNineDigitPlayerId :: " + ex.ToString());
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
        /// List&lt;PlayerDuplicateAccount&gt;.
        /// </returns>
        public List<PlayerDuplicateAccount> GetDuplicateAccount(string firstName, string lastName, DateTime? birthDate, string gender, string city, string state, string address, string identificationType, string identificationId)
        {
            DataSet ds;
            List<PlayerDuplicateAccount> duplicate = new List<PlayerDuplicateAccount>();
            try
            {
                ds = ATILoyaltyLiteService.GetDuplicateAccount(firstName, lastName, birthDate, gender, city, state, address, identificationType, identificationId);
                if (ds.HasData())
                {
                    string encryptedIdNumber;
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        encryptedIdNumber = DBUtil.Parse<string>(row[PLAYERIDENTIFICATIONNUMBER], string.Empty);
                        duplicate.Add(new PlayerDuplicateAccount
                        {
                            AccountNumber = DBUtil.Parse<string>(row[GlobalConstants.UNIVERSAL_PLAYER_ID], string.Empty),
                            Name = DBUtil.Parse<string>(row[GlobalConstants.PLAYER_NAME], string.Empty),
                            DOB = DBUtil.Parse<DateTime>(row[GlobalConstants.BIRTHDATE], DateTime.MinValue),
                            Gender = DBUtil.Parse<string>(row[GlobalConstants.GENDER], string.Empty),
                            State = DBUtil.Parse<string>(row[GlobalConstants.STATE_CODE], string.Empty),
                            City = DBUtil.Parse<string>(row[GlobalConstants.CITY], string.Empty),
                            Tier = DBUtil.Parse<string>(row[GlobalConstants.TIER_NAME], string.Empty),
                            Matches = DBUtil.Parse<string>(row[GlobalConstants.MATCH], string.Empty),
                            IsDAP = DBUtil.Parse<bool>(row[GlobalConstants.IS_DAP], false),
                            IsMergedVictim = DBUtil.Parse<bool>(row[GlobalConstants.IS_MEREGED_VICTIM], false),
                            IsDeceased = DBUtil.Parse<bool>(row[GlobalConstants.IS_DECEASED], false),
                            IsConfigurableExclusion = DBUtil.Parse<bool>(row[GlobalConstants.IS_CONFIGURABLE_EXCLUSION], false),
                            IsSelfExclusion = DBUtil.Parse<bool>(row[GlobalConstants.IS_SELF_EXCLUSION], false),
                            HasDapPlan = (DBUtil.Parse<bool>(row[GlobalConstants.IS_DAP]) || DBUtil.Parse<bool>(row[GlobalConstants.IS_SELF_EXCLUSION])) ? true : false,
                            Status = CommonMethods.GetAccountStatusString(row),
                            PlayerID = DBUtil.Parse<Int64>(row[GlobalConstants.PLAYER_ID_CONST]),
                            PlayerIdentificationNumber = string.IsNullOrEmpty(encryptedIdNumber) ? encryptedIdNumber :
                            DBUtil.Parse<bool>(row[Primary], false) ? EncryptionUtil.Decrypt(encryptedIdNumber, EncryptionKey) : string.Empty
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            return duplicate;
        }

        /// <summary>
        /// Gets the duplicate account detail.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public DataSet GetDuplicateAccountDetail(long playerId)
        {
            var ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.GetDuplicateAccountDetail(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetDuplicateAccountDetail :: " + ex.ToString());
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
        public DataSet GetPropertyPlay(long playerId)
        {
            var ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.GetPropertyPlay(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPropertyPlay :: " + ex.ToString());
            }
            return ds;
        }
        #endregion

        #region Status
        /// <summary>
        /// Gets the contact type status.
        /// </summary>
        /// <returns>
        /// List&lt;TelephoneStatus&gt;.
        /// </returns>
        public List<TelephoneStatus> GetContactTypeStatus()
        {
            DataSet ds = new DataSet();
            List<TelephoneStatus> telephoneStatus = new List<TelephoneStatus>();
            try
            {
                ds = ATILoyaltyLiteService.GetContactTypeStatus();
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    telephoneStatus.Add(new TelephoneStatus
                    {
                        ID = Convert.ToInt64(row["ID"]),
                        Description = Convert.ToString(row["Description"])
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetContactTypeStatus :: " + ex.ToString());
            }
            return telephoneStatus;
        }
        #endregion

        #region Get Requried Feild
        /// <summary>
        /// Gets the enrollment required field.
        /// </summary>
        /// <param name="EnrollmentTypeID">The enrollment type identifier.</param>
        /// <returns>
        /// EnrollmentTypeCriteria.
        /// </returns>
        public EnrollmentTypeCriteria GetEnrollmentRequiredField(long? EnrollmentTypeID)
        {
            EnrollmentTypeCriteria enrollmentTypeCriteria = new EnrollmentTypeCriteria();
            try
            {
                enrollmentTypeCriteria = ATILoyaltyLiteService.GetEnrollmentRequiredField(EnrollmentTypeID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateSocial :: " + ex.ToString());
            }
            return enrollmentTypeCriteria;
        }

        /// <summary>
        /// Gets the other criteria.
        /// </summary>
        /// <returns>
        /// OtherCriteria.
        /// </returns>
        public OtherCriteria GetOtherCriteria()
        {
            OtherCriteria otherCriteria = new OtherCriteria();

            try
            {
                otherCriteria = ATILoyaltyLiteService.GetOtherCriteria();
                if (otherCriteria.ExceptionCount > 0)
                    otherCriteria.enrollmentException = ATILoyaltyLiteService.GetEnrollmentException();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetOtherCriteria :: " + ex.ToString());
            }
            return otherCriteria;
        }
        /// <summary>
        /// Gets the identification fields.
        /// </summary>
        /// <param name="IdentificationMasterID">The identification master identifier.</param>
        /// <returns>
        /// List&lt;IdentificationTypeField&gt;.
        /// </returns>
        public List<IdentificationTypeField> GetIdentificationFields(long IdentificationMasterID)
        {
            List<IdentificationTypeField> lstIdentificationTypeField = new List<IdentificationTypeField>();

            try
            {
                lstIdentificationTypeField = ATILoyaltyLiteService.GetIdentificationFields(IdentificationMasterID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetIdentificationFields :: " + ex.ToString());
            }
            return lstIdentificationTypeField;
        }
        #endregion Get Required Feild
        #region GetIdentificationDetails and flags
        /// <summary>
        /// Gets the indentification validation check.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// System.String.
        /// </returns>
        public string GetIndentificationValidationCheck(long playerId)
        {
            string id = "";
            var ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.GetIndentificationValidationCheck(playerId);
                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            id = ds.Tables[0].Rows[0]["PlayerIdentificationID"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetIndentificationValidationCheck :: " + ex.ToString());
            }
            return id;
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
            try
            {
                result = ATILoyaltyLiteService.CheckTempAccount(PlayerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager CheckTempAccount :: " + ex.ToString());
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
            try
            {
                result = ATILoyaltyLiteService.CheckTempAddressFlag(PlayerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager CheckTempAddressFlag :: " + ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Determines whether [is player pin locked] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player pin locked] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerPinLocked(long PlayerID)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteService.IsPlayerPinLocked(PlayerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager IsPlayerPinLocked :: " + ex.ToString());
            }
            return result;
        }

        public List<Ati.Buckets.Models.BO.BalanceExpiration> GetPlayerBucketExceptions(long PlayerID)
        {
            List<Ati.Buckets.Models.BO.BalanceExpiration> lstBalanceExpiration = new List<Ati.Buckets.Models.BO.BalanceExpiration>();
            try
            {
                lstBalanceExpiration = ATILoyaltyLiteService.IsPlayerBucketBalanceExceptionApplied(PlayerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager IsPlayerBucketBalanceExceptionApplied :: " + ex.ToString());
            }
            return lstBalanceExpiration;
        }

        public static int ApplyException(Ati.Buckets.Models.BO.BalanceExpiration balanceExpiration)
        {
            int result = -1;
            try
            {
                result = ATILoyaltyLiteService.ApplyExceptions(balanceExpiration);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ApplyException :: " + ex.ToString());
            }
            return result;
        }
        #endregion
        #endregion

        /// <summary>
        /// Gets the scan data by key.
        /// </summary>
        /// <param name="ScanDataKey">The scan data key.</param>
        /// <param name="propertyId">Propertyid.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public DataSet GetScanDataByKey(string ScanDataKey, long propertyId)
        {
            DataSet returnValue = new DataSet();
            try
            {
                returnValue = ATILoyaltyLiteService.GetScanDataByKey(ScanDataKey, propertyId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetScanDataByKey :: " + ex.ToString());
            }

            return returnValue;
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
            try
            {
                _return = ATILoyaltyLiteService.IsTimeFrameOverlap(playerId, playerAddrId, startDate, endDate);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager IsTimeFrameOverlap :: " + ex.ToString());
            }
            return _return;
        }

        #region EventBlocks
        /// <summary>
        /// Gets the event blocks.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="statusList">The status list.</param>
        /// <returns>
        /// List&lt;EventBlocks&gt;.
        /// </returns>
        public List<EventBlocks> GetEventBlocks(long playerid, string statusList)
        {
            List<EventBlocks> lstBlocks = new List<EventBlocks>();
            try
            {
                lstBlocks = ATILoyaltyLiteService.GetEventBlocks(playerid, statusList);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEventBlocks :: " + ex.ToString());
            }
            return lstBlocks;
        }
        /// <summary>
        /// Gets the guest list.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="eventID">The event identifier.</param>
        /// <param name="blockAllocationId">The block allocation identifier.</param>
        /// <returns>
        /// List&lt;GuestList&gt;.
        /// </returns>
        public List<GuestList> GetGuestList(long playerid, long eventID, long blockAllocationId)
        {
            List<GuestList> lstGuestList = new List<GuestList>();
            try
            {
                lstGuestList = ATILoyaltyLiteService.GetGuestList(playerid, eventID, blockAllocationId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetGuestList :: " + ex.ToString());
            }
            return lstGuestList;
        }
        /// <summary>
        /// Gets the event schedule.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="ADUserGroup">The ad user group.</param>
        /// <returns>
        /// List&lt;EventSchedule&gt;.
        /// </returns>
        public List<EventSchedule> GetEventSchedule(long playerid, String ADUserGroup)
        {
            List<EventSchedule> lstSchedule = new List<EventSchedule>();
            try
            {
                lstSchedule = ATILoyaltyLiteService.GetEventSchedule(playerid, ADUserGroup);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEventSchedule :: " + ex.ToString());
            }
            return lstSchedule;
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
        public List<EventSchedule> GetEventScheduleByEvent(long playerid, long eventid, long BlockAllocationID)
        {
            List<EventSchedule> lstSchedule = new List<EventSchedule>();
            try
            {
                lstSchedule = ATILoyaltyLiteService.GetEventScheduleByEvent(playerid, eventid, BlockAllocationID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEventSchedule :: " + ex.ToString());
            }
            return lstSchedule;
        }


        /// <summary>
        /// Gets the event shedule block.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <returns>
        /// List&lt;EventSheduleBlock&gt;.
        /// </returns>
        public List<EventSheduleBlock> GetEventSheduleBlock(long eventId)
        {
            List<EventSheduleBlock> lstEventSheduleBlocks = new List<EventSheduleBlock>();
            try
            {
                lstEventSheduleBlocks = ATILoyaltyLiteService.GetEventSheduleBlock(eventId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEventSheduleBlock :: " + ex.ToString());
            }
            return lstEventSheduleBlocks;
        }


        /// <summary>
        /// Gets the block allocation status.
        /// </summary>
        /// <returns>
        /// List&lt;BlockAllocationStatus&gt;.
        /// </returns>
        public List<BlockAllocationStatus> GetBlockAllocationStatus()
        {
            List<BlockAllocationStatus> lstStatus = new List<BlockAllocationStatus>();
            try
            {
                lstStatus = ATILoyaltyLiteService.GetBlockAllocationStatus();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetBlockAllocationStatus :: " + ex.ToString());
            }
            return lstStatus;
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
        public long InsertBlockAllocation(long playerid, long EventScheduleBlockID, long allocationStatusID, int allocationCount, string CreatedBy, long defaultPropertyID)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.InsertBlockAllocation(playerid, EventScheduleBlockID, allocationStatusID, allocationCount, CreatedBy, defaultPropertyID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertBlockAllocation :: " + ex.ToString());
            }
            return result;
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
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.InsertBlockAllocationGuest(playeid, BlockallocationID, CreatedBy);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertBlockAllocationGuest :: " + ex.ToString());
            }
            return result;
        }


        /// <summary>
        /// Gets the event block count.
        /// </summary>
        /// <param name="evenScheduleBlocktId">The even schedule blockt identifier.</param>
        /// <returns>
        /// EventBlockCount.
        /// </returns>
        public EventBlockCount GetEventBlockCount(long evenScheduleBlocktId)
        {
            EventBlockCount objList = new EventBlockCount();
            try
            {
                objList = ATILoyaltyLiteService.GetEventBlockCount(evenScheduleBlocktId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEventBlockCount :: " + ex.ToString());
            }
            return objList;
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
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.DeleteBlockAllocationGuest(BlockallocationID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager DeleteBlockAllocationGuest :: " + ex.ToString());
            }
            return result;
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
            decimal result = 0;
            try
            {
                result = ATILoyaltyLiteService.UpdateBlockAllocation(blockallocationId, allocationStatusId, allocationCount, updatedBy, transactionId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateBlockAllocation :: " + ex.ToString());
            }
            return result;
        }
        #endregion

        /// <summary>
        /// Determines whether [has scheduled tours] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [has scheduled tours] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool HasScheduledTours(long PlayerID)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteService.HasScheduledTours(PlayerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager HasScheduledTours :: " + ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Gets the scheduled tours by player identifier.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="ActiveStatus">The active status.</param>
        /// <returns>
        /// List&lt;Tour&gt;.
        /// </returns>
        public List<Tour> GetScheduledToursByPlayerId(long playerid, bool? ActiveStatus = null)
        {
            List<Tour> lstGuestList = new List<Tour>();
            try
            {
                lstGuestList = ATILoyaltyLiteService.GetScheduledToursByPlayerId(playerid, ActiveStatus);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetGuestList :: " + ex.ToString());
            }
            return lstGuestList;
        }
        /// <summary>
        /// Gets the dap plan.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// DataSet.
        /// </returns>
        public DataSet GetDapPlan(long playerId)
        {
            var ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.GetPropertyDapPlan(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetDapPlan :: " + ex.ToString());
            }
            return ds;
        }

        /// <summary>
        /// Determines whether [is player promotion balance freeze] [the specified player identifier].
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player promotion balance freeze] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerPromotionBalanceFreeze(long playerId)
        {
            bool resp = false;
            try
            {
                resp = ATILoyaltyLiteService.IsPlayerPromotionBalanceFreeze(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager IsPlayerPromotionBalanceFreeze: " + ex.ToString());
            }
            return resp;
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
            var output = new List<PropertyDAPPlayerPlans>();
            try
            {
                output = ATILoyaltyLiteService.GetPropertyDAPbyPlayerID(playerId);

                logEvent(LogLevel.INFO, "Client Manager GetPropertyDAPbyPlayerID execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPropertyDAPbyPlayerID :: " + ex.ToString());
            }

            return output;
        }


        /// <summary>
        /// Method to get the User Transaction Log
        /// </summary>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="CorpPropCode">The corp property code.</param>
        /// <param name="FromDate">From date.</param>
        /// <param name="ToDate">To date.</param>
        /// <param name="TranID">The tran identifier.</param>
        /// <returns>
        /// ObservableCollection&lt;PlayerTransactionLogs&gt;.
        /// </returns>
        public ObservableCollection<PlayerTransactionLogs> getUserTransactionLog(string UserID = null, string CorpPropCode = null, DateTime? FromDate = null, DateTime? ToDate = null, long? TranID = null)
        {
            ObservableCollection<PlayerTransactionLogs> objPlayerTransactionLog = new ObservableCollection<PlayerTransactionLogs>();
            try
            {
                objPlayerTransactionLog = new ObservableCollection<PlayerTransactionLogs>(ATILoyaltyLiteService.getUserTransactionLog(UserID, CorpPropCode, FromDate, ToDate, TranID));
                logEvent(LogLevel.INFO, "Client Manager getUserTransactionLog execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getUserTransactionLog :: " + ex.ToString());
            }
            return objPlayerTransactionLog;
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
            ObservableCollection<PlayerTransactionLogs> objPlayerTransactionLog = new ObservableCollection<PlayerTransactionLogs>();
            try
            {
                objPlayerTransactionLog = new ObservableCollection<PlayerTransactionLogs>(ATILoyaltyLiteService.getPlayerTransactionLog(PlayerID, TranID));
                logEvent(LogLevel.INFO, "Client Manager getPlayerTransactionLog execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getPlayerTransactionLog :: " + ex.ToString());
            }
            return objPlayerTransactionLog;
        }


        /// <summary>
        /// Method to get the Transaction Log UserID
        /// </summary>
        /// <returns>
        /// List&lt;PlayerTransactionLogs&gt;.
        /// </returns>
        public List<PlayerTransactionLogs> getTransactionLogUserID()
        {
            List<PlayerTransactionLogs> objPlayerTransactionLog = new List<PlayerTransactionLogs>();
            try
            {
                objPlayerTransactionLog = ATILoyaltyLiteService.getTransactionLogUserID().ToList();
                logEvent(LogLevel.INFO, "Client Manager getTransactionLogUserID execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getTransactionLogUserID :: " + ex.ToString());
            }
            return objPlayerTransactionLog;
        }

        /// <summary>
        /// Gets the point transaction details.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// List&lt;PointDetailInfo&gt;.
        /// </returns>
        public List<PointDetailInfo> GetPointTransactionDetails(long PlayerID)
        {
            List<PointDetailInfo> result = new List<PointDetailInfo>();

            try
            {
                //   result = HAloService.GetPointTransactionDetails(PlayerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPointTransactionDetails :: " + ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Gets the configuration details by configuration value.
        /// </summary>
        /// <param name="StrCode">The string code.</param>
        /// <returns></returns>
        public string GetConfigDetailsByConfigValue(string StrCode)
        {
            string Configvalue2 = string.Empty;
            try
            {
                Configvalue2 = ATILoyaltyLiteService.GetConfigDetailsByConfigValue(StrCode);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetConfigDetailsByConfigValue :: " + ex.ToString());
            }
            return Configvalue2;
        }

        /// <summary>
        /// Get config detail list by id
        /// </summary>
        /// <param name="configID">config id</param>
        /// <returns>
        /// returns to detail list
        /// </returns>
        public List<ConfigDetailValues> GetConfigDetailsListById(long configID)
        {
            return ATILoyaltyLiteService.GetConfigDetailsListById(configID);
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
            long ret = 0;
            try
            {
                ret = ATILoyaltyLiteService.InsertCardTrackData(TrackData, playerID, strlogin);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetConfigDetailsByConfigValue :: " + ex.ToString());
            }
            return ret;
        }

        /// <summary>
        /// Gets the bucket types.
        /// </summary>
        /// <returns>
        /// List&lt;BucketDisplayName&gt;.
        /// </returns>
        public List<BucketDisplayName> GetBucketTypes()
        {

            List<BucketDisplayName> bucketTypes = new List<BucketDisplayName>();
            try
            {
                bucketTypes = ATILoyaltyLiteService.GetBuckets();
                logEvent(LogLevel.INFO, "Client Manager GetBucketTypes execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetBucketTypes :: " + ex.ToString());
            }
            return bucketTypes;
        }
        /// <summary>
        /// Gets the universal player by encore identifier.
        /// </summary>
        /// <param name="EncoreId">The encore identifier.</param>
        /// <returns></returns>
        public string GetUniversalPlayerByEncoreID(string EncoreId)
        {
            string result = string.Empty;
            try
            {
                result = ATILoyaltyLiteService.GetUniversalPlayerByEncoreID(EncoreId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetConfigDetailsByConfigValue :: " + ex.ToString());
            }
            return result;
        }

        public string ConvertFromNineDigitPlayerID(string strUnivPlayerId)
        {
            string result = string.Empty;
            try
            {
                result = ATILoyaltyLiteService.ConvertFromNineDigitPlayerID(strUnivPlayerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ConvertFromNineDigitPlayerID :: " + ex.ToString());
            }
            return result;
        }

        public bool IsAccountDigitConversionEnabled()
        {
            bool IsAccountDigitConversion = true;
            try
            {
                IsAccountDigitConversion = ATILoyaltyLiteService.IsAccountDigitConversionEnabled();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager IsAccountDigitConversionEnabled :: " + ex.ToString());
            }

            return IsAccountDigitConversion;
        }
        /// <summary>
        /// Validates the user for issue comp.
        /// </summary>
        /// <param name="OutletID">The outlet identifier.</param>
        /// <param name="ADGroupList">The ad group list.</param>
        /// <returns>
        /// List&lt;OutletInfo&gt;.
        /// </returns>
        public List<OutletInfo> ValidateUserForIssueComp(long OutletID, string ADGroupList)
        {
            List<OutletInfo> outletInfo = new List<OutletInfo>();
            try
            {
                outletInfo = ATILoyaltyLiteService.ValidateUserForIssueComp(OutletID, ADGroupList);
                logEvent(LogLevel.INFO, VALIDATE_USER_FOR_ISSUE_SUCCESSFUL);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, VALIDATE_USER_FOR_ISSUE_FAILED + ex.ToString());
            }
            return outletInfo;

        }

        public List<OutletInfo> GetOutlets(long outletId, string outletName, bool active)
        {
            List<OutletInfo> outlets = null;
            try
            {
                outlets = ATILoyaltyLiteService.GetOutlets(outletId, outletName, active);
                logEvent(LogLevel.INFO, GET_PLAYER_COMP_LIMITS_SUCCESS);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, GET_PLAYER_COMP_LIMITS_FAILURE + ex.ToString());
            }
            return outlets;
        }


        /// <summary>
        /// Gets the point transaction details.
        /// </summary>
        /// <param name="adjustmentDate">The adjustment date.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns>
        /// System.Nullable&lt;DateTime&gt;.
        /// </returns>
        public ExpirationRule GetDefaultPromoExpirationDate(DateTime? adjustmentDate, long propertyID)
        {
            ExpirationRule rule = new ExpirationRule();
            try
            {
                rule = ATILoyaltyLiteService.getDefaultPromoExpirationDate(adjustmentDate, propertyID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, ERROR_GET_PROMO_DEFAULT_EXPIRATION_DATE + ex.ToString());
            }
            return rule;
        }

        /// <summary>
        /// Checks the duplicate encore identifier.
        /// </summary>
        /// <param name="EncoreId">The encore identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="CardString">The card string.</param>
        /// <returns></returns>
        public DataSet CheckDuplicateEncoreID(string EncoreId, long PlayerID, string CardString)
        {
            DataSet result = new DataSet();
            try
            {
                result = ATILoyaltyLiteService.CheckDuplicateEncoreID(EncoreId, PlayerID, CardString);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetConfigDetailsByConfigValue :: " + ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Gets the player comp base balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public decimal GetPlayerCompBaseBalance(long playerID)
        {
            decimal Result = 0;
            try
            {
                Result = ATILoyaltyLiteService.GetPlayerCompBaseBalance(playerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerCompBaseBalance :: " + ex.ToString());
            }
            return Result;
        }

        /// <summary>
        /// Gets the player comp bonus balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public decimal GetPlayerCompBonusBalance(long playerID)
        {
            decimal Result = 0;
            try
            {
                Result = ATILoyaltyLiteService.GetPlayerCompBonusBalance(playerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerCompBonusBalance :: " + ex.ToString());
            }
            return Result;
        }
        /// <summary>
        /// Gets the player comp promo balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public decimal GetPlayerCompPromoBalance(long playerID)
        {
            decimal Result = 0;
            try
            {
                Result = ATILoyaltyLiteService.GetPlayerCompPromoBalance(playerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerCompPromoBalance :: " + ex.ToString());
            }
            return Result;
        }
        /// <summary>
        /// Gets the player cash back point base balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public decimal GetPlayerCashBackPointBaseBalance(long playerID)
        {
            decimal Result = 0;
            try
            {
                Result = ATILoyaltyLiteService.GetPlayerCashBackPointBaseBalance(playerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerCashBackPointBaseBalance :: " + ex.ToString());
            }
            return Result;
        }
        /// <summary>
        /// Gets the player cash back point bonus balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public decimal GetPlayerCashBackPointBonusBalance(long playerID)
        {
            decimal Result = 0;
            try
            {
                Result = ATILoyaltyLiteService.GetPlayerCashBackPointBonusBalance(playerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerCashBackPointBonusBalance :: " + ex.ToString());
            }
            return Result;
        }
        /// <summary>
        /// Gets the player cash back point promo balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public decimal GetPlayerCashBackPointPromoBalance(long playerID)
        {
            decimal Result = 0;
            try
            {
                Result = ATILoyaltyLiteService.GetPlayerCashBackPointPromoBalance(playerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerCashBackPointPromoBalance :: " + ex.ToString());
            }
            return Result;
        }

        /// <summary>
        /// Gets the frozen bucket balance list.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="bucketType">Type of the bucket.</param>
        /// <returns></returns>
        public List<BucketBalanceDataStore> GetFrozenBucketBalanceList(long playerID, BucketType bucketType)
        {
            List<BucketBalanceDataStore> resp = null;
            try
            {
                resp = ATILoyaltyLiteService.GetFrozenBucketBalance(playerID, bucketType);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetFrozenBucketBalanceList: " + ex.ToString());
            }
            return resp;
        }

        /// <summary>
        /// Uns the freeze bucket balance.
        /// </summary>
        /// <param name="frozenBucketBalanceList">The frozen bucket balance list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="propertyId">The property identifier.</param>
        public void UnFreezeBucketBalance(List<BucketBalanceDataStore> frozenBucketBalanceList, string updatedBy, long propertyId)
        {
            try
            {
                ATILoyaltyLiteService.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetFrozenBucketBalanceList: " + ex.ToString());
            }
        }
        /// <summary>
        /// Usps the uc l override log login result.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        public void USP_UC_L_OverrideLog_LoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogout = false)
        {
            try
            {
                ATILoyaltyLiteService.USP_UC_L_OverrideLog_LoginResult(userId, applicationName, result, propertyId, ipAddress, isLogout);
                logEvent(LogLevel.INFO, USP_UC_L_OVERRIDELOG_LOGINRESULT_SUCCESSFUL);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, USP_UC_L_OVERRIDELOG_LOGINRESULT_FAILED + ex.ToString());
            }
        }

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
            return ATILoyaltyLiteService.insertPlayerAccessLog(LogDateTime, UniversalPlayerID, UserName, PropertyID, AccountStatus, FailedAttemptFlag, Comments);
        }

        /// <summary>
        /// Gets the secondary user authorization configuration.
        /// </summary>
        /// <returns></returns>
        public bool getSecondaryUserAuthorizationConfig()
        {
            return ATILoyaltyLiteService.GetSecondaryUserAuthorizationConfig();
        }

        /// <summary>
        /// Validates the comp detail identifier.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="propertyid">The propertyid.</param>
        /// <param name="compDetailid">The comp detailid.</param>
        /// <param name="actionToInvoke">The action to invoke.</param>
        /// <returns></returns>
        public bool ValidateCompDetailID(long playerid, long propertyid, long compDetailid, Action actionToInvoke)
        {
            return ATILoyaltyLiteService.ValidateCompDetailID(null, playerid, propertyid, compDetailid, string.Empty, false);
        }

        /// <summary>
        /// Search for configurations
        /// </summary>
        /// <param name="searchCriteria">The search criteria.</param>
        /// <returns></returns>
        public List<LoyaltyConfiguration> SearchConfiguration(LoyaltyConfiguration searchCriteria)
        {
            return ATILoyaltyLiteService.SearchConfiguration(searchCriteria);
        }
        public DataSet AddRemoveDeaceasedFlag(long playerId, bool isPlayerDeceased, string userId)
        {
            DataSet ds;
            ds = ATILoyaltyLiteService.AddRemoveDeaceasedFlag(playerId, isPlayerDeceased, userId);
            return ds;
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
                eventBlocks = ATILoyaltyLiteService.GetEventBlockDetails(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEventBlockDetails :: " + ex.ToString());
            }
            return eventBlocks;
        }

        /// <summary>
        /// Gets the event block detail.
        /// </summary>
        /// <param name="scheduleBlockId">The schedule block identifier.</param>
        /// <returns></returns>
        public List<EventSheduleBlock> GetEventBlockDetail(long scheduleBlockId)
        {
            List<EventSheduleBlock> eventBlocks = new List<EventSheduleBlock>();
            try
            {
                eventBlocks = ATILoyaltyLiteService.GetEventBlockDetail(scheduleBlockId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEventBlockDetail :: " + ex.ToString());
            }
            return eventBlocks;
        }

        /// <summary>
        /// Gets any properties.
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
        public List<UC_X_Property> GetAnyProperties(long? PropertyID = null, string PropertyName = null, string PropertyDesc = null, bool? Active = null, long? RegionID = null, string CorpProp = null, string CorpPropMsg = null, bool? CalcTierPoints = null, bool? CalcComps = null, bool? CalcPoints = null, bool? IncludeFreePlay = null, string TimeZone = null, int? TimeZoneDiff = null, string CreatedBy = null, DateTime? CreatedDate = null, DateTime? UpdatedDate = null, string UpdatedBy = null, bool? DayLightSavingEnabled = null, bool? CompOnDAP = null)
        {
            List<UC_X_Property> properties = new List<UC_X_Property>();
            try
            {
                properties = ATILoyaltyLiteService.GetAllProperties(PropertyID, PropertyName, PropertyDesc, Active, RegionID, CorpProp, CorpPropMsg, CalcTierPoints, CalcComps, CalcPoints, IncludeFreePlay, TimeZone, TimeZoneDiff, CreatedBy, CreatedDate, UpdatedDate, UpdatedBy, DayLightSavingEnabled, CompOnDAP);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetAnyProperties :: " + ex.ToString());
            }
            return properties;
        }

        /// <summary>
        /// Gets the name of the active properties by.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="propList">The property list.</param>
        /// <returns></returns>
        public DataSet GetActivePropertiesByName(string name = null, string propList = null)
        {
            DataSet result = null;
            try
            {
                result = ATILoyaltyLiteService.GetActivePropertiesByName(name, propList);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetActivePropertiesByName :: " + ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Determines whether [is player checked in] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player checked in] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerCheckedIn(long playerID)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteService.IsPlayerCheckedIn(playerID, ClientManager.adGroups);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager IsPlayerCheckedIn :: " + ex.ToString());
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
            try
            {
                result = ATILoyaltyLiteService.IsPlayerInHouse(playerID, propertyID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager IsPlayerInHouse :: " + ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Gets the player external flags.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>List of player flags</returns>
        public List<string> GetPlayerExternalFlags(long playerId)
        {
            var playerFlags = new List<string>();
            try
            {
                playerFlags = ATILoyaltyLiteService.GetPlayerExternalFlags(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerExternalFlags :: " + ex.ToString());
            }
            return playerFlags;
        }

        /// <summary>
        /// Logs the information.
        /// </summary>
        /// <param name="logLevel">The log level.</param>
        /// <param name="description">The description.</param>
        public void LogInformation(LogLevel logLevel, string description, [CallerMemberName] string callerMethodName = "", [CallerFilePath] string FiilePath = "", [CallerLineNumber] int lineNumber = 0)
        {
            logEvent(logLevel, description, callerMethodName, FiilePath, lineNumber);
        }
        public List<ATI.Loyalty.Lite.Entity.ExclusionPlan> GetAllConfigurableExclusion(long? exclusionId = null, bool isIncludeRestrictedList = false, bool? active = null, string adGroups = "", long patronId = 0)
        {
            List<ATI.Loyalty.Lite.Entity.ExclusionPlan> lstExclusionPlan = null;
            try
            {
                lstExclusionPlan = ATILoyaltyLiteService.GetAllConfigurableExclusion(exclusionId, isIncludeRestrictedList, active, adGroups, patronId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetAllConfigurableExclusion: " + ex.ToString());
            }
            return lstExclusionPlan;
        }

        public long AssignExclusionToPatron(ATI.Loyalty.Lite.Entity.ExclusionPlan exclusionPlan, long patronId, DateTime startDate, DateTime? endDate)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.AssignExclusionToPatron(exclusionPlan, patronId, startDate, endDate);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager AssignExclusionToPatron: " + ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Gets the patron exclusions.
        /// </summary>
        /// <param name="patronId">The patron identifier.</param>
        /// <param name="currentDate">The current date.</param>
        /// <param name="userGroup">The user group.</param>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="isIncludeRestrictedList">if set to <c>true</c> [is include restricted list].</param>
        /// <returns></returns>
        public List<ATI.Loyalty.Lite.Entity.ExclusionPlan> GetPatronExclusions(long patronId, DateTimeOffset currentDate, string userGroup, bool active = true, bool isIncludeRestrictedList = false)
        {
            List<ATI.Loyalty.Lite.Entity.ExclusionPlan> lstExclusionPlan = null;
            try
            {
                lstExclusionPlan = ATILoyaltyLiteService.GetPatronExclusions(patronId, currentDate, userGroup, active, isIncludeRestrictedList).
                    OrderBy(d => d.StatusCode).
                    ThenByDescending(d => d.EndDate == "NA" ? DateTime.MaxValue : Convert.ToDateTime(d.EndDate)).ToList();
                if (lstExclusionPlan != null && lstExclusionPlan.Count > 0)
                {
                    lstExclusionPlan.ForEach(x =>
                    {
                        x.TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(x.TransactionDTO.UtcDateTime), TimeZoneInfo.Local);
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPatronExclusions: " + ex.ToString());
            }
            return lstExclusionPlan;
        }
        /// <summary>
        /// Gets the player archival activity.
        /// </summary>        
        /// <param name="playerId">The player identifier.</param>          
        /// <returns></returns>
        public DataTable GetPlayerArchivalActivity(long playerId)
        {
            DataTable dtPlayerArchival = new DataTable();
            try
            {
                dtPlayerArchival = ATILoyaltyLiteService.GetPlayerArchivalActivity(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerArchivalActivity: " + ex.ToString());
            }
            return dtPlayerArchival;
        }

        /// <summary>
        /// Gets the player archival activity.
        /// </summary>        
        /// <param name="playerId">The player identifier.</param>  
        /// <param name="defaultPropertyId">The User Default Property identifier.</param>
        /// <returns></returns>
        public DataTable GetArchivalLastActivity(long playerId, long defaultPropertyId)
        {
            DataTable dtPlayerArchival = new DataTable();
            try
            {
                dtPlayerArchival = ATILoyaltyLiteService.GetArchivalLastActivity(playerId, defaultPropertyId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerArchivalActivity: " + ex.ToString());
            }
            return dtPlayerArchival;
        }
        public DataSet InsertIntoPlayerArchivingDetailsMassUpload(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId)
        {
            DataSet dsPlayerMassUploadIns = new DataSet();
            try
            {
                dsPlayerMassUploadIns = ATILoyaltyLiteService.InsertIntoPlayerArchivingDetailsMassUpload(playerArchivalData, operationType, userId, source, authorizerId, stopCodeStatus, fromStopCodeStatus, isUniverse, archiveFlag, propertyId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager SetPlayerArchive: " + ex.ToString());
            }
            return dsPlayerMassUploadIns;
        }
        public bool UpdatePlayerArchivingDetailsStopStatusCode(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId, DataTable propertiesGamingDates = null)
        {
            bool updateStatus = false;
            try
            {
                updateStatus = ATILoyaltyLiteService.UpdatePlayerArchivingDetailsStopStatusCode(playerArchivalData, operationType, userId, source, authorizerId, stopCodeStatus, fromStopCodeStatus, isUniverse, archiveFlag, propertyId, propertiesGamingDates);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager SetPlayerArchive: " + ex.ToString());
            }
            return updateStatus;
        }
        public bool UpdateNotArchivePlayer(PlayerUnArchive unArchive)
        {
            bool updateStatus = false;
            try
            {
                updateStatus = ATILoyaltyLiteService.UpdateNotArchivePlayer(unArchive);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager SetPlayerArchive: " + ex.ToString());
            }
            return updateStatus;
        }
        /// <summary>
        /// Gets the login details.
        /// </summary>
        /// <param name="domain">The domain identifier.</param>
        /// <param name="userName">The userName identifier.</param>
        /// <returns></returns>
        public UserLoginDataStore GetLoginDetails(string domain, string userName)
        {
            UserLoginDataStore objLogin = new UserLoginDataStore();
            try
            {
                objLogin = ATILoyaltyLiteService.GetLoginDetails(domain, userName);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetLoginDetails: " + ex.ToString());
            }
            return objLogin;
        }
        public List<PlayerExclusionFlagStatus> GetPatronExclusionStatus(long PlayerId, DateTimeOffset currentDate)
        {
            var output = new List<PlayerExclusionFlagStatus>();
            try
            {
                output = ATILoyaltyLiteService.GetPatronExclusionStatus(PlayerId, currentDate);

                logEvent(LogLevel.INFO, String.Format("{0}", "Client Manager GetPlayerExclusionPlanStatus execution successful."));
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, String.Format("{0}:: {1}", "Error in Client Manager GetPropertyDAPbyPlayerID :: " + ex.ToString()));
            }

            return output;
        }

        /// <summary>
        /// Gets the earning hotel rating by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public List<EarningHotelRating> GetEarningHotelRatingById(long iRatingId)
        {
            var output = new List<EarningHotelRating>();

            try
            {
                output = ATILoyaltyLiteService.GetEarningHotelRatingById(iRatingId);

                logEvent(LogLevel.INFO, "Client Manager GetEarningHotelRatingById execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEarningHotelRatingById :: " + ex.ToString());
            }

            return output;
        }

        /// <summary>
        /// Gets the earning parimutuel rating by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public List<EarningParimutuelRating> GetEarningParimutuelRatingById(long iRatingId)
        {
            var output = new List<EarningParimutuelRating>();

            try
            {
                output = ATILoyaltyLiteService.GetEarningParimutuelRatingById(iRatingId);

                logEvent(LogLevel.INFO, "Client Manager GetEarningParimutuelRatingById execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEarningParimutuelRatingById :: " + ex.ToString());
            }

            return output;
        }

        public List<EarningRatingOtherDetail> GetEarningOtherRatingById(long iRatingId)
        {
            var output = new List<EarningRatingOtherDetail>();

            try
            {
                output = ATILoyaltyLiteService.GetEarningOtherRatingById(iRatingId);

                logEvent(LogLevel.INFO, "Client Manager GetEarningOtherRatingById execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetEarningOtherRatingById :: " + ex.ToString());
            }

            return output;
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
        /// <returns></returns>
        public int InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue, string StrOriginalValue, long lnPlayerID, long lnPropertyID, OverRideType lnOverrideTypeId, string StrCreatedBy, long transactionID, long? reasonID, bool? passwordUsed)
        {
            int result = 0;
            long? passwordUsedValue = passwordUsed == true ? 1 : 0;

            try
            {
                result = ATILoyaltyLiteService.InsertOverridingLog(strIPAddress, strComments, strSupervisorLogin, strLoginUserName, strNewValue, StrOriginalValue, lnPlayerID, lnPropertyID, (ATI.Loyalty.Lite.Entity.Enum.OverRideType)lnOverrideTypeId, StrCreatedBy, transactionID, reasonID, passwordUsedValue);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager InsertOverridingLog :: " + ex.ToString());
            }
            return result;
        }
        /// <summary>
        /// Gets the pin change configuration.
        /// </summary>
        /// <returns></returns>
        public long getPinChangeConfiguration()
        {
            long pinChangeConfig = 0;
            try
            {
                pinChangeConfig = ATILoyaltyLiteService.getPinChangeConfiguration();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager getPinChangeConfiguration :: " + ex.ToString());
            }

            return pinChangeConfig;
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
        public DataSet ProcessPINCreateUpdateUniverse(string str_PlayerCode, string str_PropertyIDCode,
           string str_PlayerPIN, string str_CreatedUpdatedBy, long str_sourcePropertyID, string str_userId, string str_authorizerID)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.ProcessPINCreateUpdateUniverse(str_PlayerCode, str_PropertyIDCode,
            str_PlayerPIN, str_CreatedUpdatedBy, str_sourcePropertyID, str_userId, str_authorizerID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ProcessPINCreateUpdateUniverse :: " + ex.ToString());
            }

            return ds;
        }

        /// <summary>
        /// Gets the patron logix mod configuration.
        /// </summary>
        /// <returns></returns>
        public int getLawsModConfig()
        {
            int getConfig = 0;
            try
            {
                getConfig = ATILoyaltyLiteService.getPatronLogixModConfig();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ProcessPINCreateUpdateUniverse :: " + ex.ToString());
            }
            return getConfig;
        }

        public int getBadPinLimitValidate()
        {
            int badPinLimitValidate = 0;
            try
            {
                badPinLimitValidate = ATILoyaltyLiteService.getBadPinvaidateLimit(); //To put the call after update
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ProcessPINCreateUpdateUniverse :: " + ex.ToString());
            }
            return badPinLimitValidate;
        }

        /// <summary>
        /// Gets the type.
        /// </summary>
        /// <param name="str_TransactionType">Type of the string transaction.</param>
        /// <returns></returns>
        public List<ATI.Loyalty.Lite.Entity.TypeInfo> GetType(string str_TransactionType)
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> lstGetType = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                lstGetType = ATILoyaltyLiteService.GetType(str_TransactionType);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetType :: " + ex.ToString());
            }
            return lstGetType;
        }

        /// <summary>
        /// Gets the universe property code.
        /// </summary>
        /// <param name="IsUniverse">if set to <c>true</c> [is universe].</param>
        /// <returns></returns>
        public List<ATI.Loyalty.Lite.Entity.TypeInfo> GetUniversePropCode(bool IsUniverse)
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> lstTypeInfo = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                lstTypeInfo = ATILoyaltyLiteService.GetUniversePropCode(IsUniverse);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetUniversePropCode :: " + ex.ToString());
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
        public DataSet TransactionInsert(long ln_MessageID, long ln_PropertyID, long ln_PlayerID,
            int int_PlayerMod, string str_MessageVersion, string str_TransactionType,
            string str_CreatedBy, string str_UniversalPlayerID, string str_PropertyCode, int int_Priority)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.TransactionInsert(ln_MessageID, ln_PropertyID, ln_PlayerID,
             int_PlayerMod, str_MessageVersion, str_TransactionType,
             str_CreatedBy, str_UniversalPlayerID, str_PropertyCode, int_Priority);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager TransactionInsert :: " + ex.ToString());
            }
            return ds;
        }

        /// <summary>
        /// Transactions the control insert.
        /// </summary>
        /// <param name="ln_TransactionID">The ln transaction identifier.</param>
        /// <returns></returns>
        public DataSet TransactionControlInsert(long ln_TransactionID)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.TransactionControlInsert(ln_TransactionID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager TransactionControlInsert :: " + ex.ToString());
            }
            return ds;
        }

        /// <summary>
        /// Gets the property by property identifier.
        /// </summary>
        /// <param name="lnPropId">The ln property identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertyByPropID(long lnPropId)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.GetPropertyByPropID(lnPropId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPropertyByPropID :: " + ex.ToString());
            }
            return ds;
        }

        /// <summary>
        /// Gets the property configuration.
        /// </summary>
        /// <param name="configCode">The configuration code.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        public List<UC_X_ConfigPropDetail> GetPropertyConfig(string configCode, long propertyId)
        {
            var output = new List<UC_X_ConfigPropDetail>();

            try
            {
                output = ATILoyaltyLiteService.GetPropertyConfig(configCode, propertyId);

                logEvent(LogLevel.INFO, "Class :" + this.GetType().Name + ",Method : GetPropertyConfig" + ", execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Class :" + this.GetType().Name + ",Method : GetPropertyConfig" + ex.ToString());
            }

            return output;
        }

        /// <summary>
        /// Enrolls the foreign player.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="pushEnrollmentPropertyID">The push enrollment property identifier.</param>
        /// <param name="userID">The user identifier.</param>
        public void EnrollForeignPlayer(long playerID, string universalPlayerID, long pushEnrollmentPropertyID)
        {
            try
            {
                ATILoyaltyLiteService.EnrollForeignPlayer(playerID, universalPlayerID, pushEnrollmentPropertyID, LoggedInUserId);

                logEvent(LogLevel.INFO, "Client Manager EnrollForeignPlayer execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager EnrollForeignPlayer :: " + ex.ToString());
            }

        }

        public KioskUrl GetKioskUrl(string userName, string domainName)
        {
            KioskUrl kioskUrl = new KioskUrl();
            try
            {
                kioskUrl = ATILoyaltyLiteService.GetKioskUrl(userName, domainName);
                logEvent(LogLevel.INFO, "Client Manager GetKioskUrl execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetKioskUrl :: " + ex.ToString());
            }
            return kioskUrl;
        }

        public void UpdateBadPinCount(long pinID, string universalPlayerID, string updatedBy, int badPinCount, long propertyID, string source, string userID)
        {
            try
            {

                ATILoyaltyLiteService.UpdateBadPinCount(pinID, universalPlayerID, updatedBy, badPinCount, propertyID, source, userID);
                logEvent(LogLevel.INFO, "Client Manager UpdateBadPinCount execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager UpdateBadPinCount :: " + ex.ToString());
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
            try
            {
                isPlayerPinValid = ATILoyaltyLiteService.ProcessPINRepeatValidate(playerID, playerPIN);
                logEvent(LogLevel.INFO, "Client Manager ProcessPINRepeatValidate execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ProcessPINRepeatValidate :: " + ex.ToString());
            }
            return isPlayerPinValid;
        }

        public bool PublishRequestToOutbound(List<UC_ST_OutboundTransaction> data)
        {
            bool isPublishSuccessful = false;
            try
            {
                isPublishSuccessful = ATILoyaltyLiteService.PublishRequestToOutbound(data, LoggedInUserId);
                logEvent(LogLevel.INFO, "Client Manager PublishRequestToOutbound execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager PublishRequestToOutbound :: " + ex.ToString());
            }
            return isPublishSuccessful;

        }

        /// <summary>
        /// Gets the profitability time frames.
        /// </summary>
        /// <returns></returns>
        public Dictionary<int, string> GetProfitabilityTimeFrames()
        {
            Dictionary<int, string> timeframes = null;
            try
            {
                timeframes = _profitabilityUtil.GetProfitabilityTimeFrames();
                logEvent(LogLevel.INFO, "Client Manager GetProfitabilityTimeFrames execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetProfitabilityTimeFrames :: " + ex.ToString());
            }
            return timeframes;
        }

        /// <summary>
        /// Resolves the date range from profitability time frame.
        /// </summary>
        /// <param name="timeFrame">The time frame.</param>
        /// <param name="startDateTime">The start date time.</param>
        /// <param name="endDateTime">The end date time.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        public void ResolveDateRangeFromProfitabilityTimeFrame(int timeFrame, string startDateTime, string endDateTime, out DateTime startDate, out DateTime endDate)
        {
            startDate = DateTime.Now; endDate = DateTime.Now;
            try
            {
                _profitabilityUtil.ResolveDateRangeFromProfitabilityTimeFrame(timeFrame, startDateTime, endDateTime, out startDate, out endDate);
                logEvent(LogLevel.INFO, "Client Manager ResolveDateRangeFromProfitabilityTimeFrame execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ResolveDateRangeFromProfitabilityTimeFrame :: " + ex.ToString());
            }
        }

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
        public PlayerProfitabilityData GetPlayerProfitabilityData(long playerId, string propertyIdCsv, long userPropId, DateTime startDate, DateTime? endDate, int truncationLength, bool isLinkedPlayerDetailNeeded = false)
        {
            PlayerProfitabilityData playerProfitabilityData = null;
            try
            {
                playerProfitabilityData = ATILoyaltyLiteService.GetPlayerProfitabilityData(playerId, propertyIdCsv, this.GetPropertyDateTime(ClientManager.PropertyID), startDate, endDate, truncationLength, ClientManager.LoggedInUserId, this.GetAdgroupIds(), isLinkedPlayerDetailNeeded);
                logEvent(LogLevel.INFO, "Client Manager GetPlayerProfitabilityData execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerProfitabilityData:: " + ex.ToString());
            }

            return playerProfitabilityData;
        }

        /// <summary>
        /// Gets the player restriction.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="hasDapOverridePermission">if set to <c>true</c> [has dap override permission].</param>
        /// <returns></returns>
        public PlayerRestriction GetPlayerRestriction(long propertyId, string universalPlayerId, Restrictions restriction, bool hasDapOverridePermission = false)
        {
            PlayerRestriction playerRestriction = new PlayerRestriction();
            try
            {
                playerRestriction = ATILoyaltyLiteService.GetPlayerRestriction(propertyId, universalPlayerId, restriction, hasDapOverridePermission);
                logEvent(LogLevel.INFO, "Client Manager GetPlayerRestriction execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerRestriction:: " + ex.ToString());
            }

            return playerRestriction;
        }

        public Restrictions ResolveRestrictionFromTransactionInitiator(string transactionInitiator)
        {
            Restrictions resolvedRestriction = default(Restrictions);
            try
            {
                resolvedRestriction = ATILoyaltyLiteService.ResolveRestrictionFromTransactionInitiator(transactionInitiator);
                logEvent(LogLevel.INFO, "Client Manager ResolveRestrictionFromTransactionInitiator execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ResolveRestrictionFromTransactionInitiator:: " + ex.ToString());
            }

            return resolvedRestriction;
        }

        /// <summary>
        /// Resolves the restriction from rating type identifier.
        /// </summary>
        /// <param name="ratingTypeId">The rating type identifier.</param>
        /// <returns></returns>
        public Restrictions ResolveRestrictionFromRatingTypeId(long ratingTypeId)
        {
            Restrictions resolvedRestriction = default(Restrictions);
            try
            {
                resolvedRestriction = ATILoyaltyLiteService.ResolveRestrictionFromRatingTypeId(ratingTypeId);
                logEvent(LogLevel.INFO, "Client Manager ResolveRestrictionFromRatingTypeId execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ResolveRestrictionFromRatingTypeId:: " + ex.ToString());
            }

            return resolvedRestriction;
        }

        /// <summary>
        /// Clears the player restriction cache.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        public bool ClearPlayerRestrictionCache(long propertyId, string universalPlayerId)
        {
            bool hasCleared = false;
            try
            {
                hasCleared = ATILoyaltyLiteService.ClearPlayerRestrictionCache(propertyId, universalPlayerId);
                logEvent(LogLevel.INFO, "Client Manager ClearPlayerRestrictionCache execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager ClearPlayerRestrictionCache:: " + ex.ToString());
            }

            return hasCleared;
        }

        /// <summary>
        /// Synchronizes the player after enrollment.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="transEmployee">The trans employee.</param>
        /// <param name="sourceProperty">The source property.</param>
        public void SyncPlayerAfterEnrollment(long playerID, string universalPlayerID, long propertyId, string transEmployee, long? sourceProperty = null)
        {
            try
            {
                ATILoyaltyLiteService.SyncPlayerAfterEnrollment(playerID, universalPlayerID, propertyId, LoggedInUserId, transEmployee, sourceProperty);
                logEvent(LogLevel.INFO, "Client Manager SyncPlayerAfterEnrollment execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager SyncPlayerAfterEnrollment:: " + ex.ToString());
            }
        }

        public List<UC_X_Config> LoadAllConfiguration()
        {
            List<UC_X_Config> configurations = new List<UC_X_Config>();
            try
            {
                configurations.AddRange(ATILoyaltyLiteService.LoadAllConfiguration());
                logEvent(LogLevel.INFO, "Client Manager LoadAllConfiguration execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager LoadAllConfiguration:: {ex.ToString()}");
            }

            return configurations;
        }

        public UserLoginDataStore GetUserLoginDetail(string domain, string userName)
        {
            UserLoginDataStore userLoginData = new UserLoginDataStore();
            try
            {
                userLoginData = ATILoyaltyLiteService.GetUserLoginDetail(domain, userName);
                logEvent(LogLevel.INFO, "Client Manager GetUserLoginDetail execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager GetUserLoginDetail:: {ex.ToString()}");
            }

            return userLoginData;
        }

        public string DeletePlayerPromoOffer(long? sessionUserId, long offerId)
        {
            string response = string.Empty;
            try
            {
                response = ATILoyaltyLiteService.DeletePlayerPromoOffer(sessionUserId, offerId);
                logEvent(LogLevel.INFO, "Client Manager DeletePlayerPromoOffer execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager DeletePlayerPromoOffer:: {ex.ToString()}");
            }

            return response;
        }

        public string AddPlayerOffer(long? sessionUserId, long offerId)
        {
            string response = string.Empty;
            try
            {
                response = ATILoyaltyLiteService.AddPlayerOffer(sessionUserId, offerId, ClientManager.PropertyID, ClientManager.HasDapOverridePermissionGranted);
                logEvent(LogLevel.INFO, "Client Manager AddPlayerOffer execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager AddPlayerOffer:: {ex.ToString()}");
            }

            return response;
        }

        public EbBucketStore.BucketLookup GetBucketLookUps(long? sessionUserId)
        {
            EbBucketStore.BucketLookup bucketLookup = new EbBucketStore.BucketLookup();
            try
            {
                bucketLookup = ATILoyaltyLiteService.GetBucketLookUps(sessionUserId);
                logEvent(LogLevel.INFO, "Client Manager GetBucketLookUps execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager GetBucketLookUps:: {ex.ToString()}");
            }

            return bucketLookup;
        }

        public string GetNonPromoCurrencySymbolByCurrencyCode(string currencyCode)
        {
            var currency = ClientManager.CurrencyCollection?.SingleOrDefault(c => c.CurrencyCode.Equals(currencyCode));
            return (currency != null) ? currency.Symbol : string.Empty;
        }

        public string GetCurrencySymbolByCurrencyId(int currencyId)
        {
            var currency = ClientManager.CurrencyCollection?.SingleOrDefault(c => c.CurrencyID.Equals(currencyId));
            return (currency != null) ? currency.Symbol : string.Empty;
        }

        public string GetFormatedBalance(decimal amount, string bucketViewName)
        {
            var currencyAndPrecision = GetCurrency(bucketViewName);
            return FormatUtility.GetFormattedAmount(amount, (short)currencyAndPrecision.Item1, CurrencyHelper.Instance().GetCurrencySymbolById(currencyAndPrecision.Item2, CurrencyCollection));
        }

        private Tuple<int, int> GetCurrency(string bucketViewName)
        {
            var bucketView = ClientManager.AllBucketViews.SingleOrDefault(bv => bv.DisplayName.Equals(bucketViewName, StringComparison.InvariantCultureIgnoreCase));
            // gettign primary bucket and its precision value
            var primaryBucket = bucketView?.BucketInfo?.SingleOrDefault(b => b.IsPrimaryBucket);
            var bucketCurrency = primaryBucket != null
                ? GetBucketPrecisionCurrencyId(primaryBucket.Id) : GetBucketPrecisionCurrencyId(0);

            return bucketCurrency;
        }

        private Tuple<int, int> GetBucketPrecisionCurrencyId(int bucketId)
        {
            if (bucketId.Equals(0)) return new Tuple<int, int>(0, 0);
            var bucket = BucketInfoCollection.FirstOrDefault(b => b.ID.Equals(bucketId));
            var dataPrecision = Convert.ToInt32(bucket?.DataPrecision);

            return new Tuple<int, int>(dataPrecision, bucket.CurrencyID);
        }

        public List<EbBucketView.BucketViewInfo> ValidateBucketViews()
        {
            var allBucketViews = DeepCopyHelper.CloneList<BucketViewInfo>(ClientManager.AllBucketViews);
            List<EbBucketView.BucketViewInfo> extendedBucketViewList = allBucketViews?.Where(b => b.IsActive).ToList();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>();
            var consolidatedBucketViews = extendedBucketViewList.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();
            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = extendedBucketViewList.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();
            defaultbucketviews.AddRange(consolidatedBucketViews);
            defaultbucketviews.ForEach(x =>
            {
                if (x.BucketInfo.ToList()?.FirstOrDefault() != null)
                {
                    int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                    var info = BucketInfoCollection?.FirstOrDefault(y => y.ID == id);
                    bool isCompbucket = info != null && info.IsCompBucket;
                    x.IsComp = isCompbucket;
                }
            });
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        public List<EbBucketView.BucketViewInfo> GetValidBucketViews(bool isFilterOutTierPoints = true, bool isFilterOutPointInTime = false)
        {
            List<BucketViewInfo> allBucketViews = DeepCopyHelper.CloneList<BucketViewInfo>(ClientManager.AllBucketViews);
            List<EbBucketView.BucketViewInfo> extendedBucketViewList = allBucketViews?.Where(b => b.IsActive).ToList();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>();
            var consolidatedBucketViews = extendedBucketViewList.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();
            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = extendedBucketViewList.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();
            defaultbucketviews.AddRange(consolidatedBucketViews);
            defaultbucketviews.ForEach(x =>
            {
                if (x.BucketInfo.ToList()?.FirstOrDefault() != null)
                {
                    int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                    var info = BucketInfoCollection?.FirstOrDefault(y => y.ID == id);
                    bool isCompbucket = info != null && info.IsCompBucket;
                    x.IsComp = isCompbucket;
                }
            });
            foreach (long adGroupId in GetAdgroupIds())
            {
                if (adGroupId != 0)
                {
                    defaultbucketviews = CheckBucketViewPermission(defaultbucketviews, adGroupId);
                }
            }
            defaultbucketviews = defaultbucketviews != null
              ? BucketViewHelper.FilterOutFreePlayBucketViews(defaultbucketviews, ClientManager.BucketInfoCollection)
              : defaultbucketviews;

            if (isFilterOutTierPoints)
            {
                defaultbucketviews = defaultbucketviews != null
              ? BucketViewHelper.FilterOutTierPointsBucketViews(defaultbucketviews, ClientManager.BucketInfoCollection)
              : defaultbucketviews;
            }
            if (isFilterOutPointInTime)
            {
                defaultbucketviews = defaultbucketviews != null
             ? BucketViewHelper.FilterOutPointInTimeBucketViews(defaultbucketviews, ClientManager.BucketInfoCollection)
             : defaultbucketviews;
            }
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        public string GetFormatedOfferBalance(string offerTypeName, decimal amount)
        {
            var result = this.GetFormatedOfferBalanceDetails(offerTypeName, amount);
            return result.Item1;
        }

        public Tuple<string, string, string> GetFormatedOfferBalanceDetails(string offerTypeName, decimal amount)
        {
            string formattedAmount = string.Empty;
            string symbol = string.Empty;
            string amountStr = string.Empty;
            Tuple<string, string, string> result = null;
            if (offerTypeName.Equals(GlobalConstants.PROMO_OFFER_TYPE, StringComparison.InvariantCultureIgnoreCase))
            {
                var bucketCurrency = this.GetCurrencyForBucketViewName(GlobalConstants.UNIVERSAL_PROMO);
                var currency = ClientManager.CurrencyCollection.FirstOrDefault(c => c.CurrencyID.Equals(bucketCurrency.Item2));
                symbol = currency == null ? string.Empty : currency.Symbol;
                amountStr = this.GetDecimalFormatAmount(bucketCurrency.Item1, amount);
            }
            else
            {
                var nonPromoOfferCurrencyConfig = ClientManager.AllConfigurations.FirstOrDefault(x => x.ConfigCode.Equals(GlobalConstants.NON_PROMO_OFFER_CURRENCY, StringComparison.InvariantCultureIgnoreCase));
                var currency = ClientManager.CurrencyCollection.FirstOrDefault(c => c.CurrencyCode.Equals(nonPromoOfferCurrencyConfig.ConfigValue1));
                symbol = currency == null ? string.Empty : currency.Symbol;
                amountStr = this.GetDecimalFormatAmount(2, amount);
            }

            formattedAmount = string.Format("{0}{1}", symbol?.ToString() ?? string.Empty, amountStr);
            result = new Tuple<string, string, string>(formattedAmount, symbol?.ToString() ?? string.Empty, amountStr);
            return result;
        }

        public string GetDecimalFormatAmount(int precision, decimal amount)
        {
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            amount = (Math.Truncate(step * amount)) / step;
            return amount.ToString(decimalFormat);
        }

        public Tuple<int, int> GetCurrencyForBucketViewName(string bucketViewName)
        {
            if (string.IsNullOrWhiteSpace(bucketViewName))
            {
                return new Tuple<int, int>(0, 0);
            }

            var bucketInfo = ClientManager.BucketInfoCollection.SingleOrDefault(bv => bv.Name.Equals(bucketViewName, StringComparison.InvariantCultureIgnoreCase));
            return new Tuple<int, int>(Convert.ToInt32(bucketInfo?.DataPrecision), bucketInfo.CurrencyID);
        }

        public List<EbBucketView.BucketViewInfo> ValidateBucketViews(List<EbBucketView.BucketViewInfo> bucketViewsList, bool isFreePlayRequired = true, bool isAutoSettle = false, bool isPointInTimeRequired = false, bool isBalanceExirationException = false, bool filterPointInTime = true)
        {

            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state
            if (bucketViewsList != null && bucketViewsList.Count == 0) return bucketViewsList;
            List<EbBucketView.BucketViewInfo> extendedBucketViewList = bucketViewsList;
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            Dictionary<long, bool> dictFreePlay = new Dictionary<long, bool>();
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
            ClientManager.BucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, isAutoSettle));
                }
            });
            var bucketViewsWithActiveBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();
            defaultbucketviews.AddRange(consolidatedBucketViews);

            foreach (long adGroupId in GetAdgroupIds())
            {
                if (adGroupId != 0)
                {
                    defaultbucketviews = CheckBucketViewPermission(defaultbucketviews, adGroupId, isBalanceExpirationException: isBalanceExirationException);
                }
            }

            defaultbucketviews.ForEach(x =>
            {
                int id = x.BucketInfo.FirstOrDefault().Id;
                var info = ClientManager.BucketInfoCollection?.FirstOrDefault(y => y.ID == id);
                if (!dictFreePlay.ContainsKey(x.Id))
                {
                    bool isFreeplay = info != null && info.IsFreeplay;
                    dictFreePlay.Add(x.Id, isFreeplay);
                }
                if (!dictAuthorisation.ContainsKey(x.Id))
                {
                    bool isFunctionAuth = info != null && info.IsFunctionalAuthorization;
                    dictAuthorisation.Add(x.Id, isFunctionAuth);
                }
            });

            if (isPointInTimeRequired)
            {
                defaultbucketviews = defaultbucketviews != null
                    ? BucketViewHelper.PointInTimeBucketViews(defaultbucketviews, ClientManager.BucketInfoCollection)
                    : defaultbucketviews;
            }
            else
            {
                if (filterPointInTime)
                {
                    defaultbucketviews = defaultbucketviews != null
                    ? BucketViewHelper.FilterOutPointInTimeBucketViews(defaultbucketviews, ClientManager.BucketInfoCollection)
                    : defaultbucketviews;
                }
            }

            if (!isFreePlayRequired)
            {
                defaultbucketviews = defaultbucketviews != null
               ? BucketViewHelper.FilterOutFreePlayBucketViews(defaultbucketviews, ClientManager.BucketInfoCollection)
               : defaultbucketviews;
            }

            FreePlayBucketViews = dictFreePlay;
            AuthorisationBucketViews = dictAuthorisation;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();

        }

        public List<EbBucketView.BucketViewInfo> ValidateCompDcompBucketViews(List<EbBucketView.BucketViewInfo> bucketViewsList, bool isFreePlayRequired = true, bool isAutoSettle = false, bool isPointInTimeRequired = false, bool isBalanceExirationException = false, bool filterPointInTime = true)
        {

            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state
            if (bucketViewsList != null && bucketViewsList.Count == 0) return bucketViewsList;
            List<EbBucketView.BucketViewInfo> extendedBucketViewList = bucketViewsList;
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            Dictionary<long, bool> dictFreePlay = new Dictionary<long, bool>();
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
            ClientManager.BucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsCompDcompBucketValid(bkt, isAutoSettle));
                }
            });
            var bucketViewsWithActiveBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();
            defaultbucketviews.AddRange(consolidatedBucketViews);

            foreach (long adGroupId in GetAdgroupIds())
            {
                if (adGroupId != 0)
                {
                    defaultbucketviews = CheckBucketViewPermission(defaultbucketviews, adGroupId, isBalanceExpirationException: isBalanceExirationException);
                }
            }

            defaultbucketviews.ForEach(x =>
            {
                int id = x.BucketInfo.FirstOrDefault().Id;
                var info = ClientManager.BucketInfoCollection?.FirstOrDefault(y => y.ID == id);
                if (!dictFreePlay.ContainsKey(x.Id))
                {
                    bool isFreeplay = info != null && info.IsFreeplay;
                    dictFreePlay.Add(x.Id, isFreeplay);
                }
                if (!dictAuthorisation.ContainsKey(x.Id))
                {
                    bool isFunctionAuth = info != null && info.IsFunctionalAuthorization;
                    dictAuthorisation.Add(x.Id, isFunctionAuth);
                }
            });

            if (isPointInTimeRequired)
            {
                defaultbucketviews = defaultbucketviews != null
                    ? BucketViewHelper.PointInTimeBucketViews(defaultbucketviews, ClientManager.BucketInfoCollection)
                    : defaultbucketviews;
            }
            else
            {
                if (filterPointInTime)
                {
                    defaultbucketviews = defaultbucketviews != null
                    ? BucketViewHelper.FilterOutPointInTimeBucketViews(defaultbucketviews, ClientManager.BucketInfoCollection)
                    : defaultbucketviews;
                }
            }

            if (!isFreePlayRequired)
            {
                defaultbucketviews = defaultbucketviews != null
               ? BucketViewHelper.FilterOutFreePlayBucketViews(defaultbucketviews, ClientManager.BucketInfoCollection)
               : defaultbucketviews;
            }

            FreePlayBucketViews = dictFreePlay;
            AuthorisationBucketViews = dictAuthorisation;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();

        }

        public bool IsBucketValid(EbBucketStore.BucketInfo bucketInfo, bool IsStarted = false)
        {
            var bucketStatuses = !IsStarted ? new[] { BucketStatus.Active } : new[] { BucketStatus.Started };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses);
            return status;
        }

        public bool IsDCompBucketValid(EbBucketStore.BucketInfo bucketInfo, bool IsStarted = false)
        {
            var bucketStatuses = !IsStarted ? new[] { BucketStatus.Inactive, BucketStatus.Expired, BucketStatus.Active } : new[] { BucketStatus.Started };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses);
            return status;
        }

        private bool IsCompDcompBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, bool IsStarted = false)
        {
            var bucketStatuses = !IsStarted ? new[] { BucketStatus.Active } : new[] { BucketStatus.Started };
            (bool status, _) = GetMatchedBucketStatus(bucketInfo, bucketStatuses);
            return status;
        }
        private (bool, BucketStatus) GetMatchedBucketStatus(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, BucketStatus[] bucketStatusesEnumArray, bool? isIssue = false)
        {
            BucketStatus bucketStatus;
            if (!bucketInfo.IsActive)
            {
                bucketStatus = BucketStatus.Inactive;
            }
            else if ((bucketInfo.EarningEndDateTime != null || bucketInfo.EarningEndDateTime != DateTime.MinValue)
                && (bucketInfo.RedeemEndDateTime != null || bucketInfo.RedeemEndDateTime != DateTime.MinValue)
                && bucketInfo.EarningEndDateTime < DateTime.Now
                && bucketInfo.RedeemEndDateTime < DateTime.Now)
            {
                bucketStatus = BucketStatus.Expired;
            }
            else if (bucketInfo.RedeemBeginDateTime > DateTime.Now)
            {
                bucketStatus = BucketStatus.NotStarted;
            }
            else if (bucketInfo.EarningBeginDateTime <= DateTime.Now)
            {
                bucketStatus = BucketStatus.Active;
            }
            else
            {
                bucketStatus = BucketStatus.NotStarted;
            }

            if (bucketStatusesEnumArray == null || !bucketStatusesEnumArray.Any())
            {
                return (true, bucketStatus);
            }
            var bucketStatuses = bucketStatusesEnumArray.AsEnumerable<BucketStatus>();
            if (bucketStatuses.Contains(BucketStatus.Started))
            {
                if (bucketStatus == BucketStatus.Active
                         && bucketInfo.EarningBeginDateTime <= DateTime.Now)
                {
                    if (isIssue == false || DateTime.Now >= bucketInfo.RedeemBeginDateTime)
                    {
                        return (true, BucketStatus.Started);
                    }
                }
            }

            var isArrayContainBucketStatus = bucketStatuses.Contains(bucketStatus);
            return (isArrayContainBucketStatus, bucketStatus);
        }

        public List<BucketViewAdGroup> GetAllBucketViewADGroup(long adGroupValue)
        {
            List<BucketViewAdGroup> lstBucketViewAdGroup = new List<BucketViewAdGroup>();
            try
            {
                lstBucketViewAdGroup = ATILoyaltyLiteService.GetAllBucketViewAdGroup(adGroupValue).ToList();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetAllBucketViewADGroup:: " + ex.ToString());
            }
            return lstBucketViewAdGroup;
        }

        private List<EbBucketView.BucketViewInfo> CheckBucketViewPermission(List<EbBucketView.BucketViewInfo> bucketViews, long adGroupValue, bool isBalanceExpirationException = false)
        {
            var permissionEnabledBucketVeiws = new List<EbBucketView.BucketViewInfo>();
            try
            {
                var defaultBucketViews = ClientManager.AllBucketViews?.Where(b => b.IsDefaultBucketView).ToList();

                if (isBalanceExpirationException)
                {
                    defaultBucketViews = defaultBucketViews.Where(x => x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
                }

                // <defaultbucketviewId, bucketId>
                Dictionary<int, int> dictDefaultBucketViewBuckets = new Dictionary<int, int>();

                // <bucketId, permissionEnabled>
                Dictionary<int, bool> dictpermissionEnabledBuckets = new Dictionary<int, bool>();

                if (defaultBucketViews != null)
                {
                    dictDefaultBucketViewBuckets = defaultBucketViews.Where(bv => bv.IsDefaultBucketView)
                        .ToDictionary(x => x.Id, x => x.BucketInfo.First().Id);
                }

                var bucketViewAdGroups = ATILoyaltyLiteService.GetAllBucketViewAdGroup(adGroupValue).ToList();

                if (bucketViewAdGroups != null && dictDefaultBucketViewBuckets != null)
                {
                    bucketViewAdGroups.ForEach(p =>
                    {
                        if (p.IsActive && dictDefaultBucketViewBuckets.Any(x => x.Key.Equals(p.BucketViewId)))
                        {
                            var bucketId = dictDefaultBucketViewBuckets.FirstOrDefault(x => x.Key.Equals(p.BucketViewId)).Value;

                            if (!dictpermissionEnabledBuckets.ContainsKey(bucketId))
                            {
                                dictpermissionEnabledBuckets.Add(bucketId, true);
                            }
                        }
                    });
                }

                if (dictpermissionEnabledBuckets != null)
                {
                    bucketViews.ForEach(b =>
                    {
                        if (b.BucketInfo != null && b.BucketInfo.All(bi => dictpermissionEnabledBuckets.ContainsKey(bi.Id)))
                        {
                            permissionEnabledBucketVeiws.Add(b);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager CheckBucketViewPermission :: " + ex.ToString());
            }
            return permissionEnabledBucketVeiws;
        }

        public List<long> GetAdgroupIds()
        {
            List<long> adGroupIds = new List<long>();

            if (!string.IsNullOrEmpty(adGroupIDs))
            {
                foreach (var adgroup in adGroupIDs.Split(','))
                {
                    if (long.TryParse(adgroup, out long value))
                    {
                        adGroupIds.Add(value);
                    }
                }
            }

            return adGroupIds;
        }

        /// <summary>
        /// Gets the exclusion plan names.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="statusCodeId">The status code identifier.</param>
        /// <returns></returns>
        public List<ExclusionPlanName> GetExclusionPlanNames(long? playerId = null, long? statusCodeId = null)
        {
            List<ExclusionPlanName> planNames = null;
            try
            {
                planNames = ATILoyaltyLiteService.GetExclusionPlanNames(playerId, statusCodeId);
                logEvent(LogLevel.INFO, "Client Manager GetExclusionPlanNames execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetExclusionPlanNames:: " + ex.ToString());
            }

            return planNames;
        }

        public static string GetFormatedBalance(decimal balance, int precision, string currencySymbol)
        {
            decimal value = Convert.ToDecimal(balance);
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;
            return string.Format("{0}{1}", currencySymbol, value.ToString(decimalFormat));
        }

        public static void SetPlayerOffersFilterState(bool activeSelected, bool redeemedSelected, bool reservedSelected, bool voidedSelected, bool expiredSelected)
        {
            ClientManager.PlayerOffersFilterState = new OfferTypeFilter()
            {
                Active = activeSelected,
                Redeemed = redeemedSelected,
                Reserved = reservedSelected,
                Voided = voidedSelected,
                Expired = expiredSelected
            };
        }

        public static List<EbBucketView.BucketViewInfo> DCompBucketViews
        {
            get
            {
                if (_dCompBucketViews.IsNullOrEmpty())
                {
                    ClientManager clientManager = new ClientManager();
                    var bucketViewsList = ClientManager.AllBucketViews?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)
                                                        && !x.Name.Equals(GlobalConstants.UNIVERSAL_PROMO, StringComparison.InvariantCulture) &&
                                                        !x.Name.Equals(GlobalConstants.TIERPOINTS, StringComparison.InvariantCulture)).ToList();

                    _dCompBucketViews = clientManager.ValidateDCompBucketViews(bucketViewsList);
                }

                return _dCompBucketViews;
            }
        }

        private List<EbBucketView.BucketViewInfo> ValidateDCompBucketViews(List<EbBucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            if (bucketViewsList != null && bucketViewsList.Count == 0) return bucketViewsList;
            List<EbBucketView.BucketViewInfo> extendedBucketViewList = bucketViewsList;
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus

            ClientManager.BucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsDCompBucketValid(bkt));
                }
            });

            extendedBucketViewList = BucketViewHelper.PointInTimeBucketViews(bucketViewsList, ClientManager.BucketInfoCollection);
            var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();

            var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();
            foreach (long adGroupId in GetAdgroupIds())
            {
                if (adGroupId != 0)
                {
                    defaultbucketviews = CheckBucketViewPermission(defaultbucketviews, adGroupId);
                }
            }

            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        public List<Outlet> GetEBOutlets(long sessionId)
        {
            return ATILoyaltyLiteService.GetEBOutlets(sessionId);
        }

        public static decimal GetBucketViewBalance(long playerId, int bucketViewId)
        {
            decimal totalBalance = 0;
            try
            {
                // getting bucket balances

                List<BucketBalanceInfo> _bucketBalanceInfos = ATILoyaltyLiteService.GetAllBucketBalanceInfo(LoggedInUserId, playerId, false, PropertyID)?.ToList();

                if (AllBucketViews != null
                    && _bucketBalanceInfos != null)
                {
                    // getting all bucket of bucketview
                    var buckets = AllBucketViews.FirstOrDefault(b => b.Id.Equals(bucketViewId))?.BucketInfo;

                    if (buckets != null)
                    {
                        buckets.ToList().ForEach(buc =>
                        {
                            var bucketBalance = _bucketBalanceInfos.FirstOrDefault(bu => bu.BucketId.Equals(buc.Id));
                            if (bucketBalance != null)
                            {
                                totalBalance += bucketBalance.Balance;
                            }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager {MethodBase.GetCurrentMethod().Name} :: " + ex);
            }

            return totalBalance;
        }

        public static decimal GetDcompBalance(long playerId, string propertyIds, string bucketViewId)
        {
            decimal bucketViewBalance = 0;
            try
            {
                var dcompBalance = ATILoyaltyLiteService.GetDcompBalance(LoggedInUserId, playerId, propertyIds, bucketViewId.ToString());
                bucketViewBalance = (dcompBalance == null || !dcompBalance.Any()) ? 0 : (decimal)dcompBalance?.FirstOrDefault()?.Balance;
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, $"Error in Client Manager {MethodBase.GetCurrentMethod().Name} :: " + ex);
            }

            return bucketViewBalance;
        }

        public List<ADGroup> GetPlayerCompLimits(long playerId, List<long> adGroupIDs, int bucketViewId,
            DateTime gamingDate, long userId)
        {
            return ATILoyaltyLiteService.GetCompLimitsForPlayer(playerId, adGroupIDs, bucketViewId, gamingDate, userId);

        }

        public static Tuple<bool, string> IssueCompToPlayer(CompIssueInfo compIssueInfo, ref string compNumber, ref long transactionId)
        {
            compIssueInfo.HasDapOverridePermission = ClientManager.HasDapOverridePermissionGranted;
            return ATILoyaltyLiteService.IssueCompToPlayer(LoggedInUserId, compIssueInfo, ref compNumber, ref transactionId);
        }

        public static DateTime GetPropertyGamingDate(long propertyId, DateTimeOffset dateTimeOffset)
        {
            return ATILoyaltyLiteService.GetPropertyGamingDate(propertyId, dateTimeOffset);
        }

        public static List<CommonAuthentication.ActiveDirectoryGroupInfo> GetActiveDirectoryGroups()
        {
            return ATILoyaltyLiteService.GetActiveDirectoryGroups();
        }

        public Tuple<bool, string> RedeemComp(CompIssueReversal compIssueReversal)
        {
            return ATILoyaltyLiteService.RedeemComps(LoggedInUserId, compIssueReversal);
        }

        public static (bool, string, long) VoidComp(long playerId, List<CompIssueReversal> compIssueReversal)
        {
            return ATILoyaltyLiteService.VoidComps(LoggedInUserId, playerId, compIssueReversal);
        }


        public static List<TransactionTypes> GetTransactionInitiators()
        {
            return ATILoyaltyLiteService.GetTransactionInitiators();
        }

        public static List<SharedEntity.Rule> GetRules(bool? activeFlag, bool? editableFlag, bool? viewableFlag, int pageSize, int pageIndex)
        {
            return ATILoyaltyLiteService.GetRules(activeFlag, editableFlag, viewableFlag, pageSize, pageIndex);
        }

        public List<TierPointEarning> GetPlayerTierPointEarnings(long playerId, PlayerEarningSearchOption filters)
        {
            var pointEarnings = new List<TierPointEarning>();

            try
            {
                var tierPointEarnings = ATILoyaltyLiteService.GetPlayerTierPointEarnings(LoggedInUserId, playerId, filters);
                if (tierPointEarnings == null) return pointEarnings;

                foreach (var playerEarning in tierPointEarnings)
                {
                    pointEarnings.Add(new TierPointEarning
                    {
                        TransactionDate = playerEarning.GamingDate,
                        OverflowEarning = GetFormattedAmount(playerEarning.Amount, playerEarning.DataPrecision, playerEarning.CurrencySymbol),
                        Transactions = GetPlayerEarningTransactionDetails(playerId, filters.BucketViewID, playerEarning.GamingDate, filters.PropertyID, filters.TransactionInitiatorID, filters.RuleID),
                        DataPrecision = playerEarning.DataPrecision,
                        CurrencySymbol = playerEarning.CurrencySymbol
                    });
                }

                if (!pointEarnings.IsNullOrEmpty())
                {
                    foreach (var pointEarning in pointEarnings)
                    {
                        if (pointEarning.Transactions != null && pointEarning.Transactions.Any())
                        {
                            foreach (var transaction in pointEarning.Transactions)
                            {
                                transaction.Action = string.IsNullOrEmpty(transaction.Action) ? "NA" : transaction.Action;
                                transaction.TransactionDateTime = transaction.EarnedOn = transaction.TransactionDTO.LocalDateTime;
                                transaction.FormattedAmount = GetFormattedAmount(transaction.Amount, transaction.DataPrecision, transaction.CurrencySymbol);
                                transaction.RuleName = string.IsNullOrEmpty(transaction.RuleName) ? "NA" : transaction.RuleName;

                                if (!string.IsNullOrWhiteSpace(transaction.TransactionType) && transaction.TransactionType.Equals(ATI.Loyalty.Lite.Entity.Enums.TransactionType.Reward.ToString(), StringComparison.InvariantCultureIgnoreCase))
                                {
                                    transaction.RuleName = transaction.InterfaceName;
                                    transaction.Action = "NA";
                                    transaction.TransactionInitiator = transaction.TransactionType;
                                }
                            }
                        }
                    }
                }

                logEvent(LogLevel.INFO, "Client Manager GetPlayerTierPointEarnings execution successful.");
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerTierPointEarnings :: " + ex);
            }

            return pointEarnings;
        }

        private List<PlayerEarningTransactions> GetPlayerEarningTransactionDetails(long playerId, int bucketViewId, DateTime gamingDate, long? propertyId, int? typeId, long? ruleId)
        {
            var filters = new PlayerEarningDetailSearchOption()
            {
                BucketViewID = bucketViewId,
                GamingDate = gamingDate,
                PropertyID = propertyId,
                TransactionInitiatorID = typeId,
                RuleID = ruleId
            };

            return ATILoyaltyLiteService.GetPlayerEarningTransactionDetails(LoggedInUserId, playerId, filters);
        }

        public List<BO.PlayerPromoTransactions> GetPlayerPromoTransactions(long playerId, PlayerPromoTransactionSearchOption playerPromoTransactionSearchOption)
        {
            List<BO.PlayerPromoTransactions> result = new List<BO.PlayerPromoTransactions>();
            try
            {
                result = ATILoyaltyLiteService.GetPlayerPromoTransactions(playerId, LoggedInUserId, playerPromoTransactionSearchOption);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerPromoTransactions :: " + ex.ToString());
            }

            return result;
        }

        public List<BO.PlayerPromoTransactionDetail> GetPlayerPromoTransactionDetail(long transactionId)
        {
            List<BO.PlayerPromoTransactionDetail> result = new List<BO.PlayerPromoTransactionDetail>();
            try
            {
                result = ATILoyaltyLiteService.GetPlayerPromoTransactionDetail(transactionId, LoggedInUserId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerPromoTransactions :: " + ex.ToString());
            }

            return result;
        }

        public List<PopupProperty> GetBucketBalancePopupProperties()
        {
            List<PopupProperty> result = new List<PopupProperty>();
            try
            {
                result = ATILoyaltyLiteService.GetBucketBalancePopupProperties();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetBucketBalancePopupProperties :: " + ex.ToString());
            }

            return result;
        }

        public DateTime GetPropertyDateTime(long propertyId)
        {
            DateTime result = DateTime.Now;
            try
            {
                result = ATILoyaltyLiteService.GetPropertyDateTime(propertyId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPropertyDateTime :: " + ex.ToString());
            }

            return result;
        }

        public IEnumerable<BucketBalanceInfo> GetAllBucketBalanceInfo(long playerId, bool isFreePlayUniversalOnly = false)
        {
            IEnumerable<BucketBalanceInfo> result = null;
            try
            {
                result = ATILoyaltyLiteService.GetAllBucketBalanceInfo(ClientManager.LoggedInUserId, playerId, isFreePlayUniversalOnly, ClientManager.PropertyID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetAllBucketBalanceInfo :: " + ex.ToString());
            }

            return result;
        }

        public List<BucketViewPropertyBucketBalance> GetAllBucketViewBalanceByProperty(long playerId, long propertyId)
        {
            List<BucketViewPropertyBucketBalance> result = new List<BucketViewPropertyBucketBalance>();
            try
            {
                result = ATILoyaltyLiteService.GetAllBucketViewBalanceByProperty(playerId, propertyId, ClientManager.LoggedInUserId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetAllBucketViewBalanceByProperty :: " + ex.ToString());
            }

            return result;
        }

        public List<DcompBalance> GetDcompBalances(long playerId, string propertyIds, string bucketViewIds)
        {
            List<DcompBalance> result = null;
            try
            {
                result = ATILoyaltyLiteService.GetDcompBalance(ClientManager.LoggedInUserId, playerId, propertyIds, bucketViewIds);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetDcompBalance :: " + ex.ToString());
            }

            return result;
        }

        public List<BucketViewAdGroup> GetAllBucketViewAdGroups()
        {
            List<BucketViewAdGroup> result = null;
            try
            {
                result = ATILoyaltyLiteService.GetAllBucketViewAdGroups(this.GetAdgroupIds());
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetAllBucketViewAdGroups :: " + ex.ToString());
            }

            return result;
        }

        public List<string> GetPlayerFlagNames(long playerId)
        {
            List<string> result = null;
            try
            {
                result = ATILoyaltyLiteService.GetPlayerFlagNames(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerFlagNames:: " + ex.ToString());
            }

            return result;
        }

        public void BindBalanceSummary(bool isPlayerMerged, long propertyId)
        {
            var playerId = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId);
            if (playerId == 0) return;

            var gamingDateTime = ATILoyaltyLiteService.GetPropertyGamingDate(propertyId, DateTimeOffset.Now);
            var propertyDateTime = ATILoyaltyLiteService.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propertyId);

            var bucketInfoCollection = ClientManager.BucketInfoCollection;
            var bucketViewInfoCollection = ClientManager.AllBucketViews;

            if (bucketInfoCollection != null)
            {
                var pointBucketViewId = bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(GlobalConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.BucketViewInfos.FirstOrDefault()?.BucketViewId ?? 0;

                int pointBucketId = bucketInfoCollection.Any(b => b.Name.Equals(GlobalConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture)) ? bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(GlobalConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture)).ID : 0;

                var PromoBucketViewId = bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(GlobalConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture))?.BucketViewInfos.FirstOrDefault()?.BucketViewId ?? 0;

                var promoBucketId = bucketInfoCollection.Any(b => b.Name.Equals(GlobalConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)) ? bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(GlobalConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)).ID : 0;

                var primaryBucketViewId = bucketViewInfoCollection.SingleOrDefault(x => x.IsDownloadable)?.PrimaryBucketViewId ?? 0;
                var compOnOasisBucketViewId = bucketViewInfoCollection.FirstOrDefault(x => x.IsComp)?.Id ?? 0;

                var bucketViewIds = new List<int>();
                if (pointBucketViewId != 0) bucketViewIds.Add(pointBucketViewId);
                if (PromoBucketViewId != 0) bucketViewIds.Add(PromoBucketViewId);
                if (primaryBucketViewId != 0) bucketViewIds.Add(primaryBucketViewId);
                if (compOnOasisBucketViewId != 0) bucketViewIds.Add(compOnOasisBucketViewId);

                var dsEarnedTodayBalances = ATILoyaltyLiteService.GetPlayerEarnedTodayBalance(playerId, propertyId, gamingDateTime, promoBucketId, bucketViewIds);
                if (bucketViewInfoCollection != null)
                {
                    bucketViewIds.Clear();
                    bucketViewInfoCollection.ForEach(bv => { bucketViewIds.Add(bv.Id); });
                }
                var playerBucketBalanceInfo = ATILoyaltyLiteService.GetPlayerBucketBalances(playerId, propertyId, propertyDateTime, pointBucketId, promoBucketId, bucketViewIds, ClientManager.HasDapOverridePermissionGranted);

                #region // Tier Points bucket

                if (pointBucketViewId != 0 && bucketViewInfoCollection != null
                    && bucketViewInfoCollection.Any(b => b.Id.Equals(pointBucketViewId)))
                {
                    var tierPointBucketView = bucketViewInfoCollection.SingleOrDefault(b => b.Id.Equals(pointBucketViewId));
                    TierPointBucketDisplayName = tierPointBucketView?.DisplayName ?? string.Empty;

                    if (playerBucketBalanceInfo != null && tierPointBucketView != null)
                    {
                        (int primaryBucketId, decimal totalAmount, decimal earnedTodayAmount, decimal awardAmount) = GetPointBucketViewBalance(playerBucketBalanceInfo, dsEarnedTodayBalances, tierPointBucketView);

                        var bucketInfo = bucketInfoCollection.SingleOrDefault(b => b.ID == primaryBucketId);
                        TierPointBucketBalance = GetFormatedBalance(totalAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                        TierPointBucketEarnedTodaysBalance = GetFormatedBalance(earnedTodayAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                    }
                }

                #endregion

                #region // Universal Promo bucket

                if (PromoBucketViewId != 0 && bucketViewInfoCollection != null
                    && bucketViewInfoCollection.Any(b => b.Id.Equals(PromoBucketViewId)))
                {
                    var promoBucketView = bucketViewInfoCollection.SingleOrDefault(b => b.Id.Equals(PromoBucketViewId));
                    PromoBucketDisplayName = promoBucketView?.DisplayName ?? string.Empty;

                    if (playerBucketBalanceInfo != null && promoBucketView != null)
                    {
                        (int primaryBucketId, decimal totalAmount, decimal earnedTodayAmount, decimal awardAmount) = GetPointBucketViewBalance(playerBucketBalanceInfo, dsEarnedTodayBalances, promoBucketView);

                        totalAmount = totalAmount + awardAmount;
                        var bucketInfo = bucketInfoCollection.SingleOrDefault(b => b.ID == primaryBucketId);
                        PromoBucketBalance = GetFormatedBalance(totalAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                        PromoBuckeAwardtBalance = GetFormatedBalance(awardAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                    }
                }

                #endregion

                #region // Oasis Comp Bucket & Bind Primary Point Bucket Balance

                BindOasisCompBucket(bucketViewInfoCollection, playerBucketBalanceInfo, dsEarnedTodayBalances);

                BindPrimaryPointBucketBalance(bucketViewInfoCollection, playerBucketBalanceInfo, dsEarnedTodayBalances);

                #endregion
            }
        }


        private void BindOasisCompBucket(List<EbBucketView.BucketViewInfo> allBucketViews, List<PlayerBucketBalanceInfo> playerBucketBalanceInfo, DataSet dsEarnedTodayBucketsBalances)
        {
            var compBucketview = allBucketViews.FirstOrDefault(x => x.IsComp);
            if (compBucketview != null)
            {
                CompOnOasisBucketDisplayName = compBucketview?.DisplayName ?? string.Empty;
                IsCompOnOasisConsolidatedBucket = compBucketview.IsConsolidatedBucketView;

                if (compBucketview.IsConsolidatedBucketView) GetPointBucketBalance(playerBucketBalanceInfo, compBucketview, true);
                (int primaryBucketId, decimal totalAmount, decimal earnedTodayAmount, decimal awardAmount) = GetPointBucketViewBalance(playerBucketBalanceInfo, dsEarnedTodayBucketsBalances, compBucketview);

                var bucketInfo = _bucketInfoCollection.SingleOrDefault(b => b.ID == primaryBucketId);
                CompOnOasisBucketBalance = GetFormatedBalance(totalAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                CompOnOasisBucketAwards = GetFormatedBalance(awardAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                CompOnOasisBucketEarnedToday = GetFormatedBalance(earnedTodayAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
            }
        }

        private void BindPrimaryPointBucketBalance(List<EbBucketView.BucketViewInfo> allBucketViews, List<PlayerBucketBalanceInfo> playerBucketBalanceInfo, DataSet dsEarnedTodayBucketsBalances)
        {
            var primaryBucketViewId = allBucketViews.SingleOrDefault(x => x.IsDownloadable)?.PrimaryBucketViewId;
            var primaryPointBucketViews = allBucketViews.SingleOrDefault(x => x.Id == primaryBucketViewId);


            if (primaryPointBucketViews != null)
            {
                PrimaryPointBucketDisplayName = primaryPointBucketViews.DisplayName;
                IsPrimaryPointConsolidatedBucket = primaryPointBucketViews.IsConsolidatedBucketView;

                if (primaryPointBucketViews.IsConsolidatedBucketView) GetPointBucketBalance(playerBucketBalanceInfo, primaryPointBucketViews, false);
                (int primaryBucketId, decimal totalAmount, decimal earnedTodayAmount, decimal awardAmount) = GetPointBucketViewBalance(playerBucketBalanceInfo, dsEarnedTodayBucketsBalances, primaryPointBucketViews);
                var bucketInfo = _bucketInfoCollection.SingleOrDefault(b => b.ID == primaryBucketId);
                PrimaryPointBucketBalance = GetFormatedBalance(totalAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                PrimaryPointBucketAwards = GetFormatedBalance(awardAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                PrimaryPointBucketEarnedToday = GetFormatedBalance(earnedTodayAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
            }
        }

        private (int primaryBucketId, decimal totalAmount, decimal earnedTodayAmount, decimal awardAmount) GetPointBucketViewBalance(List<PlayerBucketBalanceInfo> playerBucketBalanceInfo, DataSet dsEarnedTodayBucketsBalances, BucketViewInfo bucketView)
        {
            decimal totalAmount = 0; decimal earnedTodayAmount = 0; int primaryBucketId = 0; decimal awardAmount = 0;
            if (bucketView.BucketInfo != null)
            {
                foreach (var bucket in bucketView.BucketInfo)
                {
                    if (bucket.IsPrimaryBucket) primaryBucketId = bucket.Id;

                    totalAmount += playerBucketBalanceInfo.FirstOrDefault(b => b.BucketId == bucket.Id)?.BucketBalance ?? 0;
                    awardAmount += playerBucketBalanceInfo.FirstOrDefault(b => b.BucketId == bucket.Id)?.BucketAwardBalance ?? 0;
                    var pointRow = (dsEarnedTodayBucketsBalances.Tables.Count > 0) ? dsEarnedTodayBucketsBalances.Tables[0].AsEnumerable().SingleOrDefault(row => row.Field<Int16>("BucketID") == bucket.Id) : null;
                    earnedTodayAmount += pointRow != null ? Convert.ToDecimal(pointRow["BucketAmount"]) : 0;
                }
            }

            return (primaryBucketId, totalAmount, earnedTodayAmount, awardAmount);
        }

        private void GetPointBucketBalance(List<PlayerBucketBalanceInfo> playerBucketBalanceInfo, BucketViewInfo bucketView, bool isCompOnOasis)
        {
            var resultset = new List<PopupBucketBalanceInfo>();
            if (bucketView.BucketInfo != null)
            {
                foreach (var bucket in bucketView.BucketInfo)
                {
                    var bucketInfo = _bucketInfoCollection.SingleOrDefault(b => b.ID == bucket.Id);
                    decimal totalAmount = playerBucketBalanceInfo.FirstOrDefault(b => b.BucketId == bucket.Id)?.BucketBalance ?? 0;
                    var formattedAmount = GetFormatedBalance(totalAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                    resultset.Add(new PopupBucketBalanceInfo()
                    {
                        BucketName = bucketInfo.Name,
                        BucketBalance = (totalAmount < 0) ? $"({formattedAmount})" : formattedAmount
                    });
                }

                if (isCompOnOasis)
                {
                    CompOnOasisSubBuckets = resultset;
                }
                else
                {
                    PrimaryPointsSubBuckets = resultset;
                }
            }

        }

        public long UnFreezePlayerFrozenBuckets(long playerId, List<Model.PlayerFrozenBucket> frozenBuckets)
        {
            List<BO.Transactions.PlayerFrozenBucket> frozenBucketsRequest = new List<PlayerFrozenBucket>();
            frozenBuckets.ForEach(b =>
            {
                if (b.IsSelected)
                {
                    frozenBucketsRequest.Add(new PlayerFrozenBucket()
                    {
                        BucketViewID = b.BucketViewId,
                        FrozenPropertyID = ClientManager.PropertyID
                    });
                }
            });
            var result = ATILoyaltyLiteService.UnFreezePlayerFrozenBuckets(playerId, frozenBucketsRequest, LoggedInUserId);
            if (result > 0)
            {
                _frozenBuckets = null;
            }

            return result;
        }
        public long UnFreezePlayerFrozenGroups(long playerId, List<Model.PlayerFrozenGroup> frozenGroups)
        {
            var frozenGroupsRequest = new List<GroupFrozenBucket>();
            frozenGroups.ForEach(b =>
            {
                if (b.IsSelected)
                {
                    frozenGroupsRequest.Add(new GroupFrozenBucket()
                    {
                        GroupMasterID = b.GroupMasterId,
                        FrozenPropertyID = ClientManager.PropertyID
                    });
                }
            });
            var result = ATILoyaltyLiteService.UnFreezePlayerFrozenGroups(playerId, frozenGroupsRequest, LoggedInUserId);
            if (result > 0)
            {
                _frozenGroups = null;
            }

            return result;
        }

        public long PublishMessageForRedeemption(PointInfo redeemRequestMessage, out string message)
        {
            return ATILoyaltyLiteService.PublishMessageForRedeemption(redeemRequestMessage, LoggedInUserId, out message);
        }
        public string GetPropTimeZoneInfo(long propertyId)
        {
            return ATILoyaltyLiteService.GetPropertyTimeZoneInfo(propertyId);
        }

        public DateTimeOffset? GetPropertyTimeZoneDate(string timeZone, DateTime dateTime)
        {
            return ATILoyaltyLiteService.GetPropertyTimeZoneDate(timeZone, dateTime);
        }

        public void PublishMessageToOutbound(DataSet ds)
        {
            ATILoyaltyLiteService.PublishMessageToOutbound(ds, LoggedInUserId);
        }

        public int ImageToDatabase(long playerID, byte[] playerImage, byte[] IDimage)
        {
            return ATILoyaltyLiteService.ImageToDatabase(playerID, playerImage, IDimage);
        }

        /// <summary>
        /// GetAll NonUniverseProperties with GamingDate
        /// </summary>
        /// <param name="excludeChildAndNonCasino"></param>
        /// <returns></returns>
        public DataTable GetAllNonUniversePropertiesGamingDate(bool excludeChildAndNonCasino = false)
        {
            return ATILoyaltyLiteService.GetAllNonUniversePropertiesGamingDate(excludeChildAndNonCasino);
        }
        public List<UC_PL_Card> GetPlayerCardsByPlayerId(long playerId)
        {
            return ATILoyaltyLiteService.GetPlayerCardsByPlayerId(playerId);
        }
        public string GenerateNewOCR(long playerId)
        {
            return ATILoyaltyLiteService.GenerateNewOCR(playerId);
        }
        public List<PlayerCardSeeds> PlayerCardSeedsGetAll(long playerId)
        {
            return ATILoyaltyLiteService.PlayerCardSeedsGetAll(playerId);
        }
        public UC_PL_Player GetUniversalIdFromMagneticCardSwipeNumber(string cardSwipe)
        {
            return ATILoyaltyLiteService.GetUniversalIdFromMagneticCardSwipeNumber(cardSwipe);
        }
        public static long GetContactStatusId(ContactStatusTypeEnum contactStatus)
        {
            return ATILoyaltyLiteService.GetContactStatusId(contactStatus);
        }

        public DataSet AssignSameOffertoMultiplePatron(PatronOffer offer)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.AssignSameOffertoMultiplePatron(offer);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager AssignSameOffertoMultiplePatron :: " + ex.ToString());
            }

            return ds;
        }

        public DataSet RemoveOfferFromMultiPlePlayers(long? offerMasterId, DataTable playerIds, string updatedBy, long? sourcePropertyID, string authorizerID, string assignmentSource, string ipAddress, string comment, long? reasonId, long overrideTypeId)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteService.RemoveOfferFromMultiPlePlayers(offerMasterId, playerIds, updatedBy, sourcePropertyID, authorizerID, assignmentSource, ipAddress, comment, reasonId, overrideTypeId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager AssignSameOffertoMultiplePatron :: " + ex.ToString());
            }

            return ds;
        }

        public List<PlayerGroupParticipationFlags> GetPlayerGroupParticipationFlags(long playerId, DateTime todayDate, bool active)
        {
            List<PlayerGroupParticipationFlags> result = new List<PlayerGroupParticipationFlags>();
            try
            {
                result = ATILoyaltyLiteService.GetPlayerGroupParticipationFlags(playerId, todayDate, active);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetPlayerGroupParticipationFlags :: " + ex.ToString());
            }
            return result;
        }

        public List<BucketBalanceExpiration> GetBucketBalanceExpirationByPlayerId(long playerId)
        {
            List<BucketBalanceExpiration> result = new List<BucketBalanceExpiration>();
            try
            {
                result = ATILoyaltyLiteService.GetBucketBalanceExpirationByPlayerId(playerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetBucketBalanceExpirationByPlayerId :: " + ex.ToString());
            }
            return result;
        }

        public List<ContactVerificationResponse> GetSugguestedContactsFromAPI(List<VerificationQueryParams> verificationQueryParams)
        {
            List<ContactVerificationResponse> response = new List<ContactVerificationResponse>();
            try
            {
                response = ATILoyaltyLiteService.GetSugguestedContactsFromAPI(LoggedInUserId, verificationQueryParams)?.ToList();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetSugguestedContactsFromAPI :: " + ex.ToString());
            }
            return response;
        }

        public List<ContactVerificationStatus> GetContactVerificationStatus()
        {
            List<ContactVerificationStatus> result = new List<ContactVerificationStatus>();
            try
            {
                result = ATILoyaltyLiteService.GetContactVerificationStatus();
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetContactVerificationStatus :: " + ex.ToString());
            }
            return result;
        }

        public bool AddPlayersToGroup(int groupMasterId, List<GroupsAndRewards.Patron> patrons, out string message, string source = "")
        {
            bool result = false;
            message = string.Empty;
            try
            {
                result = ATILoyaltyLiteService.AddPlayersToGroup(groupMasterId, patrons, out message, LoggedInUserId, source);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager AddPlayersToGroup :: " + ex.ToString());
            }
            return result;
        }

        public bool DeletePlayerFromGroup(int groupMasterId, string playerIds, out string errorMessage, string source = "")
        {
            bool result = false;
            errorMessage = string.Empty;
            try
            {
                result = ATILoyaltyLiteService.DeletePlayerFromGroup(groupMasterId, playerIds, LoggedInUserId, out errorMessage, source);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager DeletePlayerFromGroup :: " + ex.ToString());
            }
            return result;
        }

        public long PostPublisherMessage(GroupBenefitsAssignmentRemovalRequest data, string routingKey, string messageType)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteService.PostPublisherMessage(data, routingKey, messageType, LoggedInUserId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager PostPublisherMessage :: " + ex.ToString());
            }
            return result;
        }

        public static (long, decimal) GetTransactionToVoid(long? GroupTransactionID, long? EBTransactionID)
        {
            long result = 0;
            decimal amount = 0;
            try
            {
                (result, amount) = ATILoyaltyLiteService.GetTransactionToVoid(GroupTransactionID, EBTransactionID);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetTransactionToVoid :: " + ex.ToString());
            }
            return (result, amount);
        }

        public List<Group> GetGroups(GroupFilter groupFilter)
        {
            List<Group> result = new List<Group>();
            try
            {
                result = ATILoyaltyLiteService.GetGroups(groupFilter, LoggedInUserId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetGroups :: " + ex.ToString());
            }
            return result;
        }

        public List<GroupType> GetGroupTypes(GroupTypeFilter groupTypeFilter)
        {
            List<GroupType> result = new List<GroupType>();
            try
            {
                result = ATILoyaltyLiteService.GetGroupTypes(groupTypeFilter, LoggedInUserId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager GetGroupTypes :: " + ex.ToString());
            }
            return result;
        }

        public PlayerValid IsPlayerValid(long? PlayerId, string UniversalPlayerId)
        {
            PlayerValid validResult = null;
            try
            {
                validResult = ATILoyaltyLiteService.IsPlayerValid(PlayerId, UniversalPlayerId);
            }
            catch (Exception ex)
            {
                logEvent(LogLevel.ERROR, "Error in Client Manager IsPlayerValid :: " + ex.ToString());
            }
            return validResult;
        }

    }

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

    public enum ContactVerificationStatusEnum
    {
        /// <summary>
        /// The notverified
        /// </summary>
        NOTVERIFIED = 1,
        /// <summary>
        /// The verified
        /// </summary>
        VERIFIED = 2,
        /// <summary>
        /// The ignored
        /// </summary>
        IGNORED = 3
    };
}
