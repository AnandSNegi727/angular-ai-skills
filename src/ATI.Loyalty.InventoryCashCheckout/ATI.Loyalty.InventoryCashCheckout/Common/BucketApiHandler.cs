using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using System.Configuration;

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
