using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.PlayerPin;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Newtonsoft.Json;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using static System.String;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using static ATI.Loyalty.WebApp.Resources.Resource;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    ///
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class PlayerDashBoard : BasePage
    {
        #region Private Constants

        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        private const string PLAYER_DASHBOARD = "PlayerDashBoard";
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string AD_GROUP_LIST = "ADGroupList";
        private const string UNIVERSAL_PLAYER_ID = "UPlayerId";
        private const string PLAYER_ID = "PlayerId";
        private const string DASHBOARD_PLAYER_INFO = "DashBoardPlayerInfo";
        private const string STR_UNIVERSAL_PLAYER_ID = "str_UniversalPlayerID";
        private const string IS_CREDIT_OR_LIMITED = "IsCreditOrLimited";
        private const string IS_CREDIT = "IsCredit";
        private const string IS_LIMITED = "IsLimited";
        private const string MERGE_SURVIVOR = "MergeSurvivor";
        private const string LBL_CONTENT = "lblContent";
        private const string COMMENTS_FOR = "Comments for ";
        private const string COMMENT_HEADER = "CommentHeader";
        private const string PASSWORD_VALIDILITY_1 = "PasswordValidity1";
        private const string OVERRIDE_REASON = "OverrideReason";
        private const string REASON_ID = "ID";
        private const string SELECT_REASON = "Select Reason";
        private const string DEFAULT_PROP = "DefaultProp";
        private const string PROPERTY_ID = "PropertyID";
        private const string FLAG_POP = "flagPop";
        private const string PLAYER_PIN_INFO = "PlayerPinInfo";
        private const string PAGE_LOAD = "Page_Load";
        private const string STANDARD_CARD_PRINTING = "StandardCardPrinting";
        private const string CONFIG_VALUE_1 = "ConfigValue1";
        private const string TRACK_1 = "Track1";
        private const string TRACK_2 = "Track2";
        private const string PLAYER_FUNCTION = "PlayerFunction";
        private const string STEP_1 = "Step1";
        private const string STEP_2 = "Step2";
        private const string EXPIRED_ID = "ExpiredId";
        private const string PLAYER_IDENTIFICATION_ID = "PlayerIdentificationID";
        private const string TEMP_ADDRESS_FLAG = "TempAddressFlag";
        private const string DISPLAY = "display";
        private const string BLOCK = "block";
        private const string NONE = "none";
        private const string AUTH_PASSWORD = "AuthPassword";
        private const string AUTH_COMMENTS = "AuthComments";
        private const string AUTH_REASON = "AuthReason";
        private const string TIMER = "Timer";
        private const string ONE = "1";
        private const string AUTH_ADJUST = "AuthAdjust";
        private const string DO_OVERRIDE_ACTION = "DoOverrideAction";
        private const string TIER_REASON = "TierReason";
        private const string LINKPLAYER_REASON = "LinkPlayerReason";
        private const int NINE_DIGIT_PLAYERID = 9;
        private const string CLOSING_BRACKETS = ");";        
        /// <summary>
        /// The issuecomp
        /// </summary>
        private const string ISSUECOMP = "IssueComp";

        /// <summary>
        /// The Archived alert
        /// </summary>
        private const string ARCHIVEDALERT = "ARCHIVEDALERT";

        /// <summary>
        /// The warn message
        /// </summary>
        /// 
        private const string NotAllowedAccountStatus = "NotAllowedAccountStatus";
        #endregion Private Constants

        #region MemberDeclaration

        private const string DEFAULT_PROPERTY = "DefaultProp";
        private const string PLAYERSTATUS_INACTIVE = "Inactive";
        private const string PLAYERSTATUS_ACTIVE = "Active";
        private const string SECONDARY_AUTH_CONFIG_CODE = "SecondaryUserAuthorization";
        private const string YES = "Y";
        private const string KioskManagerURL = "KioskManagerURL";
        private const string PlayerLookupURL = "PlayerLookupURL";
        private const string ARCHIVED = "ARCHIVED";

        /// <summary>
        /// The deceasedplayer launchwindow
        /// </summary>
        private const string DECEASEDPLAYER_LAUNCHWINDOW = "launchWindow('#dialog1','BadProfile_PopUp.aspx?Child=2','DECEASED/INACTIVE PLAYER',";

        private string _loginName;

        private ExclusionManagementManager _manager;

        /// <summary>
        /// The ds address
        /// </summary>
        private DataSet dsAddress = new DataSet();

        /// <summary>
        /// The ds property
        /// </summary>
        private DataSet dsProperty = new DataSet();

        /// <summary>
        /// The ds sysnc
        /// </summary>
        private DataSet dsSysnc = new DataSet();

        /// <summary>
        /// The string universal player identifier
        /// </summary>
        private string str_UniversalPlayerID = string.Empty;

        /// <summary>
        /// The player information
        /// </summary>
        private string playerInfo = string.Empty;

        /// <summary>
        /// The player information load
        /// </summary>
        private string playerInfoLoad = string.Empty;

        /// <summary>
        /// The player property identifier
        /// </summary>
        private string playerPropertyId = string.Empty;

        /// <summary>
        /// The login name
        /// </summary>
        private string LoginName = string.Empty;

        /// <summary>
        /// The object player manager
        /// </summary>
        private PlayerManager objPlayerManager = new PlayerManager();

        /// <summary>
        /// The host detail dal
        /// </summary>
        private readonly HostDetailDAL _hostDetailDal = new HostDetailDAL();

        /// <summary>
        /// The player identifier
        /// </summary>
        private long playerID = 0;

        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo objGroupPermission;

        private SessionInfo objSessionInfo;

        private bool accessDAP = false;
        private string _action = string.Empty;
        private readonly AccessControlDAL _objACD = new AccessControlDAL();
        IExclusionManager _exclusionManager;
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="PlayerDashBoard"/> is dap.
        /// </summary>
        /// <value>
        ///   <c>true</c> if dap; otherwise, <c>false</c>.
        /// </value>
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
                    playerID = Convert.ToInt64(Session[PLAYER_ID].ToString());
                    List<PlayerExclusionFlagStatus> exclusionFlagStatus = _manager.GetPatronExclusionsPlanStatus(playerID, clientTime);
                    if (exclusionFlagStatus != null && exclusionFlagStatus.Any())
                    {
                        var dapStatus = exclusionFlagStatus.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == false && x.IsConfigurableExclusion == false).FirstOrDefault();
                        if (dapStatus != null)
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

        /// <summary>
        /// Gets or sets a value indicating whether [property dap].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [property dap]; otherwise, <c>false</c>.
        /// </value>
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
                    playerID = Convert.ToInt64(Session[PLAYER_ID].ToString());
                    List<PlayerExclusionFlagStatus> exclusionFlagStatus = _manager.GetPatronExclusionsPlanStatus(playerID, clientTime);
                    if (exclusionFlagStatus != null && exclusionFlagStatus.Any())
                    {
                        var prop86Status = exclusionFlagStatus.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == true && x.IsConfigurableExclusion == false).FirstOrDefault();
                        if (prop86Status != null)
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

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="PlayerDashBoard"/> is deceased.
        /// </summary>
        /// <value>
        ///   <c>true</c> if deceased; otherwise, <c>false</c>.
        /// </value>
        private bool _Deceased
        {
            get
            {
                if (Session["Deceased"] != null)
                {
                    return (bool)Session["Deceased"];
                }
                else
                {
                    playerID = Convert.ToInt64(Session[PLAYER_ID].ToString());
                    PlayerManager objPlayerManager = new PlayerManager();
                    _Deceased = objPlayerManager.PlayerDeceased(playerID);
                    return _Deceased;
                }
            }
            set
            {
                Session["Deceased"] = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is merge victim.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is merge victim; otherwise, <c>false</c>.
        /// </value>
        private bool _IsMergeVictim
        {
            get
            {
                if (Session["IsMergeVictim"] != null)
                {
                    return (bool)Session["IsMergeVictim"];
                }
                else
                {
                    playerID = Convert.ToInt64(Session[PLAYER_ID].ToString());
                    MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                    bool result = _IsMergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(playerID);
                    return result;
                }
            }
            set
            {
                Session["IsMergeVictim"] = value;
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
                    DataTable dtPlayerArchivalStatus = null;
                    dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(playerID);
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

        private AccessControlManager _accessControlManager = new AccessControlManager();

        //use by javascript to open kisok manager in a new window
        //both value need to be kept when user click to diff page.
        public static string KioskURL { get; set; } = null;

        public static string Browser { get; set; } = null;

        #endregion MemberDeclaration

        #region Events
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            LoggingManager.WriteInfo("PlayerDashBoard.aspx load start");
            if (Session["IsCloseButton"] != null)
            {
                if (Convert.ToBoolean(Session["IsCloseButton"]))
                {
                    Session["PlayerId"] = null;
                    Response.Redirect("Home.aspx", true);
                }
            }
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
            }
            Session[PLAYER_DASHBOARD] = 1;
            if (Session[USER_SESSION_DATA] == null)
            {
                Response.Redirect("Login.aspx");
            }
            if (Request.QueryString["UPlayerId"] != null)
            {
                str_UniversalPlayerID = Request.QueryString["UPlayerId"];
            }
            _manager = new ExclusionManagementManager();

            hidUserName.Value = ((SessionInfo)Session["UserSessionData"]).LoginName;
            hidUserDefaultProp.Value = Convert.ToString(Session["DefaultProp"]);
            if (!IsPostBack)
            {
                LoggingManager.WriteInfo("PlayerDashBoard.aspx load first time start");
                //Get Permission
                string _GroupList = string.Empty;
                if (Session[AD_GROUP_LIST] != null)
                {
                    _GroupList = Convert.ToString(Session[AD_GROUP_LIST]);
                }                
                GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();

                LoggingManager.WriteInfo("PlayerDashBoard.aspx GetFilteredGroupPermissions start");

                if (Session[GROUP_PERMISSION] != null)
                {
                    objGroupPermissionInfo = (GroupPermissionInfo)Session[GROUP_PERMISSION];
                }
                else
                {
                    GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
                    objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                }
                LoggingManager.WriteInfo("PlayerDashBoard.aspx GetFilteredGroupPermissions end");
                dvOffers.Visible = objGroupPermissionInfo.VIEWOFFERSTAB;

                dvPromotion.Visible = objGroupPermissionInfo.VIEWPROMOTIONSTAB;

                dvTrips.Visible = objGroupPermissionInfo.VIEWTRIPSTAB;
                dvTierHistory.Visible = objGroupPermissionInfo.VIEWTIERHISTORYTAB;
                dvTierPtEarn.Visible = objGroupPermissionInfo.VIEWTIERPOINTEARNINGSTAB;

                dvCompEarn.Visible = objGroupPermissionInfo.VIEWCOMPEARNINGSTAB;

                dvRunningBalance.Visible = objGroupPermissionInfo.VIEWRUNNINGBALANCESTAB;
                dvPendingEarnings.Visible = objGroupPermissionInfo.VIEWPENDINGEARN;
                dvGift.Visible = objGroupPermissionInfo.VIEWGIFTTAB;
                dvGift.Visible = objGroupPermissionInfo.VIEWBUCKETVIEW;
                divBucketAward.Visible = objGroupPermissionInfo.VIEWAWARDSTAB;
                divOverflowEarning.Visible = objGroupPermissionInfo.VIEWOVERFLOWRATINGS;
                dvDiscretionaryComps.Visible = objGroupPermissionInfo.VIEWDISCRETIONARYCOMPTAB;
                divContactInformation.Visible = objGroupPermissionInfo.VIEWCONTACTINFOTAB;
                dvEventBlock.Visible = objGroupPermissionInfo.EBM_EVENTBLOCKVIEW;
                dvPlayPlus.Visible = objGroupPermissionInfo.VIEWPLAYPLUS;
                dvDiscounts.Visible = objGroupPermissionInfo.VIEWPLAYERDISCOUNTS;
                dvGroups.Visible = objGroupPermissionInfo.VIEWPLAYERGROUPSTAB;

                SessionInfo objSessionInfoNew = new SessionInfo();
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                _loginName = objSessionInfoNew.LoginName;

                LoggingManager.WriteInfo("PlayerDashBoard.aspx SetupKisokManagerTab start");
                SetupKisokManagerTab(objGroupPermissionInfo);
                LoggingManager.WriteInfo("PlayerDashBoard.aspx SetupKisokManagerTab end");
                dvPBTDownload.Visible = objGroupPermissionInfo.VIEWPROMOTRANSACTIONSTAB;
                Session["ViewNineDigitExternalID"] = objGroupPermissionInfo.VIEWNINEDIGITEXTERNALID;

                dvPlayerEarnings.Visible = objGroupPermissionInfo.VIEWPLAYERBUCKETEARNING;

                //Custome Content
                CustomButtonConfigurationManager _CustomButtonConfigManager = new CustomButtonConfigurationManager();

                LoggingManager.WriteInfo("PlayerDashBoard.aspx GetCustomButtonDetail start");
                List<CustomButtonConfigurationEntity> objCustomContent = _CustomButtonConfigManager.GetCustomButtonDetail(new CustomButtonConfigurationEntity { Active = true });
                LoggingManager.WriteInfo("PlayerDashBoard.aspx GetCustomButtonDetail end");

                LoggingManager.WriteInfo("singh:CustomButtonConfigurationManager end");
                dvCustomContent1.InnerText = objCustomContent.Where(x => x.ID == 1 && x.Dashboard == true).Select(u => u.DisplayName).FirstOrDefault();
                dvCustomContent1.Visible = objGroupPermissionInfo.VIEW_CUSTOMCONTENT1 == true ? (objCustomContent.Where(x => x.ID == 1 && x.Dashboard == true).Count() > 0) ? true : false : false;

                dvCustomContent2.InnerText = objCustomContent.Where(x => x.ID == 2 && x.Dashboard == true).Select(u => u.DisplayName).FirstOrDefault();
                dvCustomContent2.Visible = objGroupPermissionInfo.VIEW_CUSTOMCONTENT2 == true ? (objCustomContent.Where(x => x.ID == 2 && x.Dashboard == true).Count() > 0) ? true : false : false;

                dvCustomContent3.InnerText = objCustomContent.Where(x => x.ID == 3 && x.Dashboard == true).Select(u => u.DisplayName).FirstOrDefault();
                dvCustomContent3.Visible = objGroupPermissionInfo.VIEW_CUSTOMCONTENT3 == true ? (objCustomContent.Where(x => x.ID == 3 && x.Dashboard == true).Count() > 0) ? true : false : false;

                dvCustomContent4.InnerText = objCustomContent.Where(x => x.ID == 4 && x.Dashboard == true).Select(u => u.DisplayName).FirstOrDefault();
                dvCustomContent4.Visible = objGroupPermissionInfo.VIEW_CUSTOMCONTENT4 == true ? (objCustomContent.Where(x => x.ID == 4 && x.Dashboard == true).Count() > 0) ? true : false : false;

                dvCustomContent5.InnerText = objCustomContent.Where(x => x.ID == 5 && x.Dashboard == true).Select(u => u.DisplayName).FirstOrDefault();
                dvCustomContent5.Visible = objGroupPermissionInfo.VIEW_CUSTOMCONTENT5 == true ? (objCustomContent.Where(x => x.ID == 5 && x.Dashboard == true).Count() > 0) ? true : false : false;

                dvCustomContent6.InnerText = objCustomContent.Where(x => x.ID == 6 && x.Dashboard == true).Select(u => u.DisplayName).FirstOrDefault();
                dvCustomContent6.Visible = objGroupPermissionInfo.VIEW_CUSTOMCONTENT6 == true ? (objCustomContent.Where(x => x.ID == 6 && x.Dashboard == true).Count() > 0) ? true : false : false;

            }

            if (Request.QueryString[UNIVERSAL_PLAYER_ID] != null)
            {
                str_UniversalPlayerID = Request.QueryString[UNIVERSAL_PLAYER_ID];                
                try
                {
                    #region HidingTierInfoInCaseOfExclusion
                    playerID = Convert.ToInt64(Session["PlayerId"].ToString());
                    // DAP Player    
                    DateTime clientTime = DateTime.Now;
                    if (Session["TimeZone"] != null)
                    {
                        {
                            TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById(Session["TimeZone"].ToString());
                            clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
                        }
                        _manager = new ExclusionManagementManager();

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx GetPatronExclusionsPlanStatus start for hiding tier info");
                        List<PlayerExclusionFlagStatus> exclusionFlagStatus = _manager.GetPatronExclusionsPlanStatus(playerID, clientTime);

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx GetPatronExclusionsPlanStatus end for hiding tier info");
                        if (exclusionFlagStatus != null && exclusionFlagStatus.Any())
                        {
                            var dapStatus = exclusionFlagStatus.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == false && x.IsConfigurableExclusion == false).FirstOrDefault();
                            if (dapStatus != null)
                            {
                                _Dap = true;
                                Session["AccessDap"] = true;
                                accessDAP = true;
                            }
                        }
                        else
                        {
                            _Dap = false;
                            Session["AccessDap"] = false;
                            accessDAP = false;
                        }
                    }
                    // Deceased Player
                    _Deceased = objPlayerManager.PlayerDeceased(Convert.ToInt64(Session[PLAYER_ID]));
                    //Archived                    
                    PlayerArchivalStatusDAL objPlayerArchivalStatus = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
                    DataTable dtPlayerArchivalStatus = null;
                    dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(playerID);
                    if ((dtPlayerArchivalStatus?.Rows?.Count ?? 0) > 0)
                    {
                        Archived = String.IsNullOrEmpty(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString()) ? false : Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString());
                    }
                    if ((_Dap & !objGroupPermission.DAPOVERRIDE) || _Deceased || Archived)
                    {
                        UcPlayerDashBoardDetails.ControlTierDetailsDisplay(false);
                    }
                    else
                    {
                        UcPlayerDashBoardDetails.ControlTierDetailsDisplay(true);
                    }                    
                    #endregion

                    if (Request.QueryString[PLAYER_ID] != null && Request.QueryString[PLAYER_ID] != GlobalConstants.ZERO)
                    {
                        playerID = Convert.ToInt64(Request.QueryString[PLAYER_ID]);
                        Session[PLAYER_ID] = playerID;
                    }
                    else
                    {
                        LoggingManager.WriteInfo("PlayerDashBoard.aspx getPlayerInfo start");

                        //Session[PLAYER_INFO] = PlayerDAL.getPlayerInfo(str_UniversalPlayerID);
                        var playerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID).FirstOrDefault();

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx getPlayerInfo end");
                        if (playerInfo != null)
                        {

                            LoggingManager.WriteInfo("PlayerDashBoard.aspx redirecting again to same page");
                            string externalPlayerID = string.Empty;
                            Session["IsCloseButton"] = null;
                            Response.Redirect("PlayerDashBoard.aspx?UPlayerId=" +
                                              StringModifier.AdjustUniversalPlayerIdLength(str_UniversalPlayerID, out externalPlayerID) + "&PlayerId=" +
                                              playerInfo.PlayerProfileId.ToString(), true);
                            playerID = playerInfo.PlayerProfileId;
                            Session[PLAYER_ID] = playerID;
                        }
                        else
                        {
                            Response.Redirect("~/Home.aspx", true);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(PAGE_LOAD, DASHBOARD_PLAYER_INFO, ex.Message);
                }
                Session[STR_UNIVERSAL_PLAYER_ID] = str_UniversalPlayerID.ToUpper().Trim();
                // DisplayOverride();
                hidkey.Value = Cryptography.EncryptString(ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString);
                hidplayer.Value = Convert.ToString(Session[STR_UNIVERSAL_PLAYER_ID]);

                if (!IsPostBack)
                {
                    List<PlayerInfo> lstPlayerInfo=new List<PlayerInfo>();
                    LoggingManager.WriteInfo("PlayerDashBoard.aspx first time load");
                    if (!IsNullOrWhiteSpace(str_UniversalPlayerID))
                    {
                        LoggingManager.WriteInfo("PlayerDashBoard.aspx getPlayerInfo start");

                        lstPlayerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID.Trim());
                        Session[PLAYER_INFO] = lstPlayerInfo.Any()? lstPlayerInfo : null;

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx getPlayerInfo end");
                        if (lstPlayerInfo.Count > 0)
                        {
                            Session[IS_CREDIT_OR_LIMITED] = lstPlayerInfo[0].IsCreditOrLimited;
                            Session[IS_CREDIT] = lstPlayerInfo[0].IsCredit;
                            Session[IS_LIMITED] = lstPlayerInfo[0].IsLimited;
                            ViewState[MERGE_SURVIVOR] = lstPlayerInfo[0].SurvivorPlayerId.Trim();
                            Label lbl = (Label)Master.FindControl(LBL_CONTENT);
                            string UvPlayerId = lstPlayerInfo[0].IdentificationValue;

                            string playrInfo = string.Empty;
                            if (UvPlayerId.Trim().Length == 9)
                            {
                                UvPlayerId = objPlayerManager.ConvertFromNineDigitPlayerID(UvPlayerId.Trim());
                            }
                            lbl.Text = " - " + UvPlayerId + " - " + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(lstPlayerInfo[0].MIDDLENAME);
                            playrInfo = $" - {UvPlayerId} - {CultureInfo.CurrentCulture.TextInfo.ToTitleCase(lstPlayerInfo[0].MIDDLENAME)}";
                            Session["PlayerInfo"] = playrInfo;

                            var middele = lstPlayerInfo[0].MIDDLENAME.Replace("'", "`");
                            hdnCommentHeader.Value = COMMENTS_FOR + middele + " - " + lstPlayerInfo[0].IdentificationValue;
                            Session[COMMENT_HEADER] = COMMENTS_FOR + middele + " - " + lstPlayerInfo[0].IdentificationValue;

                            //For Host Popup
                            hdnHostDetailHeader.Value = "Hosts for " + middele + " - " + str_UniversalPlayerID;
                            hdnPlayerID.Value = playerID.ToString();
                            hdnTierDisplayName.Value = "Tier";
                            hdnPlayerNameUniversal.Value = lstPlayerInfo[0].FIRSTNAME + " " + lstPlayerInfo[0].LASTNAME + " - " + str_UniversalPlayerID;
                            Session["PlayerNameUniversal"] = hdnPlayerNameUniversal.Value;
                            hidPlayerName.Value = lstPlayerInfo[0].MIDDLENAME;
                        }
                    }

                    ViewState[PASSWORD_VALIDILITY_1] = 0;


                    // DAP Player    
                    DateTime clientTime = DateTime.Now;
                    if (Session["TimeZone"] != null)
                    {
                        {
                            TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById(Session["TimeZone"].ToString());
                            clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
                        }
                        _manager = new ExclusionManagementManager();

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx GetPatronExclusionsPlanStatus start");
                        List<PlayerExclusionFlagStatus> exclusionFlagStatus = _manager.GetPatronExclusionsPlanStatus(playerID, clientTime);

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx GetPatronExclusionsPlanStatus end"); ;
                        if (exclusionFlagStatus != null && exclusionFlagStatus.Any())
                        {
                            var dapStatus = exclusionFlagStatus.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == false && x.IsConfigurableExclusion == false).FirstOrDefault();
                            if (dapStatus != null)
                            {
                                _Dap = true;
                                Session["AccessDap"] = true;
                                accessDAP = true;
                            }
                        }
                        else
                        {
                            _Dap = false;
                            Session["AccessDap"] = false;
                            accessDAP = false;
                        }

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx GetPropertyDAPbyPlayerID start");
                        // Property DAP
                        PropertyDAPPlanDAL objPropDapdal = new PropertyDAPPlanDAL();
                        DataSet dsPropertyDapGrid = objPropDapdal.GetPropertyDAPbyPlayerID(Convert.ToInt64(Session[PLAYER_ID]));

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx GetPropertyDAPbyPlayerID end");
                        if (dsPropertyDapGrid != null)
                        {
                            if (dsPropertyDapGrid.Tables.Count > 0)
                            {
                                if (dsPropertyDapGrid.Tables[0].Rows.Count > 0)
                                {
                                    long propertyID = Convert.ToInt64(Session[DEFAULT_PROP]);
                                    bool IsDefaultExist = dsPropertyDapGrid.Tables[0].AsEnumerable().Any(row => propertyID == row.Field<long>(PROPERTY_ID));
                                    if (IsDefaultExist && !objGroupPermission.DAPPROPOVERRIDE)
                                        _PropertyDap = true;
                                }
                            }
                        }

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx PlayerDeceased start");
                        // Deceased Player
                        _Deceased = objPlayerManager.PlayerDeceased(Convert.ToInt64(Session[PLAYER_ID]));

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx PlayerDeceased end");
                        // MergeVictim Player
                        MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx IsPlayerMergeVictim start");
                        _IsMergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(Convert.ToInt64(Session["PlayerId"]));

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx IsPlayerMergeVictim start");
                        if (Session["IsPlayerSearched"] != null && Convert.ToBoolean(Session["IsPlayerSearched"]))
                        {
                            LoggingManager.WriteInfo("PlayerDashBoard.aspx insertPlayerAccessLog start");
                            if (_Dap || _Deceased || _IsMergeVictim || accessDAP || Archived)
                            {
                                _accessControlManager.insertPlayerAccessLog(DateTime.Now, str_UniversalPlayerID, _loginName, Convert.ToInt64(Session[DEFAULT_PROPERTY]), PLAYERSTATUS_INACTIVE, false, "LoyaltyWebApp_PlayerDashboard");
                            }
                            else
                                _accessControlManager.insertPlayerAccessLog(DateTime.Now, str_UniversalPlayerID, _loginName, Convert.ToInt64(Session[DEFAULT_PROPERTY]), PLAYERSTATUS_ACTIVE, false, "LoyaltyWebApp_PlayerDashboard");

                            LoggingManager.WriteInfo("PlayerDashBoard.aspx insertPlayerAccessLog end");
                        }
                        try
                        {
                            if (Session[FLAG_POP] == null)
                            {                                                               
                                if (playerID != 0)
                                {
                                    PlayerPin.PlayerPin objPin = new PlayerPin.PlayerPin();
                                    objPin.ConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();
                                    objPin.PlayerID = playerID;
                                    objPin.EncryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                                    objPin.GetPin();
                                    if (objPin != null)
                                    {
                                        Session[PLAYER_PIN_INFO] = objPin;
                                    }
                                }

                                LoggingManager.WriteInfo("PlayerDashBoard.aspx GetPropertType start");
                                GetPropertType(playerID);
                                LoggingManager.WriteInfo("PlayerDashBoard.aspx GetPropertType end");
                                LoggingManager.WriteInfo("PlayerDashBoard.aspx GetTierDetails start");
                                GetTierDetails(playerID);
                                LoggingManager.WriteInfo("PlayerDashBoard.aspx GetTierDetails end");
                                LoggingManager.WriteInfo("PlayerDashBoard.aspx GetPlayedProperty start");
                                GetPlayedProperty(playerID);

                                LoggingManager.WriteInfo("PlayerDashBoard.aspx GetPlayedProperty end");
                                // ScriptManager.RegisterStartupScript(Page, this.GetType(), "doTimerSync", "doTimerSync();", true);
                                //ifrContent.Attributes.Add("src", "PlayerDashBoardDetails.aspx");
                                // hdnTabName.Value = "ctl00_ContentPlaceHolder1_dvPlayer";
                            }
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog(PAGE_LOAD, DASHBOARD_PLAYER_INFO, ex.Message);
                        }

                        // For ConfigCode StandardCardPrinting
                        try
                        {
                            LoggingManager.WriteInfo("PlayerDashBoard.aspx GetPlayedProperty start");
                            GetPlayedProperty(playerID);
                            LoggingManager.WriteInfo("PlayerDashBoard.aspx GetPlayedProperty end");
                            DataSet dsStandardCardPrinting = null;

                            string playerFullName = string.Empty;
                            string ConfigValStandardCardPrinting = string.Empty;
                            List<PlayerInfo> lstPlayerTierInfo = new List<PlayerInfo>();

                            LoggingManager.WriteInfo("PlayerDashBoard.aspx getPlayerTierInfo start");
                            lstPlayerTierInfo = PlayerDAL.getPlayerTierInfo(str_UniversalPlayerID.Trim());

                            LoggingManager.WriteInfo("PlayerDashBoard.aspx getPlayerTierInfo end");

                            LoggingManager.WriteInfo("PlayerDashBoard.aspx GetConfigInfoByCode start");
                            dsStandardCardPrinting = ConfigDetailsDAL.GetConfigInfoByCode(STANDARD_CARD_PRINTING);
                            LoggingManager.WriteInfo("PlayerDashBoard.aspx GetConfigInfoByCode end");
                            if (lstPlayerTierInfo.Count > 0)
                                hidTierExpiration.Value = lstPlayerTierInfo[0].EXPIRATIONDATE.ToShortDateString();

                            if (dsStandardCardPrinting != null && dsStandardCardPrinting.Tables[0].Rows.Count > 0)
                                ConfigValStandardCardPrinting = Convert.ToString(dsStandardCardPrinting.Tables[0].Rows[0][CONFIG_VALUE_1].ToString());

                            hidStndCardPrint.Value = ConfigValStandardCardPrinting.ToUpper();

                            LoggingManager.WriteInfo("PlayerDashBoard.aspx CanPrintExpireDate start");
                            hidCanPrint.Value = PlayerDAL.CanPrintExpireDate(playerID).ToString();

                            LoggingManager.WriteInfo("PlayerDashBoard.aspx CanPrintExpireDate end");
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog(PAGE_LOAD, DASHBOARD_PLAYER_INFO, ex.Message);
                        }
                    }
                    else
                    {
                        if (str_UniversalPlayerID != Empty)
                        {                            
                            if (lstPlayerInfo.Count > 0)
                            {
                                Label lbl = (Label)Master.FindControl(LBL_CONTENT);
                                string UvPlayerId = lstPlayerInfo[0].IdentificationValue;

                                if (UvPlayerId.Trim().Length == 9)
                                {
                                    UvPlayerId = objPlayerManager.ConvertFromNineDigitPlayerID(UvPlayerId.Trim());
                                }
                                if (!string.IsNullOrEmpty(lstPlayerInfo[0].NineDigitExternalID.ToString()) && Convert.ToBoolean(Session["ViewNineDigitExternalID"]))
                                {
                                    lbl.Text = " - " + UvPlayerId + " - " + lstPlayerInfo[0].NineDigitExternalID.ToString() + " - " + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(lstPlayerInfo[0].MIDDLENAME);
                                }
                                else
                                {
                                    lbl.Text = " - " + UvPlayerId + " - " + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(lstPlayerInfo[0].MIDDLENAME);
                                }
                            }
                        }
                    }

                }

                //ScriptManager.RegisterStartupScript(Page, this.GetType(), "ChangeColor", "ChangeColor('" + hdnTabName.Value + "');", true);

                if (!Page.IsPostBack)
                {
                    Session[EXPIRED_ID] = null;
                    try
                    {
                        LoggingManager.WriteInfo("PlayerDashBoard.aspx GetIndentificationValidationCheck start");
                        DataSet _checkIdentityficationExpired = PlayerDAL.GetIndentificationValidationCheck(playerID);

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx GetIndentificationValidationCheck end");
                        if (_checkIdentityficationExpired != null)
                        {
                            if (_checkIdentityficationExpired.Tables.Count > 0)
                            {
                                if (_checkIdentityficationExpired.Tables[0].Rows.Count > 0)
                                {
                                    string id = _checkIdentityficationExpired.Tables[0].Rows[0][PLAYER_IDENTIFICATION_ID].ToString();
                                    if (id != String.Empty)
                                    {
                                        Int64 identificationid = Convert.ToInt64(id);
                                        Session[EXPIRED_ID] = id;
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("_checkIdentityficationExpired", "Check Identityfication Expired", ex.Message);
                    }
                }

                if (!Page.IsPostBack)
                {
                    Session[App_Constants.AppConstants.TemporaryPlayer] = null;
                    try
                    {
                        LoggingManager.WriteInfo("PlayerDashBoard.aspx GetTempPlayerDetails start");
                        DataSet _checkTempPlayer = PlayerDAL.GetTempPlayerDetails(playerID);

                        LoggingManager.WriteInfo("PlayerDashBoard.aspx GetTempPlayerDetails end");
                        if (_checkTempPlayer != null)
                        {
                            if (_checkTempPlayer.Tables.Count > 0)
                            {
                                if (_checkTempPlayer.Tables[0].Rows.Count > 0)
                                {
                                    bool id = Convert.ToBoolean(_checkTempPlayer.Tables[0].Rows[0][App_Constants.AppConstants.TemporaryPlayer]);
                                    if (id)
                                    {
                                        Session[App_Constants.AppConstants.TemporaryPlayer] = id;
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("_checkTempPlayer", "Check Temp Player", ex.Message);
                    }
                }
                Session[TEMP_ADDRESS_FLAG] = null;
                try
                {
                    LoggingManager.WriteInfo("PlayerDashBoard.aspx CheckTempAddressFlag start");
                    Session[TEMP_ADDRESS_FLAG] = PlayerDAL.CheckTempAddressFlag(playerID);

                    LoggingManager.WriteInfo("PlayerDashBoard.aspx CheckTempAddressFlag end");
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("Check Temp Address", PLAYER_DASHBOARD, ex.Message);
                }
                // }
            }
            else
            {
                Response.Redirect("~/Home.aspx", true);
            }
            Session["SelectedTheoWinGraphType"] = null;
            Session["TierPointBucketViewId"] = null;
            Session["TierPointDataPrecision"] = null;
            Session["IsPlayerSearched"] = null;
            LoggingManager.WriteInfo("PlayerDashBoard.aspx load end");
        }


        private void SetupKisokManagerTab(GroupPermissionInfo objGroupPermissionInfo)
        {
            if (objGroupPermissionInfo.VIEWKIOSKPROMOTIONSTAB)
            {
                try
                {
                    SessionInfo objSessionInfoNew;
                    objSessionInfoNew = (SessionInfo)Session["UserSessionData"];

                    UserSessionManager objUserSessionManager = new UserSessionManager();
                    UserSessionInfo objUserSessionInfo = new UserSessionInfo();
                    objUserSessionInfo.UpdatedBy = objSessionInfoNew.LoginName;

                    KioskUrl KioskManager = new PlayerManager().GetKioskUrl(objSessionInfoNew.LoginName, objSessionInfoNew.ADGroupName);
                    if (!string.IsNullOrEmpty(KioskManager.EncryptedUrl))
                    {
                        Browser = KioskManager.Browser;

                        string decryptedURL = Cryptography.DecryptString(KioskManager.EncryptedUrl);
                        if (string.IsNullOrEmpty(decryptedURL))
                        {
                            ErrorLoggerDAL.ErrorLog("Page_Load", "PlayerDashBoard.aspx.cs", "Could not decrypt Kiosk Manager URL!");
                        }
                        KioskURL = string.Format("{0}{1}", Convert.ToString(decryptedURL).Trim(), Convert.ToString(str_UniversalPlayerID).Trim());

                        KioskURL = string.Format("{0}&domain={1}&userId={2}", KioskURL, objSessionInfoNew.ADGroupName, objSessionInfoNew.LoginName);
                    }
                    else
                    {
                        Browser = string.Empty;
                        KioskURL = string.Empty;
                        ErrorLoggerDAL.ErrorLog("Page_Load", "PlayerDashBoard.aspx.cs", "KioskManagerURL url is missing!");
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("Page_Load", "PlayerDashBoard.aspx.cs", ex.Message);
                }
            }
            else
            {
                divKioskPromotions.Visible = false;
            }
        }

        /// <summary>
        /// Displays the override.
        /// </summary>
        //private void DisplayOverride()
        //{

        //    if (hdnOverrideTypeID.Value != GlobalConstants.ZERO)
        //    {
        //        try
        //        {
        //            OverrideDAL overridedal = new OverrideDAL();
        //            overridetype = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(hdnOverrideTypeID.Value))[0];
        //            pnlReason.Style.Add("display", overridetype.ShowReason ? "block" : "none");
        //            pnlComment.Style.Add("display", overridetype.ShowComment ? "block" : "none");
        //            pnlPass.Style.Add("display", overridetype.ShowPassword ? "block" : "none");
        //            pnlLoginName.Style.Add("display", overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization ? "block" : "none");
        //            reqReason.Style.Add("display", overridetype.RequireReason ? "block" : "none");
        //            reqPass.Style.Add("display", overridetype.RequirePassword ? "block" : "none");
        //            reqComment.Style.Add("display", overridetype.RequireComment ? "block" : "none");
        //            ddlAdjustChoiceCredit.Style.Add("display", "none");
        //            ddlAdjustBalance.Style.Add("display", "none");
        //            ddlLinkReason.Style.Add("display", "none");
        //            ddlTierReason.Style.Add("display", "none");
        //            ddlExclusionReason.Style.Add("display", "none");
        //            ddlAddExclusion.Style.Add("display", "none");
        //            ddlRemoveExclusion.Style.Add("display", "none");
        //            ddlAdjustEntriesReason.Style.Add("display", "none");
        //            ddlAdjustGift.Style.Add("display", "none");
        //            ddlPendingEarningReason.Style.Add("display", "none");
        //            ddlDeleteDAPReason.Style.Add("display", "none");
        //            ddlDeleteProperty86.Style.Add("display", "none");
        //            ddlPropertyDAPReason.Style.Add("display", "none");
        //            ddlEditDapAccount.Style.Add("display", "none");
        //            ddlDeleteExclusionReason.Style.Add("display", "none");
        //            ddlIssueComp.Style.Add(DISPLAY, NONE);

        //            //Overriding for Issue Comp as Secondary Auth is required in case the Limits are exhausted.
        //            if (Session[PLAYER_FUNCTION] != null)
        //            {
        //                PlayerFunction func = Session[PLAYER_FUNCTION] as PlayerFunction;
        //                if (func.FunctionValue1 == COMP_SECONDARY_AUTH || func.FunctionValue1 == DCOMP_SECONDARY_AUTH)
        //                {
        //                    overridetype.IsActiveSecondaryUserAuthorization = true;
        //                    overridetype.IsVisibleSecondaryUserAuthorization = true;
        //                    overridetype.RequirePassword = true;
        //                    overridetype.RequireComment = true;
        //                    overridetype.RequireReason = true;
        //                    overridetype.ShowComment = true;
        //                    overridetype.ShowPassword = true;
        //                    overridetype.ShowReason = true;
        //                    pnlReason.Style.Add("display", "block");
        //                    pnlComment.Style.Add("display", "block");
        //                    pnlPass.Style.Add("display", "block");
        //                    reqReason.Style.Add("display", "block");
        //                    reqPass.Style.Add("display", "block");
        //                    reqComment.Style.Add("display", "block");

        //                    pnlLoginName.Style.Add("display", overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization ? "block" : "none");
        //                }
        //            }

        //            switch ((OverRideType)Convert.ToInt64(hdnOverrideTypeID.Value))
        //            {
        //                case OverRideType.AdjustLoyaltyCredit:
        //                    ddlAdjustChoiceCredit.Style.Add(DISPLAY, BLOCK);
        //                    break;

        //                case OverRideType.AdjustBucketBalance:
        //                    //todo ddlAdjustGift.Style.Add(DISPLAY, BLOCK);
        //                    ddlAdjustBalance.Style.Add(DISPLAY, BLOCK);
        //                    break;

        //                case OverRideType.Linkplayer:
        //                case OverRideType.Unlinkplayer:
        //                    ddlLinkReason.Style.Add(DISPLAY, BLOCK);
        //                    break;

        //                case OverRideType.Adjustplayertier:
        //                    ddlTierReason.Style.Add(DISPLAY, BLOCK);
        //                    break;

        //                case OverRideType.AdjustAwarded:
        //                    ddlAdjustEntriesReason.Style.Add(DISPLAY, BLOCK);
        //                    break;

        //                case OverRideType.PendingEarnings:
        //                    ddlPendingEarningReason.Style.Add(DISPLAY, BLOCK);
        //                    break;

        //                case OverRideType.DeleteDAP:
        //                    ddlDeleteDAPReason.Style.Add(DISPLAY, BLOCK);
        //                    break;

        //                case OverRideType.DeleteProperty86:
        //                    ddlDeleteProperty86.Style.Add(DISPLAY, BLOCK);
        //                    break;

        //                case OverRideType.AddProperty86:
        //                    ddlPropertyDAPReason.Style.Add(DISPLAY, BLOCK);
        //                    break;

        //                case OverRideType.InactiveAccountAuthorization:
        //                    ddlEditDapAccount.Style.Add("display", "block");
        //                    break;

        //                case OverRideType.AddExclusion:
        //                    ddlExclusionReason.Style.Add("display", "block");
        //                    break;
        //                case OverRideType.AddConfigExclusion:
        //                    ddlAddExclusion.Style.Add("display", "block");
        //                    break;
        //                case OverRideType.RemoveConfigExclusion:
        //                    ddlRemoveExclusion.Style.Add("display", "block");
        //                    break;
        //                case OverRideType.DeleteExclusion:
        //                    ddlDeleteExclusionReason.Style.Add("display", "block");
        //                    break;

        //                case OverRideType.IssueComp:
        //                    ddlIssueComp.Style.Add(DISPLAY, BLOCK);
        //                    break;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            ErrorLoggerDAL.ErrorLog(PAGE_LOAD, DASHBOARD_PLAYER_INFO, ex.Message);
        //        }
        //    }
        //}

        /// <summary>
        /// Handles the Click event of the lnkCompsPopulate control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkCompsPopulate_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "doTimerSync", "doTimerSync();", true);
            ifrContent.Attributes.Add("src", "PlayerDashBoardDetails.aspx?IssueComp=True");
        }

        /// <summary>
        /// Handles the Click event of the imgStop control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void imgStop_Click(object sender, ImageClickEventArgs e)
        {
            Session["hdnEnroll"] = ONE;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "dvProgressHide();", true);
        }

        /// <summary>
        /// Handles the Click event of the imgStopSync control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void imgStopSync_Click(object sender, ImageClickEventArgs e)
        {
            Session["hdnSync"] = ONE;
        }

        /// <summary>
        /// Handles the Click event of the hdnLnkSync control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void hdnLnkSync_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["hdnSync"]) == GlobalConstants.ZERO)
            {
                SyncProperty();
            }
        }

        /// <summary>
        /// Handles the Click event of the lnkPlPopulate control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkPlPopulate_Click(object sender, EventArgs e)
        {
            PlayerManager objPlayerManager = new PlayerManager();
            if (Session["EarningFlag"] != null && Convert.ToBoolean(Session["EarningFlag"]))
            {
                Session["EarningFlag"] = null;
            }
            if (Session["PlayerTierFlag"] != null && Convert.ToBoolean(Session["PlayerTierFlag"]))
            {
                Session["PlayerTierFlag"] = null;
            }
        }

        /// <summary>
        /// Handles the Click event of the lnkEditEnroll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkEditEnroll_Click(object sender, EventArgs e)
        {
            try
            {
                if (Archived)
                {
                    Session[ARCHIVED] = Archived;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), ARCHIVEDALERT, "$(function(){showModelPopup('Alert', '', 'warn', '" + (string)GetGlobalResourceObject("Global", NotAllowedAccountStatus).ToString() + "');});", true);
                }
                else
                {
                    Response.Redirect("EnrollNewPlayer.aspx?Mode=Edit");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkEditEnroll_Click", "PlayerDashBoard", ex.Message);
            }
        }
        /// <summary>
        /// Handles the Click event of the btnMergeSurvivor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnMergeSurvivor_Click(object sender, EventArgs e)
        {
            PlayerManager objPlayer = new PlayerManager();
            long Ln_Flag = objPlayer.PlayerExists(Convert.ToString(ViewState[MERGE_SURVIVOR]));
            if (Ln_Flag > 0)
            {
                Session[PLAYER_ID] = Ln_Flag;
                string externalPlayerID = string.Empty;
                Session["IsCloseButton"] = null;
                Response.Redirect("PlayerDashBoard.aspx?UPlayerId=" + StringModifier.AdjustUniversalPlayerIdLength(Convert.ToString(ViewState[MERGE_SURVIVOR]), out externalPlayerID) + "&PlayerId=" + Ln_Flag, true);
            }
        }

        #endregion Events

        #region Private methods

        /// <summary>
        /// Get Property List
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        private void GetPropertType(long playerID)
        {
            dsProperty.Clear();
            ListItem lsitem;
            lsitem = new ListItem();
            lsitem.Text = "-- Select a Property --";
            lsitem.Value = GlobalConstants.ZERO;

            PropertyManager objPropertyManager = new PropertyManager();

            try
            {
                if (dsProperty != null)
                {
                    if (dsProperty.Tables.Count > 0)
                    {
                        if (dsProperty.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow row in dsProperty.Tables[0].Rows)
                            {
                                lsitem = new ListItem();
                                lsitem.Text = row["PropertyDesc"].ToString();
                                lsitem.Value = row[PROPERTY_ID].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertType", DASHBOARD_PLAYER_INFO, ex.Message);
            }
        }

        /// <summary>
        /// Get Tier Details
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        private void GetTierDetails(long PlayerID)
        {
            DataSet dsTier = new DataSet();
            ListItem lsitem;
            lsitem = new ListItem();
            lsitem.Text = "-- Select New Tier --";
            lsitem.Value = GlobalConstants.ZERO;

            try
            {
                dsTier = objPlayerManager.GetNonAdjustPlayerTier(PlayerID);

                if (dsTier != null)
                {
                    if (dsTier.Tables.Count > 0)
                    {
                        if (dsTier.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow row in dsTier.Tables[0].Rows)
                            {
                                lsitem = new ListItem();
                                lsitem.Text = row["TierName"].ToString();
                                lsitem.Value = row["TierID"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierDetails", DASHBOARD_PLAYER_INFO, ex.Message);
            }
        }

        /// <summary>
        /// Get Played Property details
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        private void GetPlayedProperty(long PlayerID)
        {
            dsSysnc.Clear();
            try
            {
                dsSysnc = objPlayerManager.GetSyncPropertyPlayed(PlayerID);
                if (dsSysnc != null)
                {
                    if (dsSysnc.Tables.Count > 0)
                    {
                        if (dsSysnc.Tables[0].Rows.Count > 0)
                        {
                            playerPropertyId = dsSysnc.Tables[0].Rows[0][PROPERTY_ID].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayedProperty", DASHBOARD_PLAYER_INFO, ex.Message);
            }
        }

        /// <summary>
        /// Synchronizes the property.
        /// </summary>
        private void SyncProperty()
        {
            // WTH ?????
            string propertyList = string.Empty;
            try
            {
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SyncProperty", "PlayerDashBoard.aspx.cs", ex.Message);
            }
            finally
            {
                Session["hdnSync"] = null;
            }
        }


        /// <summary>
        /// Exhausteds the limits.
        /// </summary>
        /// <param name="perTransactionLimitExhausted">if set to <c>true</c> [per transaction limit exhausted].</param>
        /// <param name="perUserLimitExhausted">if set to <c>true</c> [per user limit exhausted].</param>
        /// <param name="perGuestLimitExhausted">if set to <c>true</c> [per guest limit exhausted].</param>
        /// <param name="negativeLimitExhausted">if set to <c>true</c> [negative limit exhausted].</param>
        private long GetCompItemOutletProperty(long compTypeId, long compItemId, string adGroups)
        {
            List<CompItemInfo> compItems = CompDAL.GetCompItemsByOutletType(compTypeId, adGroups);
            List<CompItemInfo> compItem = null;
            long propertyId = 0;
            long outletId = 0;

            if (compItems != null && compItems.Count > 0)
            {
                compItem = compItems.Where(p => p.CompItemID == compItemId).ToList<CompItemInfo>();
                if (compItem != null && compItem.Count > 0)
                {
                    outletId = compItem[0].OutletID;
                    List<Entity.UC_X_Outlet> outlet = CompDAL.GetOutlet(outletId);
                    propertyId = outlet != null && outlet.Count > 0 ? outlet[0].PropertyID : propertyId;
                }
            }

            return propertyId;
        }

        private List<long> GetADGroupsIds()
        {
            List<long> adGroupIds = new List<long>();
            if (!string.IsNullOrWhiteSpace((string)Session[AD_GROUP_LIST]))
            {
                List<string> groupNames = Session[AD_GROUP_LIST].ToString().TrimEnd(',').Split(',').ToList<string>();
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                var groupDetails = objaccesscontrolmanager.GetActiveDirectoryGroupInfos();
                adGroupIds.AddRange(groupDetails.Where(x => groupNames.Any(y => y.Equals(x.GroupName))).Select(z => z.GroupId).ToList<long>());
            }

            return adGroupIds;
        }

        private int GetLoggedInUserADGroupsId()
        {
            int AdGroupId = 0;
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session[LOGIN_PROPERTIES];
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
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                            groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                            groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }
            if (adGroupList != null && adGroupList.Any())
            {
                var adGroup = adGroupList.Where(x => x.GroupName == objSessionInfo.ADGroups.TrimEnd(',')).FirstOrDefault();
                if (adGroup != null)
                {
                    AdGroupId = Convert.ToInt32(adGroup.GroupId);
                }
            }
            return AdGroupId;
        }

        /// <summary>
        /// Players the restriction.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="restrictions">The restriction.</param>
        /// <param name="overrideRestriction">if set to <c>true</c> [override restriction].</param>
        /// <returns></returns>
        private List<PlayerRestriction> GetPlayerRestriction(long playerId, long propertyId, List<Restrictions> restrictions, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            List<PlayerRestriction> playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, string.Empty, restrictions, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }

        /// <summary>
        /// Shows the inactive player modal.
        /// </summary>
        /// <param name="playerRestrictions">The player restriction.</param>
        /// <param name="merged">if set to <c>true</c> [merged].</param>
        /// <param name="deceased">if set to <c>true</c> [deceased].</param>
        /// <param name="header">The header.</param>
        private void ShowInactivePlayerModal(List<PlayerRestriction> playerRestrictions, bool merged, bool deceased, string header)
        {
            string message = string.Empty;
            if (merged || deceased)
            {
                message = GlobalConstants.FUNCTIONNOTALLOWED;
            }
            else if (playerRestrictions.Any(x => x.IsRestricted))
            {
                var highPriorityPlayerRestriction = playerRestrictions.OrderBy(x => x.ExclusionPlan?.Priority).FirstOrDefault();
                string planName = highPriorityPlayerRestriction.ExclusionPlan != null ? highPriorityPlayerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty;
                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, planName);
            }
            message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
            string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, header, message);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), header, method, true);
        }

        #endregion Private methods

    }

}
