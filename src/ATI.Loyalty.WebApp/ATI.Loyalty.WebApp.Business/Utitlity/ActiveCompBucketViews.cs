using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.ExtendedBucketModels;
using BUSINESS.Utility;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using Serilog;

namespace BUSINESS.Utitlity
{
	public static class ActiveCompBucketViews
	{
		private static long _sessionUserId = 0;
		private static readonly ILogger Logger = LoggingManagerSerilog.Log;
        public static string ConnectionString { get; } =
            ConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;

        private static BucketApiAccessLayer BucketApiAccessLayer => new BucketApiAccessLayer(ConnectionString, _sessionUserId);

        /// <summary>
        /// Get Active Comp Bucket Views and Is Negative Balance Allowed
        /// </summary>
        /// <param name="sessionUserId">Session Id</param>
        /// <param name="adGroupId"></param>
        /// <returns>List of comp bucket views along with Is Negative Balance Allowed</returns>
        public static List<Tuple<BucketViewInfo, bool>> Get(long sessionUserId, long adGroupId = -1)
		{
			ActiveCompBucketViews._sessionUserId = sessionUserId;
			try
			{
				var bucketsList = BucketApiAccessLayer.GetAllExtendedBuckets().FindAll(x => x.IsActive && (x.RedeemEndDateTime == null || x.RedeemEndDateTime > DateTimeOffset.Now));
				var buckets = new List<BucketInfo>();
                bucketsList.ForEach(bucket =>
                {
                    if (bucket.IsCompBucket)
                    {
                        buckets.Add(bucket);
                    }
                });
                List<BucketViewInfo> extendedBucketViewList = BucketApiAccessLayer.GetAllBucketViews().FindAll(x =>
					x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0));
				if (adGroupId > 0)
				{
					extendedBucketViewList = extendedBucketViewList.CheckBucketViewPermission(extendedBucketViewList, new List<long> { adGroupId });
				}
				List<BucketViewInfo> consolidatedBucketViews = extendedBucketViewList.Where(x => x.IsConsolidatedBucketView).ToList();
				List<BucketViewBucketInfo> consolidatedBuckets = new List<BucketViewBucketInfo>();
                consolidatedBucketViews.ForEach(item =>
                {
                    consolidatedBuckets.AddRange(item.BucketInfo);
                });
                var viewDefaultBucketView = new BucketViewDefaultBucketView(ActiveCompBucketViews._sessionUserId);
				var bucketViewCollection = viewDefaultBucketView.GetBucketViewDefaultInfos();
				var list = new List<Tuple<BucketViewInfo, bool>>();
				extendedBucketViewList.ForEach(item =>
				{
					if (item.IsConsolidatedBucketView)
					{
						var next = true;
                        var internalBuckets = item.BucketInfo.ToList();
						internalBuckets.ForEach(bucket =>
						{
							if (next && buckets.Exists(x => x.Name == bucket.Name))
							{
								list.Add(Tuple.Create(item, IsNegativeBalanceAllowed(buckets, internalBuckets)));
								next = false;
							}
						});
					}
					else
					{
						if (!consolidatedBuckets.Exists(x => x.Name == item.Name) && buckets.Exists(x => x.Name == item.Name))
						{
							list.Add(Tuple.Create(item, IsNegativeBalanceAllowed(buckets, item.BucketInfo.ToList())));
						}
					}
				});
				return list;
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("Get", "CompBucketViews", ex.Message);
				return null;
			}
		}

		private static bool IsNegativeBalanceAllowed(List<BucketInfo> buckets, List<BucketViewBucketInfo> internalbuckets)
		{
			List<BucketInfo> list = new List<BucketInfo>();
			buckets.ForEach(bucket =>
			{
				if (internalbuckets.Exists(x => x.Name == bucket.Name))
				{
					list.Add(bucket);
				}
			});
			bool isNegativeAllowed = false;
            list.ForEach(b =>
            {
                if (b != null && !isNegativeAllowed)
                {
                    isNegativeAllowed = b.IsNegativeBalanceAllowed;
                }
            });
            return isNegativeAllowed;
		}
    }
}
