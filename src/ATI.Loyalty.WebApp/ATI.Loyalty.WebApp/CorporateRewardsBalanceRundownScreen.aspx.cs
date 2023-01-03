using System;
using System.Collections.Generic;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using BUSINESS.Manager;
using Entity;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Rewards.Data;
using Infragistics.WebUI.Shared.Util;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using System.Web;
using System.Web.UI;

namespace ATI.Loyalty.WebApp
{

    public partial class CorporateRewardsBalanceRundownScreen : System.Web.UI.Page
    {
        long SessionId = 0;
        OverrideDAL dal = new OverrideDAL();
        SessionInfo objSessionInfo = new SessionInfo();
        UC_X_OverrideType one = new UC_X_OverrideType();
        GroupPermissionInfo groupPermission = new GroupPermissionInfo();
        static CorporateRewardInfo corpRewardAdjustDetailsInfo = new CorporateRewardInfo();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    btnAdjustBalance.Enabled = groupPermission.ADJUSTCORPREWARDBALANCE;
                }
                lblError.Text = string.Empty;
                lblError.Visible = false;
                lblErrorAuthrazion.Text = string.Empty;
                //lblErrorAuthrazion.Visible = false;
                if (Session["UserSessionData"] == null)
                {
                    Response.Redirect("Login.aspx");
                }

                LoadCorporateRewardBalance();
                if (!IsPostBack)
                {
                    BindReason();
                }
                one = dal.GetUC_X_OverrideTypeList((long)OverRideType.AdjustCorporateRewardBalance)[0];
                System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "CorporateRewardsBalanceRundownScreen.aspx.cs", ex.Message);
            }

        }

        private void LoadCorporateRewardBalance()
        {
            try
            {
                CorporateRewardManager manger = new CorporateRewardManager();
                long corporateRewardID = 0;
                long.TryParse(Session["CorporateRewardID"].ToString(), out corporateRewardID);
                if (corporateRewardID > 0)
                {
                    List<RewardRunningBalance> rewardsRunningBalance = manger.GetRewardRunningBalances(corporateRewardID);
                    wdgRewardsBalance.DataSource = rewardsRunningBalance;
                    wdgRewardsBalance.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadCorporateRewardBalance", "CorporateRewardsBalanceRundownScreen.aspx.cs", ex.Message);
            }
        }

        protected void btnAdjustBalance_Click(object sender, EventArgs e)
        {
            txtAdjustAmount.Text = string.Empty;
            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAdjustBlncePopUp", "LaunchAdjustBlncePopUp('Adjust Balance');", true);
            updAdjustBlnce.Update();

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAdjustBalancePopup');", true);
        }
        protected void btnSaveAdjustment_Click(object sender, EventArgs e)
        {
            try
            {
                lblError.Visible = false;
                corpRewardAdjustDetailsInfo = new CorporateRewardInfo();
                long corporateRewardID = 0;
                long.TryParse(Session["CorporateRewardID"].ToString(), out corporateRewardID);
                if (corporateRewardID > 0)
                {
                    corpRewardAdjustDetailsInfo.CorporateRewardID = corporateRewardID;
                }
                if (Session["UserSessionData"] != null)
                {
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    corpRewardAdjustDetailsInfo.UserName = objSessionInfo.LoginName;
                }
                if (Session["DefaultProp"] != null)
                {
                    corpRewardAdjustDetailsInfo.AdjustmentPropertyID = Convert.ToInt64(Session["DefaultProp"]);
                }
                corpRewardAdjustDetailsInfo.WorkStation = Request.UserHostAddress;
                corpRewardAdjustDetailsInfo.Amount = String.IsNullOrEmpty(txtAdjustAmount.Text) ? 0 : Convert.ToDecimal(txtAdjustAmount.Text);
                if (corpRewardAdjustDetailsInfo.Amount == 0)
                {
                    lblError.Visible = true;
                    lblError.Text = "Please enter negative or positive amount to adjust.";
                    return;
                }

                //to do the permission name
                //if (groupPermission.ADJUSTCORPREWARDBALANCE)
                //{
                //    InsertAdjustmentDetails(corpRewardAdjustDetailsInfo);
                //    wdwAdjustBalance.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                //}
                //else
                //{
                //    wdwAdjustBalance.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                //    wdwAuthorisation.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                //    DoAuthentication();
                //}


                System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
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
                    System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAdjustBalancePopup');", true);
                    System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAuthenticatoinPopUp", "LaunchAuthenticatoinPopUp('Authorization');", true);
                }
                else
                {
                    InsertAdjustmentDetails(corpRewardAdjustDetailsInfo);
                    System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAdjustBalancePopup');", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSaveAdjustment_Click", "CorporateRewardsBalanceRundownScreen.aspx.cs", ex.Message);
            }
        }

        private void InsertAdjustmentDetails(CorporateRewardInfo corpInfo)
        {
            try
            {
                CorporateRewardManager manager = new CorporateRewardManager();
                long adjustmentID = manager.InsertCorporateRewardAdjustment(corpInfo);

                if (adjustmentID == 0)
                {
                    lblError.Visible = true;
                    lblError.Text = "Error in adjusting the amount.";
                    return;
                }
                LoadCorporateRewardBalance();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertAdjustmentDetails", "CorporateRewardsBalanceRundownScreen.aspx.cs", ex.Message);
            }
        }

        protected void btnViewTransaction_Click(object sender, EventArgs e)
        {
            try
            {
                if (wdgRewardsBalance.Behaviors == null || wdgRewardsBalance.Behaviors.Selection == null || wdgRewardsBalance.Behaviors.Selection.SelectedRows.Count < 1)
                    return;

                RewardRunningBalance objRewardRunningBalance = (RewardRunningBalance)wdgRewardsBalance.Behaviors.Selection.SelectedRows[0].DataItem;
                if (objRewardRunningBalance != null)
                {
                    long transactionID = objRewardRunningBalance.TransactionId;
                    CorporateRewardManager manager = new CorporateRewardManager();
                    switch (objRewardRunningBalance.TransactionType)
                    {
                        case "Redemption":
                            RewardRedemptionDetail objRewardRedemptionDetail = manager.GetRewardRedemptionDetail(transactionID);
                            if (objRewardRedemptionDetail != null)
                            {
                                System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchRedemptionPopUp", "LaunchRedemptionPopUp('Redemption Details');", true);
                                txtPlayerID.Text = objRewardRedemptionDetail.PlayerId;
                                txtAmount.Text = objRewardRedemptionDetail.Amount.ToString("F2");
                                txtGamingDate.Text = string.Format("{0:yyyy/MM/dd HH:mm:ss}", objRewardRedemptionDetail.GamingDate);
                                txtRedemptionLocation.Text = objRewardRedemptionDetail.Location;
                                txtOutletID.Text = objRewardRedemptionDetail.OutletId.ToString();
                                txtTransDateTime.Text = string.Format("{0:yyyy/MM/dd HH:mm:ss}", objRewardRedemptionDetail.TransactionDateTime);
                            }
                            break;
                        case "Earning":
                            RewardEarningDetail objRewardEarningDetail = manager.GetRewardEarningDetail(transactionID);
                            if (objRewardEarningDetail != null)
                            {
                                System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchEarningDtlsPopUp", "LaunchEarningDtlsPopUp('Earning Details');", true);
                                txtEarningPlayerID.Text = objRewardEarningDetail.PlayerId;
                                txtEarningAmount.Text = objRewardEarningDetail.Amount.ToString("F2");
                                txtEarningGamingDate.Text = string.Format("{0:yyyy/MM/dd HH:mm:ss}", objRewardEarningDetail.GamingDate);
                                txtEarningTransDateTime.Text = string.Format("{0:yyyy/MM/dd HH:mm:ss}", objRewardEarningDetail.TransactionDateTime);
                                txtRewardsRuleID.Text = objRewardEarningDetail.RewardsRuleId.ToString();
                            }
                            break;
                        case "Adjustment":
                            RewardAdjustmentDetail objRewardAdjustmentDetail = manager.GetRewardAdjustmentDetail(transactionID);
                            if (objRewardAdjustmentDetail != null)
                            {
                                System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAdjustmtDtlsPopUp", "LaunchAdjustmtDtlsPopUp('Balance Adjustment Details');", true);
                                txtUserID.Text = objRewardAdjustmentDetail.UserId;
                                txtAdjustmentAmount.Text = objRewardAdjustmentDetail.Amount.ToString("F2");
                                txtAdjustmentGamingDate.Text = string.Format("{0:yyyy/MM/dd HH:mm:ss}", objRewardAdjustmentDetail.GamingDate);
                                txtAdjustmentLocation.Text = objRewardAdjustmentDetail.Location;
                                txtWorkstation.Text = objRewardAdjustmentDetail.WorkStation;
                                txtAdjustmentTransDateTime.Text = string.Format("{0:yyyy/MM/dd HH:mm:ss}", objRewardAdjustmentDetail.TransactionDateTime);
                            }
                            break;

                        default:
                            break;
                    }

                    System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnViewTransaction_Click", "CorporateRewardsBalanceRundownScreen.aspx.cs", ex.Message);
                System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
        }
        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {
            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAuthorisationPopup');", true);

        }
        protected void btnPopupOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (one.RequirePassword && TxtAuthorisationPwd.Text == string.Empty)
                {
                    lblErrorAuthrazion.Text = "Enter Your Password";
                    HideProgressBar();
                }
                else if (one.RequireReason && ddlReason.SelectedIndex == -1)
                {
                    lblErrorAuthrazion.Text = "Select a Reason";
                    HideProgressBar();
                }
                else if (one.RequireComment && TxtAuthComment.Text == string.Empty)
                {
                    lblErrorAuthrazion.Text = "Enter Your Comment";
                    HideProgressBar();
                }

                else //all values available..proceed with login
                {
                    if (one.RequirePassword || (!one.RequirePassword && TxtAuthorisationPwd.Text != string.Empty))
                    {
                        GetUsers();
                    }
                    else
                    {
                        HideProgressBar();
                        InsertAdjustmentDetails(corpRewardAdjustDetailsInfo);
                        System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAuthorisationPopup');", true);
                    }
                    System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAuthorisationPopup');", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPopupOK_Click", "CorporateRewardsBalanceRundownScreen.aspx.cs", ex.Message);
                HideProgressBar();
            }
        }

        private void HideProgressBar()
        {
            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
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
                    HideProgressBar();
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "3")
                {
                    ViewState["PasswordValidity1"] = "0";
                    HideProgressBar();
                }
                else
                {
                    GetActiveDirectoryUsers(objUserSessionInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUsers", "CorporateRewardsBalanceRundownScreen.aspx.cs", ex.Message);
                HideProgressBar();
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
                            HideProgressBar();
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
                            HideProgressBar();
                        }
                        else
                        {
                            ViewState["PasswordValidity1"] = "2";
                            HideProgressBar();
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "CorporateRewardsBalanceRundownScreen", ex.Message);
                    }
                    #endregion
                }
                else
                {
                    lblError.Text = "Invalid Password";
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "CorporateRewardsBalanceRundownScreen", "Invalid Password");
                    HideProgressBar();
                }
            }
            catch (Exception ex)
            {
                lblErrorAuthrazion.Text = "Invalid Password";
                ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "CorporateRewardsBalanceRundownScreen.aspx.cs", "Invalid Password " + ex.Message);
                HideProgressBar();
            }
            if (_loginSuccess)
            {
                System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAuthorisationPopup');", true);
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                InsertAdjustmentDetails(corpRewardAdjustDetailsInfo);
                FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text, null, objSessionInfo.LoginName, null, null, 0, Convert.ToInt64(HttpContext.Current.Session["DefaultProp"]), OverRideType.AdjustCorporateRewardBalance, objSessionInfo.LoginName, 0, Convert.ToInt64(ddlReason.SelectedValue), null);
                corpRewardAdjustDetailsInfo = null;
                HideProgressBar();
            }
            else
            {
                lblErrorAuthrazion.Text = "Invalid Password";
                ViewState["password1"] = string.Empty;
                HideProgressBar();
            }
        }
        public void DoAuthentication()
        {
            try
            {
                one = dal.GetUC_X_OverrideTypeList((long)OverRideType.AdjustCorporateRewardBalance)[0];
                System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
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
                    System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAuthenticatoinPopUp", "LaunchAuthenticatoinPopUp('Authorization');", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DoAuthentication", "CorporateRewardsBalanceRundownScreen", ex.Message);
            }
        }

        private void BindReason()
        {
            try
            {
                PlayerManager mgr = new PlayerManager();
                DataSet dsReason = mgr.GetOverrideReasons((long)OverRideType.AdjustCorporateRewardBalance);

                if (dsReason != null && dsReason.Tables[0].Rows.Count > 0)
                {
                    ddlReason.DataSource = dsReason;
                    ddlReason.DataBind();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindReason", "CorporateRewardsBalanceRundownScreen", ex.Message);
            }
        }
    }
}