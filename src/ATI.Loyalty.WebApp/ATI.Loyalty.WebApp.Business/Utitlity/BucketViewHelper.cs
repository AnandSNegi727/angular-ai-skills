using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.TVParameters;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using BUSINESS.Enums;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace BUSINESS.Utility
{
    public static class BucketViewHelper
    {
        private static readonly ILogger Logger = LoggingManagerSerilog.Log;
        private static string ConnectionString { get; } = ConfigurationManager.ConnectionStrings[GlobalConstants.PennDB].ConnectionString;

        private static readonly BucketPermissionDal BucketPermissionDal = new BucketPermissionDal(Logger, GlobalConstants.PennDB);        

        /// <summary>
        /// This method will filter out the PIT Bucket Views from the Input Bucket Views
        /// </summary>
        /// <param name="bucketViews"></param>
        /// <returns></returns>
        public static List<BucketViewInfo> FilterOutPointInTimeBucketViews(List<BucketViewInfo> bucketViews)
        {
            List<BucketViewInfo> filteredBucketView = new List<BucketViewInfo>();
            var bucketApiAccessLayer = new BucketApiAccessLayer(ConnectionString, null);
            var bucketInfos = bucketApiAccessLayer.GetAllExtendedBuckets();
            bucketInfos = bucketInfos?.Where(x => x.IsPointInTime)?.ToList();
            return bucketViews?.Where(x => !x.BucketInfo.Any(y => bucketInfos?.Any(z => z.ID == y.Id) == true))?.ToList();
        }
        public static List<BucketViewInfo> PointInTimeBucketViews(List<BucketViewInfo> bucketViews)
        {
            List<BucketViewInfo> filteredBucketView = new List<BucketViewInfo>();
            var bucketApiAccessLayer = new BucketApiAccessLayer(ConnectionString, null);
            var bucketInfos = bucketApiAccessLayer.GetAllExtendedBuckets();
            bucketInfos = bucketInfos?.Where(x => x.IsPointInTime)?.ToList();
            return bucketViews?.Where(x => x.BucketInfo.Any(y => bucketInfos?.Any(z => z.ID == y.Id) == true))?.ToList();
        }

        public static List<BucketViewInfo> TierPointsBucketViews(List<BucketViewInfo> bucketViews)
        {
            List<BucketViewInfo> filteredBucketView = new List<BucketViewInfo>();
            var bucketApiAccessLayer = new BucketApiAccessLayer(ConnectionString, null);
            var bucketInfos = bucketApiAccessLayer.GetAllExtendedBuckets();
            bucketInfos = bucketInfos?.Where(x => x.IsTierPoints)?.ToList();
            return bucketViews?.Where(x => x.BucketInfo.Any(y => bucketInfos?.Any(z => z.ID == y.Id) == true))?.ToList();
        }

        public static List<BucketViewInfo> FreePlayBucketViews(List<BucketViewInfo> bucketViews)
        {
            List<BucketViewInfo> filteredBucketView = new List<BucketViewInfo>();
            var bucketApiAccessLayer = new BucketApiAccessLayer(ConnectionString, null);
            var bucketInfos = bucketApiAccessLayer.GetAllExtendedBuckets();
            bucketInfos = bucketInfos?.Where(x => x.IsFreeplay)?.ToList();
            return bucketViews?.Where(x => x.BucketInfo.Any(y => bucketInfos?.Any(z => z.ID == y.Id) == true))?.ToList();
        }
        /// <summary>
        /// Get BucketViewInfo based on different conditions.
        /// </summary>
        /// <param name="sessionUserId"></param>
        /// <param name="typeOfBucketView">Enum - defines only consolidated, only default, consolidated and default(excluding consolidated)</param>
        /// <param name="isActiveBucketView">Active bucket-view - true, false or all(null)</param>
        /// <param name="includeBucketInfo">Include complete bucketInfo</param>
        /// <param name="bucketStatusEnumArray">Enum Array(bucket Status) - consider buckets with statuses like: All(null), active, started, notstarted, expired</param>
        /// <param name="bucketSettingsEnumArray">Enum Array(bucket settings) - consider buckets with settings like -All(null),  iscomp, istier etc.</param>
        /// <param name="isPermissionRequired">Is permission required flag</param>
        /// <param name="adGroupIds">AD groups</param>
        /// <returns></returns>
        public static List<BucketViewInfoExt> GetBucketViewInfoExt(int sessionUserId, TypeOfBucketView typeOfBucketView, bool? isActiveBucketView, bool includeBucketInfo,
            BucketStatus[] bucketStatusEnumArray, EBucketSystemSettings[] bucketSettingsEnumArray, bool isPermissionRequired, List<long?> adGroupIds, DateTime currentPropertyDateTime)
        {
            var bucketApiAccessLayer = new BucketApiAccessLayer(ConnectionString, sessionUserId);
            var bucketInfos = bucketApiAccessLayer.GetAllExtendedBuckets();
            var extendedBucketViews = bucketApiAccessLayer.GetAllBucketViews();

            var dictBucketStatus = new Dictionary<int, bool>();
            var dictBucketInfos = new Dictionary<int, Ati.Buckets.Models.BO.BucketStore.BucketInfo>();
            var dictBucketConsolidatedBucketViewMap = new Dictionary<int, List<int>>();
            var dictBucketDefaultBucketViewMap = new Dictionary<int, Ati.Buckets.Models.BO.BucketView.BucketViewInfo>();

            var bucketViewInfoExts = new List<BucketViewInfoExt>();

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, MatchedBucketStatusAndSettings(bkt, bucketStatusEnumArray, bucketSettingsEnumArray, currentPropertyDateTime));
                }
                if (!dictBucketInfos.ContainsKey(bkt.ID))
                {
                    dictBucketInfos.Add(bkt.ID, bkt);
                }
            });

            var bucketViewsWithBucketStatusAndSettingCheck = extendedBucketViews.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id] == true)).ToList();
            bucketViewsWithBucketStatusAndSettingCheck.ForEach(bktBv =>
            {
                bktBv.BucketInfo.ToList().ForEach(bkt =>
                {
                    if (bktBv.IsConsolidatedBucketView)
                    {
                        if (!dictBucketConsolidatedBucketViewMap.ContainsKey(bkt.Id))
                        {
                            var lst = new List<int>() { bktBv.Id };
                            dictBucketConsolidatedBucketViewMap.Add(bkt.Id, lst);
                        }
                        else
                        {
                            dictBucketConsolidatedBucketViewMap[bkt.Id].Add(bktBv.Id);
                        }
                    }
                    if (bktBv.IsDefaultBucketView)
                    {
                        if (!dictBucketDefaultBucketViewMap.ContainsKey(bkt.Id))
                        {
                            dictBucketDefaultBucketViewMap.Add(bkt.Id, bktBv);
                        }
                        else
                        {
                            dictBucketDefaultBucketViewMap[bkt.Id] = bktBv;
                        }
                    }
                });
            });

            if (typeOfBucketView == TypeOfBucketView.OnlyConsolidatedBucketView)
            {
                bucketViewsWithBucketStatusAndSettingCheck = bucketViewsWithBucketStatusAndSettingCheck.Where(x => x.IsConsolidatedBucketView).ToList();
            }
            if (typeOfBucketView == TypeOfBucketView.OnlyDefaultBucketView)
            {
                bucketViewsWithBucketStatusAndSettingCheck = bucketViewsWithBucketStatusAndSettingCheck.Where(x => x.IsDefaultBucketView).ToList();
            }
            if (typeOfBucketView == TypeOfBucketView.ConsolidatedAndDefaultNotInConsolidated)
            {
                var bucketViewConsolidated = bucketViewsWithBucketStatusAndSettingCheck.Where(x => x.IsConsolidatedBucketView).ToList();

                var defaultBucketViews = bucketViewsWithBucketStatusAndSettingCheck.Where(x => x.IsDefaultBucketView && x.BucketInfo.Any(y => !dictBucketConsolidatedBucketViewMap.ContainsKey(y.Id))).ToList();
                bucketViewConsolidated.AddRange(defaultBucketViews);
                bucketViewsWithBucketStatusAndSettingCheck = bucketViewConsolidated;
            }
            if (isActiveBucketView != null)
            {
                bucketViewsWithBucketStatusAndSettingCheck = bucketViewsWithBucketStatusAndSettingCheck.Where(x => x.IsActive).ToList();
            }

            bucketViewsWithBucketStatusAndSettingCheck.ForEach(bv =>
            {
                var bucketViewInfoExt = new BucketViewInfoExt(bv)
                {
                    BucketInfoDetail = new List<Ati.Buckets.Models.BO.BucketStore.BucketInfo>(),
                    AssociatedDefaultBucketViews = new List<BucketViewInfo>()
                };
                bv.BucketInfo.ToList().ForEach(bkt =>
                {
                    if (includeBucketInfo && dictBucketInfos.ContainsKey(bkt.Id))
                    {
                        bucketViewInfoExt.BucketInfoDetail.Add(dictBucketInfos[bkt.Id]);
                    }
                    if (dictBucketDefaultBucketViewMap.ContainsKey(bkt.Id))
                    {
                        var defaultBucketView = dictBucketDefaultBucketViewMap[bkt.Id];
                        if (isPermissionRequired)
                        {
                            var isAuthorized = CheckBucketViewPermission(adGroupIds, defaultBucketView.Id);
                            if (!isAuthorized)
                            {
                                bucketViewInfoExt.IsAuthorized = false;
                            }
                        }

                        if (defaultBucketView != null)
                            bucketViewInfoExt.AssociatedDefaultBucketViews.Add(defaultBucketView);
                    }
                });

                if (!isPermissionRequired || (bucketViewInfoExt.IsAuthorized))
                {
                    bucketViewInfoExts.Add(bucketViewInfoExt);
                }
            });

            return bucketViewInfoExts;
        }


        public static List<BucketViewInfo> CheckBucketViewPermission(this List<BucketViewInfo> allBucketViews, List<BucketViewInfo> bucketViews, List<long> AdGroupValue)
        {
            var adGroupBucketViewMapper = new Dictionary<int, List<long>>();
            var permissionEnabledBucketVeiws = new List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo>();
            try
            {
                Dictionary<int, int> dictDefaultBucketViewBuckets = allBucketViews?
                    .Where(b => b.IsDefaultBucketView)
                    .ToList().ToDictionary(x => x.Id, x => x.BucketInfo.First().Id);

                var dictpermissionEnabledBuckets = new Dictionary<int, List<long>>(); //bucketViewID, all linked AdGroupIds
                var bucketViewAdGroups = BucketPermissionDal.GetAllBucketViewAdGroup(AdGroupValue);
                if (bucketViewAdGroups != null && dictDefaultBucketViewBuckets != null)
                {
                    bucketViewAdGroups.ForEach(p =>
                    {
                        if (p.IsActive && dictDefaultBucketViewBuckets.ContainsKey(p.BucketViewId))
                        {
                            var bucketId = dictDefaultBucketViewBuckets[p.BucketViewId];

                            if (dictpermissionEnabledBuckets.ContainsKey(bucketId))
                            {
                                dictpermissionEnabledBuckets[bucketId].Add(p.AdGroupId.Value);
                            }
                            else
                            {
                                dictpermissionEnabledBuckets.Add(bucketId, new List<long>() { p.AdGroupId.Value });
                            }
                        }
                    });
                }

                if (dictpermissionEnabledBuckets != null)
                {
                    bucketViews.ForEach(b =>
                    {
                        if (b.BucketInfo != null && b.BucketInfo.All(bi => dictpermissionEnabledBuckets.ContainsKey(bi.Id)))
                        {
                            permissionEnabledBucketVeiws.Add(b);

                            if (!adGroupBucketViewMapper.ContainsKey(b.Id))
                            {
                                adGroupBucketViewMapper.Add(b.Id, dictpermissionEnabledBuckets[b.BucketInfo.ToList()[0].Id]);
                            }
                            else
                            {
                                LoggingManager.WriteWarning(string.Format("CheckBucketViewPermission: {0} is already present in dictionary, skipping it", b.Id));
                            }

                        }
                    });
                }

            }
            catch (Exception ex)
            {
                Logger.Error($"CheckBucketViewPermission | CheckBucketViewPermission | {ex.Message}");
            }

            HttpContext.Current.Session["BUCKETVIEWTOADGROUPSMAP"] = adGroupBucketViewMapper;

            return permissionEnabledBucketVeiws;
        }


        private static bool CheckBucketViewPermission(List<long?> adGroupIds, int bucketViewId)
        {
            var bucketViewAdGroups = BucketPermissionDal.GetAllBucketViewAdGroup(null);
            var checkPermission = bucketViewAdGroups.Where(x => x.BucketViewId == bucketViewId && x.IsActive && adGroupIds.Contains(x.AdGroupId)).ToList();
            return checkPermission.Any();
        }

        private static bool MatchedBucketStatusAndSettings(Ati.Buckets.Models.BO.BucketStore.BucketInfo ebucketInfo, BucketStatus[] bucketStatusesEnumArray,
            EBucketSystemSettings[] bucketSystemSettingsEnumArray, DateTime currentDefaultPropertyDateTime)
        {
            bool bucketStatusFlag = bucketStatusesEnumArray == null;
            if (bucketStatusFlag) return true;

            var bucketStatuses = bucketStatusesEnumArray.AsEnumerable<BucketStatus>();
            var ebucket = ebucketInfo;
            var enumerable = bucketStatuses as BucketStatus[] ?? bucketStatuses.ToArray();
            if (!ebucket.IsActive)
            {
                bucketStatusFlag = enumerable.Contains(BucketStatus.Inactive);
            }
            if ((ebucket.EarningEndDateTime != null || ebucket.EarningEndDateTime != DateTime.MinValue)
                && (ebucket.RedeemEndDateTime != null || ebucket.RedeemEndDateTime != DateTime.MinValue)
                && ebucket.EarningEndDateTime < currentDefaultPropertyDateTime
                && ebucket.RedeemEndDateTime < currentDefaultPropertyDateTime)
            {
                bucketStatusFlag = enumerable.Contains(BucketStatus.Expired);
            }
            if (ebucket.EarningBeginDateTime > currentDefaultPropertyDateTime)
            {
                bucketStatusFlag = enumerable.Contains(BucketStatus.NotStarted);
            }

            bucketStatusFlag = enumerable.Contains(ebucket.EarningBeginDateTime <= currentDefaultPropertyDateTime ? BucketStatus.Active : BucketStatus.NotStarted);

            return bucketStatusFlag;
        }
    }

    public static class BucketInfoHelper
    {
        public static (bool, BucketStatus) GetMatchedBucketStatus(
            Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, BucketStatus[] bucketStatusesEnumArray, DateTime currentDefaultPropertyDateTime, bool? isIssue = false, bool? isManageEarnedExchange = false)
        {
                        
            BucketStatus bucketStatus;
            if (!bucketInfo.IsActive)
            {
                bucketStatus = BucketStatus.Inactive;
            }
            else if ((bucketInfo.EarningEndDateTime != null || bucketInfo.EarningEndDateTime != DateTime.MinValue)
                && (bucketInfo.RedeemEndDateTime != null || bucketInfo.RedeemEndDateTime != DateTime.MinValue)
                && bucketInfo.EarningEndDateTime < currentDefaultPropertyDateTime
                && bucketInfo.RedeemEndDateTime < currentDefaultPropertyDateTime)
            {
                bucketStatus = BucketStatus.Expired;
            }
            else if (bucketInfo.EarningBeginDateTime > currentDefaultPropertyDateTime)
            {
                bucketStatus = BucketStatus.NotStarted;
            }
            else if (bucketInfo.EarningBeginDateTime <= currentDefaultPropertyDateTime)
            {
                bucketStatus = BucketStatus.Active;
            }
            else
            {
                bucketStatus = BucketStatus.NotStarted;
            }

            if(isManageEarnedExchange.Value)
            {
                if(bucketInfo.EarningEndDateTime < currentDefaultPropertyDateTime)
                {
                    bucketStatus = BucketStatus.Expired;
                }
            }

            if (bucketStatusesEnumArray == null || !bucketStatusesEnumArray.Any())
            {
                return (true, bucketStatus);
            }
            var bucketStatuses = bucketStatusesEnumArray.AsEnumerable<BucketStatus>();
            if (bucketStatuses.Contains(BucketStatus.Started))
            {
                if (bucketStatus == BucketStatus.Active
                         && bucketInfo.EarningBeginDateTime <= currentDefaultPropertyDateTime)
                {
                    if (isIssue == false || currentDefaultPropertyDateTime >= bucketInfo.RedeemBeginDateTime)
                    {
                        return (true, BucketStatus.Started);
                    }
                }
            }

            var isArrayContainBucketStatus = bucketStatuses.Contains(bucketStatus);
            return (isArrayContainBucketStatus, bucketStatus);
        }

        public static bool IsBucketValid(BucketInfo bucketInfo, DateTime currentPropertyDateTime, bool IsStarted = false)
        {
            var bucketStatuses = !IsStarted ? new[] { BucketStatus.Active } : new[] { BucketStatus.Started };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }
        public static (bool, BucketStatus) GetBucketStatus(BucketInfo bucketInfo, DateTime currentPropertyDateTime, bool IsStarted = false)
        {
            var bucketStatuses = !IsStarted ? new[] { BucketStatus.Active } : new[] { BucketStatus.Started };
            return BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            
        }
    }

    [Serializable]
    public class BucketViewInfoExt
    {
        public BucketViewInfoExt(BucketViewInfo bucketViewInfo)
        {
            this.BucketViewInfo = bucketViewInfo;
        }

        public BucketViewInfo BucketViewInfo { get; set; }

        public List<Ati.Buckets.Models.BO.BucketStore.BucketInfo> BucketInfoDetail { get; set; }

        public List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> AssociatedDefaultBucketViews { get; set; }

        public bool IsAuthorized { get; set; } = true;
    }

    public enum TypeOfBucketView
    {
        OnlyConsolidatedBucketView,
        OnlyDefaultBucketView,
        ConsolidatedAndDefaultNotInConsolidated,
        SingleUserDefinedBucketView
    }
}
