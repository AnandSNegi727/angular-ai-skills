using ATI.Loyalty.Common.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class DashboardPlayerGroups : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["PlayerDashBoard"] = null;
            if ((Session["UserSessionData"] == null) || (Session["GROUPPERMISSIONS"] == null))
                Response.Redirect("Login.aspx");

            if (Session[GlobalConstants.PLAYERID] == null)
            {
                Response.Redirect("Home.aspx", true);
            }
        }
    }
}