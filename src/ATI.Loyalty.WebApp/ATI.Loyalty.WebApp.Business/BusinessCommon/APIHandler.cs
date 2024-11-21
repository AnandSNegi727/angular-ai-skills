using ATI.Loyalty.Common.Data.BackendAPIHelper;
using ATI.Loyalty.Common.Shared;
using System;
using System.Web;
using System.Configuration;

namespace ATI.Loyalty.WebApp.Business.BusinessCommon
{
    public  static class APIHandler
    {
        public static string ConnectionString { get; } =
           ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;

        public static long SessionUserId
        {
            get
            {
                var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                long.TryParse(loginId, out long loginUserId);
                return loginUserId;
            }
        }

        public static RestApiHelper RestApiAccess
        {
            get
            {
                long? menuId = null;
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                if (long.TryParse(querystringMenuId, out var menuIdValue) && menuIdValue != 0)
                {
                    menuId = menuIdValue;
                }
                return new RestApiHelper(ConnectionString, LoggingManagerSerilog.Log, SessionUserId, menuId);
            }
        }
    }
}
