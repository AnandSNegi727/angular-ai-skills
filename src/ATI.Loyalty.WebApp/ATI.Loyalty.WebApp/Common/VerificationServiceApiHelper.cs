using ATI.Loyalty.Common.Data2.VerificationAPIHelper;
using ATI.Loyalty.Common.Shared;
using System;
using System.Configuration;
using System.Web;

namespace ATI.Loyalty.WebApp.Common
{
    public static class VerificationServiceApiHelper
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

		public static VerificationServiceHelper VerificationServiceApiAccess
		{
			get
			{
				long? menuId = null;
				var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
				if (long.TryParse(querystringMenuId, out var menuIdValue) && menuIdValue != 0)
				{
					menuId = menuIdValue;
				}
				return new VerificationServiceHelper(ConnectionString, LoggingManagerSerilog.Log, SessionUserId, menuId);
			}
		}		
	}
}