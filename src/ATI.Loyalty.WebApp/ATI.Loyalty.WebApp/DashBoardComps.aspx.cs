using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.WebApp.Resources;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    //PAGE NOT IN USE
    public partial class DashBoardComps : BasePage
    {
        #region Private Constants

        private const string USER_SESSION_DATA = "UserSessionData";
        private const string PLAYER_ID = "PlayerId";
        private const string ISSUE = "ISSUE";
        private const string REDEEM = "REDEEM";
        private const string DEFAULT_PROP = "DefaultProp";
        private const string STR_UNIVERSAL_PLAYERID = "str_UniversalPlayerID";
        private const string INACTIVE_COMMAND_BUTTON = "InactiveCommandButton";
        private const string COMMAND_BUTTON = "CommandButton";
        private const string COMP_REDEEM_MSG = "Comp {0} has been redeemed for {1} for account {2}";
        /// <summary>
        /// The deceased
        /// </summary>
        private const string DECEASED = "Deceased";
        /// <summary>
        /// The dap
        /// </summary>
        private const string DAP = "DAP";
        /// <summary>
        /// The mergeplayer
        /// </summary>
        private const string MERGEPLAYER = "MergePlayer";
        /// <summary>
        /// The issuecomp
        /// </summary>
        private const string ISSUECOMP = "IssueComp";
        /// <summary>
        /// The voidmessage
        /// </summary>
        private const string VOIDMESSAGE = "parent.PumaMessage('Function not allowed due to account status','Void Comp');";
        /// <summary>
        /// The redeemcomp
        /// </summary>
        private const string REDEEMCOMP = "parent.PumaMessage('Function not allowed due to account status','Redeem Comp');";
        #endregion
        /// <summary>
        /// Decalaration
        /// </summary>
        int PlayerId = 0; long SessionId = 0;
        DataSet dsCompDetails = new DataSet();
        CompdetailsInfo currentComp = null;
        OverrideDAL dal = new OverrideDAL();
        UC_X_OverrideType overrideType = new UC_X_OverrideType();
        GroupPermissionInfo objGroupPermission;
        bool _IsMergeVictim = false;
        IExclusionManager _exclusionManager;
        public long PropertyId { get; set; }
        /// <summary>
        ///  Page Load event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _IsMergeVictim = false;

                if (!Page.IsCallback)
                {
                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

                        if (!objGroupPermission.VOIDCOMP)
                        {
                            wdgCompDetails.Columns["Voidable"].Hidden = true;
                        }
                        if (!objGroupPermission.REDEEMCOMP)
                        {
                            hdnPermission.Value = "False";
                        }
                    }
                    // Getting Player Id from session
                    if (Session["PlayerId"] != null)
                    {
                        PlayerId = Convert.ToInt32(Session["PlayerId"]);
                        BindCompDetails(PlayerId);
                        if (Session["Popup"] == null)
                        {
                            BindVoidReason();
                        }
                    }
                }
                if (Session[DEFAULT_PROP] != null)
                {
                    PropertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
                }

                MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                _IsMergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(Convert.ToInt64(PlayerId));
                if (_IsMergeVictim)
                {
                    hdnIsPlayerVictim.Value = "TRUE";
                    btnRedeemComp.Enabled = false;
                    btnRedeemComp.AddCssClass(INACTIVE_COMMAND_BUTTON);
                    btnRedeemComp.RemoveCssClass(COMMAND_BUTTON);
                }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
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
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "DashBoardComps", ex.Message);
            }
            GetCompType();
            fillPlayerInfo();
        }

        public void GetCompType()
        {
            long type = 0;

            string compType = Convert.ToString(Session["CompType"]);
            if (compType == "C")
            {
                type = (long)OverRideType.VoidBucketBalance;
            }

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

        public void BindVoidReason()
        {
            PlayerManager objPlayerManager = new PlayerManager();
            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.VoidBucketBalance);
            ddlReason.DataTextField = "OverrideReason";
            ddlReason.DataValueField = "ID";
            ddlReason.DataBind();
        }
        /// <summary>
        ///  Grid binding Comp details 
        /// </summary>
        /// <param name="PlayerId"></param>
        public void BindCompDetails(int PlayerId)
        {
            CompManager objCompManager = new CompManager();
            dsCompDetails.Clear();
            // Get user name
            SessionInfo objSessionInfo = new SessionInfo();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            string strUserName = Convert.ToString(objSessionInfo.LoginName);
            try
            {
                //dsCompDetails = objCompManager.GetCompDetailsbyPlayerId(PlayerId, strUserName);
                List<CompdetailsInfo> lstObjCompdetItem = objCompManager.GetCompDetailsbyPlayerId(PlayerId, strUserName);
                if (lstObjCompdetItem != null)
                {
                    if (lstObjCompdetItem.Count > 0)
                    {

                        //if (dsCompDetails.Tables[0].Rows.Count > 0)
                        //{
                        wdgCompDetails.DataSource = lstObjCompdetItem;
                        wdgCompDetails.DataBind();
                        MessageLabel.Visible = false;
                        MessageLabel.Text = string.Empty;
                        //}
                    }
                    else
                    {
                        MessageLabel.Visible = true;
                        MessageLabel.Text = "No Data Found";
                    }
                }
                else
                {
                    MessageLabel.Visible = true;
                    MessageLabel.Text = "No Data Found";
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Visible = true;
                MessageLabel.Text = "No Data Found";
                ErrorLoggerDAL.ErrorLog("BindCompDetails", "DashBoardComps", ex.Message);
            }


        }
        /// <summary>
        /// Paging
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void WebDataGrid_PageIndexChanged(object sender, PagingEventArgs e)
        {
            BindCompDetails(Convert.ToInt32(Session["PlayerId"]));
        }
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
        /// Handles the Click event of the btnVoidOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnVoidOK_Click(object sender, EventArgs e)
        {            
            PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.VoidBucketTransaction, objGroupPermission.DAPOVERRIDE);

            if (playerRestriction.IsRestricted || _Deceased || Merge)
            {
                ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, GlobalConstants.VOID_COMP_HEADER);
            }
            else
            {
                GetCompType();

                if (overrideType.ShowPassword || overrideType.ShowReason || overrideType.ShowComment)
                {
                    DisplayAuthorization();
                }
                else
                {
                    DoVoidComp();
                }
            }
        }

        /// <summary>
        /// Does the void comp.
        /// </summary>
        protected void DoVoidComp()
        {
            PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.VoidBucketTransaction, objGroupPermission.DAPOVERRIDE);

            if (playerRestriction.IsRestricted || _Deceased || Merge)
            {
                ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, GlobalConstants.VOID_COMP_HEADER);
            }
            else
            {
                CompManager objCompManager = new CompManager();
                string compType = Convert.ToString(Session["CompType"]);
                long compDetailId = 0;
                long currentCompDetailId = Convert.ToInt64(Session["currentCompDetailId"]);
                decimal beforeBalance = 0;
                decimal afterBalance = 0;
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                long _lnPropId = Convert.ToInt64(Session["DefaultProp"]);

                Session["AuthPassword"] = null;
                if (overrideType.ShowPassword)
                {
                    if (TxtAuthorisationPwd.Text != string.Empty)
                    {
                        Session["AuthPassword"] = 1;
                    }
                    else
                    {
                        Session["AuthPassword"] = 0;
                    }
                }
                Session["AuthReason"] = null;
                if (overrideType.ShowReason)
                {
                    Session["AuthReason"] = Convert.ToInt64(ddlReason.SelectedValue);
                }

                if (compType == "C")
                {
                    beforeBalance = objCompManager.getDiscCompBalance(PlayerId, true);
                    compDetailId = objCompManager.VoidComp(currentCompDetailId, "VOID", objSessionInfo.LoginName, HALo.Common.Business.Utilities.TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, _lnPropId));
                    afterBalance = objCompManager.getDiscCompBalance(PlayerId, true);

                    if (compDetailId == currentCompDetailId)
                    {
                        FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text.ToString(), "", objSessionInfo.LoginName, afterBalance.ToString(), beforeBalance.ToString(), PlayerId, _lnPropId, OverRideType.VoidBucketBalance, objSessionInfo.LoginName, currentCompDetailId, FormDAL.longornull(Session["AuthReason"]), FormDAL.longornull(Session["AuthPassword"]));

                        lblPopupMessage.Text = "Comp voided.";
                    }
                    else
                    {
                        lblPopupMessage.Text = "Error. Comp not voided.";
                    }
                }
                Session["Popup"] = null;
                BindCompDetails(PlayerId);

                pnlVoidInfo.Visible = false;
                pnlPopupValidation.Visible = false;
                pnlPopupMessage.Visible = true;
            }
        }
        protected void btnValidateCancel_Click(Object sender, EventArgs e)
        {
            wdwVoid.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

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

                else //all values available..proceed with login
                {
                    if (overrideType.RequirePassword || (!overrideType.RequirePassword && TxtAuthorisationPwd.Text != string.Empty))
                    {
                        GetUsers();
                    }
                    else
                    {
                        DoVoidComp();
                    }
                }
                btnValidateOK.Attributes.Remove("disabled");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnValidateOK_Click", "DashBoardComps.aspx.cs", ex.Message);
            }
        }
        protected bool ShowVoidable(bool voidable, string compType)
        {
            bool showVoidable = false;

            if (compType.ToUpper() == "C")
            {
                showVoidable = voidable && objGroupPermission.VOIDCOMP;
            }

            return showVoidable;
        }
        protected void btnVoidCancel_Click(object sender, EventArgs e)
        {
            try
            {
                wdwVoid.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnVoidCancel_Click", "DashBoardComps.aspx.cs", ex.Message);
            }
        }

        protected void btnPopupClose_Click(object sender, EventArgs e)
        {
            try
            {
                wdwVoid.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPopupClose_Click", "DashBoardComps.aspx.cs", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnVoid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnVoid_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.VoidBucketTransaction, objGroupPermission.DAPOVERRIDE);
                if (playerRestriction.IsRestricted || _Deceased || Merge)
                {
                    ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, GlobalConstants.VOID_COMP_HEADER);
                }
                else
                {
                    GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
                    if (item != null)
                    {
                        Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
                        currentComp = (CompdetailsInfo)gridRecord.DataItem;
                    }

                    Session["currentCompDetailId"] = currentComp.CompdetailID;

                    lblCompDesc.Text = currentComp.CompDesc;
                    lblCompValue.Text = currentComp.CompAmount.ToString();
                    lblOutlet.Text = currentComp.OutletDesc;
                    lblDate.Text = currentComp.TransactionDate.ToShortDateString();

                    Session["Popup"] = null;
                    DisplayVoidPopup();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnVoid_Click", "DashBoardComps.aspx.cs", ex.Message);
            }
        }

        private void DisplayVoidPopup()
        {
            wdwVoid.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

            string headerText = "Void";

            if (currentComp.Type.ToUpper() == "C")
            {
                headerText = "Void Comp";
                lblVoidCompTrans.Text = "comp";
                Session["CompType"] = "C";
            }

            wdwVoid.Header.CaptionText = headerText;

            pnlVoidInfo.Visible = true;

            pnlPopupMessage.Visible = false;
            pnlPopupValidation.Visible = false;
        }

        #region overridelogin
        private void GetUsers()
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
        private void GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {
            string adsgroup = null;
            string AdGroupSites = string.Empty;
            string LoginName = string.Empty;
            bool _loginSuccess = false;
            string AdSessionId = string.Empty;
            string domainName = string.Empty;
            PlayerManager objPlayerManager = new PlayerManager();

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
                // AdjustPlayer();
                SessionInfo objSessInfoNew = new SessionInfo();
                objSessInfoNew = (SessionInfo)Session["UserSessionData"];
                string entityName = string.Empty;

                SessionInfo objSessionInfoNew = new SessionInfo();
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];

                DoVoidComp();
            }
            else
            {
                lblError.Text = "Invalid Password";
                ViewState["password1"] = string.Empty;
            }
        }
        #endregion
        /// <summary>
        /// Handles the Click event of the btnredeemComp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnredeemComp_Click(object sender, EventArgs e)
        {
            try
            {
                PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.RedeemComp, objGroupPermission.DAPOVERRIDE);
                if (playerRestriction.IsRestricted || _Deceased || Merge)
                {
                    ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, GlobalConstants.REDEEM_COMP_HEADER);
                }
                else
                {
                    txtComValue.Text = string.Format("{0:C}", Convert.ToDecimal(hdnCompAmount.Value));
                    lblplayerid.Text = Session["str_UniversalPlayerID"].ToString();
                    lblcompitem.Text = hdnCompItem.Value;
                    txtAmounttoRedeem.Text = txtComValue.Text;
                    txtAmounttoRedeem.Enabled = Convert.ToDecimal(hdnCompAmount.Value) == 0 ? false : true;                    
                    notificationSuccesMsg.Visible = false;
                    webRedeemComp.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnredeemComp_Click", "DashBoardComps.aspx.cs", ex.Message);
            }
        }

        /// <summary>
        /// Handles the OnClick event of the btnRedeemOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRedeemOK_OnClick(object sender, EventArgs e)
        {
            try
            {
                SessionInfo objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                string playerId = Convert.ToString(Session[PLAYER_ID]);
                CompManager objCompManager = new CompManager();
                PlayerManager playerManager = new PlayerManager();

                if (string.IsNullOrWhiteSpace(playerId))
                {
                    AlartPopup(Resource.DashBoardComps_Player_not_Valid);
                }
                else
                {
                    PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.RedeemComp, objGroupPermission.DAPOVERRIDE);
                    if (playerRestriction.IsRestricted || _Deceased || Merge)
                    {
                        ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, GlobalConstants.REDEEM_COMP_HEADER);
                    }
                    else
                    {
                        if (playerManager.IsTempPlayer(Convert.ToInt64(playerId)))
                        {
                            AlartPopup(Resource.DashBoardComps_Temp_player_not_redeem_comp);
                            return;
                        }
                        if (IsRedeemAmtValid())
                        {
                            string compStatus = string.Empty;
                            if (hdnCompStatus.Value.Equals(ISSUE, StringComparison.InvariantCultureIgnoreCase))
                            {
                                compStatus = REDEEM;
                            }

                            long propId = Convert.ToInt64(Session[DEFAULT_PROP]);
                            long status = objCompManager.RedeemCompItems(Convert.ToInt64(hdnCompDetailId.Value),
                                Convert.ToDecimal(txtAmounttoRedeem.Text.Replace("$", "")), compStatus,
                                objSessionInfo.LoginName, propId);
                            if (status > 0)
                            {
                                string message = string.Format(COMP_REDEEM_MSG,
                                    hdnCompItem.Value, txtAmounttoRedeem.Text, Session[STR_UNIVERSAL_PLAYERID]);
                                AlartPopup(message);
                            }

                            btnRedeemComp.Enabled = false;
                            btnRedeemComp.AddCssClass(INACTIVE_COMMAND_BUTTON);
                            btnRedeemComp.RemoveCssClass(COMMAND_BUTTON);
                            btnViewDetails.Enabled = true;
                            btnViewDetails.AddCssClass(COMMAND_BUTTON);
                            btnViewDetails.RemoveCssClass(INACTIVE_COMMAND_BUTTON);

                            txtAmounttoRedeem.Text = string.Empty;
                            webRedeemComp.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                            wdgCompDetails.Rows.Clear();
                            wdgCompDetails.DataSource = null;
                            wdgCompDetails.DataBind();
                            PlayerId = Convert.ToInt32(Session[PLAYER_ID]);
                            BindCompDetails(PlayerId);
                        }
                        else
                        {
                            webRedeemComp.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                            wdnotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Resource.DashBoardComps_btnRedeemOK_OnClick, Resource.DashBoardComps, ex.Message);
            }
        }

        /// <summary>
        /// Alarts the popup.
        /// </summary>
        /// <param name="message">The message.</param>
        private void AlartPopup(string message)
        {
            notification.Visible = false;
            notificationSuccesMsg.Visible = true;
            wdnotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            lblSuccessMsg.Text = message;
            btnRedeemComp.Enabled = false;
            txtAmounttoRedeem.Text = string.Empty;
        }

        private bool IsRedeemAmtValid()
        {
            string lblcompvalueMin = string.Format("{0:C}", 0);
            string lblMax = string.Format("{0:C}", Convert.ToDecimal(hdnCompAmount.Value));

            string errorMsg1 = "Must be a value between " + lblcompvalueMin + " and " + lblMax;
            string errorMsg2 = "May use no more than two digit after the decimal point, e.g. " + lblcompvalueMin;

            string amtToRedeem = txtAmounttoRedeem.Text;
            decimal amtToRedeemValue;
            amtToRedeem = amtToRedeem.Replace("$", "");
            bool IsError = false;
            bool IsError2 = false;

            if (string.IsNullOrEmpty(amtToRedeem))
                IsError = true;

            if (!decimal.TryParse(amtToRedeem, out amtToRedeemValue))
                IsError = true;
           
            if (amtToRedeemValue < 0)
                IsError = true;

            if (Convert.ToDecimal(hdnCompAmount.Value) < amtToRedeemValue)
                IsError = true;

            if (Convert.ToDecimal(hdnCompAmount.Value) == 0 && amtToRedeemValue != 0)
            {
                IsError = true;
            }

            if (Convert.ToDecimal(hdnCompAmount.Value) > 0 && amtToRedeemValue <= 0)
            {
                IsError = true;
            }

            string[] amt = amtToRedeem.Split('.');

            if (amt.Length > 1)
            {
                if (amt[1].Length > 2)
                {
                    IsError2 = true;
                }
            }

            if (IsError2 == true && IsError)
            {
                notification.Visible = true;
                lblErrorMsg2.Visible = true;
                lblErrorMsg.Visible = true;
                lblErrorMsg.Text = "1. " + errorMsg1;
                lblErrorMsg2.Text = "2. " + errorMsg2;
                return false;
            }
            else if (IsError == true)
            {
                notification.Visible = true;
                lblErrorMsg2.Visible = false;
                lblErrorMsg.Visible = true;
                lblErrorMsg.Text = errorMsg1;
                return false;
            }
            else if (IsError2 == true)
            {
                notification.Visible = true;
                lblErrorMsg2.Visible = true;
                lblErrorMsg.Visible = false;
                lblErrorMsg2.Text = errorMsg2;
                return false;
            }

            return true;
        }


        protected void btnHide_Click(object sender, EventArgs e)
        {
            try
            {
                webRedeemComp.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                wdnotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                txtAmounttoRedeem.Text = txtComValue.Text;
                notificationSuccesMsg.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnHide_Click", "DashBoardComps.aspx.cs", ex.Message);
            }
        }
        protected void btnRedeemCancel_Click(object sender, EventArgs e)
        {
            try
            {
                webRedeemComp.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                wdnotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                txtAmounttoRedeem.Text = txtComValue.Text;
                notificationSuccesMsg.Visible = false;

                EnableReedmCom();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnRedeemCancel_Click", "DashBoardComps.aspx.cs", ex.Message);
            }
        }
        protected void btnnotificationSuccesMsg_Click(object sender, EventArgs e)
        {
            try
            {
                webRedeemComp.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                wdnotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                txtAmounttoRedeem.Text = txtComValue.Text;
                notificationSuccesMsg.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnnotificationSuccesMsg_Click", "DashBoardComps.aspx.cs", ex.Message);
            }
        }

        private void EnableReedmCom()
        {
            foreach (GridRecord row in wdgCompDetails.Behaviors.Selection.SelectedRows)
            {
                var status = wdgCompDetails.Behaviors.Selection.SelectedRows[0].Items[5].Text;                
                var amt = Convert.ToDecimal(wdgCompDetails.Behaviors.Selection.SelectedRows[0].Items[7].Text);               
                if ((status == "ISSUE"))
                {
                    btnRedeemComp.Enabled = true;
                    btnRedeemComp.AddCssClass(COMMAND_BUTTON);
                    btnRedeemComp.RemoveCssClass(INACTIVE_COMMAND_BUTTON);
                }
            }
        }

        #region ViewDetails
        protected void btnViewDetails_Click(object sender, EventArgs e)
        {
            try
            {
                CompManager cmpMgr = new CompManager();

                long compDetailID = 0;
                string cType = hdnType.Value.ToString();
                long bucketTypeId = string.IsNullOrEmpty(hdnBucketTypeId.Value) ? 0 : Convert.ToInt64(hdnBucketTypeId.Value);
                long.TryParse(hdnCompDetailId.Value.ToString(), out compDetailID);

                CompDCompDetails objCompDCompDetails = cmpMgr.GetDiscretionaryCompDetailsbyCompID(compDetailID, cType, bucketTypeId);

                if (objCompDCompDetails != null)
                {
                    txtOutletType.Text = objCompDCompDetails.OutletType;
                    txtCompItem.Text = objCompDCompDetails.CompItem;
                    txtIssuedDate.Text = objCompDCompDetails.IssuedDate;
                    txtIssuedAmount.Text = objCompDCompDetails.IssuedAmount;
                    txtIssuedBy.Text = objCompDCompDetails.IssuedBy;
                    txtProperty.Text = objCompDCompDetails.Property;
                    txtOutletName.Text = objCompDCompDetails.OutletName;
                    txtStatus.Text = objCompDCompDetails.Status;
                    txtCompNumber.Text = objCompDCompDetails.CompNumber;
                    txtRedeemedDate.Text = objCompDCompDetails.RedeemedDate;
                    txtRedeemedAmount.Text = objCompDCompDetails.RedeemedAmount;
                    txtRedeemedBy.Text = objCompDCompDetails.RedeemedBy;
                    txtCompRemaining.Text = objCompDCompDetails.CompRemaining;
                    txtExpirationDate.Text = objCompDCompDetails.ExpirationDate;
                    txtVoidedBy.Text = objCompDCompDetails.VoideddBy;
                    txtVoidedDate.Text = objCompDCompDetails.VoidedDate;
                    //txtCompValue.Text = string.Format(Global.DisplayName.NumberFormatComps, objCompDCompDetails.CompValue);
                    //txtCostToPlayer.Text = string.Format(Global.DisplayName.NumberFormatComps, objCompDCompDetails.CostToPlayer);
                    txtReason.Text = objCompDCompDetails.Reason;
                    txtComments.Text = objCompDCompDetails.Comments;
                }
                else
                {
                    ClearInputs();
                }

                wdCompDetails.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnViewDetails_Click", "DashBoardComps.aspx.cs", ex.Message);
            }
        }

        public void fillPlayerInfo()
        {
            string str_UniversalPlayerID = Convert.ToString(Session["str_UniversalPlayerID"]);
            string playerName = "";
            List<PlayerInfo> lstPlayerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID.Trim());
            if (lstPlayerInfo.Count > 0)
            {
                playerName = Convert.ToString(lstPlayerInfo[0].MIDDLENAME);
            }

            wdCompDetails.Header.CaptionText = string.Format("{0} - {1}", playerName, str_UniversalPlayerID);
        }
        #endregion
        
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="DashBoardComps"/> is deceased.
        /// </summary>
        /// <value>
        ///   <c>true</c> if deceased; otherwise, <c>false</c>.
        /// </value>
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
                    PlayerManager objPlayerManager = new PlayerManager();
                    _Deceased = objPlayerManager.PlayerDeceased(PlayerId);
                    return _Deceased;
                }
            }
            set
            {
                Session[DECEASED] = value;
            }
        }
        /// <summary>
        /// Gets a value indicating whether this <see cref="DashBoardComps"/> is merge.
        /// </summary>
        /// <value>
        ///   <c>true</c> if merge; otherwise, <c>false</c>.
        /// </value>
        public bool Merge
        {
            get { return (bool)Session[MERGEPLAYER]; }
        }

        /// <summary>
        /// Clears Inputs
        /// </summary>
        public void ClearInputs()
        {
            txtOutletType.Text = string.Empty;
            txtCompItem.Text = string.Empty;
            txtIssuedDate.Text = string.Empty;
            txtIssuedAmount.Text = string.Empty;
            txtIssuedBy.Text = string.Empty;
            txtProperty.Text = string.Empty;
            txtOutletName.Text = string.Empty;
            txtStatus.Text = string.Empty;
            txtCompNumber.Text = string.Empty;
            txtRedeemedDate.Text = string.Empty;
            txtRedeemedAmount.Text = string.Empty;
            txtRedeemedBy.Text = string.Empty;
            txtCompRemaining.Text = string.Empty;
            txtExpirationDate.Text = string.Empty;
            txtVoidedBy.Text = string.Empty;
            txtVoidedDate.Text = string.Empty;
            txtCompValue.Text = string.Empty;
            txtCostToPlayer.Text = string.Empty;
            txtReason.Text = string.Empty;
            txtComments.Text = string.Empty;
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
            if(merged || deceased)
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
    }
}
