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

namespace ATI.Loyalty.WebApp
{
    public partial class SessionOut : System.Web.UI.Page
    {
        private const string OASIS_LOYALTY = "Oasis Loyalty";
        protected void Page_Load(object sender, EventArgs e)
        {
            Logout();
            Session.Clear();
            Session.Abandon();

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.Now.AddSeconds(-1));
            Response.Cache.SetNoStore();
            Session["ADGroupList"] = null;

        }
        private void Logout()
        {
            if (WebAppPageHelper.IsIDSLoginEnabled())
                //Single SignOn Logout Functionality.
                Context.GetOwinContext().Authentication.SignOut("oidc", "cookies");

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
            if (!string.IsNullOrWhiteSpace(user))
            {
                LoginManager objLoginManager = new LoginManager();
                objLoginManager.USP_UC_L_OverrideLog_LoginResult(user, OASIS_LOYALTY, "Successful", propertyID, ipAddress, true);
                Session["LoginUserName"] = null;
            }
        }
    }
}
