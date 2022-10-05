using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Enums;
using BUSINESS.Utility;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;

namespace BUSINESS.ReportFilterHelper
{
    public class ApiCommandExecuter : ICommandExecuter
    {
        private const string BUCKETS = "BUCKET";
        private const string STATUS = "STATUS";
        private const string LOGINOUTCOME = "LOGINOUTCOME";
        private const string REWARDRULESTATUS = "REWARDRULESTATUS";
        private const string GETCUSTOMCALENDARYEAR = "GETCUSTOMCALENDARYEAR";

        SessionInfo SessionInfo;
        ReportCommandJsonModel _reportCommandJson;
        public ApiCommandExecuter(ReportCommandJsonModel reportCommandJsonModel, SessionInfo sessionInfo)
        {
            SessionInfo = sessionInfo;
            _reportCommandJson= reportCommandJsonModel;
        }
        /// <summary>
        /// Executing different method based on Command Name
        /// </summary>
        /// <param name="reportCommandJsonModel"></param>
        /// <returns></returns>
        public object Execute(DateTime currentPropertyDateTime)
        {
            object lstBind = null;
            switch(_reportCommandJson.CommandName.ToUpper())
            {
                case BUCKETS:
                    List<BucketViewInfo> lstValidBucketViews = BindBuckets(currentPropertyDateTime);
                    lstBind = lstValidBucketViews.OrderBy(x => x.DisplayName);
                    lstBind = BindBuckets(currentPropertyDateTime);
                    break;
                case STATUS:
                    lstBind = BindStatus();
                    break;
                case LOGINOUTCOME:
                    lstBind = LoginOutcome();
                    break;
                case REWARDRULESTATUS:
                    lstBind = BindRewardRuleStatus();
                    break;
                case GETCUSTOMCALENDARYEAR:
                    lstBind = BindCalendarYear();
                    break;

            }
           
            return lstBind;
        }

        private object BindCalendarYear()
        {
            var result=(DataTable)AdministrationReportDAL.GetCalendarYear();
            if (HttpContext.Current.Session["GROUPPERMISSIONS"] != null)
            {
                GroupPermissionInfo _objGroupPermission = (GroupPermissionInfo)HttpContext.Current.Session["GROUPPERMISSIONS"];
                if (_objGroupPermission.VIEWCURRENTCALENDERYEARACTIVITYREPORT)
                {
                    DataRow dr = result.NewRow();
                    dr["CalenderYear"] = DateTime.Now.Year;
                    result.Rows.InsertAt(dr, 0);                    
                }
            }
            return result;
        }

        /// <summary>
        /// Binding Possible Reward Rule Status
        /// </summary>
        /// <returns></returns>
        private object BindRewardRuleStatus()
        {
            Dictionary<string, string> lstStatus = new Dictionary<string, string>();
            lstStatus.Add("All", "All");
            lstStatus.Add("Active", "Active"); 
            lstStatus.Add("AwaitingApproval", "Awaiting Approval");
            lstStatus.Add("InDevelopment", "In Development");
            lstStatus.Add("Inactive", "Inactive");
            return lstStatus;
        }
        private object BindStatus()
        {
            Dictionary<int, string> lstStatus = new Dictionary<int, string>();
            lstStatus.Add(2, "All");
            lstStatus.Add(1, "Active");
            lstStatus.Add(0, "Inactive");
            return lstStatus;
        }

        private object LoginOutcome()
        {
            Dictionary<string, string> lstOutcome = new Dictionary<string, string>();
            lstOutcome.Add("All", "All");
            lstOutcome.Add("Successful", "Successful");
            lstOutcome.Add("Failed", "Failed");
            return lstOutcome;
        }

        private List<BucketViewInfo> BindBuckets(DateTime currentPropertyDateTime)
        {
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewInfo;
            List<BucketViewInfo> lstValidBucketViews = new List<BucketViewInfo>();
            List<BucketViewInfo> extendedBucketViewList = ApiAccess.GetAllBucketViews();
            if (extendedBucketViewList != null)
            {
                extendedBucketViewList = extendedBucketViewList.Where(x =>
                    x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
                lstValidBucketViews = bucketViewInfo = ValidateBucketViews(extendedBucketViewList, currentPropertyDateTime);
            }

            return lstValidBucketViews;
        }

        private List<BucketViewInfo> ValidateBucketViews(List<BucketViewInfo> bucketViewsList, DateTime currentPropertyDateTime)
        {
            List<BucketInfo> BucketInfoCollection = ApiAccess.GetAllExtendedBuckets();
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state
            List<BucketViewInfo> extendedBucketViewList = bucketViewsList;

            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>();
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>();
            Dictionary<long, bool> dictFreePlay = new Dictionary<long, bool>();
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();            
            BucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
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

            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            defaultbucketviews.ForEach(x =>
            {
                int id = x.BucketInfo.FirstOrDefault().Id;
                var info = BucketInfoCollection?.FirstOrDefault(y => y.ID == id);
                if (!dictFreePlay.ContainsKey(x.Id))
                {
                    bool isFreeplay = info != null && info.IsFreeplay;
                    dictFreePlay.Add(x.Id, isFreeplay);
                }
                if (!dictAuthorisation.ContainsKey(x.Id))
                {
                    bool isFunctionAuth = info != null && info.IsFunctionalAuthorization;
                    dictAuthorisation.Add(x.Id, isFunctionAuth);
                }
            });

            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo =SessionInfo; //(SessionInfo)System.Web.HttpContext.Current.Session["UserSessionData"];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = SessionInfo.LoginProperties; //(StringBuilder)System.Web.HttpContext.Current.Session["LoginProperties"];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                    if (objSessionInfo.lstActiveDirGrpInfo != null)
                    {
                        adGroupList = objSessionInfo.lstActiveDirGrpInfo;
                    }
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                    if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                            groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                            groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }

            if (adGroupList != null && adGroupList.Any())
            {
                List<string> lstADGroups = objSessionInfo.ADGroups.ToString().Split(',').ToList();
                if (lstADGroups != null && lstADGroups.Any())
                {
                    foreach (var groupName in lstADGroups)
                    {
                        var adGroup = adGroupList.Where(x => x.GroupName == groupName).FirstOrDefault();
                        if (adGroup != null)
                        {
                            groupList.Add(adGroup.GroupId);
                        }
                    }
                }
            }
            return groupList;
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime, bool IsStarted = false)
        {
            var bucketStatuses = !IsStarted ? new[] { BucketStatus.Active } : new[] { BucketStatus.Started };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }
        public static string ConnectionString { get; } =
           ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;

        private static long SessionUserId
        {
            get
            {
                var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                long.TryParse(loginId, out long loginUserId);
                return loginUserId;
            }
        }
        private static BucketApiAccessLayer ApiAccess
        {
            get
            {
                long? menuId = null;
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                if (long.TryParse(querystringMenuId, out var menuIdValue) && menuIdValue != 0)
                {
                    menuId = menuIdValue;
                }
                return new BucketApiAccessLayer(ConnectionString, SessionUserId, menuId);
            }
        }
    }
}
