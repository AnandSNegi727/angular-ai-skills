using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripDetailedView;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Models.BO.Config.TripConfiguration;
using ATI.Loyalty.Models.BO.Config.TripConfiguration.SearchOption;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Enums;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.Enums;
using BUSINESS.Utility;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonShared = ATI.Loyalty.Common.Shared;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;

namespace ATI.Loyalty.WebApp
{
    public partial class ucTripHisotryUserSelectGraph : System.Web.UI.UserControl
    {

        #region Variable 

        private const string DATE_FORMAT = "MM/dd/yyyy";
        private const string TOTAL = "Total";
        private List<EbBucketViewInfo> _bucketViewCollection => BucketApiHandler.ApiAccess.GetAllBucketViews();

        private TripDetailedView _tripDetailedViewConfiguration
        {
            get => (ViewState["TripDetailedView"] != null) ? (TripDetailedView)ViewState["TripDetailedView"] : null;
            set => ViewState["TripDetailedView"] = value;
        }

        private List<TripDataPoints> _allDataPoints
        {
            get => (ViewState["TripDataPoints"] != null) ? (List<TripDataPoints>)ViewState["TripDataPoints"] : null;
            set => ViewState["TripDataPoints"] = value;
        }

        private IEnumerable<PlayerTripDetail> _playerTripDetails
        {
            get => (ViewState["PlayerTripDetail"] != null) ? (IEnumerable<PlayerTripDetail>)ViewState["PlayerTripDetail"] : null;
            set => ViewState["PlayerTripDetail"] = value;
        }

        private IEnumerable<PropertyGroups> _propertyGroups
        {
            get => (ViewState["PropertyGroups"] != null) ? (IEnumerable<PropertyGroups>)ViewState["PropertyGroups"] : null;
            set => ViewState["PropertyGroups"] = value;
        }

        public List<KeyValuePair> _configuredDataPoints
        {
            get => (ViewState["configuredDataPoints"] != null) ? (List<KeyValuePair>)ViewState["configuredDataPoints"] : null;
            set => ViewState["configuredDataPoints"] = value;
        }

        public IEnumerable<PlayerTripHistoryDetail> _playerTripHistoryDetail
        {
            get => (ViewState["PlayerTripHistoryDetail"] != null) ? (IEnumerable<PlayerTripHistoryDetail>)ViewState["PlayerTripHistoryDetail"] : null;
            set => ViewState["PlayerTripHistoryDetail"] = value;
        }

        private List<RatingType> RatingTypes
        {
            get => (ViewState["RatingTypes"] != null) ? (List<RatingType>)ViewState["RatingTypes"] : null;
            set => ViewState["RatingTypes"] = value;
        }


        public string DateFormat
        {
            get
            {
                HiddenField hdnDateFormat = (HiddenField)(this.Parent.Page.Master as PUMA).FindControl("hdnDateFormat");
                if (hdnDateFormat == null) return string.Empty;
                return hdnDateFormat.Value.Replace('D', 'd');
            }
        }

        // TODO: need to get from configuration 
        public int PrecisionValue
        {
            get
            {
                return 4;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (_tripDetailedViewConfiguration == null)
            {
                _tripDetailedViewConfiguration = ApiHelper.RestApiAccess.GetTripDetailByType(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER, true, true, true);
            }

            if (_allDataPoints == null || _allDataPoints.Count == 0)
            {
                _allDataPoints = ApiHelper.RestApiAccess.GetAllTripDataPoints(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER);
            }

            if (!IsPostBack)
            {
                BindDateRange();
                BindRatingTypes();
                BindPropertyGroup();
                BindTripDetailSettings();

                if (Session["IsRedirect"] != null && Convert.ToBoolean(Session["IsRedirect"]))
                {
                    gvTripList.DataSource = null;
                    gvTripList.DataBind();
                }
                BuildGridData();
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
        }

        private void BindRatingTypes()
        {
            try
            {
                if (RatingTypes == null || RatingTypes.Count == 0)
                {
                    List<RatingType> ratingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();
                    ratingTypes.RemoveAll(x => x.RatingTypeName == AppConstants.ManSlotRatingType
                    || x.RatingTypeName == AppConstants.ManTableRatingType
                    || x.RatingTypeName == AppConstants.CardSpendRatingType
                    || x.RatingTypeName == AppConstants.VoidTableRatingType
                    || x.RatingTypeName == AppConstants.OtherRatingType
                    || x.RatingTypeName == AppConstants.Parimutuel);

                    RatingTypes = ratingTypes;
                }

                ddlTripRatingType.Items.Clear();
                if (RatingTypes != null && RatingTypes.Count != 0)
                {
                    ddlTripRatingType.DataSource = RatingTypes.OrderBy(p => p.RatingTypeName);
                    ddlTripRatingType.DataTextField = "RatingTypeName";
                    ddlTripRatingType.DataValueField = "RatingTypeID";
                    ddlTripRatingType.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindPropertyGroup()
        {
            try
            {
                if (_propertyGroups == null || _propertyGroups.Count() == 0)
                {
                    _propertyGroups = ApiHelper.RestApiAccess.GetAllPropertyGroups(true);
                }
                List<PropertyGroups> propertyGroups = _propertyGroups.Where(p => p.Active).ToList();

                ddlProperty.Items.Clear();
                if (propertyGroups != null && propertyGroups.Count != 0)
                {
                    ddlProperty.DataSource = propertyGroups.OrderBy(p => p.Name);
                    ddlProperty.DataTextField = "Name";
                    ddlProperty.DataValueField = "ID";
                    ddlProperty.DataBind();

                    foreach (ListItem item in ddlProperty.Items)
                    {
                        if (item.Value != "-1")
                        {
                            List<Property> PropertyGroupsProperties = propertyGroups.FirstOrDefault(p => p.ID.Equals(Convert.ToInt32(item.Value)))?.PropertyGroupsProperties;
                            if (PropertyGroupsProperties != null && PropertyGroupsProperties.Count > 0)
                            {
                                var str = String.Join(", ", PropertyGroupsProperties.Select(p => p.PropertyName));
                                item.Attributes.Add("title", str);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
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

        private void BindTripDetailSettings()
        {
            if (_tripDetailedViewConfiguration != null)
            {
                // Set date range as per trip detail view configuration 
                if (_tripDetailedViewConfiguration.PeriodAttributeValues != null)
                {
                    var tripPeriodAttributeID = _tripDetailedViewConfiguration.PeriodAttributeValues.FirstOrDefault().TripPeriodAttributeID;
                    if (ddldbTripsDateRange.Items.FindByValue(tripPeriodAttributeID.ToString()) != null)
                    {
                        ddldbTripsDateRange.SelectedValue = tripPeriodAttributeID.ToString();
                    }
                }

                // set property as per trip detail view configuration
                var tripConfigurations = _tripDetailedViewConfiguration.TripConfigurationSettings;
                if (tripConfigurations != null && tripConfigurations.Count > 0
                    && tripConfigurations.Any(x => x.SettingKey.Equals(AppConstants.PropertySettingKey)))
                {
                    foreach (ListItem property in ddlProperty.Items)
                    {
                        bool IsPropertySelected = false;
                        IsPropertySelected = tripConfigurations.Any(x => x.SettingKey.Equals(AppConstants.PropertySettingKey) && x.SettingValue.Equals(property.Value));
                        property.Selected = IsPropertySelected;
                    }
                }

                // set rating type as per trip detail view configuration
                if (tripConfigurations != null && tripConfigurations.Count > 0
                    && tripConfigurations.Any(x => x.SettingKey.Equals(AppConstants.RatingSettingKey)))
                {
                    foreach (ListItem rating in ddlTripRatingType.Items)
                    {
                        bool IsPropertySelected = false;
                        IsPropertySelected = tripConfigurations.Any(x => x.SettingKey.Equals(AppConstants.RatingSettingKey) && x.SettingValue.Equals(rating.Value));
                        rating.Selected = IsPropertySelected;
                    }
                }
            }
        }

        private TripDataSearchOption GetTripSearchOption(long propertyId = 0)
        {
            return new TripDataSearchOption()
            {
                PlayerID = 109172,
                PromoBucketViewID = 102,
                FromDate = Convert.ToDateTime("2022-04-10"),
                ToDate = Convert.ToDateTime("2022-06-30"),
                PropertyID = propertyId,
                UseGamingDate = StaticGlobalInfo.objConfigInfo.UseGamingDateForTrips,
                Properties = GetPropertySelection(),
                TripDataPoints = GetTripDetailDataPoints(),
                RatingTypes = GetTripDetailRatingTypes()
            };
        }

        private List<RatingType> GetTripDetailRatingTypes()
        {
            List<RatingType> ratingTypes = new List<RatingType>();
            if (_tripDetailedViewConfiguration != null
                && _tripDetailedViewConfiguration.TripConfigurationSettings != null && _tripDetailedViewConfiguration.TripConfigurationSettings.Count > 0)
            {
                var ratingTypesConfig = _tripDetailedViewConfiguration.TripConfigurationSettings.Where(t => t.SettingKey.Equals(AppConstants.RatingSettingKey));
                if (ratingTypesConfig != null && ratingTypesConfig.Count() > 0)
                {
                    foreach (var ratingType in ratingTypesConfig)
                    {
                        if (long.TryParse(ratingType.SettingValue, out long ratingTypeId))
                        {
                            ratingTypes.Add(new RatingType() { RatingTypeID = ratingTypeId });
                        }
                    }
                }
            }
            return ratingTypes;
        }

        private List<TripDataPointUserAttributeMapping> GetTripDetailDataPoints()
        {
            var dataPoints = new List<TripDataPointUserAttributeMapping>();
            if (_tripDetailedViewConfiguration != null
               && _tripDetailedViewConfiguration.DataPointAttributeValues != null && _tripDetailedViewConfiguration.DataPointAttributeValues.Count > 0)
            {
                dataPoints = _tripDetailedViewConfiguration.DataPointAttributeValues;
            }
            return dataPoints;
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

        private bool IsBucketValid(EbBucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }
            var bucketStatuses = new[] { BucketStatus.Inactive, BucketStatus.Expired, BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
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

        private List<EbBucketViewInfo> ValidateDCompBucketViews(List<EbBucketViewInfo> bucketViewsList)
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


        }

        private DataSet GenerateNewDataset(DataSet ds)
        {
            DataSet newData = new DataSet();
            newData.Tables.Add(new DataTable());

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

        private List<Property> GetPropertySelection()
        {
            List<Property> propertyList = new List<Property>();

            // TODO :need to select from dropdown list
            propertyList.Add(new Property() { PropertyGroupId = 2, PropertyId = 1 });

            return propertyList;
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

            //setting.Add(ddlRatingType.SelectedValue);
            //settingType.Add("ratingType");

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

        // TODO work in progress 
        private void BuildGridData()
        {
            try
            {
                gvTripList.Visible = true;
                var dataPointIds = new List<byte>();

                var dataPoints = _tripDetailedViewConfiguration != null && _tripDetailedViewConfiguration.DataPointAttributeValues.Count > 0
                   ? _tripDetailedViewConfiguration.DataPointAttributeValues
                   : null;

                if (_allDataPoints != null && dataPoints != null)
                {
                   
                    dataPoints = dataPoints.OrderBy(dp => dp.SortOrder).ToList();

                    _configuredDataPoints = new List<KeyValuePair>();

                    foreach (var datapoint in dataPoints)
                    {
                        if (_allDataPoints.Any(t => t.TripDataPointID.Equals(datapoint.TripDataPointID)))
                        {
                            var dpoint = _allDataPoints.Where(d => d.TripDataPointID.Equals(datapoint.TripDataPointID))?.FirstOrDefault();
                            if (dpoint != null
                                && dpoint.TripDataPointID != 0
                                && !dataPointIds.Contains(dpoint.TripDataPointID))
                            {
                                var columnDisplayName = GetHeaderColumnText(dpoint);
                                _configuredDataPoints.Add(new KeyValuePair() { Key = dpoint.TripDataPointName, Value = columnDisplayName });
                            }
                        }
                    }
                }

                _playerTripHistoryDetail = GetPlayerTrips();


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void GenerateGridColumn(GridView gvTripGrid, TripDataPoints dpoint, string columnDisplayName)
        {
            switch (dpoint.TripDataPointDisplayName)
            {
                case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "ActualWinORLoss" });
                    break;

                case TripDataPointsConstants.SPEND:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "Spend" });
                    break;

                case TripDataPointsConstants.ADS:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "AvgDailySpend" });
                    break;

                case TripDataPointsConstants.THEO:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "Theo" });
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_THEO:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "AvgDailyTheo" });
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_WIN:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "AvgDailyWin" });
                    break;

                case TripDataPointsConstants.TIME_PLAYED:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "TimePlayed" });
                    break;

                case TripDataPointsConstants.COIN_IN:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "CoinIn" });
                    break;

                case TripDataPointsConstants.BUY_IN:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "BuyIn" });
                    break;

                case TripDataPointsConstants.AVERAGE_BET:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "AverageBet" });
                    break;

                // TODO : need clarification in db side 
                //case TripDataPointsConstants.SlotAttPdPayout:
                //    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "" });
                //    break;

                case TripDataPointsConstants.JACKPOT:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "Jackpot" });
                    break;

                case TripDataPointsConstants.NUMBER_OF_RATED_DAYS:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "NumberOfDays" });
                    break;

                case TripDataPointsConstants.UNIVERSAL_PROMO_ADJUSTED:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "UniversalPromoAdjusted" });
                    break;


                case TripDataPointsConstants.TIER_POINTS_ADJUSTMENT:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "TierPointsAdjustment" });
                    break;

                case TripDataPointsConstants.COMP_DOLLERS_USED:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "CompDollarsUsed" });
                    break;

                case TripDataPointsConstants.DISCRETIONARY_COMPS:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "DiscretionaryComps" });
                    break;

                case TripDataPointsConstants.POINTS_REDEEMED:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "PointsRedeemed" });
                    break;

                case TripDataPointsConstants.UNIVERSAL_PROMO_REDEEMED:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "UniversalPromoRedeemed" });
                    break;

                case TripDataPointsConstants.OFFER_REDEEMED:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "OfferRedeemed" });
                    break;

                case TripDataPointsConstants.BUCKET_AWARD_REDEEMED:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "BucketAwardRedeemed" });
                    break;

                case TripDataPointsConstants.PRIZE_REDEEMED:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "PrizeRedeemed" });
                    break;

                case TripDataPointsConstants.POINTS_TO_PROMO:
                    gvTripGrid.Columns.Add(new BoundField() { HeaderText = columnDisplayName, DataField = "PointsToPromo" });
                    break;

                default:
                    break;
            }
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

        private IEnumerable<PlayerTripHistoryDetail> GetPlayerTrips()
        {
            var resultSet = new List<PlayerTripHistoryDetail>();
            var searchOptions = GetTripSearchOption();
            if (_playerTripDetails == null || _playerTripDetails.Count() == 0)
            {
                _playerTripDetails = ApiHelper.RestApiAccess.GetPlayerTripDetail(searchOptions);
            }
            if (_playerTripDetails == null || _playerTripDetails.Count() == 0) return resultSet;

            var playerTripGroups = _playerTripDetails.GroupBy(p => p.TripNumber);
            if (playerTripGroups == null || playerTripGroups.Count() == 0) return resultSet;

            foreach (var tripDetail in playerTripGroups)
            {
                var tripHistory = new PlayerTripHistoryDetail
                {
                    TripNumber = tripDetail.ElementAt(0).TripNumber,
                    TripStartDTO = tripDetail.ElementAt(0).TripStartDTO.ToString(DateFormat),
                    TripEndDTO = tripDetail.ElementAt(0).TripEndDTO.ToString(DateFormat),
                    CoinIn = GetFormattedAmount(tripDetail.Sum(x => x.CoinIn) ?? 0, PrecisionValue),
                    ActualWinORLoss = GetFormattedAmount(tripDetail.Sum(x => x.ActualWinORLoss) ?? 0, PrecisionValue),
                    AverageBet = GetFormattedAmount(tripDetail.Sum(x => x.AverageBet) ?? 0, PrecisionValue),
                    AvgDailySpend = GetFormattedAmount(tripDetail.Sum(x => x.AvgDailySpend) ?? 0, PrecisionValue),
                    AvgDailyTheo = GetFormattedAmount(tripDetail.Sum(x => x.AvgDailyTheo) ?? 0, PrecisionValue),
                    AvgDailyWin = GetFormattedAmount(tripDetail.Sum(x => x.AvgDailyWin) ?? 0, PrecisionValue),
                    Theo = GetFormattedAmount(tripDetail.Sum(x => x.Theo) ?? 0, PrecisionValue),
                    BucketAwardRedeemed = GetFormattedAmount(tripDetail.Sum(x => x.BucketAwardRedeemed) ?? 0, PrecisionValue),
                    BuyIn = GetFormattedAmount(tripDetail.Sum(x => x.BuyIn) ?? 0, PrecisionValue)
                };
                tripHistory.CompDollarsUsed = GetFormattedAmount(tripDetail.Sum(x => x.CompDollarsUsed) ?? 0, PrecisionValue);
                tripHistory.DiscretionaryComps = GetFormattedAmount(tripDetail.Sum(x => x.DiscretionaryComps) ?? 0, PrecisionValue);
                tripHistory.Jackpot = GetFormattedAmount(tripDetail.Sum(x => x.Jackpot) ?? 0, PrecisionValue);
                tripHistory.NumberOfDays = GetNumberOfDays(tripDetail);
                tripHistory.OfferRedeemed = GetFormattedAmount(tripDetail.Sum(x => x.OfferRedeemed) ?? 0, PrecisionValue);
                tripHistory.PointsRedeemed = GetFormattedAmount(tripDetail.Sum(x => x.PointsRedeemed) ?? 0, PrecisionValue);
                tripHistory.PointsToPromo = GetFormattedAmount(tripDetail.Sum(x => x.PointsToPromo) ?? 0, PrecisionValue);
                tripHistory.PrizeRedeemed = GetFormattedAmount(tripDetail.Sum(x => x.PrizeRedeemed) ?? 0, PrecisionValue);
                tripHistory.Spend = GetFormattedAmount(tripDetail.Sum(x => x.Spend) ?? 0, PrecisionValue);
                tripHistory.TierPointsAdjustment = GetFormattedAmount(tripDetail.Sum(x => x.TierPointsAdjustment) ?? 0, PrecisionValue);
                tripHistory.TimePlayed = GetFormattedAmount(tripDetail.Sum(x => x.TimePlayed) ?? 0, PrecisionValue);
                tripHistory.UniversalPromoAdjusted = GetFormattedAmount(tripDetail.Sum(x => x.UniversalPromoAdjusted) ?? 0, PrecisionValue);
                tripHistory.UniversalPromoRedeemed = GetFormattedAmount(tripDetail.Sum(x => x.UniversalPromoRedeemed) ?? 0, PrecisionValue);
                tripHistory.Property = GetPropertyLinks(tripDetail.ToList());

                tripHistory.PlayerTripRatings = GetTripRatings(tripDetail.ToList());
                resultSet.Add(tripHistory);
            }

            return resultSet;
        }

        private IEnumerable<PlayerTripHistoryDetail> GetTripRatings(List<PlayerTripDetail> tripDetails)
        {
            var tripPlayerRatings = new List<PlayerTripHistoryDetail>();
            if (tripDetails == null || tripDetails.Count == 0) return tripPlayerRatings;
            var configuredRatingTypes = _tripDetailedViewConfiguration?.TripConfigurationSettings?.Where(x => x.SettingKey.Equals(AppConstants.RatingSettingKey));

            foreach (var ratingType in configuredRatingTypes)
            {
                var rating = RatingTypes.FirstOrDefault(r => r.RatingTypeID.Equals(Convert.ToInt64(ratingType.SettingValue)));
                if (rating == null) continue;
                tripPlayerRatings.Add(new PlayerTripHistoryDetail()
                {
                    RatingTypeName = rating.RatingTypeName,
                    ActualWinORLoss = GetFormattedAmount(0, PrecisionValue),
                    AverageBet = GetFormattedAmount(0, PrecisionValue),
                    AvgDailySpend = GetFormattedAmount(0, PrecisionValue),
                    AvgDailyTheo = GetFormattedAmount(0, PrecisionValue),
                    AvgDailyWin = GetFormattedAmount(0, PrecisionValue),
                    BucketAwardRedeemed = GetFormattedAmount(0, PrecisionValue),
                    BuyIn = GetFormattedAmount(0, PrecisionValue),
                    CoinIn = GetFormattedAmount(0, PrecisionValue),
                    CompDollarsUsed = GetFormattedAmount(0, PrecisionValue),
                    DiscretionaryComps = GetFormattedAmount(0, PrecisionValue),
                    Jackpot = GetFormattedAmount(0, PrecisionValue),
                    OfferRedeemed = GetFormattedAmount(0, PrecisionValue),
                    PointsRedeemed = GetFormattedAmount(0, PrecisionValue),
                    PointsToPromo = GetFormattedAmount(0, PrecisionValue),
                    PrizeRedeemed = GetFormattedAmount(0, PrecisionValue),
                    Spend = GetFormattedAmount(0, PrecisionValue),
                    Theo = GetFormattedAmount(0, PrecisionValue),
                    TierPointsAdjustment = GetFormattedAmount(0, PrecisionValue),
                    UniversalPromoAdjusted = GetFormattedAmount(0, PrecisionValue),
                    UniversalPromoRedeemed = GetFormattedAmount(0, PrecisionValue),
                });
            }

            var playerRatingGroups = tripDetails.GroupBy(tp => tp.RatingTypeName).ToList();
            if (playerRatingGroups != null && playerRatingGroups.Count() != 0)
            {
                foreach (var ratingGroup in playerRatingGroups)
                {
                    tripPlayerRatings.ForEach(t =>
                    {
                        if (t.RatingTypeName.Equals(ratingGroup.Key))
                        {
                            t.ActualWinORLoss = GetFormattedAmount(ratingGroup.Sum(rg => rg.ActualWinORLoss) ?? 0, PrecisionValue);
                            t.AverageBet = GetFormattedAmount(ratingGroup.Sum(rg => rg.AverageBet) ?? 0, PrecisionValue);
                            t.AvgDailySpend = GetFormattedAmount(ratingGroup.Sum(rg => rg.AvgDailySpend) ?? 0, PrecisionValue);
                            t.AvgDailyTheo = GetFormattedAmount(ratingGroup.Sum(rg => rg.AvgDailyTheo) ?? 0, PrecisionValue);
                            t.AvgDailyWin = GetFormattedAmount(ratingGroup.Sum(rg => rg.AvgDailyWin) ?? 0, PrecisionValue);
                            t.BucketAwardRedeemed = GetFormattedAmount(ratingGroup.Sum(rg => rg.BucketAwardRedeemed) ?? 0, PrecisionValue);
                            t.BuyIn = GetFormattedAmount(ratingGroup.Sum(rg => rg.BuyIn) ?? 0, PrecisionValue);
                            t.CoinIn = GetFormattedAmount(ratingGroup.Sum(rg => rg.CoinIn) ?? 0, PrecisionValue);
                            t.CompDollarsUsed = GetFormattedAmount(ratingGroup.Sum(rg => rg.CompDollarsUsed) ?? 0, PrecisionValue);
                            t.DiscretionaryComps = GetFormattedAmount(ratingGroup.Sum(rg => rg.DiscretionaryComps) ?? 0, PrecisionValue);
                            t.Jackpot = GetFormattedAmount(ratingGroup.Sum(rg => rg.Jackpot) ?? 0, PrecisionValue);
                            t.OfferRedeemed = GetFormattedAmount(ratingGroup.Sum(rg => rg.OfferRedeemed) ?? 0, PrecisionValue);
                            t.PointsRedeemed = GetFormattedAmount(ratingGroup.Sum(rg => rg.PointsRedeemed) ?? 0, PrecisionValue);
                            t.PointsToPromo = GetFormattedAmount(ratingGroup.Sum(rg => rg.PointsToPromo) ?? 0, PrecisionValue);
                            t.PrizeRedeemed = GetFormattedAmount(ratingGroup.Sum(rg => rg.PrizeRedeemed) ?? 0, PrecisionValue);
                            t.Spend = GetFormattedAmount(ratingGroup.Sum(rg => rg.Spend) ?? 0, PrecisionValue);
                            t.Theo = GetFormattedAmount(ratingGroup.Sum(rg => rg.Theo) ?? 0, PrecisionValue);
                            t.TierPointsAdjustment = GetFormattedAmount(ratingGroup.Sum(rg => rg.TierPointsAdjustment) ?? 0, PrecisionValue);
                            t.UniversalPromoAdjusted = GetFormattedAmount(ratingGroup.Sum(rg => rg.UniversalPromoAdjusted) ?? 0, PrecisionValue);
                            t.UniversalPromoRedeemed = GetFormattedAmount(ratingGroup.Sum(rg => rg.UniversalPromoRedeemed) ?? 0, PrecisionValue);
                        }
                    });
                }
            }

            return tripPlayerRatings;
        }

        private string GetPropertyLinks(List<PlayerTripDetail> playerTripDetails)
        {
            // TODO : need to work on property 
            StringBuilder builder = new StringBuilder();
            foreach (var playerTrip in playerTripDetails)
            {

            }

            var propCode = "MDL";
            builder.AppendLine($"<a href='DashboardPlayerEarnings.aspx?UPlayerId=PS200000476' class='nav-link'>{propCode} </a>");

            return propCode;
        }

        private IEnumerable<PlayerTripHistoryDetail> GetTripRatings(long tripNumber)
        {
            var tripRatings = new List<PlayerTripHistoryDetail>();
            if (_playerTripDetails == null || _playerTripDetails.Count() == 0) return tripRatings;
            var playerTrips = _playerTripDetails.Where(x => x.TripNumber == tripNumber).ToList();
            if (playerTrips == null || playerTrips.Count == 0) return tripRatings;
            var ratingGroups = playerTrips.GroupBy(p => p.RatingTypeName);

            foreach (var rating in ratingGroups)
            {
                tripRatings.Add(new PlayerTripHistoryDetail()
                {
                    RatingTypeName = rating.Key,
                    ActualWinORLoss = GetFormattedAmount(rating.Sum(r => r.ActualWinORLoss) ?? 0, 4),
                    AverageBet = GetFormattedAmount(rating.Sum(r => r.AverageBet) ?? 0, 4),
                    AvgDailyTheo = GetFormattedAmount(rating.Sum(r => r.AvgDailyTheo) ?? 0, 4),
                    AvgDailyWin = GetFormattedAmount(rating.Sum(r => r.AvgDailyWin) ?? 0, 4),
                    AvgDailySpend = GetFormattedAmount(rating.Sum(r => r.AvgDailySpend) ?? 0, 4)
                });
            }
            return tripRatings;

        }

        private string GetNumberOfDays(IGrouping<long, PlayerTripDetail> tripDetail)
        {
            var numberOfDays = tripDetail.FirstOrDefault(t => t.NumberOfDays != null || t.NumberOfDays != 0)?.NumberOfDays ?? 0;
            return numberOfDays.ToString();
        }

        protected void GvTripList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string selectedRowValue = gvTripList.DataKeys[e.Row.RowIndex].Value.ToString();
                var gvTripRatings = (GridView)e.Row.FindControl("gvTripRatings");

                if (long.TryParse(selectedRowValue, out long tripNumber))
                {
                    var tripRatings = GetTripRatings(tripNumber);
                    if (tripRatings != null && tripRatings.Count() != 0 && gvTripRatings != null)
                    {
                        gvTripRatings.DataSource = tripRatings;
                        gvTripRatings.DataBind();
                    }
                }
            }
        }

        public string AddChildGridRow(object tripNumber)
        {
            //string formatedString = string.Empty;
            ////if (bucketViewType.ToString().Equals((string)GetLocalResourceObject("BucketType1"), StringComparison.InvariantCultureIgnoreCase))
            ////{
            ////formatedString = String.Format(@"</td></tr><tr id ='tr{0}' class='collapsed-row'><td></td><td colspan='100' style='padding:0px; margin:0px;'>", tripNumber);
            //formatedString = String.Format(@"<tr id ='tr{0}' class='collapsed-row'><td></td><td colspan='3' style='padding:0px; margin:0px;'>", tripNumber);
            ////}
            ////if (bucketViewType.ToString().Equals((string)GetLocalResourceObject("BucketType2"), StringComparison.InvariantCultureIgnoreCase))
            ////{
            ////    formatedString = String.Format(@"</td></tr>", tripNumber);
            ////}
            //return formatedString;

            string formatedString = string.Empty;
            if (tripNumber != null)
            {
                //string id = string.Format("tr{0}", tripNumber.ToString().Split(' ')[0].Replace('/', '-'));
                formatedString = string.Format(@"</td></tr><tr id ='{0}'><td colspan='10' style='padding:0px; margin:0px;'>", tripNumber);
            }
            return formatedString;
        }

        public string GenerateCol(string dataPointName, PlayerTripHistoryDetail tripHistoryDetail, string cssClass = default(string), bool isRating = false)
        {
            cssClass = string.IsNullOrEmpty(cssClass) ? "text-center" : cssClass;
            var result = $"<div class='{cssClass}'>##</div>";
            switch (dataPointName)
            {
                case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                    result = result.Replace("##", tripHistoryDetail.ActualWinORLoss);
                    break;

                case TripDataPointsConstants.SPEND:
                    result = result.Replace("##", tripHistoryDetail.Spend);
                    break;

                case TripDataPointsConstants.ADS:
                    result = result.Replace("##", tripHistoryDetail.AvgDailySpend);
                    break;

                case TripDataPointsConstants.THEO:
                    result = result.Replace("##", tripHistoryDetail.Theo);
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_THEO:
                    result = result.Replace("##", tripHistoryDetail.AvgDailyTheo);
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_WIN:
                    result = result.Replace("##", tripHistoryDetail.AvgDailyWin);
                    break;

                case TripDataPointsConstants.TIME_PLAYED:
                    result = isRating ? result.Replace("##", "-") : result.Replace("##", tripHistoryDetail.TimePlayed);
                    break;

                case TripDataPointsConstants.COIN_IN:
                    result = result.Replace("##", tripHistoryDetail.CoinIn);
                    break;

                case TripDataPointsConstants.BUY_IN:
                    result = result.Replace("##", tripHistoryDetail.BuyIn);
                    break;

                case TripDataPointsConstants.AVERAGE_BET:
                    result = result.Replace("##", tripHistoryDetail.AverageBet);
                    break;

                // TODO : need clarification in db side 
                //case TripDataPointsConstants.SlotAttPdPayout:
                //    result = result.Replace("##", tripHistoryDetail.SlotAttPdPayout);
                //    break;

                case TripDataPointsConstants.JACKPOT:
                    result = result.Replace("##", tripHistoryDetail.Jackpot);
                    break;

                case TripDataPointsConstants.NUMBER_OF_RATED_DAYS:
                    result = isRating ? result.Replace("##", "-") : result.Replace("##", tripHistoryDetail.NumberOfDays);
                    break;

                case TripDataPointsConstants.UNIVERSAL_PROMO_ADJUSTED:
                    result = result.Replace("##", tripHistoryDetail.UniversalPromoAdjusted);
                    break;


                case TripDataPointsConstants.TIER_POINTS_ADJUSTMENT:
                    result = result.Replace("##", tripHistoryDetail.TierPointsAdjustment);
                    break;

                case TripDataPointsConstants.COMP_DOLLERS_USED:
                    result = result.Replace("##", tripHistoryDetail.CompDollarsUsed);
                    break;

                case TripDataPointsConstants.DISCRETIONARY_COMPS:
                    result = result.Replace("##", tripHistoryDetail.DiscretionaryComps);
                    break;

                case TripDataPointsConstants.POINTS_REDEEMED:
                    result = result.Replace("##", tripHistoryDetail.TimePlayed);
                    break;

                case TripDataPointsConstants.UNIVERSAL_PROMO_REDEEMED:
                    result = result.Replace("##", tripHistoryDetail.UniversalPromoRedeemed);
                    break;

                case TripDataPointsConstants.OFFER_REDEEMED:
                    result = result.Replace("##", tripHistoryDetail.OfferRedeemed);
                    break;

                case TripDataPointsConstants.BUCKET_AWARD_REDEEMED:
                    result = result.Replace("##", tripHistoryDetail.BucketAwardRedeemed);
                    break;

                case TripDataPointsConstants.PRIZE_REDEEMED:
                    result = result.Replace("##", tripHistoryDetail.PrizeRedeemed);
                    break;

                case TripDataPointsConstants.POINTS_TO_PROMO:
                    result = result.Replace("##", tripHistoryDetail.PointsToPromo);
                    break;

                default:
                    break;
            }

            return result;
        }
    }
}