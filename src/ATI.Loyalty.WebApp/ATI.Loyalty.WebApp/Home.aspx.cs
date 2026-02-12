using ATI.Loyalty.WebApp.Utils;
using System;
using System.Web;
using System.Web.Services;

namespace ATI.Loyalty.WebApp
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        [WebMethod]
        public static void SetTimeZoneInSession(string clientTimeZone, string clientDateTime, string otherTimeZone)
        {
            if (HttpContext.Current.Session["TimeZone"] == null && WebAppPageHelper.IsIDSLoginEnabled())
            {
                HttpContext.Current.Session["UserTimezone"] = clientTimeZone;
                double timeZoneOffset = 0;
                Double.TryParse(clientTimeZone, out timeZoneOffset);
                TimeZoneInfo tmZoneInfo = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetTimeZoneFromClientCurrentDateTime(clientDateTime, -timeZoneOffset);
                string ianaTimeZone = WebAppPageHelper.ClientBrowserTimeZoneMapperWithWindowsId(otherTimeZone);
                HttpContext.Current.Session["TimeZone"] = string.IsNullOrWhiteSpace(ianaTimeZone) ? tmZoneInfo.StandardName : ianaTimeZone;
                HttpContext.Current.Session["TimeOffset"] = tmZoneInfo.BaseUtcOffset;
            }            
        }

    }
}
