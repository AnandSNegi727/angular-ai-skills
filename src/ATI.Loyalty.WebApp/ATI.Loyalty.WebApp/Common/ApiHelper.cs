using ATI.Loyalty.Common.Data.BackendAPIHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using System;
using System.Configuration;
using System.Web;

namespace ATI.Loyalty.WebApp.Common
{
    public static class ApiHelper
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

		public static double CacheExpirationInSecond()
        {
			double expirationTime = 0;
			string value = RestApiAccess.GetConfigValueFromConfigCode(ConfigSectionNames.CACHE_EXPIRATION_IN_SECS);
			if (value != null && double.TryParse(value, out expirationTime)) { }
			else
			{
				expirationTime = App_Constants.AppConstants.DefaultCachedTimeInSec;
			}
			return expirationTime;
		}
	}
}