using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripDetailedView;
using Ati.Buckets.Models.BO.TripConfiguration.TripSummaryView;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Config.TripConfiguration;
using ATI.Loyalty.Models.BO.Config.TripConfiguration.SearchOption;
using ATI.Loyalty.Models.Enums;
using ATI.Loyalty.Models.Enums.Bucket;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.UserControls;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.ExtendedBucketModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonShared = ATI.Loyalty.Common.Shared;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;

namespace ATI.Loyalty.WebApp
{
    public partial class ucTripHisotryUserSelectGraph : BaseUserControl
    {
        #region Variable 

        private const string DATE_FORMAT = "M/d/yyyy";
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";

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

        private TripSummaryView PlayerTripSummaryViewConfig
        {
            get => (ViewState[AppConstants.PLAYER_TRIP_SUMMARY_VIEW_CONFIG] != null) ? (TripSummaryView)ViewState[AppConstants.PLAYER_TRIP_SUMMARY_VIEW_CONFIG] : null;
            set => ViewState[AppConstants.PLAYER_TRIP_SUMMARY_VIEW_CONFIG] = value;
        }

        private string DateFormat
        {
            get
            {
                string DateFormat = string.Empty;
                HiddenField hdnDateFormat = (HiddenField)(this.Parent.Page.Master as PUMA).FindControl("hdnDateFormat");
                if (!string.IsNullOrEmpty(hdnDateFormat.Value))
                    DateFormat = hdnDateFormat.Value.Replace('D', 'd');
                else
                        DateFormat = DATE_FORMAT;
                return DateFormat;
            }
        }

        private string CurrencySymbol
        {
            get
            {
                return AppConstants.TRIPS_CURRENCY_SYMBOL;
            }
        }

        private int PrecisionValue
        {
            get
            {
                int precisionValue = 4;
                var cacheTripSumaryView = GetTripSummaryViewConfiguration();
                if (cacheTripSumaryView != null
                    && cacheTripSumaryView.TripConfigurationSettings != null)
                {
                    var settingValue = cacheTripSumaryView.TripConfigurationSettings.FirstOrDefault(t => t.SettingKey.Equals(AppConstants.PrecisionSettingKey))?.SettingValue;
                    if (int.TryParse(settingValue, out int precision))
                    {
                        precisionValue = precision;
                    }
                }
                return precisionValue;
            }
        }

        private TripSummaryView GetTripSummaryViewConfiguration()
        {
            TripSummaryView tripSummaryViewConfiguration;
            if (PlayerTripSummaryViewConfig != null)
            {
                tripSummaryViewConfiguration = PlayerTripSummaryViewConfig;
            }
            else
            {
                tripSummaryViewConfiguration = ApiHelper.RestApiAccess.GetTripViews(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER, true, true, true);
                PlayerTripSummaryViewConfig = tripSummaryViewConfiguration;
            }
            return tripSummaryViewConfiguration;
        }

        private long PlayerID => Convert.ToInt64(Session["PlayerId"]);

        private int UniversalPromoBucketViewId => _bucketViewCollection.FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture))?.Id ?? 0;

        public bool IsDisplayPlayerTripHistory => _playerTripHistoryDetail != null && _playerTripHistoryDetail.Any();

        GroupPermissionInfo objGroupPermission;

        private int SessionUserId => Convert.ToInt32(Session["LoginUserId"]);

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GROUP_PERMISSIONS] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
            }
            if (!IsPostBack)
            {
                // Prepare UI (dropdowns/columns) but do NOT load trip data here.
                EnsureUiInitialized();
            }
            ShowHidePeriodValueControl();
            EnableDisableControl();
            ddlProperty.SetDropdownTitle(_propertyGroups);
            CheckBreakDownDataPointEnabled();
        }

        private void EnsureUiInitialized()
        {
            InitializeConfiguration();

            // Bind dropdowns so UI is not empty when the tab is shown.
            BindDateRange();
            BindRatingTypes();
            BindPropertyGroup();

            bool isNavigation = false;
            if (!string.IsNullOrEmpty(Request.QueryString[AppConstants.IS_TRIP_SUMMARY_NAVIGATION]))
            {
                isNavigation = Convert.ToBoolean(Request.QueryString[AppConstants.IS_TRIP_SUMMARY_NAVIGATION]);
            }

            if (_tripDetailedViewConfiguration != null &&
                !_tripDetailedViewConfiguration.DataPointAttributeValues.IsNullOrEmpty() &&
                !_tripDetailedViewConfiguration.PeriodAttributeValues.IsNullOrEmpty() &&
                !_tripDetailedViewConfiguration.TripConfigurationSettings.IsNullOrEmpty())
            {
                if (!isNavigation)
                {
                    BindTripDetailSettings();
                }
                else
                {
                    BindTripSummarySelectedPoints();
                }

                // This populates _configuredDataPoints, so the grid header is ready.
                BuildDataPoints();
            }
        }

        /// <summary>
        /// Called by parent when Trip Details tab is clicked.
        /// </summary>
        public void LoadTrips()
        {
            try
            {
                // IMPORTANT: do not null this out; it affects configured datapoints.
                // Session[AppConstants.TRIP_DATA_POINT] = null;

                // Make sure dropdowns/config are in place (safe for async postback too).
                EnsureUiInitialized();

                if (IsValidSearch(validatePropertyRating: false))
                {
                    GetPlayerTrips();
                }

                updTrips.UpdateMode = UpdatePanelUpdateMode.Conditional;
                updTrips.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
    
        private void InitializeConfiguration()
        {
            try
            {
                if (_tripDetailedViewConfiguration == null)
                {
                    _tripDetailedViewConfiguration = ApiHelper.RestApiAccess.GetTripDetailByType(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER, true, true, true, SessionUserId);
                }

                if (_allDataPoints == null || _allDataPoints.Count == 0)
                {
                    _allDataPoints = ApiHelper.RestApiAccess.GetAllTripDataPoints(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Binds the date range.
        /// </summary>
        private void BindDateRange()
        {
            try
            {
                if (_tripPeriodAttributes == null || _tripPeriodAttributes.Count == 0)
                {
                    _tripPeriodAttributes = ApiHelper.RestApiAccess.GetAllPeriodAttributes(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER);
                }

                if (!_tripPeriodAttributes.IsNullOrEmpty())
                {
                    ddldbTripsDateRange.DataSource = _tripPeriodAttributes;//.ExcludeDateRange(new List<string> { AppConstants.LTD,AppConstants.Custom });
                    ddldbTripsDateRange.DataTextField = "TripPeriodAttributeDisplayName";
                    ddldbTripsDateRange.DataValueField = "TripPeriodAttributeID";
                    ddldbTripsDateRange.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindRatingTypes()
        {
            try
            {
                if (RatingTypes == null || RatingTypes.Count == 0)
                {
                    List<RatingType> ratingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();
                    ratingTypes.RemoveAll(x => x.RatingTypeName.IsIn(AppConstants.ManSlotRatingType
                   , AppConstants.ManTableRatingType
                   , AppConstants.CardSpendRatingType
                   , AppConstants.VoidTableRatingType
                   , AppConstants.OtherRatingType
                   , AppConstants.Parimutuel));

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
                if (_propertyGroups.IsNullOrEmpty())
                {
                    _propertyGroups = ApiHelper.RestApiAccess.GetAllPropertyGroups(true);
                }
                List<PropertyGroups> propertyGroups = _propertyGroups?.Where(p => p.Active).ToList();

                ddlProperty.Items.Clear();
                if (propertyGroups != null && propertyGroups.Count != 0)
                {
                    ddlProperty.DataSource = propertyGroups.OrderBy(p => p.Name);
                    ddlProperty.DataTextField = "Name";
                    ddlProperty.DataValueField = "ID";
                    ddlProperty.DataBind();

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
                if (!_tripDetailedViewConfiguration.PeriodAttributeValues.IsNullOrEmpty())
                {
                    var periodAttribute = _tripDetailedViewConfiguration.PeriodAttributeValues.FirstOrDefault();
                    if (ddldbTripsDateRange.Items.FindByValue(periodAttribute.TripPeriodAttributeID.ToString()) != null)
                    {
                        ddldbTripsDateRange.SelectedValue = periodAttribute.TripPeriodAttributeID.ToString();
                        txtTripPeriodValue.Text = periodAttribute.Value1;
                        txtFromDate.Text= periodAttribute.Value1;
                        txtToDate.Text= periodAttribute.Value2;
                        SetDateRangeInputFieldAttributes(ddldbTripsDateRange.SelectedItem.Text);
                    }
                }

                // set property as per trip detail view configuration
                var tripConfigurations = _tripDetailedViewConfiguration.TripConfigurationSettings;
                if (!tripConfigurations.IsNullOrEmpty()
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
                if (!tripConfigurations.IsNullOrEmpty()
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

        /// <summary>
        /// This method sets the values coming from trip summary screen to trip history controls.
        /// </summary>
        private void BindTripSummarySelectedPoints()
        {
            try
            {
                if (Request.QueryString[AppConstants.TRIP_DATE_RANGE] != null)
                {
                    var DateRange = Convert.ToString(Request.QueryString[AppConstants.TRIP_DATE_RANGE]);

                    // Set date range and period value as per query string 
                    if (!_tripPeriodAttributes.IsNullOrEmpty())
                    {
                        var tripPeriodAttribute = _tripPeriodAttributes.Where(x => x.TripPeriodAttributeDisplayName.Equals(DateRange)).FirstOrDefault();
                        if (tripPeriodAttribute != null)
                        {
                            ddldbTripsDateRange.SelectedValue = tripPeriodAttribute.TripPeriodAttributeID.ToString();
                        }
                    }

                    var Value = Convert.ToString(Request.QueryString[AppConstants.TRIP_PERIOD_VALUE]);
                    txtTripPeriodValue.Text = Value;
                }

                if (Session[AppConstants.TRIP_SELECTED_PROPERTIES] != null)
                {
                    List<long> selectedProperties = (List<long>)Session[AppConstants.TRIP_SELECTED_PROPERTIES];
                    if (selectedProperties != null && selectedProperties.Count > 0)
                    {
                        foreach (ListItem property in ddlProperty.Items)
                        {
                            bool IsPropertySelected = false;
                            IsPropertySelected = selectedProperties.Any(x => x == Convert.ToInt64(property.Value));
                            property.Selected = IsPropertySelected;
                        }
                    }
                }

                if (Session[AppConstants.TRIP_SELECTED_RATING_TYPE] != null)
                {
                    List<RatingType> selectedRatings = (List<RatingType>)Session[AppConstants.TRIP_SELECTED_RATING_TYPE];
                    if (selectedRatings != null && selectedRatings.Count > 0)
                    {
                        foreach (ListItem rating in ddlTripRatingType.Items)
                        {
                            bool IsPropertySelected = false;
                            IsPropertySelected = selectedRatings.Any(x => x.RatingTypeID == Convert.ToInt64(rating.Value));
                            rating.Selected = IsPropertySelected;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private TripDataSearchOption GetTripSearchOption()
        {
            DateTime fromDate = DateTime.Now;
            DateTime toDate = DateTime.Now;
            int.TryParse(txtTripPeriodValue.Text, out int value);
            (fromDate, toDate) = GetDateRange(ddldbTripsDateRange.SelectedItem.Text, value);

            var selectedProperties = GetPropertySelection();
            if (selectedProperties.Count == 0)
                selectedProperties = GetPropertySelection(includeAllProperties: true);

            var selectedRatingTypes = GetTripDetailRatingTypes();
            if (selectedRatingTypes.Count == 0)
                selectedRatingTypes = GetTripDetailRatingTypes(includeAllRatingTypes: true);

            return new TripDataSearchOption()
            {
                PlayerID = PlayerID,
                PromoBucketViewID = (short)UniversalPromoBucketViewId,
                FromDate = fromDate,
                ToDate = toDate.AddDays(1),
                UseGamingDate = StaticGlobalInfo.objConfigInfo.UseGamingDateForTrips,
                Properties = selectedProperties,
                TripDataPoints = GetTripDetailDataPoints(),
                RatingTypes = selectedRatingTypes,
                LastTripCount = ddldbTripsDateRange.SelectedItem.Text.Equals(AppConstants.LastTripPeriodAttribute, StringComparison.InvariantCulture) ? Convert.ToInt16(txtTripPeriodValue.Text) : (short)0
            };
        }

        private List<RatingType> GetTripDetailRatingTypes(bool includeAllRatingTypes = false)
        {
            List<RatingType> ratingTypes = new List<RatingType>();
            foreach (ListItem item in ddlTripRatingType.Items)
            {
                if ((item.Selected || includeAllRatingTypes) && long.TryParse(item.Value, out long raingTypeId))
                {
                    ratingTypes.Add(new RatingType() { RatingTypeID = raingTypeId });
                }
            }
            return ratingTypes;
        }

        private List<TripDataPointUserAttributeMapping> GetTripDetailDataPoints()
        {
            var dataPoints = new List<TripDataPointUserAttributeMapping>();
            if (Session[AppConstants.TRIP_DATA_POINT] != null
                && Session[AppConstants.TRIP_DATA_POINT] is List<TripDataPointUserAttributeMapping>)
            {
                dataPoints = (List<TripDataPointUserAttributeMapping>)Session[AppConstants.TRIP_DATA_POINT];

                if (_tripDetailedViewConfiguration != null)
                {
                    _tripDetailedViewConfiguration.DataPointAttributeValues = dataPoints;
                }
            }

            if (dataPoints.IsNullOrEmpty()
                && _tripDetailedViewConfiguration != null
                && !_tripDetailedViewConfiguration.DataPointAttributeValues.IsNullOrEmpty())
            {
                dataPoints = _tripDetailedViewConfiguration.DataPointAttributeValues;
            }
            return dataPoints;
        }

        private List<Property> GetPropertySelection(bool includeAllProperties = false)
        {
            List<Property> propertyList = new List<Property>();
            foreach (ListItem item in ddlProperty.Items)
            {
                if ((item.Selected || includeAllProperties) && long.TryParse(item.Value, out long pgroupId))
                {
                    var propertyGroup = _propertyGroups.FirstOrDefault(p => p.ID.Equals(pgroupId));
                    if (!propertyList.Any(p => p.PropertyGroupId.Equals(propertyGroup.TransactionPropertyGroupID)))
                    {
                        propertyList.Add(new Property()
                        {
                            PropertyGroupId = propertyGroup.TransactionPropertyGroupID,
                            PropertyId = propertyGroup.PropertyGroupsProperties.FirstOrDefault().PropertyId,
                        });
                    }
                }
            }
            return propertyList;
        }

        protected void BtnTripData_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "Trip Data";
            string pageName = "TripData";
            string popupHeight = "400px";

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}&tripDataPointType={CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER}','','','lg','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void BtnTripSave_click(object sender, EventArgs e)
        {
            try
            {
                var userTripDetailConfiguration = CreateTripDetailData();
                long result = 0;
                if (IsValidSearch())
                {
                    result = ApiHelper.RestApiAccess.CreateUpdateTripDetail(userTripDetailConfiguration);

                    if (result == -1)
                    {
                        lblMessage.Text = "Selected trip information settings has been saved.";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        Session[AppConstants.TRIP_DATA_POINT] = null;
                        _tripDetailedViewConfiguration = userTripDetailConfiguration;
                    }
                    else
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Text = Localize("Error_InSaving");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void NavigateToTripRating(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Request.Url.Query))
                return;

            Session[AppConstants.TRIP_SELECTED_PROPERTIES] = GetSelectedPropertyGroupIds();
            Session[AppConstants.TRIP_SELECTED_RATING_TYPE] = GetSelectedRatingTypes();
            Session[AppConstants.TRIP_SELECTED_TripNumber] = hdnSelectedTripNumber.Value;
            string RedirectionUrl = $"DashBoardTrips.aspx?UPlayerId={Session[CommonShared.GlobalConstants.UniversalPlayerId_Str]}&PlayerId={Session[CommonShared.GlobalConstants.PLAYER_ID]}&";
            Response.Redirect(RedirectionUrl, false);
        }

        protected void BtnTripHistorySearch_Click(object sender, EventArgs e)
        {
            var slectedValue = ddldbTripsDateRange.SelectedItem.Text;
            if (slectedValue != null)
                switch (slectedValue)
                {
                    case AppConstants.CURRENT_TRIP:
                    case AppConstants.LastTripPeriodAttribute:
                    case AppConstants.LastDaysPeriodAttribute:
                    case AppConstants.LastMonthPeriodAttribute:
                    case AppConstants.LTD:
                    case AppConstants.MTD:
                    case AppConstants.YTD:
                    case AppConstants.Custom:
                        if (_tripDetailedViewConfiguration != null &&
                           !_tripDetailedViewConfiguration.DataPointAttributeValues.IsNullOrEmpty() &&
                           !_tripDetailedViewConfiguration.PeriodAttributeValues.IsNullOrEmpty() &&
                           !_tripDetailedViewConfiguration.TripConfigurationSettings.IsNullOrEmpty())
                        {
                            if (IsValidSearch(validatePropertyRating: false))
                            {
                                BuildDataPoints();
                                GetPlayerTrips();
                            }
                            else
                            {
                                // Clear previous results so the last successful data doesn't remain visible
                                _playerTripHistoryDetail = new List<PlayerTripHistoryDetail>();
                                _playerTripDetails = new List<PlayerTripDetail>();
                            }
                            updTrips.UpdateMode = UpdatePanelUpdateMode.Conditional;
                            updTrips.Update();
                        }
                        break;

                    default:
                        break;
                }
        }

        private void BuildDataPoints()
        {
            try
            {
                var dataPoints = new List<TripDataPointUserAttributeMapping>();
                if (Session[AppConstants.TRIP_DATA_POINT] != null)
                {
                    dataPoints = (List<TripDataPointUserAttributeMapping>)Session[AppConstants.TRIP_DATA_POINT];
                }
                else
                {
                    dataPoints = _tripDetailedViewConfiguration != null && _tripDetailedViewConfiguration.DataPointAttributeValues.Count > 0
                        ? _tripDetailedViewConfiguration.DataPointAttributeValues
                        : null;
                }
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
                                var dataPointKey = dpoint.TripDataPointName.Trim();
                                var columnDisplayName = string.Empty;

                                if (dataPointKey.Equals(TripDataPointsConstants.BUY_IN)
                                    || dataPointKey.Equals(TripDataPointsConstants.COIN_IN))
                                {
                                    dataPointKey = TripDataPointsConstants.WAGER;
                                }
                                columnDisplayName = GetHeaderColumnText(dataPointKey, dpoint.TripDataPointDisplayName);

                                if (!_configuredDataPoints.Any(d => d.Key.Equals(dataPointKey)))
                                {
                                    _configuredDataPoints.Add(new KeyValuePair() { Key = dataPointKey, Value = columnDisplayName });
                                }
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

        private static string GetHeaderColumnText(string tripDataPointName, string tripDataPointDisplayName)
        {
            string columnName = tripDataPointDisplayName;
            switch (tripDataPointName)
            {
                case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                case TripDataPointsConstants.SPEND:
                case TripDataPointsConstants.ADS:
                case TripDataPointsConstants.THEO:
                case TripDataPointsConstants.AVERAGE_DAILY_THEO:
                case TripDataPointsConstants.AVERAGE_DAILY_WIN:
                case TripDataPointsConstants.TIME_PLAYED:
                case TripDataPointsConstants.AVERAGE_BET:
                    columnName = $"{AppConstants.TOTAL} {tripDataPointDisplayName}";
                    break;

                case TripDataPointsConstants.WAGER:
                    columnName = $"{AppConstants.TOTAL} {TripDataPointsConstants.WAGER}";
                    break;
                default:
                    break;
            }
            return columnName;
        }

        private IEnumerable<PlayerTripHistoryDetail> GetPlayerTrips()
        {
            var resultSet = new List<PlayerTripHistoryDetail>();
            var dateRangeFilterText = ddldbTripsDateRange.SelectedItem.Text;
            List<PlayerTripDetail> filteredTripDetails = new List<PlayerTripDetail>();

            try
            {
                var searchOptions = GetTripSearchOption();
                _playerTripDetails = ApiHelper.RestApiAccess.GetPlayerTripDetail(searchOptions);
                if (_playerTripDetails.IsNullOrEmpty())
                {
                    _playerTripHistoryDetail = new List<PlayerTripHistoryDetail>();
                    return resultSet;
                }

                switch (dateRangeFilterText)
                {
                    case AppConstants.CURRENT_TRIP:
                        _playerTripDetails = _playerTripDetails.Where(x => x.TripStatusID == (int)TripStatus.Open).ToList();
                        break;

                    case AppConstants.MTD:
                    case AppConstants.YTD:
                    case AppConstants.LastMonthPeriodAttribute:
                    case AppConstants.LastDaysPeriodAttribute:
                        searchOptions.ToDate = searchOptions.ToDate.Value.AddDays(-1);
                        _playerTripDetails = _playerTripDetails
                                .Where(x => (x.TripStartDTO.ToUniversalTime().Date >= searchOptions.FromDate.Value.Date && x.TripStartDTO.ToUniversalTime().Date <= searchOptions.ToDate.Value.Date)
                                         || (x.TripEndDTO.ToUniversalTime().Date >= searchOptions.FromDate.Value.Date && x.TripEndDTO.ToUniversalTime().Date <= searchOptions.ToDate.Value.Date)).ToList();
                        break;

                    default:
                        break;
                }

                var playerTripGroups = _playerTripDetails?
                    .OrderByDescending(t => t.TripNumber)?
                    .GroupBy(p => p.TripNumber);

                if (playerTripGroups.IsNullOrEmpty())
                {
                    _playerTripHistoryDetail = new List<PlayerTripHistoryDetail>();
                    return resultSet;
                }

                if (dateRangeFilterText.Equals(AppConstants.LastTripPeriodAttribute)
                    && int.TryParse(txtTripPeriodValue.Text, out int value))
                {
                    playerTripGroups = _playerTripDetails
                    .OrderByDescending(t => t.TripNumber)?
                    .GroupBy(p => p.TripNumber);
                    playerTripGroups = playerTripGroups?.Take(value).ToList();
                }

                foreach (var tripDetail in playerTripGroups)
                {
                    var tripHistory = new PlayerTripHistoryDetail
                    {
                        TripNumber = tripDetail.ElementAt(0).TripNumber,
                        TripStartDTO = GetFormatedDateTime(tripDetail.ElementAt(0).TripStartDTO),
                        TripEndDTO = GetFormatedDateTime(tripDetail.ElementAt(0).TripEndDTO),
                        CoinIn = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.CoinIn) ?? 0, PrecisionValue),
                        ActualWinORLoss = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.ActualWinORLoss) ?? 0, PrecisionValue),

                        AvgDailySpend = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.AvgDailySpend) ?? 0, PrecisionValue),
                        AvgDailyTheo = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.AvgDailyTheo) ?? 0, PrecisionValue),
                        AvgDailyWin = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.AvgDailyWin) ?? 0, PrecisionValue),

                        Theo = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.Theo) ?? 0, PrecisionValue),
                        BuyIn = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.BuyIn) ?? 0, PrecisionValue)
                    };
                    tripHistory.CompDollarsUsed = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.CompDollarsUsed) ?? 0, PrecisionValue);
                    tripHistory.DiscretionaryComps = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.DiscretionaryComps) ?? 0, PrecisionValue);
                    tripHistory.Jackpot = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.Jackpot) ?? 0, PrecisionValue);
                    tripHistory.NumberOfDays = GetNumberOfDays(tripDetail.ToList());
                    tripHistory.OfferRedeemed = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.OfferRedeemed) ?? 0, PrecisionValue);
                    tripHistory.PointsRedeemed = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.PointsRedeemed) ?? 0, PrecisionValue);
                    tripHistory.Spend = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.Spend) ?? 0, PrecisionValue);
                    tripHistory.TierPointsAdjustment = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.TierPointsAdjustment) ?? 0, PrecisionValue);
                    tripHistory.TimePlayed = (tripDetail.Sum(x => x.TimePlayed) ?? 0).ToString();
                    tripHistory.UniversalPromoAdjusted = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.UniversalPromoAdjusted) ?? 0, PrecisionValue);
                    tripHistory.UniversalPromoRedeemed = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.UniversalPromoRedeemed) ?? 0, PrecisionValue);

                    tripHistory.Wager = CalculateWagerAmont(tripDetail.ToList());
                    tripHistory.CompsEarned = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.CompsEarned) ?? 0, PrecisionValue);
                    tripHistory.PointsRedeemedAtEGM = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.PointsRedeemedAtEGM) ?? 0, PrecisionValue);

                    tripHistory.PointsBucketAwardRedeemed = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.PointsBucketAwardRedeemed) ?? 0, PrecisionValue);
                    tripHistory.CompsBucketAwardRedeemed = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.CompsBucketAwardRedeemed) ?? 0, PrecisionValue);
                    tripHistory.PrizeRedeemed = FormatUtility.GetFormattedAmount(String.Empty, tripDetail.Sum(x => x.PrizeRedeemed) ?? 0, PrecisionValue);

                    (string propCode, string propName) = GetProperty(tripDetail.ToList());
                    tripHistory.PropertyCode = propCode;
                    tripHistory.PropertyName = propName;

                    tripHistory.PlayerTripRatings = GetTripRatings(tripDetail.ToList());
                    var avgBetAmount = tripDetail.Sum(x => x.AverageBet) ?? 0;
                    var avgBetRatingsCount = tripHistory.PlayerTripRatings.Where(t => t.RatingTypeName.IsIn(RatingTypesEnum.Tables.ToString(), AppConstants.RaceAndSports.ToString()) && Convert.ToDecimal(t.AverageBet) > 0).Count();
                    avgBetAmount = avgBetRatingsCount > 0 ? avgBetAmount / avgBetRatingsCount : avgBetAmount;
                    tripHistory.AverageBet = FormatUtility.GetFormattedAmount(String.Empty, avgBetAmount, PrecisionValue);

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

        private string CalculateWagerAmont(List<PlayerTripDetail> tripDetail)
        {
            bool isBuyInExist = _tripDetailedViewConfiguration.DataPointAttributeValues.IsDataPointInExist(_allDataPoints, TripDataPointsConstants.BUY_IN);
            bool isCoinInExist = _tripDetailedViewConfiguration.DataPointAttributeValues.IsDataPointInExist(_allDataPoints, TripDataPointsConstants.COIN_IN);
            decimal buyIn = isBuyInExist ? tripDetail.Sum(t => t.BuyIn) ?? 0 : 0;
            decimal coinIn = isCoinInExist ? tripDetail.Sum(t => t.CoinIn) ?? 0 : 0;
            return FormatUtility.GetFormattedAmount(String.Empty, (buyIn + coinIn), PrecisionValue);
        }

        private IEnumerable<PlayerTripHistoryDetail> GetTripRatings(List<PlayerTripDetail> tripDetails)
        {
            var tripPlayerRatings = new List<PlayerTripHistoryDetail>();
            if (tripDetails == null || tripDetails.Count == 0) return tripPlayerRatings;
            var configuredRatingTypes = _tripDetailedViewConfiguration?.TripConfigurationSettings?.Where(x => x.SettingKey.Equals(AppConstants.RatingSettingKey));
            List<RatingType> ratingTypes = GetSelectedRatingTypes();

            if (ratingTypes.IsNullOrEmpty())
            {
                ratingTypes = GetTripDetailRatingTypes(true);
            }

            if (ratingTypes.Any(r => r.RatingTypeName == AppConstants.Parimutuel))
            {
                var parimutuelRatingId = RatingTypes.FirstOrDefault(r => r.RatingTypeName == AppConstants.Parimutuel)?.RatingTypeID;
                ratingTypes.RemoveAll(r => r.RatingTypeID == parimutuelRatingId);

                if (!ratingTypes.Any(r => r.RatingTypeName == AppConstants.RaceAndSports))
                {
                    var raceAndSports = RatingTypes.FirstOrDefault(r => r.RatingTypeName == AppConstants.RaceAndSports);
                    if (raceAndSports != null) ratingTypes.Add(raceAndSports);
                }
            }

            foreach (RatingType ratingType in ratingTypes)
            {
                if (RatingTypes.Any(r => r.RatingTypeID.Equals(ratingType.RatingTypeID)))
                {
                    var rating = RatingTypes.FirstOrDefault(r => r.RatingTypeID.Equals(ratingType.RatingTypeID));
                    if (rating == null) continue;
                    var ratingDetail = new PlayerTripHistoryDetail { RatingTypeName = rating.RatingTypeName };
                    ratingDetail.ActualWinORLoss =
                    ratingDetail.AverageBet =
                    ratingDetail.AvgDailySpend =
                    ratingDetail.AvgDailyTheo =
                    ratingDetail.AvgDailyWin =
                    ratingDetail.BuyIn =
                    ratingDetail.CoinIn =
                    ratingDetail.CompDollarsUsed =
                    ratingDetail.DiscretionaryComps =
                    ratingDetail.Jackpot =
                    ratingDetail.OfferRedeemed =
                    ratingDetail.PointsRedeemed =
                    ratingDetail.PointsRedeemedAtEGM =
                    ratingDetail.Spend =
                    ratingDetail.Theo =
                    ratingDetail.UniversalPromoAdjusted =
                    ratingDetail.UniversalPromoRedeemed =
                    ratingDetail.PointsBucketAwardRedeemed =
                    ratingDetail.CompsBucketAwardRedeemed =
                    ratingDetail.PrizeRedeemed =
                    ratingDetail.Wager = FormatUtility.GetFormattedAmount(String.Empty, 0, PrecisionValue);
                    ratingDetail.RatingTypeID = rating.RatingTypeID;
                    ratingDetail.TierPointsAdjustment = "0";
                    tripPlayerRatings.Add(ratingDetail);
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
                            t.ActualWinORLoss = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.ActualWinORLoss) ?? 0, PrecisionValue);
                            t.AverageBet = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.AverageBet) ?? 0, PrecisionValue);
                            t.AvgDailySpend = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.AvgDailySpend) ?? 0, PrecisionValue);
                            t.AvgDailyTheo = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.AvgDailyTheo) ?? 0, PrecisionValue);
                            t.AvgDailyWin = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.AvgDailyWin) ?? 0, PrecisionValue);
                            t.BuyIn = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.BuyIn) ?? 0, PrecisionValue);
                            t.CoinIn = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.CoinIn) ?? 0, PrecisionValue);
                            t.CompDollarsUsed = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.CompDollarsUsed) ?? 0, PrecisionValue);
                            t.DiscretionaryComps = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.DiscretionaryComps) ?? 0, PrecisionValue);
                            t.Jackpot = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.Jackpot) ?? 0, PrecisionValue);
                            t.OfferRedeemed = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.OfferRedeemed) ?? 0, PrecisionValue);
                            t.PointsRedeemed = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.PointsRedeemed) ?? 0, PrecisionValue);
                            t.Spend = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.Spend) ?? 0, PrecisionValue);
                            t.Theo = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.Theo) ?? 0, PrecisionValue);
                            t.TierPointsAdjustment = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.TierPointsAdjustment) ?? 0, PrecisionValue);
                            t.UniversalPromoAdjusted = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.UniversalPromoAdjusted) ?? 0, PrecisionValue);
                            t.UniversalPromoRedeemed = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.UniversalPromoRedeemed) ?? 0, PrecisionValue);
                            t.CompsEarned = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.CompsEarned) ?? 0, PrecisionValue);
                            t.PointsRedeemedAtEGM = FormatUtility.GetFormattedAmount(String.Empty, ratingGroup.Sum(rg => rg.PointsRedeemedAtEGM) ?? 0, PrecisionValue);
                            t.Wager = CalculateWagerAmont(ratingGroup.ToList());
                            t.TimePlayed = (ratingGroup.Sum(x => x.TimePlayed) ?? 0).ToString();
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

            //Remove universal property from property to display.
            properties.RemoveAll(p => p.PropertyId == AppConstants.UniversalPropertyId);

            var propCodes = properties.Count > 3
                ? $" {string.Join(", ", properties.Take(3).ToList().Select(p => p.PropCode))}..."
                : string.Join(",  ", properties.Select(p => p.PropCode));

            string propName = string.Join(", ", properties.Select(p => $"{p.PropertyName}-({p.PropCode})"));
            return (propCodes, propName);
        }

        private string GetNumberOfDays(List<PlayerTripDetail> tripDetail)
        {
            var numberOfDays = tripDetail.FirstOrDefault(t => t.NumberOfDays != null && t.NumberOfDays != 0)?.NumberOfDays ?? 0;
            return numberOfDays.ToString();
        }

        public string GenerateCol(string dataPointName, PlayerTripHistoryDetail tripHistoryDetail, bool isRatingRow = false)
        {
            var result = string.Empty;

            switch (dataPointName)
            {
                case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                    result = GenerateContent(tripHistoryDetail.ActualWinORLoss, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.SPEND:
                    result = GenerateContent(tripHistoryDetail.Spend, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.ADS:
                    result = GenerateContent(tripHistoryDetail.AvgDailySpend, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.THEO:
                    result = GenerateContent(tripHistoryDetail.Theo, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_THEO:
                    result = GenerateContent(tripHistoryDetail.AvgDailyTheo, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_WIN:
                    result = GenerateContent(tripHistoryDetail.AvgDailyWin, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.TIME_PLAYED:
                    result = GetTimeSpendsContent(dataPointName, tripHistoryDetail.TimePlayed, isRatingRow, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.WAGER:
                    result = GenerateContent(tripHistoryDetail.Wager, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID, true);

                    break;

                case TripDataPointsConstants.AVERAGE_BET:
                    result = GenerateContent(tripHistoryDetail.AverageBet, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);

                    break;

                case TripDataPointsConstants.JACKPOT:
                    result = GenerateContent(tripHistoryDetail.Jackpot, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.UNIVERSAL_PROMO_ADJUSTED:
                    result = GenerateContent(tripHistoryDetail.UniversalPromoAdjusted, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.TIER_POINTS_ADJUSTMENT:
                    var tierPointsAdjustment = Math.Ceiling(Convert.ToDecimal(tripHistoryDetail.TierPointsAdjustment));
                    result = GenerateContent(tierPointsAdjustment.ToString(), isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.COMP_DOLLERS_USED:
                    result = GenerateContent(tripHistoryDetail.CompDollarsUsed, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.DISCRETIONARY_COMPS:
                    result = GenerateContent(tripHistoryDetail.DiscretionaryComps, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.POINTS_REDEEMED:
                    result = GenerateContent(tripHistoryDetail.PointsRedeemed, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.UNIVERSAL_PROMO_REDEEMED:
                    result = GenerateContent(tripHistoryDetail.UniversalPromoRedeemed, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.OFFER_REDEEMED:
                    result = GenerateContent(tripHistoryDetail.OfferRedeemed, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.POINTS_REDEEMED_AT_EGM:
                    result = GenerateContent(tripHistoryDetail.PointsRedeemedAtEGM, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.COMPS_EARNED:
                    result = GenerateContent(tripHistoryDetail.CompsEarned, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.POINTS_BUCKET_AWARD_REDEEMED:
                    result = GenerateContent(tripHistoryDetail.PointsBucketAwardRedeemed, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.COMPS_BUCKET_AWARD_REDEEMED:
                    result = GenerateContent(tripHistoryDetail.CompsBucketAwardRedeemed, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                case TripDataPointsConstants.PRIZE_REDEEMED:
                    result = GenerateContent(tripHistoryDetail.PrizeRedeemed, isRatingRow, dataPointName, tripHistoryDetail.RatingTypeID);
                    break;

                default:
                    break;
            }

            return result;
        }

        private string GenerateContent(string contentValue, bool isRatingRow, string dataPointName, long? ratingTypeId, bool isWager = false)
        {
            string result;
            var currencySymbol = (dataPointName.IsIn(TripDataPointsConstants.POINTS_BUCKET_AWARD_REDEEMED,
                                        TripDataPointsConstants.TIER_POINTS_ADJUSTMENT,
                                        TripDataPointsConstants.POINTS_REDEEMED,
                                        TripDataPointsConstants.POINTS_REDEEMED_AT_EGM)) ? String.Empty : CurrencySymbol;
            if (isRatingRow)
            {
                var actualDataPoint = new List<RatingType>();
                var dataPoints = WebAppPageHelper.DataPointsAndRatingMapping();

                if (isWager)
                {
                    #region // Check for Wager data points   

                    bool isBuyInExist = _tripDetailedViewConfiguration.DataPointAttributeValues.IsDataPointInExist(_allDataPoints, TripDataPointsConstants.BUY_IN);
                    bool isCoinInExist = _tripDetailedViewConfiguration.DataPointAttributeValues.IsDataPointInExist(_allDataPoints, TripDataPointsConstants.COIN_IN);
                    if (isBuyInExist)
                    {
                        var buyInRatingTypes = dataPoints.FirstOrDefault(d => d.Key.Equals(TripDataPointsConstants.BUY_IN.ToString(), StringComparison.InvariantCulture)).Value;
                        if (!buyInRatingTypes.IsNullOrEmpty()) actualDataPoint.AddRange(buyInRatingTypes);
                    }

                    if (isCoinInExist)
                    {
                        var coinInRatingTypes = dataPoints.FirstOrDefault(d => d.Key.Equals(TripDataPointsConstants.COIN_IN.ToString(), StringComparison.InvariantCulture)).Value;
                        if (!coinInRatingTypes.IsNullOrEmpty()) actualDataPoint.AddRange(coinInRatingTypes);
                    }

                    #endregion
                }
                else
                {
                    actualDataPoint = dataPoints.FirstOrDefault(d => d.Key.Equals(dataPointName, StringComparison.InvariantCulture)).Value;
                }
                var isValidBreakdown = !actualDataPoint.IsNullOrEmpty() && actualDataPoint.Any(a => a.RatingTypeID.Equals(ratingTypeId));
                result = isValidBreakdown
                    ? GetContent(currencySymbol, contentValue)
                    : GetEmptyContent();
            }
            else
            {
                result = GetContent(currencySymbol, contentValue);
            }

            return result;
        }

        public string GenerateGridFooter()
        {
            StringBuilder stringBuilder = new StringBuilder();
            var result = "<td class='text-right'>##</td>";
            if (_configuredDataPoints.Any() && _playerTripHistoryDetail.Any())
            {
                for (int i = 0; i < _configuredDataPoints.Count; i++)
                {
                    var dataPointName = _configuredDataPoints[i].Key;
                    switch (dataPointName)
                    {
                        case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                            var actualWinOrLoss = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.ActualWinORLoss));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(CurrencySymbol, actualWinOrLoss.ToString())));
                            break;

                        case TripDataPointsConstants.SPEND:
                            var spend = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.Spend));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(CurrencySymbol, spend.ToString())));
                            break;

                        case TripDataPointsConstants.ADS:
                            var avgDailySpend = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.AvgDailySpend));
                            stringBuilder.AppendLine(result.Replace("##", string.Empty));
                            break;

                        case TripDataPointsConstants.THEO:
                            var theo = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.Theo));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(CurrencySymbol, theo.ToString())));
                            break;

                        case TripDataPointsConstants.AVERAGE_DAILY_THEO:
                            var avgDailyTheo = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.AvgDailyTheo));
                            stringBuilder.AppendLine(result.Replace("##", string.Empty));
                            break;

                        case TripDataPointsConstants.AVERAGE_DAILY_WIN:
                            var avgDailyWin = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.AvgDailyWin));
                            stringBuilder.AppendLine(result.Replace("##", string.Empty));
                            break;

                        case TripDataPointsConstants.TIME_PLAYED:
                            var timePlayed = _playerTripHistoryDetail.Sum(p => Convert.ToDouble(p.TimePlayed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(string.Empty, WebAppPageHelper.GetTimeSpan(timePlayed))));
                            break;

                        case TripDataPointsConstants.WAGER:
                            var wager = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.Wager));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(CurrencySymbol, wager.ToString())));
                            break;

                        case TripDataPointsConstants.AVERAGE_BET:
                            var averageBet = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.AverageBet));
                            stringBuilder.AppendLine(result.Replace("##", string.Empty));
                            break;

                        case TripDataPointsConstants.JACKPOT:
                            var jackpot = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.Jackpot));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(CurrencySymbol, jackpot.ToString())));
                            break;

                        case TripDataPointsConstants.UNIVERSAL_PROMO_ADJUSTED:
                            var universalPromoAdjusted = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.UniversalPromoAdjusted));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(CurrencySymbol, universalPromoAdjusted.ToString())));
                            break;

                        case TripDataPointsConstants.TIER_POINTS_ADJUSTMENT:
                            var tierPointsAdjustment = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.TierPointsAdjustment));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(String.Empty, Math.Ceiling(tierPointsAdjustment).ToString())));
                            break;

                        case TripDataPointsConstants.COMP_DOLLERS_USED:
                            var compDollarsUsed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.CompDollarsUsed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(CurrencySymbol, compDollarsUsed.ToString())));
                            break;

                        case TripDataPointsConstants.DISCRETIONARY_COMPS:
                            var discretionaryComps = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.DiscretionaryComps));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(CurrencySymbol, discretionaryComps.ToString())));
                            break;

                        case TripDataPointsConstants.POINTS_REDEEMED:
                            var pointsRedeemed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.PointsRedeemed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(String.Empty, pointsRedeemed.ToString())));
                            break;

                        case TripDataPointsConstants.UNIVERSAL_PROMO_REDEEMED:
                            var universalPromoRedeemed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.UniversalPromoRedeemed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(CurrencySymbol, universalPromoRedeemed.ToString())));
                            break;

                        case TripDataPointsConstants.OFFER_REDEEMED:
                            var offerRedeemed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.OfferRedeemed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(CurrencySymbol, offerRedeemed.ToString())));
                            break;

                        case TripDataPointsConstants.POINTS_REDEEMED_AT_EGM:
                            var pointsRedeemedAtEGM = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.PointsRedeemedAtEGM));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(String.Empty, pointsRedeemedAtEGM.ToString())));
                            break;

                        case TripDataPointsConstants.POINTS_BUCKET_AWARD_REDEEMED:
                            var pointsBucketAwardRedeemed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.PointsBucketAwardRedeemed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(String.Empty, pointsBucketAwardRedeemed.ToString())));
                            break;

                        case TripDataPointsConstants.COMPS_BUCKET_AWARD_REDEEMED:
                            var compsBucketAwardRedeemed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.CompsBucketAwardRedeemed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(CurrencySymbol, compsBucketAwardRedeemed.ToString())));
                            break;

                        case TripDataPointsConstants.PRIZE_REDEEMED:
                            var pointsPrizeRedeemed = _playerTripHistoryDetail.Sum(p => Convert.ToDecimal(p.PrizeRedeemed));
                            stringBuilder.AppendLine(result.Replace("##", GetContent(CurrencySymbol, pointsPrizeRedeemed.ToString())));
                            break;

                        default:
                            break;
                    }
                }
            }

            return stringBuilder.ToString();
        }

        private string GetFormatedDateTime(DateTimeOffset? dateTime)
        {
            string date = (dateTime != null && dateTime.HasValue)
                 ? dateTime.Value.ToUniversalTime().ToString(DateFormat)
                 : string.Empty;

            return date;
        }

        private string GetContent(string currencySymbol, string amountText, bool isRatingBreakDown = false)
        {
            string result;
            if (amountText.Contains("-") && !isRatingBreakDown)
            {
                amountText = amountText.Replace("-", String.Empty);
                result = $"<div class='text-right error'>({currencySymbol}{amountText})</div>";
            }
            else
            {
                result = $"<div class='text-right'>{currencySymbol}{amountText}</div>";
            }

            return result;
        }

        private string GetTimeSpendsContent(string dataPointName, string duration, bool isRatingBreakDown, long? ratingTypeId)
        {
            string result = String.Empty;
            double.TryParse(duration, out double timeSpends);
            if (isRatingBreakDown)
            {
                var dataPoints = WebAppPageHelper.DataPointsAndRatingMapping();
                var actualDataPoint = dataPoints?.FirstOrDefault(d => d.Key.Equals(dataPointName, StringComparison.InvariantCulture)).Value;
                var isValidBreakdown = !actualDataPoint.IsNullOrEmpty() && actualDataPoint.Any(a => a.RatingTypeID.Equals(ratingTypeId));

                result = isValidBreakdown
                   ? $"<div class='text-right'>{WebAppPageHelper.GetTimeSpan(timeSpends)}</div>"
                   : $"<div class='text-right'>-</div>";
            }
            else
            {
                result = $"<div class='text-right'>{WebAppPageHelper.GetTimeSpan(timeSpends)}</div>";
            }

            return result;
        }

        private string GetEmptyContent()
        {
            return $"<div class='text-right'>-</div>";
        }

        private (DateTime, DateTime) GetDateRange(string periodAttribute, int dynamicValue)
        {
            DateTime currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[CommonShared.GlobalConstants.DEFAULTPROP]));
            DateTime tripEndDate = currentPropertyDateTime;
            DateTime startDate = currentPropertyDateTime;
            switch (periodAttribute)
            {
                case AppConstants.LastTripPeriodAttribute:
                case AppConstants.CURRENT_TRIP:                    
                    startDate = currentPropertyDateTime.AddMonths(-AppConstants.DetailViewMaxLastMonthAllowed);
                    break;
                case AppConstants.LTD:
                    startDate = (DateTime)SqlDateTime.MinValue;
                    break;
                case AppConstants.LastMonthPeriodAttribute:
                    startDate = currentPropertyDateTime.AddMonths(-Convert.ToInt32(dynamicValue));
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
                case AppConstants.Custom:
                    startDate = DateTime.Parse(txtFromDate.Text);
                    tripEndDate = DateTime.Parse(txtToDate.Text);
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
            dvFromDate.Attributes.CssStyle.Add("display", "none");
            dvToDate.Attributes.CssStyle.Add("display", "none");

            if (ddldbTripsDateRange.SelectedItem != null)
            {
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
                        case AppConstants.Custom:
                            dvFromDate.Visible = true;
                            dvToDate.Visible = true;
                            dvToDate.Attributes.CssStyle.Add("display", "block");
                            dvFromDate.Attributes.CssStyle.Add("display", "block");
                            break;


                        default:
                            break;
                    }
                }
            }
        }

        private bool IsValidSearch(bool validatePropertyRating = true)
        {
            bool isValid = true;
            lblMessage.Attributes.Add("class", "");
            lblMessage.ForeColor = new System.Drawing.Color();
            lblMessage.Text = String.Empty;

            var properties = GetPropertySelection();
            var ratingTypes = GetTripDetailRatingTypes();

            if (validatePropertyRating && ratingTypes.IsNullOrEmpty())
            {
                isValid = false;
                lblMessage.Text = Localize("MSG_RAING_TYPE");
            }
            else if (validatePropertyRating && properties.IsNullOrEmpty())
            {
                isValid = false;
                lblMessage.Text = Localize("MSG_PROPERTY");
            }

            if ((ddldbTripsDateRange.SelectedItem.Text.IsIn(AppConstants.LastDaysPeriodAttribute, AppConstants.LastMonthPeriodAttribute, AppConstants.LastTripPeriodAttribute)))
            {
                Int16.TryParse(txtTripPeriodValue.Text, out Int16 dateRangeVal);
                //Last trips(Range 1 - 999), Last days(Range 1 - 550), Last months(Range 1 - 18)
                if (ddldbTripsDateRange.SelectedItem.Text.Equals(AppConstants.LastDaysPeriodAttribute)
                    && dateRangeVal > AppConstants.DetailViewOverrideMaxLastDaysAllowed)
                {
                    isValid = false;
                    lblMessage.Text = string.Format(Localize("MSG_DAY_RANGE"), AppConstants.DetailViewOverrideMaxLastDaysAllowed);
                }
                else if (ddldbTripsDateRange.SelectedItem.Text.Equals(AppConstants.LastMonthPeriodAttribute)
                     && dateRangeVal > AppConstants.DetailViewOverrideMaxLastMonthAllowed)
                {
                    isValid = false;
                    lblMessage.Text = string.Format(Localize("MSG_MONTH_RANGE"), AppConstants.DetailViewOverrideMaxLastMonthAllowed);
                }
                if (dateRangeVal.Equals(0)
                    && (ddldbTripsDateRange.SelectedItem.Text.Equals(AppConstants.LastMonthPeriodAttribute)
                    || ddldbTripsDateRange.SelectedItem.Text.Equals(AppConstants.LastDaysPeriodAttribute)
                    || ddldbTripsDateRange.SelectedItem.Text.Equals(AppConstants.LastTripPeriodAttribute)))
                {
                    isValid = false;
                    lblMessage.Text = Localize("MSG_DATE_RANGE_ZERO_NOT_ALLOWED");
                }
            }
            if (ddldbTripsDateRange.SelectedItem.Text == AppConstants.Custom)
            {
                if (string.IsNullOrEmpty(txtFromDate.Text) || string.IsNullOrEmpty(txtToDate.Text))
                {
                    isValid = false;
                    lblMessage.Text = Localize("EmptyDateErr");
                }
                else if (DateTime.Parse(txtFromDate.Text) > DateTime.Parse(txtToDate.Text))
                {
                    isValid = false;
                    lblMessage.Text = Localize("InvalidDateErr");
                }
            }

            if (!isValid)
            {
                lblMessage.Attributes.Add("class", "error");
            }
            return isValid;
        }

        private void EnableDisableControl()
        {
            btnTripHistorySearch.Enabled = btnTripSave.Enabled = BtnTripData.Enabled = objGroupPermission.DATADISPLAYCUSTOMVIEW;
            btnTripHistorySearch.RemoveCssClass("disabled");
            btnTripSave.RemoveCssClass("disabled");
            BtnTripData.RemoveCssClass("disabled");

            if (!objGroupPermission.DATADISPLAYCUSTOMVIEW)
            {
                btnTripHistorySearch.AddCssClass("disabled");
                BtnTripData.AddCssClass("disabled");
                btnTripSave.AddCssClass("disabled");
            }
        }

        #region // Save Search Settings 

        private TripDetailedView CreateTripDetailData()
        {
            TripDetailedView tripDetailedView = new TripDetailedView();
            try
            {
                tripDetailedView.UserID = SessionUserId;
                tripDetailedView.TripConfigurationSettings = GetTripConfigurationSetting(GetSelectedPropertyGroups(), GetSelectedRatingTypes());
                tripDetailedView.PeriodAttributeValues = GetTripPeriodAttributes();
                tripDetailedView.DataPointAttributeValues = GetTripDataPointAttributes();
                tripDetailedView.CreatedBy = SessionUserId;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return tripDetailedView;
        }

        public List<PropertyIds> GetSelectedPropertyGroups()
        {
            List<PropertyIds> selectedPropertyGroups = new List<PropertyIds>();
            var propertiesSelected = ddlProperty.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (propertiesSelected > 0)
            {
                foreach (ListItem item in ddlProperty.Items)
                {
                    if (item.Selected)
                    {
                        PropertyIds propertyIds = new PropertyIds { PropertyId = Convert.ToInt64(item.Value) };
                        selectedPropertyGroups.Add(propertyIds);
                    }
                }
            }
            return selectedPropertyGroups;
        }

        private List<RatingType> GetSelectedRatingTypes()
        {
            List<RatingType> selectedRatingTypes = new List<RatingType>();
            var ratingsSelected = ddlTripRatingType.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (ratingsSelected > 0)
            {
                foreach (ListItem item in ddlTripRatingType.Items)
                {
                    if (item.Selected)
                    {
                        RatingType ratingIds = new RatingType { RatingTypeID = Convert.ToInt64(item.Value), RatingTypeName = item.Text };
                        selectedRatingTypes.Add(ratingIds);
                    }
                }
            }
            return selectedRatingTypes;
        }

        private List<TripDataPointUserAttributeMapping> GetTripDataPointAttributes()
        {
            List<TripDataPointUserAttributeMapping> tripDataPointUserAttributeMappingList = (Session[AppConstants.TRIP_DATA_POINT] != null)
                ? (List<TripDataPointUserAttributeMapping>)Session[AppConstants.TRIP_DATA_POINT]
                : _tripDetailedViewConfiguration.DataPointAttributeValues;

            return tripDataPointUserAttributeMappingList;
        }

        private List<TripPeriodMappingAttributeValues> GetTripPeriodAttributes()
        {
            List<TripPeriodMappingAttributeValues> lstTripDataPoints = new List<TripPeriodMappingAttributeValues>();
            if (ddldbTripsDateRange.Items.Count > 0)
            {
                ( string value1, string value2 ) = GetDateRangeInputValue(ddldbTripsDateRange.SelectedItem.Text);
                lstTripDataPoints.Add(new TripPeriodMappingAttributeValues
                {
                    TripPeriodAttributeID = Convert.ToByte(ddldbTripsDateRange.SelectedValue),
                    Value1 = value1.Equals("0") ? String.Empty : value1,
                    Value2 = value2,
                    SortOrder = 0,
                    SettingJSON = String.Empty
                });
            }
            return lstTripDataPoints;
        }

        private List<TripConfigurationSetting> GetTripConfigurationSetting(List<PropertyIds> propertyIds, List<RatingType> ratingIds)
        {
            List<TripConfigurationSetting> tripConfigurationSettings = new List<TripConfigurationSetting>();
            if (propertyIds.Count > 0)
            {
                foreach (var propertyId in propertyIds)
                {
                    tripConfigurationSettings.Add(

                        new TripConfigurationSetting
                        {
                            SettingKey = AppConstants.PropertySettingKey,
                            SettingValue = propertyId.PropertyId.ToString(),
                            TripConfigurationType = CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER
                        });
                }
            }

            if (ratingIds.Count > 0)
            {
                foreach (var ratingId in ratingIds)
                {
                    tripConfigurationSettings.Add(

                        new TripConfigurationSetting
                        {
                            SettingKey = AppConstants.RatingSettingKey,
                            SettingValue = ratingId.RatingTypeID.ToString(),
                            TripConfigurationType = CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER
                        });
                }
            }
            return tripConfigurationSettings;
        }


        private (string ,string)GetDateRangeInputValue(string dateRangeSelectedValue)
        {
            String dateRange = (dateRangeSelectedValue.IsIn(AppConstants.LastDaysPeriodAttribute, AppConstants.LastMonthPeriodAttribute, AppConstants.LastTripPeriodAttribute))
               ? txtTripPeriodValue.Text
               : "0";
            string value2 = string.Empty;
            if (dateRangeSelectedValue == AppConstants.Custom)
            {
                dateRange = txtFromDate.Text;
                value2= txtToDate.Text;


            }
            return (dateRange,value2);
        }


        #endregion

        private List<long> GetSelectedPropertyGroupIds()
        {
            List<long> propertyGroupIds = new List<long>();
            foreach (ListItem item in ddlProperty.Items)
            {
                if (item.Selected && long.TryParse(item.Value, out long pgroupId))
                {
                    propertyGroupIds.Add(pgroupId);
                }
            }
            return propertyGroupIds;
        }

        private void SetDateRangeInputFieldAttributes(string ddlSelectedItemText)
        {
            txtTripPeriodValue.MaxLength = 4;
            //Last trips(Range 1 - 999), Last days(Range 1 - 2600), Last months(Range 1 - 84), MTD, YTD, LTD
            if (ddlSelectedItemText.Equals(AppConstants.LastDaysPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                txtTripPeriodValue.MaxLength = 4;
                txtTripPeriodValue.Attributes.Add("placeholder", "Range 1-2600");
            }
            else if (ddlSelectedItemText.Equals(AppConstants.LastMonthPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                txtTripPeriodValue.MaxLength = 2;
                txtTripPeriodValue.Attributes.Add("placeholder", "Range 1-84");
            }
            else if (ddlSelectedItemText.Equals(AppConstants.LastTripPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                txtTripPeriodValue.MaxLength = 3;
                txtTripPeriodValue.Attributes.Add("placeholder", "Range 1-999");
            }
        }

        protected bool CheckBreakDownDataPointEnabled()
        {
            var isBreakDownEnabled = false;
            var dataPoints = WebAppPageHelper.DataPointsAndRatingMapping();
            if (!dataPoints.IsNullOrEmpty()
                && _tripDetailedViewConfiguration != null
                && !_tripDetailedViewConfiguration.DataPointAttributeValues.IsNullOrEmpty()
                && !_allDataPoints.IsNullOrEmpty())
            {
                foreach (var datapointItem in _tripDetailedViewConfiguration.DataPointAttributeValues)
                {
                    var selectedDataPoint = _allDataPoints.FirstOrDefault(d => d.TripDataPointID.Equals(datapointItem.TripDataPointID));
                    if (dataPoints.Any(dp => dp.Key.Equals(selectedDataPoint.TripDataPointName)))
                    {
                        isBreakDownEnabled = true;
                        break;
                    }
                }
            }

            hdnIsBreakDownEnabled.Value = isBreakDownEnabled.ToString();
            return isBreakDownEnabled;
        }
    }
}