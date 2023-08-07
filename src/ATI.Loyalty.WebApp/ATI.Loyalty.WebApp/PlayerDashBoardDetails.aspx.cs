using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.DAL;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using static System.Reflection.MethodBase;
using EProperty = Entity.Property;
using FrozenBucket = Ati.Buckets.Models.BO.Transactions.PlayerFrozenBucket;
using BUSINESS.Utility;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerDashBoardDetails : BasePage
    {
        #region Fields

        PlayerManager objPlayerManager = new PlayerManager();        
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;
        long playerID = 0, _lnPropId;
        bool _printStatus = false;
        bool _DapIconVisibility = false;
        bool _PropertyDapIconVisibility = false;
        bool _isPlayerExcluded = false;
        IExclusionManager _exclusionManager;

        private List<PlayerInfo> lstPlayerPhoneInfo = null;
        private List<PlayerInfo> lstPlayerInfo = null;
        private DataSet DsTierProgressInfo = null;
        private DataSet BucketBalance = null;
        private List<BucketPromoBalanceDataStore> BucketBalancePromo = new List<BucketPromoBalanceDataStore>();
        List<Color> colors = new List<Color>();
        List<string> StringLabel = new List<string>();
        List<string> SelectedParameters = null;

        bool RetrieveCompBalanceLocally = StaticGlobalInfo.objConfigInfo.RetrieveCompBalanceLocally;
        ConfigDetailsManager _configDetailsManager = new ConfigDetailsManager();
        TierInfoManager _tierInfoManager;
        readonly PlayerHostDetailDAL _hostDetailDal = new PlayerHostDetailDAL();
        string PieChartTitle = "Theo Win By Property";
        string str_UniversalPlayerID = String.Empty;
        CompManager _compManager = new CompManager();
        private const int NINE_DIGIT_PLAYERID = 9;
        private const string CONFIGURABLE_EXCLUSION_HEADER_KEY = "ConfigurableExclusionHeader";
        private const string SINGLE_QUOTE = "'";
        private const string REPLACE_SINGLE_QUOTE = "\\'";
        private ExclusionManagementManager _manager;
        #endregion

        #region Constants
        /// <summary>
        /// The player dashboard
        /// </summary>
        private const string PLAYER_DASHBOARD = "PlayerDashBoard";
        /// <summary>
        /// The user session data
        /// </summary>
        private const string USER_SESSION_DATA = "UserSessionData";
        /// <summary>
        /// The login page
        /// </summary>
        private const string LOGIN_PAGE = "Login.aspx";
        /// <summary>
        /// The group permissions
        /// </summary>
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        /// <summary>
        /// The universal player identifier
        /// </summary>
        private const string UNIVERSAL_PLAYER_ID = "str_UniversalPlayerID";
        /// <summary>
        /// The player identifier
        /// </summary>
        private const string PLAYER_ID = "PlayerId";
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
        /// The Loyalty core connection string
        /// </summary>
        private const string LOYALTY_CONNECTION_STRING = "LoyaltyConnString";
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
        /// The Rewards active configuration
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
        /// The default property
        /// </summary>
        private const string DEFAULT_PROP = "DefaultProp";
        /// <summary>
        /// The yes
        /// </summary>
        private const string YES = "Y";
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
        #endregion

        private List<BucketViewInfo> BucketViewCollection => GetBucketViewInfo();

        private List<EProperty> Properties => GetProperties();

        private readonly BucketPermissionDal _bucketPermissionDal = new BucketPermissionDal(LoggingManagerSerilog.Log);


        #region Events

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            Session[PLAYER_DASHBOARD] = null;
            Session["UnlockPin"] = null;

            if (Session[USER_SESSION_DATA] == null)
                Response.Redirect(LOGIN_PAGE);

            if (Session[GROUP_PERMISSIONS] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
                objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
            }
            else
            {
                Response.Redirect(LOGIN_PAGE);
            }

            str_UniversalPlayerID = Convert.ToString(Session[UNIVERSAL_PLAYER_ID]);
            hidEnrollID.Value = str_UniversalPlayerID.Substring(0, 2) + " " + str_UniversalPlayerID.Substring(2);
            playerID = Convert.ToInt64(Session[PLAYER_ID]);

            if ((string)Session[ENROLL_COMMAND] == PRINT_COMMAND)
            {
                Session[ENROLL_COMMAND] = String.Empty;
                const string printscript = PRINT_CARD_METHOD;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), PRINT_CARD_ENROLL_SCRIPT, printscript, true);
            }

            lstPlayerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID.Trim());
            if (objGroupPermission.DATADISPLAYVIEW || objGroupPermission.DATADISPLAYCUSTOMVIEW)
            {
                trUserSelectedData.Visible = true;
                trTripHistoryGraph.Visible = false;
                trTripHistoryGraphHeader.Visible = false;
            }
            else
            {
                trUserSelectedData.Visible = false;
                trTripHistoryGraph.Visible = true;
                trTripHistoryGraphHeader.Visible = true;
            }

            if (Session["username"] != null
                && Session["DefaultProp"] != null
                && Convert.ToString(Session["str_UniversalPlayerID"]) != Convert.ToString(Session["LastLoggedPlayer"]))
            {
                PlayerAccessLogDAL.InsertPlayerAccessLog(Convert.ToString(Session["username"]),
                    Convert.ToInt64(Session["DefaultProp"]),
                    Convert.ToString(Session["str_UniversalPlayerID"]));
                Session["LastLoggedPlayer"] = Session["str_UniversalPlayerID"];
            }

            long propertyId = Convert.ToInt64(Session[Default_Prop]);
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);

            if (!IsPostBack)
            {
                String connString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                lstPlayerPhoneInfo = null;
                DsTierProgressInfo = null;
                _printStatus = false;
                BucketBalance = null;
                try
                {
                    StringBuilder sbPropPlay = (StringBuilder)Session[LOGIN_PROPERTIES];
                    PropertyPlayManager ObjMgr = new PropertyPlayManager();

                    SessionInfo objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                    lstPlayerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID.Trim());
                    Session[MERGE_PLAYER] = false;

                    if (lstPlayerInfo.Count > 0)
                    {
                        ViewState[PLAYER_NAME] = Convert.ToString(lstPlayerInfo[0].MIDDLENAME);
                        lblPlayerName.Text = lstPlayerInfo[0].MIDDLENAME;
                        ConfigurationBLL bll = new ConfigurationBLL();
                        List<UC_X_Property> propList = bll.GetAnyProperties(PropertyID: lstPlayerInfo[0].EnrollmentPropertyId);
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
                        //Display 9 Digit External ID
                        if (!string.IsNullOrEmpty(lstPlayerInfo[0].NineDigitExternalID) && Convert.ToBoolean(Session["ViewNineDigitExternalID"]))
                        {
                            lblPlayerId.Text += "\n" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                                                        + lstPlayerInfo[0].NineDigitExternalID;
                        }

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
                        if (lstPlayerInfo[0].IsCredit)
                            btnCr.Visible = true;
                        else
                            btnCr.Visible = false;

                        if (lstPlayerInfo[0].IsLimited)
                            btnLt.Visible = true;
                        else
                            btnLt.Visible = false;

                        hiPropertyId.Value = lstPlayerInfo[0].EnrollmentPropertyId.ToString();
                    }

                    btnIssueComp.Enabled = true;
                    btnIssueComp.Visible = true;
                    btnIssueCompInactive.Visible = false;
                    btnMerge1.Visible = false;

                    ConfigInfo ObjConfigInfo = ConfigDetailsDAL.Get(REWARDS_ACTIVE_CONFIG);
                    if (ObjConfigInfo.FLEXACTIVE != YES || !objGroupPermission.VIEWPATRONACHIEVER)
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

                    if (!ObjMgr.ValidatePropertyConfig(sbPropPlay.ToString(), playerID, objGroupPermission.FNISSUECOMPEARNING.ToString()))
                    {
                        btnIssueComp.Visible = false;
                        btnIssueCompInactive.Visible = true;
                    }

                    int _intplayerID = Convert.ToInt32(Session[PLAYER_ID]);

                    string eplayerID = string.Empty;
                    eplayerID = Session["str_UniversalPlayerID"].ToString();
                    _manager = new ExclusionManagementManager();

                    DateTime clientTime = DateTime.Now;
                    if (Session["TimeZone"] != null)
                    {
                        TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById(Session["TimeZone"].ToString());
                        clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
                    }
                        
                    List<PlayerExclusionFlagStatus> status = _manager.GetPatronExclusionsPlanStatus(_intplayerID, clientTime);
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

                    _Deceased = objPlayerManager.PlayerDeceased(_intplayerID);
                    _TempPlayer = objPlayerManager.IsTempPlayer(_intplayerID);

                    PlayerDAL ObjPlayerInfo = new PlayerDAL();
                    List<PlayerInfo> lstPlayerTierInfo = new List<PlayerInfo>();
                    lstPlayerTierInfo = PlayerDAL.getPlayerTierInfo(str_UniversalPlayerID.Trim());
                    if (lstPlayerInfo.Count > 0)
                    {
                        if (lstPlayerInfo[0].IsPlayerMerged)
                            Merge = true;
                        else
                            Merge = false;
                    }
                    if ((_Deceased) || (Merge))
                    {
                        lnkReissueCard.Visible = false;
                        lnkReprintCard.Visible = false;
                    }
                    else
                    {
                        lnkReissueCard.Visible = objGroupPermission.REISSUECARD;
                        lnkReprintCard.Visible = objGroupPermission.PRINTCARD;
                    }

                    PopulateLineChart();
                    Session[IS_PLAYER_MERGED] = Merge;
                    int bucketViewId = BucketApiHandler.ApiAccess.GetAllBucketViews().SingleOrDefault(obj => obj.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture)).Id;
                    DsTierProgressInfo = PlayerDAL.GetTierProgressInfo(playerID, objSessionInfo.LoginName, Convert.ToInt64(Session[DEFAULT_PROP]), GetUserIP(),bucketViewId, ignoreRestriction: true);
                    pnlBucketAwards.Visible = objGroupPermission.VIEWPROMOBALANCES;
                    pnlBucket.Visible = objGroupPermission.VIEWPROMOBALANCES;
                    //BucketBalance = PlayerDAL.GetPlayerDashboardBucketBalance(playerID, Global.DisplayName.DisplayNameBucket);

                    PlayerDAL playerDal = new PlayerDAL();
                    BalanceDAL balanceDAL = new BalanceDAL(GlobalConstants.LOYALTYCONNSTRING);
                    BucketBalancePromo = balanceDAL.GetBucketPromoBalances(playerID, true);

                    lstPlayerPhoneInfo = PlayerDAL.getPlayerPhoneInfo(str_UniversalPlayerID);
                    DataSet DsDominantProperty = PlayerDAL.GetDominantProperty(playerID);
                    hdnDefaultPropId.Value = String.Empty;
                    hdnDefaultPropName.Value = String.Empty;


                    #region Dominant Property

                    if (DsDominantProperty.Tables.Count > 0)
                    {
                        if (DsDominantProperty.Tables[0].Rows.Count > 0)
                        {

                            if (Convert.ToString(DsDominantProperty.Tables[0].Rows[0][PROPERTY_NAME]).Length > 40)
                                lblDomProperty.Text = Convert.ToString(DsDominantProperty.Tables[0].Rows[0][PROPERTY_NAME]).Substring(0, 40);
                            else
                                lblDomProperty.Text = Convert.ToString(DsDominantProperty.Tables[0].Rows[0][PROPERTY_NAME]);

                            lblDomReasonDesc.Text = Convert.ToString(DsDominantProperty.Tables[0].Rows[0][REASON_DESC]);
                        }
                    }

                    #endregion

                    #region Default Property

                    if (Session[DEFAULT_PROP] != null)
                    {
                        PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                        DataSet DsDefaultProperty = _propertyDetailManager.GetPropertyByPropID(Convert.ToInt64(Session[DEFAULT_PROP]));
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

                    #region Tier Points

                    if (Global.DisplayName.DisplayNameTierPoints == String.Empty)
                        pnlTierPoints.Visible = false;
                    else
                    {
                        if (!Merge)
                        {
                            if (DsTierProgressInfo.Tables.Count > 0)
                            {
                                if (DsTierProgressInfo.Tables[0].Rows.Count > 0)
                                {
                                    if (Convert.ToDecimal(DsTierProgressInfo.Tables[0].Rows[0][TIER_POINT_BALANCE]) != 0)
                                    {
                                        Decimal amount = Convert.ToDecimal(DsTierProgressInfo.Tables[0].Rows[0][TIER_POINT_BALANCE]);
                                        long bucketTypeId = Convert.ToInt64(DsTierProgressInfo.Tables[0].Rows[0][TIER_POINT_BUCKET_TYPE_ID]);
                                        lblTierPoints.Text = NumberFormatterUtil.FormatString(amount, bucketTypeId, connString);
                                    }
                                }
                            }
                        }
                        else
                        {
                            lblTierPoints.Text = ZERO;
                        }
                        pnlTierPoints.Visible = true;
                    }

                    #endregion

                    #region Display Today Earned Tier Points
                    if (Global.DisplayName.DisplayNameTodayEarnedTierPoints == String.Empty || objGroupPermission.VIEWTODAYSTIERPOINTS == false)
                        pnlTodayEarnedTierPoints.Visible = false;
                    else
                    {
                        if (!Merge)
                        {
                            decimal amount = PlayerDAL.GetTodaysTierPoints(str_UniversalPlayerID);
                            lblTodayEarnedTierPoints.Text = Convert.ToString(Math.Truncate(amount));
                        }
                        else
                        {
                            lblTodayEarnedTierPoints.Text = ZERO;
                        }
                        pnlTodayEarnedTierPoints.Visible = true;
                    }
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


                    #region Display Choice Credit added by Kumar
                    if (Global.DisplayName.DisplayNameCashbackPoints == String.Empty || !objGroupPermission.VIEWCASHBACKPOINTS)
                        pnlCashBackPoint.Visible = false;
                    else
                    {
                        if (!Merge)
                        {
                            decimal cb = PlayerDAL.GetPlayerCashbackPoints(playerID, objSessionInfo.LoginName, Convert.ToInt64(Session[DEFAULT_PROP]), GetUserIP());
                            if (cb < 0)
                            {
                                cb = Math.Abs(cb);
                                lblCashbackPoint.Text = NumberFormatterUtil.FormatString(cb, 2, connString);
                                lblCashbackPoint.ForeColor = System.Drawing.Color.Red;
                            }
                            else
                            {
                                lblCashbackPoint.Text = NumberFormatterUtil.FormatString(cb, 2, connString);
                            }
                        }
                        else
                        {
                            lblCashbackPoint.Text = ZERO;
                        }
                        pnlCashBackPoint.Visible = true;
                    }
                    lblCashbackPointsCaption.Text = Global.DisplayName.DisplayNameCashbackPoints + COLON;
                    if (objGroupPermission.VIEWCASHBACKPOINTSSUBBUCKET)
                    {
                        trCashBackPoint.Attributes.Add("onclick", "expandDtPoint()");
                        pointPlus.Visible = true;
                        decimal cashbackPointBase = GetPlayerCashBackPointBaseBalance();
                        lblBasePoints.Text = NumberFormatterUtil.FormatString(Math.Abs(cashbackPointBase), 2, connString);
                        if (cashbackPointBase < 0)
                        {
                            lblBasePoints.Text = "(" + NumberFormatterUtil.FormatString(Math.Abs(cashbackPointBase), 2, connString) + ")";
                            lblBasePoints.ForeColor = System.Drawing.Color.Red;
                        }
                        decimal cashbackPointBonus = GetPlayerCashBackPointBonusBalance();
                        lblBonusPoints.Text = NumberFormatterUtil.FormatString(Math.Abs(cashbackPointBonus), 2, connString);
                        if (cashbackPointBonus < 0)
                        {
                            lblBonusPoints.Text = "(" + NumberFormatterUtil.FormatString(Math.Abs(cashbackPointBonus), 2, connString) + ")";
                            lblBonusPoints.ForeColor = System.Drawing.Color.Red;
                        }
                        decimal cashbackPointPromo = GetPlayerCashBackPointPromoBalance();
                        lblPromotionalPoints.Text = NumberFormatterUtil.FormatString(Math.Abs(cashbackPointPromo), 2, connString);
                        if (cashbackPointPromo < 0)
                        {
                            lblPromotionalPoints.Text = "(" + NumberFormatterUtil.FormatString(Math.Abs(cashbackPointPromo), 2, connString) + ")";
                            lblPromotionalPoints.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    else
                    {
                        trCashBackPoint.Attributes.Remove("onclick");
                        pointPlus.Visible = false;
                    }
                    #endregion

                    #region Display Today Earned Cashback
                    if (Global.DisplayName.DisplayNameTodayEarnedTierPoints == String.Empty)
                        PnlCashbackPointEaredToday.Visible = false;
                    else
                    {
                        if (!Merge)
                        {
                            decimal amount = PlayerDAL.GetTodaysCashback(str_UniversalPlayerID);
                            //long bucketTypeId = Convert.ToInt64(DsTierProgressInfo.Tables[0].Rows[0]["TierPointBucketTypeId"]);
                            if (amount < 0)
                            {
                                lblTodayEarnedCashback.Text = "(" + NumberFormatterUtil.FormatString(Math.Abs(amount), 2, connString) + ")";
                                lblTodayEarnedCashback.ForeColor = System.Drawing.Color.Red;
                            }
                            else
                            {
                                lblTodayEarnedCashback.Text = NumberFormatterUtil.FormatString(amount, 2, connString);
                            }
                        }
                        else
                        {
                            lblTodayEarnedCashback.Text = "0";
                        }
                        pnlTodayEarnedTierPoints.Visible = true;
                    }

                    #endregion

                    #region Display Gift Point added by Cage
                    if (!objGroupPermission.VIEWGIFTPOINTBUCKET || string.IsNullOrEmpty(Global.DisplayName.DisplayNameGiftPoints))
                        pnlGift.Visible = false;
                    else
                    {
                        if (!Merge)
                        {
                            ChoiceCreditDAL dal = new ChoiceCreditDAL();
                            decimal cc = dal.GetPlayerGiftPoints(str_UniversalPlayerID, Convert.ToInt64(Session[DEFAULT_PROP]));
                            lblGift.Text = NumberFormatterUtil.FormatString(cc, 6, connString); // LoyaltyGift BucketTypeID is 6
                        }
                        else
                        {
                            lblGift.Text = ZERO;
                        }
                        lblGiftCaption.Text = Global.DisplayName.DisplayNameGiftPoints + COLON; // "Loyalty Gift:";
                        pnlGift.Visible = true;
                    }
                    #endregion

                    #region Promo Bucket Balance

                    if (Global.DisplayName.DisplayNameBucket == String.Empty)
                        pnlBucket.Visible = false;
                    else
                    {
                        Decimal amount = INT_ZERO;
                        if (BucketBalancePromo.Count > 0)
                        {
                            BucketPromoBalanceDataStore bucketBalance = BucketBalancePromo.FirstOrDefault(x => x.PropertyID == Convert.ToInt64(Session[DEFAULT_PROP]));
                            if (bucketBalance != null)
                            {
                                amount = bucketBalance.TotalPromo;
                                if (amount < INT_ZERO)
                                {
                                    amount = Math.Abs(amount);
                                    lblBucket.Text = NumberFormatterUtil.CurrencySymbol() + OPEN_BRACKET + NumberFormatterUtil.FormatString(amount, Convert.ToInt32(BucketType.Promo), connString) + CLOSE_BRACKET;
                                    lblBucket.ForeColor = System.Drawing.Color.Red;
                                }
                                else
                                {
                                    lblBucket.Text = NumberFormatterUtil.CurrencySymbol() + NumberFormatterUtil.FormatString(amount, Convert.ToInt32(BucketType.Promo), connString);
                                }
                            }
                        }
                        else
                        {
                            lblBucket.Text = NumberFormatterUtil.CurrencySymbol() + ZERO_COMP;
                        }
                    }
                    #endregion 


                    #region Deferred Cashback

                    if (Global.DisplayName.DisplayNameDeferredCashback == String.Empty || !objGroupPermission.SHOWDISCRETIONARY)
                        pnlDeferred.Visible = false;
                    else
                    {
                        if (!Merge)
                        {
                            _lnPropId = Convert.ToInt64(Session[DEFAULT_PROP]);
                            decimal decDiscretionary = 0;
                            if (decDiscretionary < 0)
                            {
                                decDiscretionary = Math.Abs(decDiscretionary);
                                lblDiscretionary.Text = OPEN_BRACKET + NumberFormatterUtil.CurrencySymbol() + NumberFormatterUtil.FormatString(decDiscretionary, 4, connString) + CLOSE_BRACKET;
                                lblDiscretionary.ForeColor = System.Drawing.Color.Red;
                            }
                            else
                            {
                                lblDiscretionary.Text = NumberFormatterUtil.CurrencySymbol() + NumberFormatterUtil.FormatString(decDiscretionary, 4, connString);
                            }
                        }
                        else
                        {
                            lblDiscretionary.Text = ZERO_DOLLAR;
                        }
                        pnlDeferred.Visible = true;
                    }

                    #endregion

                    #region Bucket Awards

                    if (objGroupPermission.SHOWBUCKETAWARDS)
                    {
                        if (!Merge)
                        {
                            var objDashBoardBucketAwardManager = new DashBoardBucketAwardManager();
                            DataSet ds = objDashBoardBucketAwardManager.GetBucketAwardBalance(playerID, Convert.ToString(Session[ASSIGNED_PROPERTIES]), Global.DisplayName.DisplayNameBucket);
                            if (ds.Tables.Count > 0)
                            {
                                pnlCompBucketAwardBalance.Visible = pnlTierPointBucketAwardBalance.Visible = true;
                                lblCompBucketAwardBalance.Text = NumberFormatterUtil.FormatString(Convert.ToDecimal(ds.Tables[0].Rows[0][COMPS]), 3, connString); //refer UC_X_Bucket 3=Comps
                                lblTierPointBucketAwardBalance.Text = NumberFormatterUtil.FormatString(Convert.ToDecimal(ds.Tables[0].Rows[0][CASHBACK_POINTS]), 2, connString); //refer UC_X_Bucket 2=Cashback Points
                                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0][BucketAwardsBalance])))
                                {
                                    lblBucketAwardsBalance.Text = NumberFormatterUtil.CurrencySymbol() + NumberFormatterUtil.FormatString(Convert.ToDecimal(ds.Tables[0].Rows[0][BucketAwardsBalance]), Convert.ToInt32(BucketType.Promo), connString); //refer UC_X_Bucket 8 = NonCashablePromoBucket
                                }
                                else
                                {
                                    lblBucketAwardsBalance.Text = NumberFormatterUtil.CurrencySymbol() + ZERO_COMP;
                                }
                            }
                        }
                        else
                        {
                            pnlCompBucketAwardBalance.Visible = pnlTierPointBucketAwardBalance.Visible = true;
                            lblCompBucketAwardBalance.Text = ZERO_COMP;
                            lblTierPointBucketAwardBalance.Text = ZERO;
                            lblBucketAwardsBalance.Text = NumberFormatterUtil.CurrencySymbol() + ZERO_COMP;
                        }
                    }

                    #endregion

                    #region Discretionary Comp

                    UserSessionManager objUserSessionManager = new UserSessionManager();
                    DataSet dsProperty = objUserSessionManager.ADGroupUserPropertyAccess(Convert.ToString(Session["ADGroupList"]));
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
                    if (objGroupPermission.FNISSUECOMPEARNING || objGroupPermission.FNISSUEDISCRETIONARYCOMP)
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

                    if (lblTierPoints.Text == String.Empty)
                        lblTierPoints.Text = ZERO;

                    transferPage(0);
                    HideRefreshGraphButton();

                    #endregion

                    #region View comments
                    if (objGroupPermission.VIEWCOMMENTS)
                    {                        
                        PlayerRestriction playerCommentRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerID, Restrictions.PlayerComment, DateTime.Now, objGroupPermission.DAPOVERRIDE);

                        CommentDAL dal = new CommentDAL();
                        DataSet comments = dal.GetActive(Convert.ToInt64(Session[PLAYER_ID]), objSessionInfo.ADGroups, objSessionInfo.LoginName);
                        if (comments != null && comments.Tables.Count > 0 && comments.Tables[0].Rows.Count > 0)
                        {
                            btnCmntCount.Visible = true;
                            btnCmntCount.Text = comments.Tables[0].Rows.Count.ToString();
                            DataView dvComment = new DataView();
                            dvComment.Table = comments.Tables[0];
                            dvComment.RowFilter = GRID_FILTER;
                            DataTable dt = dvComment.ToTable();

                            ADGroupDepartmentDAL departmentDal = new ADGroupDepartmentDAL();
                            var departments = departmentDal.GetADGroupDepartmentXref(null, objSessionInfo.ADGroups);

                            if (departments == null || departments.Tables.Count == 0 || departments.Tables[0].Rows.Count == 0)
                            {
                                foreach (DataRow row in dt.Rows)
                                {
                                    AuditLog(Convert.ToInt64(row[ROW_ID]), 3);
                                }
                            }
                            else if (dt.Rows.Count > 0 && (playerCommentRestricted == null || (playerCommentRestricted != null && !playerCommentRestricted.IsRestricted)))
                            {
                                if (Session[POPUP_PLAYER_ID] == null || (Convert.ToInt64(Session[POPUP_PLAYER_ID]) != Convert.ToInt64(Session[PLAYER_ID])))
                                {
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), SET_TIMER, SET_TIMER_SCRIPT, true);
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POPUP, CALL_POPUP_SCRIPT, true);
                                    Session[IS_TOP_COMMENT] = true;
                                    Session[POPUP_PLAYER_ID] = Convert.ToInt64(Session[PLAYER_ID]);
                                }
                            }
                        }
                    }
                    #endregion

                    #region Associated Hosts

                    if (playerID != 0)
                    {
                        var ds = _hostDetailDal.GetPlayerHostByPlayerID(playerID);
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

                    _lnPropId = Convert.ToInt64(Session[DEFAULT_PROP]);

                    if (playerID != 0 && _lnPropId != 0)
                    {
                        var isCheckedIn = objPlayerManager.IsPlayerCheckedInHotel(playerID, Convert.ToString(Session["ADGroupList"]));
                        if (isCheckedIn)
                            btnHt.Visible = true;
                        else
                            btnHt.Visible = false;
                    }

                    #endregion

                    #region Lodger

                    if (playerID != 0 && _lnPropId != 0)
                    {
                        var isLodgedIn = objPlayerManager.IsPlayerLoggedInHotel(playerID, _lnPropId);
                        if (isLodgedIn)
                            btnLd.Visible = true;
                        else
                            btnLd.Visible = false;
                    }

                    #endregion

                    #region In House

                    if (playerID != 0 && _lnPropId != 0)
                    {
                        var isInHouse = objPlayerManager.IsPlayerInHouse(playerID, _lnPropId);
                        if (isInHouse)
                            btnIh.Visible = true;
                        else
                            btnIh.Visible = false;
                    }

                    #endregion

                    #region UpComing Trip
                    var isTripUpComing = objPlayerManager.IsAdvanceBookingAvailable(playerID, _lnPropId);
                    if (isTripUpComing)
                        btnUt.Visible = true;
                    else
                        btnUt.Visible = false;

                    #endregion

                    #region Hotel Reservation

                    btnHt.Enabled = objGroupPermission.VIEWHOTELRESERVATION;

                    if (playerID != 0)
                    {
                        var ds = objPlayerManager.PlayerBadProfileDetails(playerID);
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
                        var isDeceased = objPlayerManager.PlayerDeceased(playerID);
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
                        var isDonotContact = objPlayerManager.PlayerDonotContact(playerID);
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
                        DataSet dsPlayerInterets = getInterests(playerID);
                        if (dsPlayerInterets != null && dsPlayerInterets.Tables.Count > 0 && dsPlayerInterets.Tables[0].Rows.Count > 0)
                        {
                            btnInt.Visible = true;
                        }
                    }

                    #endregion

                    #region Transportation Group

                    btnTr.Visible = (playerID > 0) && objPlayerManager.HasScheduledTours(playerID);

                    #endregion

                    #region PayPlus
                    ConfigBucketDetailManager objManager = new ConfigBucketDetailManager();
                    var payPlusBucketType = objManager.GetBucketType(7);
                    if (payPlusBucketType != null && payPlusBucketType.Tables[0].Rows.Count > 0 && playerID != 0)
                    {
                        DashboardPlayPlusManager objPayPlus = new DashboardPlayPlusManager();
                        int val = objPayPlus.CheckPlayPlusFlag(playerID);
                        if (val == 1)
                        {
                            btnPayPlus.Visible = true;
                        }
                        else
                        {
                            btnPayPlus.Visible = false;
                        }
                    }
                    else
                    {
                        btnPayPlus.Visible = false;
                    }
                    #endregion

                    #region Corporate Award
                    CorporateRewardInfo rewardInfo = objPlayerManager.GetPlayerFlagParticipantTypeDetails(playerID, _lnPropId);

                    btnEp.Visible = (rewardInfo.AssociatedPlayers.Count > 0) ? rewardInfo.AssociatedPlayers[0].IsEarner : false;
                    btnEr.Visible = (rewardInfo.AssociatedPlayers.Count > 0) ? rewardInfo.AssociatedPlayers[0].IsRedeemer : false;
                    if (rewardInfo != null && rewardInfo.AssociatedPlayers.Count > 0)
                    {
                        Session[CORPORATE_REWARD_ID] = rewardInfo.CorporateRewardID;
                        Session[CORPORATE_REWARD_NAME] = rewardInfo.Name;
                    }

                    #endregion

                    #region Universal Promo Bucket Frozen Status

                    if (playerID != 0)
                    {
                        List<FrozenBucket> frozenBuckets = new List<FrozenBucket>();
                        frozenBuckets = BucketApiHandler.ApiAccess.GetPlayerFrozenBuckets(playerID).ToList();
                        if (frozenBuckets.Any())
                        {
                            btnBucketFrz.Visible = true;
                            Session["FrozenBuckets"] = frozenBuckets;
                        }
                        else
                        {
                            btnBucketFrz.Visible = false;
                        }
                    }
                    else
                    {
                        btnBucketFrz.Visible = false;
                    }

                    #endregion

                    #region Pin Locked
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
                    #endregion

                    wdwShowLinks.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                }

                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(PAGE_LOAD, PLAYER_DASHBOARD_DETAILS, ex.Message);
                }

                checkAllParameter();
                BindPlayer(playerID);
                BindProperty(playerID);
            }

            SetProperty();
            BindPieChartTitle();
            getGraph();
            hdnPlayerID.Value = playerID.ToString();

            PlayerRestriction playerCardPrintRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerID, Restrictions.PrintCards, DateTime.Now, objGroupPermission.DAPOVERRIDE);
            hdnDAPPlayer.Value = playerCardPrintRestricted != null && playerCardPrintRestricted.IsRestricted ? "true" : "false";
            hdnExclusionMessage.Value = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerCardPrintRestricted.ExclusionPlan != null ? playerCardPrintRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), STOP_PARENT, STOP_PARENT_SCRIPT, true);
        }
        
        protected void Page_Unload(object sender, EventArgs e)
        {
            Session["PROPERTYDAP"] = null;
            Session["IsTempPlayer"] = null;
        }
        protected void btnEp_Click(object sender, EventArgs e)
        {
            //This flag will appear if a player is a participant in a corporate reward as an earner.  
            //Clicking on this flag will navigate the web app to the Corporate Reward Add / Update screen.
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('CorporateRewards');", true);
        }


        protected void btnEr_Click(object sender, EventArgs e)
        {
            //This flag will appear if the player is a participant in a corporate reward as a redeemer.   
            //Clicking on this flag will navigate the web app to the Corporate Reward Add / Update screen.
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('CorporateRewards');", true);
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
                        wdwShowLinks.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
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
                wdwShowLinks.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lbLinkedPlayer_OnClick", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void lnkTheoWindow_Click(object sender, EventArgs e)
        {
            string script = "launchWindow('" + hdnTheoId.Value + "', '" + PieChartTitle + "', '" + hdnTheoPlayerId.Value + "', '" + hdnTheoDvId.Value + "');";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchTheoWindow", script, true); //launchWindow('dialog3','Theo Win By Property','25','dvTheowinChart')
        }

        protected void webTabPlayerDashBoard_SelectedIndexChanged(object sender, Infragistics.Web.UI.LayoutControls.TabSelectedIndexChangedEventArgs e)
        {
            transferPage(e.NewIndex);
        }

        protected void btnIssueComp_Click(object sender, EventArgs e)
        {
            try
            {
                Session[PLAYER_FUNCTION] = null;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('ISSUECOMP');", true);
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
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            string value = string.Empty;
            string result = Request.Form["__EVENTTARGET"];
            string[] checkedBox = result.Split('$'); ;
            int index = int.Parse(checkedBox[checkedBox.Length - 1]);
            if (chkBoxListParameters.Items[index].Selected && chkBoxListParameters.Items[index].Value == "All")
            {
                checkAllParameter();
            }
            else if (chkBoxListParameters.Items[index].Selected == false && chkBoxListParameters.Items[index].Value == "All")
            {
                unCheckAllParameter();
            }

            getGraph();
        }

        protected void BtnPrintCard_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('CARDPRINT');", true);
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
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "changeDisplay", "DisplayRefresh();", true);
        }

        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["TripProperty"] = ddlProperty.SelectedValue;
            SetProperty();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "changeDisplay", "DisplayRefresh();", true);
        }

        protected void BtnShowAchiever_Click(object sender, ImageClickEventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('ACHIEVER');", true);
        }

        protected void btnVoidAchiever1_Click(object sender, EventArgs e)
        {
            int rt = ucDashboardAchiever1.VoidAchiever(objSessionInfo.LoginName);
            hidMessage.Value = rt.ToString();
            if (rt != 0)
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "VoidMessage();", true);
        }

        protected void btnShowWebCam_Click(object sender, EventArgs e)
        {
            try
            {
                var one = DataMagineDAL.GetLastImage(hidEnrollID.Value, DataMagineDAL.DMDocType.webcam, 200);
                if (one != null)
                {
                    hidHead.Value = ATI.Loyalty.Doorman.Common.Utility.Byte2Image(one);
                    ImgZoomPlayer.ImageUrl = hidHead.Value;
                }
                else
                {
                    lblWebCamMessage.Text = "Image is not available";
                }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "launchWindow('dialog1','PHOTO','25','dvPlayer');", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnShowWebCam_Click", "Enroll Player Page", ex.Message);
            }
        }

        protected void btnSaveWebCam_Click(object sender, EventArgs e)
        {
            if (hidHead.Value != "")
            {
                if (ImageUploadDAL.ImageToDatabase(Convert.ToInt64(Session["PlayerId"]), ATI.Loyalty.Doorman.Common.Utility.Image2Byte(hidHead.Value), new byte[0]) > 0)
                {
                    ImgPhoto.ImageUrl = hidHead.Value;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "ImagePopUpCancel();", true);
                    lblWebCamMessage.Text = "";
                }
                else
                {
                    lblWebCamMessage.Text = "Error Saving Image";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "launchWindow('dialog1','PHOTO','25','dvPlayer');", true);
                }
            }
            else
            {
                lblWebCamMessage.Text = "Take headshot and click show first";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "launchWindow('dialog1','PHOTO','25','dvPlayer');", true);
            }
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

            if (_Deceased || Merge || Archived)
            {
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), GlobalConstants.FUNCTIONNOTALLOWED);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalConstants.INTERESTS_HEADER, method, true);
            }
            else if(playerIntrestRestricted != null && playerIntrestRestricted.IsRestricted)
            {
                string message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerIntrestRestricted.ExclusionPlan != null ? playerIntrestRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
                message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalConstants.INTERESTS_HEADER, method, true);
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
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "parent.LaunchConfiguredExclusion('MasterPopUp','ViewConfigurableExclusion_Popup.aspx?Child=179&mode=view','" + Globalize(CONFIGURABLE_EXCLUSION_HEADER_KEY).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE) + str_UniversalPlayerID + "','" + str_UniversalPlayerID + "','700');", true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "parent.PumaMessage('" + Globalize(GlobalResourceKeys.UNAUTHORIZED_ACCESS_MESSAGE_KEY) + "','Configurable Exclusion');", true);
            Session["ExclusionFlag"] = "Yes";
        }
        protected void btnPropertyDap_Click(object sender, EventArgs e)
        {
            if (objGroupPermission.VIEWCONFIGUREDEXCLUSIONPLAYER)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "parent.LaunchConfiguredExclusion('MasterPopUp','ViewConfigurableExclusion_Popup.aspx?Child=179&mode=view','" + Globalize(CONFIGURABLE_EXCLUSION_HEADER_KEY).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE) + str_UniversalPlayerID + "','" + str_UniversalPlayerID + "','700');", true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "parent.PumaMessage('" + Globalize(GlobalResourceKeys.UNAUTHORIZED_ACCESS_MESSAGE_KEY) + "','Configurable Exclusion');", true);
        }
        protected void btnMerge_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('MERGEINFO');", true);
        }

        protected void btnAssociatedHosts_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('HOSTINFO');", true);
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

            if (_Deceased || Merge || Archived)
            {
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), GlobalConstants.FUNCTIONNOTALLOWED);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalConstants.COMMENTS_HEADER, method, true);
            }
            else if(playerCommentRestricted != null && playerCommentRestricted.IsRestricted)
            {
                string message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerCommentRestricted.ExclusionPlan != null ? playerCommentRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
                message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalConstants.COMMENTS_HEADER, method, true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('COMMENTINFO');", true);
            }
        }

        protected void btnHt_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('HOTELRESERVATION');", true);
        }
        protected void btnLd_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "parent.launchWindow('#dialog1','PlayerLodgingDetails.aspx?Playerid=1','Reservation Detail','1');", true);
        }

        protected void btnBd_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('BADPLAYERPROFILE');", true);
            ///ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "parent.redirectToContcatInfo();", true);
        }

        protected void btnNc_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('DONOTCONTACT');", true);
        }

        protected void btnDe_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('DECEASED');", true);
        }

        protected void btnTr_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('TRANSGROUP');", true);
        }

        protected void btnsecondryAddressFlag_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('SAPREFERRED');", true);
        }

        protected void btnTempAccountFlag_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "parent.launchWindow('#dialog1','TempAccount_Popup.aspx?Playerid=1','Alert','1');", true);
        }

        protected void btnExpiredIDflag_OnClick(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "parent.launchWindow('#dialog1','IdExpiredPopup.aspx?Playerid=1','Alert','1');", true);
        }

        protected void btnUt_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "parent.launchWindow('#dialog1','UtFlagPopUp.aspx?Playerid=1','Reservation Detail','1');", true);
        }

        protected void btnPayPlus_Click(object sender, EventArgs e)
        {
            if (objGroupPermission.PP_VIEWPAYPLUSFLAG)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('PayPlus');", true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Loyalty Pay +", "parent.PumaMessage('User Don't Have Permission to View Loyalty Pay +','ALERT');", true);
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
                    if (Session["TimeZone"] != null)
                    {
                        TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById(Session["TimeZone"].ToString());
                        clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
                    }
                    playerID = Convert.ToInt64(Session["PlayerId"].ToString());
                    List<PlayerExclusionFlagStatus> exclusionFlagStatus = _manager.GetPatronExclusionsPlanStatus(playerID, clientTime);
                    if(exclusionFlagStatus != null && exclusionFlagStatus.Any())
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
                    if (Session["TimeZone"] != null)
                    {
                        TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById(Session["TimeZone"].ToString());
                        clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
                    }

                    playerID = Convert.ToInt64(Session["PlayerId"].ToString());
                    List<PlayerExclusionFlagStatus> exclusionStatusFlag = _manager.GetPatronExclusionsPlanStatus(playerID, clientTime);
                    if(exclusionStatusFlag != null && exclusionStatusFlag.Any())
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

        private decimal GetPlayerCashBackPointBonusBalance()
        {
            decimal retValue = 0;

            try
            {
                long PlayerId = 0;
                string propertyId = String.Empty;

                PlayerId = Convert.ToInt64(Session["PlayerId"]);

                retValue = objPlayerManager.GetPlayerCashBackPointBonusBalance(PlayerId);

            }
            catch (Exception)
            {

            }

            return retValue;
        }

        private decimal GetPlayerCashBackPointPromoBalance()
        {
            decimal retValue = 0;

            try
            {
                long PlayerId = 0;
                string propertyId = String.Empty;

                PlayerId = Convert.ToInt64(Session["PlayerId"]);

                retValue = objPlayerManager.GetPlayerCashBackPointPromoBalance(PlayerId);

            }
            catch (Exception)
            {

            }

            return retValue;
        }

        private decimal GetPlayerCashBackPointBaseBalance()
        {
            decimal retValue = 0;

            try
            {
                long PlayerId = 0;
                string propertyId = String.Empty;

                PlayerId = Convert.ToInt64(Session["PlayerId"]);

                retValue = objPlayerManager.GetPlayerCashBackPointBaseBalance(PlayerId);

            }
            catch (Exception)
            {

            }

            return retValue;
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

            if (pieChartTitleDS != null && pieChartTitleDS.Tables.Count >= 2 && pieChartTitleDS.Tables[1].Rows.Count >= 1)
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
            hdnPieChartTitle.Value = PieChartTitle;
        }

        private void transferPage(int index)
        {
            try
            {
                if (index == 0)
                {
                    tbPlayerInfo.Visible = true;
                    tbClubInfo.Visible = false;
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
                    tbPlayerInfo.Visible = false;
                    tbClubInfo.Visible = false;
                    tbPlayerImages.Visible = false;
                    tbAchieverInfo.Visible = false;
                    LblShowLinks.Visible = false;
                    lbLinkedPlayer.Visible = false;
                    pnlAchieverInfo.Visible = false;
                    pnlVoidAchiever.Visible = false;
                }
                else if (index == 2)
                {
                    tbPlayerInfo.Visible = false;
                    tbClubInfo.Visible = true;
                    tbPlayerImages.Visible = false;
                    tbAchieverInfo.Visible = false;
                    LblShowLinks.Visible = false;
                    lbLinkedPlayer.Visible = false;
                    pnlAchieverInfo.Visible = false;
                    pnlVoidAchiever.Visible = false;
                    ClubInfo();
                }
                else if (index == 3)
                {
                    tbPlayerInfo.Visible = false;
                    tbClubInfo.Visible = false;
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
                    tbPlayerInfo.Visible = false;
                    tbClubInfo.Visible = false;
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
                            lblPlayerId.Text += "\n" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                                                + lstPlayerInfo[0].NineDigitExternalID;
                        }
                        btnIssueComp.Visible = false;
                        btnIssueCompInactive.Visible = true;
                        btnMerge1.Visible = true;
                        Session["IsMergeVictim"] = true;
                    }
                    else
                    {
                        btnMerge1.Visible = false;
                        Session["IsMergeVictim"] = false;
                    }

                    if (_Deceased || _TempPlayer || Archived)
                    {
                        btnIssueComp.Visible = false;
                        btnIssueCompInactive.Visible = true;
                    }

                    imgIsDiscreet.Visible = lstPlayerInfo[0].IsDiscreet;
                }
                if (lstPlayerTierInfo.Count > 0)
                {
                    imgTier.ImageUrl = "images/" + lstPlayerTierInfo[0].TITLE + ".png";
                    var tierID = Convert.ToInt64(lstPlayerTierInfo[0].TierId);
                    LoadTierImageData(imgTier, tierID);
                    imgTierLabel.Text = lstPlayerTierInfo[0].TITLE;
                    lblTierExpiration.Text = lstPlayerTierInfo[0].EXPIRATIONDATE == DateTime.MinValue ? string.Empty : lstPlayerTierInfo[0].EXPIRATIONDATE.ToShortDateString();
                    pnlExpiration.Visible = lstPlayerTierInfo[0].DiaplayExpiration;
                }
                if (_printStatus)
                {
                    GroupPermissionInfo objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }


                if (_DapIconVisibility)
                    btnDap1.Visible = true;
                else
                    btnDap1.Visible = false;

                if (_PropertyDapIconVisibility)
                    btnPropertyDap.Visible = true;
                else
                    btnPropertyDap.Visible = false;

                if (_Deceased)
                    btnDe.Visible = true;
                else
                    btnDe.Visible = false;

                Session["Deceased"] = btnDe.Visible;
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
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                int bucketViewId = BucketApiHandler.ApiAccess.GetAllBucketViews().SingleOrDefault(obj => obj.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture)).Id;
                DataSet DsTierProgressInfo = PlayerDAL.GetTierProgressInfo(playerID, objSessionInfo.LoginName, Convert.ToInt64(Session["DefaultProp"]), GetUserIP(), bucketViewId, ignoreRestriction: true);
                if (DsTierProgressInfo.Tables.Count > 0)
                {
                    if (DsTierProgressInfo.Tables[0].Rows.Count > 0)
                    {
                        var crntTierID = Convert.ToInt64(DsTierProgressInfo.Tables[0].Rows[0]["TierID"]);
                        LoadTierImageData(ImgCrntTier, crntTierID);
                        lblcrntTier.Text = Convert.ToString(DsTierProgressInfo.Tables[0].Rows[0]["Tier"]);
                        lblcrnttierpoints.Text = string.Format("{0:0,0}", Math.Round(Convert.ToDecimal(DsTierProgressInfo.Tables[0].Rows[0]["TierPointBalance"])));

                        lblretainTier.Text = string.Format("{0:0,0}", Math.Round(Convert.ToDecimal(DsTierProgressInfo.Tables[0].Rows[0]["PointsToRetainTier"])));
                        if (DsTierProgressInfo.Tables[0].Rows[0]["Expirationdate"] != DBNull.Value) lblretainTierDate.Text = Convert.ToDateTime(DsTierProgressInfo.Tables[0].Rows[0]["Expirationdate"]).ToString("d");
                        if (DsTierProgressInfo.Tables[0].Rows[0]["NextTierId"] != DBNull.Value)
                        {
                            var nxtTierID = Convert.ToInt64(DsTierProgressInfo.Tables[0].Rows[0]["NextTierId"]);
                            LoadTierImageData(ImgNextTier, nxtTierID);
                            //ImgNextTier.ImageUrl = "images/" + Convert.ToString(DsTierProgressInfo.Tables[0].Rows[0]["NextTierName"]) + ".png";
                            lblnextTier.Text = Convert.ToString(DsTierProgressInfo.Tables[0].Rows[0]["NextTierName"]);
                            lblPointsRequired.Text = string.Format("{0:0,0}", Math.Round(Convert.ToDecimal(DsTierProgressInfo.Tables[0].Rows[0]["PointsRequiredforNextTier"])));

                            lblnextTierPoints.Text = string.Format("{0:0,0}", Math.Round(Convert.ToDecimal(DsTierProgressInfo.Tables[0].Rows[0]["PointsToEarnNextTier"])));
                            if (DsTierProgressInfo.Tables[0].Rows[0]["NextTierExpiration"] != DBNull.Value) lblnextTierPointsDate.Text = Convert.ToDateTime(DsTierProgressInfo.Tables[0].Rows[0]["NextTierExpiration"]).ToString("d");
                        }
                        else
                            tbnextTier.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ClubInfo", "PlayerDashBoardDetails", ex.Message);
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
                            hdnZoomPlayer.Value = ImageToBase64(bMap, System.Drawing.Imaging.ImageFormat.Png);
                            Session["PlayerBytesZoom"] = ByteZoom;
                            ImgZoomPlayer.ImageUrl = "~/PlayerImageZoomHandler.aspx";
                        }
                        else if (StrImgTyp == "I")
                        {
                            Session["sessionBytesZoom"] = ByteZoom;
                            Random r = new Random();
                            int n = r.Next();
                            ImgZoomCard.ImageUrl = "~/CardImageZoomHandler.aspx?num=" + n.ToString();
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

        }

        private void populateLabelsForCheckBoxList()
        {
            StringLabel.Add("TheoWin");
            StringLabel.Add("Points Earned");
            StringLabel.Add(Global.DisplayName.DisplayNameComps + " Issued");
            StringLabel.Add("Days Played");
            StringLabel.Add("Actual Win");
            StringLabel.Add(Global.DisplayName.DisplayNameTierPoints + " Earned");
            StringLabel.Add(Global.DisplayName.DisplayNameComps + " Redeemed");
            StringLabel.Add("Time Played");
        }

        private void getGraph()
        {
            try
            {
                UltraChart1.Visible = false;
                UltraChart1.Series.Clear();
                long ddlPropId = 0;
                GetSelectedParameters();
                if (SelectedParameters.Count > 0)
                {
                    UltraChart1.Visible = true;
                }
                DataSet dsChart = new DataSet();
                DateTime dtfrom;
                DateTime dtto;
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
                if (txtfrom.Text.Replace("/", "").Trim() != "" && txtTo.Text.Replace("/", "").Trim() != "")
                {
                    dtfrom = Convert.ToDateTime(txtfrom.Text);
                    dtto = Convert.ToDateTime(txtTo.Text);


                    if (dtfrom <= dtto)
                    {
                        dsChart = objTripManager.GetTripHistoryDetails(ddlPropId, playerID, dtfrom, dtto, "", 0);
                    }
                    else
                    {
                        if (ddlPreSetView.SelectedValue == "MONTHTODATE")
                            dsChart = objTripManager.GetTripHistoryDetails(ddlPropId, playerID, DateTime.MinValue, DateTime.MinValue, "MONTHTODATE", 0);
                        else if (ddlPreSetView.SelectedValue == "YEARTODATE")
                            dsChart = objTripManager.GetTripHistoryDetails(ddlPropId, playerID, DateTime.MinValue, DateTime.MinValue, "YEARTODATE", 0);
                        else if (ddlPreSetView.SelectedValue == "LIFETODATE")
                            dsChart = objTripManager.GetTripHistoryDetails(ddlPropId, playerID, DateTime.MinValue, DateTime.MinValue, "LIFETODATE", 0);
                        else
                            dsChart = objTripManager.GetTripHistoryDetails(ddlPropId, playerID, DateTime.MinValue, DateTime.MinValue, "TRIPS", Convert.ToInt32(ddlPreSetView.SelectedValue));

                    }
                }
                else
                {
                    if (ddlPreSetView.SelectedValue == "MONTHTODATE")
                        dsChart = objTripManager.GetTripHistoryDetails(ddlPropId, playerID, DateTime.MinValue, DateTime.MinValue, "MONTHTODATE", 0);
                    else if (ddlPreSetView.SelectedValue == "YEARTODATE")
                        dsChart = objTripManager.GetTripHistoryDetails(ddlPropId, playerID, DateTime.MinValue, DateTime.MinValue, "YEARTODATE", 0);
                    else if (ddlPreSetView.SelectedValue == "LIFETODATE")
                        dsChart = objTripManager.GetTripHistoryDetails(ddlPropId, playerID, DateTime.MinValue, DateTime.MinValue, "LIFETODATE", 0);
                    else
                        dsChart = objTripManager.GetTripHistoryDetails(ddlPropId, playerID, DateTime.MinValue, DateTime.MinValue, "TRIPS", Convert.ToInt32(ddlPreSetView.SelectedValue));
                }

                List<int> LabelValues = new List<int>();
                List<int> LabelValuesSorted = new List<int>();

                //Hardcoded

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
                                    DataView dv = dsChart.Tables[0].DefaultView;

                                    Infragistics.UltraChart.Resources.Appearance.NumericSeries gwElevSeries = new Infragistics.UltraChart.Resources.Appearance.NumericSeries();
                                    gwElevSeries.Key = strParameter;
                                    gwElevSeries.Label = strParameter;
                                    List<int> SelectedIds = new List<int>();


                                    foreach (int Label in LabelValuesSorted)
                                    {
                                        dv.RowFilter = "Parameter = '" + strParameter + "' And Trip=" + Label;
                                        if (dv.Count > 0)
                                        {
                                            DataRowView gwElevDr = dv[0];
                                            gwElevSeries.Points.Add(new Infragistics.UltraChart.Resources.Appearance.NumericDataPoint(Convert.ToInt64(gwElevDr.Row[2]), Convert.ToString(gwElevDr.Row[0]), false));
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
                ErrorLoggerDAL.ErrorLog("getGraph", "DashBoardPlayerInfo", ex.Message);
            }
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
                        case "TheoWin":
                            colors.Add(Color.Red);
                            break;
                        case "PointsEarned":
                            colors.Add(Color.Green);
                            break;
                        case "CompsIssued":
                            colors.Add(Color.Orange);
                            break;
                        case "DaysPlayed":
                            colors.Add(Color.Blue);
                            break;
                        case "ActualWin":
                            colors.Add(Color.Violet);
                            break;
                        case "TierPointsEarned":
                            colors.Add(Color.Gray);
                            break;

                        case "CompsRedeemed":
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

        private void LoadTierImageData(ImageButton control, long TierID)
        {
            try
            {
                _tierInfoManager = new TierInfoManager();
                TierImageInfo tierImageInfo = _tierInfoManager.GetTierImageInfoByTierID(TierID);

                if (tierImageInfo == null) return;
                if (tierImageInfo.BigImage == null) return;
                //Create Base64String from MemoryStream
                //Remember to add data:image/jpeg;base64
                string base64String = string.Format("data:image/jpeg;base64,{0}", Convert.ToBase64String(tierImageInfo.SmallImage));
                //Add attribute "src" to asp:image control and assign base64String as its value
                control.Attributes.Add("src", base64String);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadTierImageData", "PlayerDashBoardDetails", ex.Message);
            }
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
                imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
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
            if (objGroupPermission.EDITCMSCREDITACCOUNT)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('Credit');", true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Credit", "parent.PumaMessage('Account is Credit - ID and Address Updates Allowed Only with Permission','Credit');", true);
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
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "parent.LaunchConfiguredExclusion('MasterPopUp','ViewConfigurableExclusion_Popup.aspx?Child=179&mode=view','" + Globalize(CONFIGURABLE_EXCLUSION_HEADER_KEY).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE) + str_UniversalPlayerID + "','" + str_UniversalPlayerID + "','700');", true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "parent.PumaMessage('" + Globalize(GlobalResourceKeys.UNAUTHORIZED_ACCESS_MESSAGE_KEY) + "','Configurable Exclusion');", true);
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

                if (_Deceased || Merge || Archived)
                {
                    string jsMethod = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), GlobalConstants.FUNCTIONNOTALLOWED);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalConstants.BAD_PIN_HEADER, jsMethod, true);
                }
                else if (unlockPinRestricted != null && unlockPinRestricted.IsRestricted)
                {
                    string message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, unlockPinRestricted.ExclusionPlan != null ? unlockPinRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
                    message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                    string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalConstants.BAD_PIN_HEADER, method, true);
                }
                else
                {
                    Session["UnlockPin"] = 1;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('RESETPIN');", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPinLock_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        protected void btnLt_Click(object sender, EventArgs e)
        {
            if (objGroupPermission.EDITCMSCREDITACCOUNT)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('Limited');", true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Limited", "parent.PumaMessage('Account is Limited - ID and Address Updates Allowed Only with Permission','Limited');", true);
        }

        #region // Frozen Buckets  

        #region // Page Events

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
                    MessageLabel.Text = Localize("MSG_SELECT_BUCKET");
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
                MessageLabel.Text = Localize("MSG_UNABLE_TO_UNFREEZE");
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

        #endregion

        #region // Private Methods 
        /// <summary>
        /// Binds data to specific feilds
        /// </summary>
        /// <param name="PromoAwardId"></param>
        private void BindDataGrid()
        {
            try
            {
                List<PlayerFrozenBucket> playerFrozenBuckets = new List<PlayerFrozenBucket>();

                TimeZoneInfo localZone = null;
                if (base.Session["TimeZone"] != null)
                {
                    localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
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
                    bucketViewInfos.AddRange(bucketViewCollection.CheckBucketViewPermission(bucketViewCollection, adGroupList));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketViewInfo", "PlayerDashBoardDetails.aspx", ex.Message);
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

        #endregion

        #endregion

    }
}
