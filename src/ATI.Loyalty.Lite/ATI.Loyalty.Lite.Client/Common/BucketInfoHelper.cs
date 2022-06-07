using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.Lite.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Lite.Client.Common
{
    public static class BucketInfoHelper
    {
        public static (bool, BucketStatus) GetMatchedBucketStatus(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, BucketStatus[] bucketStatusesEnumArray, bool? isIssue = false)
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
                         && bucketInfo.EarningBeginDateTime <= DateTime.Now)
                {
                    if (isIssue == false || DateTime.Now >= bucketInfo.RedeemBeginDateTime)
                    {
                        return (true, BucketStatus.Started);
                    }
                }
            }

            var isArrayContainBucketStatus = bucketStatuses.Contains(bucketStatus);
            return (isArrayContainBucketStatus, bucketStatus);
        }
    }

    public static class BucketViewHelper
    {
        /// <summary>
        /// This method will filter out the PIT Bucket Views from the Input Bucket Views
        /// </summary>
        /// <param name="bucketViews"></param>
        /// <returns></returns>
        public static List<BucketViewInfo> FilterOutPointInTimeBucketViews(List<BucketViewInfo> bucketViews, List<BucketInfo> bucketInfos)
        {
            //List<BucketViewInfo> filteredBucketView = new List<BucketViewInfo>();
            //var bucketApiAccessLayer = new BucketApiAccessLayer(ConnectionString, null);
            //var bucketInfos = bucketApiAccessLayer.GetAllExtendedBuckets();
            bucketInfos = bucketInfos?.Where(x => x.IsPointInTime)?.ToList();
            return bucketViews?.Where(x => !x.BucketInfo.Any(y => bucketInfos?.Any(z => z.ID == y.Id) == true))?.ToList();
        }
        public static List<BucketViewInfo> FilterOutFreePlayBucketViews(List<BucketViewInfo> bucketViews, List<BucketInfo> bucketInfos)
        {
            bucketInfos = bucketInfos?.Where(x => x.IsFreeplay)?.ToList();
            return bucketViews?.Where(x => !x.BucketInfo.Any(y => bucketInfos?.Any(z => z.ID == y.Id) == true))?.ToList();
        }

        public static List<BucketViewInfo> FilterOutTierPointsBucketViews(List<BucketViewInfo> bucketViews, List<BucketInfo> bucketInfos)
        {
            bucketInfos = bucketInfos?.Where(x => x.IsTierPoints)?.ToList();
            return bucketViews?.Where(x => !x.BucketInfo.Any(y => bucketInfos?.Any(z => z.ID == y.Id) == true))?.ToList();
        }

        public static List<BucketViewInfo> PointInTimeBucketViews(List<BucketViewInfo> bucketViews, List<BucketInfo> bucketInfos)
        {            
            bucketInfos = bucketInfos?.Where(x => x.IsPointInTime)?.ToList();
            return bucketViews?.Where(x => x.BucketInfo.Any(y => bucketInfos?.Any(z => z.ID == y.Id) == true))?.ToList();
        }
    }
}
