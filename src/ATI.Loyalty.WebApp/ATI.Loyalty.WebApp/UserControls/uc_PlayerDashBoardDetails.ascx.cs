using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Dcomp;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.ExtendedBucketModels;
using BUSINESS.Manager;
using BUSINESS.Utility;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using Microsoft.Practices.EnterpriseLibrary.Common.Utility;
using static System.Reflection.MethodBase;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using BalaceExp = Ati.Buckets.Models.BO.BalanceExpiration;
using EBBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EProperty = Entity.Property;
using FrozenBucket = Ati.Buckets.Models.BO.Transactions.PlayerFrozenBucket;
using EncryptionUtil = ATI.Loyalty.WebApp.Business.EncryptionUtil;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using Ati.Buckets.Models.BO.Transactions;
using PlayerFrozenBucket = Entity.PlayerFrozenBucket;
using Ati.Buckets.Models.BO.BucketStore;
using ATI.Loyalty.Models.BO.Balance;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_PlayerDashBoardDetails : BaseUserControl
    {
        #region Fields

        PlayerManager objPlayerManager = new PlayerManager();
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;
        protected long playerID = 0, _lnPropId;
        bool _printStatus = false;
        bool _DapIconVisibility = false;
        bool _PropertyDapIconVisibility = false;
        int inSaveSucesses = 1;
        bool _isPlayerExcluded = false;
        IExclusionManager _exclusionManager;

        private List<PlayerInfo> lstPlayerPhoneInfo = null;
        private List<PlayerInfo> lstPlayerInfo = null;
        private List<BucketPromoBalanceDataStore> BucketBalancePromo = new List<BucketPromoBalanceDataStore>();
        List<Color> colors = new List<Color>();
        List<string> StringLabel = new List<string>();
        List<string> SelectedParameters = null;
        List<BucketViewInfo> validatedBucketViews = null;

        bool RetrieveCompBalanceLocally = StaticGlobalInfo.objConfigInfo.RetrieveCompBalanceLocally;
        ConfigDetailsManager _configDetailsManager = new ConfigDetailsManager();
        TierInfoManager _tierInfoManager;
        readonly PlayerHostDetailDAL _hostDetailDal = new PlayerHostDetailDAL();
        string PieChartTitle = "Theo Win By Property";
        protected string str_UniversalPlayerID = String.Empty;
        CompManager _compManager = new CompManager();
        long propertyId;
        private const int NINE_DIGIT_PLAYERID = 9;
        private const string CONFIGURABLE_EXCLUSION_HEADER_KEY = "ConfigurableExclusionHeader";
        private const string PLAYER_GROUPS_HEADER_KEY = "PlayerGroups";
        private const string SINGLE_QUOTE = "'";
        private const string REPLACE_SINGLE_QUOTE = "\\'";
        private ExclusionManagementManager _manager;
        private const string RESET_PIN = "Reset Pin";
        private const string ADD_PIN = "Add Pin";

        protected string TierPointsDisplay { get; set; }

        protected string UniversalPromoDisplay { get; set; }

        protected int PromoBucketViewId { get; set; }

        protected string OasisCompBucketName { get; set; }

        protected string PrimaryPointBucketName { get; set; }

        #endregion

        #region Constants
        /// <summary>
        /// MobileAccount flag
        /// </summary>
        private const string MobileAccount = "MobileAccount";
        /// <summary>
        /// The player dashboard
        /// </summary>
        private const string PLAYER_DASHBOARD = "PlayerDashBoard";        
        /// <summary>
        /// The login page
        /// </summary>
        private const string LOGIN_PAGE = "Login.aspx";                
        /// <summary>
        /// The enroll command
        /// </summary>
        private const string ENROLL_COMMAND = "EnrollCommand";
        /// <summary>
        /// The print command
        /// </summary>
        private const string PRINT_COMMAND = "Print";
        /// <summary>
        /// The print card method
        /// </summary>
        private const string PRINT_CARD_METHOD = "printcard();";
        /// <summary>
        /// The login properties
        /// </summary>
        private const string LOGIN_PROPERTIES = "LoginProperties";
        /// <summary>
        /// The print card enroll script
        /// </summary>
        private const string PRINT_CARD_ENROLL_SCRIPT = "PrintCardAfterEnroll";
        /// <summary>
        /// The merge player
        /// </summary>
        private const string MERGE_PLAYER = "MergePlayer";
        /// <summary>
        /// The player name
        /// </summary>
        private const string PLAYER_NAME = "PlayerName";
        /// <summary>
        /// The player card printing
        /// </summary>
        private const string PLAYER_CARD_PRINTING = "PlayerCardPrinting";
        /// <summary>
        /// The rewards active configuration
        /// </summary>
        private const string REWARDS_ACTIVE_CONFIG = "FLEXACTIVE";
        /// <summary>
        /// The property name
        /// </summary>
        private const string PROPERTY_NAME = "PropertyName";
        /// <summary>
        /// The achievers
        /// </summary>
        private const string ACHIEVERS = "Achievers";
        /// <summary>
        /// The contact information
        /// </summary>
        private const string CONTACT_INFO = "Contact Info";       
        /// <summary>
        /// The property identifier
        /// </summary>
        private const string PROPERTY_ID = "Propertyid";
        /// <summary>
        /// The result
        /// </summary>
        private const string RESULT = "RESULT";
        /// <summary>
        /// The is player merged
        /// </summary>
        private const string IS_PLAYER_MERGED = "IsPlayerMerged";
        /// <summary>
        /// The reason desc
        /// </summary>
        private const string REASON_DESC = "ReasonDesc";
        /// <summary>
        /// The default property identifier
        /// </summary>
        private const string DEFAULT_PROPERTY_ID = "PropertyID";
        /// <summary>
        /// The trip property
        /// </summary>
        private const string TRIP_PROPERTY = "TripProperty";
        /// <summary>
        /// The tier point balance
        /// </summary>
        private const string TIER_POINT_BALANCE = "TierPointBalance";
        /// <summary>
        /// The tier point bucket type identifier
        /// </summary>
        private const string TIER_POINT_BUCKET_TYPE_ID = "TierPointBucketTypeId";
        /// <summary>
        /// The zero
        /// </summary>
        private const string ZERO = "0";
        private const int INT_ZERO = 0;
        private const int INT_HUNDRED = 100;
        private const string  Time_Zone = "TimeZone";
        /// <summary>
        /// The one
        /// </summary>
        private const string ONE = "1";
        /// <summary>
        /// The expired identifier
        /// </summary>
        private const string EXPIRED_ID = "ExpiredId";
        /// <summary>
        /// The temporary address flag
        /// </summary>
        private const string TEMP_ADDRESS_FLAG = "TempAddressFlag";
        /// <summary>
        /// The colon
        /// </summary>
        private const string COLON = ":";
        /// <summary>
        /// The bucket type identifier
        /// </summary>
        private const string BUCKET_TYPE_ID = "BucketTypeId";
        /// <summary>
        /// The zero comp
        /// </summary>
        private const string ZERO_COMP = "0.00";
        /// <summary>
        /// The open bracket
        /// </summary>
        private const string OPEN_BRACKET = "(";
        /// <summary>
        /// The close bracket
        /// </summary>
        private const string CLOSE_BRACKET = ")";
        /// <summary>
        /// The balance
        /// </summary>
        private const string BALANCE = "Balance";
        private const string Bucket_Balance = "BucketBalance";
        /// <summary>
        /// The zero dollar
        /// </summary>
        private const string ZERO_DOLLAR = "$0";
        /// <summary>
        /// The assigned properties
        /// </summary>
        private const string ASSIGNED_PROPERTIES = "AssignedProperties";
        /// <summary>
        /// The comps
        /// </summary>
        private const string COMPS = "Comps";
        /// <summary>
        /// The cashback points
        /// </summary>
        private const string CASHBACK_POINTS = "CashbackPoints";
        private const string BucketAwardsBalance = "BucketAwardsBalance";
        /// <summary>
        /// The default flag
        /// </summary>
        private const string DEFAULT_FLAG = "DefaultFlag = 1";
        /// <summary>
        /// The local initial
        /// </summary>
        private const string LOCAL_INITIAL = "L";
        /// <summary>
        /// The local
        /// </summary>
        private const string LOCAL = "Local";
        /// <summary>
        /// The region initial
        /// </summary>
        private const string REGION_INITIAL = "R";
        /// <summary>
        /// The region
        /// </summary>
        private const string REGION = "Region";
        /// <summary>
        /// The universe initial
        /// </summary>
        private const string UNIVERSE_INITIAL = "U";
        /// <summary>
        /// The universe
        /// </summary>
        private const string UNIVERSE = "Universe";
        /// <summary>
        /// The grid filter
        /// </summary>
        private const string GRID_FILTER = "Preview <> '' and TopPriority = 1";
        /// <summary>
        /// The row identifier
        /// </summary>
        private const string ROW_ID = "ID";
        /// <summary>
        /// The popup player identifier
        /// </summary>
        private const string POPUP_PLAYER_ID = "PopupPlayerID";
        /// <summary>
        /// The set timer
        /// </summary>
        private const string SET_TIMER = "SetTimer";
        /// <summary>
        /// The set timer script
        /// </summary>
        private const string SET_TIMER_SCRIPT = "SetTimer();";
        /// <summary>
        /// The call popup
        /// </summary>
        private const string CALL_POPUP = "CallPopUp";
        /// <summary>
        /// The call popup script
        /// </summary>
        private const string CALL_POPUP_SCRIPT = "CallPopUp('COMMENTINFO');";
        /// <summary>
        /// The is top comment
        /// </summary>
        private const string IS_TOP_COMMENT = "IsTopPriorityComments";
        /// <summary>
        /// The corporate reward identifier
        /// </summary>
        private const string CORPORATE_REWARD_ID = "CorporateRewardID";
        /// <summary>
        /// The corporate reward name
        /// </summary>
        private const string CORPORATE_REWARD_NAME = "CorporateRewardName";
        /// <summary>
        /// The page load
        /// </summary>
        private const string PAGE_LOAD = "Page_Load";
        /// <summary>
        /// The player dashboard details
        /// </summary>
        private const string PLAYER_DASHBOARD_DETAILS = "PlayerDashBoardDetails";
        /// <summary>
        /// The dap
        /// </summary>
        private const string DAP = "DAP";
        /// <summary>
        /// The stop parent
        /// </summary>
        private const string STOP_PARENT = "StopParent";
        /// <summary>
        /// The stop parent script
        /// </summary>
        private const string STOP_PARENT_SCRIPT = "StopParent();";
        /// <summary>
        /// The deceased
        /// </summary>
        private const string DECEASED = "Deceased";
        /// <summary>
        /// The issuecomp
        /// </summary>
        private const string ISSUECOMP = "IssueComp";


        private const string NotAllowedAccountStatus = "NotAllowedAccountStatus";

        private const string PLAYER_PIN_INFO = "PlayerPinInfo";
        private const string COMMENT_HEADER = "CommentHeader";
        private const string COMMENTS = "Comments";
        private const string HOSTS = "Hosts";
        private const string MERGE_ERROR_FLAG_MESSAGE_KEY = "MergeErrorFlagMessage";
        private const string TIER_SUMMARY = "Tier Summary";
        private const string TIER_SUMMARY_PAGE_NAME = "ViewTierInformation_Popup";
        private const string TIER_SUMMARY_POPUP_HEIGHT = "400px";
        private const string POPUP_HEIGHT = "300px";
        private const string TransactionArchiving = "Transaction Archiving";
        protected const int MAX_BUCKETVIEW_NAME = 67;
        protected const int MAX_BUCKETVIEW_NAME_LENGTH = 70;
        #endregion

        private List<BucketViewInfo> BucketViewCollection => GetBucketViewInfo();

        private List<EProperty> Properties => GetProperties();

        private static Dictionary<int, bool> dictBucketViewIsCompMapping = new Dictionary<int, bool>();


        private List<EBBucketInfo> _bucketInfoCollection
        {
            get => (ViewState["BucketInfo"] != null)
                    ? (List<EBBucketInfo>)ViewState["BucketInfo"]
                    : null;
            set => ViewState["BucketInfo"] = value;
        }

        private List<PlayerBucketBalanceInfo> _playerBucketBalanceInfo
        {
            get => (ViewState["playerBucketBalanceInfo"] != null)
                    ? (List<PlayerBucketBalanceInfo>)ViewState["playerBucketBalanceInfo"]
                    : null;
            set => ViewState["playerBucketBalanceInfo"] = value;
        }

        protected List<PopupBucketViewBalance> _bucketViewBalances
        {
            get => (ViewState["bucketViewBalances"] != null)
                    ? (List<PopupBucketViewBalance>)ViewState["bucketViewBalances"]
                    : null;
            set => ViewState["bucketViewBalances"] = value;
        }

        private List<int> _pinnedBucketViews
        {
            get
            {
                List<int> bucketViews = new List<int>();
                if (Request.Cookies["playerdashboard_bucket_balances"] != null
                    && Request.Cookies["playerdashboard_bucket_balances"].Value != null)
                {
                    var cookiesBuckets = Request.Cookies["playerdashboard_bucket_balances"].Value.Split(',').ToList();

                    if (cookiesBuckets != null)
                    {
                        cookiesBuckets.ForEach(cb =>
                        {
                            if (int.TryParse(cb, out int bvId))
                            {
                                bucketViews.Add(bvId);
                            }
                        });
                    }
                }
                return bucketViews;
            }
        }

        protected List<PopupBucketViewBalance> _pinnedBucketViewBalances = new List<PopupBucketViewBalance>();
        private List<PlayerGroupParticipationFlags> playerGroupFlags
        {
            get => (ViewState["playerGroupFlags"] != null)
                    ? (List<PlayerGroupParticipationFlags>)ViewState["playerGroupFlags"]
                    : new List<PlayerGroupParticipationFlags>();
            set => ViewState["playerGroupFlags"] = value;
        }

        private List<BucketBalanceExpiration> playerBucketExpirationInfo
        {
            get => (ViewState["playerBucketExpirationInfo"] != null)
                    ? (List<BucketBalanceExpiration>)ViewState["playerBucketExpirationInfo"]
                    : null;
            set => ViewState["playerBucketExpirationInfo"] = value;
        }

        protected List<PopupBucketViewBalance> _bucketAwardBalances
        {
            get => (ViewState["bucketAwardBalances"] != null)
                    ? (List<PopupBucketViewBalance>)ViewState["bucketAwardBalances"]
                    : new List<PopupBucketViewBalance>();
            set => ViewState["bucketAwardBalances"] = value;
        }

        protected List<PopupBucketViewBalance> _earnedTodayBucketBalances
        {
            get => (ViewState["earnedTodayBucketBalances"] != null)
                    ? (List<PopupBucketViewBalance>)ViewState["earnedTodayBucketBalances"]
                    : new List<PopupBucketViewBalance>();
            set => ViewState["earnedTodayBucketBalances"] = value;
        }

        protected List<PopupBucketBalanceInfo> _primaryPointsSubBuckets
        {
            get => (ViewState["primaryPointsSubBuckets"] != null)
                    ? (List<PopupBucketBalanceInfo>)ViewState["primaryPointsSubBuckets"]
                    : new List<PopupBucketBalanceInfo>();
            set => ViewState["primaryPointsSubBuckets"] = value;
        }

        protected List<PopupBucketBalanceInfo> _compOnOasisSubBuckets
        {
            get => (ViewState["compOnOasisSubBuckets"] != null)
                    ? (List<PopupBucketBalanceInfo>)ViewState["compOnOasisSubBuckets"]
                    : new List<PopupBucketBalanceInfo>();
            set => ViewState["compOnOasisSubBuckets"] = value;
        }


        #region Events

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            LoggingManager.WriteInfo("uc_PlayerDashBoardDetails user control started");
            Session[PLAYER_DASHBOARD] = null;
            if (!IsPostBack)
            {
                Session["UnlockPin"] = null;
            }
            hdnIsCommentEnabled.Value = "false";
            if (Session[GlobalConstants.USERSESSIONDATA] == null)
                Response.Redirect(LOGIN_PAGE);

            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
                objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
            }
            else
            {
                Response.Redirect(LOGIN_PAGE);
            }
            str_UniversalPlayerID = Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]);
            playerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
            propertyId = Convert.ToInt64(Session[Default_Prop]);

            if ((string)Session[ENROLL_COMMAND] == PRINT_COMMAND)
            {
                Session[ENROLL_COMMAND] = String.Empty;
                const string printscript = PRINT_CARD_METHOD;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), PRINT_CARD_ENROLL_SCRIPT, printscript, true);
            }

            LoggingManager.WriteInfo("uc_PlayerDashBoardDetails getPlayerInfo started");

            if (Session[PLAYER_INFO] != null)
            {
                lstPlayerInfo = (List<PlayerInfo>)Session[PLAYER_INFO];
            }
            else
            {
                lstPlayerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID.Trim(), Archived);
                Session[PLAYER_INFO] = lstPlayerInfo;
            }
            LoggingManager.WriteInfo("uc_PlayerDashBoardDetails getPlayerInfo end");

            // Trip History Graph currently not showing 
            if (objGroupPermission.DATADISPLAYVIEW || objGroupPermission.DATADISPLAYCUSTOMVIEW)
            {
                dvUserSelectedData.Visible = true;
                dvTripHistoryGraph.Visible = false;
                dvTripHistoryGraphHeader.Visible = false;
            }
            else
            {
                dvUserSelectedData.Visible = false;
                dvTripHistoryGraph.Visible = false;
                dvTripHistoryGraphHeader.Visible = false;
            }

            dvTripSummaryView.Visible = objGroupPermission.VIEWTRIPSUMMARY;

            lnkPlayerTripHistory.Visible = false;
            dvUserSelectedData.Visible = false;
            if (objGroupPermission.VIEWTRIPSTAB)
            {
                lnkPlayerTripHistory.Visible = true;
                dvUserSelectedData.Visible = true;
            }

            if (Session["username"] != null
                && Session[GlobalConstants.DEFAULTPROP] != null
                && Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]) != Convert.ToString(Session["LastLoggedPlayer"]))
            {
                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails InsertPlayerAccessLog started");
                PlayerAccessLogDAL.InsertPlayerAccessLog(Convert.ToString(Session["username"]),
                    Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]),
                    Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]));

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails InsertPlayerAccessLog end");
                Session["LastLoggedPlayer"] = Session[GlobalConstants.UniversalPlayerId_Str];
            }

            LoggingManager.WriteInfo("uc_PlayerDashBoardDetails ExclusionManager constructor start");
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);

            LoggingManager.WriteInfo("uc_PlayerDashBoardDetails ExclusionManager constructor end");

            if (!IsPostBack)
            {
                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails First time called");
                String connString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                lstPlayerPhoneInfo = null;
                _printStatus = false;
                try
                {
                    StringBuilder sbPropPlay = (StringBuilder)Session[LOGIN_PROPERTIES];
                    PropertyPlayManager ObjMgr = new PropertyPlayManager();

                    SessionInfo objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
                    Session[MERGE_PLAYER] = false;                   
                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerPin start");
                    GetPlayerPin();
                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerPin end");
                    if (lstPlayerInfo.Count > 0)
                    {
                        ViewState[PLAYER_NAME] = Convert.ToString(lstPlayerInfo[0].MIDDLENAME);
                        lblPlayerName.Text = lstPlayerInfo[0].MIDDLENAME;
                        ConfigurationBLL bll = new ConfigurationBLL();

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetAnyProperties start");
                        List<UC_X_Property> propList = bll.GetAnyProperties(PropertyID: lstPlayerInfo[0].EnrollmentPropertyId);

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetAnyProperties end");
                        if (!propList.IsNullOrEmpty<UC_X_Property>())
                        {
                            lblEnrolledAt.Text = propList.FirstOrDefault().PropertyName;
                        }

                        string uvPlayerId = lstPlayerInfo[0].IdentificationValue;
                        if (uvPlayerId.Trim().Length == NINE_DIGIT_PLAYERID)
                        {
                            uvPlayerId = objPlayerManager.ConvertFromNineDigitPlayerID(uvPlayerId.Trim());
                        }

                        lblPlayerId.Text = uvPlayerId;

                        if (objGroupPermission.VIEWPLAYERACCOUNTTYPE)
                            divAccountType.Visible = true;
                        else
                            divAccountType.Visible = false;
                        lblDoj.Text = lstPlayerInfo[0].JoinDate.ToShortDateString();
                        if (string.IsNullOrEmpty(lstPlayerInfo[0].EnrollmentName))
                        {
                            divAccountType.Visible = false;
                        }
                        else
                        {
                            divAccountType.Visible = true;
                            lblAccountType.Text = lstPlayerInfo[0].EnrollmentName;
                        }
                        lblOccupation.ToolTip = lstPlayerInfo[0].Occupation;
                        lblOccupation.Text = lblOccupation.Text + lstPlayerInfo[0].Occupation;
                        lblDOB.Text = lstPlayerInfo[0].DATEOFBIRTH == DateTime.MinValue ? string.Empty : lstPlayerInfo[0].DATEOFBIRTH.ToShortDateString();

                        btnCr.Visible = lstPlayerInfo[0].IsCredit;
                        btnLt.Visible = lstPlayerInfo[0].IsLimited;
                        btnFO.Visible = lstPlayerInfo[0].IsFrozenOasis;

                        hiPropertyId.Value = lstPlayerInfo[0].EnrollmentPropertyId.ToString();
                    }
                    //Bug 475954: UI Issue | Not getting information in player information screen when user switch from transactions to player information screen.
                    //Its intermittent issue to catch this issue using this else condition
                    else
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, $"lstPlayerInfo is null ,Universal PlayerId: { str_UniversalPlayerID.Trim()} ,Archived: {Archived}");
                    }

                    btnIssueComp.Enabled = true;
                    btnIssueComp.Visible = true;
                    btnIssueCompInactive.Visible = false;
                    btnMerge1.Visible = false;
                    btnMA.Visible = false;
                    btnMr.Visible = false;
                    btnAR.Visible = false;
                    btnNA.Visible = false;
                    btnTA.Visible = false;  
                    btnResetPin.Visible = false;
                    btnAddPin.Visible = false;
                    btnEditContactInfo.Visible = false;

                    var menuDetailsInfos = (List<MenuDetailsInfo>)Session["MenuDetails"];

                    #region # ADD_PIN && RESET_PIN

                    if (Session[PLAYER_PIN_INFO] != null)
                    {
                        PlayerPin.PlayerPin objPin = (PlayerPin.PlayerPin)Session[PLAYER_PIN_INFO];
                        if (!String.IsNullOrWhiteSpace(objPin?.Pin))
                        {
                            if (menuDetailsInfos.Any(m => m.DisplayName.Equals(RESET_PIN, StringComparison.InvariantCultureIgnoreCase) && m.HasAccess.Equals("Y")))
                            {
                                btnResetPin.Visible = true;
                            }
                        }
                        else
                        {
                            if (menuDetailsInfos.Any(m => m.DisplayName.Equals(ADD_PIN, StringComparison.InvariantCultureIgnoreCase) && m.HasAccess.Equals("Y")))
                            {
                                btnAddPin.Visible = true;
                            }
                        }
                    }

                    #endregion

                    #region # EDIT CCONTACT INFO

                    if (menuDetailsInfos.Any(m => m.DisplayName.Equals("Edit Patron Data") && m.HasAccess.Equals(GlobalConstants.Yes)))
                    {
                        btnEditContactInfo.Visible = true;
                    }

                    #endregion
                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails REWARDS_ACTIVE_CONFIG get start");

                    ConfigInfo ObjConfigInfo = ConfigDetailsDAL.Get(REWARDS_ACTIVE_CONFIG);

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails REWARDS_ACTIVE_CONFIG get  end");
                    if (ObjConfigInfo.REWARDSACTIVE != GlobalConstants.Yes || !objGroupPermission.VIEWPATRONACHIEVER)
                    {
                        ListItem one = ddlPlayerInfo.Items.FindByText(ACHIEVERS);
                        if (one != null) ddlPlayerInfo.Items.Remove(one);
                    }
                    if (!objGroupPermission.VIEWCONTACTINFO)
                    {
                        ListItem one = ddlPlayerInfo.Items.FindByText(CONTACT_INFO);
                        if (one != null) ddlPlayerInfo.Items.Remove(one);
                    }
                    if (!objGroupPermission.VIEWACHIEVER)
                    {
                        ListItem one = ddlPlayerInfo.Items.FindByText(ACHIEVERS);
                        if (one != null) ddlPlayerInfo.Items.Remove(one);
                    }

                    pnlMembersince.Visible = objGroupPermission.DISPLAYMEMBERSINCEDATE;
                    ddlProperty.Enabled = objGroupPermission.VIEWALLTRIPHISTORYGRAPH;

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails ValidatePropertyConfig  start");
                    if (!ObjMgr.ValidatePropertyConfig(sbPropPlay.ToString(), playerID, objGroupPermission.ISSUECOMP.ToString()))
                    {
                        btnIssueComp.Visible = false;
                        btnIssueCompInactive.Visible = true;
                    }

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails ValidatePropertyConfig  end");

                    long _intplayerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);

                    string eplayerID = string.Empty;
                    eplayerID = Session[GlobalConstants.UniversalPlayerId_Str].ToString();

                    _manager = new ExclusionManagementManager();

                    DateTime clientTime = DateTime.Now;
                    if (Session[ Time_Zone] != null)
                    {
                        TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById(Session[Time_Zone].ToString());
                        clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
                    }
                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPatronExclusionsPlanStatus  start");
                    List<PlayerExclusionFlagStatus> status = _manager.GetPatronExclusionsPlanStatus(_intplayerID, clientTime);

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPatronExclusionsPlanStatus  end");
                    if (status != null && status.Any())
                    {
                        var playerExclusion = status.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == false && x.IsConfigurableExclusion == false).FirstOrDefault();
                        var playerDapExclusion = status.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == true && x.IsConfigurableExclusion == false).FirstOrDefault();
                        var playerConfigurableExclusion = status.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == false && x.IsConfigurableExclusion == true && x.IsFlag == true).FirstOrDefault();
                        if (playerExclusion != null)
                        {
                            _DapIconVisibility = true;
                            _Dap = true;

                        }
                        if (playerConfigurableExclusion != null)
                        {
                            _isPlayerExcluded = true;
                        }

                        if (playerDapExclusion != null)
                        {
                            _PropertyDapIconVisibility = true;
                        }
                        if (_PropertyDapIconVisibility == true && !objGroupPermission.DAPOVERRIDE)
                        {
                            _PropertyDap = true;
                        }

                    }
                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PlayerDeceased  start");
                    _Deceased = objPlayerManager.PlayerDeceased(_intplayerID);
                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PlayerDeceased  end and IsTempPlayer start");
                    _TempPlayer = objPlayerManager.IsTempPlayer(_intplayerID);

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails IsTempPlayer end");

                    PlayerDAL ObjPlayerInfo = new PlayerDAL();
                    List<PlayerInfo> lstPlayerTierInfo = new List<PlayerInfo>();

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails getPlayerTierInfo start");
                    lstPlayerTierInfo = PlayerDAL.getPlayerTierInfo(str_UniversalPlayerID.Trim());

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails getPlayerTierInfo end");
                    if (lstPlayerInfo.Count > 0)
                    {
                        if (lstPlayerInfo[0].IsPlayerMerged)
                            Merge = true;
                        else
                            Merge = false;
                    }
                    DataTable res = new DataTable();

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerArchivalStatus start");

                    res = GetPlayerArchivalStatus(_intplayerID);

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerArchivalStatus end");
                    bool archived = false;
                    bool doNotArchived = false;
                    Boolean.TryParse(res.Rows[0]["Archived"].ToString(), out archived);
                    Boolean.TryParse(res.Rows[0]["DoNotArchived"].ToString(), out doNotArchived);
                    btnNA.Visible = doNotArchived;
                    btnAR.Visible = archived;

                    if ((_Deceased) || (Merge) || (Archived))
                    {
                        lnkReissueCard.Visible = false;
                        lnkReprintCard.Visible = false;
                    }
                    else
                    {
                        lnkReissueCard.Visible = objGroupPermission.REISSUECARD;
                        lnkReprintCard.Visible = objGroupPermission.PRINTCARD;
                    }

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PopulateLineChart start");
                    PopulateLineChart();

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PopulateLineChart end");
                    Session[IS_PLAYER_MERGED] = Merge;
                    pnlBucketAwards.Visible = objGroupPermission.VIEWPROMOBALANCES;
                    pnlBucket.Visible = objGroupPermission.VIEWPROMOBALANCES;

                    PlayerDAL playerDal = new PlayerDAL();
                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails getPlayerPhoneInfo start");
                    lstPlayerPhoneInfo = PlayerDAL.getPlayerPhoneInfo(str_UniversalPlayerID);

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails getPlayerPhoneInfo end and GetDominantProperty start");

                    DataSet DsDominantProperty = PlayerDAL.GetDominantProperty(playerID);

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetDominantProperty end");
                    hdnDefaultPropId.Value = String.Empty;
                    hdnDefaultPropName.Value = String.Empty;

                    #region Dap

                    if (_Dap || _Deceased || _TempPlayer || Merge || Archived)
                    {
                        btnIssueComp.Visible = false;
                        btnIssueCompInactive.Visible = true;
                        btnPrintCardInactive.Visible = true;
                    }
                    if (!objGroupPermission.PRINTCARD)
                        BtnPrintCard.Visible = false;

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails few UI calls start");
                    transferPage(0);
                    HideRefreshGraphButton();
                    ClubInfo();

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails few UI calls end");
                    #endregion

                    #region Default Property

                    if (Session[GlobalConstants.DEFAULTPROP] != null)
                    {
                        PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPropertyByPropIDs start");
                        DataSet DsDefaultProperty = _propertyDetailManager.GetPropertyByPropID(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]));

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPropertyByPropID end");
                        if (DsDefaultProperty.Tables.Count > 0)
                        {
                            hdnDefaultPropId.Value = Convert.ToString(DsDefaultProperty.Tables[0].Rows[0][DEFAULT_PROPERTY_ID]);
                            hdnDefaultPropName.Value = Convert.ToString(DsDefaultProperty.Tables[0].Rows[0][PROPERTY_NAME]);
                            if (DsDefaultProperty.Tables[0].Rows.Count > 0)
                            {
                                if (Convert.ToString(DsDefaultProperty.Tables[0].Rows[0][PROPERTY_NAME]).Length > 40)
                                    lblDefaultProperty.Text = Convert.ToString(DsDefaultProperty.Tables[0].Rows[0][PROPERTY_NAME]).Substring(0, 40);
                                else
                                    lblDefaultProperty.Text = Convert.ToString(DsDefaultProperty.Tables[0].Rows[0][PROPERTY_NAME]);
                            }
                        }

                    }

                    Session[TRIP_PROPERTY] = null;

                    #endregion

                    #region Display ID Flag

                    if (Session[EXPIRED_ID] != null)
                    {
                        btnExpiredIDflag.Visible = true;
                    }
                    else
                    {
                        btnExpiredIDflag.Visible = false;
                    }

                    #endregion

                    #region Display Temp Account Flag

                    if (_TempPlayer)
                    {
                        btnTempAccountFlag.Visible = true;
                    }
                    else
                    {
                        btnTempAccountFlag.Visible = false;
                    }

                    #endregion

                    #region Display SA Flag

                    if (Session[TEMP_ADDRESS_FLAG] != null)
                    {
                        if (Convert.ToBoolean(Session[TEMP_ADDRESS_FLAG]))
                            secondryAddressFlag.Visible = true;
                        else
                            secondryAddressFlag.Visible = false;
                    }
                    else
                    {
                        secondryAddressFlag.Visible = false;
                    }
                    #endregion


                    #region Discretionary Comp

                    UserSessionManager objUserSessionManager = new UserSessionManager();
                    LoggingManager.WriteError("uc_PlayerDashBoardDetails ADGroupUserPropertyAccess start");

                    DataSet dsProperty = objUserSessionManager.ADGroupUserPropertyAccess(Convert.ToString(Session["ADGroupList"]));

                    LoggingManager.WriteError("uc_PlayerDashBoardDetails ADGroupUserPropertyAccess end");
                    DataView dv = dsProperty.Tables[0].DefaultView;
                    dv.RowFilter = DEFAULT_FLAG;
                    string strDecMethod = String.Empty;
                    int DescComp = 0;

                    if (dv.Table.Rows.Count > 0)
                    {
                        if (dv.Table.Rows[0][2] != DBNull.Value)
                            strDecMethod = Convert.ToString(dv.Table.Rows[0][2]);

                        if (dv.Table.Rows[0][3] != DBNull.Value)
                            DescComp = Convert.ToInt32(dv.Table.Rows[0][3]);

                        if (strDecMethod == LOCAL_INITIAL)
                            strDecMethod = LOCAL;
                        else if (strDecMethod == REGION_INITIAL)
                            strDecMethod = REGION;
                        else if (strDecMethod == UNIVERSE_INITIAL)
                            strDecMethod = UNIVERSE;
                    }

                    if (DescComp == 0)
                        objGroupPermission.FNISSUEDISCRETIONARYCOMP = false;
                    if (objGroupPermission.ISSUECOMP || objGroupPermission.FNISSUEDISCRETIONARYCOMP)
                    {
                        btnIssueComp.Visible = true;
                        btnIssueCompInactive.Visible = false;
                    }
                    else
                    {
                        btnIssueComp.Visible = false;
                        btnIssueCompInactive.Visible = true;
                    }

                    #endregion

                    #region Inactive Patron Account

                    if (_Deceased || _TempPlayer || Merge || Archived)
                    {
                        btnIssueComp.Visible = false;
                        btnIssueCompInactive.Visible = true;
                    }

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails more UI start");
                    transferPage(0);
                    HideRefreshGraphButton();

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails more UI end");

                    #endregion

                    #region View comments

                    if (objGroupPermission.VIEWCOMMENTS)
                    {
                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerRestriction start");
                        PlayerRestriction playerCommentRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerID, Restrictions.PlayerComment, DateTime.Now, objGroupPermission.DAPOVERRIDE);

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerRestriction end");
                        CommentDAL dal = new CommentDAL();

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetActive start");
                        DataSet comments = dal.GetActive(Convert.ToInt64(Session[GlobalConstants.PLAYERID]), objSessionInfo.ADGroups, objSessionInfo.LoginName);

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetActive end");
                        if (comments != null && comments.Tables.Count > 0 && comments.Tables[0].Rows.Count > 0)
                        {
                            btnCmntCount.Visible = true;
                            btnCmntCount.Text = comments.Tables[0].Rows.Count.ToString();
                            DataView dvComment = new DataView();
                            dvComment.Table = comments.Tables[0];
                            dvComment.RowFilter = GRID_FILTER;
                            DataTable dt = dvComment.ToTable();

                            ADGroupDepartmentDAL departmentDal = new ADGroupDepartmentDAL();
                            LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetADGroupDepartmentXref start");
                            var departments = departmentDal.GetADGroupDepartmentXref(null, objSessionInfo.ADGroups);

                            LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetADGroupDepartmentXref end");
                            if (departments == null || departments.Tables.Count == 0 || departments.Tables[0].Rows.Count == 0)
                            {
                                foreach (DataRow row in dt.Rows)
                                {
                                    AuditLog(Convert.ToInt64(row[ROW_ID]), 3);
                                }
                            }
                            else if (dt.Rows.Count > 0 && (playerCommentRestricted == null || (playerCommentRestricted != null && !playerCommentRestricted.IsRestricted)))
                            {

                                if (Session[POPUP_PLAYER_ID] == null || (Convert.ToInt64(Session[POPUP_PLAYER_ID]) != Convert.ToInt64(Session[GlobalConstants.PLAYERID])))
                                {
                                    //ScriptManager.RegisterStartupScript(Page, this.GetType(), SET_TIMER, SET_TIMER_SCRIPT, true);
                                    //ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, CALL_POPUP_SCRIPT, true);
                                    Session[IS_TOP_COMMENT] = true;
                                    Session[POPUP_PLAYER_ID] = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
                                    hdnIsCommentEnabled.Value = "true";
                                    //CallCommentPopup(Convert.ToInt64(Session[PLAYER_ID]));
                                }
                            }
                        }
                        Session[POPUP_PLAYER_ID] = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
                    }

                    #endregion

                    #region Associated Hosts

                    if (playerID != 0)
                    {
                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerHostByPlayerID start");
                        var ds = _hostDetailDal.GetPlayerHostByPlayerID(playerID);

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerHostByPlayerID end");
                        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        {
                            btnAssociatedHosts.Visible = true;
                        }
                        else
                        {
                            btnAssociatedHosts.Visible = false;
                        }
                    }
                    else
                    {
                        btnAssociatedHosts.Visible = false;
                    }

                    #endregion

                    #region Hotel check-in

                    _lnPropId = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);

                    if (playerID != 0 && _lnPropId != 0)
                    {
                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails IsPlayerCheckedInHotel start");
                        var isCheckedIn = objPlayerManager.IsPlayerCheckedInHotel(playerID, Convert.ToString(Session["ADGroupList"]));

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails IsPlayerCheckedInHotel end");
                        if (isCheckedIn)
                            btnHt.Visible = true;
                        else
                            btnHt.Visible = false;
                    }

                    #endregion                    

                    #region In House

                    if (playerID != 0 && _lnPropId != 0)
                    {
                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails IsPlayerInHouse start");
                        var isInHouse = objPlayerManager.IsPlayerInHouse(playerID, _lnPropId);

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails IsPlayerInHouse end");
                        if (isInHouse)
                            btnIh.Visible = true;
                        else
                            btnIh.Visible = false;
                    }

                    #endregion                    

                    #region Hotel Reservation

                    btnHt.Enabled = objGroupPermission.VIEWHOTELRESERVATION;

                    if (playerID != 0)
                    {
                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PlayerBadProfileDetails start");
                        var ds = objPlayerManager.PlayerBadProfileDetails(playerID);

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PlayerBadProfileDetails end");
                        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        {
                            btnBd.Visible = true;
                        }
                        else
                        {
                            btnBd.Visible = false;
                        }
                    }
                    else
                    {
                        btnBd.Visible = false;
                    }

                    #endregion

                    #region Player Deceased

                    if (playerID != 0)
                    {
                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PlayerDeceased start");
                        var isDeceased = objPlayerManager.PlayerDeceased(playerID);

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PlayerDeceased end");
                        if (isDeceased)
                            btnDe.Visible = true;
                        else
                            btnDe.Visible = false;
                    }
                    else
                    {
                        btnDe.Visible = false;
                    }

                    #endregion

                    #region Do not contact

                    if (playerID != 0)
                    {
                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PlayerDonotContact start");
                        var isDonotContact = objPlayerManager.PlayerDonotContact(playerID);

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PlayerDonotContact end");
                        if (isDonotContact)
                            btnNc.Visible = true;
                        else
                            btnNc.Visible = false;
                    }
                    else
                    {
                        btnNc.Visible = false;
                    }

                    #endregion

                    #region Player Interests

                    if (playerID != 0)
                    {
                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails getInterests start");
                        DataSet dsPlayerInterets = getInterests(playerID);

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails getInterests end");
                        if (dsPlayerInterets != null && dsPlayerInterets.Tables.Count > 0 && dsPlayerInterets.Tables[0].Rows.Count > 0)
                        {
                            btnInt.Visible = true;
                        }
                    }

                    #endregion

                    #region Transportation Group

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails HasScheduledTours start");
                    btnTr.Visible = (playerID > 0) && objPlayerManager.HasScheduledTours(playerID);

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails HasScheduledTours end");
                    #endregion

                    #region Player Groups
                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerFlagParticipantTypeDetails start");
                    DateTime todaysDate = DateTime.Now;
                    DateTime.TryParseExact(todaysDate.ToString(GlobalConstants.MM_DD_YYYY_DateFormat), GlobalConstants.MM_DD_YYYY_DateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out todaysDate);
                    playerGroupFlags = objPlayerManager.GetPlayerGroupParticipationFlags(playerID, todaysDate, true);
                    TimeZoneInfo timeZone = null;
                    if (base.Session[Time_Zone] != null)
                    {
                        timeZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session[Time_Zone].ToString());
                    }
                    playerBucketExpirationInfo = objPlayerManager.GetPlayerBucketExpirationDetails(playerID, timeZone);

                    if (playerBucketExpirationInfo.Count > 0)
                    {
                        btnBE.Visible = true;
                    }
                    else
                    {
                        btnBE.Visible = false;
                    }

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerFlagParticipantTypeDetails end");

                    btnGp.Visible = playerGroupFlags.Any(x=> x.IsEarner.HasValue && !x.IsEarner.Value && x.IsRedeemer.HasValue && !x.IsRedeemer.Value);
                    btnGr.Visible = playerGroupFlags.Any(x => x.IsRedeemer.HasValue && x.IsRedeemer.Value);
                    btnGe.Visible = playerGroupFlags.Any(x => x.IsEarner.HasValue && x.IsEarner.Value);

                    #endregion

                    #region Universal Promo Bucket Frozen Status

                    if (playerID != 0)
                    {
                        List<FrozenBucket> frozenBuckets = new List<FrozenBucket>();
                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerFrozenBuckets start");
                        frozenBuckets = BucketApiHandler.ApiAccess.GetPlayerFrozenBuckets(playerID).ToList();

                        LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerFrozenBuckets end");
                        if (frozenBuckets.Any())
                        {
                            btnBucketFrz.Visible = true;
                            Session["FrozenBuckets"] = frozenBuckets;
                        }
                        else
                        {
                            btnBucketFrz.Visible = false;
                        }
                        var frozenGroups = new List<GroupFrozenBucket>();
                        frozenGroups = BucketApiHandler.ApiAccess.GetPlayerFrozenGroups(playerID).ToList();
                        if (frozenGroups.Any())
                        {
                            btnGF.Visible = true;
                            Session["FrozenGroups"] = frozenGroups;
                        }
                        else
                        {
                            btnGF.Visible = false;
                        }
                    }
                    else
                    {
                        btnBucketFrz.Visible = btnGF.Visible = false;
                    }

                    #endregion                                        

                    #region PlayerWallet_Flag

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayer_WalletAccountInfo start");
                    btnWT.Visible = objPlayerManager.GetPlayer_WalletAccountInfo(playerID);
                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayer_WalletAccountInfo end");
                    #endregion
                }

                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(PAGE_LOAD, PLAYER_DASHBOARD_DETAILS, ex.Message);
                }

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerImage start");
                GetPlayerImage();
                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerImage end");
                checkAllParameter();
                BindDateRange();

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails BindProperty start");
                BindProperty(playerID);

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails BindProperty end");
                if (Archived)
                {
                    lnkReprintCard.OnClientClick = "javascript:launchcard(Tier, 'Alert');)";
                }

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails BindPlayer start");

                BindPlayer(playerID);

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails BindPlayer end");
                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PopulateBalances start");
                PopulateBalances();

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PopulateBalances end");

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails SetProperty start");
                SetProperty();
                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails SetProperty end and BindPieChartTitle start");
                BindPieChartTitle();
                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails BindPieChartTitle end and GetExpiration start");
                GetExpiration();
                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetExpiration end and EnableDisablePinLockControl start");
                EnableDisablePinLockControl();

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails EnableDisablePinLockControl end");
                if (string.IsNullOrEmpty(Convert.ToString(Session["IdVerified"])))
                {
                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails ShowPlayerVerificationPopUp start");
                    ShowPlayerVerificationPopUp();

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails ShowPlayerVerificationPopUp end");
                }
                Session[GlobalConstants.ISSUE_COMP_DCOMP] = null;
            }
            if (Session[GlobalConstants.ISSUE_COMP_DCOMP] != null)
            {
                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails ISSUE_COMP_DCOMP start");
                BindPlayer(playerID);
                PopulateBalances();
                SetProperty();
                BindPieChartTitle();
                GetExpiration();
                EnableDisablePinLockControl();
                Session[GlobalConstants.ISSUE_COMP_DCOMP] = null;

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails ISSUE_COMP_DCOMP end");
            }
            hdnPlayerID.Value = playerID.ToString();

            LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerRestriction start");
            PlayerRestriction playerCardPrintRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerID, Restrictions.PrintCards, DateTime.Now, objGroupPermission.DAPOVERRIDE);

            LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerRestriction end");
            hdnDAPPlayer.Value = playerCardPrintRestricted != null && playerCardPrintRestricted.IsRestricted ? "true" : "false";
            hdnExclusionMessage.Value = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerCardPrintRestricted.ExclusionPlan != null ? playerCardPrintRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), STOP_PARENT, STOP_PARENT_SCRIPT, true);

            if (!Page.IsPostBack)
            {
                if (!objGroupPermission.DATADISPLAYVIEW
                    && !objGroupPermission.DATADISPLAYCUSTOMVIEW)
                {
                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails getGraph start");
                    getGraph();

                    LoggingManager.WriteInfo("uc_PlayerDashBoardDetails getGraph end");
                }
            }

            #region PlayePBTCash_Flag
            if (playerID > 0)
            {
                btnPC.Visible = objPlayerManager.GetPlayer_PBTCashAccountInfo(playerID);
            }
            #endregion                     
        }

        protected DataTable GetPlayerArchivalStatus(long playerId)
        {
            PlayerArchivalStatusDAL objPlayerArchivalStatus = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
            DataTable dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(playerId);
            return dtPlayerArchivalStatus;
        }

        protected void Page_Unload(object sender, EventArgs e)
        {
            Session["PROPERTYDAP"] = null;
            Session["IsTempPlayer"] = null;
        }
        protected void btnGp_Click(object sender, EventArgs e)
        {
            repeaterPlayerGroups.DataSource = playerGroupFlags.Where(x => x.IsEarner.HasValue && !x.IsEarner.Value && x.IsRedeemer.HasValue && !x.IsRedeemer.Value).ToList();
            repeaterPlayerGroups.DataBind();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "showPlayerGroupsModelPopup", "showPlayerGroupsModelPopup('" + Localize("PlayerGroups") + "');", true);
            UpdatePanePlayerGroups.Update();
        }
        protected void btnGr_Click(object sender, EventArgs e)
        {
            repeaterPlayerGroups.DataSource = playerGroupFlags.Where(x => x.IsRedeemer.HasValue && x.IsRedeemer.Value).ToList();
            repeaterPlayerGroups.DataBind();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "showPlayerGroupsModelPopup", "showPlayerGroupsModelPopup('" + Localize("PlayerGroups") + "');", true);
            UpdatePanePlayerGroups.Update();
        }
        protected void btnGe_Click(object sender, EventArgs e)
        {
            repeaterPlayerGroups.DataSource = playerGroupFlags.Where(x => x.IsEarner.HasValue && x.IsEarner.Value).ToList();
            repeaterPlayerGroups.DataBind();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "showPlayerGroupsModelPopup", "showPlayerGroupsModelPopup('"+Localize("PlayerGroups")+"');", true);
            UpdatePanePlayerGroups.Update();
        }
        protected void btnShowBucketExpiration_Click(object sender, EventArgs e)
        {
            try
            {
                BucketInfo bucketInfoDetail = null;
                foreach (var bucketBalExpiration in playerBucketExpirationInfo)
                {
                    var bucketInfo = BucketViewCollection.Where(x => x.DisplayName.Equals(bucketBalExpiration.BucketViewDisplayName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                    var primaryBucketId = bucketInfo.BucketInfo.FirstOrDefault(x => x.IsPrimaryBucket).Id;
                    bucketInfoDetail = _bucketInfoCollection.FirstOrDefault(b => b.ID == primaryBucketId);

                    bucketBalExpiration.ExpiredAmount = FormatUtility.GetFormattedAmount(
                    bucketInfoDetail.CurrencySymbol ?? string.Empty,
                    Convert.ToDecimal(
                        !string.IsNullOrEmpty(bucketInfoDetail.CurrencySymbol)
                            ? bucketBalExpiration.ExpiredAmount.Replace(bucketInfoDetail.CurrencySymbol, string.Empty)
                            : bucketBalExpiration.ExpiredAmount),
                    bucketInfoDetail.DataPrecision);


                }
                repeaterBucketExpiration.DataSource = playerBucketExpirationInfo;
                repeaterBucketExpiration.DataBind();

                ScriptManager.RegisterStartupScript(this.Page, GetType(), "showBucketExpirationModelPopup",
                    "showBucketExpirationModelPopup('" + Localize("BucketExpirationDetails") + "');", true);

                UpdatePaneBucketExpiration.Update();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteInfo("An error occurred in btnShowBucketExpiration_Click: " + ex.Message);
            }
        }

        protected void btnGf_Click(object sender, EventArgs e)
        {
            string _GroupList = string.Empty;
            if (Session[AD_GROUP_LIST] != null)
            {
                _GroupList = Convert.ToString(Session[AD_GROUP_LIST]);
            }
            GroupPermissionManager groupPermissionManager = new GroupPermissionManager();
            GroupPermissionInfo groupPermissionInfo = groupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
            btnGFUnfreeze.Visible = groupPermissionInfo.UNFREEZEACCOUNT;
            BindGroupFrozenDataGrid();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "showPlayerGFModelPopup", "showPlayerGFModelPopup('frozen','FROZEN GROUP');", true);
            UpdateGFModalPopup.Update();
        }

        protected void IB_Click(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            string CommandName;
            CommandName = e.CommandName;
            long playerid = Convert.ToInt64(e.CommandArgument);
            MergeAccountEntryManager mae = new MergeAccountEntryManager();
            string univsalid = mae.GetPlayeUniversID_MergeInfo(playerid);

            switch (CommandName)
            {
                case "ShowDetails":
                    if (univsalid != String.Empty)
                    {
                        //wdwShowLinks.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                        string url = string.Format("self.parent.location='PlayerDashBoard.aspx?UPlayerId={0}&PlayerId={1}';", univsalid, playerid);
                        ScriptManager.RegisterClientScriptBlock(Page, this.GetType(), "Redirect", url, true);

                    }
                    break;
            }
        }

        protected void lbLinkedPlayer_OnClick(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowLinksModalPopup", "ShowLinksModalPopup();", true);
                updtePnlShowLinks.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lbLinkedPlayer_OnClick", "uc_PlayerDashBoardDetails", ex.Message);
            }
        }

        protected void lnkTheoWindow_Click(object sender, EventArgs e)
        {
            //string script = "launchWindow('" + hdnTheoId.Value + "', '" + PieChartTitle + "', '" + hdnTheoPlayerId.Value + "', '" + hdnTheoDvId.Value + "');";
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchTheoWindow", script, true); //launchWindow('dialog3','Theo Win By Property','25','dvTheowinChart')
        }

        protected void webTabPlayerDashBoard_SelectedIndexChanged(object sender, Infragistics.Web.UI.LayoutControls.TabSelectedIndexChangedEventArgs e)
        {
            transferPage(e.NewIndex);
        }

        protected void btnIssueComp_Click(object sender, EventArgs e)
        {
            try
            {
                PlayerRestriction compRestriction = IsExcluded(Restrictions.IssueComp, propertyId, playerID, objGroupPermission.DAPOVERRIDE);
                PlayerRestriction dcompRestriction = IsExcluded(Restrictions.IssueDiscretionaryComp, propertyId, playerID, objGroupPermission.DAPOVERRIDE);
                if (compRestriction.IsRestricted && dcompRestriction.IsRestricted)
                {
                    string message = (compRestriction.ExclusionPlan.ExclusionPlanName == dcompRestriction.ExclusionPlan.ExclusionPlanName)
                                     ? compRestriction.ExclusionPlan.ExclusionPlanName
                                     : string.Concat(compRestriction.ExclusionPlan.ExclusionPlanName,
                                                     " ", Globalize(GlobalResourceKeys.AND_KEY), " ",
                                                     dcompRestriction.ExclusionPlan.ExclusionPlanName);
                    message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, message).Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                    string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
                }
                else
                {
                    Session[PLAYER_FUNCTION] = null;
                    string popupHeaderTitle = "Issue Comp";
                    string pageName = "IssueComp";
                    string popupHeight = "480px";

                    StringBuilder jsScriptBuilder = new StringBuilder();
                    jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}')");

                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Validates and shows the player verification popup
        /// </summary>
        protected void ShowPlayerVerificationPopUp()
        {
            try
            {
                if (objPlayerManager.GetPlayerRecoveryIDVerifiedFlag(playerID))
                {
                    return;
                }

                var playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
                BindAddress(playerId);

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "SetTimer", "SetTimer();", true);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "ShowVerificationPopup", "ShowVerificationPopup();", true);

                Session["IdVerified"] = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Binds the address for the respective player id
        /// </summary>
        /// <param name="playerId">player id</param>
        protected void BindAddress(long playerId)
        {
            string decryptionKey = string.Empty, originalvalue = string.Empty;
            dynamic add = string.Empty;
            try
            {
                List<PlayerAddress> listPlayerAddress = UpdateContactInformationDAL.GetPlayerAddress(playerId);
                if (listPlayerAddress.Count > 0)
                {
                    add = listPlayerAddress.FirstOrDefault(x => Convert.ToBoolean(x.Preferred));
                    string strAddress2 = string.IsNullOrEmpty(add.Address2) ? string.Empty : (" " + add.Address2);
                    string strAddress3 = string.IsNullOrEmpty(add.Address3) ? string.Empty : (" " + add.Address3);
                    string strCity = string.IsNullOrEmpty(add.City) ? string.Empty : (" " + add.City);
                    string strState = string.IsNullOrEmpty(add.StateCode) ? string.Empty : (", " + add.StateCode);
                    string strZip = string.IsNullOrEmpty(add.ZipCode) ? string.Empty : (" " + add.ZipCode);
                    string strcountry = string.IsNullOrEmpty(add.CountryCode) ? string.Empty : (", " + add.CountryCode);
                    string country = string.Empty, state = string.Empty;
                    DataSet dsCountry = EnrollmentDAL.GetCountryName(add.CountryCode);
                    DataTable dtCountryName = dsCountry.Tables["Table"];
                    var countryName = from p in dtCountryName.AsEnumerable()
                                      select new
                                      {
                                          selectedCountry = p.Field<string>("CountryName")
                                      };
                    country = ", " + countryName.Select(x => x.selectedCountry).FirstOrDefault();
                    DataSet dsState = EnrollmentDAL.GetStateName(add.StateCode);
                    DataTable dtStateName = dsState.Tables["Table"];
                    var stateName = from p in dtStateName.AsEnumerable()
                                    select new
                                    {
                                        selectedState = p.Field<string>("StateCodeDesc")
                                    };
                    state = ", " + stateName.Select(x => x.selectedState).FirstOrDefault();
                    string completeaddress = add.Address1 + strAddress2 + strAddress3 + strCity + state + strZip +
                                             country;
                    txtAddress.Text = completeaddress;
                }
                else
                {
                    txtAddress.Text = "No address available";
                }
                var identifications = EnrollmentDAL.GetIdentification(playerId, null);
                long identificationTypeId = 0;
                if (!identifications.IsNullOrEmpty())
                {
                    var idTypeListdataSet = EnrollmentDAL.GetIdentificationTypeList(Convert.ToInt64(Session["DefaultProp"]));
                    foreach (var identi in identifications)
                    {
                        if (identi.Primary)
                        {
                            decryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                            originalvalue = EncryptionUtil.Decrypt(identi.IDNumber, decryptionKey);
                            identificationTypeId = identi.IdentificationTypeId;
                            break;
                        }
                    }
                    DataTable dtIdentification = idTypeListdataSet.Tables["Table"];
                    if (string.IsNullOrEmpty(originalvalue))
                    {
                        identificationTypeId = identifications.Select(x => x.IdentificationTypeId).FirstOrDefault();  //Rows[0].Field<long>("IdentificationTypeID");
                        var idNumber = identifications.Select(x => x.IDNumber).FirstOrDefault(); //dtIdentification.Rows[0].Field<string>("IDNumber");
                        decryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                        originalvalue = EncryptionUtil.Decrypt(idNumber, decryptionKey);
                    }
                    var result = from p in dtIdentification.AsEnumerable()
                                 where p.Field<long>("IdentificationTypeID") == identificationTypeId
                                 select new
                                 {
                                     idType = p.Field<string>("IdentificationType")
                                 };
                    string idTypes = result.Select(x => x.idType).FirstOrDefault();
                    txtID.Text = string.Format("{0}: {1}", idTypes, !string.IsNullOrEmpty(originalvalue) ? originalvalue.ToUpper() : originalvalue);
                }
                else
                {
                    txtID.Text = "No ID available";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnConfirmSuccess_Click(object sender, EventArgs e)
        {
            UpdatePlayerRecoverIDVerifiedFlag();
            Session["IsCloseButton"] = null;
            Response.Redirect($"PlayerDashBoard.aspx?UPlayerId={Session[GlobalConstants.UniversalPlayerId_Str]}&PlayerId={Session[GlobalConstants.PLAYER_ID]}");
        }

        protected void btnEditSuccess_Click(object sender, EventArgs e)
        {
            UpdatePlayerRecoverIDVerifiedFlag();
            Response.Redirect("EnrollNewPlayer.aspx?Mode=Edit");
        }

        /// <summary>
        /// Updates the recovered id flag to determine if the player is a recovered one or not
        /// </summary>
        private void UpdatePlayerRecoverIDVerifiedFlag()
        {
            try
            {
                var userID = Session["LoginUserId"].ToString();
                if (string.IsNullOrWhiteSpace(userID))
                {
                    return;
                }

                objPlayerManager.UpdatePlayerArchivingRecoverIDVerifiedFlag(playerID, userID);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnAR_Click(object sender, EventArgs e)
        {
            try
            {
                string pageName = "PlayerArchivalStatus_Popup";
                string popupHeaderTitle = (string)GetLocalResourceObject("PlayerArchivalStatus");
                string popupHeight = POPUP_HEIGHT;
                StringBuilder jsScriptBuilder = new StringBuilder();
                jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}')");
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void btnNA_Click(object sender, EventArgs e)
        {
            try
            {
                string pageName = "PlayerArchivalStatus_Popup";
                string popupHeaderTitle = (string)GetLocalResourceObject("PlayerArchivalStatus");
                string popupHeight = POPUP_HEIGHT;
                StringBuilder jsScriptBuilder = new StringBuilder();
                jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}')");
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void btnBalanceExp_Click(object sender, EventArgs e)
        {
            try
            {
                var playerID = Convert.ToInt32(Session["PlayerId"]);
                BalanceExpirationDAL balanceExpirationDAL = new BalanceExpirationDAL();
                var balanceExpiration = GetExpiration();
                if (balanceExpiration == null && balanceExpiration.Count == 0)
                {
                    lblMessageBalanceExp.Text = "There are no buckets to remove Exception.";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowbalanceExpModalPopup", "ShowbalanceExpModalPopup();", true);
                    UpdatebalanceExpModalPopup.Update();
                    return;
                }
                var bucktes = balanceExpiration.Select(x => new Buckets { Id = x.DisplayName, DisplayName = x.DisplayName }).ToList();
                lstBuckets.Items.Clear();
                lstBuckets.AppendDataBoundItems = true;
                lstBuckets.DataSource = bucktes.OrderBy(x => x.DisplayName);
                lstBuckets.DataTextField = "DisplayName";
                lstBuckets.DataValueField = "Id";
                lstBuckets.DataBind();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowbalanceExpModalPopup", "ShowbalanceExpModalPopup();", true);
                UpdatebalanceExpModalPopup.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        private List<BalaceExp> GetExpiration()
        {
            List<BalaceExp> balanceExpirations = new List<BalaceExp>();
            try
            {
                btnBalanceExp.Visible = false;
                var playerID = Convert.ToInt64(Session["PlayerId"]);
                BalanceExpirationDAL balanceExpirationDAL = new BalanceExpirationDAL();
                balanceExpirations = balanceExpirationDAL.GetExceptions(playerID);
                if (balanceExpirations != null && balanceExpirations.Count > 0)
                    btnBalanceExp.Visible = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return balanceExpirations;
        }
        protected void btnRemoveExp_OnClick(object sender, EventArgs e)
        {
            try
            {
                if (_Deceased)
                {
                    string message = GlobalConstants.FUNCTIONNOTALLOWED;
                    message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                    string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
                }
                else
                {
                    var balanceExpiration = GetExpiration();
                    if (balanceExpiration.Count == 0)
                    {
                        lblMessageBalanceExp.Text = "There are no buckets to remove Exception.";
                        lblMessageBalanceExp.ForeColor = System.Drawing.Color.Red;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowbalanceExpModalPopup", "ShowbalanceExpModalPopup();", true);
                        UpdatebalanceExpModalPopup.Update();
                        return;
                    }
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "RemoveExceptionConfirmation", "RemoveExceptionConfirmation();", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void btnRemoveExpOk_OnClick(object sender, EventArgs e)
        {
            try
            {
                BalanceExpirationDAL balanceExpirationDAL = new BalanceExpirationDAL();
                var menuDetailsInfos = (List<ATI.Loyalty.WebApp.Entity.MenuDetailsInfo>)Session["MenuDetails"];
                var accessMenuId = menuDetailsInfos.Where(x => x.MenuName == "BalanceExpiration").Select(x => x.AccessMenuId).FirstOrDefault();
                int loginUserId = Convert.ToInt32(Session["LoginUserId"]);
                int playerID = Convert.ToInt32(Session["PlayerId"]);
                Ati.Buckets.Models.BO.BalanceExpiration balanceExpiration = new Ati.Buckets.Models.BO.BalanceExpiration()
                {
                    PlayerId = playerID,
                    PropertyId = Convert.ToInt64(Session["DefaultProp"]),
                    InterFaceId = Convert.ToInt16(accessMenuId),
                    UserId = loginUserId
                };
                int result = balanceExpirationDAL.ApplyExceptions(balanceExpiration);
                if (result == inSaveSucesses)
                {
                    lblMessageBalanceExp.Text = "Exception removed successfully.";
                    lblMessageBalanceExp.ForeColor = System.Drawing.Color.Green;
                    var lstitems = GetExpiration();
                    var bucktes = lstitems.Select(x => new Buckets { Id = x.DisplayName, DisplayName = x.DisplayName }).ToList();

                    lstBuckets.Items.Clear();
                    lstBuckets.AppendDataBoundItems = true;
                    lstBuckets.DataSource = bucktes.OrderBy(x => x.DisplayName);
                    lstBuckets.DataTextField = "DisplayName";
                    lstBuckets.DataValueField = "Id";
                    lstBuckets.DataBind();
                    btnBalanceExp.Visible = false;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowbalanceExpModalPopup", "ShowbalanceExpModalPopup();", true);
                    UpdatebalanceExpModalPopup.Update();
                    updPlayerInfo1.Update();
                }
                else
                {
                    lblMessageBalanceExp.Text = "Error occured in Removing Exception.";
                    lblMessageBalanceExp.ForeColor = System.Drawing.Color.Red;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowbalanceExpModalPopup", "ShowbalanceExpModalPopup();", true);
                    UpdatebalanceExpModalPopup.Update();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }


        protected void btnIssueCompInactive_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "IssueComp", "parent.PumaMessage('Function not allowed due to account status','Issue Comp');", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnIssueCompInactive_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void BtnUnlink_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                long _PropId = Convert.ToInt64(Session["DefaultProp"]);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('UNLINK');", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnUnlink_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void BtnLink_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                long _PropId = Convert.ToInt64(Session["DefaultProp"]);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('LINK');", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnLink_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void chkBoxListParameters_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            //string value = string.Empty;
            //string result = Request.Form["__EVENTTARGET"];
            //string[] checkedBox = result.Split('$'); ;
            //int index = int.Parse(checkedBox[checkedBox.Length - 1]);
            //if (chkBoxListParameters.Items[index].Selected && chkBoxListParameters.Items[index].Value == "All")
            //{
            //    checkAllParameter();
            //}
            //else if (chkBoxListParameters.Items[index].Selected == false && chkBoxListParameters.Items[index].Value == "All")
            //{
            //    unCheckAllParameter();
            //}

            getGraph();
        }

        protected void BtnPrintCard_Click(object sender, EventArgs e)
        {
            try
            {
                PlayerRestriction restriction = IsExcluded(Restrictions.PrintCards, propertyId, playerID, objGroupPermission.DAPOVERRIDE);
                if (restriction.IsRestricted || _Deceased || Merge || Archived)
                {
                    string message = restriction.IsRestricted ? string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, restriction.ExclusionPlan.ExclusionPlanName) : GlobalConstants.FUNCTIONNOTALLOWED;
                    message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                    string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                    StringBuilder jsScriptBuilder = new StringBuilder();
                    jsScriptBuilder.Append($"showModelPopup('"+ Localize("PRINT_REISSUE_CARD") + "', 'SelectPrintCardNumber_Popup.aspx?Child={0}','','','','265px')");
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnPrintCard_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void btnLineGraph_Click(object sender, EventArgs e)
        {
            lblPlayerMessage.Text = string.Empty;
            if (ATI.Loyalty.WebApp.Utitlity.FormValidator.ValidToFromDateValidate(txtTo.Text, txtfrom.Text, lblPlayerMessage, "To Time "))
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                checkAllParameter();
                getGraph();
            }
        }

        protected void ddlPreSetView_SelectedIndexChanged1(object sender, EventArgs e)
        {
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "changeDisplay", "DisplayRefresh();", true);
            dvCustomStrtDateChart.Visible = dvCustomEndDateChart.Visible = ddlPreSetView.SelectedItem.Text.Trim().Equals(DateFilter.Custom.ToString(), StringComparison.InvariantCultureIgnoreCase);

            if (!objGroupPermission.DATADISPLAYVIEW
                   && !objGroupPermission.DATADISPLAYCUSTOMVIEW)
            {
                getGraph();
            }

        }

        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["TripProperty"] = ddlProperty.SelectedValue;
            SetProperty();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "changeDisplay", "DisplayRefresh();", true);
            if (!objGroupPermission.DATADISPLAYVIEW
                    && !objGroupPermission.DATADISPLAYCUSTOMVIEW)
            {
                getGraph();
            }

        }

        protected void BtnShowAchiever_Click(object sender, ImageClickEventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('ACHIEVER');", true);
        }

        protected void btnVoidAchiever1_Click(object sender, EventArgs e)
        {
            //int rt = ucDashboardAchiever1.VoidAchiever(objSessionInfo.LoginName);
            //hidMessage.Value = rt.ToString();
            //if (rt != 0)
            //    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "VoidMessage();", true);
        }

        protected void btnShowWebCam_Click(object sender, EventArgs e)
        {
            try
            {
                //var one = DataMagineDAL.GetLastImage(hidEnrollID.Value, DataMagineDAL.DMDocType.webcam, 200);
                //if (one != null)
                //{
                //    hidHead.Value = ATI.Loyalty.Doorman.Common.Utility.Byte2Image(one);
                //    ImgZoomPlayer.ImageUrl = hidHead.Value;
                //}
                //else
                //{
                //    lblWebCamMessage.Text = "Image is not available";
                //}
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "launchWindow('dialog1','PHOTO','25','dvPlayer');", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnShowWebCam_Click", "Enroll Player Page", ex.Message);
            }
        }

        protected void btnSaveWebCam_Click(object sender, EventArgs e)
        {
            //if (hidHead.Value != "")
            //{
            //    if (ImageUploadDAL.ImageToDatabase(Convert.ToInt64(Session["PlayerId"]), ATI.Loyalty.Doorman.Common.Utility.Image2Byte(hidHead.Value), new byte[0]) > 0)
            //    {
            //        ImgPhoto.ImageUrl = hidHead.Value;
            //        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "ImagePopUpCancel();", true);
            //        lblWebCamMessage.Text = "";
            //    }
            //    else
            //    {
            //        lblWebCamMessage.Text = "Error Saving Image";
            //        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "launchWindow('dialog1','PHOTO','25','dvPlayer');", true);
            //    }
            //}
            //else
            //{
            //    lblWebCamMessage.Text = "Take headshot and click show first";
            //    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "launchWindow('dialog1','PHOTO','25','dvPlayer');", true);
            //}
        }

        protected void ddlPlayerInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                ConfigInfo objPropConfigInfo = (ConfigInfo)Session["CofigInfo"];

                if (objPropConfigInfo != null)
                {
                    transferPage(Convert.ToInt32(ddlPlayerInfo.SelectedValue));
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlPlayerInfo_SelectedIndexChanged", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void lnkTabPage_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                transferPage(Convert.ToInt32(ddlPlayerInfo.SelectedValue));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkTabPage_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void btnIn_Click(object sender, EventArgs e)
        {
        }

        #region Player flag events

        /// <summary>
        /// Handles the Click event of the btnInt control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnInt_Click(object sender, EventArgs e)
        {
            long propertyId = Convert.ToInt64(Session[Default_Prop]);
            long playerId = Convert.ToInt64(Session[Player_Id]);
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerIntrestRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, Restrictions.PlayerInterest, DateTime.Now, objGroupPermission.DAPOVERRIDE);

            if (_Deceased || Merge)
            {
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), GlobalConstants.FUNCTIONNOTALLOWED);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
            }
            else if (playerIntrestRestricted != null && playerIntrestRestricted.IsRestricted)
            {
                string message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerIntrestRestricted.ExclusionPlan != null ? playerIntrestRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
                message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('INTERESTS');", true);
            }
        }

        protected void btnDap_Click(object sender, EventArgs e)
        {
            if (objGroupPermission.VIEWCONFIGUREDEXCLUSIONPLAYER)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "parent.LaunchConfiguredExclusion('MasterPopUp','ViewConfigurableExclusion_Popup.aspx?Child=179&mode=view','" + Globalize(CONFIGURABLE_EXCLUSION_HEADER_KEY).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE) + str_UniversalPlayerID + "','" + str_UniversalPlayerID + "','500');", true);
            }
            else
            {
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, GlobalConstants.CONFIGURABLE_EXCLUSION, Globalize(GlobalResourceKeys.UNAUTHORIZED_ACCESS_MESSAGE_KEY));
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", method, true);
            }
            Session["ExclusionFlag"] = "Yes";
        }
        protected void btnPropertyDap_Click(object sender, EventArgs e)
        {
            if (objGroupPermission.VIEWCONFIGUREDEXCLUSIONPLAYER)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "parent.LaunchConfiguredExclusion('MasterPopUp','ViewConfigurableExclusion_Popup.aspx?Child=179&mode=view','" + Globalize(CONFIGURABLE_EXCLUSION_HEADER_KEY).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE) + str_UniversalPlayerID + "','" + str_UniversalPlayerID + "','500');", true);
            }
            else
            {
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, GlobalConstants.CONFIGURABLE_EXCLUSION, Globalize(GlobalResourceKeys.UNAUTHORIZED_ACCESS_MESSAGE_KEY));
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", method, true);
            }
        }
        protected void btnMerge_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('MERGEINFO');", true);
        }

        protected void btnAssociatedHosts_Click(object sender, EventArgs e)
        {
            long playerId = Convert.ToInt64(Session[Player_Id]);
            string pageName = "HostIndicator_Popup";
            string popupHeaderTitle = Convert.ToString(Session[COMMENT_HEADER]).Replace(COMMENTS, HOSTS);
            string popupHeight = "450px";
            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child=0&PlayerId={playerId}','','','','{popupHeight}')");
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        /// <summary>
        /// Handles the Click event of the btnCmntCount control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCmntCount_Click(object sender, EventArgs e)
        {
            long propertyId = Convert.ToInt64(Session[Default_Prop]);
            long playerId = Convert.ToInt64(Session[Player_Id]);
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerCommentRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, Restrictions.PlayerComment, DateTime.Now, objGroupPermission.DAPOVERRIDE);

            if (_Deceased || Merge)
            {
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), GlobalConstants.FUNCTIONNOTALLOWED);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
            }
            else if (playerCommentRestricted != null && playerCommentRestricted.IsRestricted)
            {
                string message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerCommentRestricted.ExclusionPlan != null ? playerCommentRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
                message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
            }
            else
            {
                CallCommentPopup(playerId);
            }
        }

        private void CallCommentPopup(long playerId)
        {
            string pageName = "ViewComment_Popup";
            string popupHeaderTitle = Convert.ToString(Session[COMMENT_HEADER]);
            string popupHeight = "500px";
            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}&PlayerId={playerId}','','','lg','{popupHeight}')");
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnHt_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('HOTELRESERVATION');", true);
        }        

        protected void btnBd_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "Bad Profile";
            string pageName = "BadProfile_PopUp";
            string popupHeight = POPUP_HEIGHT;

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnNc_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "Do Not Contact";
            string pageName = "BadProfile_PopUp";
            string popupHeight = POPUP_HEIGHT;

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={1}','','','','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnDe_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "Deceased Player";
            string pageName = "BadProfile_PopUp";
            string popupHeight = POPUP_HEIGHT;

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={2}','','','','{popupHeight}')");
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnTr_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = Localize("TRANSPORTATION_GROUP");
            string pageName = "TransportationGroupPopup";
            string popupHeight = TIER_SUMMARY_POPUP_HEIGHT;

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?PlayerId={Session["PlayerId"]?.ToString()}','','','','{popupHeight}')");
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnsecondryAddressFlag_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = Localize("SEASONAL_ADDRESS"); 
            string pageName = "SecondaryInformationPopup";
            string popupHeight = POPUP_HEIGHT;

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}')");
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnTempAccountFlag_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = Localize("Alert");
            string pageName = "TempAccount_Popup";
            string popupHeight = TIER_SUMMARY_POPUP_HEIGHT;

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Playerid={1}','','','','{popupHeight}')");
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnExpiredIDflag_OnClick(object sender, EventArgs e)
        {
            string popupHeaderTitle = Localize("Alert");
            string pageName = "IdExpiredPopup";
            string popupHeight = TIER_SUMMARY_POPUP_HEIGHT;

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Playerid={1}','','','','{popupHeight}')");
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnUt_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "Reservation Detail";
            string pageName = "UtFlagPopUp";
            string popupHeight = POPUP_HEIGHT;

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Playerid={1}','','','','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);

        }

        /// <summary>
        /// Registering the pop up screen when user click on the bucket freeze status button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnBucketFrz_Click(object sender, EventArgs e)
        {
            string _GroupList = string.Empty;
            if (Session[AD_GROUP_LIST] != null)
            {
                _GroupList = Convert.ToString(Session[AD_GROUP_LIST]);
            }

            GroupPermissionManager groupPermissionManager = new GroupPermissionManager();
            GroupPermissionInfo groupPermissionInfo = groupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));

            btnUnfreeze.Visible = groupPermissionInfo.UNFREEZEACCOUNT;

            BindDataGrid();

            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowModalPopup", "ShowModalPopup('frozen','FROZEN BUCKET');", true);
            UpdateModelPopup.Update();
        }

        private void BindDataGrid()
        {
            try
            {
                List<PlayerFrozenBucket> playerFrozenBuckets = new List<PlayerFrozenBucket>();

                TimeZoneInfo localZone = null;
                if (base.Session[Time_Zone] != null)
                {
                    localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session[Time_Zone].ToString());
                }

                if (Session["FrozenBuckets"] != null)
                {
                    List<FrozenBucket> frozenBuckets = (List<FrozenBucket>)Session["FrozenBuckets"];
                    frozenBuckets?.ForEach(fb =>
                    {
                        var bucketView = BucketViewCollection?.FirstOrDefault(f => f.Id.Equals(fb.BucketViewID));
                        if (bucketView != null)
                        {
                            playerFrozenBuckets.Add(new PlayerFrozenBucket()
                            {
                                BucketViewId = fb.BucketViewID,
                                BucketViewName = bucketView.DisplayName,
                                FrozenPropertyId = fb.FrozenPropertyID,
                                FrozenDateTime = GetDateTime(fb.FrozenDTO, localZone),
                                FrozenDTO = fb.FrozenDTO,
                                Property = GetProperty(fb.FrozenPropertyID),
                            });
                        }
                    });
                }
                gvFrozenBuckets.DataSource = playerFrozenBuckets;
                gvFrozenBuckets.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "PlayerDashBoardDetails.aspx", ex.Message);
            }
        }

        private DateTime GetDateTime(DateTimeOffset frozenDTO, TimeZoneInfo localZone)
        {
            if (localZone != null && frozenDTO != null)
            {
                return TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(frozenDTO.UtcDateTime), localZone);
            }
            else
            {
                return frozenDTO.UtcDateTime.ToLocalTime();
            }
        }

        private string GetProperty(long? frozenPropertyId)
        {
            try
            {
                if (frozenPropertyId is null)
                {
                    return string.Empty;
                }
                return Properties?.FirstOrDefault(p => p.PropertyId == frozenPropertyId)?.PropertyName;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetProperty", "PlayerDashBoardDetails.aspx", ex.Message);
                return string.Empty;
            }

        }

        private List<BucketViewInfo> GetBucketViewInfo()
        {
            List<BucketViewInfo> bucketViewInfos = new List<BucketViewInfo>();
            try
            {
                bucketViewInfos = new List<BucketViewInfo>();
                List<BucketViewInfo> bucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews();
                if (bucketViewCollection != null)
                {
                    List<long> adGroupList = GetAdGroupList();
                    bucketViewInfos.AddRange(bucketViewCollection);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketViewInfo", "uc_PlayerDashBoardDetails.ascx", ex.Message);
            }

            return bucketViewInfos;
        }

        private List<EProperty> GetProperties()
        {
            try
            {
                List<EProperty> properties = new List<EProperty>();
                ConfigurationPropertyManager objConfigurationPropertyManager = new ConfigurationPropertyManager();
                StringBuilder sbPropertyList = (StringBuilder)Session["LoginProperties"];
                DataSet dsProperty = new DataSet();
                dsProperty = objConfigurationPropertyManager.getConfigurationProperty(sbPropertyList.ToString(), false);
                if (dsProperty.Tables[0].Rows.Count > 0)
                {
                    DataView dv = dsProperty.Tables[0].DefaultView;
                    dv.Sort = "PropertyDesc";
                    foreach (DataRowView row in dv)
                    {
                        properties.Add(new EProperty()
                        {
                            PropertyId = Convert.ToInt64(row["PropertyID"].ToString()),
                            PropertyName = row["PropertyName"].ToString()
                        });
                    }
                }
                return properties;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetProperties", "PlayerDashBoardDetails.aspx", ex.Message);
                return null;
            }
        }

        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session["LoginProperties"];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                    if (objSessionInfo.lstActiveDirGrpInfo != null)
                    {
                        adGroupList = objSessionInfo.lstActiveDirGrpInfo;
                    }
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                    if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo
                            {
                                GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString()),
                                GroupName = row.ItemArray.GetValue(1).ToString()
                            };
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }

            if (adGroupList != null && adGroupList.Any())
            {
                List<string> lstADGroups = objSessionInfo.ADGroups.ToString().Split(',').ToList();
                if (lstADGroups != null && lstADGroups.Any())
                {
                    foreach (var groupName in lstADGroups)
                    {
                        var adGroup = adGroupList.Where(x => x.GroupName == groupName).FirstOrDefault();
                        if (adGroup != null)
                        {
                            groupList.Add(adGroup.GroupId);
                        }
                    }
                }
            }
            return groupList;
        }

        private List<int> GetBucketViewIds()
        {
            List<int> bucketViewsIds = new List<int>();
            try
            {
                foreach (GridViewRow row in gvFrozenBuckets.Rows)
                {
                    if ((row.FindControl("chkSelect") as CheckBox).Checked)
                    {
                        if (int.TryParse((row.FindControl("hdnBucketViewId") as HiddenField).Value, out int bucketviewId))
                        {
                            bucketViewsIds.Add(bucketviewId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketViewIds", "PlayerDashBoardDetails.aspx", ex.Message);
            }
            return bucketViewsIds;
        }

        protected void ChkSelectAll_OnCheckedChanged(object sender, EventArgs e)
        {
            bool isCheckAll = ((CheckBox)gvFrozenBuckets.HeaderRow.FindControl("chkSelectAll")).Checked;
            if (gvFrozenBuckets == null || gvFrozenBuckets.Rows.Count == 0)
            {
                return;
            }

            btnUnfreeze.Enabled = isCheckAll;

            foreach (GridViewRow row in gvFrozenBuckets.Rows)
            {
                (row.FindControl("chkSelect") as CheckBox).Checked = isCheckAll;
            }
        }

        protected void ChkSelect_OnCheckedChanged(object sender, EventArgs e)
        {
            List<int> selectedBucketViewIds = GetBucketViewIds();
            btnUnfreeze.Enabled = (selectedBucketViewIds.Any()) ? true : false;
            if (gvFrozenBuckets.Rows.Count == selectedBucketViewIds.Count)
            {
                ((CheckBox)gvFrozenBuckets.HeaderRow.FindControl("chkSelectAll")).Checked = true;
            }
            else
            {
                ((CheckBox)gvFrozenBuckets.HeaderRow.FindControl("chkSelectAll")).Checked = false;
            }
        }

        protected void BtnUnfreeze_OnClick(object sender, EventArgs e)
        {
            bool isUnFreezed = false;
            try
            {
                long propertyId = 0;
                if (Session["DefaultProp"] != null)
                {
                    propertyId = Convert.ToInt64(Session["DefaultProp"]);
                }
                List<int> bucketViewIds = GetBucketViewIds();
                if (!bucketViewIds.Any())
                {
                    MessageLabel.Text = "Please select bucket to unfreeze.";
                    return;
                }
                List<FrozenBucket> frozenBuckets = new List<FrozenBucket>();
                bucketViewIds.ForEach(b =>
                {
                    frozenBuckets.Add(new FrozenBucket()
                    {
                        BucketViewID = b,
                        FrozenPropertyID = propertyId
                    });
                });

                BucketApiHandler.ApiAccess.UnFreezePlayerFrozenBuckets(playerID, frozenBuckets);
                isUnFreezed = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnUnfreeze_OnClick", "BucketFrozen_Popup", ex.Message);
                MessageLabel.Text = "Unable to unfreeze.";
                isUnFreezed = false;
            }
            finally
            {
                if (isUnFreezed)
                {
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowModalPopup", "ShowModalPopup('alert','FROZEN BUCKET');", true);
                    UpdateAlertPopup.Update();
                }
            }
        }




        protected void ChkGFSelectAll_OnCheckedChanged(object sender, EventArgs e)
        {
            bool isCheckAll = ((CheckBox)gvFrozenGroups.HeaderRow.FindControl("chkGFSelectAll")).Checked;
            if (gvFrozenGroups == null || gvFrozenGroups.Rows.Count == 0)
            {
                return;
            }
            btnGFUnfreeze.Enabled = isCheckAll;

            foreach (GridViewRow row in gvFrozenGroups.Rows)
            {
                (row.FindControl("chkGFSelect") as CheckBox).Checked = isCheckAll;
            }
        }

        protected void ChkGFSelect_OnCheckedChanged(object sender, EventArgs e)
        {
            List<int> selectedGroupMasterIds = GetFreezedGroupMasterIds();
            btnGFUnfreeze.Enabled = selectedGroupMasterIds.Count > 0;
            CheckBox chkGFSelectAll = ((CheckBox)gvFrozenGroups.HeaderRow.FindControl("chkGFSelectAll"));
            chkGFSelectAll.Checked = (gvFrozenGroups.Rows.Count == selectedGroupMasterIds.Count);
        }

        protected void btnGFUnfreeze_OnClick(object sender, EventArgs e)
        {
            bool isUnFreezed = false;
            try
            {
                long propertyId = 0;
                if (Session["DefaultProp"] != null)
                {
                    propertyId = Convert.ToInt64(Session["DefaultProp"]);
                }
                List<int> groupMasterIds = GetFreezedGroupMasterIds();
                if (!groupMasterIds.Any())
                {
                    lblGFMessage.Text = "Please select group to unfreeze.";
                    return;
                }
                var groupFrozenBuckets = new List<GroupFrozenBucket>();
                groupMasterIds.ForEach(b =>
                {
                    groupFrozenBuckets.Add(new GroupFrozenBucket()
                    {
                        GroupMasterID = b,
                        FrozenPropertyID = propertyId
                    });
                });

                BucketApiHandler.ApiAccess.UnFreezePlayerFrozenGroups(playerID, groupFrozenBuckets);
                isUnFreezed = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                lblGFMessage.Text = "Unable to unfreeze Group(s).";
                isUnFreezed = false;
            }
            finally
            {
                if (isUnFreezed)
                {
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowModalPopup", "showPlayerGFModelPopup('alert','FROZEN GROUP');", true);
                    UpdateAlertPopup.Update();
                }
            }
        }

        private List<int> GetFreezedGroupMasterIds()
        {
            List<int> groupMasterIds = new List<int>();
            try
            {
                foreach (GridViewRow row in gvFrozenGroups.Rows)
                {
                    if ((row.FindControl("chkGFSelect") as CheckBox).Checked)
                    {
                        if (int.TryParse((row.FindControl("hdnGroupMasterId") as HiddenField).Value, out int groupMasterId))
                        {
                            groupMasterIds.Add(groupMasterId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return groupMasterIds;
        }

        private void BindGroupFrozenDataGrid()
        {
            try
            {
               var playerFrozenGroups = new List<PlayerFrozenGroups>();

                TimeZoneInfo localZone = null;
                if (base.Session[Time_Zone] != null)
                {
                    localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session[Time_Zone].ToString());
                }

                if (Session["FrozenGroups"] != null)
                {
                    var groupFrozenBuckets = (List<GroupFrozenBucket>)Session["FrozenGroups"];
                    groupFrozenBuckets?.ForEach(fb =>
                    {
                        if (playerFrozenGroups.Where(x => x.GroupMasterId == fb.GroupMasterID).Count() == 0)
                        {
                            playerFrozenGroups.Add(new PlayerFrozenGroups()
                            {
                                GroupMasterId = fb.GroupMasterID,
                                GroupName = fb.GroupName,
                                FrozenPropertyId = fb.FrozenPropertyID,
                                FrozenDateTime = GetDateTime(fb.FrozenDTO, localZone),
                                FrozenDTO = fb.FrozenDTO,
                                Property = GetProperty(fb.FrozenPropertyID),
                            });
                        }
                    });
                }
                gvFrozenGroups.DataSource = playerFrozenGroups;
                gvFrozenGroups.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        #endregion

        #endregion

        #region Private methods

        private bool _Dap
        {
            get
            {
                if (Session["DAP"] != null)
                {
                    return (bool)Session["DAP"];
                }
                else
                {
                    DateTime clientTime = DateTime.Now;
                    if (Session[Time_Zone] != null)
                    {
                        TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById(Session[Time_Zone].ToString());
                        clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
                    }
                    playerID = Convert.ToInt64(Session["PlayerId"].ToString());
                    List<PlayerExclusionFlagStatus> exclusionFlagStatus = _manager.GetPatronExclusionsPlanStatus(playerID, clientTime);
                    if (exclusionFlagStatus != null && exclusionFlagStatus.Any())
                    {
                        var playerExclusionDap = exclusionFlagStatus.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == false && x.IsConfigurableExclusion == false).FirstOrDefault();
                        if (playerExclusionDap != null)
                        {
                            _Dap = true;
                            return true;
                        }
                        else
                        {
                            _Dap = false;
                            return false;
                        }
                    }
                    else
                    {
                        _Dap = false;
                        return false;
                    }
                }
            }
            set
            {
                Session["DAP"] = value;
            }
        }

        private bool _PropertyDap
        {
            get
            {
                if (Session["PROPERTYDAP"] != null)
                {
                    return (bool)Session["PROPERTYDAP"];
                }
                else
                {
                    DateTime clientTime = DateTime.Now;
                    if (Session[Time_Zone] != null)
                    {
                        TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById(Session[Time_Zone].ToString());
                        clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
                    }

                    playerID = Convert.ToInt64(Session["PlayerId"].ToString());
                    List<PlayerExclusionFlagStatus> exclusionStatusFlag = _manager.GetPatronExclusionsPlanStatus(playerID, clientTime);
                    if (exclusionStatusFlag != null && exclusionStatusFlag.Any())
                    {
                        var exclusionProp86 = exclusionStatusFlag.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == true && x.IsConfigurableExclusion == false).FirstOrDefault();
                        if (exclusionProp86 != null)
                        {
                            _PropertyDap = true;
                            return true;
                        }
                        else
                        {
                            _PropertyDap = false;
                            return false;
                        }
                    }
                    else
                    {
                        _PropertyDap = false;
                        return false;
                    }
                }
            }
            set
            {
                Session["PROPERTYDAP"] = value;
            }
        }

        private bool _Deceased
        {
            get
            {
                if (Session[DECEASED] != null)
                {
                    return (bool)Session[DECEASED];
                }
                else
                {
                    playerID = Convert.ToInt64(Session["PlayerId"].ToString());
                    _Deceased = objPlayerManager.PlayerDeceased(playerID);
                    return _Deceased;
                }
            }
            set
            {
                Session[DECEASED] = value;
            }
        }

        private bool _TempPlayer
        {
            get
            {
                if (Session["IsTempPlayer"] != null)
                {
                    return (bool)Session["IsTempPlayer"];
                }
                else
                {
                    playerID = Convert.ToInt64(Session["PlayerId"].ToString());
                    _TempPlayer = objPlayerManager.IsTempPlayer(playerID);
                    return _TempPlayer;
                }
            }
            set
            {
                Session["IsTempPlayer"] = value;
            }
        }

        private bool Archived
        {
            get
            {
                if (Session["Archived"] != null)
                {
                    return (bool)Session["Archived"];
                }
                else
                {
                    playerID = Convert.ToInt64(Session["PlayerId"].ToString());
                    PlayerArchivalStatusDAL objPlayerArchivalStatus = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
                    DataTable dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(playerID);
                    if ((dtPlayerArchivalStatus?.Rows?.Count ?? 0) > 0)
                    {
                        Archived = String.IsNullOrEmpty(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString()) ? false : Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString());
                    }
                    return Archived;
                }
            }
            set
            {
                Session["Archived"] = value;
            }
        }

        public bool Merge
        {
            get
            {
                if (ViewState["Merge"] == null)
                {
                    return false;
                }
                else
                {
                    return (bool)ViewState["Merge"];
                }
            }
            set { ViewState["Merge"] = value; }
        }

        private void SetProperty()
        {
            if (Session["TripProperty"] != null)
            {
                PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                DataSet DsDefaultProperty = _propertyDetailManager.GetPropertyByPropID(Convert.ToInt64(Session["TripProperty"]));
                if (DsDefaultProperty.Tables.Count > 0)
                {
                    if (DsDefaultProperty.Tables[0].Rows.Count > 0)
                    {
                        if (Convert.ToString(DsDefaultProperty.Tables[0].Rows[0]["PropertyName"]).Length > 40)
                            lblDefaultProperty.Text = Convert.ToString(DsDefaultProperty.Tables[0].Rows[0]["PropertyName"]).Substring(0, 40);
                        else
                            lblDefaultProperty.Text = Convert.ToString(DsDefaultProperty.Tables[0].Rows[0]["PropertyName"]);
                    }
                }
            }
            else if (Session["DefaultProp"] != null)
            {
                PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                DataSet DsDefaultProperty = _propertyDetailManager.GetPropertyByPropID(Convert.ToInt64(Session["DefaultProp"]));
                if (DsDefaultProperty.Tables.Count > 0)
                {
                    if (DsDefaultProperty.Tables[0].Rows.Count > 0)
                    {
                        if (Convert.ToString(DsDefaultProperty.Tables[0].Rows[0]["PropertyName"]).Length > 40)
                            lblDefaultProperty.Text = Convert.ToString(DsDefaultProperty.Tables[0].Rows[0]["PropertyName"]).Substring(0, 40);
                        else
                            lblDefaultProperty.Text = Convert.ToString(DsDefaultProperty.Tables[0].Rows[0]["PropertyName"]);
                    }
                }
            }
        }

        private void AuditLog(long commentEntryID, int viewActionID)
        {
            try
            {
                CommentAuditLogEntity log = new CommentAuditLogEntity
                {
                    AuditDate = DateTime.Now,
                    CommentID = commentEntryID,
                    Location = "",
                    User = objSessionInfo.LoginName,
                    ViewActionID = viewActionID
                };
                CommentAuditLogDAL dal = new CommentAuditLogDAL();
                long result = dal.InsertCommentAuditLogEntity(log);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AuditLog", "ViewCommentPopup", ex.Message);
            }
        }

        private void BindPlayer(long PlayerID)
        {
            DataSet ds = new DataSet();

            lbLinkedPlayer.Text = "(0)";
            lbLinkedPlayer.Enabled = false;

            try
            {
                ds = objPlayerManager.GetLinkedPlayer(PlayerID);
                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            RPShowLink.DataSource = ds.Tables[0];
                            RPShowLink.DataBind();
                            lbLinkedPlayer.Text = "(" + ds.Tables[0].Rows.Count + ")";
                            lbLinkedPlayer.Enabled = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPlayer", "PlayerDashboardDetail", ex.Message);
            }
        }

        void BindProperty(long PlayerId)
        {
            PropertyPlayManager _propertyPlayManager = new PropertyPlayManager();
            DataSet dsPropertyPlay = _propertyPlayManager.GetPropertyPlay(PlayerId);
            if (dsPropertyPlay.Tables.Count > 0)
            {
                DataTable dtPropertyPlay = dsPropertyPlay.Tables[0];
                DataRow dtrow;

                if (hdnDefaultPropId.Value != "")
                {
                    bool exists = dtPropertyPlay.Select().ToList().Exists(row => row["PropertyID"].ToString().ToUpper() == hdnDefaultPropId.Value);
                    if (!exists)
                    {
                        dtrow = dtPropertyPlay.NewRow();
                        dtrow["PropertyID"] = hdnDefaultPropId.Value;
                        dtrow["PropertyName"] = hdnDefaultPropName.Value;
                        dtPropertyPlay.Rows.Add(dtrow);
                    }
                }

                ddlProperty.DataSource = dtPropertyPlay;
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataBind();

                if (hdnDefaultPropId.Value != "")
                {
                    ddlProperty.SelectedValue = hdnDefaultPropId.Value;
                }
                SetProperty();
            }
        }

        void BindPieChartTitle()
        {
            DataSet pieChartTitleDS = _configDetailsManager.GetConfigDetailsInfo(StaticGlobalInfo.objConfigInfo.WebAppDashboardPieChartId);

            if (pieChartTitleDS != null
                && pieChartTitleDS.Tables.Count >= 2
                && pieChartTitleDS.Tables[1].Rows.Count >= 1)
            {
                DataRow row = pieChartTitleDS.Tables[1].Rows[0];

                if (row["ConfigDetailValue1"].ToString() == "0")
                {
                    PieChartTitle = row["ConfigDetailValue2"].ToString();
                }
                else if (row["ConfigDetailValue1"].ToString() == "1")
                {
                    PieChartTitle = row["ConfigDetailValue3"].ToString();
                }
                else
                {
                    PieChartTitle = "Theo Win By Property";
                }
            }
            else
            {
                PieChartTitle = "Theo Win By Property";
            }

            lblTheoWinTitle.Text = PieChartTitle;
        }

        private void transferPage(int index)
        {
            try
            {
                if (index == 0)
                {
                    pnlPlayerInfo.Visible = true;
                    tbPlayerImages.Visible = false;
                    tbAchieverInfo.Visible = false;
                    LblShowLinks.Visible = true;
                    lbLinkedPlayer.Visible = true;
                    pnlAchieverInfo.Visible = false;
                    pnlVoidAchiever.Visible = false;
                    GetPlayerInfo();
                }
                else if (index == 1)
                {
                    pnlPlayerInfo.Visible = false;
                    tbPlayerImages.Visible = false;
                    tbAchieverInfo.Visible = false;
                    LblShowLinks.Visible = false;
                    lbLinkedPlayer.Visible = false;
                    pnlAchieverInfo.Visible = false;
                    pnlVoidAchiever.Visible = false;
                }
                else if (index == 3)
                {
                    pnlPlayerInfo.Visible = false;
                    tbPlayerImages.Visible = true;
                    tbAchieverInfo.Visible = false;
                    LblShowLinks.Visible = false;
                    lbLinkedPlayer.Visible = false;
                    pnlAchieverInfo.Visible = false;
                    pnlVoidAchiever.Visible = false;
                    GetPlayerImage();
                }
                else if (index == 4)
                {
                    pnlPlayerInfo.Visible = false;
                    tbPlayerImages.Visible = false;
                    tbAchieverInfo.Visible = true;
                    LblShowLinks.Visible = false;
                    lbLinkedPlayer.Visible = false;
                    GetAchieverInfo();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("transferPage", "PlayerDashBoardDetails", ex.Message);
            }
        }

        void GetPlayerInfo()
        {
            try
            {
                PlayerDAL ObjPlayerInfo = new PlayerDAL();
                List<PlayerInfo> lstPlayerTierInfo = new List<PlayerInfo>();
                lstPlayerTierInfo = PlayerDAL.getPlayerTierInfo(str_UniversalPlayerID.Trim());
                if (lstPlayerInfo.Count > 0)
                {
                    if (lstPlayerInfo[0].IsPlayerMerged)
                    {
                        Session["MergePlayer"] = true;
                        string _FontColorRedPreTag = "<font style='color:#4169E1;'>";
                        string _FontColorRedPostTag = "</font>";
                        lblPlayerName.Text = _FontColorRedPreTag + Convert.ToString(lstPlayerInfo[0].MIDDLENAME) + _FontColorRedPostTag;

                        string uvPlayerId = lstPlayerInfo[0].IdentificationValue;

                        if (uvPlayerId.Trim().Length == NINE_DIGIT_PLAYERID)
                        {
                            uvPlayerId = objPlayerManager.ConvertFromNineDigitPlayerID(uvPlayerId.Trim());
                        }

                        lblPlayerId.Text = uvPlayerId + _FontColorRedPreTag + " MRG" + _FontColorRedPostTag;
                        if (!string.IsNullOrEmpty(lstPlayerInfo[0].NineDigitExternalID) && Convert.ToBoolean(Session["ViewNineDigitExternalID"]))
                        {
                            lblPlayerId.Text += "\n" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                        }
                        btnIssueComp.Visible = false;
                        btnIssueCompInactive.Visible = true;
                        btnMerge1.Visible = true;
                    }
                    else
                    {
                        btnMerge1.Visible = false;
                    }

                    IPlayerBll playerBll = new PlayerBLL();
                    var flags = playerBll.GetPlayerFlagNames(lstPlayerInfo[0].PlayerId);
                    btnMr.Visible = flags.Any(x => x.Equals(GlobalConstants.MergeErrorFlag, StringComparison.InvariantCultureIgnoreCase));
                    btnMA.Visible = flags.Any(x => x.Equals(MobileAccount, StringComparison.InvariantCultureIgnoreCase));
                    btnTA.Visible = flags.Any(x => x.Equals(TransactionArchiving, StringComparison.InvariantCultureIgnoreCase));
                    if (_Deceased || _TempPlayer)
                    {
                        btnIssueComp.Visible = false;
                        btnIssueCompInactive.Visible = true;
                    }
                }
                if (lstPlayerTierInfo.Count > 0)
                {
                    imgTier.ImageUrl = "images/" + lstPlayerTierInfo[0].TITLE + ".png";
                    var tierID = Convert.ToInt64(lstPlayerTierInfo[0].TierId);
                    imgTier.ImageUrl = LoadTierImageData(tierID);
                    imgTierLabel.Text = lstPlayerTierInfo[0].TITLE;
                }
                if (_printStatus)
                {
                    GroupPermissionInfo objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    BtnPrintCard.Enabled = (objGroupPermission.PRINTCARD) ? true : false;
                }


                btnDap1.Visible = _DapIconVisibility;
                Session["DAP"] = _DapIconVisibility;

                if (_Deceased)
                    btnDe.Visible = true;
                else
                    btnDe.Visible = false;

                if (_isPlayerExcluded)
                    btnFl.Visible = true;
                else
                    btnFl.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerInfo", "PlayerDashBoardDetails", ex.Message);
            }
        }

        void GetAchieverInfo()
        {
            try
            {
                PlayerDAL ObjPlayerInfo = new PlayerDAL();
                List<PlayerInfo> lstPlayerTierInfo = new List<PlayerInfo>();
                lstPlayerTierInfo = PlayerDAL.getPlayerTierInfo(str_UniversalPlayerID.Trim());

                AchieverDAL dal = new AchieverDAL();
                long EarnedAchieverCount = dal.GetEarnedAchieverEventsCount(str_UniversalPlayerID);
                lblAchieverInfo.Text = string.Format("Points to next: {0}<br />Available: {1}", dal.GetNextAchieverPoint(playerID), EarnedAchieverCount);
                GroupPermissionInfo objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                if (objGroupPermission.VOIDACHIEVER && EarnedAchieverCount > 0)
                {
                    pnlVoidAchiever.Visible = true;
                    pnlAchieverInfo.Visible = false;
                }
                else
                {
                    pnlAchieverInfo.Visible = true;
                    pnlVoidAchiever.Visible = false;
                }

                //if (lstPlayerInfo.Count > 0)
                //{
                //    //lblAchieverName.Text = lstPlayerInfo[0].MIDDLENAME;
                //    lblAchieverId.Text = lstPlayerInfo[0].IdentificationValue;
                //    BtnShowAchiever.Visible = true;
                //}

                //lblAchiever.Text = Convert.ToString(dal.GetEarnedAchieverEventsCount(str_UniversalPlayerID));
                //lblAchieverPoints.Text = string.Format("{0:F0}", dal.GetNextAchieverPoint(playerID));
                //BtnShowAchiever.Visible = (lblAchiever.Text != "0");

                //if (lstPlayerTierInfo.Count > 0)
                //{
                //    //lblPlayerTier.Text = lstPlayerTierInfo[0].TITLE;
                //    imgAchiever.ImageUrl = "images/" + lstPlayerTierInfo[0].TITLE + ".png";
                //}
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAchieverInfo", "PlayerDashBoardDetails", ex.Message);
            }
        }

        void ClubInfo()
        {
            try
            {
                string retainTierPoints = string.Empty, retainTierDate = string.Empty, nextTierDate = string.Empty, currency = string.Empty;
                int dataPrecision = 0;

                var pointBucketId = BucketViewCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.BucketInfo.FirstOrDefault().Id ?? 0;

                if (pointBucketId != 0 && _bucketInfoCollection != null)
                {
                    var bucketInfo = _bucketInfoCollection.FirstOrDefault(b => b.ID.Equals(pointBucketId));
                    if (bucketInfo != null)
                    {
                        dataPrecision = bucketInfo.DataPrecision;
                        currency = bucketInfo.CurrencySymbol;
                    }
                }
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                DataSet DsTierProgressInfo = PlayerDAL.GetTierProgressInfo(playerID, objSessionInfo.LoginName, Convert.ToInt64(Session["DefaultProp"]), GetUserIP(), ignoreRestriction: true);
                if (DsTierProgressInfo.Tables.Count > 0
                    && DsTierProgressInfo.Tables[0].Rows.Count > 0)
                {
                    var crntTierID = Convert.ToInt64(DsTierProgressInfo.Tables[0].Rows[0]["TierID"]);
                    imgTierImage.ImageUrl = LoadTierImageData(crntTierID);
                    imgTierImage.ToolTip = Convert.ToString(DsTierProgressInfo.Tables[0].Rows[0]["Tier"]);
                    decimal.TryParse(DsTierProgressInfo.Tables[0].Rows[0]["TierPointBalance"].ToString(), out decimal tierPointBalance);
                    lblTierPoints.Text = GetFormatedBalance(tierPointBalance, dataPrecision, currency);
                    if (DsTierProgressInfo.Tables[0].Rows[0]["Expirationdate"] != DBNull.Value)
                        retainTierDate = Convert.ToDateTime(DsTierProgressInfo.Tables[0].Rows[0]["Expirationdate"]).ToString("d");

                    decimal.TryParse(DsTierProgressInfo.Tables[0].Rows[0]["PointsToRetainTier"].ToString(), out decimal amount);
                    retainTierPoints = GetFormatedBalance(amount, dataPrecision, currency);

                    lblPointsToRetainTier.Text = (!string.IsNullOrEmpty(retainTierDate))
                           ? $"{retainTierPoints} by {retainTierDate}"
                           : $"{retainTierPoints}";

                    if (DsTierProgressInfo.Tables[0].Rows[0]["NextTierId"] != DBNull.Value)
                    {
                      if (DsTierProgressInfo.Tables[0].Rows[0]["NextTierExpiration"] != DBNull.Value)
                            nextTierDate = Convert.ToDateTime(DsTierProgressInfo.Tables[0].Rows[0]["NextTierExpiration"]).ToString("d");

                        decimal.TryParse(DsTierProgressInfo.Tables[0].Rows[0]["PointsToEarnNextTier"].ToString(), out decimal pointsToEarnNextTier);
                        var nextTierPoints = GetFormatedBalance(pointsToEarnNextTier, dataPrecision, currency);

                        lblPointsToEarnNextTier.Text = (!string.IsNullOrEmpty(nextTierDate))
                             ? $"{nextTierPoints} Points by {nextTierDate}"
                             : $"{nextTierPoints} Points";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ClubInfo", "uc_PlayerDashBoardDetails", ex.Message);
            }
        }

        void GetPlayerImage()
        {
            ShowTheFile(playerID, "P", ImgPhoto);
            ShowTheFile(playerID, "I", ImgIdentification);
        }

        void ResizrImage(byte[] byteArrayIn, string StrImgTyp)
        {
            try
            {

                using (System.Drawing.Image img = byteArrayToImage(byteArrayIn))
                {
                    int sourceWidth = img.Width;
                    int sourceHeight = img.Height;
                    int thumbHeight, thumbWidth = 0;
                    decimal ratio = decimal.Divide(sourceHeight, sourceWidth);

                    if (ratio >= 1) // Image is higher than it is wide.
                    {
                        thumbHeight = 400;
                        thumbWidth = Convert.ToInt32(decimal.Divide(sourceWidth, sourceHeight) * thumbHeight);
                    }
                    else // Image is wider than it is high.
                    {
                        thumbWidth = 300;
                        thumbHeight = Convert.ToInt32(decimal.Divide(sourceHeight, sourceWidth) * thumbWidth);
                    }

                    using (Bitmap bMap = new Bitmap(thumbWidth, thumbHeight))
                    {
                        Graphics gr = Graphics.FromImage(bMap);

                        gr.SmoothingMode = SmoothingMode.HighQuality;
                        gr.CompositingQuality = CompositingQuality.HighQuality;
                        gr.InterpolationMode = InterpolationMode.High;

                        Rectangle rectDestination = new Rectangle(0, 0, thumbWidth, thumbHeight);

                        gr.DrawImage(img, rectDestination, 0, 0, sourceWidth, sourceHeight, GraphicsUnit.Pixel);

                        byte[] ByteZoom = imageToByteArray(bMap);
                        if (StrImgTyp == "P")
                        {
                            string base64String = Convert.ToBase64String(ByteZoom, 0, ByteZoom.Length);

                            playerImage.ImageUrl = imgPlyrImage.ImageUrl = "data:image/jpeg;base64," + base64String;
                            Session["PlayerBytesZoom"] = ByteZoom;
                            playerImage.CssClass = string.Empty;
                        }
                        else if (StrImgTyp == "I")
                        {
                            Session["sessionBytesZoom"] = ByteZoom;
                            string base64String = Convert.ToBase64String(ByteZoom, 0, ByteZoom.Length);
                            playerImage.ImageUrl = imgIdentificationImg.ImageUrl = "data:image/jpeg;base64," + base64String;
                            playerImage.CssClass = string.Empty;
                            Random r = new Random();
                            int n = r.Next();
                            
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ResizrImage", "DashBoardPlayerInfo", ex.Message);
            }
        }

        void PopulateLineChart()
        {
            UltraChart1.Visible = false;

            // To Polulate Labels for CheckBoxList
            populateLabelsForCheckBoxList();
            chkBoxListParameters.DataSource = StringLabel;
            chkBoxListParameters.DataBind();

            BindBucketsForTripChart();

        }

        private void populateLabelsForCheckBoxList()
        {
            StringLabel.Add("TotalTheo");
            StringLabel.Add("Earned");
            //StringLabel.Add("Issued");
            StringLabel.Add("DaysPlayed");
            StringLabel.Add("TotalActual");
            StringLabel.Add("TierPointsEarned");
            StringLabel.Add("Redeemed");
            StringLabel.Add("TimePlayed");
        }

        private void getGraph()
        {
            try
            {
                UltraChart1.Visible = false;
                UltraChart1.Series.Clear();
                long ddlPropId = 0;
                List<BucketIds> bucketIds;

                GetSelectedParameters();


                bucketIds = GetSelectedBuckets();
                var dtBucketViews = new DataTable();
                dtBucketViews.Columns.Add("BucketViewID", typeof(long));

                if (!ddlBuckets.SelectedValue.Equals("0")
                    && int.TryParse(ddlBuckets.SelectedValue, out int bucketId))
                {
                    dtBucketViews.Rows.Add(bucketId);
                }
                else
                {
                    if (bucketIds != null) { bucketIds.ForEach(bv => { dtBucketViews.Rows.Add(bv.BucketId); }); }
                }

                var tierPointBucketViewID = BucketViewCollection.FirstOrDefault(bv => bv.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.Id ?? 0;

                if (SelectedParameters.Count > 0)
                {
                    UltraChart1.Visible = true;
                }
                DataSet dsChart = new DataSet();

                TripManager objTripManager = new TripManager();
                if (ddlProperty.SelectedValue == "")
                {
                    ddlPropId = Convert.ToInt64(Session["DefaultProp"]);
                }
                else
                {
                    ddlPropId = Convert.ToInt64(ddlProperty.SelectedValue);
                }
                playerID = Convert.ToInt64(Session["PlayerId"]);

                (DateTime dtfrom, DateTime dtto) = GetStartEndDateTime(Convert.ToInt32(ddlPreSetView.SelectedValue));
                dsChart = objTripManager.GetTripHistoryDetails(ddlPropId, playerID, dtfrom, dtto, tierPointBucketViewID, 0, dtBucketViews);


                List<int> LabelValues = new List<int>();
                List<int> LabelValuesSorted = new List<int>();

                Color[] chartColors = colors.ToArray<Color>();
                if (dsChart.Tables.Count > 0 && dsChart.Tables[0].Rows.Count > 0)
                {
                    chkBoxListParameters.Visible = true;
                    UltraChart1.Visible = true;
                    foreach (DataRow r in dsChart.Tables[0].Rows)
                    {
                        LabelValues.Add(Convert.ToInt32(r[0]));
                    }


                    LabelValuesSorted = LabelValues.Distinct().OrderBy(t => t).ToList<int>();
                    if (SelectedParameters.Count > 0)
                    {
                        foreach (string strParameter in SelectedParameters)
                        {
                            if (strParameter != "All")
                            {
                                if (dsChart.Tables.Count > 0)
                                {
                                    Infragistics.UltraChart.Resources.Appearance.NumericSeries gwElevSeries = new Infragistics.UltraChart.Resources.Appearance.NumericSeries();
                                    gwElevSeries.Key = strParameter;
                                    gwElevSeries.Label = strParameter;
                                    int rowIndex = GetRowIndex(strParameter);

                                    foreach (int Label in LabelValuesSorted)
                                    {
                                        dsChart.Tables[0].DefaultView.RowFilter = $"TripNumber=" + Label;
                                        DataView dv = dsChart.Tables[0].DefaultView;
                                        if (dv.Count > 0)
                                        {
                                            var chartValues = !string.IsNullOrEmpty(dv[0].Row[rowIndex].ToString()) ? dv[0].Row[rowIndex] : 0;
                                            if (strParameter.Equals("TierPointsEarned"))
                                            {
                                                var tierPointBucketId = BucketViewCollection?.FirstOrDefault(x => x.Id.Equals(tierPointBucketViewID))?.BucketInfo.FirstOrDefault().Id;
                                                var dataPrecision = _bucketInfoCollection.FirstOrDefault(buck => buck.ID.Equals(tierPointBucketId))?.DataPrecision ?? 0;

                                                var tierPointValues = GetFormatedBalance(Convert.ToDecimal(chartValues), dataPrecision, string.Empty);
                                                gwElevSeries.Points.Add(new Infragistics.UltraChart.Resources.Appearance.NumericDataPoint(Convert.ToInt64(tierPointValues), Convert.ToString(dv[0].Row[0]), false));
                                            }
                                            else
                                            {
                                                var points = Convert.ToInt64(Math.Round(Convert.ToDecimal(chartValues), 1));
                                                gwElevSeries.Points.Add(new Infragistics.UltraChart.Resources.Appearance.NumericDataPoint(points, Convert.ToString(dv[0].Row[0]), false));
                                            }
                                        }
                                        else
                                        {
                                            gwElevSeries.Points.Add(new Infragistics.UltraChart.Resources.Appearance.NumericDataPoint(0, Convert.ToString(Label), false));
                                        }
                                    }
                                    UltraChart1.Series.Add(gwElevSeries);
                                }
                            }

                            UltraChart1.ColorModel.ModelStyle = Infragistics.UltraChart.Shared.Styles.ColorModels.CustomLinear;
                            UltraChart1.ColorModel.CustomPalette = chartColors;

                            UltraChart1.Series.DataBind();
                            UltraChart1.Axis.Y.Extent = 40;
                            UltraChart1.Legend.Visible = true;
                            System.Drawing.Font sf = new System.Drawing.Font("Microsoft Sans Serif", 10);
                            UltraChart1.Legend.Font = sf;
                            UltraChart1.Legend.BackgroundColor = System.Drawing.Color.Transparent;
                            UltraChart1.Border.Color = System.Drawing.Color.Transparent;
                        }
                    }
                    else
                    {
                        UltraChart1.Visible = false;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowLineGraphMessage", "ShowLineGraphMessage();", true);
                    }

                }
                else
                {
                    chkBoxListParameters.Visible = false;
                    UltraChart1.Visible = false;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowLineGraphMessage", "ShowLineGraphMessage();", true);
                }
            }
            catch (Exception ex)
            {
                UltraChart1.Visible = false;
                ErrorLoggerDAL.ErrorLog("getGraph", "DashBoardPlayerInfo", ex.Message);
            }
        }

        private static int GetRowIndex(string strParameter)
        {
            var rowIndex = 0;
            switch (strParameter)
            {
                case "DaysPlayed":
                    rowIndex = 1;
                    break;

                case "TimePlayed":
                    rowIndex = 2;
                    break;

                case "TotalTheo":
                    rowIndex = 3;
                    break;

                case "TotalActual":
                    rowIndex = 4;
                    break;

                case "TierPointsEarned":
                    rowIndex = 5;
                    break;

                //case "Issued":
                //    rowIndex = 6;
                //    break;

                case "Redeemed":
                    rowIndex = 6;
                    break;

                case "Earned":
                    rowIndex = 7;
                    break;

                default:
                    break;
            }

            return rowIndex;
        }

        void GetSelectedParameters()
        {
            SelectedParameters = new List<string>();
            for (int i = 0; i < chkBoxListParameters.Items.Count; i++)
            {
                if (chkBoxListParameters.Items[i].Selected == true)
                {
                    SelectedParameters.Add(chkBoxListParameters.Items[i].Value.Replace(" ", string.Empty));

                    switch (chkBoxListParameters.Items[i].Value.Replace(" ", string.Empty))
                    {
                        case "TotalTheo":
                            colors.Add(Color.Red);
                            break;

                        case "Earned":
                            colors.Add(Color.Green);
                            break;

                        case "Issued":
                            colors.Add(Color.Orange);
                            break;

                        case "DaysPlayed":
                            colors.Add(Color.Blue);
                            break;

                        case "TotalActual":
                            colors.Add(Color.Violet);
                            break;

                        case "TierPointsEarned":
                            colors.Add(Color.Gray);
                            break;

                        case "Redeemed":
                            colors.Add(Color.Brown);
                            break;

                        case "TimePlayed":
                            colors.Add(Color.Cyan);
                            break;
                    }
                }
            }
        }

        void checkAllParameter()
        {
            for (int i = 0; i < chkBoxListParameters.Items.Count; i++)
            {
                chkBoxListParameters.Items[i].Selected = true;
            }
        }

        void unCheckAllParameter()
        {
            for (int i = 0; i < chkBoxListParameters.Items.Count; i++)
            {
                chkBoxListParameters.Items[i].Selected = false;
            }
        }

        private void HideRefreshGraphButton()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "changeDisplay", "HideRefresh();", true);
        }

        private DataSet getInterests(long playerID)
        {
            DataSet dsInterests = new DataSet();
            try
            {
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                PlayerInterestDAL objPlayerInterest = new PlayerInterestDAL();

                if (objSessionInfo.GlobalPrivilege)
                {
                    dsInterests = objPlayerInterest.GetAllPlayerInterest(playerID);

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getInterests", "ManagePlayerInterests", ex.Message);

            }
            return dsInterests;
        }

        private string LoadTierImageData(long TierID)
        {
            string base64String = "~/Images/NoImageFound.png";
            try
            {
                _tierInfoManager = new TierInfoManager();
                TierImageInfo tierImageInfo = _tierInfoManager.GetTierImageInfoByTierID(TierID);

                if (tierImageInfo == null) return base64String;
                if (tierImageInfo.BigImage == null)
                {
                    if (!string.IsNullOrEmpty(tierImageInfo.DefaultImagePath) && File.Exists(Server.MapPath(tierImageInfo.DefaultImagePath)))
                    {
                        Byte[] defaultImagebytes = File.ReadAllBytes(Server.MapPath(tierImageInfo.DefaultImagePath));
                        return string.Format("data:image/png;base64,{0}", Convert.ToBase64String(defaultImagebytes));
                    }

                    return base64String;
                }

                //Create Base64String from MemoryStream
                //Remember to add data:image/jpeg;base64
                base64String = string.Format("data:image/jpeg;base64,{0}", Convert.ToBase64String(tierImageInfo.SmallImage));
                //Add attribute "src" to asp:image control and assign base64String as its value
                //control.Attributes.Add("src", base64String);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadTierImageData", "PlayerDashBoardDetails", ex.Message);
            }
            return base64String;
        }

        #endregion

        #region Public methods

        protected void ShowTheFile(long PlayerID, string str_Type, ImageButton ImgBtn)
        {
            try
            {


                byte[] objArray = null;
                objArray = ImageUploadDAL.getImagefromDatabase(PlayerID, str_Type);

                if (objArray != null)
                {
                    if (str_Type == "P")
                    {
                        Session["PlayerBytes"] = objArray;
                        ImgBtn.ImageUrl = "~/PlayerImageHandle.ashx";
                        ResizrImage(objArray, "P");
                    }
                    else
                    {
                        Session["sessionBytes"] = objArray;
                        ImgBtn.ImageUrl = "~/ImageHandler.ashx";
                        ResizrImage(objArray, "I");
                    }
                }


            }

            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ShowTheFile", "DashBoardPlayerInfo", ex.Message);
            }

        }

        public string ImageToBase64(System.Drawing.Image image, System.Drawing.Imaging.ImageFormat format)
        {
            string base64String = "";
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    // Convert Image to byte[]
                    image.Save(ms, format);
                    byte[] imageBytes = ms.ToArray();

                    // Convert byte[] to Base64 String
                    base64String = Convert.ToBase64String(imageBytes);

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ImageToBase64", "DashBoardPlayerInfo", ex.Message);
            }
            return base64String;
        }

        public System.Drawing.Image byteArrayToImage(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            System.Drawing.Image returnImage = System.Drawing.Image.FromStream(ms);
            return returnImage;
        }

        public byte[] imageToByteArray(System.Drawing.Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            try
            {
                imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("imageToByteArray", "DashBoardPlayerInfo", ex.Message);
            }
            return ms.ToArray();
        }

        #endregion

        private string GetUserIP()
        {
            string ipList = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (!string.IsNullOrEmpty(ipList))
            {
                return ipList.Split(',')[0];
            }

            return Request.ServerVariables["REMOTE_ADDR"];
        }

        protected void btnCr_Click(object sender, EventArgs e)
        {
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchCreditInformation", "LaunchCreditInformation();", true);

            string popupHeaderTitle = "Credit";
            string pageName = "crFlagPopUp";
            string popupHeight = "386px";

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopupCustom('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','sm-md','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnPC_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "PBT Cash Account";
            string pageName = "pcFlagPopUp";
            string popupHeight = "337px";

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopupCustom('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','sm-md','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }
        
        protected void btnFO_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "Frozen Oasis Account";
            string pageName = "FoFlagPopUp";
            string popupHeight = "274px";

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnLinkAccount_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('LINKENCOREACCOUNT');", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnLinkAccount_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void btnFl_Click(object sender, EventArgs e)
        {
            if (objGroupPermission.VIEWCONFIGUREDEXCLUSIONPLAYER)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "parent.LaunchConfiguredExclusion('MasterPopUp','ViewConfigurableExclusion_Popup.aspx?Child=179&mode=view','" + Globalize(CONFIGURABLE_EXCLUSION_HEADER_KEY).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE) + str_UniversalPlayerID + "','" + str_UniversalPlayerID + "','500');", true);
            }
            else
            {
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, GlobalConstants.CONFIGURABLE_EXCLUSION, Globalize(GlobalResourceKeys.UNAUTHORIZED_ACCESS_MESSAGE_KEY));
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", method, true);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnPinLock control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPinLock_Click(object sender, EventArgs e)
        {
            try
            {
                long propertyId = Convert.ToInt64(Session[Default_Prop]);
                long playerId = Convert.ToInt64(Session[Player_Id]);
                _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
                PlayerRestriction unlockPinRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, Restrictions.UnlockPin, DateTime.Now, objGroupPermission.DAPOVERRIDE);

                if (_Deceased || Merge)
                {
                    string jsMethod = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), GlobalConstants.FUNCTIONNOTALLOWED);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, jsMethod, true);
                }
                else if (unlockPinRestricted != null && unlockPinRestricted.IsRestricted)
                {
                    string message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, unlockPinRestricted.ExclusionPlan != null ? unlockPinRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
                    message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                    string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
                }
                else
                {
                    Session["UnlockPin"] = 1;
                    string pageName = "PinEntry_Popup";
                    string popupHeaderTitle = "RESET PIN";
                    string popupHeight = POPUP_HEIGHT;
                    StringBuilder jsScriptBuilder = new StringBuilder();
                    jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}')");
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, jsScriptBuilder.ToString(), true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPinLock_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void btnMR_Click(object sender, EventArgs e)
        {
            try
            {
                string message = this.Localize(MERGE_ERROR_FLAG_MESSAGE_KEY);
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, GlobalConstants.MergeErrorFlag, message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnMA_Click(object sender, EventArgs e)
        {
            try
            {
                string popupHeaderTitle = "Mobile Account";
                string pageName = "MobileAccount";
                string popupHeight = "100px !important";

                StringBuilder jsScriptBuilder = new StringBuilder();
                jsScriptBuilder.Append($"showModelPopupCustom('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','lg-md','{popupHeight}')");

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnLt_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "Limited";
            string pageName = "LtFlagPopUp";
            string popupHeight = "280px";

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);

        }

        protected void btnAddPin_Click(object sender, EventArgs e)
        {
            try
            {
                PlayerRestriction restriction = IsExcluded(Restrictions.AddOrResetPin, propertyId, playerID, objGroupPermission.DAPOVERRIDE);
                if (restriction.IsRestricted || _Deceased || Merge || Archived)
                {
                    string message = restriction.IsRestricted ? string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, restriction.ExclusionPlan.ExclusionPlanName) : GlobalConstants.FUNCTIONNOTALLOWED;
                    message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                    string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
                }
                else
                {
                    string popupHeaderTitle = "Add Pin";
                    string pageName = "PinEntry_Popup";
                    string popupHeight = "275px";

                    StringBuilder jsScriptBuilder = new StringBuilder();
                    jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}')");

                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddPin_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void lbViewTierDetails_Click(object sender, EventArgs e)
        {
            try
            {
                if (_Deceased)
                {
                    string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), GlobalConstants.FUNCTIONNOTALLOWED);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
                }
                else if (!playerID.Equals(0) && Session["str_UniversalPlayerID"] != null
                && (Session["DisableotherFunctionsEditPatron"] == null))
                {
                    string popupHeaderTitle = TIER_SUMMARY;
                    string pageName = TIER_SUMMARY_PAGE_NAME;
                    string popupHeight = TIER_SUMMARY_POPUP_HEIGHT;

                    StringBuilder jsScriptBuilder = new StringBuilder();
                    jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}')");

                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lbViewTierDetails_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void btnResetPin_Click(object sender, EventArgs e)
        {
            PlayerRestriction restriction = IsExcluded(Restrictions.AddOrResetPin, propertyId, playerID, objGroupPermission.DAPOVERRIDE);
            if (restriction.IsRestricted || _Deceased || Merge || Archived)
            {
                string message = restriction.IsRestricted ? string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, restriction.ExclusionPlan.ExclusionPlanName) : GlobalConstants.FUNCTIONNOTALLOWED;
                message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
            }
            else
            {
                string popupHeaderTitle = "Reset Pin";
                string pageName = "PinEntry_Popup";
                string popupHeight = "297px";

                StringBuilder jsScriptBuilder = new StringBuilder();
                jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}')");

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
            }
        }

        protected void BtnEditContactInfo_Click(object sender, EventArgs e)
        {
            long propertyId = Convert.ToInt64(Session[Default_Prop]);
            long playerId = Convert.ToInt64(Session[Player_Id]);
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            string message = string.Empty;
            List<PlayerRestriction> playerRestrictions = _exclusionManager.GetPlayerRestriction(propertyId, playerId, string.Empty, new List<Restrictions>() { Restrictions.EditContactPreferences, Restrictions.EditPatronData }, DateTime.Now, objGroupPermission.DAPOVERRIDE);
            if (playerRestrictions.Any(x => x.IsRestricted))
            {
                var highPriorityPlayerRestriction = playerRestrictions.OrderBy(x => x.ExclusionPlan?.Priority).FirstOrDefault();
                string planName = highPriorityPlayerRestriction.ExclusionPlan != null ? highPriorityPlayerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty;
                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, planName).Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
            }
            else if (_Deceased || Merge || Archived)
            {
                message = GlobalConstants.FUNCTIONNOTALLOWED;
            }

            if (!string.IsNullOrWhiteSpace(message))
            {
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
            }
            else
            {
                Response.Redirect($"DashBoardContactInformation.aspx?UPlayerId={str_UniversalPlayerID}&PlayerId={playerID}");
            }

        }

        protected void btnRefreshBalanceTab_Click(object sender, EventArgs e)
        {
            PopulatePinnedBucketBalance();
            updBalanceSummary.Update();
        }

        protected void BtnViewTierHistory_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect($"DashBoardTierHistory.aspx?UPlayerId={str_UniversalPlayerID}&PlayerId={playerID}&", false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }


        private void GetPlayerPin()
        {
            #region " Player Pin " 

            PlayerPin.PlayerPin objPin = new PlayerPin.PlayerPin
            {
                ConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString(),
                PlayerID = playerID,
                EncryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey
            };
            objPin.GetPin();
            if (objPin != null)
            {
                Session[PLAYER_PIN_INFO] = objPin;
            }
            else
            {
                Session[PLAYER_PIN_INFO] = null;
            }
            #endregion
        }

        #region // Player Balances 

        private void PopulateBalances()
        {
            try
            {
                if (_bucketInfoCollection == null)
                {
                    _bucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                }

                long.TryParse(Session["DefaultProp"].ToString(), out long propertyId);
                BindBalanceSummary(propertyId);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PopulateBalances", "uc_PlayerDashBoardDetails.ascx.cs", ex.Message);
            }
        }

        private List<PopupBucketViewBalance> GetBucketBalances(bool isAwards, bool isTierAndPromo = false)
        {
            List<PopupBucketViewBalance> bucketBalanceInfo = new List<PopupBucketViewBalance>();
            try
            {
                List<BucketViewInfo> extendedBucketViewList;
                if (isTierAndPromo)
                {
                    extendedBucketViewList = BucketViewCollection
                                         ?.Where(x => x.IsActive && x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture)
                                            || x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                         )?.ToList();
                }
                else
                {
                    extendedBucketViewList = BucketViewCollection
                                         ?.Where(x => x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)
                                         )?.ToList();
                }

                if (extendedBucketViewList != null && extendedBucketViewList.Any())
                {
                    if (!isTierAndPromo)
                    {
                        validatedBucketViews = validatedBucketViews ?? ValidateBucketViews(extendedBucketViewList);
                        extendedBucketViewList = validatedBucketViews;
                    }

                    if (isAwards)
                    {
                        var tierBVId = _bucketInfoCollection.Where(x => x.IsTierPoints).Select(y => y.BucketViewInfos.Select(z => z.BucketViewId).FirstOrDefault()).FirstOrDefault();
                        extendedBucketViewList = extendedBucketViewList?.Where(eb => eb.Id != tierBVId).ToList();
                    }
                }

                #region // Get BucketView balances

                // List all bucketview and its balance
                if (extendedBucketViewList != null)
                {
                    extendedBucketViewList.ForEach(bv =>
                    {
                        if (!_bucketInfoCollection.Any(x => x.IsPointInTime && x.BucketViewInfos?.Any(y => y.BucketViewId == bv.Id) == true))
                        {
                            var popBucketViewBalance = new PopupBucketViewBalance()
                            {
                                Id = bv.Id,
                                Name = bv.DisplayName,
                            };
                            popBucketViewBalance.IsPromoBucket = (bv.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)) ? true : false;
                            popBucketViewBalance.IsTierPointBucket = (bv.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture)) ? true : false;
                            popBucketViewBalance.IsConsolidatedBucketView = bv.IsConsolidatedBucketView;
                            var (DetailViewEnabled, Balance) = GetBucketViewBalance(bv, isAwards, popBucketViewBalance.IsPromoBucket, out decimal amount);
                            popBucketViewBalance.DetailViewEnabled = DetailViewEnabled;
                            popBucketViewBalance.Balance = Balance;
                            popBucketViewBalance.Amount = amount;

                            // getting underlying buckets 
                            popBucketViewBalance.BucketBalances = new List<PopupBucketBalanceInfo>();
                            bv.BucketInfo?.ForEach(bucket =>
                            {
                                var bucketInfo = _bucketInfoCollection?.FirstOrDefault(b => b.ID.Equals(bucket.Id));
                                if (bucketInfo != null)
                                {
                                    popBucketViewBalance.BucketBalances.Add(new PopupBucketBalanceInfo()
                                    {
                                        BucketName = bucketInfo.Name,
                                        BucketBalance = GetBucketBalance(bucketInfo, isAwards),
                                    });
                                }
                            });
                            bucketBalanceInfo.Add(popBucketViewBalance);
                        }
                    });
                }

                if (!isAwards && !isTierAndPromo)
                    bucketBalanceInfo.AddRange(GetDcompBalance(_bucketInfoCollection, BucketViewCollection));

                #endregion

                if (chkIncludeZeroBalance.Checked)
                {
                    bucketBalanceInfo = bucketBalanceInfo?.OrderBy(b => b.Name).ToList();
                }
                else
                {
                    bucketBalanceInfo = bucketBalanceInfo?.Where(b => b.Amount != 0)?.OrderBy(b => b.Name).ToList();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketBalances", "uc_PlayerDashBoardDetails.ascx.cs", ex.Message);
            }
            return bucketBalanceInfo;
        }

        private Tuple<bool, string> GetBucketViewBalance(BucketViewInfo bucketView, bool isAwards, bool isPromoBucket, out decimal amount)
        {
            decimal totalBalance = 0; int primaryBucketId = 0, dataPrecision = 0;
            string currencySymbol = string.Empty;

            var linkButtonEnabled = false;
            try
            {
                if (bucketView != null && bucketView.BucketInfo.Any())
                {
                    bucketView.BucketInfo.ForEach(b =>
                    {
                        // getting primary bucketId for precision and currency
                        if (b.IsPrimaryBucket)
                        {
                            primaryBucketId = b.Id;
                        }
                        var singleBucketBalance = _playerBucketBalanceInfo?.FirstOrDefault(x => x.BucketId.Equals(b.Id));

                        if (isPromoBucket && !isAwards)
                        {
                            totalBalance += Convert.ToDecimal(singleBucketBalance?.BucketBalance);
                            totalBalance += Convert.ToDecimal(singleBucketBalance?.BucketAwardBalance);
                            totalBalance += Convert.ToDecimal(singleBucketBalance?.BucketOfferBalance);

                        }
                        else if (isAwards)
                        {
                            totalBalance += Convert.ToDecimal(singleBucketBalance?.BucketAwardBalance);
                        }
                        else
                        {
                            totalBalance += Convert.ToDecimal(singleBucketBalance?.BucketBalance);
                        }
                    });

                    linkButtonEnabled = (bucketView.IsConsolidatedBucketView && Math.Abs(totalBalance) > 0) ? true : false;
                    var primaryBucket = _bucketInfoCollection?.FirstOrDefault(b => b.ID.Equals(primaryBucketId));
                    if (primaryBucket != null)
                    {
                        dataPrecision = primaryBucket.DataPrecision;
                        currencySymbol = !string.IsNullOrEmpty(primaryBucket.CurrencySymbol) ? primaryBucket.CurrencySymbol : string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketViewBalance", "uc_PlayerDashBoardDetails.ascx.cs", ex.Message);
            }
            amount = totalBalance;
            return new Tuple<bool, string>(linkButtonEnabled, GetFormatedBalance(totalBalance, dataPrecision, currencySymbol));
        }

        private string GetBucketBalance(EBBucketInfo bucket, bool isAwards)
        {
            decimal totalBalance = 0;
            try
            {
                if (_playerBucketBalanceInfo != null && _playerBucketBalanceInfo.Any(b => b.BucketId.Equals(bucket.ID)))
                {
                    if (isAwards)
                    {
                        totalBalance = _playerBucketBalanceInfo.FirstOrDefault(bb => bb.BucketId.Equals(bucket.ID)).BucketAwardBalance;
                    }
                    else
                    {
                        totalBalance = _playerBucketBalanceInfo.FirstOrDefault(bb => bb.BucketId.Equals(bucket.ID)).BucketBalance;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketBalance", "uc_PlayerDashBoardDetails.ascx.cs", ex.Message);
            }

            return GetFormatedBalance(totalBalance, bucket.DataPrecision, bucket.CurrencySymbol);
        }

        private string GetFormatedBalance(decimal balance, int precision, string currencySymbol)
        {
            decimal value = Convert.ToDecimal(balance);
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;
            return string.Format("{0}{1}", currencySymbol, value.ToString(decimalFormat));
        }

        private void BindBalanceSummary(long propertyId)
        {
            LoggingManager.WriteInfo("uc_PlayerDashBoardDetails BindBalanceSummary start");
            var gamingDateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyGamingDate(propertyId, DateTimeOffset.Now);
            var propertyDateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propertyId);

            if (_bucketInfoCollection != null)
            {
                var pointBucketViewId = _bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.BucketViewInfos.FirstOrDefault()?.BucketViewId ?? 0;

                int pointBucketId = _bucketInfoCollection.Any(b => b.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture)) ? _bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture)).ID : 0;

                PromoBucketViewId = _bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture))?.BucketViewInfos.FirstOrDefault()?.BucketViewId ?? 0;

                var promoBucketId = _bucketInfoCollection.Any(b => b.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)) ? _bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)).ID : 0;

                var dtBucketViews = new DataTable();
                dtBucketViews.Columns.Add("BucketViewID", typeof(long));

                if (BucketViewCollection != null)
                {
                    BucketViewCollection.ForEach(bv => { dtBucketViews.Rows.Add(bv.Id); });
                }

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerEarnedTodayBalanceAsync start");
                Task<DataSet> dsEarnedToday = GetPlayerEarnedTodayBalanceAsync(playerID, propertyId, gamingDateTime, StaticGlobalInfo.objConfigInfo.TodaysTierPointEnables, promoBucketId, dtBucketViews);
                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerEarnedTodayBalanceAsync start");
                Task<List<PlayerBucketBalanceInfo>> playerBucketBalanceInfos = GetPlayerBucketBalancesAsync(playerID, propertyId, propertyDateTime, pointBucketId, promoBucketId, dtBucketViews, objGroupPermission.DAPOVERRIDE);
                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerBucketBalancesAsync start");
                _playerBucketBalanceInfo = playerBucketBalanceInfos.Result;

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPlayerBucketBalancesAsync end");

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetBucketBalances first start");
                _bucketViewBalances = GetBucketBalances(false);

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetBucketBalances second start");
                _bucketAwardBalances = GetBucketBalances(true);

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PopulatePinnedBucketBalance start");
                PopulatePinnedBucketBalance();

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PopulatePinnedBucketBalance end");
                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetBucketBalances third start");

                var tierAndPromoBalance = GetBucketBalances(false, true);


                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetBucketBalances third end");

                #region // Tier Points bucket

                liTierPoints.Visible = false;
                liTierPointsEarnedToday.Visible = false;
                if (objGroupPermission.VIEWTIERPOINTS
                    && pointBucketViewId != 0 && BucketViewCollection != null
                    && BucketViewCollection.Any(b => b.Id.Equals(pointBucketViewId)))
                {
                    TierPointsDisplay = BucketViewCollection.SingleOrDefault(b => b.Id.Equals(pointBucketViewId)).DisplayName;

                    liTierPoints.Visible = true;
                    liTierPointsEarnedToday.Visible = true;

                    if (tierAndPromoBalance != null)
                    {
                        var tierPoints = tierAndPromoBalance.SingleOrDefault(b => b.Id.Equals(pointBucketViewId));
                        if (tierPoints != null)
                        {
                            if (tierPoints.Balance.Contains("-"))
                            {
                                tierPoints.Balance = tierPoints.Balance.Replace("-", string.Empty);
                                spnTierPoints.Attributes.Add("class", "float-right badge bg-danger");
                                spnTierPoints.InnerText = $"({tierPoints.Balance})";
                            }
                            spnTierPoints.InnerText = (!Merge) ? !string.IsNullOrWhiteSpace(spnTierPoints.InnerText) && spnTierPoints.InnerText != Zero ? spnTierPoints.InnerText : tierPoints.Balance : ZERO;
                            spnPointsEarnedToday.InnerText = GetTierPointEarnToday(pointBucketId, dsEarnedToday.Result);
                            if (spnPointsEarnedToday.InnerText.Contains("-"))
                            {
                                spnPointsEarnedToday.InnerText = $"({spnPointsEarnedToday.InnerText.Replace("-", string.Empty)})";
                            }
                        }
                    }

                }


                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails Tier Points end");
                #endregion

                #region // Universal Promo bucket

                liUniversalPromo.Visible = false;
                liUniversalPromoAwards.Visible = false;
                if (objGroupPermission.VIEWPROMOBALANCES
                    && PromoBucketViewId != 0 && BucketViewCollection != null
                    && BucketViewCollection.Any(b => b.Id.Equals(PromoBucketViewId)))
                {
                    UniversalPromoDisplay = BucketViewCollection.SingleOrDefault(b => b.Id.Equals(PromoBucketViewId)).DisplayName;

                    liUniversalPromo.Visible = true;
                    liUniversalPromoAwards.Visible = true;

                    if (tierAndPromoBalance != null)
                    {
                        var universalPormo = tierAndPromoBalance.SingleOrDefault(b => b.Id.Equals(PromoBucketViewId));
                        if (universalPormo != null)
                        {
                            if (universalPormo.Balance.Contains("-"))
                            {
                                universalPormo.Balance = universalPormo.Balance.Replace("-", string.Empty);
                                spnUniversalPromo.Attributes.Add("class", "float-right badge bg-danger");
                                spnUniversalPromo.InnerText = $"({universalPormo.Balance})";
                            }
                            else
                            {
                                spnUniversalPromo.InnerText = universalPormo.Balance;
                            }
                        }
                        var (promoAwardsBalance, promoOffersBalance) = GetPromoAwardAndOfferBalance(promoBucketId, _playerBucketBalanceInfo);
                        spnUniversalPromoAwards.InnerText = promoAwardsBalance;
                        if (promoAwardsBalance.Contains("-"))
                        {
                            spnUniversalPromoAwards.InnerText = $"({promoAwardsBalance.Replace("-", string.Empty)})";
                        }

                    }

                }
                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails GetPromoAwardAndOfferBalance end");
                #endregion

                #region // Earned today bucket balance
                var dsEarnedTodayBucketsBalances = dsEarnedToday.Result;
                PopulateEarnedTodayBucketBalance(dsEarnedTodayBucketsBalances);

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails PopulateEarnedTodayBucketBalance end");
                #endregion

                #region // Oasis Comp Bucket & Bind Primary Point Bucket Balance

                BindOasisCompBucket(_playerBucketBalanceInfo, dsEarnedTodayBucketsBalances);

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails BindOasisCompBucket end");

                BindPrimaryPointBucketBalance(_playerBucketBalanceInfo, dsEarnedTodayBucketsBalances);

                LoggingManager.WriteInfo("uc_PlayerDashBoardDetails BindPrimaryPointBucketBalance end");

                #endregion
            }
        }

        private async Task<DataSet> GetPlayerEarnedTodayBalanceAsync(long playerId, long propertyId, DateTime propertyDateTime, bool isConfigValue, int promoBucketId, DataTable dtBucketViews)
        {
            var result = await Task.Run(() => PlayerDAL.GetPlayerEarnedTodayBalance(playerID, propertyId, propertyDateTime, StaticGlobalInfo.objConfigInfo.TodaysTierPointEnables, promoBucketId, dtBucketViews)).ConfigureAwait(false);
            return result;
        }

        private async Task<List<PlayerBucketBalanceInfo>> GetPlayerBucketBalancesAsync(long playerId, long propertyId, DateTime propertyDateTime, int tierBucketId, int promoBucketId, DataTable dtBucketViews, bool hasDapOverride)
        {
            var result = await Task.Run(() => PlayerDAL.GetPlayerBucketBalances(playerID, propertyId, propertyDateTime, tierBucketId, promoBucketId, dtBucketViews, objGroupPermission.DAPOVERRIDE)).ConfigureAwait(false);
            return result;
        }

        private string GetTierPointEarnToday(int tierPointBucketId, DataSet dsEarnedTodayBalances)
        {
            decimal pointBalance = 0; int precision = 0; string currencySymbol = string.Empty;
            var bucktInfo = _bucketInfoCollection.SingleOrDefault(b => b.ID.Equals(tierPointBucketId));
            if (bucktInfo != null)
            {
                currencySymbol = bucktInfo.CurrencySymbol;
                precision = bucktInfo.DataPrecision;
            }

            if (!Merge
                && tierPointBucketId != 0
                && dsEarnedTodayBalances != null
                && dsEarnedTodayBalances.Tables.Count > 0)
            {

                var pointRow = dsEarnedTodayBalances.Tables[0].AsEnumerable().SingleOrDefault(row => row.Field<Int16>("BucketID") == tierPointBucketId);

                pointBalance = pointRow != null ? Convert.ToDecimal(pointRow["BucketAmount"]) : 0;
            }

            return GetFormatedBalance(pointBalance, precision, currencySymbol);
        }

        private string GetPromoEarnToday(int promoBucketId, DataSet dsEarnedTodayBalances)
        {
            decimal promoBalance = 0; int precision = 0; string currencySymbol = string.Empty;
            var bucktInfo = _bucketInfoCollection.SingleOrDefault(b => b.ID.Equals(promoBucketId));
            if (bucktInfo != null)
            {
                currencySymbol = bucktInfo.CurrencySymbol;
                precision = bucktInfo.DataPrecision;
            }

            if (promoBucketId != 0
                && dsEarnedTodayBalances != null
                && dsEarnedTodayBalances.Tables.Count > 0)
            {
                var promoRow = dsEarnedTodayBalances.Tables[0].AsEnumerable().SingleOrDefault(row => row.Field<Int16>("BucketID") == promoBucketId);
                promoBalance = promoRow != null ? Convert.ToDecimal(promoRow["BucketAmount"]) : 0;
            }
            return GetFormatedBalance(promoBalance, precision, currencySymbol);
        }

        private (string, string) GetPromoAwardAndOfferBalance(int promoBucketId, List<PlayerBucketBalanceInfo> playerBucketBalanceInfos)
        {
            decimal promoAwardBalance = 0, promoOfferBalance = 0; int precision = 0; string currencySymbol = string.Empty;
            var bucktInfo = _bucketInfoCollection.SingleOrDefault(b => b.ID.Equals(promoBucketId));
            if (bucktInfo != null)
            {
                currencySymbol = bucktInfo.CurrencySymbol;
                precision = bucktInfo.DataPrecision;
            }

            if (promoBucketId != 0
                && playerBucketBalanceInfos.Any())
            {
                var promoBalance = _playerBucketBalanceInfo.SingleOrDefault(pb => pb.BucketId.Equals(promoBucketId));
                promoAwardBalance = (promoBalance != null) ? promoBalance.BucketAwardBalance : 0;
                promoOfferBalance = (promoBalance != null) ? promoBalance.BucketOfferBalance : 0;
            }

            return (GetFormatedBalance(promoAwardBalance, precision, currencySymbol), GetFormatedBalance(promoOfferBalance, precision, currencySymbol));
        }

        private void PopulatePinnedBucketBalance()
        {
            if (_pinnedBucketViews != null)
            {
                _pinnedBucketViews.ForEach(bvId =>
                {
                    var balances = _bucketViewBalances.Where(bv => bv.Id.Equals(bvId));
                    if (balances != null && !_pinnedBucketViewBalances.Any(p => p.Id.Equals(bvId)))
                    {
                        _pinnedBucketViewBalances.AddRange(balances);
                    }
                });

                if (_pinnedBucketViewBalances != null)
                {
                    if (chkIncludeZeroBalance.Checked)
                    {
                        _pinnedBucketViewBalances = _pinnedBucketViewBalances.OrderBy(o => o.Name).ToList();
                    }
                    else
                    {
                        _pinnedBucketViewBalances = _pinnedBucketViewBalances.Where(b => b.Amount > 0).OrderBy(o => o.Name).ToList();
                    }
                }
            }
        }

        private List<BucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<BucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<EBBucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });
            extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);
            var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithValidBuckets.Where(x => x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                var validBucketInfo = new List<BucketViewBucketInfo>();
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

                    if (dictBucketStatus[y.Id])
                    {
                        validBucketInfo.Add(y);
                    }
                });
                if (validBucketInfo.Any())
                {
                    x.BucketInfo = validBucketInfo;
                }
            });


            var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();


            defaultbucketviews.AddRange(consolidatedBucketViews);
            defaultbucketviews.ForEach(x =>
            {
                int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                if (!dictBucketViewIsCompMapping.ContainsKey(x.Id))
                {
                    bool isCompbucket = info != null && info.IsCompBucket;
                    dictBucketViewIsCompMapping.Add(x.Id, isCompbucket);
                }
            });

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = extendedBucketViewList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            Session["DefaultBucketView"] = defaultbucketviews;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }
            var bucketStatuses = new[] { BucketStatus.Active, BucketStatus.Started };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        private List<PopupBucketViewBalance> GetDcompBalance(List<EBBucketInfo> bucketInfoCollection, List<BucketViewInfo> bucketViewCollection)
        {
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            var list = new List<BucketViewInfo>();
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });

            var bucketViewsWithActiveBuckets = bucketViewCollection.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();

            List<EBBucketInfo> bucketsList = (from m in bucketInfoCollection
                                              where m.IsPointInTime && m.IsActive
                                              select m).ToList();
            List<BucketViewInfo> extendedBucketViewList = bucketViewsWithActiveBuckets.Where(x => x.IsActive).ToList();

            extendedBucketViewList.ForEach(item =>
            {
                if (bucketsList.Exists(x => x.BucketViewInfos?.Any(y => y.BucketViewId == item.Id) == true) && item.IsDefaultBucketView)
                {
                    list.Add(item);
                }
            });

            list = list?.OrderBy(x => x.Name).ToList();
            var bucketViewIds = string.Join(",", list.Select(x => x.Id));

            long defaultPropertyId = 0;
            if (Session[GlobalConstants.DEFAULTPROP] != null)
                long.TryParse(Session[GlobalConstants.DEFAULTPROP].ToString(), out defaultPropertyId);
            List<DcompBalance> dcompBalances = string.IsNullOrEmpty(bucketViewIds) ? new List<DcompBalance>() : BucketApiHandler.ApiAccess.GetDcompBalance(Convert.ToInt64(Session[GlobalConstants.PLAYER_ID]), defaultPropertyId.ToString(), bucketViewIds);
            var balances = new List<PopupBucketViewBalance>();
            balances.AddRange(
                  (from dcompBalance in dcompBalances
                   where dcompBalance.PropertyId == defaultPropertyId
                   select new PopupBucketViewBalance()
                   {
                       Id = dcompBalance.BucketViewId,
                       DetailViewEnabled = false,
                       Balance = GetFormatedBalance((decimal)dcompBalance.Balance,
                                                    bucketsList.FirstOrDefault(x => x.BucketViewInfos?.
                                                    Any(y => y.BucketViewId == dcompBalance.BucketViewId) == true).DataPrecision,
                                                    bucketsList.FirstOrDefault(x => x.BucketViewInfos?.
                                                    Any(y => y.BucketViewId == dcompBalance.BucketViewId) == true).CurrencySymbol?.ToString() ?? string.Empty),
                       Amount = (decimal)dcompBalance.Balance,
                       IsFrozen = false,
                       Name = dcompBalance.DisplayName,
                       IsDcompBucket = true

                   }).ToList());

            return balances;
        }

        private void PopulateEarnedTodayBucketBalance(DataSet earnedTodayBucketsBalances)
        {
            List<PopupBucketViewBalance> bucketBalanceInfo = new List<PopupBucketViewBalance>();

            List<BucketViewInfo> extendedBucketViewList = BucketViewCollection
                                         ?.Where(x => x.IsActive
                                         && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)
                                         )?.ToList();

            validatedBucketViews = validatedBucketViews ?? ValidateBucketViews(extendedBucketViewList);
            extendedBucketViewList = validatedBucketViews;

            if (extendedBucketViewList.Any())
            {
                extendedBucketViewList.ForEach(bv =>
                {
                    if (!_bucketInfoCollection.Any(x => x.IsPointInTime && x.BucketViewInfos?.Any(y => y.BucketViewId == bv.Id) == true))
                    {
                        var popBucketViewBalance = new PopupBucketViewBalance()
                        {
                            Id = bv.Id,
                            Name = bv.DisplayName,
                            IsPromoBucket = bv.Name.Equals(SeededBucket_UniversalPoints, StringComparison.InvariantCulture),
                            IsTierPointBucket = bv.Name.Equals(SeededBucket_TierPoints, StringComparison.InvariantCulture)
                        };
                        popBucketViewBalance.Balance = GetEarnedBucketViewBalance(bv, earnedTodayBucketsBalances, out decimal amount);
                        popBucketViewBalance.Amount = amount;
                        popBucketViewBalance.IsConsolidatedBucketView = bv.IsConsolidatedBucketView;

                        // getting underlying buckets 
                        popBucketViewBalance.BucketBalances = new List<PopupBucketBalanceInfo>();
                        bv.BucketInfo?.ForEach(bucket =>
                        {
                            var bucketInfo = _bucketInfoCollection?.FirstOrDefault(b => b.ID.Equals(bucket.Id));
                            if (bucketInfo != null)
                            {
                                popBucketViewBalance.BucketBalances.Add(new PopupBucketBalanceInfo()
                                {
                                    BucketName = bucketInfo.Name,
                                    BucketBalance = GetEarnTodayBucketBalance(bucketInfo, earnedTodayBucketsBalances),
                                });
                            }
                        });
                        bucketBalanceInfo.Add(popBucketViewBalance);
                    }
                });

                _earnedTodayBucketBalances = bucketBalanceInfo.Where(b => b.Amount > 0)?.OrderBy(o => o.Name).ToList();
            }
        }

        private string GetEarnedBucketViewBalance(BucketViewInfo bucketView, DataSet dsEarnedTodayBalances, out decimal amount)
        {
            decimal totalBalance = 0; int primaryBucketId = 0, dataPrecision = 0;
            string currencySymbol = string.Empty;
            try
            {
                if (bucketView != null && bucketView.BucketInfo.Any())
                {
                    bucketView.BucketInfo.ForEach(b =>
                    {
                        // getting primary bucketId for precision and currency
                        if (b.IsPrimaryBucket) { primaryBucketId = b.Id; }
                        var selectedRow = dsEarnedTodayBalances.Tables[0].AsEnumerable().SingleOrDefault(row => row.Field<Int16>("BucketID") == b.Id);
                        totalBalance += (selectedRow != null ? Convert.ToDecimal(selectedRow["BucketAmount"]) : 0);
                    });

                    var primaryBucket = _bucketInfoCollection?.FirstOrDefault(b => b.ID.Equals(primaryBucketId));
                    if (primaryBucket != null)
                    {
                        dataPrecision = primaryBucket.DataPrecision;
                        currencySymbol = !string.IsNullOrEmpty(primaryBucket.CurrencySymbol) ? primaryBucket.CurrencySymbol : string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEarnedBucketViewBalance", "uc_PlayerDashBoardDetails.ascx.cs", ex.Message);
            }
            amount = totalBalance;
            return GetFormatedBalance(totalBalance, dataPrecision, currencySymbol);
        }

        private string GetEarnTodayBucketBalance(EBBucketInfo bucket, DataSet dsEarnedTodayBalances)
        {
            decimal totalBalance = 0;
            try
            {
                var selectedRow = dsEarnedTodayBalances.Tables[0].AsEnumerable().SingleOrDefault(row => row.Field<Int16>("BucketID") == bucket.ID);
                totalBalance = (selectedRow != null ? Convert.ToDecimal(selectedRow["BucketAmount"]) : 0);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEarnTodayBucketBalance", "uc_PlayerDashBoardDetails.ascx.cs", ex.Message);
            }

            return GetFormatedBalance(totalBalance, bucket.DataPrecision, bucket.CurrencySymbol);
        }

        #endregion

        private void EnableDisablePinLockControl()
        {
            btnPinLock.Visible = (playerID > 0) && objPlayerManager.IsPlayerPinLocked(playerID);
            if (objGroupPermission.PINRESET)
            {
                btnPinLock.Enabled = true;
            }
            else
            {
                btnPinLock.BackColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
                btnPinLock.Enabled = false;
            }
        }

        private PlayerRestriction IsExcluded(Restrictions restriction, long propertyId, long playerId, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestriction = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestriction != null ? playerRestriction : new PlayerRestriction() { IsRestricted = false };
        }

        private void BindBucketsForTripChart()
        {
            List<BucketViewInfo> lstValidBucketViews = new List<BucketViewInfo>();

            List<BucketViewInfo> extendedBucketViewList = BucketViewCollection
                                           ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                           !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                           !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                           && x.IsActive
                                           )?.ToList();

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                lstValidBucketViews = ValidateBucketViews(extendedBucketViewList).OrderBy(x => x.DisplayName).ToList();
                lstValidBucketViews.Insert(0, (new BucketViewInfo() { DisplayName = "---Select Bucket---", Id = 0 }));
                ddlBuckets.DataSource = lstValidBucketViews;
                ddlBuckets.DataTextField = "DisplayName";
                ddlBuckets.DataValueField = "Id";
                ddlBuckets.DataBind();
            }
        }

        private List<BucketIds> GetSelectedBuckets()
        {
            List<BucketIds> selectedBuckets = new List<BucketIds>();

            List<BucketViewInfo> extendedBucketViewList = BucketViewCollection
                                          ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                          !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                          !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                          && x.IsActive
                                          )?.ToList();

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                var lstValidBucketViews = ValidateBucketViews(extendedBucketViewList);

                if (lstValidBucketViews.Any())
                {
                    lstValidBucketViews.ForEach(bv =>
                    {

                        selectedBuckets.Add(new BucketIds() { BucketId = bv.Id });

                    });
                }
            }
            return selectedBuckets;
        }

        private void BindDateRange()
        {
            var dataSource = Enum.GetValues(typeof(DateFilter))
                                                    .Cast<DateFilter>()
                                                    .ToDictionary(i => (int)i, i => string.Concat(i.ToString().Select(x => Char.IsUpper(x) ? " " + x : x.ToString())));

            ddlPreSetView.DataSource = dataSource;
            ddlPreSetView.DataTextField = "Value";
            ddlPreSetView.DataValueField = "Key";
            ddlPreSetView.DataBind();
            ddlPreSetView.SelectedValue = Convert.ToString((int)DateFilter.LTD);
        }

        private (DateTime, DateTime) GetStartEndDateTime(int selectedValue)
        {
            DateTime startDate, endDate = DateTime.Now;
            startDate = new DateTime(1900, 1, 1);

            switch (selectedValue)
            {
                case (int)DateFilter.PastMonth:
                    startDate = DateTime.Now.AddMonths(-1);
                    break;
                case (int)DateFilter.PastTwoMonths:
                    startDate = DateTime.Now.AddMonths(-2);
                    break;
                case (int)DateFilter.PastThreeMonths:
                    startDate = DateTime.Now.AddMonths(-3);
                    break;
                case (int)DateFilter.PastSixMonths:
                    startDate = DateTime.Now.AddMonths(-6);
                    break;
                case (int)DateFilter.PastYear:
                    startDate = DateTime.Now.AddYears(-1);
                    break;
                case (int)DateFilter.PastTwoYear:
                    startDate = DateTime.Now.AddYears(-2);
                    break;
                case (int)DateFilter.YTD:
                    int year = DateTime.Now.Year;
                    startDate = new DateTime(year, 1, 1);
                    break;
                case (int)DateFilter.Custom:
                    startDate = !string.IsNullOrEmpty(txtfrom.Text) ? Convert.ToDateTime(txtfrom.Text) : startDate;
                    endDate = !string.IsNullOrEmpty(txtfrom.Text) ? Convert.ToDateTime(txtTo.Text) : endDate;
                    break;
                case (int)DateFilter.MTD:
                    var now = DateTime.Now;
                    startDate = new DateTime(now.Year, now.Month, 1);
                    break;
                default:
                    endDate = DateTime.Now;
                    break;


            }

            return (startDate, endDate);
        }

        private void BindOasisCompBucket(List<PlayerBucketBalanceInfo> playerBucketBalanceInfo, DataSet dsEarnedTodayBucketsBalances)
        {
            liCompBucket.Visible = false;
            liCompBucketEarnedToday.Visible = false;
            liCompBucketAwards.Visible = false;

            var compBucketview = BucketViewCollection.FirstOrDefault(x => x.IsComp);
            if (compBucketview != null && objGroupPermission.VIEWCOMPS)
            {
                OasisCompBucketName = compBucketview?.DisplayName ?? string.Empty;
                liCompBucket.Visible = true;
                liCompBucketEarnedToday.Visible = true;
                liCompBucketAwards.Visible = true;

                if (compBucketview.IsConsolidatedBucketView) GetPointBucketBalance(playerBucketBalanceInfo, compBucketview, true);
                (int primaryBucketId, decimal totalAmount, decimal earnedTodayAmount, decimal awardAmount) = GetPointBucketViewBalance(playerBucketBalanceInfo, dsEarnedTodayBucketsBalances, compBucketview);

                var bucketInfo = _bucketInfoCollection.SingleOrDefault(b => b.ID == primaryBucketId);
                spnOasisCompBucket.InnerText = GetFormatedBalance(totalAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                if (spnOasisCompBucket.InnerText.Contains("-"))
                {
                    spnOasisCompBucket.InnerText = $"({spnOasisCompBucket.InnerText.Replace("-", string.Empty)})";
                    spnOasisCompBucket.Attributes.Add("class", "float-right badge bg-danger");
                }

                spnOasisCompBucketAwards.InnerText = GetFormatedBalance(awardAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                if (spnOasisCompBucketAwards.InnerText.Contains("-"))
                {
                    spnOasisCompBucketAwards.InnerText = $"({spnOasisCompBucketAwards.InnerText.Replace("-", string.Empty)})";
                    spnOasisCompBucketAwards.Attributes.Add("class", "float-right badge bg-danger");
                }

                spnOasisCompBucketEarnToday.InnerText = GetFormatedBalance(earnedTodayAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                if (spnOasisCompBucketEarnToday.InnerText.Contains("-"))
                {
                    spnOasisCompBucketEarnToday.InnerText = $"({spnOasisCompBucketEarnToday.InnerText.Replace("-", string.Empty)})";
                    spnOasisCompBucketEarnToday.Attributes.Add("class", "float-right badge bg-danger");
                }

            }
        }

        private void BindPrimaryPointBucketBalance(List<PlayerBucketBalanceInfo> playerBucketBalanceInfo, DataSet dsEarnedTodayBucketsBalances)
        {
            BucketViewInfo pointBucketViews = null;
            var downloadablePrimaryBucketView = BucketViewCollection.SingleOrDefault(x => x.IsDownloadable);

            if (downloadablePrimaryBucketView != null
                && downloadablePrimaryBucketView.BucketInfo.Count() == 1)
            {
                // get default bucketview 
                var bucketId = downloadablePrimaryBucketView.BucketInfo.FirstOrDefault().Id;
                pointBucketViews = BucketViewCollection.SingleOrDefault(bv => bv.IsDefaultBucketView && bv.BucketInfo.Any(b => b.Id == bucketId));
            }
            else
            {
                // getting primary point bucketview
                if (downloadablePrimaryBucketView != null)
                {
                    if (downloadablePrimaryBucketView.PrimaryBucketViewId == null)
                    {
                        pointBucketViews = BucketViewCollection.SingleOrDefault(bv => bv.Id == downloadablePrimaryBucketView.Id);
                    }
                    else
                    {
                        pointBucketViews = BucketViewCollection.SingleOrDefault(bv => bv.Id == downloadablePrimaryBucketView.PrimaryBucketViewId);
                    }
                }
            }

            liPrimaryPoint.Visible = false;
            liPrimaryPointToday.Visible = false;
            liPrimaryPointAward.Visible = false;
            if (pointBucketViews != null)
            {
                liPrimaryPoint.Visible = true;
                liPrimaryPointToday.Visible = true;
                liPrimaryPointAward.Visible = true;
                PrimaryPointBucketName = pointBucketViews.DisplayName;

                if (pointBucketViews.IsConsolidatedBucketView) GetPointBucketBalance(playerBucketBalanceInfo, pointBucketViews, false);
                (int primaryBucketId, decimal totalAmount, decimal earnedTodayAmount, decimal awardAmount) = GetPointBucketViewBalance(playerBucketBalanceInfo, dsEarnedTodayBucketsBalances, pointBucketViews);

                var bucketInfo = _bucketInfoCollection.SingleOrDefault(b => b.ID == primaryBucketId);
                spnPrimaryPoint.InnerText = GetFormatedBalance(totalAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                if (spnPrimaryPoint.InnerText.Contains("-"))
                {
                    spnPrimaryPoint.InnerText = $"({spnPrimaryPoint.InnerText.Replace("-", string.Empty)})";
                    spnPrimaryPoint.Attributes.Add("class", "float-right badge bg-danger");
                }

                spnPrimaryPointAward.InnerText = GetFormatedBalance(awardAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                if (spnPrimaryPointAward.InnerText.Contains("-"))
                {
                    spnPrimaryPointAward.InnerText = $"({spnPrimaryPointAward.InnerText.Replace("-", string.Empty)})";
                    spnPrimaryPointAward.Attributes.Add("class", "float-right badge bg-danger");
                }

                spnPrimaryPointToday.InnerText = GetFormatedBalance(earnedTodayAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                if (spnPrimaryPointToday.InnerText.Contains("-"))
                {
                    spnPrimaryPointToday.InnerText = $"({spnPrimaryPointToday.InnerText.Replace("-", string.Empty)})";
                    spnPrimaryPointToday.Attributes.Add("class", "float-right badge bg-danger");
                }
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

                    var pointRow = dsEarnedTodayBucketsBalances.Tables[0].AsEnumerable().SingleOrDefault(row => row.Field<Int16>("BucketID") == bucket.Id);
                    earnedTodayAmount += pointRow != null ? Convert.ToDecimal(pointRow["BucketAmount"]) : 0;
                }
            }

            return (primaryBucketId, totalAmount, earnedTodayAmount, awardAmount);
        }

        protected void btnTripData_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "Trip Data";
            string pageName = "TripData";
            string popupHeight = TIER_SUMMARY_POPUP_HEIGHT;

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','lg','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnComparisionPeriod_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = Localize("CAMPARISON_PERIOD");
            string pageName = "ComparisionPeriods";
            string popupHeight = TIER_SUMMARY_POPUP_HEIGHT;

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','lg','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }


        protected void lnkReissueCard_Click(object sender, EventArgs e)
        {
            try
            {
                PlayerRestriction restriction = IsExcluded(Restrictions.PrintCards, propertyId, playerID, objGroupPermission.DAPOVERRIDE);
                if (restriction.IsRestricted || _Deceased || Merge || Archived)
                {
                    string message = restriction.IsRestricted ? string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, restriction.ExclusionPlan.ExclusionPlanName) : GlobalConstants.FUNCTIONNOTALLOWED;
                    message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                    string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, method, true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                    StringBuilder jsScriptBuilder = new StringBuilder();
                    jsScriptBuilder.Append($"showModelPopup('Reissue Card', 'SelectPrintCardNumber_Popup.aspx?Child={0}&Action=ReissueCard&PlayerId={playerID}','','','','265px')");
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkReissueCard_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void chkIncludeZeroBalance_CheckedChanged(object sender, EventArgs e)
        {
            PopulateBalances();
            updBalanceSummary.Update();
        }

        protected void repeaterPlayerGroups_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
            {
                if (!objGroupPermission.VIEWGROUPMANAGEMENT)
                {
                    LinkButton lnkGroupName = (LinkButton)e.Item.FindControl("lnkGroupName");
                    lnkGroupName.Enabled = false;
                    lnkGroupName.CssClass = string.Empty;
                    lnkGroupName.Style.Add(HtmlTextWriterStyle.Cursor, "default");
                }
            }
        }

        protected void repeaterPlayerGroups_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(e.CommandArgument.ToString()))
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divPlayerGroupsModelPopup');", true);
                Session["GroupMasterId"] = e.CommandArgument.ToString();
                Response.Redirect("ManageGroupDefinition.aspx?tab=1");
            }
        }

        protected void btnTA_Click(object sender, EventArgs e)
        {
           try {
                string popupHeaderTitle = "Transaction Archiving";
                string pageName = "TransactionArchiving";
                string popupHeight = "100px !important";

                StringBuilder jsScriptBuilder = new StringBuilder();
                jsScriptBuilder.Append($"showModelPopupCustom('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','lg-md','{popupHeight}')");

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        protected void btnLoadTripHistory_Click(object sender, EventArgs e)
        {
            // Load trip history only when the Trip Details tab is clicked.
            if (ucUserSeletedGraph != null)
            {
                ucUserSeletedGraph.LoadTrips();
            }
        }

        protected void btnRefreshTripSummary_Click(object sender, EventArgs e)
        {
            UcTripSummaryView.RefreshTripSummary();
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

                    var balance = GetFormatedBalance(totalAmount, bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                    if (balance.Contains("-")) { balance = $"({balance.Replace("-", string.Empty)})"; }

                    resultset.Add(new PopupBucketBalanceInfo()
                    {
                        BucketName = bucketInfo.Name,
                        BucketBalance = balance
                    });
                }

                if (isCompOnOasis)
                {
                    _compOnOasisSubBuckets = resultset;
                }
                else
                {
                    _primaryPointsSubBuckets = resultset;
                }
            }

        }

    }
}
