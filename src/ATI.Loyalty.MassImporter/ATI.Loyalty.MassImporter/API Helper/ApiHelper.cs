using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.Messages;
using Ati.Buckets.Models.Messages.Request;
using Ati.Buckets.Models.Messages.Request.BulkUploads;
using Ati.BulkUpdateUtility.API_Helper;
using Ati.BulkUpdateUtility.Entities.Enums;
using ATI.BulkUpdateUtility.Logger;
using ATI.Loyalty.Common.Bus;
using ATI.Loyalty.Common.Data.BackendAPIHelper;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using EBBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;

namespace ATI.Loyalty.BulkUpdateUtility.API_Helper
{
    public class ApiHelper
    {
        private const string DbConnectionString = GlobalConstants.LOYALTY_DB;
        private readonly long _userId;
        public string ConnectionString { get; } =
            ConfigurationManager.ConnectionStrings[DbConnectionString].ConnectionString;

        public ApiHelper(long userId)
        {
            this._userId = userId;
        }

        private BucketApiAccessLayer BucketApiAccessLayer => new BucketApiAccessLayer(ConnectionString, this._userId);
        private RestApiHelper RestApiHelper => new RestApiHelper(ConnectionString, LoggingManagerSerilog.Log, this._userId);

        #region " Get Bucket View With Condition "

        public List<EBBucketViewInfo> ValidateBucketViewsWithActiveBucketsOnly()
        {
            var bucketViewsList = BucketApiAccessLayer.GetAllBucketViews()?.Where(b => b.IsActive).ToList();
            var buckets = BucketApiAccessLayer.GetAllExtendedBuckets();
            var extendedBucketViewList = bucketViewsList;

            var dictBucketViewBucketMapping = new Dictionary<int, List<int>>();
            var dictBucketStatus = new Dictionary<int, bool>();

            buckets.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt));
                }
            });

            var bucketViewsWithActiveBuckets = (extendedBucketViewList ?? new List<EBBucketViewInfo>()).Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultBucketViews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();
            defaultBucketViews = defaultBucketViews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();
            defaultBucketViews.AddRange(consolidatedBucketViews);
            return defaultBucketViews.OrderBy(x => x.DisplayName).ToList();
        }

        public List<EBBucketViewInfo> ValidateBucketViews()
        {
            var bucketViewsList = BucketApiAccessLayer.GetAllBucketViews()?.Where(b =>  b.IsActive).ToList();
            var extendedBucketViewList = bucketViewsList;
            extendedBucketViewList = (extendedBucketViewList ?? new List<EBBucketViewInfo>())
                .Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
            var dictBucketViewBucketMapping = new Dictionary<int, List<int>>();
            var consolidatedBucketViews = extendedBucketViewList.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = extendedBucketViewList.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();

            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            defaultbucketviews.AddRange(consolidatedBucketViews);
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, bool IsStarted = false)
        {
            var bucketStatuses = !IsStarted ? new[] { BucketStatus.Active } : new[] { BucketStatus.Started };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses);
            return status;
        }

        /// <summary>
        /// Gets the type of all bucket.
        /// </summary>
        public (List<EBBucketViewInfo>, Dictionary<long, bool>) BucketAdjustmentBucketViews()
        {
            (List<EBBucketViewInfo>, Dictionary<long, bool>) lstValidBucketViews
                = (new List<EBBucketViewInfo>(),new Dictionary<long, bool>());
            List<BucketInfo> BucketInfoCollection = BucketApiAccessLayer.GetAllExtendedBuckets();
            List<EBBucketViewInfo> extendedBucketViewList = BucketApiAccessLayer.GetAllBucketViews();

            if (extendedBucketViewList != null)
            {
                extendedBucketViewList = extendedBucketViewList.Where(x =>
                    x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
                lstValidBucketViews = ValidateBucketViews(extendedBucketViewList, BucketInfoCollection);
            }
            return lstValidBucketViews;
        }
        private (List<EBBucketViewInfo>,Dictionary<long, bool>) ValidateBucketViews(List<EBBucketViewInfo> bucketViewsList, List<BucketInfo> BucketInfoCollection)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<EBBucketViewInfo> extendedBucketViewList = bucketViewsList;

            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            Dictionary<long, bool> dictFreePlay = new Dictionary<long, bool>();
            BucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt));
                }
            });
            var bucketViewsWithActiveBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();            
            defaultbucketviews.AddRange(consolidatedBucketViews);
            defaultbucketviews.ForEach(x =>
            {
                int id = x.BucketInfo.FirstOrDefault().Id;
                var info = BucketInfoCollection?.FirstOrDefault(y => y.ID == id);
                if (!dictFreePlay.ContainsKey(x.Id))
                {
                    bool isFreeplay = info != null && info.IsFreeplay;
                    dictFreePlay.Add(x.Id, isFreeplay);
                }
            });
            return (defaultbucketviews.OrderBy(x => x.DisplayName).ToList(),dictFreePlay);
        }
        #endregion

        #region Bulk Bucket Adjustments - Publish to Transaction Service
        public long AddBucketAdjustment(AddBulkBucketAdjustmentRequestMessage addBulkBucketAdjustmentRequestMessage)
        {
            long result = 1;
            try
            {
                RestApiHelper.PostPublisherMessage(addBulkBucketAdjustmentRequestMessage, "bulkupload", MessageType.AddBulkBucketAdjustment);
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError(MethodBase.GetCurrentMethod().Name, "ApiHelper", ex.ToString());
                result = -1;
            }
            return result;
        }

        #endregion

        #region Issue Comp Bulk Adjustment- Publish to Transaction Service

        public long AddIssueCompAdjustment(IssueBulkCompRequestMessage bulkCompRequestMessage)
        {
            long result = 1;
            try
            {
                RestApiHelper.PostPublisherMessage(bulkCompRequestMessage, "bulkupload", MessageType.IssueBulkComp);
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError(MethodBase.GetCurrentMethod().Name, "ApiHelper", ex.ToString());
                result = -1;
            }
            return result;
        }

        #endregion

        #region Publisher For Patron Logix
        public long PostPublisherMessage(BulkTierUpdateRequestMessage updateRequestMessage)
        {
            long result = 1;
            try
            {
                RestApiHelper.PostPublisherMessage(updateRequestMessage, BusConstant.RoutingKey.BulkTierRoutingKey, "MASSTIERUPDATE");
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError(MethodBase.GetCurrentMethod().Name, "ApiHelper", ex.ToString());
                result = -1;
            }
            return result;
        }

        public long PostMassUpdateMessageMessage(UC_ST_Transaction transactionObject, string routingKey, string transactionType)
        {
            long result = 1;
            try
            {
                RestApiHelper.PostPublisherMessage(transactionObject, routingKey, transactionType);
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError(MethodBase.GetCurrentMethod().Name, "ApiHelper", ex.ToString());
                result = -1;
            }
            return result;
        }

        public long PostPublisherMessageForReprocessRetransmit(ReprocessRetransmitBulkUpdates reprocessRetransmitRequestMessage)
        {
            long result = 1;
            try
            {
                RestApiHelper.PostPublisherMessage(reprocessRetransmitRequestMessage, BusConstant.RoutingKey.BulkUpdatesRoutingKey, "MASSTIERUPDATE");
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError(MethodBase.GetCurrentMethod().Name, "ApiHelper", ex.ToString());
                result = -1;
            }
            return result;
        }
        #endregion

        public List<BucketInfo> GetBuckets()
        { 
            return BucketApiAccessLayer.GetAllExtendedBuckets();
        }
        public bool IsDcompBucket(BucketViewInfo bucketViewInfo)
        {
            var buckets = BucketApiAccessLayer.GetAllExtendedBuckets();
            return buckets?.FirstOrDefault(x => x.BucketViewInfos.Any(y => y.BucketViewId == bucketViewInfo.Id))?.IsPointInTime == true;
            
        }
    }
}