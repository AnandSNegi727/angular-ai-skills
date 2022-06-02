using ATI.Loyalty.Common.Data.BucketsApiHelper;
using System;
using System.Configuration;
using System.Web;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.CommonHelper
{
	public static class BucketApiHandler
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

		public static BucketApiAccessLayer ApiAccess
		{
			get
			{
				long? menuId = null;
				var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
				if(long.TryParse(querystringMenuId, out var menuIdValue) && menuIdValue != 0 )
				{
					menuId = menuIdValue;
				}
				return new BucketApiAccessLayer(ConnectionString, SessionUserId, menuId);
			}
		}
	}
}