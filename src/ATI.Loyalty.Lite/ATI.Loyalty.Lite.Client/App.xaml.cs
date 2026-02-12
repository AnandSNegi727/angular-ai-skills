using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Comp;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using Reflection = System.Reflection;

namespace ATI.Loyalty.Lite.Client
{
    public partial class App : Application
    {
        private const string LOADREASONCODE_THEOEARNING_ERROR = "Error in  App loadReasonCodeTheoEarningCredit :: ";
        /// <summary>
        /// The loyaltylite
        /// </summary>
        private const string LOYALTYLITE = "LoyaltyLite";
        private const string SUCCESSFUL = "Successful";
        private const string LINKED = "Linked";
        private const string UNLINKED = "UnLinked";
        /// <summary>
        /// The client manager
        /// </summary>
        ClientManager clientManager = new ClientManager();
        #region Delegates

        /// <summary>
        /// 
        /// </summary>
        public delegate void getPropertyListdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getDomaindel();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="objTier">The object tier.</param>
        public delegate void getTierListdel(TierInfo objTier);
        /// <summary>
        /// 
        /// </summary>
        public delegate void getStatesdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getReasonCodesdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getOverrideTypesdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getReasonAdjustdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getReasonLinkdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getReasonUnLinkdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getReasonCashbackPointdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getReasonAdjustEntriesdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getSideCarMessagesdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getLockTypedel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getATIScreenDefdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getBucketDisplayNameDel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getReasonOffersdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getLinkypesdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getTheoEarningCredit();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getVoidCompCode();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getVoidDCompCode();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getReasonViewPendingEarningdel();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getReasonAdjustGiftdel();
        public delegate void GetReasonArchive();
        public delegate void GetReasonRecover();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getReasonEventBlock();
        /// <summary>
        /// 
        /// </summary>
        public delegate void getReasonEventBlockStatus();

        /// <summary>
        /// 
        /// </summary>
        public delegate void getReasonCodeIssueComp();
        public delegate void getReasonCodeAddPlayerExclusion();
        public delegate void getReasonCodeRemovePlayerExclusion();
        public delegate void getReasonSecondaryAuthorization();
        public delegate void getReasonAdjustPromoDollars();
        public delegate void getReasonAdjustBucketBalance();
        public delegate void getReasonPinUpdate();
        #endregion

        #region Static Data list
        /// <summary>
        /// Gets or sets the universal player identifier.
        /// </summary>
        /// <value>
        /// The universal player identifier.
        /// </value>
        public static string UniversalPlayerId { get; set; }
        /// <summary>
        /// Gets or sets the card swipe mode.
        /// </summary>
        /// <value>
        /// The card swipe mode.
        /// </value>
        public static string CardSwipeMode { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the comp available.
        /// </summary>
        /// <value>
        /// The comp available.
        /// </value>
        public static decimal CompAvailable { get; set; } = 0;
        /// <summary>
        /// Gets or sets the comp value.
        /// </summary>
        /// <value>
        /// The comp value.
        /// </value>
        public static decimal CompValue { get; set; } = 0;
        /// <summary>
        /// Gets or sets the Is Chargeless Comp value.
        /// </summary>
        /// <value>
        /// The Is Chargeless Comp.
        /// </value>
        public static bool IsChargelessComp { get; set; } = false;

        /// <summary>
        /// Gets or sets the comp item identifier.
        /// </summary>
        /// <value>
        /// The comp item identifier.
        /// </value>
        public static long CompItemId { get; set; } = 0;
        /// <summary>
        /// Gets or sets the outlet identifier.
        /// </summary>
        /// <value>
        /// The outlet identifier.
        /// </value>
        public static long OutletId { get; set; } = 0;

        /// <summary>
        /// Gets or sets the comp type identifier.
        /// </summary>
        /// <value>
        /// The comp type identifier.
        /// </value>
        public static long CompTypeId { get; set; } = 0;
        /// <summary>
        /// Gets or sets the secondary user ad group.
        /// </summary>
        /// <value>
        /// The secondary user ad group.
        /// </value>
        public static long SecondaryUserADGroup { get; set; } = 0;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is secondary authorization required.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is secondary authorization required; otherwise, <c>false</c>.
        /// </value>
        public static bool IsSecondaryAuthorizationRequired { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is authorization required.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is authorization required; otherwise, <c>false</c>.
        /// </value>
        public static bool IsAuthorizationRequired { get; set; } = false;
        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public static string Message { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the comment.
        /// </summary>
        /// <value>
        /// The comment.
        /// </value>
        public static string Comment { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the secondary authorizer.
        /// </summary>
        /// <value>
        /// The secondary authorizer.
        /// </value>
        public static string SecondaryAuthorizer { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is comp.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is comp; otherwise, <c>false</c>.
        /// </value>
        public static bool IsComp { get; set; } = false;

        /// <summary>
        /// Gets or sets the assigned property.
        /// </summary>
        /// <value>
        /// The assigned property.
        /// </value>
        public static List<propertyIdDet> AssignedProperty { get; set; } = new List<propertyIdDet>();


        /// <summary>
        /// Gets or sets the domain information list.
        /// </summary>
        /// <value>
        /// The domain information list.
        /// </value>
        public static List<DomainInfo> DomainInfoList { get; set; } = new List<DomainInfo>();
        /// <summary>
        /// Gets or sets the property information list.
        /// </summary>
        /// <value>
        /// The property information list.
        /// </value>
        public static List<PropertyInfo> PropertyInfoList { get; set; } = new List<PropertyInfo>();
        /// <summary>
        /// Gets or sets the tier information list.
        /// </summary>
        /// <value>
        /// The tier information list.
        /// </value>
        public static List<TierInfo> TierInfoList { get; set; } = new List<TierInfo>();
        /// <summary>
        /// Gets or sets the state details list.
        /// </summary>
        /// <value>
        /// The state details list.
        /// </value>
        public static List<StateDetails> StateDetailsList { get; set; } = new List<StateDetails>();

        /// <summary>
        /// Gets or sets the reason code information list.
        /// </summary>
        /// <value>
        /// The reason code information list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeInfoList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the override type information list.
        /// </summary>
        /// <value>
        /// The override type information list.
        /// </value>
        public static List<OverrideTypeInfo> OverrideTypeInfoList { get; set; } = new List<OverrideTypeInfo>();
        /// <summary>
        /// Gets or sets the reason code link list.
        /// </summary>
        /// <value>
        /// The reason code link list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeLinkList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code un-link list.
        /// </summary>
        /// <value>
        /// The reason code un-link list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeUnLinkList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code cashback points list.
        /// </summary>
        /// <value>
        /// The reason code cashback points list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeCashbackPointsList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code adjust entries list.
        /// </summary>
        /// <value>
        /// The reason code adjust entries list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeAdjustEntriesList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code adjust information list.
        /// </summary>
        /// <value>
        /// The reason code adjust information list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeAdjustInfoList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code add player promotion.
        /// </summary>
        /// <value>
        /// The reason code add player promotion.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeAddPlayerPromotion { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code theo earning credit list.
        /// </summary>
        /// <value>
        /// The reason code theo earning credit list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeTheoEarningCreditList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code for void comp.
        /// </summary>
        /// <value>
        /// The reason code for void comp.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeForVoidComp { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code for void comp.
        /// </summary>
        /// <value>
        /// The reason code for void discretionary comp.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeForVoidBucketBalance { get; set; } = new List<ReasonCodeInfo>();

        /// <summary>
        /// Gets or sets the reason code for seconday user authorization.
        /// </summary>
        /// <value>
        /// The reason code for seconday user authorization.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeForSecondayUserAuthorization { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the application messages list.
        /// </summary>
        /// <value>
        /// The application messages list.
        /// </value>
        public static List<AppMessages> AppMessagesList { get; set; } = new List<AppMessages>();
        /// <summary>
        /// Gets or sets the lock type information list.
        /// </summary>
        /// <value>
        /// The lock type information list.
        /// </value>
        public static List<LockTypeInfo> LockTypeInfoList { get; set; } = new List<LockTypeInfo>();
        /// <summary>
        /// Gets or sets the ati screen definition list.
        /// </summary>
        /// <value>
        /// The ati screen definition list.
        /// </value>
        public static List<ATIScreenDef> ATIScreenDefList { get; set; } = new List<ATIScreenDef>();
        /// <summary>
        /// Gets or sets the reason code assign offers list.
        /// </summary>
        /// <value>
        /// The reason code assign offers list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeAssignOffersList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the link type list.
        /// </summary>
        /// <value>
        /// The link type list.
        /// </value>
        public static List<LinkTypeInfo> LinkTypeList { get; set; } = new List<LinkTypeInfo>();
        /// <summary>
        /// Gets or sets the display tier point.
        /// </summary>
        /// <value>
        /// The display tier point.
        /// </value>
        public static BucketDisplayName DisplayTierPoint { get; set; } = new BucketDisplayName(); //Bucket Type ID =1
        /// <summary>
        /// Gets or sets the display comp.
        /// </summary>
        /// <value>
        /// The display comp.
        /// </value>
        public static BucketDisplayName DisplayComp { get; set; } = new BucketDisplayName(); // Bucket Type ID = 3
        /// <summary>
        /// Gets or sets the display gift points.
        /// </summary>
        /// <value>
        /// The display gift points.
        /// </value>
        public static BucketDisplayName DisplayGiftPoints { get; set; } = new BucketDisplayName(); // Bucket Type ID = 6
        /// <summary>
        /// Gets or sets the display cashback points.
        /// </summary>
        /// <value>
        /// The display cashback points.
        /// </value>
        public static BucketDisplayName PromoBucketDisplayNameObj { get; set; } = new BucketDisplayName();
        /// <summary>
        /// Gets or sets the display cashback points.
        /// </summary>
        /// <value>
        /// The display cashback points.
        /// </value>
        public static BucketDisplayName DisplayCashbackPoints { get; set; } = new BucketDisplayName(); // Bucket Type ID = 2

        /// <summary>
        /// The display sub bucket
        /// </summary>
        public static ConfigSubBucketDisplayName DisplaySubBucket { get; set; } = new ConfigSubBucketDisplayName();
        /// <summary>
        /// Gets or sets the display name of the tier.
        /// </summary>
        /// <value>
        /// The display name of the tier.
        /// </value>
        public static string TierDisplayName { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the application mode.
        /// </summary>
        /// <value>
        /// The application mode.
        /// </value>
        public static AppMode ApplicationMode { get; set; } = AppMode.Docked;
        /// <summary>
        /// Gets or sets the mode of operation.
        /// </summary>
        /// <value>
        /// The mode of operation.
        /// </value>
        public static OperationMode ModeOfOperation { get; set; } = OperationMode.ACSC;
        /// <summary>
        /// Gets or sets the hurdle types list.
        /// </summary>
        /// <value>
        /// The hurdle types list.
        /// </value>
        public static List<HurdleType> HurdleTypesList { get; set; } = new List<HurdleType>();
        /// <summary>
        /// Gets or sets the enable click docking.
        /// </summary>
        /// <value>
        /// The enable click docking.
        /// </value>
        public static ClickDocking EnableClickDocking { get; set; } = ClickDocking.OFF;
        /// <summary>
        /// Gets or sets the color theme.
        /// </summary>
        /// <value>
        /// The color theme.
        /// </value>
        public static string ColorTheme { get; set; } = "#91191D";
        /// <summary>
        /// Gets or sets the acsc session identifier.
        /// </summary>
        /// <value>
        /// The acsc session identifier.
        /// </value>
        public static string AcscSessionID { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the currency symbol.
        /// </summary>
        /// <value>
        /// The currency symbol.
        /// </value>
        public static string CurrencySymbol { get; set; } = System.Globalization.RegionInfo.CurrentRegion.CurrencySymbol;
        /// <summary>
        /// Gets or sets the display earning category.
        /// </summary>
        /// <value>
        /// The display earning category.
        /// </value>
        public static List<EarningCategory> DisplayEarningCategory { get; set; } = new List<EarningCategory>();
        /// <summary>
        /// Gets or sets the reason code view pending earning list.
        /// </summary>
        /// <value>
        /// The reason code view pending earning list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeViewPendingEarningList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code adjust gift points.
        /// </summary>
        /// <value>
        /// The reason code adjust gift points.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeAdjustGiftPoints { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code for Player Archival.
        /// </summary>
        public static List<ReasonCodeInfo> ReasonCodePlayerArchive { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code for Player Recovery.
        /// </summary>
        public static List<ReasonCodeInfo> ReasonCodePlayerRecover { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code view reinstate list.
        /// </summary>
        /// <value>
        /// The reason code view reinstate list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeViewReinstateList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code view reassign list.
        /// </summary>
        /// <value>
        /// The reason code view reassign list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeViewReassignList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code event block list.
        /// </summary>
        /// <value>
        /// The reason code event block list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeEventBlockList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// 
        /// </summary>
        public static List<ReasonCodeInfo> ReasonCodeEventBlockStatusList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the reason code adjust theo earning list.
        /// </summary>
        /// <value>
        /// The reason code adjust theo earning list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeAdjustTheoEarningList { get; set; } = new List<ReasonCodeInfo>();
        /// <summary>
        /// Gets or sets the enrollment type criteria list.
        /// </summary>
        /// <value>
        /// The enrollment type criteria list.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeAdjustPromoDollars { get; set; } = new List<ReasonCodeInfo>();

        /// <summary>
        /// Gets or sets the reason code issue comp.
        /// </summary>
        /// <value>
        /// The reason code issue comp.
        /// </value>
        public static List<ReasonCodeInfo> ReasonCodeIssueComp { get; set; } = new List<ReasonCodeInfo>();
        public static List<ReasonCodeInfo> ReasonAddPlayerExclusion { get; set; } = new List<ReasonCodeInfo>();
        public static List<ReasonCodeInfo> ReasonRemovePlayerExclusion { get; set; } = new List<ReasonCodeInfo>();
        public static List<ReasonCodeInfo> ReasonCodeAdjustBucketBalance { get; set; } = new List<ReasonCodeInfo>();
        public static List<ReasonCodeInfo> ReasonCodePinUpdate { get; set; } = new List<ReasonCodeInfo>();

        /// <summary>
        /// Gets or sets the enrollment type criteria list.
        /// </summary>
        /// <value>
        /// The enrollment type criteria list.
        /// </value>
        public static EnrollmentTypeCriteria EnrollmentTypeCriteriaList { get; set; } = new EnrollmentTypeCriteria();
        /// <summary>
        /// Gets or sets the identification criteria.
        /// </summary>
        /// <value>
        /// The identification criteria.
        /// </value>
        public static IdentificationCriteria IdentificationCriteria { get; set; } = new IdentificationCriteria();
        /// <summary>
        /// Gets or sets the other criteria.
        /// </summary>
        /// <value>
        /// The other criteria.
        /// </value>
        public static OtherCriteria OtherCriteria { get; set; } = new OtherCriteria();
        /// <summary>
        /// Gets or Sets EnrollmentDefaultsList.
        /// </summary>
        public static List<EnrollmentDefault> EnrollmentDefaultList { get; set; } = new List<EnrollmentDefault>();
        /// <summary>
        /// Gets or sets the type of the address.
        /// </summary>
        /// <value>
        /// The type of the address.
        /// </value>
        public static List<ATI.Loyalty.Lite.Entity.AddressType> AddressType { get; set; } = new List<ATI.Loyalty.Lite.Entity.AddressType>();
        /// <summary>
        /// Gets or sets the type of the enrollment.
        /// </summary>
        /// <value>
        /// The type of the enrollment.
        /// </value>
        public static List<EnrollmentType> EnrollmentType { get; set; } = new List<EnrollmentType>();
        public static PromoTransactionDetail PromoTransactionDetail { get; set; } = new PromoTransactionDetail();

        public static PlayerPromoTransactions PlayerPromoTransaction { get; set; } = new PlayerPromoTransactions();
        public static BucketDisplayName SelectedBucket { get; set; } = new BucketDisplayName(); // Selected bucket from Home for Other Bucket Types.
        #endregion

        /// <summary>
        /// The asynchronous handler
        /// </summary>
        static EventWaitHandle AsyncHandler = new EventWaitHandle(false, EventResetMode.ManualReset);
        /// <summary>
        /// The completed count
        /// </summary>
        int CompletedCount = 0;
        /// <summary>
        /// Gets or sets the main window of the application.
        /// </summary>
        public static new Window MainWindow { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [adjust screen enabled].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [adjust screen enabled]; otherwise, <c>false</c>.
        /// </value>
        public static bool AdjustScreenEnabled { get; set; } = false;
        /// <summary>
        /// Gets or sets a value indicating whether [screen scrap enabled].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [screen scrap enabled]; otherwise, <c>false</c>.
        /// </value>
        public static bool ScreenScrapEnabled { get; set; } = false;
        /// <summary>
        /// Gets or sets the screen manual definition.
        /// </summary>
        /// <value>
        /// The screen manual definition.
        /// </value>
        public static string ScreenManualDef { get; set; } = null;
        /// <summary>
        /// Gets or sets the objclientmanager.
        /// </summary>
        /// <value>
        /// The objclientmanager.
        /// </value>
        public static ClientManager objclientmanager { get; set; } = new ClientManager();
        /// <summary>
        /// Gets or sets a value indicating whether [page loading].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [page loading]; otherwise, <c>false</c>.
        /// </value>
        public static bool PageLoading { get; set; } = false;
        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public static string UserName { get; set; }
        /// <summary>
        /// Gets or sets the name of the domain.
        /// </summary>
        /// <value>
        /// The name of the domain.
        /// </value>
        public static string DomainName { get; set; }
        /// <summary>
        /// Gets or sets the assigned property i ds.
        /// </summary>
        /// <value>
        /// The assigned property i ds.
        /// </value>
        public static string AssignedPropertyIDs { get; set; }
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public static long PlayerID { get; set; }
        /// <summary>
        /// Gets or sets the universal identifier.
        /// </summary>
        /// <value>
        /// The universal identifier.
        /// </value>
        public static string UniversalId { get; set; }

        public static Grid InnerGrid { get; set; }

        public static BucketViewInfo PromoBucketViewInfo { get; set; }

        public static BucketViewInfo TierPointBucketViewInfo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public enum BucketType
        {
            /// <summary>
            /// The tier point
            /// </summary>
            TierPoint = 1,
            /// <summary>
            /// The comps
            /// </summary>
            Comps = 3,
            /// <summary>
            /// The choice credit
            /// </summary>
            ChoiceCredit = 5,
            /// <summary>
            /// The cashback points
            /// </summary>
            CashbackPoints = 2,
            /// <summary>
            /// The deferred cashback
            /// </summary>
            DeferredCashback = 4,
            /// <summary>
            /// The gift points
            /// </summary>
            GiftPoints = 6
        }

        /// <summary>
        /// Bucket Sub Type
        /// </summary>
        public enum BucketSubType
        {
            /// <summary>
            /// base
            /// </summary>
            Base = 1,
            /// <summary>
            /// bonus
            /// </summary>
            Bonus = 2,
            /// <summary>
            /// promo
            /// </summary>
            Promo = 3
        };

        /// <summary>
        /// Loads the data.
        /// </summary>
        private void LoadData()
        {
            try
            {
                TierInfo objTier = new TierInfo();
                getDomaindel objgetDomaindel = new getDomaindel(loadDomain);
                IAsyncResult AsyncgetDomainResult = objgetDomaindel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetDomaindel.EndInvoke(AsyncgetDomainResult);

                getPropertyListdel objgetPropertyListdel = new getPropertyListdel(loadProperty);
                IAsyncResult AsyncgetPropertyListResult = objgetPropertyListdel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetPropertyListdel.EndInvoke(AsyncgetPropertyListResult);

                getTierListdel objgetTierListdel = new getTierListdel(loadTier);
                IAsyncResult AsyncgetTierListdelResult = objgetTierListdel.BeginInvoke(objTier, new AsyncCallback(LoadComplete), null);
                objgetTierListdel.EndInvoke(AsyncgetTierListdelResult);

                getStatesdel objgetStatesdel = new getStatesdel(loadStates);
                IAsyncResult AsyncgetStatesdelResult = objgetStatesdel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetStatesdel.EndInvoke(AsyncgetStatesdelResult);

                getReasonCodesdel objgetReasonCodesdel = new getReasonCodesdel(loadReasonCode);
                IAsyncResult AsyncgetReasonCodesdelResult = objgetReasonCodesdel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetReasonCodesdel.EndInvoke(AsyncgetReasonCodesdelResult);

                getOverrideTypesdel objgetOverrideTypesdel = new getOverrideTypesdel(loadOverrideTypes);
                IAsyncResult AsyncgetOverrideTypesdelResult = objgetOverrideTypesdel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetOverrideTypesdel.EndInvoke(AsyncgetOverrideTypesdelResult);

                getReasonAdjustdel objgetReasonAdjustdel = new getReasonAdjustdel(loadReasonAdjust);
                IAsyncResult AsyncgetReasonAdjustdelResult = objgetReasonAdjustdel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetReasonAdjustdel.EndInvoke(AsyncgetReasonAdjustdelResult);

                getSideCarMessagesdel objgetSideCarMessagesdel = new getSideCarMessagesdel(loadSideCarMessages);
                IAsyncResult AsyncgetSideCarMessagesdelResult = objgetSideCarMessagesdel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetSideCarMessagesdel.EndInvoke(AsyncgetSideCarMessagesdelResult);


                getLockTypedel objgetLockTypedel = new getLockTypedel(loadLockTypes);
                IAsyncResult AsyncgetLockTypedelResult = objgetLockTypedel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetLockTypedel.EndInvoke(AsyncgetLockTypedelResult);


                getReasonLinkdel objgetReasonLinkdel = new getReasonLinkdel(loadReasonLink);
                IAsyncResult AsyncgetReasonLinkdelResult = objgetReasonLinkdel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetReasonLinkdel.EndInvoke(AsyncgetReasonLinkdelResult);

                getReasonUnLinkdel objgetReasonUnLinkdel = new getReasonUnLinkdel(loadReasonUnLink);
                IAsyncResult AsyncgetReasonUnLinkdelResult = objgetReasonUnLinkdel.BeginInvoke(new AsyncCallback(LoadComplete), null);

                getReasonCashbackPointdel objgetReasonCashbackPointdel = new getReasonCashbackPointdel(loadReasonCashbackPoints);
                IAsyncResult AsyncgetReasonCashbackPointdelResult = objgetReasonCashbackPointdel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetReasonCashbackPointdel.EndInvoke(AsyncgetReasonCashbackPointdelResult);

                getReasonAdjustEntriesdel objgetReasonAdjustEntriesdel = new getReasonAdjustEntriesdel(loadReasonAdjustEntries);
                IAsyncResult AsyncgetReasonAdjustEntriesdelResult = objgetReasonAdjustEntriesdel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetReasonAdjustEntriesdel.EndInvoke(AsyncgetReasonAdjustEntriesdelResult);


                getReasonLinkdel objgetReasonAddPromotiondel = new getReasonLinkdel(loadReasonPlayerPromotion);
                IAsyncResult AsyncgetReasonAddPromotiondelResult = objgetReasonAddPromotiondel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetReasonAddPromotiondel.EndInvoke(AsyncgetReasonAddPromotiondelResult);


                getATIScreenDefdel objgetATIScreenDef = new getATIScreenDefdel(loadATIScreenDef);
                IAsyncResult AsyncgetATIScreenDef = objgetATIScreenDef.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetATIScreenDef.EndInvoke(AsyncgetATIScreenDef);

                getBucketDisplayNameDel objgetBucketDisplayNameDef = new getBucketDisplayNameDel(loadBucketNameDef);
                IAsyncResult AsyncgetBucketNameDef = objgetBucketDisplayNameDef.BeginInvoke(new AsyncCallback(LoadComplete), null);

                objgetBucketDisplayNameDef.EndInvoke(AsyncgetBucketNameDef);


                getReasonOffersdel objgetReasonOfferdel = new getReasonOffersdel(loadReasonAssignOffers);
                IAsyncResult AsynchgetReasonOffersdelResult = objgetReasonOfferdel.BeginInvoke(new AsyncCallback(LoadComplete), null);

                objgetReasonOfferdel.EndInvoke(AsynchgetReasonOffersdelResult);

                getTheoEarningCredit objgetTheoEarningCredit = new getTheoEarningCredit(loadReasonCodeTheoEarningCredit);
                IAsyncResult AsyncgetTheoEarningCreditResult = objgetTheoEarningCredit.BeginInvoke(new AsyncCallback(LoadComplete), null);

                objgetTheoEarningCredit.EndInvoke(AsyncgetTheoEarningCreditResult);


                getVoidDCompCode objgetVoidDCompCode = new getVoidDCompCode(loadReasonCodeForVoidBucketBalance);
                IAsyncResult AsyncgetVoidDCompCodeResult = objgetVoidDCompCode.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetVoidDCompCode.EndInvoke(AsyncgetVoidDCompCodeResult);


                getReasonViewPendingEarningdel objgetReasonViewPendingEarningdel = new getReasonViewPendingEarningdel(LoadReasonCodeViewPendingEarningList);
                IAsyncResult AsyncgetViewPendingEarningdelResult = objgetReasonViewPendingEarningdel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetReasonViewPendingEarningdel.EndInvoke(AsyncgetViewPendingEarningdelResult);


                getLinkypesdel objgetLinktypesdel = new getLinkypesdel(loadLinkTypes);
                IAsyncResult AsyncgetLinktypesdelResult = objgetLinktypesdel.BeginInvoke(new AsyncCallback(LoadComplete), null);

                objgetLinktypesdel.EndInvoke(AsyncgetLinktypesdelResult);


                getReasonAdjustGiftdel objgetReasonCodeAdjustGiftPoints = new getReasonAdjustGiftdel(loadReasonCodeAdjustGiftPoints);
                IAsyncResult AsyncgetReasonCodeAdjustGiftPoints = objgetReasonCodeAdjustGiftPoints.BeginInvoke(new AsyncCallback(LoadComplete), null);

                objgetReasonCodeAdjustGiftPoints.EndInvoke(AsyncgetReasonCodeAdjustGiftPoints);


                GetReasonArchive objGetArchiveReasonCode = new GetReasonArchive(LoadReasonCodeOfArchive);
                IAsyncResult asyncGetArchiveReasonCode = objGetArchiveReasonCode.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objGetArchiveReasonCode.EndInvoke(asyncGetArchiveReasonCode);


                                GetReasonRecover objGetRecoverReasonCode = new GetReasonRecover(LoadReasonCodeOfRecover);
                IAsyncResult asyncGetRecoverReasonCode = objGetRecoverReasonCode.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objGetRecoverReasonCode.EndInvoke(asyncGetRecoverReasonCode);


                getReasonViewPendingEarningdel objgetReasonViewReassigndel = new getReasonViewPendingEarningdel(LoadReasonCodeViewReassignList);
                IAsyncResult AsyncgetViewReassigndelResult = objgetReasonViewReassigndel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetReasonViewReassigndel.EndInvoke(AsyncgetViewReassigndelResult);

                getReasonViewPendingEarningdel objgetReasonViewReinstatedel = new getReasonViewPendingEarningdel(LoadReasonCodeViewReinstateList);
                IAsyncResult AsyncgetViewReinstatedelResult = objgetReasonViewReinstatedel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetReasonViewReinstatedel.EndInvoke(AsyncgetViewReinstatedelResult);

                getReasonEventBlock objgetEventBlock = new getReasonEventBlock(LoadReasonCodeEventBlockList);
                IAsyncResult AsyncgetEventBlockResult = objgetEventBlock.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetEventBlock.EndInvoke(AsyncgetEventBlockResult);



                getReasonEventBlockStatus objgetEventBlockStatus = new getReasonEventBlockStatus(LoadReasonCodeEventBlockStatusList);
                IAsyncResult AsyncgetEventBlockStatusResult = objgetEventBlockStatus.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetEventBlockStatus.EndInvoke(AsyncgetEventBlockStatusResult);


                getReasonSecondaryAuthorization objgetReasonSecondaryAuthorization = new getReasonSecondaryAuthorization(loadReasonCodeSecondaryUserAuthorization);
                IAsyncResult AsyncgetReasonSecondaryAuthorization = objgetReasonSecondaryAuthorization.BeginInvoke(new AsyncCallback(LoadComplete), null);
                objgetReasonSecondaryAuthorization.EndInvoke(AsyncgetReasonSecondaryAuthorization);



                getReasonAdjustPromoDollars objGetAdjustPromoDollar = new getReasonAdjustPromoDollars(LoadReasonCodeAdjustPromoDollars);
                IAsyncResult AsyncgetAdjustPromoDollarsResult = objGetAdjustPromoDollar.BeginInvoke(new AsyncCallback(LoadComplete), null);

                objGetAdjustPromoDollar.EndInvoke(AsyncgetAdjustPromoDollarsResult);


                getReasonCodeIssueComp objGetIssueCompReason = new getReasonCodeIssueComp(LoadReasonCodeIssueComp);
                objGetIssueCompReason.BeginInvoke(new AsyncCallback(LoadComplete), null);

                getReasonCodeAddPlayerExclusion objGetAddPlayerExclusionReason = new getReasonCodeAddPlayerExclusion(LoadReasonCodeAddPlayerExclusion);
                objGetAddPlayerExclusionReason.BeginInvoke(new AsyncCallback(LoadComplete), null);

                getReasonCodeRemovePlayerExclusion objGetRemovePlayerExclusionReason = new getReasonCodeRemovePlayerExclusion(LoadReasonCodeRemovePlayerExclusion);
                objGetRemovePlayerExclusionReason.BeginInvoke(new AsyncCallback(LoadComplete), null);

                getReasonAdjustBucketBalance getReasonAdjustBucketBalance = new getReasonAdjustBucketBalance(LoadReasonCodeAdjustBucketBalance);
                getReasonAdjustBucketBalance.BeginInvoke(new AsyncCallback(LoadComplete), null);

                getReasonPinUpdate getReasonPinUpdate = new getReasonPinUpdate(LoadReasonCodePinUpdate);
                IAsyncResult getReasonPinUpdateResult = getReasonPinUpdate.BeginInvoke(new AsyncCallback(LoadComplete), null);
                getReasonPinUpdate.EndInvoke(getReasonPinUpdateResult);

                if (System.Configuration.ConfigurationManager.AppSettings["ApplicationMode"] == "Floating")
                    ApplicationMode = AppMode.Floating;
                else
                    ApplicationMode = AppMode.Docked;

                if (System.Configuration.ConfigurationManager.AppSettings["ModeOfOperation"] == "ACSC")
                    ModeOfOperation = OperationMode.ACSC;
                else
                    ModeOfOperation = OperationMode.ATI;

                if (System.Configuration.ConfigurationManager.AppSettings["EnableClickDocking"] == "ON")
                    EnableClickDocking = ClickDocking.ON;
                else
                    EnableClickDocking = ClickDocking.OFF;

                ColorTheme = System.Configuration.ConfigurationManager.AppSettings["ColorTheme"];
                if (string.IsNullOrEmpty(ColorTheme))
                {
                    ColorTheme = "#91191D";
                }
                ResourceDictionary resources = this.Resources;
                try
                {
                    resources["TitleBackGroundColor"] = (System.Windows.Media.Brush)(new System.Windows.Media.BrushConverter().ConvertFrom(ColorTheme));
                }
                catch
                {
                    // set to default red color
                    ColorTheme = "#91191D";
                    resources["TitleBackGroundColor"] = (System.Windows.Media.Brush)(new System.Windows.Media.BrushConverter().ConvertFrom(ColorTheme));
                }

                try
                {
                    AcscSessionID = System.Configuration.ConfigurationManager.AppSettings["SessionId"];
                    AcscSessionID = AcscSessionID.Trim();
                }
                catch { }

                AsyncHandler.WaitOne();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App LoadData :: " + ex.Message);
            }

        }
        /// <summary>
        /// Gets the message.
        /// </summary>
        /// <param name="MessageCode">The message code.</param>
        public static void getMessage(string MessageCode)
        {
            ClientManager.Message = "";
            try
            {
                string Filtered = App.AppMessagesList.Where(t => t.MsgCode == MessageCode).FirstOrDefault().MsgDesc;
                ClientManager.Message = Filtered;
                if (MessageCode.IsIn("RmvExc", "AsgnExc", "UpdExc"))
                {
                    ClientManager.Title = "Success!";
                }
                else
                {
                    ClientManager.Title = "Warning!";
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App getMessage :: " + ex.Message);
            }
        }
        /// <summary>
        /// Loads the domain.
        /// </summary>
        private void loadDomain()
        {
            try
            {
                DomainInfoList = clientManager.getDomain();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadDomain :: " + ex.Message);
            }
        }
        /// <summary>
        /// Loads the lock types.
        /// </summary>
        private void loadLockTypes()
        {
            try
            {
                LockTypeInfoList = clientManager.getLockTypes();
                //LockTypeInfo objlock = new LockTypeInfo();
                //objlock.TierLockType = "NONE";
                //objlock.TierLockTypeID = -1;

                //LockTypeInfoList.Add(objlock);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadLockTypes :: " + ex.Message);
            }

        }
        /// <summary>
        /// Loads the reason adjust.
        /// </summary>
        private void loadReasonAdjust()
        {
            try
            {
                ReasonCodeAdjustInfoList = clientManager.getReasonAdjust();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonAdjust :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the reason code theo earning credit.
        /// </summary>
        private void loadReasonCodeTheoEarningCredit()
        {
            try
            {
                ReasonCodeTheoEarningCreditList = clientManager.getTheoEarningReasonCodes((int)ClientManager.OverRideType.LoyaltyLiteTheoEarning);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, LOADREASONCODE_THEOEARNING_ERROR + ex.Message);
            }
        }

        /// <summary>
        /// Loads the reason code secondary user authorization.
        /// </summary>
        private void loadReasonCodeSecondaryUserAuthorization()
        {
            try
            {
                ReasonCodeForSecondayUserAuthorization = clientManager.getSecondaryUserAuthorizationReasonCodes((int)ClientManager.OverRideType.SecondaryUserAuthorization);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, LOADREASONCODE_THEOEARNING_ERROR + ex.Message);
            }
        }

        /// <summary>
        /// Loads the reason link.
        /// </summary>
        private void loadReasonLink()
        {
            try
            {
                ReasonCodeLinkList = clientManager.getLinkReasonCodes(LINKED);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonLink :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the reason un-link.
        /// </summary>
        private void loadReasonUnLink()
        {
            try
            {
                ReasonCodeUnLinkList = clientManager.getLinkReasonCodes(UNLINKED);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonLink :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the reason cashback points.
        /// </summary>
        private void loadReasonCashbackPoints()
        {
            try
            {
                ReasonCodeCashbackPointsList = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.AdjustCashbackPoint);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonCashbackPoints :: " + ex.Message);
            }
        }
        /// <summary>
        /// Loads the reason adjust entries.
        /// </summary>
        private void loadReasonAdjustEntries()
        {
            try
            {
                ReasonCodeAdjustEntriesList = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.AdjustAwarded);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonAdjustEntries :: " + ex.Message);
            }
        }
        /// <summary>
        /// Loads the reason player promotion.
        /// </summary>
        private void loadReasonPlayerPromotion()
        {
            try
            {
                ReasonCodeAddPlayerPromotion = clientManager.getPlayerPromotionsReasonCodes();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonPlayerPromotion :: " + ex.Message);
            }
        }
        /// <summary>
        /// Loads the property.
        /// </summary>
        private void loadProperty()
        {
            try
            {
                PropertyInfoList = clientManager.getPropertyList();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadProperty :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the tier.
        /// </summary>
        /// <param name="objTier">The object tier.</param>
        private void loadTier(TierInfo objTier)
        {
            try
            {
                TierInfoList = clientManager.getTierList(objTier);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadTier :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the ati screen definition.
        /// </summary>
        private void loadATIScreenDef()
        {
            try
            {
                ATIScreenDefList = clientManager.getAllATIScreenDef();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadATIScreenDef :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the reason code adjust gift points.
        /// </summary>
        private void loadReasonCodeAdjustGiftPoints()
        {
            try
            {
                ReasonCodeAdjustGiftPoints = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.AdjustGiftPoints);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonCodeAdjustGiftPoints :: " + ex.Message);
            }
        }

        /// <summary>
        /// Reason Codes for Player Recovery
        /// </summary>
        private void LoadReasonCodeOfRecover()
        {
            try
            {
                ReasonCodePlayerRecover = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.ManualPlayerRecovery);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{Reflection.MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        /// <summary>
        /// Reason Codes for Player Archival
        /// </summary>
        private void LoadReasonCodeOfArchive()
        {
            try
            {
                ReasonCodePlayerArchive = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.ManualPlayerArchive);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{Reflection.MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        /// <summary>
        /// Loads the reason code view reassign list.
        /// </summary>
        private void LoadReasonCodeViewReassignList()
        {
            try
            {
                ReasonCodeViewReassignList = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.OverflowEarningsReassign);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonCodeAdjustTierPointList :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the reason code event block list.
        /// </summary>
        private void LoadReasonCodeEventBlockList()
        {
            try
            {
                ReasonCodeEventBlockList = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.EventBlock);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App LoadReasonCodeEventBlockList :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the reason code event block list.
        /// </summary>
        private void LoadReasonCodeEventBlockStatusList()
        {
            try
            {
                ReasonCodeEventBlockStatusList = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.EBMUpdateStatus);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App LoadReasonCodeEventBlockList :: " + ex.Message);
            }
        }
        /// <summary>
        /// Loads the reason code adjust theo earnings list.
        /// </summary>
        private void LoadReasonCodeAdjustTheoEarningsList()
        {
            try
            {
                ReasonCodeEventBlockList = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.LoyaltyLiteTheoEarning);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App LoadReasonCodeAdjustTheoEarningsList :: " + ex.Message);
            }
        }
        /// <summary>
        /// Loads the reason code view reinstate list.
        /// </summary>

        private void LoadReasonCodeAdjustPromoDollars()
        {
            try
            {
                ReasonCodeAdjustPromoDollars = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.AdjustPromoDollars);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App LoadReasonCodeEventBlockList :: " + ex.Message);
            }
        }

        private void LoadReasonCodeIssueComp()
        {
            try
            {
                ReasonCodeIssueComp = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.IssueComp);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App LoadReasonCodeIssueComp :: " + ex.Message);
            }
        }

        private void LoadReasonCodeAddPlayerExclusion()
        {
            try
            {
                ReasonAddPlayerExclusion = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.AddConfigExclusion);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App LoadReasonCodeAddPlayerExclusion :: " + ex.Message);
            }
        }

        private void LoadReasonCodeRemovePlayerExclusion()
        {
            try
            {
                ReasonRemovePlayerExclusion = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.RemoveConfigExclusion);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App LoadReasonCodeAddPlayerExclusion :: " + ex.Message);
            }
        }

        private void LoadReasonCodeAdjustBucketBalance()
        {
            try
            {
                ReasonCodeAdjustBucketBalance = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.AdjustBucketBalance);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App LoadReasonCodeAddPlayerExclusion :: " + ex.Message);
            }
        }
        private void LoadReasonCodePinUpdate()
        {
            try
            {
                ReasonCodePinUpdate = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.PinUpdate);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App LoadReasonCodePinUpdate :: " + ex.Message);
            }
        }


        private void LoadReasonCodeViewReinstateList()
        {
            try
            {
                ReasonCodeViewReinstateList = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.OverflowEarningsReinstate);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonCodeAdjustTierPointList :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the bucket name definition.
        /// </summary>
        private void loadBucketNameDef()
        {
            try
            {
                var bucketNames = clientManager.getBucketDisplayNameDef();
                var bucketViews = clientManager.GetAllBucketViews();
                DisplayTierPoint = bucketNames.Where(x => x.BucketTypeID == Convert.ToInt64(CoreCommonEnums.BucketType.TierPoints)).FirstOrDefault();
                DisplayComp = bucketNames.Where(x => x.BucketTypeID == Convert.ToInt64(CoreCommonEnums.BucketType.CompDollars)).FirstOrDefault();
                DisplayGiftPoints = bucketNames.Where(x => x.BucketTypeID == Convert.ToInt64(CoreCommonEnums.BucketType.InventoryCash)).FirstOrDefault();
                DisplayCashbackPoints = bucketNames.Where(x => x.BucketTypeID == Convert.ToInt64(CoreCommonEnums.BucketType.Points)).FirstOrDefault();
                PromoBucketDisplayNameObj = bucketNames.Where(x => x.BucketTypeID == Convert.ToInt64(CoreCommonEnums.BucketType.Promo)).FirstOrDefault();
                TierDisplayName = clientManager.getTierDisplayName();

                PromoBucketViewInfo = bucketViews.Where(x => x.XmlName.ToUpper().Equals(CoreCommonEnums.BucketType.Promo.ToString().ToUpper(), StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
                TierPointBucketViewInfo = bucketViews.Where(x => x.XmlName.Replace(" ", string.Empty).ToUpper().Equals(CoreCommonEnums.BucketType.TierPoints.ToString().ToUpper(), StringComparison.OrdinalIgnoreCase)).FirstOrDefault();

                if (DisplayTierPoint == null)
                    DisplayTierPoint = new BucketDisplayName { BucketName = "Tier Points", BucketTypeID = 1 };
                if (DisplayComp == null)
                    DisplayComp = new BucketDisplayName { BucketName = "Comp", BucketTypeID = 3 };
                if (DisplayCashbackPoints == null)
                    DisplayCashbackPoints = new BucketDisplayName { BucketName = "Cashback Points", BucketTypeID = 2 };

                if (PromoBucketViewInfo == null)
                {
                    PromoBucketViewInfo = SetDefault(PromoBucketViewInfo, "Universal Promo", 2);
                }
                if (TierPointBucketViewInfo == null)
                {
                    TierPointBucketViewInfo = SetDefault(TierPointBucketViewInfo, "Tier Points", 1);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadBucketNameDef :: " + ex.Message);
            }
        }

        private BucketViewInfo SetDefault(BucketViewInfo bucketViewInfo, string displayName, int id)
        {
            if (bucketViewInfo == null)
            {
                bucketViewInfo = new BucketViewInfo { DisplayName = displayName, BucketTypeId = id };
            }
            return bucketViewInfo;
        }

        /// <summary>
        /// Loads the states.
        /// </summary>
        private void loadStates()
        {
            try
            {
                StateDetailsList = clientManager.getStates(null);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadStates :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the reason code.
        /// </summary>
        private void loadReasonCode()
        {
            try
            {
                ReasonCodeInfoList = clientManager.getReasonCodes();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonCode :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the reason code for void discretionary comp.
        /// </summary>
        private void loadReasonCodeForVoidBucketBalance()
        {
            try
            {
                ReasonCodeForVoidBucketBalance = clientManager.GetVoidCompReasonCodes((int)ClientManager.OverRideType.VoidBucketBalance);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonCodeForVoidDComp :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the reason assign offers.
        /// </summary>
        private void loadReasonAssignOffers()
        {
            try
            {
                ReasonCodeAssignOffersList = clientManager.GetAssignOffersReasonCode();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonAdjust :: " + ex.Message);
            }
        }
        /// <summary>
        /// Loads the override types.
        /// </summary>
        private void loadOverrideTypes()
        {
            try
            {
                OverrideTypeInfoList = clientManager.getOverrideTypes();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in App loadOverrideTypes :: " + ex.Message);
            }
        }
        /// <summary>
        /// Loads the link types.
        /// </summary>
        private void loadLinkTypes()
        {
            try
            {
                LinkTypeList = clientManager.GetLinkTypes();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadLinkTypes :: " + ex.Message);
            }
        }
        /// <summary>
        /// Loads the side car messages.
        /// </summary>
        private void loadSideCarMessages()
        {
            try
            {
                AppMessagesList = clientManager.getMessages();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadSideCarMessages :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the reason code view pending earning list.
        /// </summary>
        private void LoadReasonCodeViewPendingEarningList()
        {
            try
            {
                ReasonCodeViewPendingEarningList = clientManager.getOverrideReasonCodes((int)ClientManager.OverRideType.EditPendingEarningStatus);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App loadReasonCodeAdjustTierPointList :: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the complete.
        /// </summary>
        /// <param name="result">The result.</param>
        private void LoadComplete(IAsyncResult result)
        {
            try
            {
                CompletedCount++;
                if (CompletedCount >= 17)
                    AsyncHandler.Set();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App LoadComplete :: " + ex.Message);
            }
        }
        /// <summary>
        /// Handles the Startup event of the Application control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="StartupEventArgs"/> instance containing the event data.</param>
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "Loyalty Lite 2.0 Application Starting up");
                LoadData();
                ClientManager.logEvent(LogLevel.INFO, "Loyalty Lite 2.0 Application Startup Complete.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  App Application_Startup :: " + ex.Message);
            }
        }

        private void Application_Exit(object sender, ExitEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "Loyalty Lite 2.0 Application Exiting Started");

                if (!string.IsNullOrEmpty(ClientManager.LogedInUser))
                {
                    clientManager.USP_UC_L_OverrideLog_LoginResult(ClientManager.LogedInUser, LOYALTYLITE, SUCCESSFUL, ClientManager.PropertyID, ClientManager.IpAddress, true);
                }
                ClientManager.logEvent(LogLevel.INFO, "Loyalty Lite 2.0 Application Exiting Complete.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  App Application_Exit :: {ex} ");
            }
        }
        /// <summary>
        /// Gets or sets the field value.
        /// </summary>
        /// <value>
        /// The field value.
        /// </value>
        public static string FieldValue
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the players host collection.
        /// </summary>
        /// <value>
        /// The players host collection.
        /// </value>
        public static List<PlayerHost> PlayersHostCollection { get; set; }

        /// <summary>
        /// Gets or sets the hotel stay collection.
        /// </summary>
        /// <value>
        /// The hotel stay collection.
        /// </value>
        public static List<HotelStay> HotelStayCollection { get; set; }
        /// <summary>
        /// Gets or sets the players host user location collection.
        /// </summary>
        /// <value>
        /// The players host user location collection.
        /// </value>
        public static List<PlayerHost> PlayersHostUserLocationCollection { get; set; }
        public static List<Ati.Buckets.Models.BO.BalanceExpiration> PlayerBalanceExpirationCollection { get; set; }

        /// <summary>
        /// Gets or sets the players primary host collection.
        /// </summary>
        /// <value>
        /// The players primary host collection.
        /// </value>
        public static List<PlayerHost> PlayersPrimaryHostCollection { get; set; }

        /// <summary>
        /// Gets or sets the host identifier.
        /// </summary>
        /// <value>
        /// The host identifier.
        /// </value>
        public static long HostId { get; set; }
        public static bool IsRestrictTransaction { get; set; }

        /// <summary>
        /// Gets or sets the pin status.
        /// </summary>
        /// <value>
        /// The pin status.
        /// </value>
        public static string PinStatus { get; set; }

        /// <summary>
        /// Gets or sets the pin entry mode.
        /// </summary>
        /// <value>
        /// The pin entry mode.
        /// </value>
        public static long PinEntryMode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [reset bad pin].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [reset bad pin]; otherwise, <c>false</c>.
        /// </value>
        public static bool ResetBadPin { get; set; }

        public static CompIssueInfo CompIssueInfo { get; set; }

        public static bool PerTransactionLimitExhausted { get; set; }
        public static bool PerUserLimitExhausted { get; set; }
        public static bool PerGuestLimitExhausted { get; set; }
        public static bool NegativeLimitExhausted { get; set; }
        /// <summary>
        /// Gets or sets a value for scaling decimal amount
        /// </summary>
        /// <value>
        /// The decimal scaling length.
        /// </value>
        public static int DecimalScalingLength { get; set; }

    }

    /// <summary>
    /// 
    /// </summary>
    public enum AppMode
    {
        /// <summary>
        /// The floating
        /// </summary>
        Floating,
        /// <summary>
        /// The docked
        /// </summary>
        Docked
    }

    /// <summary>
    /// 
    /// </summary>
    public enum OperationMode
    {
        /// <summary>
        /// The ati
        /// </summary>
        ATI,
        /// <summary>
        /// The acsc
        /// </summary>
        ACSC
    }

    /// <summary>
    /// 
    /// </summary>
    public enum ClickDocking
    {
        /// <summary>
        /// The on
        /// </summary>
        ON,
        /// <summary>
        /// The off
        /// </summary>
        OFF
    }
}
