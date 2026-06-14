using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Web;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utils;
using Microsoft.Owin.Security;

namespace ATI.Loyalty.WebApp
{
    public partial class SessionOut : System.Web.UI.Page
    {
        private const string OASIS_LOYALTY = "Oasis Loyalty";
        private const string POST_LOGOUT_CALLBACK_FLAG = "idslogout";
        private const string POST_LOGOUT_CALLBACK_VALUE = "1";
        private const string FRONT_CHANNEL_LOGOUT_FLAG = "frontchannel";
        private const string FRONT_CHANNEL_LOGOUT_VALUE = "1";
        private const string SPA_LOGOUT_FLAG = "spalogout";
        private const string SPA_LOGOUT_VALUE = "1";
        private const string CONTINUE_IDS_LOGOUT_FLAG = "continueIdsLogout";
        private const string CONTINUE_IDS_LOGOUT_VALUE = "1";
        private const string OIDC_AUTHENTICATION_TYPE = "oidc";

        private static readonly string WebAppPostLogoutRedirectUri = ConfigurationManager.AppSettings["Oidc:PostLogoutRedirectUri"] ?? string.Empty;
        private static readonly string CookieAuthenticationType = ConfigurationManager.AppSettings["Oidc:SignInAsAuthenticationType"] ?? "cookies";
        private static readonly string CookieAuthenticationName = ConfigurationManager.AppSettings["Oidc:CookieName"] ?? "ATI.Loyalty.WebApp.Auth";

        protected string LoyaltyUiLoggedOutUrl
        {
            get { return JavaScriptEncode(BuildLoyaltyUiUrl("LoyaltyUi:LoggedOutPath", "/loggedout", "LoyaltyUi:LoggedOutUrl")); }
        }

        protected string ContinueIdsLogoutUrl
        {
            get { return JavaScriptEncode(BuildWebAppUrl("WebApp:ContinueIdsLogoutPath", "/SessionOut.aspx?continueIdsLogout=1")); }
        }

        protected string WebAppLoginUrl
        {
            get { return JavaScriptEncode(BuildWebAppUrl("WebApp:LoginPath", "/Login.aspx")); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            bool isPostLogoutCallback = string.Equals(Request.QueryString[POST_LOGOUT_CALLBACK_FLAG], POST_LOGOUT_CALLBACK_VALUE, StringComparison.Ordinal);
            bool isFrontChannelLogout = string.Equals(Request.QueryString[FRONT_CHANNEL_LOGOUT_FLAG], FRONT_CHANNEL_LOGOUT_VALUE, StringComparison.Ordinal);
            bool isSpaLogout = string.Equals(Request.QueryString[SPA_LOGOUT_FLAG], SPA_LOGOUT_VALUE, StringComparison.Ordinal);
            bool continueIdsLogout = string.Equals(Request.QueryString[CONTINUE_IDS_LOGOUT_FLAG], CONTINUE_IDS_LOGOUT_VALUE, StringComparison.Ordinal);

            LogLogout(
                "Page_Load.Start",
                string.Format(
                    "RawUrl={0}; Url={1}; Query={2}; Referrer={3}; IsPostLogoutCallback={4}; IsFrontChannelLogout={5}; IsSpaLogout={6}; ContinueIdsLogout={7}; IDS={8}",
                    Request.RawUrl,
                    Request.Url,
                    FormatCollection(Request.QueryString),
                    Request.UrlReferrer,
                    isPostLogoutCallback,
                    isFrontChannelLogout,
                    isSpaLogout,
                    continueIdsLogout,
                    WebAppPageHelper.IsIDSLoginEnabled()));

            Logout(isPostLogoutCallback, isFrontChannelLogout, isSpaLogout, continueIdsLogout);

            LogLogout(
                "Page_Load.AfterLogout",
                string.Format(
                    "SessionKeysBeforeClear={0}; UserName={1}; DefaultProp={2}",
                    Session == null || Session.Keys == null ? 0 : Session.Keys.Count,
                    Session == null ? null : Session["LoginUserName"],
                    Session == null ? null : Session["DefaultProp"]));

            Session.Clear();
            Session.Abandon();

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.Now.AddSeconds(-1));
            Response.Cache.SetNoStore();
            Session["ADGroupList"] = null;

            LogLogout("Page_Load.End", "Session cleared, abandoned, and response cache disabled.");
        }

        private void Logout(bool isPostLogoutCallback, bool isFrontChannelLogout, bool isSpaLogout, bool continueIdsLogout)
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
                LoggingManager.WriteWarning(string.Format("Exception occured so inserting Log with default values. Exception -->  {0}", ex));
            }

            LogLogout(
                "Logout.Start",
                string.Format(
                    "User={0}; PropertyId={1}; IpAddress={2}; IDS={3}; IsPostLogoutCallback={4}; IsFrontChannelLogout={5}; IsSpaLogout={6}; ContinueIdsLogout={7}",
                    user,
                    propertyID,
                    ipAddress,
                    WebAppPageHelper.IsIDSLoginEnabled(),
                    isPostLogoutCallback,
                    isFrontChannelLogout,
                    isSpaLogout,
                    continueIdsLogout));

            if (WebAppPageHelper.IsIDSLoginEnabled())
            {
                if (isPostLogoutCallback || isFrontChannelLogout || isSpaLogout)
                {
                    LogLogout(
                        "Logout.LocalSignOut",
                        string.Format(
                            "Signing out local cookie only. AuthType={0}; Query={1}; IsFrontChannelLogout={2}; IsSpaLogout={3}",
                            CookieAuthenticationType,
                            FormatCollection(Request.QueryString),
                            isFrontChannelLogout,
                            isSpaLogout));

                    ExpireLocalAuthCookie();
                    ExpireCookie("ASP.NET_SessionId");
                    Context.GetOwinContext().Authentication.SignOut(CookieAuthenticationType);
                }
                else
                {
                    if (!continueIdsLogout)
                    {
                        LogLogout(
                            "Logout.WaitingForAngularSync",
                            "Initial logout request reached. SessionOut.aspx JavaScript should redirect top-level to Angular logout-sync first, then return with continueIdsLogout=1.");
                        return;
                    }

                    string postLogoutRedirectUri = string.IsNullOrWhiteSpace(WebAppPostLogoutRedirectUri)
                        ? BuildAbsoluteUrl("Login.aspx")
                        : WebAppPostLogoutRedirectUri;

                    LogLogout(
                        "Logout.RedirectToIds",
                        string.Format(
                            "Signing out via OIDC. OidcAuthType={0}; CookieAuthType={1}; RedirectUri={2}",
                            OIDC_AUTHENTICATION_TYPE,
                            CookieAuthenticationType,
                            postLogoutRedirectUri));

                    Context.GetOwinContext().Authentication.SignOut(
                        new AuthenticationProperties { RedirectUri = postLogoutRedirectUri },
                        OIDC_AUTHENTICATION_TYPE,
                        CookieAuthenticationType);

                    Context.ApplicationInstance.CompleteRequest();
                    LogLogout("Logout.RedirectToIds", "CompleteRequest invoked after federated sign-out.");
                    return;
                }
            }

            if (!string.IsNullOrWhiteSpace(user))
            {
                LoginManager objLoginManager = new LoginManager();
                objLoginManager.USP_UC_L_OverrideLog_LoginResult(user, OASIS_LOYALTY, "Successful", propertyID, ipAddress, true);
                Session["LoginUserName"] = null;
                LogLogout("Logout.Audit", string.Format("Logout audit written and LoginUserName cleared for user={0}", user));
            }
            else
            {
                LogLogout("Logout.Audit", "No LoginUserName found in session, so no logout audit row was written.");
            }
        }

        private void ExpireCookie(string cookieName)
        {
            try
            {
                var expiredCookie = new HttpCookie(cookieName, string.Empty)
                {
                    Expires = DateTime.UtcNow.AddDays(-1),
                    HttpOnly = true,
                    Path = "/"
                };

                Response.Cookies.Set(expiredCookie);

                LogLogout("Logout.CookieExpired", string.Format("Expired cookie '{0}' with Path=/", cookieName));
            }
            catch (Exception ex)
            {
                LoggingManager.WriteWarning(
                    string.Format(
                        "[LogoutSync][WebApp][SessionOut][Logout.CookieExpired] Failed for cookie '{0}': {1}",
                        cookieName,
                        ex));
            }
        }

        private string BuildAbsoluteUrl(string relativeUrl)
        {
            return new Uri(Request.Url, ResolveUrl(relativeUrl)).ToString();
        }

        private string BuildWebAppUrl(string pathKey, string fallbackPath)
        {
            string webAppBaseUrl = ConfigurationManager.AppSettings["WebApp:BaseUrl"];
            if (string.IsNullOrWhiteSpace(webAppBaseUrl))
            {
                webAppBaseUrl = WebAppPostLogoutRedirectUri;
            }

            string configuredPath = ConfigurationManager.AppSettings[pathKey];
            return CombineUrl(webAppBaseUrl, string.IsNullOrWhiteSpace(configuredPath) ? fallbackPath : configuredPath);
        }

        private string BuildLoyaltyUiUrl(string pathKey, string fallbackPath, string legacyAbsoluteUrlKey)
        {
            string loyaltyUiBaseUrl = ConfigurationManager.AppSettings["LoyaltyUi:BaseUrl"];
            string configuredPath = ConfigurationManager.AppSettings[pathKey];

            if (!string.IsNullOrWhiteSpace(loyaltyUiBaseUrl))
            {
                return CombineUrl(loyaltyUiBaseUrl, string.IsNullOrWhiteSpace(configuredPath) ? fallbackPath : configuredPath);
            }

            string legacyAbsoluteUrl = ConfigurationManager.AppSettings[legacyAbsoluteUrlKey];
            if (!string.IsNullOrWhiteSpace(legacyAbsoluteUrl))
            {
                return legacyAbsoluteUrl;
            }

            return string.Empty;
        }

        private string CombineUrl(string baseUrl, string pathOrUrl)
        {
            if (string.IsNullOrWhiteSpace(pathOrUrl))
            {
                return string.Empty;
            }

            Uri absoluteUri;
            if (Uri.TryCreate(pathOrUrl, UriKind.Absolute, out absoluteUri))
            {
                return absoluteUri.ToString();
            }

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                return BuildAbsoluteUrl(pathOrUrl.TrimStart('/'));
            }

            return string.Format("{0}/{1}", baseUrl.TrimEnd('/'), pathOrUrl.TrimStart('/'));
        }

        private static string JavaScriptEncode(string value)
        {
            return HttpUtility.JavaScriptStringEncode(value ?? string.Empty);
        }

        private static void LogLogout(string stage, string message)
        {
            LoggingManager.WriteInfo(string.Format("[LogoutSync][WebApp][SessionOut][{0}] {1}", stage, message));
        }

        private static string FormatCollection(NameValueCollection collection)
        {
            if (collection == null || collection.Count == 0)
            {
                return "(empty)";
            }

            var pairs = new string[collection.Count];
            for (int i = 0; i < collection.Count; i++)
            {
                string key = collection.GetKey(i) ?? "(null)";
                pairs[i] = string.Format("{0}={1}", key, collection[i]);
            }

            return string.Join("; ", pairs);
        }

        private void ExpireLocalAuthCookie()
        {
            try
            {
                var expiredCookie = new HttpCookie(CookieAuthenticationName, string.Empty)
                {
                    Expires = DateTime.UtcNow.AddDays(-1),
                    HttpOnly = true,
                    Path = "/"
                };

                Response.Cookies.Set(expiredCookie);
                LogLogout("Logout.LocalCookieExpired", string.Format("Expired cookie '{0}' with Path=/", CookieAuthenticationName));
            }
            catch (Exception ex)
            {
                LoggingManager.WriteWarning(string.Format("[LogoutSync][WebApp][SessionOut][Logout.LocalCookieExpired] Failed: {0}", ex));
            }
        }
    }
}
