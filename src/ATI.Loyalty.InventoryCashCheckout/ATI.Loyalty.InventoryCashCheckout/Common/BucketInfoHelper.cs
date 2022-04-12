using GiftPointsRedemptionClient.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GiftPointsRedemptionClient.Common
{
    public class BucketInfoHelper
    {
		public static (bool, BucketStatus) GetMatchedBucketStatus(
			Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, BucketStatus[] bucketStatusesEnumArray)
		{
			BucketStatus bucketStatus;
			if (!bucketInfo.IsActive)
			{
				bucketStatus = BucketStatus.Inactive;
			}
			else if ((bucketInfo.EarningEndDateTime != null || bucketInfo.EarningEndDateTime != DateTime.MinValue)
				&& (bucketInfo.RedeemEndDateTime != null || bucketInfo.RedeemEndDateTime != DateTime.MinValue)
				&& bucketInfo.EarningEndDateTime < DateTime.Now
				&& bucketInfo.RedeemEndDateTime < DateTime.Now)
			{
				bucketStatus = BucketStatus.Expired;
			}
			else if (bucketInfo.EarningBeginDateTime > DateTime.Now)
			{
				bucketStatus = BucketStatus.NotStarted;
			}
			else if (bucketInfo.EarningBeginDateTime <= DateTime.Now)
			{
				bucketStatus = BucketStatus.Active;
			}
			else
			{
				bucketStatus = BucketStatus.NotStarted;
			}

			if (bucketStatusesEnumArray == null || !bucketStatusesEnumArray.Any())
			{
				return (true, bucketStatus);
			}
			var bucketStatuses = bucketStatusesEnumArray.AsEnumerable<BucketStatus>();
			if (bucketStatuses.Contains(BucketStatus.Started))
			{
				if (bucketStatus == BucketStatus.Active
					&& DateTime.Now >= bucketInfo.RedeemBeginDateTime
						 && bucketInfo.EarningBeginDateTime <= DateTime.Now)
				{
					return (true, BucketStatus.Started);
				}
			}

			var isArrayContainBucketStatus = bucketStatuses.Contains(bucketStatus);
			return (isArrayContainBucketStatus, bucketStatus);
		}
	}
}
