using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using BUSINESS.Manager;
using BUSINESS.Utility;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using static ATI.Loyalty.WebApp.Resources.Resource;
using static System.String;


namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_PlayerDashBoardTopMenu : BaseUserControl
    {
        #region " Private Constant " 
        private const string UNIVERSAL_PLAYER_ID = "str_UniversalPlayerId";
        private const string PLAYER_ID = "PlayerId";
        private const string AD_GROUP_LIST = "ADGroupList";
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        private const string DISPLAY = "display";
        private const string BLOCK = "block";
        private const string NONE = "none";

        private const string COMP_SECONDARY_AUTH = "Comp Secondary Auth";
        private const string DCOMP_SECONDARY_AUTH = "Dcomp Secondary Auth";
        private const string PLAYER_FUNCTION = "PlayerFunction";
        private const string TIER_REASON = "TierReason";
        private const string LINKPLAYER_REASON = "LinkPlayerReason";

        private const string REASON_ID = "ID";
        private const string SELECT_REASON = "Select Reason";
        private const string OVERRIDE_REASON = "OverrideReason";

        private const string STEP_1 = "Step1";
        private const string STEP_2 = "Step2";
        private const string TIMER = "Timer";

        private const string DEFAULT_PROPERTY = "DefaultProp";


        private const string USER_SESSION_DATA = "UserSessionData";
        private const string PASSWORD_VALIDILITY_1 = "PasswordValidity1";
        private const string PAGE_LOAD = "Page_Load";

        private const string AUTH_PASSWORD = "AuthPassword";
        private const string AUTH_COMMENTS = "AuthComments";
        private const string AUTH_REASON = "AuthReason";
        private const string ONE = "1";
        private const string AUTH_ADJUST = "AuthAdjust";
        private const string DO_OVERRIDE_ACTION = "DoOverrideAction";

        private const string DECEASEDPLAYER_LAUNCHWINDOW = "launchWindow('#dialog1','BadProfile_PopUp.aspx?Child=2','DECEASED/INACTIVE PLAYER',";
        public const string CONFIGURABLE_EXCLUSION_HEADER_KEY = "ConfigurableExclusionHeader";

        #endregion

        private string UniversalPlayerID = string.Empty;

        private GroupPermissionInfo objGroupPermission;
        long playerID = 0;
        private ExclusionManagementManager _manager;
        IExclusionManager _exclusionManager;
        private UC_X_OverrideType overridetype = null;
        private PlayerManager objPlayerManager = new PlayerManager();
        private readonly AccessControlDAL _objACD = new AccessControlDAL();
        ITimeZoneWrapper _timeZoneWrapper = null;
        private AccessControlManager _accessControlManager = new AccessControlManager();

        private string _action = string.Empty;
        private string linkOrUnlink=string.Empty;
        private long SessionId = 0;
        private bool _archived = false;
        private bool isChargelessCompPermission = false;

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

                    playerID = Convert.ToInt64(Session[PLAYER_ID]?.ToString());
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
                    long playerID = Convert.ToInt64(Session[PLAYER_ID]?.ToString());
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
                    PlayerArchivalStatusDAL objPlayerArchivalStatus = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
                    DataTable dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(PlayerId);
                    if ((dtPlayerArchivalStatus?.Rows?.Count ?? 0) > 0)
                    {
                        _archived = String.IsNullOrEmpty(dtPlayerArchivalStatus.Rows[0]["Archived"]?.ToString()) ? false : Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString());
                    }

                    Session["Archived"] = _archived;
                    return _archived;
                }
            }
            set
            {
                Session["Archived"] = value;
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
                    long playerID = Convert.ToInt64(Session[PLAYER_ID]?.ToString());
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

        #region " Public Properties "

        public long PlayerId
        {
            get
            {
                return Convert.ToInt64(Session[PLAYER_ID] ?? 0);
            }
        }

        public string UPlayerId
        {
            get
            {
                return (string)Session[UNIVERSAL_PLAYER_ID];
            }
        }

        public static string KioskURL { get; set; } = null;

        public static string Browser { get; set; } = null;

        #endregion

        #region " Page load "

        protected void Page_Load(object sender, EventArgs e)
        {
            LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu Page_load start");
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
            }
            _manager = new ExclusionManagementManager();

            if (Request.QueryString["UPlayerId"] != null)
            {
                UniversalPlayerID = Request.QueryString["UPlayerId"];
            }

            if (!IsPostBack)
            {
                LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu SetBucketViewsName start");
                SetBucketViewsName();
                LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu SetBucketViewsName end and SetPermission start");
                SetPermission();
                LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu SetPermission end and InitializeAuthorizeModalPopup start");
                InitializeAuthorizeModalPopup();
                LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu InitializeAuthorizeModalPopup end and BindddlAdjustCompEarning start");
                BindddlAdjustCompEarning();
                LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu BindddlAdjustCompEarning end and BindddlTierReason start");
                BindddlTierReason();
                LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu BindddlTierReason end and BindddlLinkReason start");
                BindddlLinkReason();
                LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu BindddlLinkReason end and BindddlUnLinkReason start");
                BindddlUnLinkReason();
                LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu BindddlUnLinkReason end and ShowAuthorizationPopup start");
                ShowAuthorizationPopup();
                LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu ShowAuthorizationPopup end");
            }

            var path = System.IO.Path.GetFileName(Request.Path).Replace(".aspx", string.Empty).ToLower();
            Uri myUri = new Uri(Request.Url.ToString());
            string menuOption = HttpUtility.ParseQueryString(myUri.Query).Get("TierPointErn");

            string navigatePath = (string)Session["ActiveTabOnClick"];
            if (string.IsNullOrEmpty(navigatePath))
            {
                navigatePath = path;

                if (!string.IsNullOrEmpty(menuOption))
                {
                    navigatePath = "dashboardplayerearningsTier";
                }
            }


            AddNavLinkClassToAllLink(navigatePath);

            LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu ShowHideProfitabilityOption start");
            this.ShowHideProfitabilityOption();
            LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu ShowHideProfitabilityOption end and DisplayOverride start");
            DisplayOverride();
            LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu DisplayOverride end");
            LoggingManager.WriteInfo("uc_PlayerDashBoardTopMenu Page_load end");
        }


        private void ShowHideProfitabilityOption()
        {
            GroupPermissionInfo groupPermissionInfo;
            if (Session[GROUP_PERMISSION] != null)
            {
                groupPermissionInfo = (GroupPermissionInfo)Session[GROUP_PERMISSION];
            }
            else
            {
                groupPermissionInfo = GetMenusPermission();
                Session[GROUP_PERMISSION] = groupPermissionInfo;
            }
            bool isTempPlayer;
            bool isProfitabilityVisible = groupPermissionInfo != null && groupPermissionInfo.VIEWPROFITABILITYTAB && !(_Dap || _Deceased || _IsMergeVictim || (bool.TryParse(Session["TempPlayer"]?.ToString(), out isTempPlayer) && isTempPlayer) || Archived);
            a1nkProfitability.Visible = isProfitabilityVisible;
        }

        /// <summary>
        /// Handles the Click event of the lnkTabPage control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void LnkTabPage_Click(object sender, EventArgs e)
        {
            Session["ActiveTabOnClick"] = hdnTabOrder.Value;
            switch (hdnTabOrder.Value)
            {
                case "1":
                    Redirect("PlayerDashBoard.aspx");
                    break;

                case "3":
                    Redirect("DashBoardTrips.aspx");
                    break;

                case "4":
                    Redirect("DashBoardTierHistory.aspx");
                    break;

                case "5":
                    Redirect("DashboardPlayerEarnings.aspx", "TierPointErn=true");
                    break;

                case "6":
                    //ifrContent.Attributes.Add("src", "DashBoardCashBackEarnings.aspx");
                    break;

                case "7":
                    //ifrContent.Attributes.Add("src", "DashBoardCompEarnings.aspx");
                    break;

                case "8":
                    Redirect("DashBoardOffer.aspx");
                    break;

                case "11":
                    Redirect("DashBoardRunningBalance.aspx");
                    break;

                case "12":
                    Redirect("DashBoardPendingEarning.aspx");
                    break;

                case "13":
                    Redirect("DashboardGiftEarnings.aspx");
                    break;

                case "14":
                    Redirect("ManagePlayerContactInformation.aspx");
                    break;

                case "15":
                    Redirect("DashboardBucketAwards.aspx");
                    break;

                case "16":
                    Redirect("DashBoardOverflowEarnings.aspx");
                    break;

                case "17":
                    Redirect("DashBoardContactInformation.aspx");
                    break;

                case "18":
                    Redirect("DashBoardDiscretionaryComps.aspx");
                    break;

                case "19":
                    Redirect("PlayerEventBlock.aspx");
                    break;

                case "20":
                    //ifrContent.Attributes.Add("src", "DashboardPlayPlus.aspx");
                    break;

                case "21":
                    Redirect("DashboardViewDiscountDetails.aspx");
                    break;


                case "23":
                    //ifrContent.Attributes.Add("src", "DashboardPointTransaction.aspx");
                    break;

                case "24":
                    Redirect("DashBoardPBTAward.aspx");
                    break;

                case "25":
                    Redirect("CustomContent.aspx", "ContentID=1");
                    break;

                case "26":
                    Redirect("CustomContent.aspx", "ContentID=2");
                    break;

                case "27":
                    Redirect("CustomContent.aspx", "ContentID=3");
                    break;

                case "28":
                    Redirect("CustomContent.aspx", "ContentID=5");
                    break;

                case "29":
                    Redirect("CustomContent.aspx", "ContentID=5");
                    break;

                case "30":
                    Redirect("CustomContent.aspx", "ContentID=6");
                    break;

                case "31":
                    Redirect("DashboardPlayerTransaction.aspx");
                    break;
                case "32":
                    Redirect("DashboardPlayerEarnings.aspx");
                    break;
                case "33":
                    Redirect("DashboardProfitability.aspx");
                    break;
                case "34":
                    Redirect("DashboardPlayerGroups.aspx");
                    break;
            }
        }

        private void AddNavLinkClassToAllLink(string requestedPath)
        {
            if (string.IsNullOrEmpty(requestedPath))
            {
                alnkPlayerInfo.Attributes.Add("class", "nav-link active");
                return;
            }
            Session["ActiveTabOnClick"] = null;
            switch (requestedPath)
            {
                case "1":
                case "playerdashboard":
                    {
                        alnkPlayerInfo.Attributes.Add("class", "nav-link active");
                        break;
                    }
                case "3":
                case "dashboardtrips":
                    {
                        alnkTrips.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "4":
                case "dashboardtierhistory":
                    {
                        alnkTierHistory.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "5":
                case "dashboardplayerearningsTier":
                    {
                        alnkTierPointsEarnings.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "8":
                case "dashboardoffer":
                    {
                        alnkOffers.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "11":
                case "dashboardrunningbalance":
                    {
                        alnkRunningBalances.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "12":
                case "dashboardpendingearning":
                    {
                        alnkPendingEarnings.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "13":
                case "dashboardgiftearnings":
                    {
                        alnkEarnings.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "15":
                case "dashboardbucketawards":
                    {
                        alnkAwards.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "16":
                case "dashboardoverflowearnings":
                    {
                        alnkOverflowEarnings.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "17":
                case "dashboardcontactinformation":
                    {
                        alnkContactInformation.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "18":
                case "dashboarddiscretionarycomps":
                    {
                        alnkDiscretionaryComp.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "19":
                case "playereventblock":
                    {
                        alnkEventBlock.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "21":
                case "dashboardviewdiscountdetails":
                    alnkDiscounts.Attributes.Add("class", "nav-link active");
                    break;

                case "24":
                case "dashboardpbtaward":
                    {
                        alnkUPTranasaction.Attributes.Add("class", "nav-link active");
                        break;
                    }

                case "25":
                case "26":
                case "27":
                case "28":
                case "29":
                case "30":
                    Redirect("PlayerDashBoard.aspx");
                    break;

                case "31":
                case "dashboardplayertransaction":
                    {
                        alnkPlayerTransaction.Attributes.Add("class", "nav-link active");
                        break;
                    }
                case "32":
                case "dashboardplayerearnings":
                    {
                        alnkEarnings.Attributes.Add("class", "nav-link active");
                        break;
                    }
                case "33":
                case "dashboardprofitability":
                    {
                        a1nkProfitability.Attributes.Add("class", "nav-link active");
                        break;
                    }
                case "34":
                case "dashboardplayergroups":
                    {
                        alnkGroups.Attributes.Add("class", "nav-link active");
                        break;
                    }
            }
        }

        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {
            PlayerFunction func = Session["PlayerFunction"] as PlayerFunction;
            func.Authorized = false;
            long lnPlayerId = Convert.ToInt64(Session[PLAYER_ID]);
            switch ((OverRideType)overridetype.OverrideTypeId)
            {
                case OverRideType.RemoveConfigExclusion:
                    ViewConfigurableExclusion(lnPlayerId);
                    break;
                default:
                    break;
            }

            Session[PLAYER_FUNCTION] = null;
            Session["linkedplayer"] = null;
            Session["AdjustEntries"] = null;
            Session["CurrentAction"] = null;

            TxtAuthComment.Text = string.Empty;
            TxtAuthorisationPwd.Text = string.Empty;
            txtUserID.Text = string.Empty;
            ddlAdjustBalance.SelectedIndex = -1;
            ddlAdjustChoiceCredit.SelectedIndex = -1;
            ddlAdjustGift.SelectedIndex = -1;
            ddlLinkReason.SelectedIndex = -1;
            ddlUnLinkReason.SelectedIndex = -1;
            ddlTierReason.SelectedIndex = -1;
            ddlAdjustEntriesReason.SelectedIndex = -1;
            ddlPendingEarningReason.SelectedIndex = -1;
            ddlDeleteDAPReason.SelectedIndex = -1;
            ddlDeleteProperty86.SelectedIndex = -1;
            ddlPropertyDAPReason.SelectedIndex = -1;
            ddlEditDapAccount.SelectedIndex = -1;
            ddlDeleteExclusionReason.SelectedIndex = -1;
            lblError.Text = string.Empty;
        }

        protected void btnPopupSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtAuthority = (DataTable)Session["Authority"];
                if (dtAuthority != null && dtAuthority.Rows.Count > 0)
                {
                    foreach (DataRow dr in dtAuthority.Rows)
                    {
                        bool TPasswordYes = false;
                        bool TCommentYes = false;
                        bool GPasswordYes = false;
                        bool GCommentYes = false;

                        if (dr["FunctionName"].ToString() == "TIERPOINTADJUST")
                        {
                            TPasswordYes = Convert.ToString(dr["PasswordFlag"]) == "" ? false : true;
                            TCommentYes = Convert.ToString(dr["CommentFlag"]) == "" ? false : true;
                        }
                        if (dr["FunctionName"].ToString() == "GIFTTIER")
                        {
                            GPasswordYes = Convert.ToString(dr["PasswordFlag"]) == "" ? false : true;
                            GCommentYes = Convert.ToString(dr["CommentFlag"]) == "" ? false : true;
                        }
                    }
                }

                //Fixed the issue #2263 by Lalit on 9th June 2015
                if (overridetype.ShowPassword && overridetype.RequirePassword && (TxtAuthorisationPwd.Text == string.Empty || (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization && txtUserID.Text == string.Empty)))
                {
                    if (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization && txtUserID.Text == string.Empty)
                    {
                        lblError.Text = "Enter Your Username/Password";
                    }
                    else
                    {
                        lblError.Text = "Enter Your Password";
                    }
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopProgressBar", "StopProgressBar();", true);
                }
                else if (overridetype.ShowReason && overridetype.RequireReason && SelectedReasonId() == GlobalConstants.ZERO)
                {
                    lblError.Text = "Select Your Reason";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopProgressBar", "StopProgressBar();", true);
                }
                else if (overridetype.ShowComment && overridetype.RequireComment && TxtAuthComment.Text == string.Empty)
                {
                    lblError.Text = "Enter Your Comment";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopProgressBar", "StopProgressBar();", true);
                }
                else if ((overridetype.ShowPassword && TxtAuthorisationPwd.Text != string.Empty) || (overridetype.ShowPassword && overridetype.RequirePassword))
                {
                    GetUsers();
                }
                else
                {
                    DoOverrideAction();
                }
            }
            catch (ThreadAbortException)
            { }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopProgressBar", "StopProgressBar();", true);
            }
            finally
            {
                UpdatePanel2.Update();
            }
        }

        #endregion

        #region " Private Methods " 

        private void SetPermission()
        {
            if (!string.IsNullOrEmpty(UPlayerId) && !PlayerId.Equals(0))
            {
                GroupPermissionInfo groupPermissionInfo;
                if (Session[GROUP_PERMISSION] != null)
                {
                    groupPermissionInfo = (GroupPermissionInfo)Session[GROUP_PERMISSION];
                }
                else
                {
                    groupPermissionInfo = GetMenusPermission();
                    Session[GROUP_PERMISSION] = groupPermissionInfo;
                }

                #region // Player info menus
                alnkTierHistory.Visible = groupPermissionInfo.VIEWTIERHISTORYTAB;
                alnkTrips.Visible = groupPermissionInfo.VIEWTRIPSTAB;
                alnkContactInformation.Visible = groupPermissionInfo.VIEWCONTACTINFOTAB;
                alnkGroups.Visible = groupPermissionInfo.VIEWPLAYERGROUPSTAB;

                long propertyId = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : 0;
                playerID = Session[PLAYER_ID] != null ? Convert.ToInt64(Session[PLAYER_ID].ToString()) : 0;
                string message = string.Empty;
                List<PlayerRestriction> playerRestrictions = GetPlayerRestriction(playerID, propertyId, new List<Restrictions>() { Restrictions.EditContactPreferences, Restrictions.EditPatronData }, objGroupPermission.DAPOVERRIDE);
                if (playerRestrictions.Any(x => x.IsRestricted))
                {
                    var highPriorityPlayerRestriction = playerRestrictions.OrderBy(x => x.ExclusionPlan?.Priority).FirstOrDefault();
                    string planName = highPriorityPlayerRestriction.ExclusionPlan != null ? highPriorityPlayerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty;
                    message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, planName).Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                }
                else if (_IsMergeVictim || _Deceased)
                {
                    message = Globalize(GlobalResourceKeys.NotAllowedAccountStatus_Key);
                }

                if (!string.IsNullOrWhiteSpace(message))
                {
                    alnkContactInformation.Attributes.Add("onclick", $"showModelPopup('{Globalize(GlobalResourceKeys.ALERT_KEY)}','','warn', '{message}');");
                }
                if (Archived || _Dap)
                {
                    alnkContactInformation.Attributes.Add("onclick", $"showModelPopup('CONTACT INFORMATION','','warn', '{Globalize(GlobalResourceKeys.NotAllowedAccountStatus_Key)}');");
                }

                #endregion

                #region  // Player Transaction menus
                alnkPlayerTransaction.Visible = groupPermissionInfo.VIEWPLAYERBUCKETTRANSACTION;
                alnkUPTranasaction.Visible = groupPermissionInfo.VIEWPROMOTRANSACTIONSTAB;
                alnkRunningBalances.Visible = groupPermissionInfo.VIEWRUNNINGBALANCESTAB;
                alnkDiscretionaryComp.Visible = groupPermissionInfo.VIEWDISCRETIONARYCOMPTAB;

                #endregion

                #region // Earnings menus
                alnkEarnings.Visible = groupPermissionInfo.VIEWPLAYERBUCKETEARNING;
                alnkTierPointsEarnings.Visible = groupPermissionInfo.VIEWTIERPOINTEARNINGSTAB;
                alnkPendingEarnings.Visible = groupPermissionInfo.VIEWPENDINGEARN;
                alnkOverflowEarnings.Visible = groupPermissionInfo.VIEWOVERFLOWRATINGS;

                #endregion

                #region // Events & Promotions menus

                alnkOffers.Visible = groupPermissionInfo.VIEWOFFERSTAB;
                alnkAwards.Visible = groupPermissionInfo.VIEWAWARDSTAB;
                alnkEventBlock.Visible = groupPermissionInfo.EBM_EVENTBLOCKVIEW;
                alnkDiscounts.Visible = groupPermissionInfo.VIEWPLAYERDISCOUNTS;
                alnkKioskPromotions.Visible = groupPermissionInfo.VIEWKIOSKPROMOTIONSTAB;

                if (groupPermissionInfo.VIEWKIOSKPROMOTIONSTAB)
                {
                    SetupKioskManagerTab(groupPermissionInfo);

                }
                alnkKioskPromotions.Attributes.Add("onclick", $"openKioskManager('{Browser}','{KioskURL}')");
                #endregion

                #region Custom Button Permission

                var _customButtonConfigEntity = new CustomButtonConfigurationEntity
                {
                    Active = null
                };

                var _CustomButtonConfigManager = new CustomButtonConfigurationManager();
                List<CustomButtonConfigurationEntity> customButtons = _CustomButtonConfigManager.GetCustomButtonDetail(_customButtonConfigEntity);

                alnkCustomBtn1.Visible = alnkCustomBtn2.Visible = alnkCustomBtn3.Visible = alnkCustomBtn4.Visible = alnkCustomBtn5.Visible = alnkCustomBtn6.Visible = false;

                alnkCustomBtn1.InnerText = customButtons.Where(x => x.Name.Equals("CustomContent1", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DisplayName;
                alnkCustomBtn2.InnerText = customButtons.Where(x => x.Name.Equals("CustomContent2", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DisplayName;
                alnkCustomBtn3.InnerText = customButtons.Where(x => x.Name.Equals("CustomContent3", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DisplayName;
                alnkCustomBtn4.InnerText = customButtons.Where(x => x.Name.Equals("CustomContent4", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DisplayName;
                alnkCustomBtn5.InnerText = customButtons.Where(x => x.Name.Equals("CustomContent5", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DisplayName;
                alnkCustomBtn6.InnerText = customButtons.Where(x => x.Name.Equals("CustomContent6", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DisplayName;

                bool isActive = false;
                bool isDashboard = false;

                isActive = customButtons.Where(x => x.Name.Equals("CustomContent1", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.Active ?? false;
                isDashboard = customButtons.Where(x => x.Name.Equals("CustomContent1", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.Dashboard ?? false;

                if (isActive && isDashboard)
                {
                    alnkCustomBtn1.Visible = groupPermissionInfo.VIEW_CUSTOMCONTENT1;
                }

                isActive = customButtons.Where(x => x.Name.Equals("CustomContent2", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.Active ?? false;
                isDashboard = customButtons.Where(x => x.Name.Equals("CustomContent2", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.Dashboard ?? false;

                if (isActive && isDashboard)
                {
                    alnkCustomBtn2.Visible = groupPermissionInfo.VIEW_CUSTOMCONTENT2;
                }

                isActive = customButtons.Where(x => x.Name.Equals("CustomContent3", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.Active ?? false;
                isDashboard = customButtons.Where(x => x.Name.Equals("CustomContent3", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.Dashboard ?? false;

                if (isActive && isDashboard)
                {
                    alnkCustomBtn3.Visible = groupPermissionInfo.VIEW_CUSTOMCONTENT3;
                }

                isActive = customButtons.Where(x => x.Name.Equals("CustomContent4", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.Active ?? false;
                isDashboard = customButtons.Where(x => x.Name.Equals("CustomContent4", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.Dashboard ?? false;

                if (isActive && isDashboard)
                {
                    alnkCustomBtn4.Visible = groupPermissionInfo.VIEW_CUSTOMCONTENT4;
                }

                isActive = customButtons.Where(x => x.Name.Equals("CustomContent5", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.Active ?? false;
                isDashboard = customButtons.Where(x => x.Name.Equals("CustomContent5", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.Dashboard ?? false;

                if (isActive && isDashboard)
                {
                    alnkCustomBtn5.Visible = groupPermissionInfo.VIEW_CUSTOMCONTENT5;
                }

                isActive = customButtons.Where(x => x.Name.Equals("CustomContent6", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.Active ?? false;
                isDashboard = customButtons.Where(x => x.Name.Equals("CustomContent6", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.Dashboard ?? false;

                if (isActive && isDashboard)
                {
                    alnkCustomBtn6.Visible = groupPermissionInfo.VIEW_CUSTOMCONTENT6;
                }

                #endregion
            }
        }

        private void SetBucketViewsName()
        {
            List<BucketViewInfo> _bucketInfoCollection = BucketApiHandler.ApiAccess.GetAllBucketViews();
            Global.DisplayName.DisplayNameTierPoints = BucketViewHelper.TierPointsBucketViews(_bucketInfoCollection).FirstOrDefault().DisplayName;
            Global.DisplayName.DisplayNameUniversalPromo = BucketViewHelper.FreePlayBucketViews(_bucketInfoCollection).FirstOrDefault().DisplayName;
        }

        private GroupPermissionInfo GetMenusPermission()
        {
            string groupList = string.Empty;
            if (Session[AD_GROUP_LIST] != null)
            {
                groupList = Convert.ToString(Session[AD_GROUP_LIST]);
            }
            GroupPermissionInfo groupPermissionInfo = (new GroupPermissionManager()).GetFilteredGroupPermissions(groupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));

            return groupPermissionInfo;
        }

        private void SetupKioskManagerTab(GroupPermissionInfo objGroupPermissionInfo)
        {
            if (objGroupPermissionInfo.VIEWKIOSKPROMOTIONSTAB)
            {
                try
                {
                    SessionInfo objSessionInfoNew;
                    objSessionInfoNew = (SessionInfo)Session["UserSessionData"];

                    UserSessionManager objUserSessionManager = new UserSessionManager();
                    UserSessionInfo objUserSessionInfo = new UserSessionInfo
                    {
                        UpdatedBy = objSessionInfoNew.LoginName
                    };

                    KioskUrl KioskManager = new PlayerManager().GetKioskUrl(objSessionInfoNew.LoginName, objSessionInfoNew.ADGroupName);
                    if (!string.IsNullOrEmpty(KioskManager.EncryptedUrl))
                    {
                        Browser = KioskManager.Browser;

                        string decryptedURL = Cryptography.DecryptString(KioskManager.EncryptedUrl);
                        if (string.IsNullOrEmpty(decryptedURL))
                        {
                            ErrorLoggerDAL.ErrorLog("Page_Load", "uc_PlayerDashBoardTopMenu.aspx.cs", "Could not decrypt Kiosk Manager URL!");
                        }

                        KioskURL = string.Format("{0}{1}", decryptedURL, UniversalPlayerID);

                        KioskURL = string.Format("{0}&domain={1}&userId={2}", KioskURL, objSessionInfoNew.ADGroupName, objSessionInfoNew.LoginName);
                    }
                    else
                    {
                        Browser = string.Empty;
                        KioskURL = string.Empty;
                        ErrorLoggerDAL.ErrorLog("Page_Load", "uc_PlayerDashBoardTopMenu.aspx.cs", "KioskManagerURL url is missing!");
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                }
            }
        }

        private void Redirect(string pageName, string p1 = null)
        {
            Response.Redirect($"~/{pageName}?UPlayerId={UPlayerId}&PlayerId={PlayerId}&{p1}");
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

        private void DisplayOverride()
        {

            if (hdnOverrideTypeID.Value != GlobalConstants.ZERO)
            {
                try
                {
                    OverrideDAL overridedal = new OverrideDAL();
                    overridetype = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(hdnOverrideTypeID.Value))[0];
                    pnlReason.Style.Add("display", overridetype.ShowReason ? "block" : "none");
                    pnlComment.Style.Add("display", overridetype.ShowComment ? "block" : "none");
                    pnlPass.Style.Add("display", overridetype.ShowPassword ? "block" : "none");
                    pnlLoginName.Style.Add("display", overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization ? "block" : "none");
                    reqReason.Style.Add("display", overridetype.RequireReason ? "block" : "none");
                    reqPass.Style.Add("display", overridetype.RequirePassword ? "block" : "none");
                    reqComment.Style.Add("display", overridetype.RequireComment ? "block" : "none");
                    ddlAdjustChoiceCredit.Style.Add("display", "none");
                    ddlAdjustBalance.Style.Add("display", "none");
                    ddlLinkReason.Style.Add("display", "none");
                    ddlUnLinkReason.Style.Add("display", "none");
                    ddlTierReason.Style.Add("display", "none");
                    ddlExclusionReason.Style.Add("display", "none");
                    ddlAddExclusion.Style.Add("display", "none");
                    ddlRemoveExclusion.Style.Add("display", "none");
                    ddlAdjustEntriesReason.Style.Add("display", "none");
                    ddlAdjustGift.Style.Add("display", "none");
                    ddlPendingEarningReason.Style.Add("display", "none");
                    ddlDeleteDAPReason.Style.Add("display", "none");
                    ddlDeleteProperty86.Style.Add("display", "none");
                    ddlPropertyDAPReason.Style.Add("display", "none");
                    ddlEditDapAccount.Style.Add("display", "none");
                    ddlDeleteExclusionReason.Style.Add("display", "none");
                    ddlIssueComp.Style.Add(DISPLAY, NONE);
                    ddlBucketReason.Style.Add(DISPLAY, NONE);
                    ddlAdjustGroupRewardBalanceReason.Style.Add(DISPLAY, NONE);
                    ddlPinReason.Style.Add(DISPLAY, NONE);

                    //Overriding for Issue Comp as Secondary Auth is required in case the Limits are exhausted.
                    if (Session[PLAYER_FUNCTION] != null)
                    {
                        PlayerFunction func = Session[PLAYER_FUNCTION] as PlayerFunction;
                        if (func.FunctionValue1 == COMP_SECONDARY_AUTH || func.FunctionValue1 == DCOMP_SECONDARY_AUTH)
                        {
                            overridetype.IsActiveSecondaryUserAuthorization = true;
                            overridetype.IsVisibleSecondaryUserAuthorization = true;
                            overridetype.RequirePassword = true;
                            overridetype.RequireComment = true;
                            overridetype.RequireReason = true;
                            overridetype.ShowComment = true;
                            overridetype.ShowPassword = true;
                            overridetype.ShowReason = true;
                            pnlReason.Style.Add("display", "block");
                            pnlComment.Style.Add("display", "block");
                            pnlPass.Style.Add("display", "block");
                            reqReason.Style.Add("display", "block");
                            reqPass.Style.Add("display", "block");
                            reqComment.Style.Add("display", "block");

                            pnlLoginName.Style.Add("display", overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization ? "block" : "none");
                        }
                    }

                    switch ((OverRideType)Convert.ToInt64(hdnOverrideTypeID.Value))
                    {
                        case OverRideType.AdjustLoyaltyCredit:
                            ddlAdjustChoiceCredit.Style.Add(DISPLAY, BLOCK);
                            break;

                        case OverRideType.AdjustBucketBalance:
                            //todo ddlAdjustGift.Style.Add(DISPLAY, BLOCK);
                            ddlAdjustBalance.Style.Add(DISPLAY, BLOCK);
                            break;

                        case OverRideType.Linkplayer:
                            ddlLinkReason.Style.Add(DISPLAY, BLOCK);
                            break;
                        case OverRideType.Unlinkplayer:
                            ddlUnLinkReason.Style.Add(DISPLAY, BLOCK);
                            break;

                        case OverRideType.Adjustplayertier:
                            ddlTierReason.Style.Add(DISPLAY, BLOCK);
                            break;

                        case OverRideType.AdjustAwarded:
                            ddlAdjustEntriesReason.Style.Add(DISPLAY, BLOCK);
                            break;

                        case OverRideType.PendingEarnings:
                            ddlPendingEarningReason.Style.Add(DISPLAY, BLOCK);
                            break;

                        case OverRideType.DeleteDAP:
                            ddlDeleteDAPReason.Style.Add(DISPLAY, BLOCK);
                            break;

                        case OverRideType.DeleteProperty86:
                            ddlDeleteProperty86.Style.Add(DISPLAY, BLOCK);
                            break;

                        case OverRideType.AddProperty86:
                            ddlPropertyDAPReason.Style.Add(DISPLAY, BLOCK);
                            break;

                        case OverRideType.InactiveAccountAuthorization:
                            ddlEditDapAccount.Style.Add("display", "block");
                            break;

                        case OverRideType.AddExclusion:
                            ddlExclusionReason.Style.Add("display", "block");
                            break;
                        case OverRideType.AddConfigExclusion:
                            ddlAddExclusion.Style.Add("display", "block");
                            break;
                        case OverRideType.RemoveConfigExclusion:
                            ddlRemoveExclusion.Style.Add("display", "block");
                            break;
                        case OverRideType.DeleteExclusion:
                            ddlDeleteExclusionReason.Style.Add("display", "block");
                            break;

                        case OverRideType.IssueComp:
                            ddlIssueComp.Style.Add(DISPLAY, BLOCK);
                            break;

                        case OverRideType.BucketActivation:
                            ddlBucketReason.Style.Add(DISPLAY, BLOCK);
                            break;
                        case OverRideType.AdjustCorporateRewardBalance:
                            ddlAdjustGroupRewardBalanceReason.Style.Add(DISPLAY, BLOCK);
                            break;
                        case OverRideType.PinUpdate:
                            ddlPinReason.Style.Add(DISPLAY, BLOCK);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().ReflectedType.Name, ex.Message);
                }
            }
        }

        private void InitializeAuthorizeModalPopup()
        {
            var overridereasonsDataSet = objPlayerManager.GetOverrideReasons(null);
            var overridereasonsList = overridereasonsDataSet.Tables[0].AsEnumerable()
                .Select(datarow => new OverrideReason
                {
                    Reason = datarow.Field<string>(OVERRIDE_REASON),
                    TypeId = datarow.Field<long>("OverrideTypeId"),
                    ID = datarow.Field<long>("ID")
                }).ToList();

            BindOverRideReasons(ddlAdjustGift, OverRideType.AdjustBucketBalance, overridereasonsList);
            BindOverRideReasons(ddlAdjustChoiceCredit, OverRideType.AdjustLoyaltyCredit, overridereasonsList);
            BindOverRideReasons(ddlAdjustGift, OverRideType.AdjustGiftPoints, overridereasonsList);
            BindOverRideReasons(ddlAdjustBalance, OverRideType.AdjustBucketBalance, overridereasonsList);
            BindOverRideReasons(ddlEditDapAccount, OverRideType.InactiveAccountAuthorization, overridereasonsList);
            BindOverRideReasons(ddlAdjustEntriesReason, OverRideType.AdjustAwarded, overridereasonsList);
            BindOverRideReasons(ddlPendingEarningReason, OverRideType.PendingEarnings, overridereasonsList);
            BindOverRideReasons(ddlDeleteDAPReason, OverRideType.DeleteDAP, overridereasonsList);
            BindOverRideReasons(ddlDeleteProperty86, OverRideType.DeleteProperty86, overridereasonsList);
            BindOverRideReasons(ddlPropertyDAPReason, OverRideType.AddProperty86, overridereasonsList);
            BindOverRideReasons(ddlExclusionReason, OverRideType.AddExclusion, overridereasonsList);
            BindOverRideReasons(ddlDeleteExclusionReason, OverRideType.DeleteExclusion, overridereasonsList);
            BindOverRideReasons(ddlIssueComp, OverRideType.IssueComp, overridereasonsList);
            BindOverRideReasons(ddlBucketReason, OverRideType.BucketActivation, overridereasonsList);
            BindOverRideReasons(ddlAdjustGroupRewardBalanceReason, OverRideType.AdjustCorporateRewardBalance, overridereasonsList);
            BindOverRideReasons(ddlPinReason, OverRideType.PinUpdate, overridereasonsList);
            ddlTierReason.DataSource = objPlayerManager.GetTierReasonLookup();
            ddlTierReason.DataTextField = "TierReason";
            ddlTierReason.DataValueField = REASON_ID;
            ddlTierReason.DataBind();
            ddlTierReason.Items.Insert(0, new ListItem(SELECT_REASON, GlobalConstants.ZERO));

            linkOrUnlink = "Linked";
            ddlLinkReason.DataSource = objPlayerManager.GetLinkUnlinkReasonLookup(linkOrUnlink);
            ddlLinkReason.DataTextField = "LinkPlayerReason";
            ddlLinkReason.DataValueField = REASON_ID;
            ddlLinkReason.DataBind();
            ddlLinkReason.Items.Insert(0, new ListItem(SELECT_REASON, GlobalConstants.ZERO));

            linkOrUnlink = "UnLinked";
            ddlUnLinkReason.DataSource = objPlayerManager.GetLinkUnlinkReasonLookup(linkOrUnlink);
            ddlUnLinkReason.DataTextField = "LinkPlayerReason";
            ddlUnLinkReason.DataValueField = REASON_ID;
            ddlUnLinkReason.DataBind();
            ddlUnLinkReason.Items.Insert(0, new ListItem(SELECT_REASON, GlobalConstants.ZERO));

            ddlAddExclusion.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.AddConfigExclusion);
            ddlAddExclusion.DataTextField = OVERRIDE_REASON;
            ddlAddExclusion.DataValueField = REASON_ID;
            ddlAddExclusion.DataBind();
            ddlAddExclusion.Items.Insert(0, new ListItem(SELECT_REASON, GlobalConstants.ZERO));

            ddlRemoveExclusion.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.RemoveConfigExclusion);
            ddlRemoveExclusion.DataTextField = OVERRIDE_REASON;
            ddlRemoveExclusion.DataValueField = REASON_ID;
            ddlRemoveExclusion.DataBind();
            ddlRemoveExclusion.Items.Insert(0, new ListItem(SELECT_REASON, GlobalConstants.ZERO));

        }

        private void BindOverRideReasons(DropDownList dropDownList, OverRideType overRideType, List<OverrideReason> overrideReasons)
        {
            try
            {
                var reasons = overrideReasons.Where(x => x.TypeId == (long)overRideType);
                dropDownList.DataSource = reasons;
                dropDownList.DataTextField = "Reason";
                dropDownList.DataValueField = "ID";
                dropDownList.DataBind();
                dropDownList.Items.Insert(0, new ListItem(SELECT_REASON, GlobalConstants.ZERO));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        ///// <summary>
        ///// Bindddls the AdjustCompEarning.
        ///// </summary>
        private void BindddlAdjustCompEarning()
        {
            try
            {
                ddlAdjustBalance.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.AdjustBucketBalance);
                ddlAdjustBalance.DataTextField = OVERRIDE_REASON;
                ddlAdjustBalance.DataValueField = REASON_ID;
                ddlAdjustBalance.DataBind();
                ddlAdjustBalance.Items.Insert(0, new ListItem(SELECT_REASON, GlobalConstants.ZERO));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        ///// <summary>
        ///// Bindddls the TierReason.
        ///// </summary>
        private void BindddlTierReason()
        {
            try
            {
                ddlTierReason.DataSource = objPlayerManager.GetTierReasonLookup();
                ddlTierReason.DataTextField = TIER_REASON;
                ddlTierReason.DataValueField = REASON_ID;
                ddlTierReason.DataBind();
                ddlTierReason.Items.Insert(0, new ListItem(SELECT_REASON, GlobalConstants.ZERO));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        ///// <summary>
        ///// Bindddls the LinkReason.
        ///// </summary>
        private void BindddlLinkReason()
        {
            try
            {
                linkOrUnlink = "Linked";
                ddlLinkReason.DataSource = objPlayerManager.GetLinkUnlinkReasonLookup(linkOrUnlink);
                ddlLinkReason.DataTextField = LINKPLAYER_REASON;
                ddlLinkReason.DataValueField = REASON_ID;
                ddlLinkReason.DataBind();
                ddlLinkReason.Items.Insert(0, new ListItem(SELECT_REASON, GlobalConstants.ZERO));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        ///// <summary>
        ///// Bindddls the UnLinkReason.
        ///// </summary>
        private void BindddlUnLinkReason()
        {
            try
            {
                linkOrUnlink = "UnLinked";
                ddlUnLinkReason.DataSource = objPlayerManager.GetLinkUnlinkReasonLookup(linkOrUnlink);
                ddlUnLinkReason.DataTextField = LINKPLAYER_REASON;
                ddlUnLinkReason.DataValueField = REASON_ID;
                ddlUnLinkReason.DataBind();
                ddlUnLinkReason.Items.Insert(0, new ListItem(SELECT_REASON, GlobalConstants.ZERO));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void ShowAuthorizationPopup()
        {
            PlayerFunction func = Session[PLAYER_FUNCTION] as PlayerFunction;
            if (func != null && func.PlayerFunctionType == OverRideType.DeleteDAP && func.FunctionValue1.Equals(STEP_1, StringComparison.InvariantCultureIgnoreCase))
            {
                int flag2 = 0;
                try
                {
                    hdnOverrideTypeID.Value = Convert.ToInt64(OverRideType.DeleteDAP).ToString();
                    DisplayOverride();
                    flag2 = AuthorizePlayer();
                    func.FunctionValue1 = STEP_2;
                    if (flag2 == 0)
                    {
                        string Msg = "User does not have permissions to use this function";
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Delete DAP Account", "PumaMessage('" + Msg + "', 'Delete DAP Account');", true);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                }
            }
        }

        /// <summary>
        /// Gets the users.
        /// </summary>
        private void GetUsers()
        {
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            lblError.Text = "";

            //Getting Session values
            SessionInfo objSessionInfoNew;

            try
            {
                objSessionInfoNew = (SessionInfo)Session[USER_SESSION_DATA];

                UserSessionManager objUserSessionManager = new UserSessionManager();
                UserSessionInfo objUserSessionInfo = new UserSessionInfo();
                objUserSessionInfo.Userid = string.IsNullOrEmpty(txtUserID.Text) ? objSessionInfoNew.LoginName : txtUserID.Text;
                objUserSessionInfo.UpdatedDate = DateTime.Now;
                objUserSessionInfo.UpdatedBy = objSessionInfoNew.LoginName;
                objUserSessionInfo.LoginDateTime = DateTime.Now;
                objUserSessionInfo.LastActivitydatetime = DateTime.Now;
                objUserSessionInfo.IPAddress = lstrDeviceIP;
                objUserSessionInfo.UserGroups = objSessionInfoNew.ADGroups;
                objUserSessionInfo.ADGroupName = objSessionInfoNew.ADGroupName;

                if (ViewState[PASSWORD_VALIDILITY_1] != null && ViewState[PASSWORD_VALIDILITY_1].ToString() == ONE)
                {
                    SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                    Response.Redirect("Home.aspx");
                }
                else if (ViewState[PASSWORD_VALIDILITY_1] != null && ViewState[PASSWORD_VALIDILITY_1].ToString() == "2")
                {
                    ViewState[PASSWORD_VALIDILITY_1] = GlobalConstants.ZERO;
                }
                else if (ViewState[PASSWORD_VALIDILITY_1] != null && ViewState[PASSWORD_VALIDILITY_1].ToString() == "3")
                {
                    ViewState[PASSWORD_VALIDILITY_1] = GlobalConstants.ZERO;
                }
                else
                {
                    GetActiveDirectoryUsers(objUserSessionInfo);
                }
            }
            catch (ThreadAbortException)
            { }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopProgressBar", "StopProgressBar();", true);
            }
        }

        /// <summary>
        /// Gets the active directory users.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        private void GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {
            StringBuilder adsgroup = new StringBuilder();
            string AdGroupSites = string.Empty;
            string LoginName = string.Empty;
            bool _loginSuccess = false;
            string AdSessionId = string.Empty;
            string domainName = string.Empty;
            PlayerFunction func = Session["PlayerFunction"] as PlayerFunction;
            switch (overridetype.OverrideTypeId)
            {
                case (int)OverRideType.AdjustBucketBalance:
                case (int)OverRideType.AdjustLoyaltyCredit:
                case (int)OverRideType.AdjustGiftPoints:
                    if (Session["AccessDap"] != null && (bool)Session["AccessDap"])
                        _action = "AdjustBucketValue";
                    break;

                case (int)OverRideType.InactiveAccountAuthorization:
                    if (func.FunctionValue1 == "DeleteDeceasedFlag")
                        _action = "DeceasedPlayerUnFlagged";
                    break;

                case (int)OverRideType.DeleteExclusion:
                    if (func.FunctionValue1 == "DeleteExclusion")
                        _action = "DAPPlayerUnflagged";
                    break;

                default:
                    _action = string.Empty;
                    break;
            }

            List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = null;
            UserSessionManager objUserSessionManager = new UserSessionManager();
            try
            {
                LoginManager objLoginManager = new LoginManager();

                #region GET ActiveDirectoryGroups

                domainName = objUserSessionInfo.ADGroupName;
                ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(domainName);
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, objUserSessionInfo.Userid, TxtAuthorisationPwd.Text.Trim()); //GETTING ACTIVE DIRECTORY GROUP INFO

                #endregion GET ActiveDirectoryGroups

                if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                {
                    for (int i = 0; i < lstActiveDirGrpInfo.Count; i++)
                    {
                        adsgroup.Append(lstActiveDirGrpInfo[i].GroupName);
                        adsgroup.Append(",");
                    }

                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    AdGroupSites = objAccessControlManager.getSitesforAdGroupAsCSV(string.Empty, adsgroup.ToString());

                    #region Set User Property Access

                    if (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization && txtUserID.Visible)
                    {
                        DataSet dsProperty = null;
                        try
                        {
                            ///Cache the Properties associated with user groups where the signed on user belongs
                            ///
                            dsProperty = objUserSessionManager.ADGroupUserPropertyAccess(adsgroup.ToString());
                            var Properties = from myRow in dsProperty.Tables[0].AsEnumerable() select myRow[0];

                            StringBuilder sb = new StringBuilder();
                            StringBuilder sbDefaultFlag = new StringBuilder();
                            foreach (int value in Properties)
                            {
                                sb.Append(Convert.ToString(value) + ",");
                            }

                            DataView dv = dsProperty.Tables[0].DefaultView;
                            dv.RowFilter = "DefaultFlag = 1";
                            if (dv.Table.Rows.Count > 0)
                            {
                                Session["SecondaryAuth_DefaultProp"] = Convert.ToInt64(dv[0][0]);
                            }
                            else
                            {
                                Session["SecondaryAuth_DefaultProp"] = Convert.ToInt64(dsProperty.Tables[0].Rows[0][0]);
                            }
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                            Session["SecondaryAuth_DefaultProp"] = 1; // Handle bad scenario
                        }
                    }

                    #endregion Set User Property Access

                    Session[AD_GROUP_LIST] = adsgroup.ToString();
                    ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                    LoginName = objUserSessionInfo.Userid;

                    ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;

                    #region Check Password Expiration

                    try
                    {
                        if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                        {
                            ViewState[PASSWORD_VALIDILITY_1] = "3";
                            Session["PasswordChgMsg"] = "You are required to change your password at first logon";
                            string Message = "You are required to change your password at first log on"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
                        }
                        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge) || (lstActiveDirGrpInfo[0].PWDExpInDays) > objConfigInfo.PwdExpNotifyPeriod)
                        {
                            _loginSuccess = true;
                        }
                        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0) && (lstActiveDirGrpInfo[0].PWDExpInDays) <= objConfigInfo.PwdExpNotifyPeriod)
                        {
                            ViewState[PASSWORD_VALIDILITY_1] = ONE;

                            objUserSessionInfo.UserGroups = adsgroup.ToString();
                            SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                            LoginName = objUserSessionInfo.Userid;
                            ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                            AdSessionId = Convert.ToString(SessionId);
                        }
                        else
                        {
                            ViewState[PASSWORD_VALIDILITY_1] = "2";
                            string Message = "Your password has expired. Do you wish to change?"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                    }

                    #endregion Check Password Expiration
                }
                else
                {
                    lblError.Text = "Invalid Credentials.";
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "DashBoard", "Invalid Username or Password.");
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Invalid Username or Password.";
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            long _lnPropId = Convert.ToInt64(Session[DEFAULT_PROPERTY]);
            SessionInfo objSessInfoNew = (SessionInfo)Session["UserSessionData"];
            if (_loginSuccess)
            {
                SessionInfo objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                playerID = Convert.ToInt64(Session["PlayerId"]);
                if (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization)
                {
                    GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
                    GroupPermissionInfo objGroupPermissionInfo;
                    objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(adsgroup.ToString(), Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                    isChargelessCompPermission = objGroupPermissionInfo.ISSUECASHLESSCOMP;
                    if (objGroupPermissionInfo != null && (objGroupPermissionInfo.INACTIVEACCOUNTAUTH || (OverRideType)overridetype.OverrideTypeId == OverRideType.IssueComp) && objUserSessionInfo.Userid != objSessionInfoNew.LoginName)
                    {
                        // below are used for secondary authrozation
                        if ((OverRideType)overridetype.OverrideTypeId == OverRideType.IssueComp)
                        {
                            // Getting secondary user details
                            UserLoginDataStore details = (new LoginManager()).GetLoginDetails(domainName, objUserSessionInfo.Userid);

                            // Getting secondary user ADGroupsId
                            func.CompIssueInfo.SupervisorAdGroupIds = GetADGroupsIds();
                            func.CompIssueInfo.SupervisorComments = TxtAuthComment.Text.Trim();
                            func.CompIssueInfo.SupervisorUserId = details.UserId;
                            func.CompIssueInfo.UserId = details.UserId;
                            if (ddlIssueComp.SelectedIndex > -1)
                                func.CompIssueInfo.SupervisorReasonID = Convert.ToInt64(ddlIssueComp.SelectedValue);
                            Session["PlayerFunction"] = func;

                            //Overriding the Secondary Auth functionality for Issue Comp.
                            //Used the Secondary Auth Flow by hardcoding it for Issue Comp.
                            if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                            {
                                Session["AdGroup"] = string.Join(COMMA, lstActiveDirGrpInfo.Select(x => x.GroupName));
                            }
                        }
                        DoOverrideAction();
                    }
                    else
                    {
                        _objACD.insertPlayerAccessLog(DateTime.Now, UniversalPlayerID, string.IsNullOrEmpty(txtUserID.Text.Trim()) ? objSessInfoNew.LoginName : txtUserID.Text, !string.IsNullOrEmpty(txtUserID.Text.Trim()) ? Convert.ToInt64(Session["SecondaryAuth_DefaultProp"]) : _lnPropId, "Inactive", true, "Failed : LoyaltyWebApp_" + _action);
                        lblError.Text = "Unauthorized Access.";
                        ViewState["password1"] = string.Empty;
                    }
                }
                else
                {
                    DoOverrideAction();
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(_action) && !(_action == "AdjustBucketValue" && !(Session["AccessDap"] != null && (bool)Session["AccessDap"])))
                    _objACD.insertPlayerAccessLog(DateTime.Now, UniversalPlayerID, string.IsNullOrEmpty(txtUserID.Text.Trim()) ? objSessInfoNew.LoginName : txtUserID.Text, !string.IsNullOrEmpty(txtUserID.Text.Trim()) ? Convert.ToInt64(Session["SecondaryAuth_DefaultProp"]) : _lnPropId, "Inactive", true, "Failed : LoyaltyWebApp_" + _action);
                lblError.Text = "Please enter valid credentials.";
                ViewState["password1"] = string.Empty;
            }
        }

        private List<long> GetADGroupsIds()
        {
            List<long> adGroupIds = new List<long>();
            if (!string.IsNullOrWhiteSpace((string)Session[AD_GROUP_LIST]))
            {
                List<string> groupNames = Session[AD_GROUP_LIST].ToString().TrimEnd(',').Split(',').ToList<string>();
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                var groupDetails = objaccesscontrolmanager.GetActiveDirectoryGroupInfos();
                adGroupIds.AddRange(groupDetails.Where(x => groupNames.Any(y => y.ToLowerInvariant().Equals(x.GroupName.ToLowerInvariant()))).Select(z => z.GroupId).ToList<long>());
            }

            return adGroupIds;
        }

        /// <summary>
        /// Does the override action.
        /// </summary>
        private void DoOverrideAction()
        {
            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            PlayerFunction func = Session["PlayerFunction"] as PlayerFunction;
            func.Authorized = true;
            if (func.FunctionValue1 == "EditDapAccount" || func.FunctionValue1 == "DeleteDeceasedFlag" || (OverRideType)overridetype.OverrideTypeId == OverRideType.RemoveConfigExclusion)
                func.FunctionValue4 = string.IsNullOrEmpty(txtUserID.Text) ? objSessionInfo.LoginName : txtUserID.Text;
            Session["PlayerFunction"] = func;
            if (func.FunctionValue1 == "EditDapAccount")
                _action = "EditDappedProfile";
            else if (func.FunctionValue1 == "DeleteDeceasedFlag")
                _action = "DeceasedPlayerUnFlagged";
            else if (func.FunctionValue1 == "DeleteExclusion")
                _action = "DAPPlayerUnflagged";
            try
            {
                if (overridetype.ShowPassword)
                    Session[AUTH_PASSWORD] = 1;
                else
                    Session[AUTH_PASSWORD] = null;
                if (overridetype.ShowComment)
                {
                    Session[AUTH_COMMENTS] = TxtAuthComment.Text;
                    TxtAuthComment.Text = Empty;
                }
                else
                    Session[AUTH_COMMENTS] = null;
                if (overridetype.ShowReason)
                    Session[AUTH_REASON] = SelectedReasonId();
                else
                    Session[AUTH_REASON] = null;

                if (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization)
                    Session[SECONDARY_AUTH_CONFIG_CODE] = string.IsNullOrEmpty(txtUserID.Text) ? objSessionInfo.LoginName : txtUserID.Text;
                long lnPlayerId = Convert.ToInt64(Session[PLAYER_ID]);

                if ((OverRideType)overridetype.OverrideTypeId != OverRideType.IssueComp)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Dash", "hideSecAuthorizeModalPopup();", true);
                }

                if (_action == "AdjustBucketValue" && (Session["AccessDap"] != null && (bool)Session["AccessDap"]))
                    _accessControlManager.insertPlayerAccessLog(DateTime.Now, Session["str_UniversalPlayerID"].ToString(), objSessionInfo.LoginName, Convert.ToInt64(Session["DefaultProp"]), "Inactive", false, "LoyaltyWebApp_" + _action);

                switch ((OverRideType)overridetype.OverrideTypeId)
                {
                    case OverRideType.BucketActivation:
                        Response.Redirect("BucketVerticalSlice.aspx", false);
                        break;

                    case OverRideType.Adjustplayertier:
                        Session[AUTH_ADJUST] = ONE;

                        string popupHeaderTitle = $"ADJUST PLAYER TIER";
                        string pageName = "AdjustPlayerTier_Popup";
                        string popupHeight = "400px";

                        StringBuilder jsScriptBuilder = new StringBuilder();
                        jsScriptBuilder.Append($"parent.showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child=10','','','','{popupHeight}')");

                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Adjust", jsScriptBuilder.ToString(), true);

                        break;

                    case OverRideType.PinUpdate:
                        string popupHeaderTitlePinUpdate = func.FunctionValue4;
                        string pageNamePinUpdate = "PinEntry_Popup";
                        string popupHeightPinUpdate = func.FunctionValue5;
                        StringBuilder jsScriptBuilderPinUpdate = new StringBuilder();
                        jsScriptBuilderPinUpdate.Append($"parent.showModelPopup('{popupHeaderTitlePinUpdate}', '{pageNamePinUpdate}.aspx?Child=0','','','','{popupHeightPinUpdate}')");
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Adjust", jsScriptBuilderPinUpdate.ToString(), true);
                        break;

                    case OverRideType.AdjustBucketBalance:
                        if (func.FunctionValue2 != GlobalConstants.ZERO)
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow('#dialog1','AdjustBucketValue_Popup.aspx?Child=15','ADJUST BUCKET VALUE'," + lnPlayerId.ToString() + ");", true);

                        break;

                    case OverRideType.DeleteDAP:
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow('#dialog1','DeleteDapAccount_Popup.aspx?Child=10','DELETE DAP ACCOUNT'," + lnPlayerId.ToString() + ");", true);
                        break;

                    case OverRideType.Unlinkplayer:
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow('#dialog1','UnlinkPlayer_Popup.aspx?Child=12','UNLINK PLAYER'," + lnPlayerId.ToString() + ");", true);
                        break;

                    case OverRideType.Linkplayer:
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow('#dialog1','LinkPlayer_Popup.aspx?Child=13','LINK PLAYER'," + lnPlayerId.ToString() + ");", true);
                        break;

                    case OverRideType.IssueComp:
                        //Check all the Limits for the Secondary User and if the User is allowed to Override then go to Issue Comp Page.
                        if (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization)
                        {
                            bool isComp = false;
                            string authorizer = txtUserID.Text;
                            decimal compValue = Convert.ToDecimal(func.FunctionValue6);
                            decimal compAvailable = Convert.ToDecimal(func.FunctionValue7);
                            if (func.FunctionValue1 == COMP_SECONDARY_AUTH || func.FunctionValue1 == COMP_AUTH)
                                isComp = true;
                            IssueComp(isComp, authorizer, compValue, compAvailable, func.IsChargelessComp);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Dash", "Cancel();", true);
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow('#dialog1','IssueComp.aspx?Child=0','Issue Comp'," + playerID.ToString() + ");", true);
                        }
                        break;

                    case OverRideType.PendingEarnings:
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow('#dialog1','DashBoardUpdatePendingEarnings_pupup.aspx?Child=14','Update Pending Earning Status'," + lnPlayerId.ToString() + ");", true);
                        break;
                    case OverRideType.AddConfigExclusion:
                        ViewConfigurableExclusion(lnPlayerId);
                        break;
                    case OverRideType.RemoveConfigExclusion:
                        ViewConfigurableExclusion(lnPlayerId);
                        break;

                    case OverRideType.InactiveAccountAuthorization:
                        FormDAL.InsertOverridingLog
                            (
                                Request.UserHostAddress,
                                Session["AuthComments"] != null ? Session["AuthComments"].ToString() : string.Empty,
                                string.IsNullOrEmpty(txtUserID.Text) ? objSessionInfo.LoginName : txtUserID.Text,
                                objSessionInfo.LoginName,
                                "",
                                "",
                                Convert.ToInt64(Session[PLAYER_ID]),
                                Convert.ToInt64(Session[DEFAULT_PROPERTY]),
                                OverRideType.InactiveAccountAuthorization,
                                GlobalConstants.OasisLoyaltyApp,
                                0,
                                FormDAL.longornull(Session["AuthReason"]),
                                FormDAL.longornull(!string.IsNullOrWhiteSpace(TxtAuthorisationPwd.Text))
                            );

                        if (func.FunctionValue1 == "EditDapAccount")
                        {
                            Session["PlayerFunction"] = null;
                            Response.Redirect("EnrollNewPlayer.aspx?Mode=Edit");
                        }
                        else if (func.FunctionValue1 == "DeleteDeceasedFlag")
                        {
                            StringBuilder jsScriptBuilder1 = new StringBuilder();
                            jsScriptBuilder1.Append($"showModelPopup('DECEASED/INACTIVE PLAYER', 'BadProfile_PopUp.aspx?Child={2}','','','','300px')");
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder1.ToString(), true);
                        }
                        else if (func.FunctionValue1 == "DeleteExclusion")
                        {
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "launchWindow1('#dialog3','ViewExclusions_Popup.aspx?Child=14','Exclusions Management'," + lnPlayerId.ToString() + ");", true);
                        }
                        break;
                    case OverRideType.DeleteExclusion:
                        FormDAL.InsertOverridingLog
                            (
                                Request.UserHostAddress,
                                Session["AuthComments"] != null ? Session["AuthComments"].ToString() : string.Empty,
                                string.IsNullOrEmpty(txtUserID.Text) ? objSessionInfo.LoginName : txtUserID.Text,
                                objSessionInfo.LoginName,
                                "",
                                "",
                                Convert.ToInt64(Session[PLAYER_ID]),
                                Convert.ToInt64(Session[DEFAULT_PROPERTY]),
                                OverRideType.InactiveAccountAuthorization,
                                GlobalConstants.OasisLoyaltyApp,
                                0,
                                FormDAL.longornull(Session["AuthReason"]),
                                FormDAL.longornull(!string.IsNullOrWhiteSpace(TxtAuthorisationPwd.Text))
                            );
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "launchWindow1('#dialog3','ViewExclusions_Popup.aspx?Child=14','Exclusions Management'," + lnPlayerId.ToString() + ");", true);
                        break;
                    case OverRideType.AdjustCorporateRewardBalance:
                        Response.Redirect($"GroupBalanceRundown.aspx?tab=5", false);
                        break;

                    default:
                        ErrorLoggerDAL.ErrorLog(DO_OVERRIDE_ACTION, "DashBoard", "Unknown Override Type");
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// AuthorizePlayer
        /// </summary>
        /// <returns></returns>
        private int AuthorizePlayer()
        {
            DataSet dsfun = new DataSet();
            int ret = 0;
            try
            {
                dsfun.Clear();
                string _GroupList = string.Empty;
                if (Session[AD_GROUP_LIST] != null)
                {
                    _GroupList = Convert.ToString(Session[AD_GROUP_LIST]);
                }

                GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
                GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
                objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                DataSet dtPermission = objGroupPermissionManager.GetFunctionPermissionswithPwdComments(_GroupList);

                if (dtPermission.Tables.Count > 0)
                    if (dtPermission.Tables[0].Rows.Count > 0)
                        Session["Authority"] = dtPermission.Tables[0];

                PlayerFunction func = Session[PLAYER_FUNCTION] as PlayerFunction;
                if (func.PlayerFunctionType == OverRideType.Adjustplayertier)
                {
                    if (objGroupPermissionInfo.GIFTTIER)
                    {
                        ret = 1;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "OpenAuthorizationPopUp('#divAuthorize');", true);
                    }
                }
                else if (func.PlayerFunctionType == OverRideType.DeleteDAP)
                {
                    if (objGroupPermissionInfo.DELETEDAPACCOUNT)
                    {
                        ret = 1;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "OpenAuthorizationPopUp('#divAuthorize');", true);
                    }
                }
                else if (func.PlayerFunctionType == OverRideType.AdjustBucketBalance ||
                    func.PlayerFunctionType == OverRideType.AdjustLoyaltyCredit
                    )
                {
                    ret = 1;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "OpenAuthorizationPopUp('#divAuthorize');", true);
                }
                else if (func.PlayerFunctionType == OverRideType.InactiveAccountAuthorization)
                {
                    if (objGroupPermissionInfo.DAPOVERRIDE)
                    {
                        ret = 1;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "OpenAuthorizationPopUp('#divAuthorize');", true);
                    }
                }

                TxtAuthorisationPwd.Focus();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return ret;
        }

        /// <summary>
        /// Selectedreasonids this instance.
        /// </summary>
        /// <returns></returns>
        private string SelectedReasonId()
        {
            try
            {
                switch ((OverRideType)overridetype.OverrideTypeId)
                {
                    case OverRideType.AdjustBucketBalance:
                        return ddlAdjustBalance.SelectedValue;

                    case OverRideType.AdjustLoyaltyCredit:
                        return ddlAdjustChoiceCredit.SelectedValue;

                    case OverRideType.Adjustplayertier:
                        return ddlTierReason.SelectedValue;

                    case OverRideType.Linkplayer:
                        return ddlLinkReason.SelectedValue;

                    case OverRideType.Unlinkplayer:
                        return ddlUnLinkReason.SelectedValue;

                    case OverRideType.AdjustAwarded:
                        return ddlAdjustEntriesReason.SelectedValue;

                    case OverRideType.PendingEarnings:
                        return ddlPendingEarningReason.SelectedValue;

                    case OverRideType.DeleteDAP:
                        return ddlDeleteDAPReason.SelectedValue;

                    case OverRideType.DeleteProperty86:
                        return ddlDeleteProperty86.SelectedValue;

                    case OverRideType.AddProperty86:
                        return ddlPropertyDAPReason.SelectedValue;

                    case OverRideType.InactiveAccountAuthorization:
                        return ddlEditDapAccount.SelectedValue;

                    case OverRideType.AddExclusion:
                        return ddlExclusionReason.SelectedValue;
                    case OverRideType.AddConfigExclusion:
                        return ddlAddExclusion.SelectedValue;
                    case OverRideType.RemoveConfigExclusion:
                        return ddlRemoveExclusion.SelectedValue;
                    case OverRideType.DeleteExclusion:
                        return ddlDeleteExclusionReason.SelectedValue;

                    case OverRideType.IssueComp:
                        return ddlIssueComp.SelectedValue;

                    case OverRideType.BucketActivation:
                        return ddlBucketReason.SelectedValue;
                    case OverRideType.AdjustCorporateRewardBalance:
                        return ddlAdjustGroupRewardBalanceReason.SelectedValue;
                    case OverRideType.PinUpdate:
                        return ddlPinReason.SelectedValue;

                    default:
                        return GlobalConstants.ZERO;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return GlobalConstants.ZERO;
        }


        /// <summary>
        /// Issues the comp.
        /// </summary>
        /// <param name="isComp">if set to <c>true</c> [is comp].</param>
        /// <param name="authorizer">The authorizer.</param>
        /// <param name="compValue">The comp value.</param>
        /// <param name="compAvailable">The comp available.</param>
        private void IssueComp(bool isComp, string authorizer, decimal compValue, decimal compAvailable, bool isChargeless)
        {
            try
            {
                OutletDAL outletDal = new OutletDAL();
                PlayerFunction func = Session[PLAYER_FUNCTION] as PlayerFunction;
                string adGroups = Session[AD_GROUP].ToString();
                long playerId = Convert.ToInt64(Session[Player_Id]);

                _timeZoneWrapper = new TimeZoneWrapper();
                long.TryParse(func.CompIssueInfo.PropertyId, out long propertyId);
                var gamingDate = _timeZoneWrapper.GetPropertyGamingDate(propertyId, DateTimeOffset.Now);
                var adgroupCompLimitDetails = (new OutletDAL()).GetPlayerCompLimits(playerId, func.CompIssueInfo.SupervisorAdGroupIds, func.CompIssueInfo.BucketViewId, gamingDate, func.CompIssueInfo.SupervisorUserId);

                decimal userRemainingLimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.Where(item => item.CompDollarUserLimitOverride == true).OrderByDescending(item => item.CompDollarUserLimit).FirstOrDefault()?.CompDollarUserLimit ?? 0 : 0;
                decimal guestRemainingimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.Where(item => item.CompDollarGuestLimitOverride == true).OrderByDescending(item => item.CompDollarGuestLimit).FirstOrDefault()?.CompDollarGuestLimit ?? 0 : 0;
                decimal transactionLimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.Where(item => item.CompDollarLimitOverride == true).OrderByDescending(item => item.CompDollarLimit).FirstOrDefault()?.CompDollarLimit ?? 0 : 0;
                decimal negativeLimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.Where(item => item.CompDollarNegativeLimitOverride == true).OrderByDescending(item => item.CompDollarNegativeLimit).FirstOrDefault()?.CompDollarNegativeLimit ?? 0 : 0;

                if (compValue <= transactionLimit && transactionLimit == 0 && func.PerTransactionLimitExhausted)
                {
                    lblError.Text = TRANSACTION_LIMIT_OVERRIDE;
                }
                else if (compValue <= userRemainingLimit && userRemainingLimit == 0 && func.PerUserLimitExhausted)
                {
                    lblError.Text = USER_LIMIT_OVERRIDE;
                }
                else if (compValue <= guestRemainingimit && guestRemainingimit == 0 && func.PerGuestLimitExhausted)
                {
                    lblError.Text = GUEST_LIMIT_OVERRIDE;
                }
                else if (compAvailable - compValue >= (negativeLimit * -1) && negativeLimit == 0 && func.NegativeLimitExhausted && !isChargeless)
                {
                    lblError.Text = NEGATIVE_LIMIT_OVERRIDE;
                }
                else if (compValue > transactionLimit)
                {
                    lblError.Text = TRANSACTION_LIMIT_REACHED;
                }
                else if (compValue > userRemainingLimit)
                {
                    lblError.Text = USER_LIMIT_REACHED;
                }
                else if (compValue > guestRemainingimit)
                {
                    lblError.Text = GUEST_LIMIT_REACHED;
                }
                else if ((compAvailable - compValue < (negativeLimit * -1)) && !isChargeless)
                {
                    lblError.Text = NEGATIVE_LIMIT_REACHED;
                }
                else if (isChargeless && !isChargelessCompPermission)
                {
                    lblError.Text = CHARGELESSCOMP_PERMISSION;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Dash", "Cancel();", true);
                    string popupHeaderTitle = "Issue Comp";
                    string pageName = "IssueComp";
                    string popupHeight = "480px";

                    StringBuilder jsScriptBuilder = new StringBuilder();
                    jsScriptBuilder.Append($"hideSecAuthorizeModalPopup(); showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}');");
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "IssueComp", jsScriptBuilder.ToString(), true);

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Views the configurable exclusion.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        private void ViewConfigurableExclusion(long playerID)
        {
            string configurableExclusion = "LaunchBootstrapModal('MasterPopUp','ViewConfigurableExclusion_Popup.aspx?Child=14','" + "Configurable Exclusion -" + Session["str_UniversalPlayerID"].ToString() + "','" + playerID.ToString() + "','540')";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, configurableExclusion, true);
        }
        #endregion

    }
}
