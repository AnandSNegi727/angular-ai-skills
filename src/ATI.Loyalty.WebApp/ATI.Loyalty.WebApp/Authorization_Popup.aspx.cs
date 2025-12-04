using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using static ATI.Loyalty.WebApp.Resources.Resource;
using static System.String;

namespace ATI.Loyalty.WebApp
{
    public partial class Authorization_Popup : System.Web.UI.Page
    {
        #region // Private constants

        private const string TIER_REASON = "TierReason";
        private const string LINKPLAYER_REASON = "LinkPlayerReason";
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string REASON_ID = "ID";
        private const string SELECT_REASON = "Select Reason";
        private const string ZERO = "0";
        private const string OVERRIDE_REASON = "OverrideReason";
        private const string PLAYER_FUNCTION = "PlayerFunction";
        private const string STEP_1 = "Step1";
        private const string STEP_2 = "Step2";
        private const string TIMER = "Timer";
        private const string PLAYER_ID = "PlayerId";
        private const string STR_UNIVERSAL_PLAYER_ID = "str_UniversalPlayerID";
        private const string DEFAULT_PROPERTY = "DefaultProp";
        private const string ONE = "1";
        private const string AUTH_ADJUST = "AuthAdjust";
        private const string PASSWORD_VALIDILITY_1 = "PasswordValidity1";
        private const string DO_OVERRIDE_ACTION = "DoOverrideAction";

        private const string DECEASEDPLAYER_LAUNCHWINDOW = "launchWindow('#dialog1','BadProfile_PopUp.aspx?Child=2','DECEASED/INACTIVE PLAYER',";
        #endregion

        private string _action = string.Empty;

        private long SessionId = 0;

        private long playerID = 0;

        private string str_UniversalPlayerID = string.Empty;
        
        private string linkOrUnlink = string.Empty;

        /// <summary>
        /// The overridetype
        /// </summary>
        private UC_X_OverrideType overridetype = null;

        private string OverRideTypeId
        {
            get
            {
                return Request.QueryString["oTypeId"].ToString();
            }
        }

        /// <summary>
        /// The object player manager
        /// </summary>
        private PlayerManager objPlayerManager = new PlayerManager();

        private AccessControlManager _accessControlManager = new AccessControlManager();

        private readonly AccessControlDAL _objACD = new AccessControlDAL();

        #region // Page Events 

        protected void Page_Load(object sender, EventArgs e)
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
                        //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Delete DAP Account", "PumaMessage('" + Msg + "', 'Delete DAP Account');", true); 

                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Delete DAP Account", "PumaMessage('" + Msg + "', 'Delete DAP Account');", true);

                        // showModelPopup('{popupHeaderTitle}', '','warn','{message}')\
                        return;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(PAGE_LOAD, "PlayerDashBoard.aspx.cs", ex.Message);
                }
            }

            if (!Page.IsPostBack)
            {
                BindddlTierReason();
                BindddlLinkReason();
                BindddlUnLinkReason();

                var overridereasonsDataSet = objPlayerManager.GetOverrideReasons(null);
                var overridereasonsList = overridereasonsDataSet.Tables[0].AsEnumerable()
                    .Select(datarow => new OverrideReason
                    {
                        Reason = datarow.Field<string>(OVERRIDE_REASON),
                        TypeId = datarow.Field<long>("OverrideTypeId")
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

                DisplayOverride();
            }
        }

        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// btnPopupSubmit Click
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopupSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                OverrideDAL overridedal = new OverrideDAL();
                overridetype = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(OverRideTypeId))[0];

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
                    if (overridetype.IsVisibleSecondaryUserAuthorization
                        && overridetype.IsActiveSecondaryUserAuthorization
                        && string.IsNullOrEmpty(txtUserID.Text))
                    {
                        lblError.Text = "Enter Your Username/Password";
                    }
                    else
                    {
                        lblError.Text = "Enter Your Password";
                    }
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopProgressBar", "StopProgressBar();", true);
                }
                else if (overridetype.ShowReason && overridetype.RequireReason && SelectedReasonid() == ZERO)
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
            {
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("~", "Authorization_Popup.aspx", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopProgressBar", "StopProgressBar();", true);
            }
        }

        #endregion

        #region // Private Methods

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
                ddlTierReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(TIER_REASON, "DashBoard", ex.Message);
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
                ddlLinkReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(LINKPLAYER_REASON, "DashBoard", ex.Message);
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
                ddlUnLinkReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(LINKPLAYER_REASON, "DashBoard", ex.Message);
            }
        }

        private void BindOverRideReasons(DropDownList dropDownList, OverRideType overRideType, List<OverrideReason> overrideReasons)
        {
            try
            {
                var reasons = overrideReasons.Where(x => x.TypeId == (long)overRideType);
                dropDownList.DataSource = reasons;
                dropDownList.DataTextField = "Reason";
                dropDownList.DataValueField = "TypeId";
                dropDownList.DataBind();
                dropDownList.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(OVERRIDE_REASON, "DashBoard", ex.Message);
            }
        }

        private void DisplayOverride()
        {
            if (OverRideTypeId != ZERO)
            {
                try
                {
                    OverrideDAL overridedal = new OverrideDAL();
                    overridetype = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(OverRideTypeId))[0];
                    dvReason.Style.Add("display", overridetype.ShowReason ? "block" : "none");
                    dvComment.Style.Add("display", overridetype.ShowComment ? "block" : "none");
                    dvPass.Style.Add("display", overridetype.ShowPassword ? "block" : "none");
                    dvLoginName.Style.Add("display", overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization ? "block" : "none");
                    reqReason.Style.Add("display", overridetype.RequireReason ? "block" : "none");
                    reqPass.Style.Add("display", overridetype.RequirePassword ? "block" : "none");
                    reqComment.Style.Add("display", overridetype.RequireComment ? "block" : "none");
                    ddlAdjustChoiceCredit.Style.Add("display", "none");
                    ddlAdjustBalance.Style.Add("display", "none");
                    ddlLinkReason.Style.Add("display", "none");
                    ddlUnLinkReason.Style.Add("display", "none");
                    ddlTierReason.Style.Add("display", "none");
                    ddlExclusionReason.Style.Add("display", "none");
                    ddlAdjustEntriesReason.Style.Add("display", "none");
                    ddlAdjustGift.Style.Add("display", "none");
                    ddlPendingEarningReason.Style.Add("display", "none");
                    ddlDeleteDAPReason.Style.Add("display", "none");
                    ddlDeleteProperty86.Style.Add("display", "none");
                    ddlPropertyDAPReason.Style.Add("display", "none");
                    ddlEditDapAccount.Style.Add("display", "none");
                    ddlDeleteExclusionReason.Style.Add("display", "none");
                    ddlIssueComp.Style.Add("display", "none");
                    ddlBucketReason.Style.Add("display", "none");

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

                            dvReason.Style.Add("display", "block");
                            reqReason.Style.Add("display", "block");

                            dvComment.Style.Add("display", "block");
                            reqComment.Style.Add("display", "block");

                            dvPass.Style.Add("display", "block");
                            reqPass.Style.Add("display", "block");

                            dvLoginName.Style.Add("display", overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization ? "block" : "none");
                            reqUsername.Style.Add("display", "block");
                        }
                    }

                    switch ((OverRideType)Convert.ToInt64(OverRideTypeId))
                    {
                        case OverRideType.AdjustLoyaltyCredit:
                            ddlAdjustChoiceCredit.Style.Add("display", "block");
                            break;

                        case OverRideType.AdjustBucketBalance:
                            //todo ddlAdjustGift.Style.Add(DISPLAY, BLOCK);
                            ddlAdjustBalance.Style.Add("display", "block");
                            break;

                        case OverRideType.Linkplayer:
                            ddlLinkReason.Style.Add("display", "block");
                            ddlLinkReason.AddCssClass("searchable");
                            break;
                        case OverRideType.Unlinkplayer:
                            ddlUnLinkReason.Style.Add("display", "block");
                            ddlUnLinkReason.AddCssClass("searchable");
                            break;

                        case OverRideType.Adjustplayertier:
                            ddlTierReason.Style.Add("display", "block");
                            break;

                        case OverRideType.AdjustAwarded:
                            ddlAdjustEntriesReason.Style.Add("display", "block");
                            break;

                        case OverRideType.PendingEarnings:
                            ddlPendingEarningReason.Style.Add("display", "block");
                            break;

                        case OverRideType.DeleteDAP:
                            ddlDeleteDAPReason.Style.Add("display", "block");
                            break;

                        case OverRideType.DeleteProperty86:
                            ddlDeleteProperty86.Style.Add("display", "block");
                            break;

                        case OverRideType.AddProperty86:
                            ddlPropertyDAPReason.Style.Add("display", "block");
                            break;

                        case OverRideType.InactiveAccountAuthorization:
                            ddlEditDapAccount.Style.Add("display", "block");
                            break;

                        case OverRideType.AddExclusion:
                            ddlExclusionReason.Style.Add("display", "block");
                            break;

                        case OverRideType.DeleteExclusion:
                            ddlDeleteExclusionReason.Style.Add("display", "block");
                            break;

                        case OverRideType.IssueComp:
                            ddlIssueComp.Style.Add("display", "block");
                            break;
                        
                        case OverRideType.BucketActivation:
                            ddlBucketReason.Style.Add("display", "block");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(PAGE_LOAD, "Authorization_Popup", ex.ToString());
                }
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
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow2('#divAuthorize');", true);
                    }
                }
                else if (func.PlayerFunctionType == OverRideType.DeleteDAP)
                {
                    if (objGroupPermissionInfo.DELETEDAPACCOUNT)
                    {
                        ret = 1;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow2('#divAuthorize');", true);
                    }
                }
                else if (func.PlayerFunctionType == OverRideType.AdjustBucketBalance ||
                    func.PlayerFunctionType == OverRideType.AdjustLoyaltyCredit)
                {
                    ret = 1;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow2('#divAuthorize');", true);
                }
                else if (func.PlayerFunctionType == OverRideType.InactiveAccountAuthorization)
                {
                    if (objGroupPermissionInfo.DAPOVERRIDE)
                    {
                        ret = 1;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow2('#divAuthorize');", true);
                    }
                }

                TxtAuthorisationPwd.Focus();
            }
            catch (Exception)
            {
                //TODO: Implement exception handling.
            }
            return ret;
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
                    ViewState[PASSWORD_VALIDILITY_1] = ZERO;
                }
                else if (ViewState[PASSWORD_VALIDILITY_1] != null && ViewState[PASSWORD_VALIDILITY_1].ToString() == "3")
                {
                    ViewState[PASSWORD_VALIDILITY_1] = ZERO;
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
                ErrorLoggerDAL.ErrorLog("GetUsers", "PlayerDashBoard.aspx.cs", ex.Message);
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
                        catch
                        {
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
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "Login", ex.Message);
                    }

                    #endregion Check Password Expiration
                }
                else
                {
                    lblError.Text = "Invalid Password";
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "DashBoard", "Invalid Password");
                }
            }
            catch (Exception)
            {
                lblError.Text = "Invalid Password";
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "DashBoard", "Invalid Password");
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
                    if ((objGroupPermissionInfo.INACTIVEACCOUNTAUTH || (OverRideType)overridetype.OverrideTypeId == OverRideType.IssueComp) && objUserSessionInfo.Userid != objSessionInfoNew.LoginName)
                    {
                        // below are used for secondary authrozation
                        // Getting secondary user details
                        UserLoginDataStore details = (new LoginManager()).GetLoginDetails(domainName, objUserSessionInfo.Userid);

                        // Getting secondary user ADGroupsId
                        func.CompIssueInfo.SupervisorAdGroupId = GetADGroupsId();
                        func.CompIssueInfo.SupervisorComments = TxtAuthComment.Text.Trim();
                        func.CompIssueInfo.SupervisorUserId = details.UserId;
                        func.CompIssueInfo.UserId = details.UserId;
                        Session["PlayerFunction"] = func;

                        //Overriding the Secondary Auth functionality for Issue Comp.
                        //Used the Secondary Auth Flow by hardcoding it for Issue Comp.
                        if ((OverRideType)overridetype.OverrideTypeId == OverRideType.IssueComp
                            && lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                        {
                            Session["AdGroup"] = string.Join(COMMA, lstActiveDirGrpInfo.Select(x => x.GroupName));
                        }
                        DoOverrideAction();
                    }
                    else
                    {
                        _objACD.insertPlayerAccessLog(DateTime.Now, str_UniversalPlayerID, string.IsNullOrEmpty(txtUserID.Text.Trim()) ? objSessInfoNew.LoginName : txtUserID.Text, !string.IsNullOrEmpty(txtUserID.Text.Trim()) ? Convert.ToInt64(Session["SecondaryAuth_DefaultProp"]) : _lnPropId, "Inactive", true, "Failed : LoyaltyWebApp_" + _action);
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
                    _objACD.insertPlayerAccessLog(DateTime.Now, str_UniversalPlayerID, string.IsNullOrEmpty(txtUserID.Text.Trim()) ? objSessInfoNew.LoginName : txtUserID.Text, !string.IsNullOrEmpty(txtUserID.Text.Trim()) ? Convert.ToInt64(Session["SecondaryAuth_DefaultProp"]) : _lnPropId, "Inactive", true, "Failed : LoyaltyWebApp_" + _action);
                lblError.Text = "Invalid Password";
                ViewState["password1"] = string.Empty;
            }
        }

        /// <summary>
        /// Does the override action.
        /// </summary>
        private void DoOverrideAction()
        {
            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            PlayerFunction func = Session["PlayerFunction"] as PlayerFunction;
            func.Authorized = true;
            if (func.FunctionValue1 == "EditDapAccount" || func.FunctionValue1 == "DeleteDeceasedFlag")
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
                    Session[AUTH_REASON] = SelectedReasonid();
                else
                    Session[AUTH_REASON] = null;

                if (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization)
                    Session[SECONDARY_AUTH_CONFIG_CODE] = string.IsNullOrEmpty(txtUserID.Text) ? objSessionInfo.LoginName : txtUserID.Text;
                long lnPlayerId = Convert.ToInt64(Session[PLAYER_ID]);

                if ((OverRideType)overridetype.OverrideTypeId != OverRideType.IssueComp)
                {
                    // todo : need to review 
                    //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Dash", "Cancel();", true);
                }

                if (_action == "AdjustBucketValue" && (Session["AccessDap"] != null && (bool)Session["AccessDap"]))
                    _accessControlManager.insertPlayerAccessLog(DateTime.Now, Session["str_UniversalPlayerID"].ToString(), objSessionInfo.LoginName, Convert.ToInt64(Session["DefaultProp"]), "Inactive", false, "LoyaltyWebApp_" + _action);

                switch ((OverRideType)overridetype.OverrideTypeId)
                {
                    case OverRideType.Adjustplayertier:
                        Session[AUTH_ADJUST] = ONE;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow('#dialog1','AdjustPlayerTier_Popup.aspx?Child=10','ADJUST PLAYER TIER'," + lnPlayerId.ToString() + ");", true);
                        break;

                    case OverRideType.AdjustBucketBalance:
                        if (func.FunctionValue2 != ZERO)
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow('#dialog1','AdjustBucketValue_Popup.aspx?Child=15','ADJUST BUCKET VALUE'," + lnPlayerId.ToString() + ");", true);

                        break;

                    case OverRideType.DeleteDAP:
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow('#dialog1','DeleteDapAccount_Popup.aspx?Child=10','DELETE DAP ACCOUNT'," + lnPlayerId.ToString() + ");", true);
                        break;

                    case OverRideType.Unlinkplayer:
                        var script = "parent.hideAuthorizationPopup();parent.showModelPopup('Unlink Player', 'UnlinkPlayer_popup.aspx?Child=40','','','','300px');";
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, script, true);
                        break;

                    case OverRideType.Linkplayer:
                        var lnkScript = "parent.hideAuthorizationPopup();parent.showModelPopup('LINK Player', 'LinkPlayer_Popup.aspx?Child=13','','','','400px');";
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, lnkScript, true);
                        break;

                    case OverRideType.IssueComp:
                        //Check all the Limits for the Secondary User and if the User is allowed to Override then go to Issue Comp Page.
                        if (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization)
                        {
                            // todo 
                            bool isComp = false;
                            string authorizer = txtUserID.Text;
                            decimal compValue = Convert.ToDecimal(func.FunctionValue6);
                            decimal compAvailable = Convert.ToDecimal(func.FunctionValue7);
                            isComp = (func.FunctionValue1 == COMP_SECONDARY_AUTH || func.FunctionValue1 == COMP_AUTH) ? true : false;
                            // IssueComp(isComp, authorizer, compValue, compAvailable);
                        }
                        else
                        {
                            // todo 
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Dash", "Cancel();", true);
                            // ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow('#dialog1','IssueComp.aspx?Child=0','Issue Comp'," + playerID.ToString() + ");", true);
                        }
                        break;

                    case OverRideType.PendingEarnings:
                        // todo
                        /// ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, "launchWindow('#dialog1','DashBoardUpdatePendingEarnings_pupup.aspx?Child=14','Update Pending Earning Status'," + lnPlayerId.ToString() + ");", true);
                        break;

                    case OverRideType.DeleteProperty86:
                        // todo
                        // ShowDAPPopUP(lnPlayerId);
                        break;

                    case OverRideType.AddProperty86:
                        // todo
                        // ShowDAPPopUP(lnPlayerId);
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
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), TIMER, DECEASEDPLAYER_LAUNCHWINDOW + lnPlayerId.ToString() + ");", true);
                        }
                        else if (func.FunctionValue1 == "DeleteExclusion")
                        {
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "launchWindow1('#dialog3','ViewExclusions_Popup.aspx?Child=14','Exclusions Management'," + lnPlayerId.ToString() + ");", true);
                        }
                        break;

                    case OverRideType.AddExclusion:
                        // todo
                        // ShowDAPPopUP(lnPlayerId);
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

                    default:
                        ErrorLoggerDAL.ErrorLog(DO_OVERRIDE_ACTION, "DashBoard", "Unknown Override Type");
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(DO_OVERRIDE_ACTION, "DashBoard", ex.Message);
            }
        }

        private string SelectedReasonid()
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

                    case OverRideType.DeleteExclusion:
                        return ddlDeleteExclusionReason.SelectedValue;

                    case OverRideType.IssueComp:
                        return ddlIssueComp.SelectedValue;
                    
                    case OverRideType.BucketActivation:
                        return ddlBucketReason.SelectedValue;

                    default:
                        return ZERO;
                }
            }
            catch { }
            return ZERO;
        }

        private long GetADGroupsId()
        {
            long AdGroupId = 0;
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            AccessControlManager objaccesscontrolmanager = new AccessControlManager();
            DataSet dsADUserGroups = null;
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
            // getting secondary user AdGroupId
            var adGroups = (string)Session[AD_GROUP_LIST];
            if (adGroupList != null && adGroupList.Any())
            {
                var adGroup = adGroupList.Where(x => x.GroupName == adGroups.TrimEnd(',')).FirstOrDefault();
                if (adGroup != null)
                {
                    AdGroupId = Convert.ToInt64(adGroup.GroupId);
                }
            }
            return AdGroupId;
        }

        #endregion
    }
}