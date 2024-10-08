using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Data.Helper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.NetworkSubnet;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Data2.Helper;
using Container = ATI.Loyalty.Common.Container;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.IdentityModel.Claims;
using System.Windows.Interop;

namespace ATI.Loyalty.WebApp
{
    public partial class Login : System.Web.UI.Page
    {
        #region Private Variables

        private const string APP_VERSION = "AppVersion";
        private const string PASSWORD_VISIBILITY = "PasswordValidity";
        private const string AUTHORIZATION_SESSION_KEY = "password";
        private const string USERNAME = "username";
        private const string AD_DOMAIN_NAME = "ADDomainName";
        private const string AD_DOMAIN_ID = "ADDomainID";
        private const string LOGIN = "login";
        private const string USER_NAME = "UserName";
        private const string DOMAIN = "Domain";
        private const string DOMAINNAME = "DomainName";
        private const string OASIS_LOYALTY = "Oasis Loyalty";
        private const string ASPNETSESSIONID = "ASP.NET_SessionId";

        #endregion Private Variables

        #region Variables

        private long SessionId = 0;
        private string DomainValue = string.Empty;

        #endregion Variables

        #region Page Load

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Request.IsAuthenticated)
            {
                HttpContext.Current.GetOwinContext().Authentication.Challenge();
            }
            if (Request.IsAuthenticated)
            {
                var result = Request.GetOwinContext().Authentication.AuthenticateAsync("cookies").Result;
                //example code to extract id_token using Linq
                var idTokenClaim = result.Properties.Dictionary
                .FirstOrDefault(x => x.Key == "id_token");

                if (idTokenClaim.Value != null)
                {
                    var idToken = idTokenClaim.Value;
                    var handler = new JwtSecurityTokenHandler();
                    var token = handler.ReadJwtToken(idToken);
                }

                //get the user domain, since we don't get the domain from IDS in the claims so splitting it using email.
                var domain = result.Identity.Claims.Where(x => x.Type == "email").FirstOrDefault()?.ToString().Split('@')?[1];

                var accessTokenClaim = result.Properties.Dictionary
                .FirstOrDefault(x => x.Key == "access_token");
                if (accessTokenClaim.Value != null)
                {
                    var accessToken = accessTokenClaim.Value;
                }
                string username = result.Identity.Claims.Where(x => x.Type == "name").FirstOrDefault()?.Value.ToString();
                SetCookies();
                GetUsers(username, result.Identity.Claims, domain);
            }

            // TODO - clean the below old code
            #region old code
            //string reqPage = base.Context.Request.Url.ToString();
            //if (!IsPostBack)
            //{
            //    ViewState[PASSWORD_VISIBILITY] = 0;
            //    Session[AUTHORIZATION_SESSION_KEY] = null;
            //    Session[USERNAME] = null;

            //    #region populate domains

            //    LoginManager objLoginManager = new LoginManager();
            //    try
            //    {
            //        ddlDomain.DataSource = objLoginManager.getADDomains();
            //        ddlDomain.DataTextField = AD_DOMAIN_NAME;
            //        ddlDomain.DataValueField = AD_DOMAIN_ID;
            //        ddlDomain.DataBind();
            //        ddlDomain.Items.Insert(0, "Select Domain");
            //    }
            //    catch (Exception ex)
            //    {
            //        ErrorLoggerDAL.ErrorLog("Page_Load", "Login", ex.Message);
            //    }

            //    #endregion populate domains

            //    #region PUMA VERSION FROM DATABASE

            //    lblVersion.Text = ConfigurationManager.AppSettings[APP_VERSION];

            //    #endregion PUMA VERSION FROM DATABASE

            //    #region Check Cookies

            //    if (Request.Cookies[LOGIN] != null)
            //    {
            //        HttpCookie getCookie = Request.Cookies.Get(LOGIN);
            //        getCookie.Path = Request.ApplicationPath;
            //        getCookie.HttpOnly = true;
            //        Response.Cookies.Add(getCookie);
            //        if (getCookie.Values[USER_NAME] != null && getCookie.Values[DOMAIN] != null)
            //        {
            //            txtUserame.Text = getCookie.Values[USER_NAME].ToString();
            //            DomainValue = getCookie.Values[DOMAIN].ToString();
            //            chkRemember.Checked = true;
            //            ddlDomain.ClearSelection();

            //            if (ddlDomain.Items.FindByValue(Convert.ToString(DomainValue)) != null)
            //            {
            //                ddlDomain.Items.FindByValue(Convert.ToString(DomainValue)).Selected = true;
            //            }
            //        }
            //    }

            //    #endregion Check Cookies

            //    #region clearing session for Session Fixation
            //    ClearSession(true);
            //    #endregion

            //    SetCardArtImageToLogin();
            //}
            #endregion
            ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;
            hidnWaitPeriod.Value = objConfigInfo.MSGEXPPERIOD.ToString();
            lblError.Text = string.Empty;
        }

        #endregion Page Load

        /// <summary>
        /// Handles the Click event of the lnkChangePasswordLinkButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkChangePasswordLinkButton_Click(object sender, EventArgs e)
        {
        }

        #region PopupPasswordExpiry Handling

        /// <summary>
        /// Handles the Click event of the btnYes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnYes_Click(object sender, EventArgs e)
        {
            string Password = string.Empty;
            if (!string.IsNullOrEmpty(Convert.ToString(ViewState[AUTHORIZATION_SESSION_KEY])))
            {
                Password = Convert.ToString(ViewState[AUTHORIZATION_SESSION_KEY]);
                Password = Cryptography.EncryptString(Password);
            }
            // objWebLogger.WebLog(SessionId.ToString(), "Login", "btnSubmit_Click", "", "Prompt for password expiration notice displayed", "User Opted Yes");
            Response.Redirect("ChangePassword.aspx?info=" + Password);
        }

        /// <summary>
        /// Handles the Click event of the btnNo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnNo_Click(object sender, EventArgs e)
        {
            bool redirectflag, _loginSuccess = false;
            try
            {
                LoginManager objLoginManager = new LoginManager();
                string lstrDeviceIP = base.Context.Request.UserHostAddress;

                if (ViewState["LoginSuccess"] != null && Session["lstActiveDirGrpInfo"] != null)
                {
                    redirectflag = LoginSuccess(Convert.ToBoolean(ViewState["LoginSuccess"]), Convert.ToString(ViewState["adsgroup"]), (UserSessionInfo)ViewState["objUserSessionInfo"], Convert.ToString(ViewState["SessionId"]), Convert.ToString(ViewState["LoginName"]), Convert.ToString(ViewState["AdGroupSites"]), (List<ActiveDirectoryGroupInfo>)Session["lstActiveDirGrpInfo"], Convert.ToBoolean(ViewState["GlobalPrivillage"]));
                    UserSessionInfo objUserSessionInfo = (UserSessionInfo)ViewState["objUserSessionInfo"];
                    if (redirectflag)
                    {
                        _loginSuccess = true;

                        long propertyID = 0;
                        try
                        {
                            if (Session["DefaultProp"] != null)
                            {
                                propertyID = Convert.ToInt64(Session["DefaultProp"]);
                            }
                        }
                        catch { }

                        objLoginManager.USP_UC_L_OverrideLog_LoginResult(objUserSessionInfo.Userid, OASIS_LOYALTY, "Successful", propertyID, lstrDeviceIP);

                        ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
                        StaticGlobalInfo.objConfigInfo = objConfigDetailsManager.Get(string.Empty);
                    }
                    else
                    {
                        objLoginManager.USP_UC_L_OverrideLog_LoginResult(objUserSessionInfo.Userid, OASIS_LOYALTY, "Failed", 0, lstrDeviceIP);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ImgbtnNo_Click", "Login", ex.Message);
            }
            finally
            {
                if (_loginSuccess)
                    Response.Redirect("Home.aspx");
            }
        }

        /// <summary>
        /// Handles the Click event of the ImgbtnClose control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ImgbtnClose_Click(object sender, EventArgs e)
        {
        }

        #endregion PopupPasswordExpiry Handling

        #region PopupFirstLogin Handling

        /// <summary>
        /// Handles the Click event of the ImgbtnOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ImgbtnOk_Click(object sender, EventArgs e)
        {
            string Password = string.Empty;
            if (!string.IsNullOrEmpty(Convert.ToString(ViewState[AUTHORIZATION_SESSION_KEY])))
            {
                Password = Convert.ToString(ViewState[AUTHORIZATION_SESSION_KEY]);
                Password = Cryptography.EncryptString(Password);
            }
            Response.Redirect("ChangePassword.aspx?info=" + Password);
        }

        /// <summary>
        /// Handles the Click event of the ImgbtnClose2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ImgbtnClose2_Click(object sender, EventArgs e)
        {
            string Password = string.Empty;
            if (!string.IsNullOrEmpty(Convert.ToString(ViewState[AUTHORIZATION_SESSION_KEY])))
            {
                Password = Convert.ToString(ViewState[AUTHORIZATION_SESSION_KEY]);
                Password = Cryptography.EncryptString(Password);
            }
            Response.Redirect("ChangePassword.aspx?info=" + Password + "&user=" + txtUserame.Text);
        }

        #endregion PopupFirstLogin Handling

        #region UserSession

        /// <summary>
        /// Gets the users.
        /// </summary>
        private void GetUsers()
        {
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            lblError.Text = "";
            bool _loginSuccess = false;
            string adsgroup = null;
            List<string> adGroups = null;
            UserSessionManager objUserSessionManager = new UserSessionManager();
            UserSessionInfo objUserSessionInfo = new UserSessionInfo
            {
                Userid = txtUserame.Text.Trim(),
                UpdatedDate = DateTime.Now,
                UpdatedBy = txtUserame.Text.Trim(),
                LoginDateTime = DateTime.Now,
                LastActivitydatetime = DateTime.Now,
                IPAddress = lstrDeviceIP,
                UserGroups = adsgroup
            };

            try
            {
                if (ViewState[PASSWORD_VISIBILITY] != null && ViewState[PASSWORD_VISIBILITY].ToString() == "1")
                {
                    SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                }
                else if (ViewState[PASSWORD_VISIBILITY] != null && ViewState[PASSWORD_VISIBILITY].ToString() == "2")
                {
                    ViewState[PASSWORD_VISIBILITY] = "0";
                }
                else if (ViewState[PASSWORD_VISIBILITY] != null && ViewState[PASSWORD_VISIBILITY].ToString() == "3")
                {
                    ViewState[PASSWORD_VISIBILITY] = "0";
                }
                else
                {
                    LoginManager objLoginManager = new LoginManager();

                    string result = "Failed";
                    long propertyID = 0;
                    if (GetActiveDirectoryUsers(objUserSessionInfo))
                    {

                        _loginSuccess = true;

                        try
                        {
                            if (Session["DefaultProp"] != null)
                            {
                                propertyID = Convert.ToInt64(Session["DefaultProp"]);
                            }
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog("GetUsers()", "Login", ex.Message);
                        }

                        ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
                        StaticGlobalInfo.objConfigInfo = objConfigDetailsManager.Get(string.Empty);
                        if (Session["ADGroupList"] != null && !string.IsNullOrWhiteSpace(Session["ADGroupList"].ToString()))
                            adGroups = Session["ADGroupList"].ToString().Split(',').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
                        objLoginManager.AddUpdateUserLogin(ddlDomain.SelectedItem.Text, objUserSessionInfo.Userid, adGroups);
                        UserLoginDataStore details = objLoginManager.GetLoginDetails(ddlDomain.SelectedItem.Text, objUserSessionInfo.Userid);
                        Session["LoginUserId"] = details.UserId;
                        Session["LoginUserName"] = objUserSessionInfo.Userid;
                        result = "Successful";
                    }
                    objLoginManager.USP_UC_L_OverrideLog_LoginResult(objUserSessionInfo.Userid, OASIS_LOYALTY, result, propertyID, lstrDeviceIP);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUsers()", "Login", ex.Message);
            }
            finally
            {
                if (_loginSuccess)
                {
                    Response.Redirect("Home.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
            }
        }

        private void GetUsers(string userName, IEnumerable<System.Security.Claims.Claim> claims, string domain)
        {
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            lblError.Text = "";
            bool _loginSuccess = false;
            string adsgroup = null;
            List<string> adGroups = null;
            UserSessionManager objUserSessionManager = new UserSessionManager();
            UserSessionInfo objUserSessionInfo = new UserSessionInfo
            {
                Userid = userName.Trim(),
                UpdatedDate = DateTime.Now,
                UpdatedBy = userName.Trim(),
                LoginDateTime = DateTime.Now,
                LastActivitydatetime = DateTime.Now,
                IPAddress = lstrDeviceIP,
                UserGroups = adsgroup
            };

            try
            {
                LoginManager objLoginManager = new LoginManager();
                string result = "Failed";
                long propertyID = 0;
                if (GetActiveDirectoryUsers(objUserSessionInfo, claims,domain))
                {
                    _loginSuccess = true;

                    try
                    {
                        if (Session["DefaultProp"] != null)
                        {
                            propertyID = Convert.ToInt64(Session["DefaultProp"]);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("GetUsers()", "Login", ex.Message);
                    }

                    ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
                    StaticGlobalInfo.objConfigInfo = objConfigDetailsManager.Get(string.Empty);
                    if (Session["ADGroupList"] != null && !string.IsNullOrWhiteSpace(Session["ADGroupList"].ToString()))
                        adGroups = Session["ADGroupList"].ToString().Split(',').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
                    objLoginManager.AddUpdateUserLogin(ddlDomain.SelectedItem.Text, objUserSessionInfo.Userid, adGroups);
                    UserLoginDataStore details = objLoginManager.GetLoginDetails(ddlDomain.SelectedItem.Text, objUserSessionInfo.Userid);
                    Session["LoginUserId"] = details.UserId;
                    Session["LoginUserName"] = objUserSessionInfo.Userid;
                    result = "Successful";
                }
                    objLoginManager.USP_UC_L_OverrideLog_LoginResult(objUserSessionInfo.Userid, OASIS_LOYALTY, result, propertyID, lstrDeviceIP);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUsers()", "Login", ex.Message);
            }
            finally
            {
                if (_loginSuccess)
                {
                    Response.Redirect("Home.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
            }
        }

        #endregion UserSession

        #region SetCookies

        /// <summary>
        /// Sets the cookies.
        /// </summary>
        private void SetCookies()
        {
            HttpCookie getCookie = Request.Cookies.Get(LOGIN);
            try
            {
                if (chkRemember.Checked)
                {
                    Response.Cookies.Remove(LOGIN);
                    HttpCookie cookie = new HttpCookie(LOGIN)
                    {
                        Expires = DateTime.Now.AddDays(30),
                        HttpOnly = true,
                        Path = Request.ApplicationPath,
                    };
                    Response.Cookies.Add(cookie);
                    if (!String.IsNullOrEmpty(txtUserame.Text) && !String.IsNullOrEmpty(txtPassword.Text))
                    {
                        if (chkRemember.Checked)
                        {
                            cookie.Values.Add(USER_NAME, txtUserame.Text.ToString());
                        }
                        else if (getCookie != null
                            && getCookie.Values[USER_NAME] != null
                            && txtUserame.Text != Convert.ToString(getCookie.Values[USER_NAME]))
                        {
                            cookie.Values.Add(USER_NAME, getCookie.Values[USER_NAME].ToString());
                        }

                        if (chkRemember.Checked)
                        {
                            cookie.Values.Add(DOMAIN, ddlDomain.SelectedValue.ToString());
                            cookie.Values.Add(DOMAINNAME, ddlDomain.SelectedItem.ToString());
                        }
                        else if (getCookie != null
                            && getCookie.Values[DOMAIN] != null
                            && ddlDomain.SelectedValue != getCookie.Values[DOMAIN].ToString())
                        {
                            cookie.Values.Add(DOMAIN, getCookie.Values[DOMAIN].ToString());
                        }
                    }
                }
                else if ((!chkRemember.Checked))
                {
                    Response.Cookies.Remove(LOGIN);
                    HttpCookie cookie = new HttpCookie(LOGIN)
                    {
                        Expires = DateTime.Now.AddDays(-30),
                        HttpOnly = true,
                        Path = Request.ApplicationPath,
                    };
                    Response.Cookies.Add(cookie);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Login", ex.Message);
            }
        }

        #endregion SetCookies

        #region GetActiveDirectoryUsers

        /// <summary>
        /// Gets the active directory users.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        /// <returns></returns>
        private bool GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {

            string adsgroup = null;
            string AdGroupSites = string.Empty;
            string LoginName = string.Empty;
            bool _loginSuccess = false;
            string AdSessionId = string.Empty;
            bool redirectflag = false, _GlobalPrivillage = false;
            List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = null;
            int passwordExpires = 0;

            UserSessionManager objUserSessionManager = new UserSessionManager();
            try
            {
                LoginManager objLoginManager = new LoginManager();
                ConfigDetailsManager objConfigDetailManager = new ConfigDetailsManager();

                #region GET ActiveDirectoryGroups

                //retrieve ADsettings based on configdetailcode
                ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(ddlDomain.SelectedItem.Text);
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, txtUserame.Text.Trim(), txtPassword.Text.Trim()); //GETTING ACTIVE DIRECTORY GROUP INFO

                #endregion GET ActiveDirectoryGroups

                if (lstActiveDirGrpInfo == null)
                {
                    lblError.Text = "You don't have privileges to login";
                    ViewState[AUTHORIZATION_SESSION_KEY] = string.Empty;
                }
                else if (lstActiveDirGrpInfo.Count > 0)
                {
                    for (int i = 0; i < lstActiveDirGrpInfo.Count; i++)
                    {
                        adsgroup += lstActiveDirGrpInfo[i].GroupName;
                        adsgroup += ",";
                    }
                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    AdGroupSites = objAccessControlManager.getSitesforAdGroupAsCSV(string.Empty, adsgroup);
                    Session["AssignedProperties"] = AdGroupSites;
                    Session["ADGroupList"] = adsgroup;
                    ViewState[AUTHORIZATION_SESSION_KEY] = txtPassword.Text.Trim();
                    LoginName = txtUserame.Text.Trim();
                    Session["UserTimezone"] = ClientTimeZone.Value;
                    double timeZoneOffset = 0;
                    Double.TryParse(ClientTimeZone.Value, out timeZoneOffset);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Set Cookies", "setTimezoneCookie();", true);
                    TimeZoneInfo tmZoneInfo = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetTimeZoneFromClientCurrentDateTime(ClientDateTime.Value, -timeZoneOffset);
                    Session["TimeZone"] = tmZoneInfo.StandardName;
                    Session["TimeOffset"] = tmZoneInfo.BaseUtcOffset;

                    ConfigInfo objPropConfigInfo = StaticGlobalInfo.objConfigInfo;
                    passwordExpires = objConfigDetailManager.getPwdExpNotifyPeriod();

                    // PUMA 12 change sep 18
                    DataSet dsProperty = null;

                    try
                    {
                        #region set Global Privilege

                        ///Check Global privilage of the user groups associated with the signed on user
                        ///
                        _GlobalPrivillage = objUserSessionManager.ADGroupValidateGlobal(adsgroup);

                        #endregion set Global Privilege

                        #region Set User Property Access

                        ///Cache the Properties associated with user groups where the signed on user belongs
                        ///

                        dsProperty = objUserSessionManager.ADGroupUserPropertyAccess(adsgroup);
                        long finalDefaultProperty = 0;
                        long adGroupPropertyID = 0;

                        var Properties = from myRow in dsProperty.Tables[0].AsEnumerable() select myRow[0];

                        StringBuilder sb = new StringBuilder();
                        StringBuilder sbDefaultFlag = new StringBuilder();
                        foreach (int value in Properties)
                        {
                            sb.Append(Convert.ToString(value) + ",");
                        }

                        DataView dv = dsProperty.Tables[0].DefaultView;
                        dv.RowFilter = "DefaultFlag = 1";
                        //DataTable dt = dv.Table.DefaultView;
                        try
                        {
                            if (dv.Table.Rows.Count > 0)
                            {
                                adGroupPropertyID = Convert.ToInt64(dv[0][0]);
                            }
                            else
                            {
                                adGroupPropertyID = Convert.ToInt64(dsProperty.Tables[0].Rows[0][0]);
                            }
                        }
                        catch
                        {
                            adGroupPropertyID = 1; // Handle bad scenario
                        }

                        #region Network Subnet Management

                        bool isRestrictedTransaction;
                        finalDefaultProperty = this.DecideDefaultProperty(adGroupPropertyID, out isRestrictedTransaction);
                        Session["DefaultProp"] = finalDefaultProperty.ToString();
                        Session[GlobalConstants.IsRestrictedPermission] = isRestrictedTransaction;

                        if (Session["DefaultProp"] != null)
                        {
                            objPropConfigInfo = GetConfigInfoByProp(objPropConfigInfo, Convert.ToInt64(Session["DefaultProp"]));
                        }

                        #endregion Network Subnet Management

                        Session["LoginProperties"] = sb;
                        Session["OffsetByProperty"] = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyOffset(Convert.ToInt64(Session["DefaultProp"]));
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "set Global Privileg", ex.Message);
                    }
                    if (dsProperty != null && dsProperty.Tables[0] != null && dsProperty.Tables[0].Rows.Count == 0)
                    {
                        // puma message.
                        string Msg = "User Access Not Permitted";
                        lblError.Text = Msg.ToString();
                        //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Adjust Player Tier", "PumaMessage('" + Msg + "', 'a');", true);
                        _loginSuccess = false;
                        return false;
                    }

                    #endregion Set User Property Access

                    // PUMA 12 change sep 18

                    #region Check Password Expiration

                    if (passwordExpires > 0)
                    {
                        try
                        {
                            if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                            {
                                ViewState[PASSWORD_VISIBILITY] = "3";
                                Session["PasswordChgMsg"] = "You are required to change your password at first logon";
                                string Message = "You are required to change your password at first log on";
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
                                //Response.Redirect("ChangePasswordExt.aspx");
                                //objWebLogger.WebLog(string.Empty, "Login", "btnSubmit_Click", "", "User should change password in next login status:", "True");
                            }
                            else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0) && (lstActiveDirGrpInfo[0].PWDExpInDays) <= passwordExpires)
                            {
                                //objWebLogger.WebLog(SessionId.ToString(), "Login", "btnSubmit_Click", "Login Success", "ADLogin with userid=" + txtUserame.Text.Trim() + " and password=*****", "Password Expire Message");
                                // objWebLogger.WebLog(SessionId.ToString(), "Login", "btnSubmit_Click", "Login Success", "Groups Retrieved=" + adsgroup, "Your password will expire in  " + lstActiveDirGrpInfo[0].PWDExpInDays + " days");
                                string Message = "The password will expire in " + lstActiveDirGrpInfo[0].PWDExpInDays + " days. Do you want to change?";
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                                ViewState[PASSWORD_VISIBILITY] = "1";

                                objUserSessionInfo.UserGroups = adsgroup;
                                SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);

                                LoginName = txtUserame.Text.Trim();
                                ViewState[AUTHORIZATION_SESSION_KEY] = txtPassword.Text.Trim();
                                AdSessionId = Convert.ToString(SessionId);

                                ViewState["SessionId"] = AdSessionId;
                                ViewState["LoginName"] = LoginName;
                                ViewState["AdGroupSites"] = AdGroupSites;
                                ViewState["adsgroup"] = adsgroup;
                                ViewState["objUserSessionInfo"] = objUserSessionInfo;
                                Session["currentpassword"] = txtPassword.Text.Trim();
                                Session["lstActiveDirGrpInfo"] = lstActiveDirGrpInfo;
                                Session[USERNAME] = LoginName;
                                ViewState["GlobalPrivillage"] = _GlobalPrivillage;
                                ViewState["LoginSuccess"] = true;
                            }
                            else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge) || (lstActiveDirGrpInfo[0].PWDExpInDays) > passwordExpires)
                            {
                                _loginSuccess = true;
                                Session[USERNAME] = txtUserame.Text;
                                Session["currentpassword"] = txtPassword.Text.Trim();
                            }
                            else
                            {
                                ViewState[PASSWORD_VISIBILITY] = "2";
                                Session["currentpassword"] = "";
                                lblError.Text = "The password has expired. Please contact to IT.";
                                ViewState[AUTHORIZATION_SESSION_KEY] = string.Empty;
                                //string Message = "Your password has expired. Do you wish to change?"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                            }
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Login", ex.Message);
                        }
                    }
                    else
                    {
                        try
                        {
                            if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                            {
                                ViewState[PASSWORD_VISIBILITY] = "3";
                                Session["PasswordChgMsg"] = "You are required to change your password at first logon";
                                string Message = "You are required to change your password at first log on"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
                                //Response.Redirect("ChangePasswordExt.aspx");
                                //objWebLogger.WebLog(string.Empty, "Login", "btnSubmit_Click", "", "User should change password in next login status:", "True");
                            }
                            else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge) || (lstActiveDirGrpInfo[0].PWDExpInDays) > passwordExpires)
                            {
                                _loginSuccess = true;
                                Session[USERNAME] = txtUserame.Text;
                                Session["currentpassword"] = txtPassword.Text.Trim();
                            }
                            else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0) && (lstActiveDirGrpInfo[0].PWDExpInDays) <= passwordExpires)
                            {
                                //objWebLogger.WebLog(SessionId.ToString(), "Login", "btnSubmit_Click", "Login Success", "ADLogin with userid=" + txtUserame.Text.Trim() + " and password=*****", "Password Expire Message");
                                //objWebLogger.WebLog(SessionId.ToString(), "Login", "btnSubmit_Click", "Login Success", "Groups Retrieved=" + adsgroup, "Your password will expire in  " + lstActiveDirGrpInfo[0].PWDExpInDays + " days");
                                //string Message = "Your password will expire in  " + lstActiveDirGrpInfo[0].PWDExpInDays + " days. Do you wish to change?";
                                //ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                                ViewState[PASSWORD_VISIBILITY] = "1";

                                objUserSessionInfo.UserGroups = adsgroup;
                                SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);

                                LoginName = txtUserame.Text.Trim();
                                ViewState[AUTHORIZATION_SESSION_KEY] = txtPassword.Text.Trim();
                                AdSessionId = Convert.ToString(SessionId);

                                ViewState["SessionId"] = AdSessionId;
                                ViewState["LoginName"] = LoginName;
                                ViewState["AdGroupSites"] = AdGroupSites;
                                ViewState["adsgroup"] = adsgroup;
                                Session["currentpassword"] = txtPassword.Text.Trim();
                                _loginSuccess = true;
                            }
                            else
                            {
                                ViewState[PASSWORD_VISIBILITY] = "2";
                                Session["currentpassword"] = "";
                                lblError.Text = "The password has expired. Please contact to IT.";
                                ViewState[AUTHORIZATION_SESSION_KEY] = string.Empty;
                                //string Message = "Your password has expired. Do you wish to change?"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                            }
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Login", ex.Message);
                        }
                    }

                    #endregion Check Password Expiration
                }
                else
                {
                    lblError.Text = "Invalid User ID or Password";
                    ViewState[AUTHORIZATION_SESSION_KEY] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Login", "Invalid Username or Password");
                    //objWebLogger.WebLog(string.Empty, "Login", "btnSubmit_Click", "Login Failure", "ADLogin with userid=" + txtUserame.Text.Trim() + " and password=*****", "Failure");
                }
            }
            catch (Exception ex)
            {
                //Response.Write("Error occured : " + ex.Message);
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Login", ex.Message);
                lblError.Text = "Invalid User ID or Password";
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Login", "Invalid Username or Password");
                //objWebLogger.WebLog(string.Empty, "Login", "btnSubmit_Click", "Login Failure", "ADLogin with userid=" + txtUserame.Text.Trim() + " and password=*****", "Failure");
            }
            try
            {
                redirectflag = LoginSuccess(_loginSuccess, adsgroup, objUserSessionInfo, AdSessionId, LoginName, AdGroupSites, lstActiveDirGrpInfo, _GlobalPrivillage);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "Login", ex.Message);
            }

            return redirectflag;
        }

        private long DecideDefaultProperty(long adGroupPropertyID, out bool isRestrictTransaction)
        {
            long finalPropertyID = 0;
            long subnetPropertyID = 0;
            isRestrictTransaction = false;
            bool isValidIP = this.ValidateIPAddress(out subnetPropertyID);
            IConfigurationBLL configBll = new ConfigurationBLL();
            NetworkSubnetBLL networkSubnetBll = new NetworkSubnetBLL(configBll);
            finalPropertyID = networkSubnetBll.DecideDefaultProperty(adGroupPropertyID, subnetPropertyID, isValidIP, out isRestrictTransaction);
            return finalPropertyID;
        }

        /// <summary>
        /// Logins the success.
        /// </summary>
        /// <param name="loginSuccess">if set to <c>true</c> [login success].</param>
        /// <param name="adsgroup">The adsgroup.</param>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        /// <param name="AdSessionId">The ad session identifier.</param>
        /// <param name="LoginName">Name of the login.</param>
        /// <param name="AdGroupSites">The ad group sites.</param>
        /// <param name="lstActiveDirGrpInfo">The LST active dir GRP information.</param>
        /// <param name="_GlobalPrivillage">if set to <c>true</c> [global privillage].</param>
        /// <returns></returns>
        private bool LoginSuccess(bool loginSuccess, string adsgroup, UserSessionInfo objUserSessionInfo, string AdSessionId, string LoginName, string AdGroupSites, List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo, bool _GlobalPrivillage,string domain = null)
        {
            bool redirectflag = false;
            if (loginSuccess)
            {
                UserSessionManager objUserSessionManager = new UserSessionManager();
                objUserSessionInfo.UserGroups = adsgroup;
                SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);

                LoginName = txtUserame.Text.Trim();
                ViewState[AUTHORIZATION_SESSION_KEY] = txtPassword.Text.Trim();
                AdSessionId = Convert.ToString(SessionId);

                ViewState["SessionId"] = AdSessionId;
                ViewState["LoginName"] = LoginName;
                ViewState["AdGroupSites"] = AdGroupSites;
                ViewState["adsgroup"] = adsgroup;

                //objWebLogger.WebLog(SessionId.ToString(), "Login", "btnSubmit_Click", "Login Success", "ADLogin with userid=" + txtUserame.Text.Trim() + " and password=*****", "Success");
                //objWebLogger.WebLog(SessionId.ToString(), "Login", "btnSubmit_Click", "Login Success", "Groups Retrieved=" + adsgroup, "Success");
                //objWebLogger.WebLog(SessionId.ToString(), "Login", "btnSubmit_Click", "Login Success", "", "Redirected to Home page");

                try
                {
                    GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
                    GroupPermissionInfo ObjGroupPermission = null;
                    //If Restricted Permission is true then =>Disable the permission for player enrollment and financial transactions.
                    ObjGroupPermission = objGroupPermissionManager.GetFilteredGroupPermissions(adsgroup, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                    if (ObjGroupPermission != null)
                    {
                        Session["GROUPPERMISSIONS"] = ObjGroupPermission;
                        CreateUserSession(AdSessionId, LoginName, AdGroupSites, adsgroup, DOMAIN, _GlobalPrivillage, lstActiveDirGrpInfo);
                        redirectflag = true;
                    }
                    else
                    {
                        lblError.Text = "You don't have privileges to login";
                        ViewState[AUTHORIZATION_SESSION_KEY] = string.Empty;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("LoginSuccess", "Login", ex.Message);
                }
            }
            return redirectflag;
        }

        #endregion GetActiveDirectoryUsers

        #region CreateUserSession

        /// <summary>
        /// Creates the user session.
        /// </summary>
        /// <param name="AdSessionId">The ad session identifier.</param>
        /// <param name="LoginName">Name of the login.</param>
        /// <param name="AdGroupSites">The ad group sites.</param>
        /// <param name="adsgroup">The adsgroup.</param>
        /// <param name="ADGroupName">Name of the ad group.</param>
        /// <param name="_GlobalPrivillage">if set to <c>true</c> [global privillage].</param>
        /// <param name="_lstActiveDirGrpInfo">The LST active dir GRP information.</param>
        private void CreateUserSession(string AdSessionId, string LoginName, string AdGroupSites, string adsgroup, string ADGroupName,
            bool _GlobalPrivillage, List<ActiveDirectoryGroupInfo> _lstActiveDirGrpInfo)
        {
            SessionInfo objSessionInfo = new SessionInfo();
            objSessionInfo.SessionId = AdSessionId;
            objSessionInfo.LoginName = LoginName;
            objSessionInfo.ADGroupSites = AdGroupSites;
            objSessionInfo.ADGroups = adsgroup;
            objSessionInfo.ADGroupName = ADGroupName;
            objSessionInfo.GlobalPrivilege = _GlobalPrivillage;
            objSessionInfo.lstActiveDirGrpInfo = _lstActiveDirGrpInfo;
            Session["UserSessionData"] = objSessionInfo;
        }

        #endregion CreateUserSession

        #region CheckBoxCheckedChanged

        /// <summary>
        /// Handles the CheckedChanged event of the chkRememberUserId control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkRememberUserId_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRememberUserId.Checked)
            {
            }
            else
                if (!chkRememberUserId.Checked)
            {
                //Response.Cookies["UserName"].Expires = DateTime.Now;
                //HttpContext.Current.Response.Cookies.Remove("login");
            }
        }

        /// <summary>
        /// Handles the CheckedChanged event of the ChkRememberDomain control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ChkRememberDomain_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRememberUserId.Checked)
            {
            }
            else
                if (!chkRememberUserId.Checked)
            {
                //Response.Cookies["Domain"].Expires = DateTime.Now;
                // HttpContext.Current.Response.Cookies.Remove("login");
            }
        }

        protected void chkRemember_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkRemember.Checked)
            {
                Response.Cookies["UserName"].Expires = DateTime.Now;
                HttpContext.Current.Response.Cookies.Remove("login");
                Response.Cookies["Domain"].Expires = DateTime.Now;
                HttpContext.Current.Response.Cookies.Remove("login");
            }
        }

        #endregion CheckBoxCheckedChanged

        #region SUBMIT BUTTON CLICK

        /// <summary>
        /// Handles the Click event of the btnSubmit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //check whether all values are input
            if (txtUserame.Text == string.Empty)
            {
                lblError.Text = "Enter the  User ID";
            }
            else if (txtPassword.Text == string.Empty)
            {
                lblError.Text = "Enter Your Password";
            }
            else if (ddlDomain.SelectedIndex == 0)
            {
                lblError.Text = "Please select the Domain";
            }
            else //all values available..proceed with login
            {
                SetCookies();
                GetUsers();
            }
        }

        #endregion SUBMIT BUTTON CLICK

        #region Visitor IP Address

        private short[] GetVisitorIpAddressOctets()
        {
            string strIPAddress = string.Empty;

            short[] ipAddressOctets = new short[3];
            try
            {
                strIPAddress = Request.UserHostAddress;//Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

                if (string.IsNullOrEmpty(strIPAddress)) //may be the HTTP_X_FORWARDED_FOR is null
                {
                    strIPAddress = Request.ServerVariables["REMOTE_ADDR"];//we can use REMOTE_ADDR
                }
                if (strIPAddress == "::1")
                {
                    strIPAddress = "127.0.0.1";
                }

                Session["VisitorIPAddress"] = strIPAddress;

                strIPAddress = strIPAddress.Substring(0, strIPAddress.LastIndexOf("."));

                ipAddressOctets = strIPAddress.Split('.').Select(short.Parse).ToArray();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetVisitorIpAddress", "Login.aspx.cs", ex.Message);
            }
            return ipAddressOctets;
        }

        private bool ValidateIPAddress(out long propertyID)
        {
            propertyID = 0;
            bool isInRange = false;

            short[] ipAddressOctets = GetVisitorIpAddressOctets();
            //Get Property Network SubnetConfig
            IConfigurationBLL configBll = new ConfigurationBLL();
            List<PropertyNetworkSubnetConfig> lstPropertyNetworkSubnetConfig = configBll.GetAllPropertyNetworkSubnetConfig();

            foreach (var item in lstPropertyNetworkSubnetConfig)
            {
                int FromOctet1 = Convert.ToInt16(item.FromOctet1);
                int FromOctet2 = Convert.ToInt16(item.FromOctet2);
                int FromOctet3 = Convert.ToInt16(item.FromOctet3);

                int ToOctet1 = Convert.ToInt16(item.ToOctet1);
                int ToOctet2 = Convert.ToInt16(item.ToOctet2);
                int ToOctet3 = Convert.ToInt16(item.ToOctet3);

                if ((ipAddressOctets[0] >= FromOctet1 && ipAddressOctets[0] <= ToOctet1)
                    && (ipAddressOctets[1] >= FromOctet2 && ipAddressOctets[1] <= ToOctet2)
                    && (ipAddressOctets[2] >= FromOctet3 && ipAddressOctets[2] <= ToOctet3))
                {
                    propertyID = Convert.ToInt64(item.PropertyID);
                    isInRange = true;
                    break;
                }
            }
            return isInRange;
        }

        #endregion Visitor IP Address

        #region Prop Info

        private ConfigInfo GetConfigInfoByProp(ConfigInfo objConfigInfo, long propertyID)
        {
            try
            {
                ConfigDetailsManager objPropConfig = new ConfigDetailsManager();
                ConfigInfo objPropConfigInfoDtl = objPropConfig.GetConfigPropertyDetails(propertyID);
                ConfigInfo objPropConfigInfo = StaticGlobalInfo.objConfigInfo;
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

                    if (objPropConfigInfoDtl.REWARDSACTIVE != null)
                        objPropConfigInfo.REWARDSACTIVE = objPropConfigInfoDtl.REWARDSACTIVE;

                    Session["CofigInfo"] = objPropConfigInfo;
                    //ErrorLoggerDAL.ErrorLog("Session refreshing in Login.aspx", "Property Id and App Time Out", Convert.ToString(Context.Session["DefaultProp"]) + "-" + objPropConfigInfoDtl.AppTimeOut.ToString());
                    objConfigInfo = objPropConfigInfoDtl;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigInfoByProp", "Login.aspx.cs", ex.Message);
            }
            return objConfigInfo;
        }

        #endregion Prop Info

        #region Card Art Image

        private void SetCardArtImageToLogin()
        {
            string fileName = string.Empty;

            //When No images
            dvCardArt.Visible = false;
            dvLoginBox.Attributes.Remove("style");
            dvLoginBox.Attributes.Add("style", "margin-left:100px;");

            //Not Exist Directory
            var imageFilePath = Server.MapPath(AppConstants.CardArtImagePath);
            if (!Directory.Exists(imageFilePath))
                return;

            //Get All files from folder and read
            var filesInfolder = Directory.GetFiles(imageFilePath);

            //when images are more than default 
            if (filesInfolder.Length > 1)
            {
                fileName = Path.GetFileName(filesInfolder.FirstOrDefault(x => !(new FileInfo(x)).FullName.Contains(AppConstants.DefaultImageName)));
            }
            else if (filesInfolder.Length.Equals(1))
            {
                //Default Image Name
                fileName = Path.GetFileName(filesInfolder.FirstOrDefault(x => (new FileInfo(x)).FullName.Contains(AppConstants.DefaultImageName)));
            }

            if (!string.IsNullOrEmpty(fileName))
            {
                //Set Image to control
                dvCardArt.Visible = true;
                dvLoginBox.Attributes.Remove("style");
                dvLoginBox.Attributes.Add("style", "margin-left:40px!important;margin-top:60px!important;");
                byte[] imageArray = System.IO.File.ReadAllBytes(Server.MapPath($"{AppConstants.CardArtImagePath}{fileName}"));
                string base64ImageRepresentation = Convert.ToBase64String(imageArray);
                imgLgnCardArt.ImageUrl = "data:image/jpeg;base64," + base64ImageRepresentation;
            }
        }

        #endregion

        #region Clearing session for avoiding session fixation vulnerability 
        private void ClearSession(bool clearSession = false)
        {
            if (clearSession)
            {
                Session.Clear();
                Session.Abandon();
                Session.RemoveAll();
            }
            if (Request.Cookies[ASPNETSESSIONID] != null)
            {
                Response.Cookies[ASPNETSESSIONID].Value = string.Empty;
                Response.Cookies[ASPNETSESSIONID].Expires = DateTime.Now.AddMonths(-20);
            }
        }
        #endregion

        private void IDSLogin()
        {
            var result = Context.GetOwinContext().Authentication.AuthenticateAsync("cookies").Result;

            //example code to get claims from code behind
            ClaimsPrincipal cp = Page.User as ClaimsPrincipal;

            //((System.Security.Claims.ClaimsPrincipal)User).Claims)

            var claims = cp.Claims.ToList();

            //            grdClaims.DataSource = cp.Claims.ToList();
            var identityClaims = result.Identity.Claims;

            //example code to extract access_token using Linq
            var accessTokenClaim = result.Properties.Dictionary
            .FirstOrDefault(x => x.Key == "access_token");
            if (accessTokenClaim.Value != null)
            {
                var accessToken = accessTokenClaim.Value;
            }


            //example code to extract id_token using Linq
            var idTokenClaim = result.Properties.Dictionary
            .FirstOrDefault(x => x.Key == "id_token");

            if (idTokenClaim.Value != null)
            {
                var idToken = idTokenClaim.Value;
                var handler = new JwtSecurityTokenHandler();
                var token = handler.ReadJwtToken(idToken);
            }
            Response.Cookies.Add(new HttpCookie("IDSToken")
            {
                Domain = "",
                HttpOnly = true,
                Secure = true,
                Value = "abcdef"
            });


        }
        public string GroupPrefix { get; set; }
        private List<string> GroupPrefixes
        {
            get
            {
                List<string> list = new List<string>();
                string[] array = GroupPrefix.Split(',');
                foreach (string text in array)
                {
                    if (!string.IsNullOrEmpty(text))
                    {
                        if (text.Contains("*"))
                        {
                            list.Add(text);
                        }
                        else
                        {
                            list.Add(text + "*");
                        }
                    }
                }

                return list;
            }
        }

        private List<ActiveDirectoryGroupInfo> GetActiveDirectoryGroupsFromOAuth(IEnumerable<System.Security.Claims.Claim> claims, string domain)
        {
            LoginManager objLoginManager = new LoginManager();
            ConfigDetailsManager objConfigDetailManager = new ConfigDetailsManager();

            ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(domain);
            GroupPrefix = objConfigDetails.ADGroupFilter;

            List<ActiveDirectoryGroupInfo> lstActiveDirectoryGroups = new List<ActiveDirectoryGroupInfo>();
            var idClaims = claims.Where(x => x.Type == "role")?.Select(x => x.Value);
            //below is the same logic to get the group names from AD in earlier version.
            foreach (string groupNameFromClaims in idClaims)
            {
                GroupPrefixes.ForEach(delegate (string X)
                {
                    if ((X.StartsWith("*") && groupNameFromClaims.EndsWith(X.Replace("*", ""), StringComparison.CurrentCultureIgnoreCase)) || (X.EndsWith("*") && groupNameFromClaims.StartsWith(X.Replace("*", ""), StringComparison.CurrentCultureIgnoreCase)) || (X.StartsWith("*") && X.EndsWith("*")))
                    {
                        lstActiveDirectoryGroups.Add(new ActiveDirectoryGroupInfo { GroupName = groupNameFromClaims });
                    }
                });
            }
            return lstActiveDirectoryGroups;
        }


        /// <summary>
        /// Gets the active directory users.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        /// <returns></returns>
        private bool GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo, IEnumerable<System.Security.Claims.Claim> claims, string domain)
        {

            string adsgroup = null;
            string AdGroupSites = string.Empty;
            string LoginName = string.Empty;
            bool _loginSuccess = false;
            string AdSessionId = string.Empty;
            bool redirectflag = false, _GlobalPrivillage = false;
            List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = null;
            int passwordExpires = 0;

            UserSessionManager objUserSessionManager = new UserSessionManager();
            try
            {
                LoginManager objLoginManager = new LoginManager();
                ConfigDetailsManager objConfigDetailManager = new ConfigDetailsManager();

                #region GET ActiveDirectoryGroups

                lstActiveDirGrpInfo = GetActiveDirectoryGroupsFromOAuth(claims, domain); //GETTING ACTIVE DIRECTORY GROUP INFO
                
                #endregion GET ActiveDirectoryGroups

                if (lstActiveDirGrpInfo == null)
                {
                    lblError.Text = "You don't have privileges to login";
                    ViewState[AUTHORIZATION_SESSION_KEY] = string.Empty;
                }
                else if (lstActiveDirGrpInfo.Count > 0)
                {
                    for (int i = 0; i < lstActiveDirGrpInfo.Count; i++)
                    {
                        adsgroup += lstActiveDirGrpInfo[i].GroupName;
                        adsgroup += ",";
                    }
                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    AdGroupSites = objAccessControlManager.getSitesforAdGroupAsCSV(string.Empty, adsgroup);
                    Session["AssignedProperties"] = AdGroupSites;
                    Session["ADGroupList"] = adsgroup;
                    ViewState[AUTHORIZATION_SESSION_KEY] = txtPassword.Text.Trim();
                    LoginName = objUserSessionInfo.Userid.Trim();
                    //TODO - This code is not working on pageload it works after page is loaded. need to check this.

                    //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Set Cookies", "setTimezoneCookie();", false);
                    //Session["UserTimezone"] = ClientTimeZone.Value;
                    //double timeZoneOffset = 0;
                    //Double.TryParse(ClientTimeZone.Value, out timeZoneOffset);
                    //TimeZoneInfo tmZoneInfo = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetTimeZoneFromClientCurrentDateTime(ClientDateTime.Value, -timeZoneOffset);
                    //Session["TimeZone"] = tmZoneInfo.StandardName;
                    //Session["TimeOffset"] = tmZoneInfo.BaseUtcOffset;

                    ConfigInfo objPropConfigInfo = StaticGlobalInfo.objConfigInfo;
                    passwordExpires = objConfigDetailManager.getPwdExpNotifyPeriod();

                    // PUMA 12 change sep 18
                    DataSet dsProperty = null;

                    try
                    {
                        #region set Global Privilege

                        ///Check Global privilage of the user groups associated with the signed on user
                        ///
                        _GlobalPrivillage = objUserSessionManager.ADGroupValidateGlobal(adsgroup);

                        #endregion set Global Privilege

                        #region Set User Property Access

                        ///Cache the Properties associated with user groups where the signed on user belongs
                        ///

                        dsProperty = objUserSessionManager.ADGroupUserPropertyAccess(adsgroup);
                        long finalDefaultProperty = 0;
                        long adGroupPropertyID = 0;

                        var Properties = from myRow in dsProperty.Tables[0].AsEnumerable() select myRow[0];

                        StringBuilder sb = new StringBuilder();
                        StringBuilder sbDefaultFlag = new StringBuilder();
                        foreach (int value in Properties)
                        {
                            sb.Append(Convert.ToString(value) + ",");
                        }

                        DataView dv = dsProperty.Tables[0].DefaultView;
                        dv.RowFilter = "DefaultFlag = 1";
                        //DataTable dt = dv.Table.DefaultView;
                        try
                        {
                            if (dv.Table.Rows.Count > 0)
                            {
                                adGroupPropertyID = Convert.ToInt64(dv[0][0]);
                            }
                            else
                            {
                                adGroupPropertyID = Convert.ToInt64(dsProperty.Tables[0].Rows[0][0]);
                            }
                        }
                        catch
                        {
                            adGroupPropertyID = 1; // Handle bad scenario
                        }

                        #region Network Subnet Management

                        bool isRestrictedTransaction;
                        finalDefaultProperty = this.DecideDefaultProperty(adGroupPropertyID, out isRestrictedTransaction);
                        Session["DefaultProp"] = finalDefaultProperty.ToString();
                        Session[GlobalConstants.IsRestrictedPermission] = isRestrictedTransaction;

                        if (Session["DefaultProp"] != null)
                        {
                            objPropConfigInfo = GetConfigInfoByProp(objPropConfigInfo, Convert.ToInt64(Session["DefaultProp"]));
                        }

                        #endregion Network Subnet Management

                        Session["LoginProperties"] = sb;
                        Session["OffsetByProperty"] = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyOffset(Convert.ToInt64(Session["DefaultProp"]));
                        _loginSuccess = true;
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "set Global Privileg", ex.Message);
                    }
                    if (dsProperty != null && dsProperty.Tables[0] != null && dsProperty.Tables[0].Rows.Count == 0)
                    {
                        // puma message.
                        string Msg = "User Access Not Permitted";
                        lblError.Text = Msg.ToString();
                        //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Adjust Player Tier", "PumaMessage('" + Msg + "', 'a');", true);
                        _loginSuccess = false;
                        return false;
                    }

                    #endregion Set User Property Access

                    // PUMA 12 change sep 18

                    #region Check Password Expiration

                    //if (passwordExpires > 0)
                    //{
                    //    try
                    //    {
                    //        if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                    //        {
                    //            ViewState[PASSWORD_VISIBILITY] = "3";
                    //            Session["PasswordChgMsg"] = "You are required to change your password at first logon";
                    //            string Message = "You are required to change your password at first log on";
                    //            ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
                    //            //Response.Redirect("ChangePasswordExt.aspx");
                    //            //objWebLogger.WebLog(string.Empty, "Login", "btnSubmit_Click", "", "User should change password in next login status:", "True");
                    //        }
                    //        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0) && (lstActiveDirGrpInfo[0].PWDExpInDays) <= passwordExpires)
                    //        {
                    //            //objWebLogger.WebLog(SessionId.ToString(), "Login", "btnSubmit_Click", "Login Success", "ADLogin with userid=" + txtUserame.Text.Trim() + " and password=*****", "Password Expire Message");
                    //            // objWebLogger.WebLog(SessionId.ToString(), "Login", "btnSubmit_Click", "Login Success", "Groups Retrieved=" + adsgroup, "Your password will expire in  " + lstActiveDirGrpInfo[0].PWDExpInDays + " days");
                    //            string Message = "The password will expire in " + lstActiveDirGrpInfo[0].PWDExpInDays + " days. Do you want to change?";
                    //            ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                    //            ViewState[PASSWORD_VISIBILITY] = "1";

                    //            objUserSessionInfo.UserGroups = adsgroup;
                    //            SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);

                    //            LoginName = txtUserame.Text.Trim();
                    //            ViewState[AUTHORIZATION_SESSION_KEY] = txtPassword.Text.Trim();
                    //            AdSessionId = Convert.ToString(SessionId);

                    //            ViewState["SessionId"] = AdSessionId;
                    //            ViewState["LoginName"] = LoginName;
                    //            ViewState["AdGroupSites"] = AdGroupSites;
                    //            ViewState["adsgroup"] = adsgroup;
                    //            ViewState["objUserSessionInfo"] = objUserSessionInfo;
                    //            Session["currentpassword"] = txtPassword.Text.Trim();
                    //            Session["lstActiveDirGrpInfo"] = lstActiveDirGrpInfo;
                    //            Session[USERNAME] = LoginName;
                    //            ViewState["GlobalPrivillage"] = _GlobalPrivillage;
                    //            ViewState["LoginSuccess"] = true;
                    //        }
                    //        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge) || (lstActiveDirGrpInfo[0].PWDExpInDays) > passwordExpires)
                    //        {
                    //            _loginSuccess = true;
                    //            Session[USERNAME] = txtUserame.Text;
                    //            Session["currentpassword"] = txtPassword.Text.Trim();
                    //        }
                    //        else
                    //        {
                    //            ViewState[PASSWORD_VISIBILITY] = "2";
                    //            Session["currentpassword"] = "";
                    //            lblError.Text = "The password has expired. Please contact to IT.";
                    //            ViewState[AUTHORIZATION_SESSION_KEY] = string.Empty;
                    //            //string Message = "Your password has expired. Do you wish to change?"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                    //        }
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Login", ex.Message);
                    //    }
                    //}
                    //else
                    //{
                    //    try
                    //    {
                    //        if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                    //        {
                    //            ViewState[PASSWORD_VISIBILITY] = "3";
                    //            Session["PasswordChgMsg"] = "You are required to change your password at first logon";
                    //            string Message = "You are required to change your password at first log on"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
                    //            //Response.Redirect("ChangePasswordExt.aspx");
                    //            //objWebLogger.WebLog(string.Empty, "Login", "btnSubmit_Click", "", "User should change password in next login status:", "True");
                    //        }
                    //        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge) || (lstActiveDirGrpInfo[0].PWDExpInDays) > passwordExpires)
                    //        {
                    //            _loginSuccess = true;
                    //            Session[USERNAME] = txtUserame.Text;
                    //            Session["currentpassword"] = txtPassword.Text.Trim();
                    //        }
                    //        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0) && (lstActiveDirGrpInfo[0].PWDExpInDays) <= passwordExpires)
                    //        {
                    //            //objWebLogger.WebLog(SessionId.ToString(), "Login", "btnSubmit_Click", "Login Success", "ADLogin with userid=" + txtUserame.Text.Trim() + " and password=*****", "Password Expire Message");
                    //            //objWebLogger.WebLog(SessionId.ToString(), "Login", "btnSubmit_Click", "Login Success", "Groups Retrieved=" + adsgroup, "Your password will expire in  " + lstActiveDirGrpInfo[0].PWDExpInDays + " days");
                    //            //string Message = "Your password will expire in  " + lstActiveDirGrpInfo[0].PWDExpInDays + " days. Do you wish to change?";
                    //            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                    //            ViewState[PASSWORD_VISIBILITY] = "1";

                    //            objUserSessionInfo.UserGroups = adsgroup;
                    //            SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);

                    //            LoginName = txtUserame.Text.Trim();
                    //            ViewState[AUTHORIZATION_SESSION_KEY] = txtPassword.Text.Trim();
                    //            AdSessionId = Convert.ToString(SessionId);

                    //            ViewState["SessionId"] = AdSessionId;
                    //            ViewState["LoginName"] = LoginName;
                    //            ViewState["AdGroupSites"] = AdGroupSites;
                    //            ViewState["adsgroup"] = adsgroup;
                    //            Session["currentpassword"] = txtPassword.Text.Trim();
                    //            _loginSuccess = true;
                    //        }
                    //        else
                    //        {
                    //            ViewState[PASSWORD_VISIBILITY] = "2";
                    //            Session["currentpassword"] = "";
                    //            lblError.Text = "The password has expired. Please contact to IT.";
                    //            ViewState[AUTHORIZATION_SESSION_KEY] = string.Empty;
                    //            //string Message = "Your password has expired. Do you wish to change?"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                    //        }
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Login", ex.Message);
                    //    }
                    //}

                    #endregion Check Password Expiration
                }
                else
                {
                    lblError.Text = "Invalid User ID or Password";
                    ViewState[AUTHORIZATION_SESSION_KEY] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Login", "Invalid Username or Password");
                    //objWebLogger.WebLog(string.Empty, "Login", "btnSubmit_Click", "Login Failure", "ADLogin with userid=" + txtUserame.Text.Trim() + " and password=*****", "Failure");
                }
            }
            catch (Exception ex)
            {
                //Response.Write("Error occured : " + ex.Message);
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Login", ex.Message);
                lblError.Text = "Invalid User ID or Password";
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Login", "Invalid Username or Password");
                //objWebLogger.WebLog(string.Empty, "Login", "btnSubmit_Click", "Login Failure", "ADLogin with userid=" + txtUserame.Text.Trim() + " and password=*****", "Failure");
            }
            try
            {
                redirectflag = LoginSuccess(_loginSuccess, adsgroup, objUserSessionInfo, AdSessionId, LoginName, AdGroupSites, lstActiveDirGrpInfo, _GlobalPrivillage, domain);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "Login", ex.Message);
            }

            return redirectflag;
        }
    }
}