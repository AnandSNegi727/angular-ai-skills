using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utils;
using Microsoft.Owin.Security;
using System.Configuration;
<<<<<<< Updated upstream
using System.Collections.Specialized;
=======
>>>>>>> Stashed changes

namespace ATI.Loyalty.WebApp
{
    public partial class SessionOut : System.Web.UI.Page
    {
        private const string OASIS_LOYALTY = "Oasis Loyalty";
        private const string POST_LOGOUT_CALLBACK_FLAG = "idslogout";
        private const string POST_LOGOUT_CALLBACK_VALUE = "1";
        private const string FRONT_CHANNEL_LOGOUT_FLAG = "frontchannel";
        private const string FRONT_CHANNEL_LOGOUT_VALUE = "1";
        private const string OIDC_AUTHENTICATION_TYPE = "oidc";
        private static readonly string CookieAuthenticationType = ConfigurationManager.AppSettings["Oidc:SignInAsAuthenticationType"] ?? "cookies";

        protected void Page_Load(object sender, EventArgs e)
        {
            bool isPostLogoutCallback = string.Equals(Request.QueryString[POST_LOGOUT_CALLBACK_FLAG], POST_LOGOUT_CALLBACK_VALUE, StringComparison.Ordinal);
            bool isFrontChannelLogout = string.Equals(Request.QueryString[FRONT_CHANNEL_LOGOUT_FLAG], FRONT_CHANNEL_LOGOUT_VALUE, StringComparison.Ordinal);
<<<<<<< Updated upstream
            LogLogout(
                "Page_Load.Start",
                string.Format(
                    "RawUrl={0}; Url={1}; Query={2}; Referrer={3}; IsPostLogoutCallback={4}; IsFrontChannelLogout={5}; IDS={6}",
                    Request.RawUrl,
                    Request.Url,
                    FormatCollection(Request.QueryString),
                    Request.UrlReferrer,
                    isPostLogoutCallback,
                    isFrontChannelLogout,
                    WebAppPageHelper.IsIDSLoginEnabled()));

            Logout(isPostLogoutCallback, isFrontChannelLogout);
            LogLogout(
                "Page_Load.AfterLogout",
                string.Format(
                    "SessionKeysBeforeClear={0}; UserName={1}; DefaultProp={2}",
                    Session == null || Session.Keys == null ? 0 : Session.Keys.Count,
                    Session == null ? null : Session["LoginUserName"],
                    Session == null ? null : Session["DefaultProp"]));
=======

            Logout(isPostLogoutCallback, isFrontChannelLogout);
>>>>>>> Stashed changes
            Session.Clear();
            Session.Abandon();

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.Now.AddSeconds(-1));
            Response.Cache.SetNoStore();
            Session["ADGroupList"] = null;
            LogLogout("Page_Load.End", "Session cleared, abandoned, and response cache disabled.");

        }
        private void Logout(bool isPostLogoutCallback, bool isFrontChannelLogout)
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

<<<<<<< Updated upstream
            LogLogout(
                "Logout.Start",
                string.Format(
                    "User={0}; PropertyId={1}; IpAddress={2}; IDS={3}; IsPostLogoutCallback={4}; IsFrontChannelLogout={5}",
                    user,
                    propertyID,
                    ipAddress,
                    WebAppPageHelper.IsIDSLoginEnabled(),
                    isPostLogoutCallback,
                    isFrontChannelLogout));

=======
>>>>>>> Stashed changes
            if (WebAppPageHelper.IsIDSLoginEnabled())
            {
                if (isPostLogoutCallback || isFrontChannelLogout)
                {
<<<<<<< Updated upstream
                    LogLogout(
                        "Logout.LocalSignOut",
                        string.Format(
                            "Signing out local cookie only. AuthType={0}; Query={1}",
                            CookieAuthenticationType,
                            FormatCollection(Request.QueryString)));
=======
>>>>>>> Stashed changes
                    Context.GetOwinContext().Authentication.SignOut(CookieAuthenticationType);
                }
                else
                {
<<<<<<< Updated upstream
                    string postLogoutRedirectUri = ResolveUrl(string.Format("~/SessionOut.aspx?{0}={1}", POST_LOGOUT_CALLBACK_FLAG, POST_LOGOUT_CALLBACK_VALUE));
                    LogLogout(
                        "Logout.RedirectToIds",
                        string.Format(
                            "Signing out via OIDC. OidcAuthType={0}; CookieAuthType={1}; RedirectUri={2}",
                            OIDC_AUTHENTICATION_TYPE,
                            CookieAuthenticationType,
                            postLogoutRedirectUri));
=======
                    string postLogoutRedirectUri = ResolveUrl($"~/SessionOut.aspx?{POST_LOGOUT_CALLBACK_FLAG}={POST_LOGOUT_CALLBACK_VALUE}");
>>>>>>> Stashed changes
                    Context.GetOwinContext().Authentication.SignOut(
                        new AuthenticationProperties { RedirectUri = postLogoutRedirectUri },
                        OIDC_AUTHENTICATION_TYPE,
                        CookieAuthenticationType);
                    Context.ApplicationInstance.CompleteRequest();
<<<<<<< Updated upstream
                    LogLogout("Logout.RedirectToIds", "CompleteRequest invoked after federated sign-out.");
=======
>>>>>>> Stashed changes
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
    }
}
