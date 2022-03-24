using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using HA.Mohegan.Data;
using HA.Mohegan.Common.Entity;

namespace HA.Mohegan.LoungeService
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            bool logResult = MoheganData.LogMessage(LogLevel.Info, "Lounge Service Start", null, null);
        }


        protected void Application_End(object sender, EventArgs e)
        {
            bool logResult = MoheganData.LogMessage(LogLevel.Info, "Lounge Service Close", null, null);
        }
    }
}