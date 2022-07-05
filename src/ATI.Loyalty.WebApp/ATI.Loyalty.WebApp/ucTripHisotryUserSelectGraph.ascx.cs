using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripDetailedView;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.Models.BO.Config.TripConfiguration;
using ATI.Loyalty.Models.BO.Config.TripConfiguration.SearchOption;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonShared = ATI.Loyalty.Common.Shared;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.WebApp.UserControls;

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

        public List<TripPeriodAttributes> _tripPeriodAttributes
        {
            get => (ViewState["TripPeriodAttributes"] != null) ? (List<TripPeriodAttributes>)ViewState["TripPeriodAttributes"] : null;
            set => ViewState["TripPeriodAttributes"] = value;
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

        private string DateFormat
        {
            get
            {
                HiddenField hdnDateFormat = (HiddenField)(this.Parent.Page.Master as PUMA).FindControl("hdnDateFormat");
                if (hdnDateFormat == null) return string.Empty;
                return hdnDateFormat.Value.Replace('D', 'd');
            }
        }

        private int PrecisionValue
        {
            get
            {
                int precisionValue = 4;
                if (Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] != null)
                {
                    var cacheTripSumaryView = (CacheTripSummaryViewConfig)Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG];
                    if (cacheTripSumaryView != null
                        && cacheTripSumaryView.TripSummaryView != null
                        && cacheTripSumaryView.TripSummaryView.TripConfigurationSettings != null)
                    {
                        var settingValue = cacheTripSumaryView.TripSummaryView.TripConfigurationSettings.FirstOrDefault(t => t.SettingKey.Equals(AppConstants.PrecisionSettingKey))?.SettingValue;
                        if (int.TryParse(settingValue, out int precision))
                        {
                            precisionValue = precision;
                        }
                    }
                }
                return precisionValue;
            }
        }

        private long PlayerID => Convert.ToInt64(Session["PlayerId"]);

        private int UniversalPromoBucketViewId => _bucketViewCollection.FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture))?.Id ?? 0;

        private long PropertyId => Convert.ToInt64(Session["DefaultProp"]);

        private TimeZoneInfo LocalZone
        {
            get
            {
                TimeZoneInfo localZone = null;
                if (base.Session["TimeZone"] != null)
                {
                    localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
                }
                return localZone;
            }
        }

        public bool IsDisplayPlayerTripHistory => _playerTripDetails != null && _playerTripDetails.Any();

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
                BuildDataPoints();
                if (IsValidSearch()) { GetPlayerTrips(); }
            }
            ShowHidePeriodValueControl();
        }

        /// <summary>
        /// Binds the date range.
        /// </summary>
        private void BindDateRange()
        {
            if (_tripPeriodAttributes == null || _tripPeriodAttributes.Count == 0)
            {
                _tripPeriodAttributes = ApiHelper.RestApiAccess.GetAllPeriodAttributes(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER);
            }

            if (_tripPeriodAttributes != null && _tripPeriodAttributes.Count >= 0)
            {
                ddldbTripsDateRange.DataTextField = "TripPeriodAttributeDisplayName";
                ddldbTripsDateRange.DataValueField = "TripPeriodAttributeID";
                ddldbTripsDateRange.DataSource = _tripPeriodAttributes;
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

        private void BindTripDetailSettings()
        {
            if (_tripDetailedViewConfiguration != null)
            {
                // Set date range as per trip detail view configuration 
                if (_tripDetailedViewConfiguration.PeriodAttributeValues != null)
                {
                    var periodAttribute = _tripDetailedViewConfiguration.PeriodAttributeValues.FirstOrDefault();
                    if (ddldbTripsDateRange.Items.FindByValue(periodAttribute.TripPeriodAttributeID.ToString()) != null)
                    {
                        ddldbTripsDateRange.SelectedValue = periodAttribute.TripPeriodAttributeID.ToString();
                        txtTripPeriodValue.Text = periodAttribute.Value1;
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

        private TripDataSearchOption GetTripSearchOption()
        {
            DateTime fromDate = DateTime.Now;
            DateTime toDate = DateTime.Now;
            int.TryParse(txtTripPeriodValue.Text, out int value);
            (fromDate, toDate) = GetDateRange(ddldbTripsDateRange.SelectedItem.Text, value);

            return new TripDataSearchOption()
            {
                PlayerID = PlayerID,
                PromoBucketViewID = (short)UniversalPromoBucketViewId,
                FromDate = fromDate,
                ToDate = toDate,
                PropertyID = PropertyId,
                UseGamingDate = StaticGlobalInfo.objConfigInfo.UseGamingDateForTrips,
                Properties = GetPropertySelection(),
                TripDataPoints = GetTripDetailDataPoints(),
                RatingTypes = GetTripDetailRatingTypes()
            };
        }

        private List<RatingType> GetTripDetailRatingTypes()
        {
            List<RatingType> ratingTypes = new List<RatingType>();
            foreach (ListItem item in ddlTripRatingType.Items)
            {
                if (item.Selected && long.TryParse(item.Value, out long raingTypeId))
                {
                    ratingTypes.Add(new RatingType() { RatingTypeID = raingTypeId });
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

        private List<Property> GetPropertySelection()
        {
            List<Property> propertyList = new List<Property>();
            foreach (ListItem item in ddlProperty.Items)
            {
                if (item.Selected && long.TryParse(item.Value, out long pgroupId))
                {
                    var propertyGroup = _propertyGroups.FirstOrDefault(p => p.ID.Equals(pgroupId));
                    propertyList.Add(new Property()
                    {
                        PropertyGroupId = propertyGroup.TransactionPropertyGroupID,
                        PropertyId = propertyGroup.PropertyGroupsProperties.FirstOrDefault().PropertyId,
                    });
                }
            }
            return propertyList;
        }

        // TODO : we have another PBI to save user specific setting 
        protected void btnTripSave_click(object sender, EventArgs e)
        {
            TripManager objTripManager = new TripManager();

            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            List<string> settingType = new List<string>();
            List<string> setting = new List<string>();
            string userName = objSessionInfo.LoginName;
            DataSet ds;
            string notify = "Server error, unable to save.";

            setting.Add(ddldbTripsDateRange.SelectedValue);
            settingType.Add("dateRange");

            List<ListItem> selected = ddlProperty.Items.Cast<ListItem>()
                .Where(li => li.Selected)
                .ToList();

            foreach (ListItem li in selected)
            {
                setting.Add(li.Value);
                settingType.Add("property");
            }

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

        protected void BtnTripHistorySearch_Click(object sender, EventArgs e)
        {
            if (ddldbTripsDateRange.SelectedIndex == 0) return;
            var slectedValue = ddldbTripsDateRange.SelectedItem.Text;
            if (slectedValue != null)
                switch (slectedValue)
                {
                    case AppConstants.CURRENT_TRIP:
                        if (IsValidSearch()) { GetPlayerTrips(true); }
                        updTrips.UpdateMode = UpdatePanelUpdateMode.Conditional;
                        updTrips.Update();
                        break;
                    case AppConstants.LastTripPeriodAttribute:
                    case AppConstants.LastDaysPeriodAttribute:
                    case AppConstants.LastMonthPeriodAttribute:
                    case AppConstants.LTD:
                    case AppConstants.MTD:
                    case AppConstants.YTD:
                        if (IsValidSearch()) { GetPlayerTrips(true); }
                        updTrips.UpdateMode = UpdatePanelUpdateMode.Conditional;
                        updTrips.Update();
                        break;

                    default:
                        break;
                }
        }

        protected void DdldbTripsDateRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowHidePeriodValueControl();
            txtTripPeriodValue.Text = String.Empty;
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {

        }

        private void BuildDataPoints()
        {
            try
            {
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
                                && dpoint.TripDataPointID != 0)
                            {
                                var columnDisplayName = GetHeaderColumnText(dpoint);
                                _configuredDataPoints.Add(new KeyValuePair() { Key = dpoint.TripDataPointName.Trim(), Value = columnDisplayName });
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

        private IEnumerable<PlayerTripHistoryDetail> GetPlayerTrips(bool isCurrentTrip = false)
        {
            var resultSet = new List<PlayerTripHistoryDetail>();
            try
            {
                var searchOptions = GetTripSearchOption();
                _playerTripDetails = ApiHelper.RestApiAccess.GetPlayerTripDetail(searchOptions);
                if (_playerTripDetails == null || _playerTripDetails.Count() == 0) return resultSet;

                var playerTripGroups = _playerTripDetails.OrderByDescending(t => t.TripNumber)?.GroupBy(p => p.TripNumber);
                if (playerTripGroups == null || playerTripGroups.Count() == 0) return resultSet;

                foreach (var tripDetail in playerTripGroups)
                {
                    var tripHistory = new PlayerTripHistoryDetail
                    {
                        TripNumber = tripDetail.ElementAt(0).TripNumber,
                        TripStartDTO = GetLocalDateTime(tripDetail.ElementAt(0).TripStartDTO),
                        TripEndDTO = GetLocalDateTime(tripDetail.ElementAt(0).TripEndDTO),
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
                    tripHistory.NumberOfDays = GetNumberOfDays(tripDetail.ToList());
                    tripHistory.OfferRedeemed = GetFormattedAmount(tripDetail.Sum(x => x.OfferRedeemed) ?? 0, PrecisionValue);
                    tripHistory.PointsRedeemed = GetFormattedAmount(tripDetail.Sum(x => x.PointsRedeemed) ?? 0, PrecisionValue);
                    tripHistory.PrizeRedeemed = GetFormattedAmount(tripDetail.Sum(x => x.PrizeRedeemed) ?? 0, PrecisionValue);
                    tripHistory.Spend = GetFormattedAmount(tripDetail.Sum(x => x.Spend) ?? 0, PrecisionValue);
                    tripHistory.TierPointsAdjustment = GetFormattedAmount(tripDetail.Sum(x => x.TierPointsAdjustment) ?? 0, PrecisionValue);
                    tripHistory.TimePlayed = GetFormattedAmount(tripDetail.Sum(x => x.TimePlayed) ?? 0, PrecisionValue);
                    tripHistory.UniversalPromoAdjusted = GetFormattedAmount(tripDetail.Sum(x => x.UniversalPromoAdjusted) ?? 0, PrecisionValue);
                    tripHistory.UniversalPromoRedeemed = GetFormattedAmount(tripDetail.Sum(x => x.UniversalPromoRedeemed) ?? 0, PrecisionValue);

                    (string propCode, string propName) = GetProperty(tripDetail.ToList());
                    tripHistory.PropertyCode = propCode;
                    tripHistory.PropertyName = propName;

                    tripHistory.PlayerTripRatings = GetTripRatings(tripDetail.ToList());
                    resultSet.Add(tripHistory);
                }
                _playerTripHistoryDetail = resultSet;

                return resultSet;
            }
            catch (Exception ex)
            {
                _playerTripHistoryDetail = new List<PlayerTripHistoryDetail>();
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return resultSet;
        }

        private IEnumerable<PlayerTripHistoryDetail> GetTripRatings(List<PlayerTripDetail> tripDetails)
        {
            var tripPlayerRatings = new List<PlayerTripHistoryDetail>();
            if (tripDetails == null || tripDetails.Count == 0) return tripPlayerRatings;
            var configuredRatingTypes = _tripDetailedViewConfiguration?.TripConfigurationSettings?.Where(x => x.SettingKey.Equals(AppConstants.RatingSettingKey));

            foreach (ListItem item in ddlTripRatingType.Items)
            {
                if (item.Selected
                    && long.TryParse(item.Value, out long ratingTypeId)
                    && RatingTypes.Any(r => r.RatingTypeID.Equals(ratingTypeId)))
                {
                    var rating = RatingTypes.FirstOrDefault(r => r.RatingTypeID.Equals(ratingTypeId));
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

        private (string, string) GetProperty(List<PlayerTripDetail> tripDetails)
        {
            if (tripDetails == null || tripDetails.Count == 0) return (String.Empty, String.Empty);
            List<long> tripPropertyIds = tripDetails.GroupBy(t => t.PropertyID)?.Select(t => t.Key).ToList();
            IEnumerable<Property> porpertyCollection = _propertyGroups.SelectMany(b => b.PropertyGroupsProperties).Distinct();
            List<Property> properties = new List<Property>();

            if (tripPropertyIds == null || tripPropertyIds.Count == 0) return (string.Empty, string.Empty);
            for (int i = 0; i < tripPropertyIds.Count; i++)
            {
                Property property = porpertyCollection.FirstOrDefault(p => p.PropertyId == tripPropertyIds[i]);
                if (property != null
                    && !properties.Any(p => p.PropertyId == property.PropertyId))
                {
                    properties.Add(property);
                }
            }
            string propCode = string.Join(",", properties.Select(p => p.CorpProp));
            string propName = string.Join(",", properties.Select(p => p.PropertyName));
            return (propCode, propName);
        }

        private string GetNumberOfDays(List<PlayerTripDetail> tripDetail)
        {
            var numberOfDays = tripDetail.FirstOrDefault(t => t.NumberOfDays != null && t.NumberOfDays != 0)?.NumberOfDays ?? 0;
            return numberOfDays.ToString();
        }

        public string GenerateCol(string dataPointName, PlayerTripHistoryDetail tripHistoryDetail, bool isRating = false)
        {
            var result = string.Empty;
            switch (dataPointName)
            {
                case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                    result = GetContent(tripHistoryDetail.ActualWinORLoss);
                    break;

                case TripDataPointsConstants.SPEND:
                    result = GetContent(tripHistoryDetail.Spend);
                    break;

                case TripDataPointsConstants.ADS:
                    result = GetContent(tripHistoryDetail.AvgDailySpend);
                    break;

                case TripDataPointsConstants.THEO:
                    result = GetContent(tripHistoryDetail.Theo);
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_THEO:
                    result = GetContent(tripHistoryDetail.AvgDailyTheo);
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_WIN:
                    result = GetContent(tripHistoryDetail.AvgDailyWin);
                    break;

                case TripDataPointsConstants.TIME_PLAYED:
                    result = isRating ? GetContent("-", isRating) : GetContent(tripHistoryDetail.TimePlayed);
                    break;

                case TripDataPointsConstants.COIN_IN:
                    result = GetContent(tripHistoryDetail.CoinIn);
                    break;

                case TripDataPointsConstants.BUY_IN:
                    result = GetContent(tripHistoryDetail.BuyIn);
                    break;

                case TripDataPointsConstants.AVERAGE_BET:
                    result = GetContent(tripHistoryDetail.AverageBet);
                    break;

                case TripDataPointsConstants.JACKPOT:
                    result = GetContent(tripHistoryDetail.Jackpot);
                    break;

                case TripDataPointsConstants.NUMBER_OF_RATED_DAYS:
                    result = isRating ? GetContent("-", isRating) : GetContent(tripHistoryDetail.NumberOfDays);
                    break;

                case TripDataPointsConstants.UNIVERSAL_PROMO_ADJUSTED:
                    result = GetContent(tripHistoryDetail.UniversalPromoAdjusted);
                    break;

                case TripDataPointsConstants.TIER_POINTS_ADJUSTMENT:
                    result = GetContent(tripHistoryDetail.TierPointsAdjustment);
                    break;

                case TripDataPointsConstants.COMP_DOLLERS_USED:
                    result = GetContent(tripHistoryDetail.CompDollarsUsed);
                    break;

                case TripDataPointsConstants.DISCRETIONARY_COMPS:
                    result = GetContent(tripHistoryDetail.DiscretionaryComps);
                    break;

                case TripDataPointsConstants.POINTS_REDEEMED:
                    result = GetContent(tripHistoryDetail.PointsRedeemed);
                    break;

                case TripDataPointsConstants.UNIVERSAL_PROMO_REDEEMED:
                    result = GetContent(tripHistoryDetail.UniversalPromoRedeemed);
                    break;

                case TripDataPointsConstants.OFFER_REDEEMED:
                    result = GetContent(tripHistoryDetail.OfferRedeemed);
                    break;

                case TripDataPointsConstants.BUCKET_AWARD_REDEEMED:
                    result = GetContent(tripHistoryDetail.BucketAwardRedeemed);
                    break;

                case TripDataPointsConstants.PRIZE_REDEEMED:
                    result = GetContent(tripHistoryDetail.PrizeRedeemed);
                    break;

                case TripDataPointsConstants.POINTS_TO_PROMO:
                    result = GetContent(tripHistoryDetail.PointsToPromo);
                    break;

                default:
                    break;
            }

            return result;
        }

        public string GenerateGridFooter()
        {
            StringBuilder stringBuilder = new StringBuilder();
            var result = "<td class='text-center'>##</td>";
            if (_configuredDataPoints.Any() && _playerTripHistoryDetail.Any())
            {
                for (int i = 0; i < _configuredDataPoints.Count; i++)
                {
                    var dataPointName = _configuredDataPoints[i].Key;
                    switch (dataPointName)
                    {
                        case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                            var actualWinOrLoss = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.ActualWinORLoss));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(actualWinOrLoss.ToString())));
                            break;

                        case TripDataPointsConstants.SPEND:
                            var spend = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.Spend));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(spend.ToString())));
                            break;

                        case TripDataPointsConstants.ADS:
                            var avgDailySpend = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.AvgDailySpend));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(avgDailySpend.ToString())));
                            break;

                        case TripDataPointsConstants.THEO:
                            var theo = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.Theo));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(theo.ToString())));
                            break;

                        case TripDataPointsConstants.AVERAGE_DAILY_THEO:
                            var avgDailyTheo = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.AvgDailyTheo));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(avgDailyTheo.ToString())));
                            break;

                        case TripDataPointsConstants.AVERAGE_DAILY_WIN:
                            var avgDailyWin = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.AvgDailyWin));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(avgDailyWin.ToString())));
                            break;

                        case TripDataPointsConstants.TIME_PLAYED:
                            var timePlayed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.TimePlayed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(timePlayed.ToString())));
                            break;

                        case TripDataPointsConstants.COIN_IN:
                            var coinIn = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.CoinIn));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(coinIn.ToString())));
                            break;

                        case TripDataPointsConstants.BUY_IN:
                            var buyIn = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.BuyIn));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(buyIn.ToString())));
                            break;

                        case TripDataPointsConstants.AVERAGE_BET:
                            var averageBet = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.AverageBet));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(averageBet.ToString())));
                            break;

                        case TripDataPointsConstants.JACKPOT:
                            var jackpot = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.Jackpot));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(jackpot.ToString())));
                            break;

                        case TripDataPointsConstants.NUMBER_OF_RATED_DAYS:
                            var numberOfDays = _playerTripHistoryDetail.Sum(p => Convert.ToInt32(p.NumberOfDays));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(numberOfDays.ToString())));
                            break;

                        case TripDataPointsConstants.UNIVERSAL_PROMO_ADJUSTED:
                            var universalPromoAdjusted = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.UniversalPromoAdjusted));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(universalPromoAdjusted.ToString())));
                            break;


                        case TripDataPointsConstants.TIER_POINTS_ADJUSTMENT:
                            var tierPointsAdjustment = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.TierPointsAdjustment));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(tierPointsAdjustment.ToString())));
                            break;

                        case TripDataPointsConstants.COMP_DOLLERS_USED:
                            var compDollarsUsed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.CompDollarsUsed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(compDollarsUsed.ToString())));
                            break;

                        case TripDataPointsConstants.DISCRETIONARY_COMPS:
                            var discretionaryComps = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.DiscretionaryComps));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(discretionaryComps.ToString())));
                            break;

                        case TripDataPointsConstants.POINTS_REDEEMED:
                            var pointsRedeemed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.PointsRedeemed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(pointsRedeemed.ToString())));
                            break;

                        case TripDataPointsConstants.UNIVERSAL_PROMO_REDEEMED:
                            var universalPromoRedeemed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.UniversalPromoRedeemed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(universalPromoRedeemed.ToString())));
                            break;

                        case TripDataPointsConstants.OFFER_REDEEMED:
                            var offerRedeemed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.OfferRedeemed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(offerRedeemed.ToString())));
                            break;

                        case TripDataPointsConstants.BUCKET_AWARD_REDEEMED:
                            var bucketAwardRedeemed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.BucketAwardRedeemed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(bucketAwardRedeemed.ToString())));
                            break;

                        case TripDataPointsConstants.PRIZE_REDEEMED:
                            var prizeRedeemed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.PrizeRedeemed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(prizeRedeemed.ToString())));
                            break;

                        default:
                            break;
                    }
                }
            }

            return stringBuilder.ToString();
        }

        private string GetLocalDateTime(DateTimeOffset dateTime)
        {
            DateTime datetime = (LocalZone != null)
               ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(dateTime.UtcDateTime), LocalZone)
               : dateTime.UtcDateTime.ToLocalTime();

            return datetime.ToString(DateFormat);
        }

        private string GetContent(string amountText, bool isRatingBreakDown = false)
        {
            string result;
            if (amountText.Contains("-") && !isRatingBreakDown)
            {
                amountText = amountText.Replace("-", String.Empty);
                result = $"<div class='text-center error'>({amountText})</div>";
            }
            else
            {
                result = $"<div class='text-center'>{amountText}</div>";
            }

            return result;
        }

        private (DateTime, DateTime) GetDateRange(string periodAttribute, int dynamicValue)
        {
            DateTime currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[CommonShared.GlobalConstants.DEFAULTPROP]));
            DateTime tripEndDate = currentPropertyDateTime;
            DateTime startDate;
            switch (periodAttribute)
            {
                case AppConstants.LastTripPeriodAttribute:
                case AppConstants.LTD:
                    startDate = currentPropertyDateTime.AddMonths(-AppConstants.MaxMonthAllowed);
                    break;
                case AppConstants.LastMonthPeriodAttribute:
                    startDate = currentPropertyDateTime.AddMonths(-dynamicValue);
                    break;
                case AppConstants.LastDaysPeriodAttribute:
                    startDate = currentPropertyDateTime.AddDays(-dynamicValue);
                    break;
                case AppConstants.MTD:
                    startDate = new DateTime(currentPropertyDateTime.Year, currentPropertyDateTime.Month, 1);
                    break;
                case AppConstants.YTD:
                    startDate = new DateTime(currentPropertyDateTime.Year, 1, 1);
                    break;
                default:
                    startDate = currentPropertyDateTime;
                    break;
            }
            return (startDate, tripEndDate);
        }

        private void ShowHidePeriodValueControl()
        {
            dvTripPeriod.Attributes.CssStyle.Add("display", "none");
            if (ddldbTripsDateRange.SelectedIndex == 0) return;
            var slectedValue = ddldbTripsDateRange.SelectedItem.Text;
            if (slectedValue != null)
            {
                switch (slectedValue)
                {
                    case AppConstants.LastDaysPeriodAttribute:
                    case AppConstants.LastMonthPeriodAttribute:
                    case AppConstants.LastTripPeriodAttribute:
                        dvTripPeriod.Attributes.CssStyle.Add("display", "block");
                        break;

                    default:
                        break;
                }
            }
        }

        private bool IsValidSearch()
        {
            bool isValid = true;
            lblMessage.Attributes.Add("class", "");
            var properties = GetPropertySelection();
            var ratingTypes = GetTripDetailRatingTypes();

            if (ddldbTripsDateRange.SelectedIndex == 0)
            {
                isValid = false;
                lblMessage.Text = "Please select Date Range.";
            }
            else if (ratingTypes == null || ratingTypes.Count == 0)
            {
                isValid = false;
                lblMessage.Text = "Please select at least one Rating Type.";
            }
            else if (properties == null || properties.Count == 0)
            {
                isValid = false;
                lblMessage.Text = "Please select at least one Rating Type.";
            }

            if (!isValid)
            {
                lblMessage.Attributes.Add("class", "error");
            }
            return isValid;
        }

    }
}