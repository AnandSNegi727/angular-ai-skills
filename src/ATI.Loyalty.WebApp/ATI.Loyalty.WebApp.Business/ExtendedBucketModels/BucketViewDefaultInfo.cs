using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace BUSINESS.ExtendedBucketModels
{
	[Serializable]
	public class BucketViewDefaultInfo : Ati.Buckets.Models.BO.BucketView.BucketViewInfo
	{
		public bool IsDefault { get; set; }
		public List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> DefaultBucketView { get; set; }
	}

	public class BucketViewDefaultBucketView
	{
		private BucketApiAccessLayer _bucketApiAccessLayer;

		public BucketViewDefaultBucketView(long sessionUserId)
		{
            var connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
			_bucketApiAccessLayer = new BucketApiAccessLayer(connectionString, sessionUserId);
		}

		public List<BucketViewDefaultInfo> GetBucketViewDefaultInfos()
		{
			try
			{
				List<BucketViewDefaultInfo> bvinfo = new List<BucketViewDefaultInfo>();

				// Get all active consolidatedbucketviews and their bucket's default bucketview
				// Get active Defaultbucketviews who not part of consolidated bucket view 

				List<Ati.Buckets.Models.BO.BucketStore.BucketInfo> buckets = _bucketApiAccessLayer.GetAllExtendedBuckets();
				
				//Get only primary bucket view 
				List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = _bucketApiAccessLayer.GetAllBucketViews().Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();

				Dictionary<int, List<int>> dictBucektViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
				var dictBucketDefaultBucketViewMap = new Dictionary<int, Ati.Buckets.Models.BO.BucketView.BucketViewInfo>(); // bucketid, defaultbucketviewinfo

				var consolidatedBucketViews = extendedBucketViewList.Where(x => x.IsConsolidatedBucketView).ToList();
				var defaultbucketviews = extendedBucketViewList.Where(x => x.IsDefaultBucketView).ToList();
				defaultbucketviews.ForEach(bv =>
				{
					bv.BucketInfo.ToList().ForEach(bkt =>
					{
						if (!dictBucketDefaultBucketViewMap.ContainsKey(bkt.Id))
						{
							dictBucketDefaultBucketViewMap.Add(bkt.Id, bv);
						}
						else
						{
							dictBucketDefaultBucketViewMap[bkt.Id] = bv;
						}
					});
				});

				consolidatedBucketViews.ForEach(bv =>
				{
					BucketViewDefaultInfo defaultInfo = new BucketViewDefaultInfo
					{
						Id = bv.Id,
						BucketInfo = bv.BucketInfo,
						DisplayName = bv.DisplayName,
						IsDefault = false,
						DefaultBucketView = new List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo>()
					};
					bv.BucketInfo.ToList().ForEach(bkt =>
					{
						if (!dictBucektViewBucketMapping.ContainsKey(bkt.Id))
						{
							var lst = new List<int>() { bv.Id };
							dictBucektViewBucketMapping.Add(bkt.Id, lst);
						}
						else
						{
							dictBucektViewBucketMapping[bkt.Id].Add(bv.Id);
						}
						if (dictBucketDefaultBucketViewMap.ContainsKey(bkt.Id))
						{
							defaultInfo.DefaultBucketView.Add(dictBucketDefaultBucketViewMap[bkt.Id]);
						}
					});

					bvinfo.Add(defaultInfo);
				});

				var defaultbucketviewsNotPartoConsolidatedBv = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucektViewBucketMapping.ContainsKey(y.Id))).ToList();

				defaultbucketviewsNotPartoConsolidatedBv.ForEach(x =>
				{
					BucketViewDefaultInfo aa = new BucketViewDefaultInfo
					{
						Id = x.Id,
						BucketInfo = x.BucketInfo,
						DisplayName = x.DisplayName,
						IsDefault = true
					};
					bvinfo.Add(aa);
				});

				return bvinfo.OrderBy(x => x.DisplayName).ToList();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}