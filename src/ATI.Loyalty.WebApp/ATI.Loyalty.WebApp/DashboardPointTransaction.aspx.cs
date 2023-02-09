using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Resources;
using Infragistics.Web.UI.GridControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class DashboardPointTransaction : BasePage
    {
        /// <summary>
        /// The Loyaltycore cnnstring
        /// </summary>
        private const string LoyaltyCORE_CNNSTRING = "LoyaltyConnString";
        /// <summary>
        /// The user session data
        /// </summary>
        private const string USER_SESSION_DATA = "UserSessionData";
        /// <summary>
        /// The inactivemessage
        /// </summary>
        private const string INACTIVEMESSAGE = "Function not allowed due to account status.";

        /// <summary>
        /// The inactive command button
        /// </summary>
        private const string INACTIVE_COMMAND_BUTTON = "InactiveCommandButton";
        /// <summary>
        /// The command button
        /// </summary>
        private const string COMMAND_BUTTON = "CommandButton";

        #region Private Variables

        /// <summary>
        /// The player identifier
        /// </summary>
        int PlayerId = 0;
        /// <summary>
        /// The session identifier
        /// </summary>
        long SessionId = 0;
        /// <summary>
        /// The ds point details
        /// </summary>
        DataSet dsPointDetails = new DataSet();
        /// <summary>
        /// The current point
        /// </summary>
        static PointDetailsInfo currentPoint = null;
        /// <summary>
        /// The dal
        /// </summary>
        OverrideDAL dal = new OverrideDAL();
        /// <summary>
        /// The override type
        /// </summary>
        static UC_X_OverrideType overrideType = new UC_X_OverrideType();
        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo objGroupPermission;
        /// <summary>
        /// The dashboard point transaction manager
        /// </summary>
        DashboardPointTransactionManager _dashboardPointTransactionManager = null;
        /// <summary>
        /// The voidmessage
        /// </summary>
        private const string VOIDMESSAGE = "parent.PumaMessage('Function not allowed due to account status','Void Points');";
        /// <summary>
        /// The void
        /// </summary>
        private const string VOID = "Void Points";
        IExclusionManager _exclusionManager;
        long _propertyId = 0;
        #endregion

        #region Protected Methods
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsCallback)
                {
                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

                        if (!objGroupPermission.VOIDPOINTCOMP)
                        {
                            wdgPointDetails.Columns["Voidable"].Hidden = true;
                        }
                    }
                    if (Session["PlayerId"] != null)
                    {
                        PlayerId = Convert.ToInt32(Session["PlayerId"]);
                        BindPointDetails(PlayerId);
                        if (Session["Popup"] == null)
                        {
                            BindVoidReason();
                        }
                    }
                    if (Session["DefaultProp"] != null)
                    {
                        _propertyId = Convert.ToInt64(Session["DefaultProp"]);
                    }
                }

                if (Page.IsPostBack)
                {
                    btnViewDetails.Enabled = true;
                    btnViewDetails.AddCssClass(COMMAND_BUTTON);
                    btnViewDetails.RemoveCssClass(INACTIVE_COMMAND_BUTTON);
                }
                else
                {
                    btnViewDetails.Enabled = false;
                }

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "DashBoardComps", ex.Message);
            }

        }

        /// <summary>
        /// Shows the voidable.
        /// </summary>
        /// <param name="voidable">if set to <c>true</c> [voidable].</param>
        /// <param name="pointType">Type of the point.</param>
        /// <returns></returns>
        protected bool ShowVoidable(bool voidable, string pointType)
        {
            bool showVoidable = false;
            showVoidable = voidable && objGroupPermission.VOIDPOINTCOMP;
            return showVoidable;
        }

        /// <summary>
        /// Handles the Click event of the btnVoid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnVoid_Click(object sender, ImageClickEventArgs e)
        {
            PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, _propertyId, Restrictions.VoidBucketTransaction, objGroupPermission.DAPOVERRIDE);
            if (IsPlayerInactive())
            {
                ShowInactivePlayerModal(playerRestriction, true, false, VOID);
            }
            else if (playerRestriction.IsRestricted)
            {
                ShowInactivePlayerModal(playerRestriction, false, false, VOID);
            }
            else
            {
                GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
                if (item != null)
                {
                    Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
                    currentPoint = (PointDetailsInfo)gridRecord.DataItem;
                }

                lblPointValue.Text = currentPoint.Amount.ToString();
                lblOutlet.Text = currentPoint.Outlet;
                lblDate.Text = currentPoint.TransactionDate.ToShortDateString();

                Session["Popup"] = null;
                DisplayVoidPopup();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnVoidCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnVoidCancel_Click(object sender, EventArgs e)
        {
            wdwVoid.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        /// <summary>
        /// Handles the Click event of the btnVoidOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnVoidOK_Click(object sender, EventArgs e)
        {
            GetPointType();

            if (overrideType.ShowPassword || overrideType.ShowReason || overrideType.ShowComment)
            {
                DisplayAuthorization();
            }
            else
            {
                DoVoidPoint();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnValidateCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnValidateCancel_Click(Object sender, EventArgs e)
        {
            wdwVoid.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        /// <summary>
        /// Handles the Click event of the btnValidateOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnValidateOK_Click(Object sender, EventArgs e)
        {
            try
            {
                if (overrideType.RequirePassword && TxtAuthorisationPwd.Text == string.Empty)
                {
                    lblError.Text = "Enter Your Password";
                }
                else if (overrideType.RequireReason && ddlReason.SelectedIndex == -1)
                {
                    lblError.Text = "Select a Reason";
                }
                else if (overrideType.RequireComment && TxtAuthComment.Text == string.Empty)
                {
                    lblError.Text = "Enter Your Comment";
                }

                else
                {
                    if (overrideType.RequirePassword || (!overrideType.RequirePassword && TxtAuthorisationPwd.Text != string.Empty))
                    {
                        GetUsers();
                    }
                    else
                    {
                        DoVoidPoint();
                    }
                }
                btnValidateOK.Attributes.Remove("disabled");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnValidateOK_Click", "DashBoardComps.aspx.cs", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnPopupClose control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopupClose_Click(object sender, EventArgs e)
        {
            wdwVoid.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        /// <summary>
        /// Handles the Click event of the btnViewDetails control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnViewDetails_Click(object sender, EventArgs e)
        {
            //try
            //{
            ////    _dashboardPointTransactionManager = new DashboardPointTransactionManager();
            //    long pointDetailID, propertyId;
            //    string cType = hdnType.Value?.ToString();
            //    if (long.TryParse(hdnPointDetailId.Value?.ToString(), out pointDetailID) && long.TryParse(hdnPropertyID.Value?.ToString(), out propertyId))
            //    {
            //        PointTransactionDetail pointTransDeatail = new PointTransactionDetail();
            //        if (pointTransDeatail != null)
            //        {
            //            txtTransactionType.Text = pointTransDeatail.TransactionType;
            //            txtAmount.Text = pointTransDeatail.Amount.ToString();
            //            txtGamingDate.Text = pointTransDeatail.GamingDate?.ToString();
            //            txtBucketView.Text = pointTransDeatail.BucketView;
            //            txtComment.Text = pointTransDeatail.Comments;
            //            txtPointTrnstDate.Text = pointTransDeatail.TransactionDate?.ToString();
            //            txtOutlet.Text = pointTransDeatail.Outlet;
            //            txtPropertyName.Text = pointTransDeatail.PropertyName;
            //            txtReason.Text = pointTransDeatail.Reason;
            //        }
            //        else
            //        {
            //            this.ClearInputs();
            //        }
            //    }

            //    wdPointDetails.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            //}
            //catch (Exception ex)
            //{
            //    ErrorLoggerDAL.ErrorLog("btnViewDetails_Click", "DashboardPointTransaction.aspx.cs", ex.ToString());
            //}
        }

        /// <summary>
        /// Clears the inputs.
        /// </summary>
        public void ClearInputs()
        {
            txtTransactionType.Text = string.Empty;
            txtAmount.Text = string.Empty;
            txtGamingDate.Text = string.Empty;
            txtBucketView.Text = string.Empty;
            txtComment.Text = string.Empty;
            txtPointTrnstDate.Text = string.Empty;
            txtOutlet.Text = string.Empty;
            txtPropertyName.Text = string.Empty;
            txtReason.Text = string.Empty;
        }


        #endregion

        #region Private Methods

        /// <summary>
        /// Binds the point details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        private void BindPointDetails(int playerId)
        {
            try
            {
                String connString = ConfigurationManager.ConnectionStrings[LoyaltyCORE_CNNSTRING].ConnectionString;
                const long bucketTypeId = 2;
                _dashboardPointTransactionManager = new DashboardPointTransactionManager();
                dsPointDetails.Clear();

                var objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);

                List<PointDetailsInfo> lstObjPointtItem = _dashboardPointTransactionManager.GetPointDetailsbyPlayerId(PlayerId, strUserName);

                if (lstObjPointtItem != null)
                {
                    if (lstObjPointtItem.Count > 0)
                    {
                        foreach (var item in lstObjPointtItem)
                        {
                            item.Amount = NumberFormatterUtil.Format(item.Amount, bucketTypeId, connString);
                        }
                        lstObjPointtItem = lstObjPointtItem.OrderByDescending(x => x.TransactionDate).ToList();
                        wdgPointDetails.DataSource = lstObjPointtItem;
                        wdgPointDetails.DataBind();

                    }
                    else
                    {
                        MessageLabel.Visible = true;
                        MessageLabel.Text = Resource.BindDataGrid_No_Data_Found;
                    }
                }
                else
                {
                    MessageLabel.Visible = true;
                    MessageLabel.Text = Resource.BindDataGrid_No_Data_Found;
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Visible = true;
                MessageLabel.Text = Resource.BindDataGrid_No_Data_Found;
                ErrorLoggerDAL.ErrorLog(Resource.DashboardPointTransaction_BindPointDetails_BindCompDetails, Resource.DashboardPointTransaction_BindPointDetails_DashBoardComps, ex.Message);
            }
        }
        /// <summary>
        /// Displays the void popup.
        /// </summary>
        private void DisplayVoidPopup()
        {
            wdwVoid.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

            wdwVoid.Header.CaptionText = "Void";

            pnlVoidInfo.Visible = true;

            pnlPopupMessage.Visible = false;
            pnlPopupValidation.Visible = false;
        }
        /// <summary>
        /// Gets the type of the point.
        /// </summary>
        private void GetPointType()
        {
            long type = 0;
            type = (long)OverRideType.VoidBucketBalance;

            List<UC_X_OverrideType> overrideTypeList = dal.GetUC_X_OverrideTypeList(type);
            overrideType = overrideTypeList != null && overrideTypeList.Count > 0 ?
                                    overrideTypeList[0] :
                                    new UC_X_OverrideType()
                                    {
                                        ShowComment = true,
                                        ShowPassword = true,
                                        ShowReason = true,
                                        RequireComment = true,
                                        RequirePassword = true,
                                        RequireReason = true
                                    };
        }

        /// <summary>
        /// Displays the authorization.
        /// </summary>
        private void DisplayAuthorization()
        {
            Session["Popup"] = 1;
            pnlPassword.Visible = overrideType.ShowPassword;
            pnlReason.Visible = overrideType.ShowReason;
            pnlComment.Visible = overrideType.ShowComment;
            PasswordRequired.Visible = overrideType.RequirePassword;
            ReasonRequired.Visible = overrideType.RequireReason;
            CommentRequired.Visible = overrideType.RequireComment;

            TxtAuthComment.Text = "";
            TxtAuthorisationPwd.Text = "";
            pnlVoidInfo.Visible = false;
            pnlPopupValidation.Visible = true;
            wdwVoid.Header.CaptionText = "Validation";
        }

        /// <summary>
        /// Does the void point.
        /// </summary>
        private void DoVoidPoint()
        {
            long pointDetailID = 0;
            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

            _dashboardPointTransactionManager = new DashboardPointTransactionManager();
            currentPoint.TransactionDate = DateTime.Now;
            pointDetailID = _dashboardPointTransactionManager.VoidPointComp(currentPoint, PlayerId, objSessionInfo.LoginName); // change the property id (for testing purpose only)

            if (pointDetailID != 0)
            {
                FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text, objSessionInfo.LoginName, objSessionInfo.LoginName, "", "", PlayerId, Convert.ToInt64(Session["DefaultProp"]), OverRideType.VoidBucketBalance, GlobalConstants.OasisLoyaltyApp, pointDetailID, ddlReason.SelectedItem != null ? Convert.ToInt64(ddlReason.SelectedItem.Value) : 0, Convert.ToInt64(overrideType.RequirePassword));
                lblPopupMessage.Text = "Point comp voided.";
                currentPoint = null;
            }
            else
            {
                lblPopupMessage.Text = " Error in voiding Point comp.";
            }

            Session["Popup"] = null;
            BindPointDetails(PlayerId);

            pnlVoidInfo.Visible = false;
            pnlPopupValidation.Visible = false;
            pnlPopupMessage.Visible = true;
        }

        /// <summary>
        /// Binds the void reason.
        /// </summary>
        public void BindVoidReason()
        {
            PlayerManager objPlayerManager = new PlayerManager();

            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.VoidBucketBalance);
            ddlReason.DataTextField = "OverrideReason";
            ddlReason.DataValueField = "ID";
            ddlReason.DataBind();
        }

        /// <summary>
        /// Gets the users.
        /// </summary>
        private void GetUsers()
        {
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            lblError.Text = "";
            string LoginName = string.Empty;

            SessionInfo objSessionInfoNew = new SessionInfo();
            try
            {
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                UserSessionManager objUserSessionManager = new UserSessionManager();
                UserSessionInfo objUserSessionInfo = new UserSessionInfo();
                objUserSessionInfo.Userid = objSessionInfoNew.LoginName;
                objUserSessionInfo.UpdatedDate = DateTime.Now;
                objUserSessionInfo.UpdatedBy = objSessionInfoNew.LoginName;
                objUserSessionInfo.LoginDateTime = DateTime.Now;
                objUserSessionInfo.LastActivitydatetime = DateTime.Now;
                objUserSessionInfo.IPAddress = lstrDeviceIP;
                objUserSessionInfo.UserGroups = objSessionInfoNew.ADGroups;
                objUserSessionInfo.ADGroupName = objSessionInfoNew.ADGroupName;

                if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "1")
                {
                    SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                    Response.Redirect("Home.aspx");
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "2")
                {
                    ViewState["PasswordValidity1"] = "0";
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "3")
                {
                    ViewState["PasswordValidity1"] = "0";
                }
                else
                {
                    GetActiveDirectoryUsers(objUserSessionInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUsers", "PlayerDashBoard.aspx.cs", ex.Message);
            }
        }
        /// <summary>
        /// Gets the active directory users.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        private void GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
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
                        ;
                        adsgroup += lstActiveDirGrpInfo[i].GroupName;
                        adsgroup += ",";
                    }
                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    AdGroupSites = objAccessControlManager.getSitesforAdGroupAsCSV(string.Empty, adsgroup);
                    Session["ADGroupList"] = adsgroup;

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
                            SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                            LoginName = objUserSessionInfo.Userid;
                            ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                            AdSessionId = Convert.ToString(SessionId);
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
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "DashBoard", "Invalid Password");
                }
            }
            catch (Exception)
            {
                lblError.Text = "Invalid Password";
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "DashBoard", "Invalid Password");
            }
            if (_loginSuccess)
            {
                DoVoidPoint();
            }
            else
            {
                lblError.Text = "Invalid Password";
                ViewState["password1"] = string.Empty;
            }
        }

        /// <summary>
        /// Determines whether [is player inactive].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is player inactive]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsPlayerInactive()
        {
            #region Validate Against Merge,DAP or Deceased
            bool isMerge = false;
            bool isDeceased = false;
            MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
            PlayerManager objPM = new PlayerManager();

            isDeceased = objPM.PlayerDeceased(PlayerId);
            isMerge = objMergeInquiryMgr.IsPlayerMergeVictim(PlayerId);
            
            return isDeceased || isMerge;
            #endregion
        }

        /// <summary>
        /// Players the restriction.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="overrideRestriction">if set to <c>true</c> [override restriction].</param>
        /// <returns></returns>
        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }

        /// <summary>
        /// Shows the inactive player modal.
        /// </summary>
        /// <param name="playerRestriction">The player restriction.</param>
        /// <param name="merged">if set to <c>true</c> [merged].</param>
        /// <param name="deceased">if set to <c>true</c> [deceased].</param>
        /// <param name="header">The header.</param>
        private void ShowInactivePlayerModal(PlayerRestriction playerRestriction, bool merged, bool deceased, string header)
        {
            string message = string.Empty;
            if (merged || deceased)
            {
                message = GlobalConstants.FUNCTIONNOTALLOWED;
            }
            else if (playerRestriction.IsRestricted)
            {
                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
            }
            message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
            string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), header, method, true);
        }
        #endregion
    }
}