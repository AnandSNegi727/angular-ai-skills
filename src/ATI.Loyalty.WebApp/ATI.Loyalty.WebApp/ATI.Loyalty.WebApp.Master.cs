using Ati.Buckets.Models.BO.Point;
using Ati.Buckets.Models.Enums;
using BUSINESS;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Business.System.Common;
using BUSINESS.DAL;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Shared.Enum;
using Microsoft.Owin.Security;
using ATI.Loyalty.WebApp.Utils;

namespace ATI.Loyalty.WebApp
{
    public partial class PUMA : System.Web.UI.MasterPage
    {
        #region Private Variable / Constants
        private const string SWIPE_AGAIN_MESSAGE = "Please swipe again.";
        private const string APP_VERSION = "AppVersion";
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        private const string PLAYER_ID = "PlayerId";
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string SESSION_LABEL_COUNT = "sessionLableCount";
        private const string PROPERTY_ID = "PropertyID";
        private const string PROPERTY_NAME = "PropertyName";
        private const string SEARCH_ID = "SearchId";
        private const string EARNING_RULE_OBJ = "EarningRuleObj";
        private const string ONE = "1";
        private const string ZERO = "0";
        private const string CHILD = "Child";
        private const string PARENT = "Parent";
        private const string CONFIG_INFO = "CofigInfo";
        private const string DEFAULT_PROP = "DefaultProp";
        private const string EARNING_RULE_BUCKET_PAGE = "/EarningRulesBuckets.aspx";
        private const string LOGIN_PAGE = "Login.aspx";
        private const string Universal_Player_Session = "str_UniversalPlayerId";
        private const string SESSION_OUT_PAGE = "SessionOut.aspx";
        private const string PROPERTY_OPTION = "Select Property";
        private const string RULE_PROGRESS = "RuleProgress";
        private const string EARNING_RULE_BUCKET_EXIT_FUNCTION = "ERconfirmExit();";
        private const string LOGGED_IN_LABEL = "Logged in as ";
        private const string SEARCH_PLAYER_REQUEST = "searchplayer";
        private const string ENROLL_PLAYER_REQUEST = "enrollnewplayer";
        private const string PLAYER_DASHBOARD_REQUEST = "playerdashboard";
        private const string CARD_SWIPE_SERVICE_URL = "TokenworksCardReaderServiceUrl";
        private const string CONFIGVAL1 = "ConfigValue1";
        private const string CARD_SWIPE_SERVICE_URL_EXTENSION = "/CardService";
        private const char BACKSLASH = '/';
        private const string TRUE = "true";
        private const string BLOCK_ID = "BlockAllocationID";
        private const string BLOCK_NAME = "BlockName";
        private const string EVENT_ID = "EventId";
        private const string EVENT_NAME = "EventName";
        private const string EVENT_NOT_ASSOCIATED = "Player is not invited to any Event.";
        private const string GET_CARD_SWIPE_JSCRIPT = "getCardSwipe();";
        private const string GET_CARD_SWIPE_METHOD = "getCardSwipe";
        private const string CLOSE_CARD_SWIPE_JSCRIPT = "closeCardSwipePopUp();";
        private const string CLOSE_CARD_SWIPE_METHOD = "closeCardSwipePopUp";
        private const string OPEN_TICKET_PICK_UP_JSCRIPT = "OpenPickUpTickets();";
        private const string OPEN_TICKET_PICK_UP_METHOD = "OpenPickUpTickets";
        private const string CLOSE_TICKET_PICK_UP_JSCRIPT = "ClosePickUpTickets();";
        private const string CLOSE_TICKET_PICK_UP_METHOD = "ClosePickUpTickets";
        private const string SHOW_AUTHORIZATION_JSCRIPT = "ShowAuthorization();";
        private const string SHOW_AUTHORIZATION_METHOD = "ShowAuthorization";
        private const string TICKETS_UNAVAILABLE_ERROR = " ticket(s) cannot be picked as Available Ticket(s) are ";
        private const string TICKET_PICKUP_ERROR = "Error occurred while picking up Tickets.";
        private const string TICKETS_PICKUP_ACCESS_DENIED = "Access Denied. You do not have appropriate permission.";
        private const string BADGE_RED_CSS = "badge bg-danger";
        private const string BADGE_GREEN_CSS = "badge bg-success dark-green";
        private const string Enroll_New_Player = "Enroll Player";
        private const string OASIS_LOYALTY = "Oasis Loyalty";
        #endregion

        #region Variables
        SessionInfo objSessionInfo = new SessionInfo();
        long PlayerId = 0;
        GroupPermissionInfo _objGroupPermission;
        EventBlockManager _eventBlockManager;
        List<EventBlockDetail> _lstBlockDetails;
        #endregion

        #region Events and Methods
        /// <summary>
        /// Gets the hidden field value.
        /// </summary>
        /// <value>
        /// The hidden field value.
        /// </value>
        public string HiddenFieldValue
        {
            get { return hidnTimeOutPeriod.Value; }
        }

        public string LoyaltyUiAllowedOrigin
        {
            get
            {
                string configuredOrigin = ConfigurationManager.AppSettings["LoyaltyUi:Origin"];
                if (!string.IsNullOrWhiteSpace(configuredOrigin))
                {
                    return configuredOrigin.Trim().TrimEnd('/');
                }

                string loyaltyUiBaseUrl = ConfigurationManager.AppSettings["LoyaltyUi:BaseUrl"];
                if (!string.IsNullOrWhiteSpace(loyaltyUiBaseUrl))
                {
                    Uri loyaltyUiUri;
                    if (Uri.TryCreate(loyaltyUiBaseUrl.Trim(), UriKind.Absolute, out loyaltyUiUri))
                    {
                        return loyaltyUiUri.GetLeftPart(UriPartial.Authority).TrimEnd('/');
                    }
                }

                string loyaltyUiLoggedOutUrl = ConfigurationManager.AppSettings["LoyaltyUi:LoggedOutUrl"];
                if (!string.IsNullOrWhiteSpace(loyaltyUiLoggedOutUrl))
                {
                    Uri loyaltyUiLoggedOutUri;
                    if (Uri.TryCreate(loyaltyUiLoggedOutUrl.Trim(), UriKind.Absolute, out loyaltyUiLoggedOutUri))
                    {
                        return loyaltyUiLoggedOutUri.GetLeftPart(UriPartial.Authority).TrimEnd('/');
                    }
                }

                return string.Empty;
            }
        }

        public string LoyaltyUiAllowedOriginForScript
        {
            get { return HttpUtility.JavaScriptStringEncode(LoyaltyUiAllowedOrigin); }
        }

        public string UnifiedLogoutUrl
        {
            get { return WebAppPageHelper.GetUnifiedLogoutUrl(Request); }
        }

        public string UnifiedLogoutUrlForScript
        {
            get { return HttpUtility.JavaScriptStringEncode(UnifiedLogoutUrl); }
        }

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                LoggingManager.WriteInfo("Master load start");
                if (IsPostBack)
                {
                    LoggingManager.WriteInfo(
                        string.Format(
                            "[LogoutSync][WebApp][Master][Page_Load.PostBack] RawUrl={0}; EventTarget={1}; EventArgument={2}; hidnTimeOutPeriod={3}; hidnWaitPeriod={4}; hdnReset={5}; Referrer={6}",
                            Request.RawUrl,
                            Request.Form["__EVENTTARGET"],
                            Request.Form["__EVENTARGUMENT"],
                            Request.Form[hidnTimeOutPeriod.UniqueID],
                            Request.Form[hidnWaitPeriod.UniqueID],
                            Request.Form[hdnReset.UniqueID],
                            Request.UrlReferrer));
                }

                if (EnsureAuthenticatedSession())
                {
                    return;
                }

                if (Session[GROUP_PERMISSIONS] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
                }

                if (Session[USER_SESSION_DATA] == null)
                {
                    RedirectToLoginOrUnifiedLogout("PageLoad.UserSessionMissing.Initial");
                    return;
                }

                #region EARNING RULE PROGRESS CHECK
                if (!IsPostBack)
                {
                    LoggingManager.WriteInfo("Master load first time");
                    Session["InvalidPassword"] = "InvalidPassword";
                    OverrideAuth.OverrideTypeID = (long)OverRideType.EventBlock;
                    wdgOverrideAuth.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    wdgWindowSuccess.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;

                    LoggingManager.WriteInfo("Master GetConfigInfoByCode start");
                    DataSet dsConfig = ConfigDetailsDAL.GetConfigInfoByCode(CARD_SWIPE_SERVICE_URL);

                    LoggingManager.WriteInfo("Master GetConfigInfoByCode end");
                    if (dsConfig != null && dsConfig.Tables != null && dsConfig.Tables.Count > 0 && dsConfig.Tables[0].Rows != null && dsConfig.Tables[0].Rows.Count > 0 && dsConfig.Tables[0].Rows[0][CONFIGVAL1] != null)
                        ServiceURL.Value = dsConfig.Tables[0].Rows[0][CONFIGVAL1].ToString().TrimEnd(BACKSLASH) + CARD_SWIPE_SERVICE_URL_EXTENSION;



                    TierConfigManager tierConfigManager = new TierConfigManager();

                    LoggingManager.WriteInfo("Master GetTierConfigSliceDetals start");
                    DataSet dsTierCount = tierConfigManager.GetTierConfigSliceDetals();

                    LoggingManager.WriteInfo("Master GetTierConfigSliceDetals end");
                    Session[SESSION_LABEL_COUNT] = dsTierCount.Tables[0].Rows.Count;

                    LoggingManager.WriteInfo("Master GetProperty start");
                    DataSet ds = PlayerDAL.GetProperty();
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            ddlProperty.DataSource = ds.Tables[0];
                            ddlProperty.DataValueField = PROPERTY_ID;
                            ddlProperty.DataTextField = PROPERTY_NAME;
                            ddlProperty.DataBind();
                            ddlProperty.Items.Insert(0, new ListItem(PROPERTY_OPTION, ZERO));
                        }
                    }
                    LoggingManager.WriteInfo("Master GetProperty end");
                    BindInHouseANDStates();
                    SetInputFocus();

                    SessionInfo objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];

                    PropertyDetailDAL propDetailDal = new PropertyDetailDAL();
                    LoggingManager.WriteInfo("Master GetPropertyByPropID start");
                    DataSet dsrows = propDetailDal.GetPropertyByPropID(Convert.ToInt32(Session["DefaultProp"].ToString())); ;
                    LoggingManager.WriteInfo("Master GetPropertyByPropID end");
                    lblDefaultPropName.Text = dsrows.Tables[0].Rows[0]["PropertyName"].ToString();
                    Session["DefaultPropName"] = dsrows.Tables[0].Rows[0]["PropertyName"].ToString();
                    if (Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]))
                        defaultPropertyBadge.Attributes["class"] = BADGE_RED_CSS;
                    else
                        defaultPropertyBadge.Attributes["class"] = BADGE_GREEN_CSS;

                    loggedInUserName.InnerHtml = objSessionInfo?.LoginName;

                }
                if (Request.QueryString[SEARCH_ID] != null)
                {
                    hdnsearch.Value = ONE;
                }
                if (Session[EARNING_RULE_OBJ] != null)
                {
                    if (!HttpContext.Current.Request.Url.AbsolutePath.Contains(EARNING_RULE_BUCKET_PAGE))
                    {
                        hdnEarningRuleProgress.Value = ONE;
                        ScriptManager.RegisterStartupScript(this, typeof(string), RULE_PROGRESS, EARNING_RULE_BUCKET_EXIT_FUNCTION, true);
                    }
                }
                else
                {
                    hdnEarningRuleProgress.Value = ZERO;
                }
                #endregion

                #region PUMA VERSION FROM DATABASE            
                lblVersion.Text = ConfigurationManager.AppSettings[APP_VERSION];

                if (Session[USER_SESSION_DATA] == null)
                {
                    RedirectToLoginOrUnifiedLogout("PageLoad.UserSessionMissing.VersionBlock");
                    return;
                }
                objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                lblLogged.Text = LOGGED_IN_LABEL + objSessionInfo.LoginName;
                #endregion

                if (Session[USER_SESSION_DATA] == null)
                {
                    RedirectToLoginOrUnifiedLogout("PageLoad.UserSessionMissing.PostVersionBlock");
                    return;
                }



                #endregion

                if (Request.QueryString[PLAYER_ID] != null)
                {
                    PlayerId = Convert.ToInt64(Request.QueryString[PLAYER_ID]);
                    Session[PLAYER_ID] = Request.QueryString[PLAYER_ID];
                }
                else
                {
                    if (!Request.FilePath.ToLower().Contains(SEARCH_PLAYER_REQUEST) &&
                        !Request.FilePath.ToLower().Contains(ENROLL_PLAYER_REQUEST) &&
                        !Request.FilePath.ToLower().Contains(PLAYER_DASHBOARD_REQUEST))
                    {
                        Session[PLAYER_ID] = null;
                        Session[Universal_Player_Session] = null;
                        Session["PlayerInfo"] = null;
                    }
                }

                if (Session[PLAYER_ID] == null)
                {
                    dvPlayerInfo.Visible = false;
                    lblContent.Text = string.Empty;
                    Session["PlayerInfo"] = null;
                    Session["PlayerNameUniversal"] = null;
                }

                #region " Assign Player info"

                if (Session["PlayerInfo"] != null)
                {
                    dvPlayerInfo.Visible = Session["PlayerSearchSessionData"] == null;
                    lblContent.Text = Session["PlayerInfo"].ToString();
                }

                #endregion

                if (Request.RawUrl.ToLower().Contains("enrollnewplayer.aspx?mode=edit"))
                    Session["DisableotherFunctionsEditPatron"] = "EditPatron";
                else
                    Session["DisableotherFunctionsEditPatron"] = null;

                //else if (Session["PlayerDashBoard"] != null && Convert.ToString(Session["PlayerDashBoard"]) == "1")
                //    Session["PlayerDashBoard"] = null;
                //else
                //    Session["PlayerId"] = null;

                //setting timer values
                #region settimerhiddenvalues
                ConfigInfo objPropConfigInfo = (ConfigInfo)Session[CONFIG_INFO];
                if (Session[DEFAULT_PROP] != null)
                {
                    ConfigDetailsManager objPropConfig = new ConfigDetailsManager();
                    LoggingManager.WriteInfo("Master GetConfigPropertyDetails start");
                    ConfigInfo objPropConfigInfoDtl = objPropConfig.GetConfigPropertyDetails(Convert.ToInt64(Session[DEFAULT_PROP]));

                    LoggingManager.WriteInfo("Master GetConfigPropertyDetails end");
                    objPropConfigInfo = StaticGlobalInfo.objConfigInfo;
                    if (objPropConfigInfoDtl != null)
                    {
                        if (objPropConfigInfoDtl.AppTimeOut != 0)
                            objPropConfigInfo.AppTimeOut = objPropConfigInfoDtl.AppTimeOut;

                        if (objPropConfigInfoDtl.PwdExpNotifyPeriod != 0)
                            objPropConfigInfo.PwdExpNotifyPeriod = objPropConfigInfoDtl.PwdExpNotifyPeriod;

                        if (objPropConfigInfoDtl.MSGEXPPERIOD != 0)
                            objPropConfigInfo.MSGEXPPERIOD = objPropConfigInfoDtl.MSGEXPPERIOD;

                        if (objPropConfigInfoDtl.PRINTCARDLIMITEXCEED != 0)
                            objPropConfigInfo.PRINTCARDLIMITEXCEED = objPropConfigInfoDtl.PRINTCARDLIMITEXCEED;

                        if (objPropConfigInfoDtl.CARDPRINTTEMPLATE != null)
                            objPropConfigInfo.CARDPRINTTEMPLATE = objPropConfigInfoDtl.CARDPRINTTEMPLATE;

                        Session[CONFIG_INFO] = objPropConfigInfo;
                    }
                }
                if (objPropConfigInfo != null)
                {
                    try
                    {
                        LoggingManager.WriteInfo("Master OpenWebConfiguration start");
                        Configuration conf = WebConfigurationManager.OpenWebConfiguration(System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath);
                        LoggingManager.WriteInfo("Master OpenWebConfiguration end");
                        SessionStateSection section = (SessionStateSection)conf.GetSection("system.web/sessionState");
                        int systemtimeout = (int)section.Timeout.TotalMinutes;

                        int configtimeout = Convert.ToInt32(objPropConfigInfo.AppTimeOut.ToString());
                        int valuetoassign = systemtimeout < configtimeout ? systemtimeout - 1 : configtimeout;

                        hidnTimeOutPeriod.Value = valuetoassign.ToString();
                    }
                    catch
                    {
                        hidnTimeOutPeriod.Value = objPropConfigInfo.AppTimeOut.ToString();
                    }

                    hidnWaitPeriod.Value = objPropConfigInfo.MSGEXPPERIOD.ToString();
                }
                hdnScalingLength.Value = Convert.ToString(StaticGlobalInfo.objConfigInfo.DecimalScalingValue);
                #endregion

                GroupPermissionInfo objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];

                try
                {
                    if (!objGroupPermission.PLAYERSEARCH) { hidAllowSearch.Value = ZERO; }
                    else
                        hidAllowSearch.Value = "1";
                }
                catch
                {
                    hidAllowSearch.Value = ZERO;
                }

                CultureInfo cultureInfo = new CultureInfo(HttpContext.Current.Request.UserLanguages[0]);
                hdnDateFormat.Value = cultureInfo.DateTimeFormat.ShortDatePattern.Replace('d', 'D');

                #region Get Software version installed

                lblAppVersion.Text = "Version-" + ConfigurationManager.AppSettings[APP_VERSION].ToString();
                #endregion

                #region EnrollPlayerButtonDashboard
                var menuDetailsInfos = (List<MenuDetailsInfo>)Session["MenuDetails"];
                if (menuDetailsInfos == null)
                {
                    string _AdGroupList = string.Empty;
                    if (Session["ADGroupList"] != null)
                    {
                        _AdGroupList = Convert.ToString(Session["ADGroupList"]);
                    }

                    MenuManager ObjMenu = new MenuManager();
                    LoggingManager.WriteInfo("Master getAccessMenu start");
                    menuDetailsInfos = ObjMenu.getAccessMenu(_AdGroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                    LoggingManager.WriteInfo("Master getAccessMenu end");
                }
                var parentMenus = menuDetailsInfos.Where(menu => menu.ParentAccessMenuId.Equals(0) && menu.HasAccess.Equals("Y"));
                if (parentMenus != null)
                {
                    var menus = parentMenus.Where(m => m.MenuName.Equals("PLAYER", StringComparison.OrdinalIgnoreCase));
                    if (menus != null)
                    {
                        var childMenus = menuDetailsInfos.Where(cmenu => cmenu.ParentAccessMenuId.Equals(menus.FirstOrDefault().AccessMenuId)
                        && (cmenu.HasAccess.Equals("Y")));
                        lnkEnrollPlayer.Visible = childMenus.Any(item => item.DisplayName.Equals(Enroll_New_Player, StringComparison.OrdinalIgnoreCase));
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            LoggingManager.WriteInfo("Master load end");
        }

        private bool EnsureAuthenticatedSession()
        {
            if (!WebAppPageHelper.IsIDSLoginEnabled())
            {
                return false;
            }

            bool hasUserSession = Session[USER_SESSION_DATA] != null;
            bool requestAuthenticated = Request.IsAuthenticated;
            AuthenticateResult authResult = null;

            try
            {
                authResult = Context.GetOwinContext()
                    .Authentication
                    .AuthenticateAsync("cookies")
                    .GetAwaiter()
                    .GetResult();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteWarning("Master EnsureAuthenticatedSession AuthenticateAsync failed: " + ex);
            }

            bool hasCookieTicket = authResult != null && authResult.Identity != null && authResult.Identity.IsAuthenticated;
            LoggingManager.WriteInfo(
                string.Format(
                    "[LogoutSync][WebApp][Master][EnsureAuthenticatedSession] HasUserSession={0}; RequestAuthenticated={1}; HasCookieTicket={2}; RawUrl={3}",
                    hasUserSession,
                    requestAuthenticated,
                    hasCookieTicket,
                    Request.RawUrl));

            if (hasUserSession && requestAuthenticated && hasCookieTicket)
            {
                return false;
            }

            if (!hasUserSession && hasCookieTicket)
            {
                LoggingManager.WriteInfo("[LogoutSync][WebApp][Master][EnsureAuthenticatedSession] OWIN cookie exists but UserSessionData is missing. Redirecting to Login.aspx so the web app can rebuild session state from IDS claims.");
                Response.Redirect(LOGIN_PAGE, true);
                return true;
            }

            try
            {
                Session.Clear();
                Session.Abandon();
                Context.GetOwinContext().Authentication.SignOut("cookies");
            }
            catch (Exception ex)
            {
                LoggingManager.WriteWarning("Master EnsureAuthenticatedSession SignOut failed: " + ex);
            }

            LoggingManager.WriteInfo("[LogoutSync][WebApp][Master][EnsureAuthenticatedSession] Redirecting to unified logout because local session/auth is incomplete.");
            WebAppPageHelper.RedirectToUnifiedLogout(Context, "EnsureAuthenticatedSession.IncompleteLocalAuth");
            return true;
        }

        private void BindInHouseANDStates()
        {
            ddlInHouse.Items.Insert(0, new ListItem("Select In-House", "-1"));
            ddlInHouse.Items.Insert(1, new ListItem("Yes", "Yes"));
            ddlInHouse.Items.Insert(2, new ListItem("No", "No"));

            DataSet ds = EnrollmentDAL.GetStateCodeList(null);

            if (ds?.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataView dv = ds.Tables[0].DefaultView;
                dv.Sort = "StateCodeDesc ASC";

                UIUtility.BindDropDown(
                    ddlstate,
                    dv.ToTable(),
                    "StateCodeDesc",
                    "StateCode",
                    "Select State");
            }

        }

        /// <summary>
        /// Sets the input focus.
        /// </summary>
        public void SetInputFocus()
        {
            txtPlayerId.Focus();
        }

        /// <summary>
        /// Handles the Click event of the Img Search Click.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void ImgSearch_Click(object sender, EventArgs e)
        {
            LoggingManager.WriteInfo("ImgSearch_Click click start");
            Session[PLAYER_ID] = null;
            Session[Universal_Player_Session] = null;
            Session["PlayerInfo"] = null;
            Session["IdVerified"] = string.Empty;

            PlayerManager objPlayer = new PlayerManager();
            DateTime dt = DateTime.MinValue;

            Session["PlayerSearchSessionData"] = null;

            bool isUniversalId = CheckIfUniversalId(txtPlayerId.Text.Trim());

            bool isArchivedAccount = chkArchivedAccount.Checked;

            string PName = string.Empty;

            DateTime clientTime = DateTime.Now;
            if (Session["TimeZone"] != null)
            {
                TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById(Session["TimeZone"].ToString());
                clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
            }

            PName = txtPlayerId.Text.Trim();

            string playerCity = txtcity.Text.Trim();
            string playerState = ddlstate.SelectedValue.Trim();
            string playerDob = txtdob.Text;
            string emailAddress = txtEmail.Text.Trim();
            string phoneNumber = txtPhone.Text.Trim();

            if (PName == "Last Name" || PName == "Middle Name" || PName == "First Name" || PName == "Player Id" || PName == "Player ID/Name")
            {
                PName = string.Empty;
            }

            playerDob = txtdob.Text == "Birthday" ? string.Empty : txtdob.Text;
            playerCity = playerCity == "City" ? string.Empty : playerCity;
            playerState = (playerState == "-1") ? string.Empty : playerState;
            playerDob = playerDob == "  /  /    " ? string.Empty : playerDob;
            emailAddress = emailAddress == "Email Address" ? string.Empty : emailAddress;
            phoneNumber = phoneNumber == "Phone Number" ? string.Empty : phoneNumber;

            PName = PName.Contains("'") ? Regex.Replace(PName, @"(')", "''") : PName;
            PName = PName.Contains(",") ? Regex.Replace(PName, @"(,)", "€") : PName;


            txtcity.Text = playerCity;
            txtdob.Text = playerDob;

            txtEmail.Text = emailAddress;
            txtPhone.Text = phoneNumber;


            if (isUniversalId)
            {
                if (txtPlayerId.Text.Trim().Length < 2)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "ErroMessage",
                        "PumaMessage('Invalid PlayerID','Warning!');", true);
                }
                else
                {
                    if (txtPlayerId.Text.Trim().Length >= 15 && txtPlayerId.Text.Contains("%") && txtPlayerId.Text.Contains("?"))
                    {
                        string cardNumber = txtPlayerId.Text.Trim().Substring(1, 13);
                        LoggingManager.WriteInfo("ImgSearch_Click GetUniversalPlayerIDByCardNumber start");
                        txtPlayerId.Text = objPlayer.GetUniversalPlayerIDByCardNumber(cardNumber);

                        LoggingManager.WriteInfo("ImgSearch_Click GetUniversalPlayerIDByCardNumber end");
                    }

                    bool isParsed = false;

                    if (isParsed)
                    {
                        //Call ticket Proc--  get universal ID;
                        LoggingManager.WriteInfo("ImgSearch_Click USP_UC_PL_ExternalID_GetUniversalPlayerByEncoreCard start");
                        string univID = objPlayer.USP_UC_PL_ExternalID_GetUniversalPlayerByEncoreCard(txtPlayerId.Text);
                        LoggingManager.WriteInfo("ImgSearch_Click USP_UC_PL_ExternalID_GetUniversalPlayerByEncoreCard end");
                        if (!string.IsNullOrEmpty(univID))
                            txtPlayerId.Text = univID;
                    }

                    string uvPlayerId = string.Empty;
                    string externalPlayerID = string.Empty;
                    LoggingManager.WriteInfo("ImgSearch_Click AdjustUniversalPlayerIdLengthPlayerSearch start");
                    (uvPlayerId, externalPlayerID) = AdjustUniversalPlayerIdLengthPlayerSearch(txtPlayerId.Text.Trim());

                    LoggingManager.WriteInfo("ImgSearch_Click AdjustUniversalPlayerIdLengthPlayerSearch end");
                    txtPlayerId.Text = Utitlity.StringModifier.DisplayPlayerID(uvPlayerId, externalPlayerID);

                    GroupPermissionInfo objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
                    LoggingManager.WriteInfo("ImgSearch_Click PlayerExists start");
                    long Ln_Flag = objPlayer.PlayerExists(uvPlayerId,
                        objGroupPermission.VIEWDISCREET, isArchivedAccount);

                    LoggingManager.WriteInfo("ImgSearch_Click PlayerExists end");
                    if (Ln_Flag > 0)
                    {
                        Session[PLAYER_ID] = Ln_Flag;
                        hdnsearch.Value = ZERO;
                        Session["flagPop"] = null;
                        Session["IsPlayerSearched"] = true;
                        LoggingManager.WriteInfo("ImgSearch_Click PlayerDashBoard.aspx redirect");
                        Session["IsCloseButton"] = null;
                        Response.Redirect("PlayerDashBoard.aspx?UPlayerId=" + uvPlayerId + "&PlayerId=" + Ln_Flag + "&Searched=true");
                    }
                    else
                    {
                        LoggingManager.WriteInfo("ImgSearch_Click PlayerAlphaFind start");
                        DataSet dsplayerinfo = PlayerDAL.PlayerAlphaFind("", PName.Trim(), txtcity.Text.Trim(),
                        playerState, dt, Convert.ToInt64(ddlProperty.SelectedValue), txtEmail.Text.Trim(), txtPhone.Text.Trim(),
                        ddlInHouse.SelectedValue, 100, clientTime, isArchivedAccount);

                        LoggingManager.WriteInfo("ImgSearch_Click PlayerAlphaFind end");
                        if (dsplayerinfo.Tables.Count > 0)
                        {
                            RedirectUser(PName, dsplayerinfo);
                        }
                        else
                        {
                            Session[PLAYER_ID] = null;
                            hdnsearch.Value = ONE;
                            Response.Redirect("Home.aspx?SearchId=1");
                        }
                    }
                }
            }
            else if (PName != "" ||
                txtcity.Text != "" || playerState != "" || txtdob.Text != "  /  /    " || ddlProperty.SelectedValue != ZERO || txtEmail.Text != "" || txtPhone.Text != "" || ddlInHouse.SelectedValue != "-1")
            {

                if (txtdob.Text != "  /  /    ")
                    try
                    {
                        CultureInfo cultureInfo = new CultureInfo(HttpContext.Current.Request.UserLanguages[0]);
                        var dtFormat = cultureInfo.DateTimeFormat.ShortDatePattern;
                        dt = (txtdob.Text == String.Empty ? DateTime.MinValue : DateTime.ParseExact(txtdob.Text, dtFormat, null));
                    }
                    catch (Exception)
                    {
                        try
                        {
                            var shortDate = Convert.ToDateTime(txtdob.Text).ToShortDateString();
                            CultureInfo cultureInfo = new CultureInfo(HttpContext.Current.Request.UserLanguages[0]);
                            var dtFormat = cultureInfo.DateTimeFormat.ShortDatePattern;
                            dt = (txtdob.Text == String.Empty ? DateTime.MinValue : DateTime.ParseExact(shortDate, dtFormat, null));
                        }
                        catch (Exception)
                        {
                            try
                            {
                                string dbDate = DateTime.MinValue.ToShortDateString();
                                CultureInfo cultureInfo = new CultureInfo(HttpContext.Current.Request.UserLanguages[0]);
                                var dtFormat = cultureInfo.DateTimeFormat.ShortDatePattern;
                                if (dtFormat.Contains("/"))
                                {
                                    dbDate = Convert.ToDateTime(txtdob.Text).ToString(dtFormat).Replace("-", "/");
                                }
                                if (dtFormat.Contains("-"))
                                {
                                    dbDate = Convert.ToDateTime(txtdob.Text).ToString(dtFormat).Replace("/", "-");
                                }
                                dt = (txtdob.Text == String.Empty ? DateTime.MinValue : DateTime.ParseExact(dbDate, dtFormat, null));

                            }
                            catch (Exception)
                            {
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "ErroMessage", "PumaMessage('Valid DOB must be entered!','PATRON DOB!');", true);
                                //ScriptManager.RegisterStartupScript(Page, this.GetType(), "ErroMessage","ShowNoPlayerFoundPopUp('PATRON DOB', 'Valid DOB must be entered!');", true);
                                Session["PlayerSearchSessionData"] = null;
                                hdnsearch.Value = ONE;
                                Response.Redirect("Home.aspx?SearchId=1");
                                return;
                            }
                        }
                    }
                PName = PName.Trim();

                LoggingManager.WriteInfo("ImgSearch_Click PlayerAlphaFind start");
                DataSet dsplayerinfo = PlayerDAL.PlayerAlphaFind("", PName.Length == 1 ? null : PName, txtcity.Text.Trim(),
                    playerState, dt, Convert.ToInt64(ddlProperty.SelectedValue), txtEmail.Text.Trim(), txtPhone.Text.Trim(), ddlInHouse.SelectedValue,
                    100, clientTime, isArchivedAccount);

                LoggingManager.WriteInfo("ImgSearch_Click PlayerAlphaFind end");
                if (dsplayerinfo.Tables.Count > 0)
                {
                    RedirectUser(PName, dsplayerinfo);
                }
                else
                {
                    Session["PlayerSearchSessionData"] = null;
                    hdnsearch.Value = ONE;
                    Response.Redirect("Home.aspx?SearchId=1");
                }
            }
        }

        public (string, string) AdjustUniversalPlayerIdLengthPlayerSearch(string strUnivPlayerId)
        {
            string externalPlayerID = string.Empty;
            string retString = strUnivPlayerId;
            string LeftPart = string.Empty;
            string RightPart = string.Empty;

            long encoreID = 0;
            if (!string.IsNullOrEmpty(strUnivPlayerId))
            {

                if (StaticGlobalInfo.objConfigInfo.IsEncoreSearchEnabled && Int64.TryParse(strUnivPlayerId, out encoreID))
                    return (Business.PlayerDAL.GetUniversalPlayerByEncoreID(strUnivPlayerId), externalPlayerID);

                // Convert 11 Digit from 9
                if (StaticGlobalInfo.objConfigInfo.IsAccountDigitConversion && strUnivPlayerId.Length <= 9)
                {
                    strUnivPlayerId = strUnivPlayerId.PadLeft(9, '0');
                    externalPlayerID = strUnivPlayerId;
                    strUnivPlayerId = new PlayerManager().ConvertFromNineDigitPlayerID(strUnivPlayerId);
                }
                else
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
                    strUnivPlayerId = LeftPart + RightPart;
                }
            }
            return (strUnivPlayerId, externalPlayerID);
        }

        #region timerpopup
        /// <summary>
        /// The Yes button extend the timer..extends the applicationtimeout duration
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnYes_Click(object sender, EventArgs e)
        {
            ConfigInfo objConfigInfo = (ConfigInfo)Session[CONFIG_INFO];
            hidnTimeOutPeriod.Value = objConfigInfo.AppTimeOut.ToString();
            //hdnReset.Value = "1";            
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("doTimer('{0}');", hidnTimeOutPeriod.ClientID), true);

        }
        /// <summary>
        /// clears the hiddentimer values and logs out off the application
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnNo_Click(object sender, EventArgs e)
        {
            LoggingManager.WriteInfo(
                string.Format(
                    "[LogoutSync][WebApp][Master][TimeoutPrompt.NoClicked] RawUrl={0}; EventTarget={1}; EventArgument={2}; hidnTimeOutPeriod.Before={3}; hidnWaitPeriod.Before={4}; hdnReset={5}; Referrer={6}",
                    Request.RawUrl,
                    Request.Form["__EVENTTARGET"],
                    Request.Form["__EVENTARGUMENT"],
                    hidnTimeOutPeriod.Value,
                    hidnWaitPeriod.Value,
                    hdnReset.Value,
                    Request.UrlReferrer));

            hidnTimeOutPeriod.Value = "";
            hidnWaitPeriod.Value = "";

            LoggingManager.WriteInfo("[LogoutSync][WebApp][Master][TimeoutPrompt.NoClicked] Redirecting to unified logout.");
            WebAppPageHelper.RedirectToUnifiedLogout(Context, "TimeoutPrompt.NoClicked");
        }
        #endregion

        /// <summary>
        /// hdnButton click fired from Client Side so as to set the Session["EarningRuleObj"] to NULL
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void hdnButton_Click(object sender, EventArgs e)
        {
            Session[EARNING_RULE_OBJ] = null;
            hdnEarningRuleProgress.Value = ZERO;
        }

        /// <summary>
        /// Handles the Click event of the hdnLnkredirect control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void hdnLnkredirect_Click(object sender, EventArgs e)
        {
            if (Session[PLAYER_ID] != null)
            {
                long ln_playerID = Convert.ToInt64(Session[PLAYER_ID]);
                if (ln_playerID != 0)
                {
                    ATI.Loyalty.PlayerPin.PlayerPin objPin = new PlayerPin.PlayerPin();
                    objPin.ConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();
                    objPin.PlayerID = ln_playerID;
                    objPin.EncryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                    objPin.GetPin();
                    if (objPin != null)
                    {
                        Session["PlayerPinInfo"] = objPin;
                    }
                }
            }
        }

        /// <summary>
        /// Handles the OnClick event of the lnkResetSessions control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkResetSessions_OnClick(object sender, EventArgs e)
        {
            Session["PlayerFunction"] = null;
        }

        /// <summary>
        /// Handles the OnTextChanged event of the progressText control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void progressText_OnTextChanged(object sender, EventArgs e)
        {
            bool _readComplete = false;
            lblSwipeMessage.Text = string.Empty;

            bool invalidSwipe = false;
            string errorMsg = string.Empty;
            if (String.IsNullOrWhiteSpace(progressText.Text))
            {
                lblSwipeMessage.Text = SWIPE_AGAIN_MESSAGE;
                return;
            }

            if (progressText.Text.Length > 0 && progressText.Text[progressText.Text.Length - 1] == '?')
            {
                _readComplete = true;
            }

            try
            {
                if (_readComplete)
                {
                    CardReaderHelper cardReaderHelper = new CardReaderHelper();
                    UC_PL_Player player = cardReaderHelper.GetUniversalIdFromMagneticCardSwipeNumber(Convert.ToString(progressText.Text));

                    if (!string.IsNullOrWhiteSpace(player.UniversalPlayerID) && IsValidPlayer(player.UniversalPlayerID))
                    {
                        txtPlayerId.Text = player.UniversalPlayerID;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), CLOSE_CARD_SWIPE_METHOD, CLOSE_CARD_SWIPE_JSCRIPT, true);

                        if (IsPlayerSearch.Value == TRUE)
                        {
                            this.ImgSearch_Click(null, null);
                        }
                        else
                        {
                            EventScheduleBlockID.Value = ZERO;

                            List<PlayerInfo> playerInfo = PlayerDAL.getPlayerInfo(player.UniversalPlayerID);
                            if (playerInfo != null && playerInfo.Count > 0)
                            {
                                lblCardSwipeName.Text = playerInfo.First().FullName;
                                lblCardSwipeUid.Text = player.UniversalPlayerID;
                                PlayerIdentity.Value = playerInfo.First().PlayerId.ToString();

                                ddlEvents.Items.Clear();
                                ddlEvents.DataBind();

                                ddlBlocks.Items.Clear();
                                ddlBlocks.DataBind();

                                Session["Invalidpassword"] = string.Empty;

                                UpdateUI();
                            }
                        }

                        ScriptManager.RegisterStartupScript(Page, this.GetType(), OPEN_TICKET_PICK_UP_METHOD, OPEN_TICKET_PICK_UP_JSCRIPT, true);
                        updPickUpTickets.Update();
                    }
                    else if (string.IsNullOrEmpty(player.UniversalPlayerID) && player.IsCardSwipe)////when card is printed with a carssed which is no lonegr active                    {
                    {
                        invalidSwipe = true;
                        errorMsg = GlobalConstants.Invalid_CardSwipe_Error_Msg;
                    }
                    else if (string.IsNullOrEmpty(player.UniversalPlayerID) && !player.IsCardSwipe) //when card is printed with a UId that doesn't exits
                    {
                        invalidSwipe = true;
                        errorMsg = GlobalConstants.PlayerNotFound + '.';

                    }
                    else
                    {
                        invalidSwipe = true;
                        errorMsg = SWIPE_AGAIN_MESSAGE;
                    }
                    if (invalidSwipe)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, progressText.Text);
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), GET_CARD_SWIPE_METHOD, GET_CARD_SWIPE_JSCRIPT, true);
                        lblSwipeMessage.Text = errorMsg;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), GET_CARD_SWIPE_METHOD, GET_CARD_SWIPE_JSCRIPT, true);
                    lblSwipeMessage.Text = SWIPE_AGAIN_MESSAGE;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            finally
            {
                progressText.Text = string.Empty;
                progressText.Focus();
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlBlocks control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlBlocks_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                PickUpTicketsError.Text = string.Empty;
                PickUpTicketsError.Text = string.Empty;
                UpdateUI();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlEvents control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ddlBlocks.Items.Clear();
                ddlBlocks.DataBind();

                UpdateUI();
                ddlBlocks_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        /// <summary>
        /// Handles the Click event of the PickTickets control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void PickTickets_Click(object sender, EventArgs e)
        {
            try
            {
                var objPlayerManager = new PlayerManager();
                long _playerId = Convert.ToInt64(Session["EventPlayerId"]);
                bool deceased = objPlayerManager.PlayerDeceased(_playerId);
                bool _tempPlayer = objPlayerManager.IsTempPlayer(_playerId);
                MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                bool merged = objMergeInquiryMgr.IsPlayerMergeVictim(_playerId);
                bool archived = false;

                PlayerArchivalStatusDAL objPlayerArchivalStatus = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
                DataTable dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(_playerId);
                if ((dtPlayerArchivalStatus?.Rows?.Count ?? 0) > 0)
                {
                    archived = String.IsNullOrEmpty(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString()) ? false : Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString());
                }
                PlayerRestriction playerRestriction = PlayerRestriction(_playerId, Convert.ToInt64(Session[DEFAULT_PROP]), Restrictions.RsvpEventBlockManagementReservations, _objGroupPermission.DAPOVERRIDE);


                if (!_objGroupPermission.EVENTBLOCKEDIT_PATRONTICKETSTATUS)
                {
                    PickUpTicketsError.Text = TICKETS_PICKUP_ACCESS_DENIED;
                }
                else if (deceased || _tempPlayer || archived || merged || playerRestriction.IsRestricted)
                {
                    string message = string.Empty;
                    if (merged || deceased || archived || _tempPlayer)
                    {
                        message = GlobalConstants.FUNCTIONNOTALLOWED;
                    }
                    else if (playerRestriction.IsRestricted)
                    {
                        message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
                    }
                    PickUpTicketsError.Text = message;
                }
                else
                {
                    _eventBlockManager = new EventBlockManager();
                    _lstBlockDetails = _eventBlockManager.GetEventBlockDetail(Convert.ToInt64(EventScheduleBlockID.Value));

                    if (_lstBlockDetails != null && _lstBlockDetails.Count > 0
                        && _lstBlockDetails.FirstOrDefault().Available >= Convert.ToInt16(TicketsToPick.Text)
                        && _lstBlockDetails.FirstOrDefault().MaxAllowedPerPlayer >= Convert.ToInt16(TicketsToPick.Text))
                    {
                        PickUpTickets();
                    }
                    else if (_lstBlockDetails != null && _lstBlockDetails.Count > 0 && _lstBlockDetails.FirstOrDefault().Available < Convert.ToInt16(TicketsToPick.Text))
                    {
                        PickUpTicketsError.Text = System.Net.WebUtility.HtmlEncode(TicketsToPick.Text) + TICKETS_UNAVAILABLE_ERROR + _lstBlockDetails.FirstOrDefault().Available;
                    }
                    else if (_lstBlockDetails != null && _lstBlockDetails.Count > 0 && _lstBlockDetails.FirstOrDefault().MaxAllowedPerPlayer < Convert.ToInt16(TicketsToPick.Text))
                    {
                        if (_objGroupPermission.EBM_EVENTBLOCKOVERAGE)
                        {
                            Session["InvalidPassword"] = string.Empty;
                            OverrideAuth.OverrideTypeID = (long)OverRideType.EventBlock;
                            if (OverrideAuth.ShowUI)
                            {
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), CLOSE_TICKET_PICK_UP_METHOD, CLOSE_TICKET_PICK_UP_JSCRIPT, true);
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), SHOW_AUTHORIZATION_METHOD, SHOW_AUTHORIZATION_JSCRIPT, true);
                            }
                        }
                        else
                        {
                            PickUpTicketsError.Text = System.Net.WebUtility.HtmlEncode(TicketsToPick.Text) + TICKETS_UNAVAILABLE_ERROR + _lstBlockDetails.FirstOrDefault().MaxAllowedPerPlayer;
                        }
                    }
                    else
                    {
                        PickUpTicketsError.Text = TICKET_PICKUP_ERROR;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                PickUpTicketsError.Text = TICKET_PICKUP_ERROR;
            }
            finally
            {
                TicketsToPick.Focus();
            }
        }

        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            IExclusionManager _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }


        /// <summary>
        /// Picks up tickets.
        /// </summary>
        private void PickUpTickets()
        {
            try
            {
                decimal totalAmountToCharged = 0;
                _eventBlockManager = new EventBlockManager();
                totalAmountToCharged = _eventBlockManager.UpdateBlockAllocation(Convert.ToInt64(ddlBlocks.SelectedValue), (long)AllocationStatus.PickedUp, Convert.ToInt16(TicketsToPick.Text), objSessionInfo.LoginName);
                if (totalAmountToCharged > 0)
                {
                    long transactionId = ServiceCallForPickUpTickets(totalAmountToCharged);

                    if (transactionId > 0)
                    {
                        PickUpTicketsError.Text = "Ticket Picked Up Successfully.Please close and refresh.";
                        PickUpTicketsError.ForeColor = System.Drawing.Color.Green;
                        PickTickets.Enabled = false;
                    }
                }
                else
                {
                    PickUpTicketsError.Text = TICKET_PICKUP_ERROR;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), OPEN_TICKET_PICK_UP_METHOD, OPEN_TICKET_PICK_UP_JSCRIPT, true);
                }
            }
            catch (Exception ex)
            {
                PickUpTicketsError.Text = TICKET_PICKUP_ERROR;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), OPEN_TICKET_PICK_UP_METHOD, OPEN_TICKET_PICK_UP_JSCRIPT, true);
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private long ServiceCallForPickUpTickets(decimal amountTobeDeducted = 0)
        {
            long transactionId = 0;
            if (amountTobeDeducted > 0)
            {
                //API call for transaction
                transactionId = GetAdjustmentDoneAfterDBSuccess(amountTobeDeducted, out string errorMsg, 0);

                //If Session object is null
                if (!string.IsNullOrEmpty(errorMsg))
                {
                    _eventBlockManager.UpdateBlockAllocation(Convert.ToInt64(ddlBlocks.SelectedValue), GetStatusValue(Session["OldAllocationStatus"].ToString()), Convert.ToInt16(TicketsToPick.Text), Convert.ToString(objSessionInfo.LoginName));
                }

                //If API call get success save transaction id
                if (transactionId > 0)
                {
                    _eventBlockManager.UpdateBlockAllocation(Convert.ToInt64(ddlBlocks.SelectedValue), (long)AllocationStatus.PickedUp, Convert.ToInt16(TicketsToPick.Text), Convert.ToString(objSessionInfo.LoginName), transactionId);
                    return transactionId;
                }
                //If get fail for Redeem
                else
                {
                    //If transaction get failed status should be revert
                    _eventBlockManager.UpdateBlockAllocation(Convert.ToInt64(ddlBlocks.SelectedValue), GetStatusValue(Session["OldAllocationStatus"].ToString()), Convert.ToInt16(TicketsToPick.Text), Convert.ToString(objSessionInfo.LoginName));
                }
            }
            return transactionId;
        }

        private long GetAdjustmentDoneAfterDBSuccess(decimal adjustmentAmount, out string errorMsg, long parentTransactionId = 0)
        {
            long resultTransactionId = 0;
            errorMsg = string.Empty;
            try
            {
                if (Session["BucketViewIdForCharge"] == null ||
                    Session[DEFAULT_PROP] == null ||
                    Session["EventPlayerId"] == null)
                {
                    errorMsg = "Invalid session object!!!";
                    ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, errorMsg);
                }
                else
                {
                    var redeemRequestMessage = GetTransactionRequestForRedeemption(
                        Convert.ToInt32(Session["BucketViewIdForCharge"]),
                        Convert.ToInt64(Session["EventPlayerId"]),
                        Convert.ToInt64(Session[DEFAULT_PROP]),
                        DateTime.Now,
                        adjustmentAmount,
                        DateTime.MinValue,
                        InterfacesEnum.OasisLoyaltyWeb.Description(),
                        TransactionTypesEnum.Redeem,
                        TransactionInitiatorsEnum.EventBlock,
                        Convert.ToInt32(Session["LoginUserId"]));

                    PublishHelper publishHelper = new PublishHelper();
                    (long transactionId, bool isSuccess) = publishHelper.PublishMessageForRedeemption(redeemRequestMessage, Convert.ToInt32(Session["LoginUserId"]), out string errorMessage);

                    if (string.IsNullOrWhiteSpace(errorMessage) && !transactionId.Equals(0))
                    {
                        resultTransactionId = transactionId;
                    }
                    else
                    {
                        ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "Player transaction failed for:" + Session["EventPlayerId"].ToString(), errorMessage);
                        errorMsg = errorMessage;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return resultTransactionId;
        }

        private PointInfo GetTransactionRequestForRedeemption(int bucketViewId, long playerId, long propertyId, DateTimeOffset transactionDate,
          decimal amount, DateTime gamingDate, string interfaceName, TransactionTypesEnum transactionTypeId,
          TransactionInitiatorsEnum transactionInitiatorId, int userId)
        {
            PointInfo bucketTransaction = new PointInfo()
            {
                BucketViewId = bucketViewId,
                PlayerId = playerId,
                PropertyId = propertyId,
                TransactionDTO = transactionDate,
                Amount = amount,
                GamingDate = gamingDate,
                InterfaceName = interfaceName,
                TransactionTypeId = transactionTypeId,
                TransactionInitiatorId = transactionInitiatorId,
                UserId = userId
            };

            return bucketTransaction;
        }

        /// <summary>
        /// Handles the OnClick event of the btnSuccesOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnTicketPickUpSuccesOk_OnClick(object sender, EventArgs e)
        {
            wdgWindowSuccess.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        /// <summary>
        /// Determines whether [is valid player] [the specified universal player identifier].
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is valid player] [the specified universal player identifier]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidPlayer(string universalPlayerId)
        {
            PlayerManager objPlayer = new PlayerManager();
            GroupPermissionInfo objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
            long Ln_Flag = objPlayer.PlayerExists(universalPlayerId, objGroupPermission.VIEWDISCREET);
            return Ln_Flag > 0;
        }

        /// <summary>
        /// Updates the UI.
        /// </summary>
        private void UpdateUI()
        {
            try
            {
                string selectedBlock = ddlBlocks.SelectedValue;
                string selectedEvent = ddlEvents.SelectedValue;
                PickUpTicketsError.Text = string.Empty;
                PickTickets.Enabled = true;
                Session["EventPlayerId"] = Convert.ToInt64(PlayerIdentity.Value);
                EventBlockManager eventBlockManager = new EventBlockManager();
                List<EventBlockDetail> blocks = eventBlockManager.GetEventBlockDetails(Convert.ToInt64(PlayerIdentity.Value));

                blocks = blocks
                    .Where(y => y.Status != AllocationStatus.PickedUp && y.ReservationEndDateTime > DateTime.Now)
                    .OrderBy(x => x.ReservationStartDateTime).ToList();

                ddlEvents.Items.Clear();
                ddlEvents.DataBind();

                ddlEvents.DataSource = blocks != null && blocks.Count > 0 ? blocks.Select(x => new { x.EventId, x.EventName }).Distinct() : null;
                ddlEvents.DataValueField = EVENT_ID;
                ddlEvents.DataTextField = EVENT_NAME;
                ddlEvents.DataBind();

                if (!string.IsNullOrEmpty(selectedEvent))
                {
                    ddlEvents.SelectedValue = selectedEvent;
                }
                else
                {
                    long eventId = blocks != null && blocks.Count != 0 ? blocks.First().EventId : 0;
                    ddlEvents.SelectedValue = selectedEvent = eventId.ToString();
                }

                List<EventBlockDetail> filteredBlocks = blocks
                    .Where(x => x.EventId == Convert.ToInt64(selectedEvent))
                    .OrderBy(x => x.ReservationStartDateTime).ToList();

                ddlBlocks.Items.Clear();
                ddlBlocks.DataBind();

                ddlBlocks.DataSource = filteredBlocks;
                ddlBlocks.DataValueField = BLOCK_ID;
                ddlBlocks.DataTextField = BLOCK_NAME;
                ddlBlocks.DataBind();

                if (!string.IsNullOrEmpty(selectedBlock))
                {
                    ddlBlocks.SelectedValue = selectedBlock;
                }

                EventBlockDetail block = filteredBlocks.FirstOrDefault(x => x.BlockAllocationID.ToString() == ddlBlocks.SelectedValue);
                PickUpTicketsError.Text = block != null ? string.Empty : EVENT_NOT_ASSOCIATED;
                PickTickets.Enabled = block != null;
                ReservationStartDate.Text = block != null ? block.ReservationStartDateTime.ToString() : string.Empty;
                ReservationEndDate.Text = block != null ? block.ReservationEndDateTime.ToString() : string.Empty;
                EventScheduleBlockID.Value = block != null ? block.EventScheduleBlockID.ToString() : ZERO;
                TicketsToPick.Text = block != null ? block.AllocationCount.ToString() : ONE;
                Session["BucketViewIdForCharge"] = block?.BucketViewID.ToString();
                Session["OldAllocationStatus"] = block?.Status.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private long GetStatusValue(string statusName)
        {

            switch (statusName)
            {
                case "RSVP":
                    return Convert.ToInt64(AllocationStatus.RSVP);
                case "Picked Up":
                    return Convert.ToInt64(AllocationStatus.PickedUp);
                case "No Show":
                    return Convert.ToInt64(AllocationStatus.NoShow);
                case "Cancelled":
                    return Convert.ToInt64(AllocationStatus.Cancelled);
                case "Waitlist":
                    return Convert.ToInt64(AllocationStatus.Waitlist);
                case "Invited":
                    return Convert.ToInt64(AllocationStatus.Invited);
                case "Accepted":
                    return Convert.ToInt64(AllocationStatus.Accepted);
                case "Declined":
                    return Convert.ToInt64(AllocationStatus.Declined);
                default:
                    return Convert.ToInt64(AllocationStatus.Invited);
            }
        }

        private bool CheckIfUniversalId(string input)
        {
            return input.Length > 2 ? int.TryParse(input.Substring(2), out int result) : false;
        }
        /// <summary>
        /// Handles the OnCancel event of the OverrideAuth control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void OverrideAuth_OnCancel(object sender, EventArgs e)
        {
            Session["InvalidPassword"] = string.Empty;
            wdgOverrideAuth.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        /// <summary>
        /// Handles the OnOK event of the OverrideAuth control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="OverrideEventArgs"/> instance containing the event data.</param>
        protected void OverrideAuth_OnOK(object sender, OverrideEventArgs e)
        {
            try
            {
                if ((string)Session["InvalidPassword"] != "InvalidPassword")
                {
                    wdgOverrideAuth.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    PickUpTickets();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void RedirectUser(string playerName, DataSet playerInfoSet)
        {
            if (playerInfoSet.Tables[0].Rows.Count == 1)
            {
                string uvPlayerId1 = playerInfoSet.Tables[0].Rows[0].Field<string>("UniversalPlayerID");
                long playerId = playerInfoSet.Tables[0].Rows[0].Field<long>("PlayerID");

                Session[PLAYER_ID] = playerId;
                hdnsearch.Value = ZERO;
                Session["flagPop"] = null;
                Session["IsCloseButton"] = null;
                Response.Redirect("PlayerDashBoard.aspx?UPlayerId=" + uvPlayerId1 + "&PlayerId=" + playerId + "&Searched=true");
            }
            else if (playerInfoSet.Tables[0].Rows.Count > 1)
            {
                Session["PlayerSearchSessionData"] = playerInfoSet;
                string strval = "," + playerName + "," + playerName + "," + playerName + "," + txtcity.Text + "," + ((ddlstate.SelectedValue == "-1") ? String.Empty : ddlstate.SelectedValue.Trim()) + "," + Convert.ToString(DateTime.MinValue) + "," + ddlProperty.SelectedValue;
                Response.Redirect("SearchPlayer.aspx?Searchvalues=" + strval);

            }
            else
            {
                Session["PlayerSearchSessionData"] = null;
                hdnsearch.Value = ONE;
                Response.Redirect("Home.aspx?SearchId=1");
            }
        }

        protected void lnkEnrollPlayer_Click(object sender, EventArgs e)
        {
            string url = "EnrollNewPlayer.aspx";
            Response.Redirect(url, true);
        }

        private void Logout()
        {
            long propertyID = 0;
            string user = null;
            string ipAddress = base.Context.Request.UserHostAddress;
            try
            {
                if (Session["DefaultProp"] != null)
                {
                    propertyID = long.TryParse(Session["DefaultProp"].ToString(), out propertyID) ? propertyID : 0;
                }

                if (Session["LoginUserName"] != null && !string.IsNullOrEmpty(Session["LoginUserName"].ToString()))
                {
                    user = Session["LoginUserName"].ToString();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteWarning($"Exception occured so inserting Log with default values. Exception -->  {ex}");
            }
            if (!string.IsNullOrWhiteSpace(user))
            {
                LoginManager objLoginManager = new LoginManager();
                objLoginManager.USP_UC_L_OverrideLog_LoginResult(user, OASIS_LOYALTY, "Successful", propertyID, ipAddress, true);
                Session["LoginUserName"] = null;
            }
        }

        private void RedirectToLoginOrUnifiedLogout(string stage)
        {
            if (WebAppPageHelper.IsIDSLoginEnabled())
            {
                WebAppPageHelper.RedirectToUnifiedLogout(Context, stage);
                return;
            }

            Response.Redirect(LOGIN_PAGE, true);
        }

        protected void lnkCloseDashboard_OnClick(object sender, EventArgs e)
        {
            Session["IsCloseButton"] = true;
            Response.Redirect("Home.aspx", true);
        }
    }
}
