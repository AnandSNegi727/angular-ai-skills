using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp
{
    public partial class Home : System.Web.UI.Page
    {
        private const string ASPNETSESSIONID = "ASP.NET_SessionId";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies[ASPNETSESSIONID] != null)
            {
                ErrorLoggerDAL.ErrorLog("Troubleshooting", "Login", "Found aspnet session cookie");
                Response.Cookies[ASPNETSESSIONID].HttpOnly = true;
                Response.Cookies[ASPNETSESSIONID].Path = Request.ApplicationPath;
                ErrorLoggerDAL.ErrorLog("Troubleshooting", "Login", $"set cookie path to {Request.ApplicationPath}");
            }
        }

    }
}
