using System;
using System.Web.UI;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Authentication;
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp
{
    public partial class ResetTier_Popup : System.Web.UI.Page
    {
        long SessionId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindLocation();
                pnlInfo.Visible = true;
                pnlAuthorize.Visible = false;
                pnlClose.Visible = false;
            }
        }
        private void BindLocation()
        {
            STTransactionDAL dal = new STTransactionDAL();
            string adsgroup = Session["ADGroupList"] as string;
            ddlProperty.DataSource = dal.GetTierResetStatus(adsgroup).FindAll(x=>x.Status!=0 && x.Status!=1 && x.Status!=2) ;
            ddlProperty.DataTextField = "PropertyName";
            ddlProperty.DataValueField = "PropertyID";
            ddlProperty.DataBind();

            btnAdjust.Enabled = ddlProperty.Items.Count > 0;
        }

        protected void btnAdjust_Click(object sender, EventArgs e)
        {
            pnlInfo.Visible = false;
            pnlAuthorize.Visible = true;
            pnlClose.Visible = false;
        }

        protected void btnpopupCancel_Click(object sender, EventArgs e)
        {
            pnlInfo.Visible = true;
            pnlAuthorize.Visible = false;
            pnlClose.Visible = false;
            btnAdjust.Visible = true;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "PopUpCancel();", true);
        }

        protected void btnPopupSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                //check whether all values are input

                if (TxtAuthorisationPwd.Text == string.Empty)
                {
                    lblError.Text = "Enter Your Password";
                }
                else if (TxtAuthComment.Text == string.Empty)
                {
                    lblError.Text = "Enter Your Comment";

                }

                else //all values available..proceed with login
                {
                    GetUsers();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPopupSubmit_Click", "PlayerDashBoard.aspx.cs", ex.Message);
            }


        }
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

                string StrLoginName = objSessInfoNew.LoginName;
                long lnPropId = Convert.ToInt64(ddlProperty.SelectedValue);
                FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text, StrLoginName, StrLoginName, "", "", 0, lnPropId, OverRideType.ResetTier, StrLoginName, 0, null, null);
                TxtAuthComment.Text = "";

                STTransactionDAL dal = new STTransactionDAL();
                STTransaction one=new STTransaction();
                one.MessageID = dal.GetNewSequenceNumber();
                one.UniversalPlayerID = "";
                one.PropertyCode = dal.GetPropertyCode(lnPropId);
                one.PropertyID = lnPropId;
                ConfigInfo objInfo = ConfigDetailsDAL.Get("LAWS_ENGINE_TOTAL_PLAYERMOD");
                one.PlayerMod = (objInfo==null)?0:one.MessageID % objInfo.PATRONLOGIX_ENGINE_PLAYERMOD;
                one.TransactionDateTime = DateTime.Now;
                one.MessageVersion = "1.0.0";
                one.TransactionType = "TIERRESET";
                one.TransactionXML = null;
                one.GatewayHost = null;
                one.Priority = dal.GetPriorityForTransaction(one.TransactionType);
                one.CreatedBy = StrLoginName;
                one.CreatedDate = DateTime.Now;

                STTransactionControl onec = new STTransactionControl();
                onec.TransactionID = dal.TransactionInsert(one);
                if (onec.TransactionID == 0)
                {
                    lblError.Text = "Cannot start command, please try again later";
                }
                else
                {
                    onec.RowStatus = 'O';
                    onec.StartedDateTime = DateTime.Now;
                    onec.TransactionDateTime = null;
                    if (onec.TransactionID != dal.TransactionControlInsert(onec))
                    {
                        lblError.Text = "Cannot start transaction, please try again later";
                    }
                    else
                    {
                        pnlInfo.Visible = false;
                        pnlAuthorize.Visible = false;
                        pnlClose.Visible = true;
                        btnpopupCancel.Visible = true;
                        btnAdjust.Visible = false;
                    }
                }
            }
            else
            {
                lblError.Text = "Invalid Password";
                ViewState["password1"] = string.Empty;
            }
        }

    }
}
