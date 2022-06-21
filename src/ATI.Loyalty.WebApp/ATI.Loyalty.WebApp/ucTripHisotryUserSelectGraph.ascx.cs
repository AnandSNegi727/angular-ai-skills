using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.Enums;
using BUSINESS.ExtendedBucketModels;
using BUSINESS.Manager;
using BUSINESS.Utility;
using Infragistics.UltraChart.Resources.Appearance;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using CommonShared = ATI.Loyalty.Common.Shared;
using Ati.Buckets.Models.BO.TripConfiguration.TripDetailedView;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;

namespace ATI.Loyalty.WebApp
{
    public partial class ucTripHisotryUserSelectGraph : System.Web.UI.UserControl
    {

        #region Variable 
        private enum DateFilter
        {
            /// <summary>
            /// Month to date
            /// </summary>
            MTD = 1,
            /// <summary>
            /// The past month
            /// </summary>
            PastMonth = 2,
            /// <summary>
            /// The past two months
            /// </summary>
            PastTwoMonths = 3,

            /// <summary>
            /// The past Three months
            /// </summary>
            PastThreeMonths = 4,
            /// <summary>
            /// The past six months
            /// </summary>
            PastSixMonths = 5,
            /// <summary>
            /// The Year To Date
            /// </summary>
            YTD = 6,
            /// <summary>
            /// The past year
            /// </summary>
            PastYear = 7,
            /// <summary>
            /// The past Two year
            /// </summary>
            PastTwoYear = 8,
            /// <summary>
            /// Life to date
            /// </summary>
            LTD = 9,
            /// <summary>
            /// The custom
            /// </summary>
            Custom = 10
        }
        private static bool IsTierPointEarn = false;
        private const string DATE_FORMAT = "MM/dd/yyyy";
        private const string TOTAL = "Total";
        private List<EbBucketViewInfo> _bucketViewCollection => BucketApiHandler.ApiAccess.GetAllBucketViews();

        public TripDetailedView TripDetailedView { get; set; }

        private TripDetailedView _tripDetailedView
        {
            get => (ViewState["TripDetailedView"] != null) ? (TripDetailedView)ViewState["TripDetailedView"] : null;
            set => ViewState["TripDetailedView"] = value;
        }

        private List<TripDataPoints> _tripDataPoints
        {
            get => (ViewState["TripDataPoints"] != null) ? (List<TripDataPoints>)ViewState["TripDataPoints"] : null;
            set => ViewState["TripDataPoints"] = value;
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (_tripDetailedView == null)
            {
                _tripDetailedView = ApiHelper.RestApiAccess.GetTripDetailByType(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER, true, true, true);
            }

            if (_tripDataPoints == null || _tripDataPoints.Count == 0)
            {
                _tripDataPoints = ApiHelper.RestApiAccess.GetAllTripDataPoints(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER);
            }

            if (!IsPostBack)
            {
                if (ViewGraph2() > 0)
                {
                    InitialGraph2Setup();
                    divGraph2x.Visible = true;
                    BindDateRange();
                }
                SortDDL(ref this.tdTripDdlRatingType);
                if (Session["IsRedirect"] != null && Convert.ToBoolean(Session["IsRedirect"]))
                {
                    ClearGeneratedColumns();
                    gvTripList.DataSource = null;
                    gvTripList.DataBind();
                    //ddldbTripsDateRange.Items.Insert(0, "Last 1 Month");
                    ddldbTripsDateRange.SelectedIndex = 0;
                    GenerateDataSetForTripHistory();
                }
            }
            else
            {
                //gvTripList.Visible = false;
            }

        }

        private void ClearGeneratedColumns()
        {
            int count = gvTripList.Columns.Count;

            while (count > 1)
            {
                gvTripList.Columns.RemoveAt(count - 1);
                --count;
            }
        }
        private void GenerateDataSetForTripHistory()
        {
            gvTripList.Visible = true;
            var resultSet = new DataTable();
            var dataPoints = _tripDetailedView != null && _tripDetailedView.DataPointAttributeValues.Count > 0
               ? _tripDetailedView.DataPointAttributeValues
               : null;

            List<TripDataPoints> configuredDataPoints = new List<TripDataPoints>();
            if (_tripDataPoints != null && dataPoints != null)
            {
                dataPoints = dataPoints.OrderBy(dp => dp.SortOrder).ToList();
                foreach (var datapoint in dataPoints)
                {
                    if (_tripDataPoints.Any(t => t.TripDataPointID.Equals(datapoint.TripDataPointID)))
                    {
                        var dpoint = _tripDataPoints.Where(d => d.TripDataPointID.Equals(datapoint.TripDataPointID))?.FirstOrDefault();
                        if (dpoint != null && dpoint.TripDataPointID != 0)
                        {
                            var columnName = GetHeaderColumnText(dpoint);
                            resultSet.Columns.Add(new DataColumn(columnName));
                        }
                    }
                }
            }


            // gvTripList.Columns.Add(new BoundField() { HeaderText = columnName });
            //gvTripList.Columns.Add(new BoundField() { HeaderText = "From", DataField = "From" });
            //gvTripList.Columns.Add(new BoundField() { HeaderText = "To", DataField = "To" });
            //gvTripList.Columns.Add(new BoundField() { HeaderText = "Number Of Days Played", DataField = "DaysPlayed" });
            //gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Actual", DataField = "TotalActual" });
            //gvTripList.Columns.Add(new BoundField() { HeaderText = "Average Daily Theo", DataField = "AvgDailyTheo" });

            //DataSet ds = new DataSet();
            //DataTable dt = new DataTable();
            //dt.Columns.Add("TripNumber", typeof(Int64));
            //dt.Columns.Add("From");
            //dt.Columns.Add("To");
            //dt.Columns.Add("DaysPlayed", typeof(Int64));
            //dt.Columns.Add("TotalActual", typeof(decimal));
            //dt.Columns.Add("AvgDailyTheo", typeof(decimal));
            //dt.Rows.Add(15, "01/06/2013", "07/10/2013", 18, 20402.97, 37.39);
            //dt.Rows.Add(16, "09/21/2021", "09/21/2021", 1, 70.70, 71.15);
            //dt.Rows.Add(17, "10/07/2021", "10/07/2021", 1, 10.00, 0.80);
            //dt.Rows.Add(18, "01/20/2022", "01/20/2022", 1, 1500, 154);
            //ds.Tables.Add(dt);
            //gvTripList.DataSource = dt;
            ////Footer Text
            //decimal? total = 0;
            //gvTripList.Columns[0].FooterText = gvTripList.Columns[1].FooterText = string.Empty;
            //gvTripList.Columns[2].FooterText = TOTAL;
            //for (int columnNum = 3; columnNum <= dt.Columns.Count - 1; columnNum++)
            //{
            //    if (dt.Columns[columnNum].DataType.Name == "Int64")
            //    {
            //        gvTripList.Columns[columnNum].FooterText = Convert.ToString(dt.AsEnumerable().Sum(row => row.Field<long?>(dt.Columns[columnNum])));
            //    }
            //    else
            //    {
            //        total = dt.AsEnumerable().Sum(row => row.Field<decimal?>(dt.Columns[columnNum]));
            //        gvTripList.Columns[columnNum].FooterText = (total.ToString() == "0" ? string.Empty : Convert.ToString(total));

            //    }
            //}
            //gvTripList.DataBind();
        }

        private static string GetHeaderColumnText(TripDataPoints dpoint)
        {
            string columnName = dpoint.TripDataPointDisplayName;
            switch (dpoint.TripDataPointDisplayName)
            {
                case AppConstants.ActualWinLoss:
                case AppConstants.Spend:
                case AppConstants.ADS:
                case AppConstants.Theo:
                case AppConstants.AvgDailyTheo:
                case AppConstants.AvgDailyWin:
                case AppConstants.TimePlayed:
                case AppConstants.CoinIn:
                case AppConstants.BuyIn:
                case AppConstants.AverageBet:
                case AppConstants.Jackpot:
                    columnName = $"Total {dpoint.TripDataPointDisplayName}";
                    break;

                default:
                    break;
            }

            return columnName;
        }

        /// <summary>
        /// Binds the date range.
        /// </summary>
        private void BindDateRange()
        {
            var dateRanges = ApiHelper.RestApiAccess.GetAllPeriodAttributes(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER);
            if (dateRanges != null && dateRanges.Count >= 0)
            {
                ddldbTripsDateRange.DataTextField = "TripPeriodAttributeDisplayName";
                ddldbTripsDateRange.DataValueField = "TripPeriodAttributeID";
                ddldbTripsDateRange.DataSource = dateRanges;
                ddldbTripsDateRange.DataBind();
            }
            var li = new ListItem { Text = "Select", Value = "-1" };
            ddldbTripsDateRange.Items.Insert(0, li);

            // TODO : have to revisit once trip summary view screen is done
            //ddldbTripsDateRange.SelectedValue = Convert.ToString((int)DateFilter.LTD);
        }

        private void SortDDL(ref DropDownList objDDL)
        {
            ArrayList textList = new ArrayList();
            ArrayList valueList = new ArrayList();


            foreach (ListItem li in objDDL.Items)
            {
                textList.Add(li.Text);
            }

            textList.Sort();


            foreach (object item in textList)
            {
                string value = objDDL.Items.FindByText(item.ToString()).Value;
                valueList.Add(value);
            }
            objDDL.Items.Clear();

            for (int i = 0; i < textList.Count; i++)
            {
                ListItem objItem = new ListItem(textList[i].ToString(), valueList[i].ToString());
                objDDL.Items.Add(objItem);
            }
        }
        private int ViewGraph2()
        {
            GroupPermissionInfo objGroupPermission;
            int levelView = 0;
            objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            try
            {
                if (objGroupPermission.DATADISPLAYVIEW)
                    levelView = 1;

                if (objGroupPermission.DATADISPLAYCUSTOMVIEW)
                    levelView = 2;
            }
            catch
            { };

            return levelView;
        }

        private void InitialGraph2Setup()
        {
            GetPropertyList();
            GetBucketList();

            // TODO :: cleanup 
            // HideGraphTypes();
            CheckCurrentTrip();
            if (ViewGraph2() > 1)
            {
                SetUserSettings();
                btnTripSave.Visible = true;
            }

        }

        private void CheckCurrentTrip()
        {
            TripManager objTripManager = new TripManager();
            long playerID = Convert.ToInt64(Session["PlayerId"]);

            DataSet ds = objTripManager.USP_UC_PL_TripHistory_getActiveTrip(playerID);
            bool currentTrip = false;

            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            bool.TryParse(dr["openTrip"].ToString(), out currentTrip);
                        }
                    }
                }
            }

            if (currentTrip)
            {
                ddldbTripsDateRange.Items.Insert(0, new ListItem("Current Trip", "1"));
            }
        }

        private void SetUserSettings()
        {

            TripManager objTripManager = new TripManager();

            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            string loginName = objSessionInfo.LoginName;
            DataSet ds;
            ListItem li;

            ds = objTripManager.USP_UC_PL_TripHistory_GetUserSetting(loginName);


            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            switch (dr["settingType"].ToString())
                            {
                                case "dateRange":
                                    if (ddldbTripsDateRange.Items.FindByValue(dr["setting"].ToString()) != null)
                                        ddldbTripsDateRange.SelectedValue = dr["setting"].ToString();
                                    break;

                                case "fromDate":
                                    txtdbTripsCustomFrom.Text = dr["setting"].ToString();
                                    break;

                                case "toDate":
                                    txtdbTripsCustomTo.Text = dr["setting"].ToString();
                                    break;

                                case "property":
                                    li = ddlProperty.Items.FindByValue(dr["setting"].ToString());
                                    if (li != null)
                                    {
                                        li.Selected = true;
                                    }
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Javascipt", "selectAllProp();selectAllBucket();", true);
                                    break;

                                case "bucket":
                                    li = ddlBucket.Items.FindByValue(dr["setting"].ToString());
                                    if (li != null)
                                    {
                                        li.Selected = true;
                                    }
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Javascipt", "selectAllBucket();selectAllProp();", true);
                                    break;

                                case "ratingType":
                                    if (tdTripDdlRatingType.Items.FindByValue(dr["setting"].ToString()) != null)
                                        tdTripDdlRatingType.SelectedValue = dr["setting"].ToString();
                                    break;

                                default:
                                    break;

                            }
                        }
                    }
                }
            }


        }

        private void GetPropertyList()
        {
            PropertyManager objPropertyManager = new PropertyManager();
            DataSet dsProperty = new DataSet();

            DataView dtPropertySort;
            //string defaultPropID;
            //defaultPropID = getDefaultProp();

            dsProperty = objPropertyManager.GetAllProperty(0);

            dtPropertySort = dsProperty.Tables[0].DefaultView;
            dtPropertySort.Sort = "PropertyName asc";

            ddlProperty.DataSource = dtPropertySort;
            ddlProperty.DataValueField = "PropertyID";
            ddlProperty.DataTextField = "PropertyName";
            ddlProperty.DataBind();
        }

        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session["LoginProperties"];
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

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }
            var bucketStatuses = new[] { BucketStatus.Inactive, BucketStatus.Expired, BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        private List<BucketViewInfo> ValidateBucketViews(List<BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<BucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<Ati.Buckets.Models.BO.BucketStore.BucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });

            var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithValidBuckets.Where(x => x.IsConsolidatedBucketView).ToList();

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

            var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            //exclude Freeplay and tier bucket
            List<int> FreePlaybucketViewList = new List<int>();
            List<int> TierbucketViewList = new List<int>();
            defaultbucketviews.ForEach(x =>
            {
                if (x.BucketInfo != null)
                {
                    int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                    var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                    if (info != null && info.IsFreeplay)
                    {
                        FreePlaybucketViewList.Add(x.Id);
                    }
                    if (info != null && info.IsTierPoints)
                    {
                        TierbucketViewList.Add(x.Id);
                    }
                }
            });
            // TODO : need to revisit
            foreach (int ID in FreePlaybucketViewList)
            {
                defaultbucketviews = defaultbucketviews.Where(x => x.Id != ID).ToList();
            }

            foreach (int tierID in TierbucketViewList)
            {
                //ckDataTierPoints.Text = defaultbucketviews?.Where(x => x.Id == tierID)?.ToList()[0]?.DisplayName ?? "Tier Points";
                defaultbucketviews = defaultbucketviews.Where(x => x.Id != tierID).ToList();
            }
            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsDCompBucketView(int bucketViewId)
        {
            bool isDcompBucketView = false;
            List<EbBucketViewInfo> extendedBucketViewList = _bucketViewCollection
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                       )?.ToList();

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                List<EbBucketViewInfo> lstValidBucketViews = ValidateDCompBucketViews(extendedBucketViewList);
                isDcompBucketView = lstValidBucketViews.Any(x => x.Id == bucketViewId);
            }
            return isDcompBucketView;
        }

        private List<EbBucketViewInfo> ValidateDCompBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<EbBucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<EbBucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });
            extendedBucketViewList = BucketViewHelper.PointInTimeBucketViews(extendedBucketViewList);
            var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();

            var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();
            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            Session["DefaultBucketView"] = defaultbucketviews;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private void GetBucketList()
        {
            try
            {
                List<BucketViewInfo> extendedBucketViewList = IsTierPointEarn
                       ? BucketApiHandler.ApiAccess.GetAllBucketViews().Where(x => x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture)).ToList()
                       : BucketApiHandler.ApiAccess.GetAllBucketViews()
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0))?.ToList();

                if (extendedBucketViewList != null && extendedBucketViewList.Any())
                {
                    if (!IsTierPointEarn)
                    {
                        extendedBucketViewList = ValidateBucketViews(extendedBucketViewList);
                    }

                    ddlBucket.DataSource = extendedBucketViewList?.OrderBy(l => l.DisplayName);
                    ddlBucket.DataTextField = "DisplayName";
                    ddlBucket.DataValueField = "Id";
                    ddlBucket.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private string getDefaultProp()
        {
            string propertyID = "";
            if (Session["DefaultProp"] != null)
            {
                PropertyDetailManager propDetailManager = new PropertyDetailManager();
                DataSet DsDefaultProperty = propDetailManager.GetPropertyByPropID(Convert.ToInt64(Session["DefaultProp"]));
                if (DsDefaultProperty.Tables.Count > 0)
                {
                    if (DsDefaultProperty.Tables[0].Rows.Count > 0)
                    {
                        propertyID = DsDefaultProperty.Tables[0].Rows[0]["propertyID"].ToString();
                    }
                }

            }
            return propertyID;
        }

        protected void btntdTripBuildGraph_click(object sender, EventArgs e)
        {
            this.HideTripDetail();
            TripManager objTripManager = new TripManager();
            DateTime startDate, endDate;
            string errorString;
            long playerID = Convert.ToInt64(Session["PlayerId"]);
            List<long> propertyList = GetPropertySelection();
            List<int> bucketList = GetBucketSelection();
            DataSet ds;

            if (ViewGraph2() > 0)
            {
                if (getGraphDates(out startDate, out endDate, out errorString))
                {
                    if (propertyList.Count > 0)
                    {
                        List<PropertyIds> propertyIds = new List<PropertyIds>();
                        propertyList.ForEach(id => propertyIds.Add(new PropertyIds { PropertyId = id }));
                        List<BucketIds> bucketIds = new List<BucketIds>();
                        bucketList.ForEach(id => bucketIds.Add(new BucketIds { BucketId = id }));

                        TripHistoryGetRequest tripHistoryGetRequest = new TripHistoryGetRequest
                        {
                            PlayerID = playerID,
                            FromDate = startDate,
                            ToDate = endDate,
                            PropertyIds = propertyIds,
                            BucketIds = bucketIds
                        };
                        ds = objTripManager.GetTripUserDataDisplay(tripHistoryGetRequest);

                        if (ds != null)
                        {
                            if (ds.Tables.Count > 0)
                            {
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    if (!buildGraph(ds))
                                        errorString += " Please select a Rating Type. ";
                                    else
                                        gvTripList.Visible = true;
                                }
                                else
                                    errorString = "No Play for this Player. ";
                            }
                            else
                                errorString = "No Play for this Player.";
                        }
                        else
                            errorString = "No Play for this Player. ";

                    }
                    else
                        errorString = " Please select a property from the list.";
                }
            }
            else
                errorString = "Insufficient Privileges to view Graph.";

            if (errorString.Length > 0)
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "DashBoard Trip Error", "ShowAlertModalPopup('','Player Trip', '" + errorString + "');", true);
        }

        /// <summary>
        /// Hides the trip detail.
        /// </summary>
        private void HideTripDetail()
        {
            gvTripList.Visible = false;
            gvTripList.DataSource = null;
            gvTripList.DataBind();
        }

        private void AddGridColumns()
        {
            gvTripList.Columns.Clear();

            //Fixed
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Trip Number", DataField = "TripNumber" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "From", DataField = "TripStartDate" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "To", DataField = "TripEndDate" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Number of Days Played", DataField = "numDaysPlayed" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Theo", DataField = "totalTheo" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Actual", DataField = "totalActual" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Avg Daily Theo", DataField = "AvgDailyTheo" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Avg Daily Worth", DataField = "AvgDailyWorth" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Slot Theo", DataField = "totalSlotTheo" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Slot Actual", DataField = "totalSlotActual" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Avg Slot Daily Theo", DataField = "avgSlotDailyTheo" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Avg Slot Daily Worth", DataField = "AvgSlotDailyWorth" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Coin In", DataField = "totalCoinIn" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Slot Time Played", DataField = "TotalSlotTimePlayed" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Pit Theo", DataField = "totalPitTheo" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Pit Actual", DataField = "totalPitActual" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Avg Pit Daily Theo", DataField = "avgPitDailyTheo" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Avg Pit Daily Worth", DataField = "avgPitDailyWorth" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Pit Time Played", DataField = "TotalPitTimePlayed" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Other Theo", DataField = "totalOtherTheo" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Other Actual", DataField = "totalOtherActual" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Total Other Time Played", DataField = "TotalOtherTimePlayed" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Offer Redeemed", DataField = "offerRedeemed" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Non-Gaming Spend", DataField = "NonGamingSpend" });

            List<ListItem> buckets = ddlBucket.Items.Cast<ListItem>()
                .Where(li => li.Selected).ToList();

            foreach (ListItem bucket in buckets)
            {

                if (!IsDCompBucketView(Convert.ToInt32(bucket.Value)))
                {
                    //Slot
                    BoundField c1 = new BoundField()
                    {
                        HeaderText = $"{bucket.Text} Slot Earned",
                        DataField = $"{bucket.Value}SlotEarned"
                    };
                    gvTripList.Columns.Add(c1);

                    BoundField c2 = new BoundField()
                    {
                        HeaderText = $"{bucket.Text} Slot Redeemed",
                        DataField = $"{bucket.Value}SlotRedeemed"
                    };
                    gvTripList.Columns.Add(c2);

                    //Table
                    BoundField c3 = new BoundField()
                    {
                        HeaderText = $"{bucket.Text} Table Earned",
                        DataField = $"{bucket.Value}TableEarned"
                    };
                    gvTripList.Columns.Add(c3);

                    //Non Gaming
                    BoundField c4 = new BoundField()
                    {
                        HeaderText = $"{bucket.Text} Non Gaming Earned",
                        DataField = $"{bucket.Value}NonGamingEarned"
                    };
                    gvTripList.Columns.Add(c4);

                    BoundField c5 = new BoundField()
                    {
                        HeaderText = $"{bucket.Text} Non Gaming Redeemed",
                        DataField = $"{bucket.Value}NonGamingRedeemed"
                    };
                    gvTripList.Columns.Add(c5);

                    //Other
                    BoundField c6 = new BoundField()
                    {
                        HeaderText = $"{bucket.Text} Other Earned",
                        DataField = $"{bucket.Value}OtherEarned"
                    };
                    gvTripList.Columns.Add(c6);

                    BoundField c7 = new BoundField()
                    {
                        HeaderText = $"{bucket.Text} Other Redeemed",
                        DataField = $"{bucket.Value}OtherRedeemed"
                    };
                    gvTripList.Columns.Add(c7);

                    //Adjusted
                    BoundField c8 = new BoundField()
                    {
                        HeaderText = $"{bucket.Text} Adjusted",
                        DataField = $"{bucket.Value}Adjusted"
                    };
                    gvTripList.Columns.Add(c8);

                    //Issued
                    BoundField c9 = new BoundField()
                    {
                        HeaderText = $"{bucket.Text} Issued",
                        DataField = $"{bucket.Value}Issued"
                    };
                    gvTripList.Columns.Add(c9);

                    //Bucket Awards
                    BoundField c11 = new BoundField()
                    {
                        HeaderText = $"{bucket.Text} Award Redeemed",
                        DataField = $"{bucket.Value}AwardRedeemed"
                    };
                    gvTripList.Columns.Add(c11);

                    //Prize Redeemed
                    BoundField c12 = new BoundField()
                    {
                        HeaderText = $"{bucket.Text} Prize Redeemed",
                        DataField = $"{bucket.Value}PrizeRedeemed"
                    };

                    gvTripList.Columns.Add(c12);
                }
                //Comps Redeemed
                BoundField c10 = new BoundField()
                {
                    HeaderText = $"{bucket.Text} POS Redeemed",
                    DataField = $"{bucket.Value}POSRedeemed"
                };

                gvTripList.Columns.Add(c10);
            }
        }

        private DataSet GenerateNewDataset(DataSet ds)
        {
            DataSet newData = new DataSet();
            newData.Tables.Add(new DataTable());

            List<ListItem> buckets = ddlBucket.Items.Cast<ListItem>()
              .Where(li => li.Selected).ToList();

            DataColumn column = new DataColumn() { ColumnName = "TripNumber", DataType = typeof(Int64) };
            newData.Tables[0].Columns.Add(column);
            newData.Tables[0].PrimaryKey = new DataColumn[] { column };
            newData.Tables[0].Columns.Add("TripStartDate", typeof(string));
            newData.Tables[0].Columns.Add("TripEndDate", typeof(string));
            newData.Tables[0].Columns.Add("NumDaysPlayed", typeof(Int64));
            newData.Tables[0].Columns.Add("TotalTheo", typeof(decimal));
            newData.Tables[0].Columns.Add("TotalActual", typeof(decimal));
            newData.Tables[0].Columns.Add("AvgDailyTheo", typeof(decimal));
            newData.Tables[0].Columns.Add("AvgDailyWorth", typeof(decimal));
            newData.Tables[0].Columns.Add("TotalSlotTheo", typeof(decimal));
            newData.Tables[0].Columns.Add("TotalSlotActual", typeof(decimal));
            newData.Tables[0].Columns.Add("AvgSlotDailyTheo", typeof(decimal));
            newData.Tables[0].Columns.Add("AvgSlotDailyWorth", typeof(decimal));
            newData.Tables[0].Columns.Add("TotalCoinIn", typeof(decimal));
            newData.Tables[0].Columns.Add("TotalSlotTimePlayed", typeof(decimal));
            newData.Tables[0].Columns.Add("TotalPitTheo", typeof(decimal));
            newData.Tables[0].Columns.Add("TotalPitActual", typeof(decimal));
            newData.Tables[0].Columns.Add("AvgPitDailyTheo", typeof(decimal));
            newData.Tables[0].Columns.Add("AvgPitDailyWorth", typeof(decimal));
            newData.Tables[0].Columns.Add("TotalPitTimePlayed", typeof(decimal));
            newData.Tables[0].Columns.Add("TotalOtherTheo", typeof(decimal));
            newData.Tables[0].Columns.Add("TotalOtherActual", typeof(decimal));
            newData.Tables[0].Columns.Add("TotalOtherTimePlayed", typeof(decimal));
            newData.Tables[0].Columns.Add("TierPoints", typeof(decimal));
            newData.Tables[0].Columns.Add("OfferRedeemed", typeof(decimal));
            newData.Tables[0].Columns.Add("NonGamingSpend", typeof(decimal));
            newData.Tables[0].Columns.Add("UniversalPromoAdjusted", typeof(decimal));
            newData.Tables[0].Columns.Add("UniversalPromoRedeemed", typeof(decimal));

            foreach (ListItem bucket in buckets)
            {
                if (!IsDCompBucketView(Convert.ToInt32(bucket.Value)))
                {
                    newData.Tables[0].Columns.Add($"{bucket.Value}SlotEarned", typeof(decimal));
                    newData.Tables[0].Columns.Add($"{bucket.Value}SlotRedeemed", typeof(decimal));
                    newData.Tables[0].Columns.Add($"{bucket.Value}TableEarned", typeof(decimal));
                    newData.Tables[0].Columns.Add($"{bucket.Value}NonGamingEarned", typeof(decimal));
                    newData.Tables[0].Columns.Add($"{bucket.Value}NonGamingRedeemed", typeof(decimal));
                    newData.Tables[0].Columns.Add($"{bucket.Value}OtherEarned", typeof(decimal));
                    newData.Tables[0].Columns.Add($"{bucket.Value}OtherRedeemed", typeof(decimal));
                    newData.Tables[0].Columns.Add($"{bucket.Value}Adjusted", typeof(decimal));
                    newData.Tables[0].Columns.Add($"{bucket.Value}Issued", typeof(decimal));

                    newData.Tables[0].Columns.Add($"{bucket.Value}AwardRedeemed", typeof(decimal));
                    newData.Tables[0].Columns.Add($"{bucket.Value}PrizeRedeemed", typeof(decimal));
                }
                newData.Tables[0].Columns.Add($"{bucket.Value}POSRedeemed", typeof(decimal));
            }

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                DataRow r1 = newData.Tables[0].Rows?.Find(row["TripNumber"]) ?? newData.Tables[0].NewRow();
                if (newData.Tables[0].Rows?.Find(row["TripNumber"]) == null)
                {
                    r1["TripNumber"] = row["TripNumber"];
                    r1["TripStartDate"] = row["TripStartDate"];
                    r1["TripEndDate"] = row["TripEndDate"];
                    r1["NumDaysPlayed"] = row["NumDaysPlayed"];
                    r1["TotalTheo"] = row["TotalTheo"];
                    r1["TotalActual"] = row["TotalActual"];
                    r1["AvgDailyTheo"] = row["AvgDailyTheo"];
                    r1["AvgDailyWorth"] = row["AvgDailyWorth"];
                    r1["TotalSlotTheo"] = row["TotalSlotTheo"];
                    r1["TotalSlotActual"] = row["TotalSlotActual"];
                    r1["AvgSlotDailyTheo"] = row["AvgSlotDailyTheo"];
                    r1["AvgSlotDailyWorth"] = row["AvgSlotDailyWorth"];
                    r1["TotalCoinIn"] = row["TotalCoinIn"];
                    r1["TotalSlotTimePlayed"] = row["TotalSlotTimePlayed"];
                    r1["TotalPitTheo"] = row["TotalPitTheo"];
                    r1["TotalPitActual"] = row["TotalPitActual"];
                    r1["AvgPitDailyTheo"] = row["AvgPitDailyTheo"];
                    r1["AvgPitDailyWorth"] = row["AvgPitDailyWorth"];
                    r1["TotalPitTimePlayed"] = row["TotalPitTimePlayed"];
                    r1["TotalOtherTheo"] = row["TotalOtherTheo"];
                    r1["TotalOtherActual"] = row["TotalOtherActual"];
                    r1["TotalOtherTimePlayed"] = row["TotalOtherTimePlayed"];
                    r1["TierPoints"] = string.IsNullOrEmpty(row["TierPoints"].ToString()) ? row["TierPoints"] : GetFormattedAmount(Convert.ToDecimal(row["TierPoints"]), 0);
                    r1["OfferRedeemed"] = row["OfferRedeemed"];
                    r1["NonGamingSpend"] = row["NonGamingSpend"];
                    r1["UniversalPromoAdjusted"] = row["UniversalPromoAdjusted"];
                    r1["UniversalPromoRedeemed"] = row["UniversalPromoRedeemed"];
                }

                //Bucket Specific
                if (row["BucketViewID"] != null && !string.IsNullOrEmpty(row["BucketViewID"].ToString()))
                {
                    try
                    {
                        int bucketViewId = Convert.ToInt32(row["BucketViewID"]);
                        int precision = GetPrecionBasedOnBuckets(bucketViewId);

                        if (!IsDCompBucketView(bucketViewId))
                        {
                            if (row["SlotEarned"] != null)
                            {
                                r1[$"{bucketViewId}SlotEarned"] = GetFormattedAmount((!string.IsNullOrEmpty(row["SlotEarned"].ToString()) ? Convert.ToDecimal(row["SlotEarned"]) : 0), precision);
                            }
                            if (row["SlotRedeemed"] != null)
                            {
                                r1[$"{bucketViewId}SlotRedeemed"] = GetFormattedAmount((!string.IsNullOrEmpty(row["SlotRedeemed"].ToString()) ? Convert.ToDecimal(row["SlotRedeemed"]) : 0), precision);
                            }
                            if (row["TableEarned"] != null)
                            {
                                r1[$"{bucketViewId}TableEarned"] = GetFormattedAmount((!string.IsNullOrEmpty(row["TableEarned"].ToString()) ? Convert.ToDecimal(row["TableEarned"]) : 0), precision);
                            }
                            if (row["OtherEarned"] != null)
                            {
                                r1[$"{bucketViewId}OtherEarned"] = GetFormattedAmount((!string.IsNullOrEmpty(row["OtherEarned"].ToString()) ? Convert.ToDecimal(row["OtherEarned"]) : 0), precision);
                            }
                            if (row["OtherRedeemed"] != null)
                            {
                                r1[$"{bucketViewId}OtherRedeemed"] = GetFormattedAmount((!string.IsNullOrEmpty(row["OtherRedeemed"].ToString()) ? Convert.ToDecimal(row["OtherRedeemed"]) : 0), precision);
                            }
                            if (row["NonGamingEarned"] != null)
                            {
                                r1[$"{bucketViewId}NonGamingEarned"] = GetFormattedAmount((!string.IsNullOrEmpty(row["NonGamingEarned"].ToString()) ? Convert.ToDecimal(row["NonGamingEarned"]) : 0), precision);
                            }
                            if (row["NonGamingRedeemed"] != null)
                            {
                                r1[$"{bucketViewId}NonGamingRedeemed"] = GetFormattedAmount((!string.IsNullOrEmpty(row["NonGamingRedeemed"].ToString()) ? Convert.ToDecimal(row["NonGamingRedeemed"]) : 0), precision);
                            }
                            if (row["Adjusted"] != null)
                            {
                                r1[$"{bucketViewId}Adjusted"] = GetFormattedAmount((!string.IsNullOrEmpty(row["Adjusted"].ToString()) ? Convert.ToDecimal(row["Adjusted"]) : 0), precision);
                            }
                            if (row["AwardRedeemed"] != null)
                            {
                                r1[$"{bucketViewId}AwardRedeemed"] = GetFormattedAmount((!string.IsNullOrEmpty(row["AwardRedeemed"].ToString()) ? Convert.ToDecimal(row["AwardRedeemed"]) : 0), precision);
                            }
                            if (row["PrizeRedeemed"] != null)
                            {
                                r1[$"{bucketViewId}PrizeRedeemed"] = GetFormattedAmount((!string.IsNullOrEmpty(row["PrizeRedeemed"].ToString()) ? Convert.ToDecimal(row["PrizeRedeemed"]) : 0), precision);
                            }
                            if (row["Issued"] != null)
                            {
                                r1[$"{bucketViewId}Issued"] = GetFormattedAmount((!string.IsNullOrEmpty(row["Issued"].ToString()) ? Convert.ToDecimal(row["Issued"]) : 0), precision);
                            }
                        }

                        if (row["CompRedeemed"] != null)
                        {
                            r1[$"{bucketViewId}POSRedeemed"] = GetFormattedAmount((!string.IsNullOrEmpty(row["CompRedeemed"].ToString()) ? Convert.ToDecimal(row["CompRedeemed"]) : 0), precision);
                        }

                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                    }
                }

                if (newData.Tables[0].Rows?.Find(row["TripNumber"]) == null)
                {
                    newData.Tables[0].Rows.Add(r1);
                }
            }

            return newData;
        }

        private int GetPrecionBasedOnBuckets(int bucketViewId)
        {
            int precision = 0;
            try
            {
                BucketViewInfo bucketViews = BucketApiHandler.ApiAccess.GetBucketViewById(bucketViewId, false);

                BucketInfo bucketInfo = BucketApiHandler.ApiAccess.GetBucketById(bucketViews.BucketInfo.SingleOrDefault(x => x.IsPrimaryBucket).Id, false);

                precision = bucketInfo.DataPrecision;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return precision;
        }

        private string GetFormattedAmount(decimal amount, int precision)
        {
            string formattedAmount = string.Empty;
            decimal value = Convert.ToDecimal(amount);
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;
            formattedAmount = value.ToString(decimalFormat);
            return formattedAmount;
        }

        private bool buildGraph(DataSet ds)
        {
            bool hasData = true;
            try
            {
                AddGridColumns();
                ds = GenerateNewDataset(ds);

                int authLevel = ViewGraph2();
                DataTable dt = ds.Tables[0];
                gvTripList.DataSource = dt;

                #region Footer Add

                // Show Footer row 
                decimal? total = 0;
                //1st 3 columns are fixed which will appear always. So for the 1st 2 columns's footer setting blank value and for the third column setting value as "Total"
                gvTripList.Columns[0].FooterText = gvTripList.Columns[1].FooterText = string.Empty;
                gvTripList.Columns[2].FooterText = TOTAL;
                for (int columnNum = 3; columnNum <= dt.Columns.Count - 1; columnNum++)
                {
                    if (dt.Columns[columnNum].DataType.Name == "Int64")
                    {
                        gvTripList.Columns[columnNum].FooterText = Convert.ToString(dt.AsEnumerable().Sum(row => row.Field<long?>(dt.Columns[columnNum])));
                    }
                    else
                    {
                        total = dt.AsEnumerable().Sum(row => row.Field<decimal?>(dt.Columns[columnNum]));
                        gvTripList.Columns[columnNum].FooterText = (total.ToString() == "0" ? string.Empty : Convert.ToString(total));

                    }
                }
                gvTripList.DataBind();

                List<ListItem> buckets = ddlBucket.Items.Cast<ListItem>()
                  .Where(li => li.Selected).ToList();

                #endregion



                foreach (GridViewRow row in gvTripList.Rows)
                {
                    hasData = false;
                    for (int i = 0; i < gvTripList.Columns.Count; i++)
                    {
                        if (gvTripList.Columns[i].Visible)
                        {
                            if (row.Cells[i].Text.Trim().Length > 0 && row.Cells[i].Text != "&nbsp;" && i > 1)
                                hasData = true;
                        }
                    }
                    if (!hasData)
                        row.Visible = false;

                }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Key", "<script>expandChart(true); MakeStaticHeader('" + gvTripList.ClientID + "', 255, 730 , " + 20 + " ,false); </script>", false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return hasData;
        }

        private void hideColumn(string colText, List<ListItem> selectedBuckets = null)
        {
            if (selectedBuckets == null)
            {
                foreach (DataControlField col in gvTripList.Columns)
                {
                    if (col.ToString().ToUpper().Equals(colText, StringComparison.InvariantCultureIgnoreCase))
                    {
                        col.Visible = false;
                    }
                }
            }
            else
            {
                foreach (ListItem bucket in selectedBuckets)
                {
                    string matcBucketName = string.Empty;
                    matcBucketName = (bucket.Text + " " + colText).ToUpper();

                    foreach (DataControlField col in gvTripList.Columns)
                    {
                        if (col.ToString().ToUpper().Equals(matcBucketName, StringComparison.InvariantCultureIgnoreCase))
                        {
                            col.Visible = false;
                        }
                    }
                }
            }
        }

        private NumericSeries buildPointSeries(string label, string column, DataSet ds)
        {
            Infragistics.UltraChart.Resources.Appearance.NumericSeries gwElevSeries = new Infragistics.UltraChart.Resources.Appearance.NumericSeries();
            gwElevSeries.Key = label;
            gwElevSeries.Label = label;
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                float v;
                float.TryParse(dr[column].ToString(), out v);
                gwElevSeries.Points.Add(new NumericDataPoint(v, dr["xAxisLabel"].ToString(), false));
            }
            return gwElevSeries;
        }

        private NumericSeries buildCumulitiveSeries(string label, string column)
        {
            Infragistics.UltraChart.Resources.Appearance.NumericSeries gwElevSeries = new Infragistics.UltraChart.Resources.Appearance.NumericSeries(); //currently place holders, need the data
            return gwElevSeries;

        }
        private NumericSeries buildAvgSeries(string label, string column)
        {
            Infragistics.UltraChart.Resources.Appearance.NumericSeries gwElevSeries = new Infragistics.UltraChart.Resources.Appearance.NumericSeries();//currently place holders, need the data
            return gwElevSeries;
        }

        private List<long> GetPropertySelection()
        {
            List<long> propertyList = new List<long>();
            long propID;
            List<ListItem> selected = ddlProperty.Items.Cast<ListItem>()
                .Where(li => li.Selected).ToList();

            foreach (ListItem li in selected)
            {
                if (long.TryParse(li.Value, out propID))
                    propertyList.Add(propID);
            }
            return propertyList;
        }

        private List<int> GetBucketSelection()
        {
            List<int> bucketList = new List<int>();
            int bucketId;

            List<ListItem> selected = ddlBucket.Items.Cast<ListItem>()
                .Where(li => li.Selected).ToList();

            foreach (ListItem li in selected)
            {
                if (Int32.TryParse(li.Value, out bucketId))
                    bucketList.Add(bucketId);
            }
            return bucketList;
        }

        private bool getGraphDates(out DateTime startDate, out DateTime endDate, out string errorString)
        {
            bool goodDates = true;
            string selValue = ddldbTripsDateRange.SelectedValue;
            errorString = string.Empty;

            startDate = new DateTime(1900, 1, 1);
            endDate = DateTime.Now;
            switch (Convert.ToInt32(ddldbTripsDateRange.SelectedValue))
            {
                case (int)DateFilter.PastMonth:
                    startDate = DateTime.Today.AddMonths(-1).Date;
                    break;
                case (int)DateFilter.PastTwoMonths:
                    startDate = DateTime.Today.AddMonths(-2).Date;
                    break;
                case (int)DateFilter.PastThreeMonths:
                    startDate = DateTime.Today.AddMonths(-3).Date;
                    break;
                case (int)DateFilter.PastSixMonths:
                    startDate = DateTime.Today.AddMonths(-6).Date;
                    break;
                case (int)DateFilter.PastYear:
                    startDate = DateTime.Today.AddYears(-1).Date;
                    break;
                case (int)DateFilter.PastTwoYear:
                    startDate = DateTime.Today.AddYears(-2).Date;
                    break;
                case (int)DateFilter.YTD:
                    int year = DateTime.Now.Year;
                    startDate = new DateTime(year, 1, 1).Date;
                    break;
                case (int)DateFilter.Custom:
                    if (!DateTime.TryParseExact(txtdbTripsCustomFrom.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
                    {
                        goodDates = false;
                        errorString = "Invalid Start Date. Please use MM/DD/YYYY";
                    }
                    else
                    {
                        startDate = startDate.Date;
                    }
                    if (!DateTime.TryParseExact(txtdbTripsCustomTo.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
                    {
                        goodDates = false;
                        errorString = "Invalid End Date. Please use MM/DD/YYYY";
                    }
                    break;
                case (int)DateFilter.MTD:
                    var now = DateTime.Now;
                    startDate = new DateTime(now.Year, now.Month, 1);
                    break;
                default:
                    endDate = DateTime.Now;
                    break;
            }
            return goodDates;
        }

        protected void btnTripSave_click(object sender, EventArgs e)
        {
            TripManager objTripManager = new TripManager();

            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            List<string> settingType = new List<string>();
            List<string> setting = new List<string>();
            DateTime dtHolder;
            string userName = objSessionInfo.LoginName;
            DataSet ds;
            string notify = "Server error, unable to save.";

            setting.Add(ddldbTripsDateRange.SelectedValue);
            settingType.Add("dateRange");

            if (ddldbTripsDateRange.SelectedValue == Convert.ToString((int)DateFilter.Custom))
            {
                DateTime.TryParse(txtdbTripsCustomFrom.Text, out dtHolder);
                setting.Add(dtHolder.ToShortDateString());
                settingType.Add("fromDate");

                DateTime.TryParse(txtdbTripsCustomTo.Text, out dtHolder);
                setting.Add(dtHolder.ToShortDateString());
                settingType.Add("toDate");
            }

            List<ListItem> selected = ddlProperty.Items.Cast<ListItem>()
                .Where(li => li.Selected)
                .ToList();

            foreach (ListItem li in selected)
            {
                setting.Add(li.Value);
                settingType.Add("property");
            }

            List<ListItem> selectedBuckets = ddlBucket.Items.Cast<ListItem>()
                .Where(x => x.Selected)
                .ToList();

            foreach (ListItem item in selectedBuckets)
            {
                setting.Add(item.Value);
                settingType.Add("bucket");
            }

            setting.Add(tdTripDdlRatingType.SelectedValue);
            settingType.Add("ratingType");

            ds = objTripManager.USP_UC_PL_TripHistory_InsertUserSetting(userName, settingType, setting);

            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            if (dr["complete"].ToString() == "1")
                                notify = "Settings Saved. ";
                        }
                    }
                }
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "DashBoard Trip Error", "expandChart(false); ShowAlertModalPopup('','Player Trip', '" + notify + "');", true);
        }

        protected void gvTripList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("EditData"))
            {
                //string parameters = Convert.ToString(e.CommandArgument);
                string parameters = "1|1";
                var tripHistory = (DashBoardTrips)this.Page;
                tripHistory.ClickLinkTrip(parameters);
            }
        }

        protected void btnTripData_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "Trip Data";
            string pageName = "TripData";
            string popupHeight = "400px";

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','lg','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {

        }
    }
}