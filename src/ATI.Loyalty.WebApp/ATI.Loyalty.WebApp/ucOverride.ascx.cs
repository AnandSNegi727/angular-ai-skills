using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.String;

namespace ATI.Loyalty.WebApp
{
    public class OverrideEventArgs : EventArgs
    {
        public long? passEntered { get; set; }
        public long? reasonID { get; set; }
        public string comment { get; set; }
        public string UserName { get; set; }
    }

    public partial class ucOverride : System.Web.UI.UserControl
    {
        #region Events And Delegates
        public delegate void OverrideEventHandler(object sender, OverrideEventArgs e);
        public event OverrideEventHandler OnOK;
        public event EventHandler OnCancel;
        #endregion

        #region Private Constants
        private const string OVERRIDE_TYPE_ID = "_overridetypeid";
        private const string OVERRIDE_TYPE = "_overridetype";
        private const string DESCRIPTION = "Description";
        private const string REASON_ID = "ID";
        private const string SELECT_REASON = "Select Reason";
        private const string ZERO = "0";
        private const string OVERRIDE_REASON = "OverrideReason";
        private const string INVALID_USERNAME_ERROR = "Enter Your Username/Password";
        private const string INVALID_PASSWORD_ERROR = "Enter Your Password";
        private const string UNAUTHORIZED_ACCESS_ERROR = "Unauthorized Access.";
        private const string INVALIOD_COMMENT_ERROR = "Enter Your Comment";
        private const string INVALID_REASON_ERROR = "Select Your Reason";
        private const string INVALID_PIN_ERROR = "Enter Your Player PIN";
        #endregion

        #region Variables
        private UC_X_OverrideType _overridetype;
        private long _overridesessionid;
        private long _overridetypeid;
        private bool _showUI;
        private string linkOrUnlink = string.Empty;
        #endregion

        #region Properties
        /// <summary>
        /// Sets the override type identifier.
        /// </summary>
        /// <value>
        /// The override type identifier.
        /// </value>
        public long OverrideTypeID { set { _overridetypeid = value; DisplayOverride(); } }

        /// <summary>
        /// Gets a value indicating whether [show UI].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show UI]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowUI { get { return _showUI; } }
        #endregion

        #region Methods
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (ViewState[OVERRIDE_TYPE] != null) _overridetype = (UC_X_OverrideType)ViewState[OVERRIDE_TYPE];
            if (ViewState[OVERRIDE_TYPE_ID] != null) _overridetypeid = (long)ViewState[OVERRIDE_TYPE_ID];
        }

        /// <summary>
        /// Displays the override.
        /// </summary>
        private void DisplayOverride()
        {
            if (_overridetypeid != 0)
            {
                try
                {
                    _showUI = true;
                    OverrideDAL overridedal = new OverrideDAL();
                    PlayerManager objPlayerManager = new PlayerManager();
                    _overridetype = overridedal.GetUC_X_OverrideTypeList(_overridetypeid)[0];

                    ViewState[OVERRIDE_TYPE_ID] = _overridetypeid;
                    ViewState[OVERRIDE_TYPE] = _overridetype;

                    pnlReason.Visible = _overridetype.ShowReason;
                    pnlPass.Visible = _overridetype.ShowPassword;
                    pnlComment.Visible = _overridetype.ShowComment;
                    pnlPlayerPIN.Visible = _overridetype.ShowPlayerPIN;
                    reqReason.Visible = _overridetype.RequireReason;
                    reqPass.Visible = _overridetype.RequirePassword;
                    reqComment.Visible = _overridetype.RequireComment;
                    reqPlayerPIN.Visible = _overridetype.RequirePlayerPIN;

                    pnlLoginName.Visible = _overridetype.IsVisibleSecondaryUserAuthorization && _overridetype.IsActiveSecondaryUserAuthorization;
                    reqUsername.Visible = _overridetype.ShowPassword && _overridetype.IsVisibleSecondaryUserAuthorization && _overridetype.IsActiveSecondaryUserAuthorization;

                    TxtAuthComment.Text = Empty;
                    TxtAuthorisationPwd.Text = Empty;

                    if (!_overridetype.ShowComment && !_overridetype.ShowPassword && !_overridetype.ShowReason && !_overridetype.ShowPlayerPIN)
                    {
                        _showUI = false;
                        OnOK(this, new OverrideEventArgs() { passEntered = null, reasonID = null, comment = "" });
                    }

                    switch ((OverRideType)_overridetypeid)
                    {
                        case OverRideType.AdjustLoyaltyCredit:
                        case OverRideType.AdjustBucketBalance:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.AdjustBucketBalance);
                            ddlReason.DataTextField = OVERRIDE_REASON;
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));                            
                            ddlReason.SelectedValue = ZERO;
                            break;
                        case OverRideType.Linkplayer:
                            linkOrUnlink = "Linked";
                            ddlReason.DataSource = objPlayerManager.GetLinkUnlinkReasonLookup(linkOrUnlink);
                            ddlReason.DataTextField = "LinkPlayerReason";
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                        case OverRideType.Unlinkplayer:
                            linkOrUnlink = "UnLinked";
                            ddlReason.DataSource = objPlayerManager.GetLinkUnlinkReasonLookup(linkOrUnlink);
                            ddlReason.DataTextField = "LinkPlayerReason";
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                        case OverRideType.Adjustplayertier:
                            ddlReason.DataSource = objPlayerManager.GetTierReasonLookup();
                            ddlReason.DataTextField = "TierReason";
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                        case OverRideType.AdjustAwarded:
                        case OverRideType.AdjustActivated:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.AdjustAwarded);
                            ddlReason.DataTextField = OVERRIDE_REASON;
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                        case OverRideType.ManageRedeemedPrizes:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.ManageRedeemedPrizes);
                            ddlReason.DataTextField = OVERRIDE_REASON;
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            _overridetype.ShowPlayerPIN = true;
                            _overridetype.RequirePlayerPIN = true;
                            pnlPlayerPIN.Visible = _overridetype.ShowPlayerPIN;
                            reqPlayerPIN.Visible = _overridetype.RequirePlayerPIN;
                            break;
                        case OverRideType.ManualTierExpiration:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.ManualTierExpiration);
                            ddlReason.DataTextField = OVERRIDE_REASON;
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                        case OverRideType.ApproveCampaign:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.ApproveCampaign);
                            ddlReason.DataTextField = OVERRIDE_REASON;
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                        case OverRideType.ActivateCampaign:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.ActivateCampaign);
                            ddlReason.DataTextField = OVERRIDE_REASON;
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                        case OverRideType.SuspendedCampaign:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.SuspendedCampaign);
                            ddlReason.DataTextField = OVERRIDE_REASON;
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                        case OverRideType.EventBlock:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.EventBlock);
                            ddlReason.DataTextField = OVERRIDE_REASON;
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                        case OverRideType.EBMUpdateStatus:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.EBMUpdateStatus);
                            ddlReason.DataTextField = OVERRIDE_REASON;
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                        case OverRideType.RemovePlayer:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.RemovePlayer);
                            ddlReason.DataTextField = OVERRIDE_REASON;
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;

                        case OverRideType.ModifyOffers:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.ModifyOffers);
                            ddlReason.DataTextField = OVERRIDE_REASON;
                            ddlReason.DataValueField = REASON_ID;
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                        case OverRideType.AddProperty86:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.AddProperty86);
                            ddlReason.DataTextField = "OverrideReason";
                            ddlReason.DataValueField = "ID";
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem("Select Reason", "0"));
                            break;
                        case OverRideType.VoidRating:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.VoidRating);
                            ddlReason.DataTextField = "OverrideReason";
                            ddlReason.DataValueField = "ID";
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem("Select Reason", "0"));
                            break;
                        case OverRideType.AddConfigExclusion:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.AddConfigExclusion);
                            ddlReason.DataTextField = "OverrideReason";
                            ddlReason.DataValueField = "ID";
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                        case OverRideType.RemoveConfigExclusion:
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.RemoveConfigExclusion);
                            ddlReason.DataTextField = "OverrideReason";
                            ddlReason.DataValueField = "ID";
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem(SELECT_REASON, ZERO));
                            break;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("Page_Load", "DashBoardPlayerInfo", ex.Message);
                }
            }
        }
        
        /// <summary>
        /// Handles the Click event of the btnPopupSubmit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopupSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                SessionInfo sessionInfo = (SessionInfo)Session["UserSessionData"];
                var IsError = false;
                if (_overridetype.ShowPassword && _overridetype.RequirePassword && (TxtAuthorisationPwd.Text == string.Empty || (_overridetype.IsVisibleSecondaryUserAuthorization && _overridetype.IsActiveSecondaryUserAuthorization && txtUserID.Text == string.Empty)))
                {
                    if (_overridetype.IsVisibleSecondaryUserAuthorization && _overridetype.IsActiveSecondaryUserAuthorization && txtUserID.Text == string.Empty)
                    {
                        lblError.Text = INVALID_USERNAME_ERROR;
                    }
                    else
                    {
                        lblError.Text = INVALID_PASSWORD_ERROR;
                    }
                }
                else if (_overridetype.ShowComment && _overridetype.RequireComment && TxtAuthComment.Text == string.Empty)
                {
                    lblError.Text = INVALIOD_COMMENT_ERROR;
                }
                else if (_overridetype.ShowReason && _overridetype.RequireReason && ddlReason.SelectedValue == ZERO)
                {
                    lblError.Text = INVALID_REASON_ERROR;
                }
                else if (_overridetype.ShowPlayerPIN && _overridetype.RequirePlayerPIN && txtPlayerPIN.Text == string.Empty)
                {
                    lblError.Text = INVALID_PIN_ERROR;
                }
                else if (_overridetype.IsActiveSecondaryUserAuthorization && _overridetype.IsVisibleSecondaryUserAuthorization && sessionInfo.LoginName == txtUserID.Text)
                {
                    lblError.Text = UNAUTHORIZED_ACCESS_ERROR;
                }
                else
                {
                    if ((_overridetype.ShowPassword && _overridetype.RequirePassword && !string.IsNullOrEmpty(TxtAuthorisationPwd.Text)) || (_overridetype.ShowPassword && TxtAuthorisationPwd.Text != string.Empty))
                    {
                        GetUsers(pnlPlayerPIN.Visible);
                    }
                    else if (!pnlPlayerPIN.Visible)
                    {
                        DoOverrideAction();
                    }
                    if (_overridetype.ShowPlayerPIN && _overridetype.RequirePlayerPIN && !string.IsNullOrEmpty(txtPlayerPIN.Text))
                    {
                        IsError = GetPin();
                        if (IsError == false && string.IsNullOrEmpty(lblError.Text))
                        {
                            _showUI = false;
                            DoOverrideAction();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnPopupCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {
            OnCancel(this, null);
        }

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <param name="isPlayerPIN">if set to <c>true</c> [is player pin].</param>
        private void GetUsers(bool isPlayerPIN)
        {
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            lblError.Text = "";
            string AdGroupSites = string.Empty;
            string AdSessionId = string.Empty;
            string LoginName = string.Empty;

            //Getting Session values
            SessionInfo objSessionInfoNew = new SessionInfo();
            try
            {
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                UserSessionInfo objUserSessionInfo = new UserSessionInfo();
                objUserSessionInfo.Userid = string.IsNullOrEmpty(txtUserID.Text) ? objSessionInfoNew.LoginName : txtUserID.Text;
                objUserSessionInfo.UpdatedDate = DateTime.Now;
                objUserSessionInfo.UpdatedBy = objSessionInfoNew.LoginName;
                objUserSessionInfo.LoginDateTime = DateTime.Now;
                objUserSessionInfo.LastActivitydatetime = DateTime.Now;
                objUserSessionInfo.IPAddress = lstrDeviceIP;
                objUserSessionInfo.UserGroups = objSessionInfoNew.ADGroups;
                objUserSessionInfo.ADGroupName = objSessionInfoNew.ADGroupName;

                if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "1")
                {
                    Response.Redirect("Home.aspx");
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "2")
                {
                    ViewState["PasswordValidity1"] = ZERO;
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "3")
                {
                    ViewState["PasswordValidity1"] = ZERO;
                }
                else
                {
                    GetActiveDirectoryUsers(objUserSessionInfo, isPlayerPIN);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Gets the active directory users.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        /// <param name="isPlayerPIN">if set to <c>true</c> [is player pin].</param>
        private void GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo, bool isPlayerPIN)
        {
            string adsgroup = null;
            string AdGroupSites = string.Empty;
            string LoginName = string.Empty;
            bool _loginSuccess = false;
            string AdSessionId = string.Empty;
            string domainName = string.Empty;
            UserSessionManager objUserSessionManager = new UserSessionManager();
            try
            {
                LoginManager objLoginManager = new LoginManager();

                #region GET ActiveDirectoryGroups
                domainName = objUserSessionInfo.ADGroupName;
                ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(domainName);
                List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = new List<ActiveDirectoryGroupInfo>();
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, objUserSessionInfo.Userid, TxtAuthorisationPwd.Text.Trim()); //GETTING ACTIVE DIRECTORY GROUP INFO
                #endregion

                if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                {
                    for (int i = 0; i < lstActiveDirGrpInfo.Count; i++)
                    {
                        adsgroup += lstActiveDirGrpInfo[i].GroupName;
                        adsgroup += ",";
                    }

                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    AdGroupSites = objAccessControlManager.getSitesforAdGroupAsCSV(string.Empty, adsgroup);
                    ViewState["ADGroupList"] = adsgroup;

                    ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                    LoginName = objUserSessionInfo.Userid;

                    ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;
                    #region Check Password Expiration
                    try
                    {
                        if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                        {
                            ViewState["PasswordValidity1"] = "3";
                            Session["PasswordChgMsg"] = "You are required to change your password at first logon";
                            string Message = "You are required to change your password at first log on"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
                        }
                        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge) || (lstActiveDirGrpInfo[0].PWDExpInDays) > objConfigInfo.PwdExpNotifyPeriod)
                        {
                            _loginSuccess = true;

                        }
                        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0) && (lstActiveDirGrpInfo[0].PWDExpInDays) <= objConfigInfo.PwdExpNotifyPeriod)
                        {

                            ViewState["PasswordValidity1"] = "1";

                            objUserSessionInfo.UserGroups = adsgroup;
                            _overridesessionid = objUserSessionManager.LogUserSession(objUserSessionInfo);
                            LoginName = objUserSessionInfo.Userid;
                            ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                            AdSessionId = Convert.ToString(_overridesessionid);
                        }
                        else
                        {
                            ViewState["PasswordValidity1"] = "2";

                            string Message = "Your password has expired. Do you wish to change?"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);

                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "Login", ex.Message);
                    }
                    #endregion

                }
                else
                {
                    lblError.Text = "Invalid Password";
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Override", "Invalid Password");
                }

            }
            catch (Exception ex)
            {
                lblError.Text = "Invalid Password";
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Override Invalid Password", ex.Message);

            }
            if (_loginSuccess)
            {
                SessionInfo objSessInfoNew = new SessionInfo();
                objSessInfoNew = (SessionInfo)Session["UserSessionData"];
                string entityName = string.Empty;

                SessionInfo objSessionInfoNew = new SessionInfo();
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                long _lnPropId = Convert.ToInt64(Session["DefaultProp"]);
                if (isPlayerPIN == false)
                    DoOverrideAction();
            }
            else
            {
                lblError.Text = "Invalid Password";
                ViewState["password1"] = string.Empty;
            }
        }

        /// <summary>
        /// Does the override action.
        /// </summary>
        private void DoOverrideAction()
        {
            try
            {
                OverrideEventArgs e = new OverrideEventArgs();
                if (_overridetype.ShowPassword) e.passEntered = 1;
                e.comment = TxtAuthComment.Text;
                e.UserName = txtUserID.Text;
                Session["AuthComments"] = TxtAuthComment.Text;
                if (ddlReason.SelectedValue != ZERO) e.reasonID = Convert.ToInt64(ddlReason.SelectedValue);
                Session["AuthReason"] = ddlReason.SelectedValue;
                OnOK(this, e);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp('divAuthentication');", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DoOverrideAction", this.GetType().Name, ex.Message);
            }

        }

        /// <summary>
        /// Gets the pin.
        /// </summary>
        /// <returns></returns>
        private bool GetPin()
        {
            var isError = false;
            try
            {
                ATI.Loyalty.PlayerPin.PlayerPin objPin = new ATI.Loyalty.PlayerPin.PlayerPin
                {
                    ConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString(),
                    PlayerID = Convert.ToInt64(Session["playerIDsi"]),
                    EncryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey
                };
                objPin.GetPin();
                string universalPlayerID = string.Empty;
                universalPlayerID = PlayerDAL.GetUniversalPlayerID(objPin.PlayerID);
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                long propertyID = 21;
                if (Session["DefaultProp"] != null)
                    propertyID = Convert.ToInt64(Session["DefaultProp"]);
                if (objPin.LastLockedDateTime != null)
                {
                    isError = true;
                    lblError.Text = "Locked PIN";
                    ViewState["playerpin"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Override", "Locked Player PIN");
                }
                else if (txtPlayerPIN.Text.Trim() == objPin.Pin)
                {
                    if (objPin.BadPinCount > 0)
                    {
                        PlayerPinDAL.UpdateBadPinCount(objPin.PinID, universalPlayerID, objSessionInfo.LoginName, 0, propertyID, GlobalConstants.OasisLoyaltyApp, objSessionInfo.LoginName);
                    }
                }
                else if (txtPlayerPIN.Text.Trim() != objPin.Pin)
                {
                    isError = true;
                    lblError.Text = "Invalid PIN";
                    ViewState["playerpin"] = string.Empty;
                    #region Bad Pin Update
                    //update Bad Pin Count
                    ConfigInfo badPin = ConfigDetailsDAL.Get("BadPinValidateLimit");
                    objPin.BadPinCount++;
                    PlayerPinDAL.UpdateBadPinCount(objPin.PinID, universalPlayerID, objSessionInfo.LoginName, objPin.BadPinCount, propertyID, GlobalConstants.OasisLoyaltyApp, objSessionInfo.LoginName);
                    if (objPin.BadPinCount >= badPin.BadPinLimitValidate)
                    {
                        List<TypeInfo> lstTransType = PlayerPinDAL.GetType("UNIVERSEPINUPDATE");
                        List<TypeInfo> lstUniverseProp = PlayerPinDAL.GetUniversePropCode(true);
                        DataSet dsTransaction = null;
                        ConfigInfo objInfo = null;
                        int PlayerMode = 0;
                        objInfo = ConfigDetailsDAL.Get("LAWS_ENGINE_TOTAL_PLAYERMOD");
                        if (objInfo != null)
                        {
                            PlayerMode = (int)objPin.PlayerID % objInfo.PATRONLOGIX_ENGINE_PLAYERMOD;
                        }

                        if (lstTransType.Count > 0 && lstUniverseProp.Count > 0)
                        {
                            PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                            DataSet ds = _propertyDetailManager.GetPropertyByPropID(lstUniverseProp[0].ln_Value);
                            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                            {
                                dsTransaction = PlayerPinDAL.TransactionInsert(DateTime.Now.Ticks, lstUniverseProp[0].ln_Value, objPin.PlayerID, PlayerMode, "1.0.0", "UNIVERSEPINUPDATE", "Universe", universalPlayerID, Convert.ToString(ds.Tables[0].Rows[0]["CorpProp"]), lstTransType[0].Value);
                            }
                        }
                    }
                    #endregion
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Override", "Invalid Player PIN");

                }

            }
            catch (Exception ex)
            {
                lblError.Text = "Invalid PIN";
                ViewState["playerpin"] = string.Empty;
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Override", "Invalid Player PIN " + ex.Message);
            }
            return isError;
        }
        #endregion
    }
}