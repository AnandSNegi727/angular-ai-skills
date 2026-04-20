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

            Logout(isPostLogoutCallback, isFrontChannelLogout);
            Session.Clear();
            Session.Abandon();

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.Now.AddSeconds(-1));
            Response.Cache.SetNoStore();
            Session["ADGroupList"] = null;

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
                LoggingManager.WriteWarning($"Exception occured so inserting Log with default values. Exception -->  {ex}");
            }

            if (WebAppPageHelper.IsIDSLoginEnabled())
            {
                if (isPostLogoutCallback || isFrontChannelLogout)
                {
                    Context.GetOwinContext().Authentication.SignOut(CookieAuthenticationType);
                }
                else
                {
                    string postLogoutRedirectUri = ResolveUrl($"~/SessionOut.aspx?{POST_LOGOUT_CALLBACK_FLAG}={POST_LOGOUT_CALLBACK_VALUE}");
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
    }
}
