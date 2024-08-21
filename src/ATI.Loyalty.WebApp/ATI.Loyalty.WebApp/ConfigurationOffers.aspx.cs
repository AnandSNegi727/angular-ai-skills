using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Authentication;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class ConfigurationOffers : BasePage
    {
        DashBoardOfferManager objOffer = new DashBoardOfferManager();
        long SessionId = 0;
        protected DataRow Offer;
        OverrideDAL dal = new OverrideDAL();
        UC_X_OverrideType one = new UC_X_OverrideType();
        GroupPermissionInfo _objGroupPermission;
        GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        SessionInfo objSessionInfo;

        protected void Page_Load(object sender, EventArgs e)
        {
          
            if (this.ValidatePageOnInitialization("MANAGEACTIVEOFFERS", "MANAGE OFFERS", ref objSessionInfo, ref _objGroupPermission, CommonPopup))
            {

                btnTerminalGroupMapping.Visible = _objGroupPermission.REVENUECENTERGROUPMAPVIEW;
                btnViewActiveOffers.Visible = pnlOffer.Visible = _objGroupPermission.VIEWACTIVEOFFERS;
                hdnPrivateDelete.Value = _objGroupPermission.DELETEPRIVATEOFFER ? GlobalConstants.Yes : GlobalConstants.No;
                hdnNonPrivateDelPermission.Value = _objGroupPermission.DELETEOFFER ? GlobalConstants.Yes : GlobalConstants.No;
                if (!_objGroupPermission.VIEWACTIVEOFFERS)
                {
                    Response.Redirect("~/OfferTerminalGroupMapping.aspx", true);
                }

                if (!Page.IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    string _GroupList = string.Empty;
                    if (Session["ADGroupList"] != null)
                    {
                        _GroupList = Convert.ToString(Session["ADGroupList"]);
                    }

                    objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                    BindOfferReason();
                }
                BindActiveOffers();
                one = dal.GetUC_X_OverrideTypeList(16)[0];
                FillDetail();
            }
            else
            {
                FillDetail();
                BindActiveOffers();
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        private void BindActiveOffers()
        {
            try
            {
                DataSet dsOffer = objOffer.GetActiveOfferMaster(!_objGroupPermission.MANAGEPRIVATEOFFER ? false : new Nullable<bool>());

                if (dsOffer != null && dsOffer.Tables[0].Rows.Count > 0)
                {
                    //wdgOffer.ClearDataSource();
                    wdgOffer.DataSource = dsOffer;
                    wdgOffer.DataBind();

                    this.wdgOffer.Columns[Localize("ISPRIVATE_COLUMN")].Hidden = false;
                    if (_objGroupPermission != null && !_objGroupPermission.MANAGEPRIVATEOFFER)
                        this.wdgOffer.Columns[Localize("ISPRIVATE_COLUMN")].Hidden = true;
                }
                else
                {
                    wdgOffer.ClearDataSource();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindActiveOffers", "ConfigurationOffers", ex.Message);
            }
        }

        private void BindOfferReason()
        {
            try
            {
                DataSet dsOffer = objOffer.GetOfferReason();

                if (dsOffer != null && dsOffer.Tables[0].Rows.Count > 0)
                {
                    ddlReason.DataSource = dsOffer;
                    ddlReason.DataBind();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindReason", "DashBoardOffer", ex.Message);
            }
        }

        private void FillDetail()
        {
            DataTable dt = objOffer.EmptyTable();
            Offer = dt.Rows[0];
        }

        protected void btnViewOfferDetail_Click(object sender, EventArgs e)
        {
            if (wdgOffer.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgOffer.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;

                wdwOfferDetail.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

                DataSet dsOfferDetail = objOffer.GetOfferDetail(0, Convert.ToInt64(onekey[0]), Session["AssignedProperties"].ToString());
                if (dsOfferDetail.Tables[0].Rows.Count > 0)
                {
                    Offer = dsOfferDetail.Tables[0].Rows[0];
                    txtAvailableAmountnew.Text = "$ " + Offer[17].ToString();                    
                    if (_objGroupPermission != null && !_objGroupPermission.MANAGEPRIVATEOFFER)
                    {
                        trPrivate.Visible = false;
                    }
                    else
                    {
                        
                        trPrivate.Visible = true;
                        txtPrivate.Text = dsOfferDetail.Tables[0].Rows[0]["IsPrivate"].ToString().Equals("false", StringComparison.InvariantCultureIgnoreCase) ? "N" : "Y";
                    }                    
                }
                else
                {
                    FillDetail();
                }
            }
        }

        protected void btnVoidOffer_Click(object sender, EventArgs e)
        {
            if (wdgOffer.Behaviors.Selection.SelectedRows.Count > 0)
            {

                if (one.ShowPassword || one.ShowComment || one.ShowReason)
                {
                    ValidatePasswordPanel.Visible = one.ShowPassword;
                    ValidateReasonPanel.Visible = one.ShowReason;
                    ValidateCommentPanel.Visible = one.ShowComment;
                    PasswordRequired.Visible = one.RequirePassword;
                    ReasonRequired.Visible = one.RequireReason;
                    CommentRequired.Visible = one.RequireComment;

                    TxtAuthComment.Text = "";
                    TxtAuthorisationPwd.Text = "";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAuthenticatoinPopUp", "LaunchAuthenticatoinPopUp('Authorization');", true);
                    hdnAction.Value = "Void";
                    pnlPopupMessage.Visible = false;
                    pnlPopupValidation.Visible = true;
                }
                else
                {
                    DoVoidOffer();
                }
            }
        }

        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAuthenticationPopup');", true);
        }


        protected void btnPopupOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (one.RequirePassword && TxtAuthorisationPwd.Text == string.Empty)
                {
                    lblError.Text = "Enter Your Password";
                }
                else if (one.RequireReason && ddlReason.SelectedIndex == -1)
                {
                    lblError.Text = "Select a Reason";
                }
                else if (one.RequireComment && TxtAuthComment.Text == string.Empty)
                {
                    lblError.Text = "Enter Your Comment";
                }

                else //all values available..proceed with login
                {
                    if (one.RequirePassword || (!one.RequirePassword && TxtAuthorisationPwd.Text != string.Empty))
                    {
                        GetUsers();
                    }
                    else
                    {
                        DoVoidOffer(OverRideType.DeleteOffer.ToString());

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPopupOK_Click", "DashBoardOffer.aspx.cs", ex.Message);
            }

            //wdwOfferAction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }


        protected void btnR_Click(object sender, EventArgs e)
        {
            var offerid = e.ToString();
            wdwOfferRestrition.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        protected void btnR_Command(object sender, CommandEventArgs e)
        {
            try
            {
                var OfferMasterPropertyId = e.CommandArgument;
                DataSet dsOfferDetail = objOffer.GetOfferExculsion(Convert.ToInt64(OfferMasterPropertyId));
                lblDetail.Text = "";
                lblDescription.Text = string.Empty;
                if (dsOfferDetail != null && dsOfferDetail.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow row in dsOfferDetail.Tables[0].Rows)
                    {
                        lblDetail.Text += string.Format("{1} {0}<br />", row[0], row[1]);
                        lblDescription.Text += string.Format("{0}<br/>", (row["description"] == null) ? string.Empty : row["description"].ToString());
                    }
                }
                wdwOfferRestrition.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnR_Command", "DashBoardOffer.aspx.cs", ex.Message);
            }



        }

        #region Authorization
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


                if (hdnAction.Value == "Void")
                {
                    DoVoidOffer(OverRideType.DeleteOffer.ToString());
                }

                hdnAction.Value = "0";
            }
            else
            {
                lblError.Text = "Invalid Password";
                ViewState["password1"] = string.Empty;
            }
        }

        #endregion

        private void DoVoidOffer(string authorizerID = null)
        {
            pnlPopupMessage.Visible = true;
            pnlPopupValidation.Visible = false;
            btnPopupCancel.Text = "OK";
            btnPopupOK.Visible = false;

            GridRecord gr = wdgOffer.Behaviors.Selection.SelectedRows[0];
            var onekey = gr.DataKey;
            var offername = gr.Items[0].Text;
            long offerid = Convert.ToInt64(onekey[0]);
            long _lnPropId = 0;

            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            long? sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;

            //if (wdwOfferAction.WindowState == Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden)
            //{
            //    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAuthenticatoinPopUp", "LaunchAuthenticatoinPopUp('Authorization');", true);
            //}

            long selectedValue = 0;

            if (one.ShowReason)
            {
                selectedValue = Convert.ToInt64(ddlReason.SelectedValue);
            }

            if (objOffer.USP_UC_X_OfferMaster_VoidByOfferMasterId(offerid, sourcePropertyID, objSessionInfo.LoginName, authorizerID) > 0)
            {
                _lnPropId = Convert.ToInt64(Session["DefaultProp"]);
                FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text.ToString(), "", objSessionInfo.LoginName, "", "", 0, _lnPropId, OverRideType.DeleteOffer, objSessionInfo.LoginName, offerid, Convert.ToInt64(ddlReason.SelectedValue), 1);
                lblPopupMessage.Text = string.Format("Offer {0} is deleted successfully.", offername);
            }
            else
            {
                lblPopupMessage.Text = string.Format("Error deleting {0}", offername);
            }
            BindActiveOffers();
        }

        protected void imgBtn_OnClick(object sender, EventArgs e)
        {
            var imgBtn = (LinkButton)sender;
            switch (imgBtn.ID)
            {
                case "btnViewActiveOffers":
                    Response.Redirect("~/ConfigurationOffers.aspx", true);
                    break;
                case "btnTerminalGroupMapping":
                    Response.Redirect("~/OfferTerminalGroupMapping.aspx", true);
                    break;
            }
        }

        protected void wdgOffer_DataFiltering(object sender, FilteringEventArgs e)
        {
            BindActiveOffers();
        }
    }
}