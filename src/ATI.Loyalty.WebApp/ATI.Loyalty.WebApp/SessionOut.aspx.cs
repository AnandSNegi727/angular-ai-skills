using System;
using System.Configuration;
using System.Web;
using System.Web.Caching;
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
        private const string LOGOUT_FLOW_ID_FLAG = "logoutFlowId";
        private const string LOGOUT_FLOW_ID_CONTEXT_KEY = "LogoutSync.WebApp.LogoutFlowId";
        private const string OIDC_AUTHENTICATION_TYPE = "oidc";
        private const string OIDC_ID_TOKEN_COOKIE_NAME = "ATI.Loyalty.WebApp.IdToken";
        private const string OIDC_LOGOUT_ID_TOKEN_COOKIE_NAME = "ATI.Loyalty.WebApp.LogoutIdToken";

        private static readonly string WebAppPostLogoutRedirectUri = ConfigurationManager.AppSettings["Oidc:PostLogoutRedirectUri"] ?? string.Empty;
        private static readonly string CookieAuthenticationType = ConfigurationManager.AppSettings["Oidc:SignInAsAuthenticationType"] ?? "cookies";
        private static readonly string CookieAuthenticationName = ConfigurationManager.AppSettings["Oidc:CookieName"] ?? "ATI.Loyalty.WebApp.Auth";

        protected string LoyaltyUiLoggedOutUrl
        {
            get
            {
                return HttpUtility.JavaScriptStringEncode(WebAppPageHelper.BuildLoyaltyUiUrl("/loggedout"));
            }
        }

        protected string ContinueIdsLogoutUrl
        {
            get { return JavaScriptEncode(AppendLogoutFlowId(BuildWebAppUrl("WebApp:ContinueIdsLogoutPath", "/SessionOut.aspx?continueIdsLogout=1"))); }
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

            CaptureLogoutIdTokenHandoff(isPostLogoutCallback, isFrontChannelLogout, isSpaLogout, continueIdsLogout);
            Logout(isPostLogoutCallback, isFrontChannelLogout, isSpaLogout, continueIdsLogout);

            Session.Clear();
            Session.Abandon();

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.Now.AddSeconds(-1));
            Response.Cache.SetNoStore();
            Session["ADGroupList"] = null;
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

            if (WebAppPageHelper.IsIDSLoginEnabled())
            {
                if (isPostLogoutCallback || isFrontChannelLogout || isSpaLogout)
                {
                    ExpireLocalAuthCookie();
                    ExpireCookie(OIDC_ID_TOKEN_COOKIE_NAME);
                    ExpireCookie(OIDC_LOGOUT_ID_TOKEN_COOKIE_NAME);
                    ExpireCookie("ASP.NET_SessionId");
                    Context.GetOwinContext().Authentication.SignOut(CookieAuthenticationType);
                }
                else
                {
                    if (!continueIdsLogout)
                    {
                        // WebApp starts logout, Loyalty UI clears its own state, and then control
                        // returns to this page with continueIdsLogout=1 to finish the shared IDS sign-out.
                        return;
                    }

                    string postLogoutRedirectUri = BuildWebAppUrl("WebApp:PostIdsLogoutCallbackPath", "/SessionOut.aspx?idslogout=1");

                    if (string.IsNullOrWhiteSpace(postLogoutRedirectUri))
                    {
                        postLogoutRedirectUri = string.IsNullOrWhiteSpace(WebAppPostLogoutRedirectUri)
                            ? BuildAbsoluteUrl("SessionOut.aspx?idslogout=1")
                            : WebAppPostLogoutRedirectUri;
                    }

                    Context.GetOwinContext().Authentication.SignOut(
                        new AuthenticationProperties { RedirectUri = postLogoutRedirectUri },
                        OIDC_AUTHENTICATION_TYPE,
                        CookieAuthenticationType);

                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
            }

            if (!string.IsNullOrWhiteSpace(user))
            {
                LoginManager objLoginManager = new LoginManager();
                objLoginManager.USP_UC_L_OverrideLog_LoginResult(user, OASIS_LOYALTY, "Successful", propertyID, ipAddress, true);
                Session["LoginUserName"] = null;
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
            }
            catch
            {
                LoggingManagerSerilog.Log.Error("Failed to expire cookie {CookieName} during logout", cookieName);
            }
        }

        private void CaptureLogoutIdTokenHandoff(bool isPostLogoutCallback, bool isFrontChannelLogout, bool isSpaLogout, bool continueIdsLogout)
        {
            if (!WebAppPageHelper.IsIDSLoginEnabled() || isPostLogoutCallback || isFrontChannelLogout || isSpaLogout)
            {
                return;
            }

            string idToken = TryResolveIdTokenForLogout();
            if (string.IsNullOrWhiteSpace(idToken))
            {
                return;
            }

            try
            {
                string logoutFlowId = GetOrCreateLogoutFlowId();

                // Persist the id_token long enough for the return trip from Loyalty UI so
                // OWIN can still send id_token_hint on the final IDS logout redirect.
                var handoffCookie = new HttpCookie(OIDC_LOGOUT_ID_TOKEN_COOKIE_NAME, idToken)
                {
                    HttpOnly = true,
                    Secure = Request.IsSecureConnection,
                    Path = "/",
                    Expires = DateTime.UtcNow.AddMinutes(10)
                };

                Response.Cookies.Set(handoffCookie);

                if (continueIdsLogout && Session != null)
                {
                    Session["OidcIdToken"] = idToken;
                }

                Response.Cookies.Set(new HttpCookie(OIDC_ID_TOKEN_COOKIE_NAME, idToken)
                {
                    HttpOnly = true,
                    Secure = Request.IsSecureConnection,
                    Path = "/",
                    Expires = DateTime.UtcNow.AddMinutes(10)
                });

                HttpRuntime.Cache.Insert(
                    GetLogoutFlowCacheKey(logoutFlowId),
                    idToken,
                    null,
                    DateTime.UtcNow.AddMinutes(10),
                    Cache.NoSlidingExpiration);
            }
            catch (Exception ex)
            {
                LoggingManagerSerilog.Log.Error(ex, "Failed to capture logout id_token handoff");
            }
        }

        private string TryResolveIdTokenForLogout()
        {
            try
            {
                var authResult = Context.GetOwinContext()
                    .Authentication
                    .AuthenticateAsync(CookieAuthenticationType)
                    .GetAwaiter()
                    .GetResult();

                string idTokenFromAuth;
                if (authResult != null &&
                    authResult.Properties != null &&
                    authResult.Properties.Dictionary != null &&
                    authResult.Properties.Dictionary.TryGetValue("id_token", out idTokenFromAuth) &&
                    !string.IsNullOrWhiteSpace(idTokenFromAuth))
                {
                    return idTokenFromAuth;
                }
            }
            catch (Exception ex)
            {
                LoggingManagerSerilog.Log.Error(ex, "Failed to resolve logout id_token from OWIN authentication ticket");
            }

            if (Session != null)
            {
                string idTokenFromSession = Convert.ToString(Session["OidcIdToken"]);
                if (!string.IsNullOrWhiteSpace(idTokenFromSession))
                {
                    return idTokenFromSession;
                }
            }

            if (Request != null && Request.Cookies != null)
            {
                HttpCookie idTokenCookie = Request.Cookies[OIDC_ID_TOKEN_COOKIE_NAME];
                if (idTokenCookie != null && !string.IsNullOrWhiteSpace(idTokenCookie.Value))
                {
                    return idTokenCookie.Value;
                }

                HttpCookie logoutIdTokenCookie = Request.Cookies[OIDC_LOGOUT_ID_TOKEN_COOKIE_NAME];
                if (logoutIdTokenCookie != null && !string.IsNullOrWhiteSpace(logoutIdTokenCookie.Value))
                {
                    return logoutIdTokenCookie.Value;
                }
            }

            string logoutFlowId = Request == null || Request.QueryString == null
                ? string.Empty
                : Convert.ToString(Request.QueryString[LOGOUT_FLOW_ID_FLAG]);

            if (!string.IsNullOrWhiteSpace(logoutFlowId))
            {
                string cachedIdToken = Convert.ToString(HttpRuntime.Cache[GetLogoutFlowCacheKey(logoutFlowId)]);
                if (!string.IsNullOrWhiteSpace(cachedIdToken))
                {
                    return cachedIdToken;
                }
            }

            return string.Empty;
        }

        private string AppendLogoutFlowId(string baseUrl)
        {
            string logoutFlowId = GetOrCreateLogoutFlowId();
            if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(logoutFlowId))
            {
                return baseUrl;
            }

            return baseUrl + (baseUrl.IndexOf('?') >= 0 ? "&" : "?") + LOGOUT_FLOW_ID_FLAG + "=" + HttpUtility.UrlEncode(logoutFlowId);
        }

        private string GetOrCreateLogoutFlowId()
        {
            if (Context != null && Context.Items[LOGOUT_FLOW_ID_CONTEXT_KEY] != null)
            {
                return Convert.ToString(Context.Items[LOGOUT_FLOW_ID_CONTEXT_KEY]);
            }

            string logoutFlowId = Request == null || Request.QueryString == null
                ? string.Empty
                : Convert.ToString(Request.QueryString[LOGOUT_FLOW_ID_FLAG]);

            if (string.IsNullOrWhiteSpace(logoutFlowId))
            {
                logoutFlowId = Guid.NewGuid().ToString("N");
            }

            if (Context != null)
            {
                Context.Items[LOGOUT_FLOW_ID_CONTEXT_KEY] = logoutFlowId;
            }

            return logoutFlowId;
        }

        private static string GetLogoutFlowCacheKey(string logoutFlowId)
        {
            return "LogoutSync.WebApp.LogoutFlow." + logoutFlowId;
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
            }
            catch
            {
            }
        }
    }
}
