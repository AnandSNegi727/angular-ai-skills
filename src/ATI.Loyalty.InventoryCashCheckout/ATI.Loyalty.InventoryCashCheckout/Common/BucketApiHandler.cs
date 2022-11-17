using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiftPointsRedemptionClient.Common
{
    public class BucketApiHandler
    {
		public static string ConnectionString { get; } =
			ConfigurationManager.ConnectionStrings[GlobalConstants.OasisLoyaltyDB].ConnectionString;

		

		public static BucketApiAccessLayer ApiAccess
		{
			get
			{
				return new BucketApiAccessLayer(connectionString: ConnectionString, sessionUserId : null, menuId: null) ;
			}
		}
	}
}
