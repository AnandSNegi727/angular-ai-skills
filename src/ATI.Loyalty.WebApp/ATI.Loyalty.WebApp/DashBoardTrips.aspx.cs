using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Models.BO.Config.TripConfiguration.TripRatings;
using ATI.Loyalty.WebApp.CommonBase;
using System.Data.SqlTypes;
using ATI.Loyalty.WebApp.Utils;
using System.Web;
using System.Globalization;
using ATI.Loyalty.Common.Shared;
using Property = Ati.Buckets.Models.BO.TripConfiguration.Property;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardTrips : BasePage
    {
        #region " Variables, Properties "

        private const short NOOFRATINGSPERPAGE = 4;

        private const string CREATEDDATE = "Created Date";
        private const string ENDDATETIME = "End Date Time";
        private const string GAMEDATE = "Game Date";
        private const string STARTDATETIME = "Start Date Time";
        private const string TRANDATETIME = "Transaction Date Time";
        private const string PROPERTY_NAME = "Property Name";
        private const string EXCESSIVE_COIN_IN_RATING = "Excessive Coin in Rating";
        private const string STATUS = "Status";
        private const string PROCESSED = "Processed";
        private const string UN_PROCESSED = "Unprocessed";
        private const string IGNORED = "Ignored";
        private const string NA = "NA";
        private const string OLD_RATINGID = "OldRatingID";
        protected const string ASSET_NUMBER = "Asset Number";

        #region " Data Point Constant "

        private const string TheoWin = "TheoWin";
        private const string ActualWinORLoss = "ActualWinORLoss";
        private const string Spend = "Spend";
        private const string NumberofRatedDays = "NumberofRatedDays";
        private const string TimePlayed = "TimePlayed";
        private const string AvgDailyTheo = "AvgDailyTheo";
        private const string AvgDailyWin = "AvgDailyWin";
        private const string AvgDailySpend = "AvgDailySpend";
        private const string CoinIn = "CoinIn";
        private const string TotalWager = "TotalWager";
        private const string AverageBet = "AverageBet";
        private const string Jackpots = "Jackpots";

        private const string LabelNameTheoWin = "Theo";
        private const string LabelNameActualWinORLoss = "Actual Win/Loss";
        private const string LabelNameNumberofRatedDays = "Rated Days";
        private const string LabelNameTimePlayed = "Time Played";
        private const string LabelNameAvgDailyTheo = "Avg Daily Theo";
        private const string LabelNameAvgDailyWin = "Avg Daily Win";
        private const string LabelNameTotalWager = "Wager";
        private const string LabelNameAverageBet = "Average Bet";
        private const string LabelNameAvgDailySpend = "Avg Daily Spend";
        private const string LabelNameJackpots = "Jackpot";
        private const string LabelNameGamingDte = "Gaming Date";
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        private SessionInfo _objSessionInfoPage = null;
        #endregion


        readonly TripManager objTripManager = new TripManager();

        private IEnumerable<PropertyGroups> _propertyGroups
        {
            get => (ViewState["PropertyGroups"] != null) ? (IEnumerable<PropertyGroups>)ViewState["PropertyGroups"] : null;
            set => ViewState["PropertyGroups"] = value;
        }
        protected List<RatingDataPoints> _tripCardDetails
        {
            get => (ViewState["TripCardDetails"] != null)
                    ? (List<RatingDataPoints>)ViewState["TripCardDetails"]
                    : null;
            set => ViewState["TripCardDetails"] = value;
        }

        protected Dictionary<long, List<KeyValuePair>> _allRatingData
        {
            get => (Session["AllTripRatingHistory"] != null)
                    ? (Dictionary<long, List<KeyValuePair>>)Session["AllTripRatingHistory"]
                    : null;
            set => Session["AllTripRatingHistory"] = value;
        }

        protected Dictionary<long, List<KeyValuePair>> _filterRatingData
        {
            get => (Session["FilteredTripRatingHistory"] != null)
                    ? (Dictionary<long, List<KeyValuePair>>)Session["FilteredTripRatingHistory"]
                    : null;
            set => Session["FilteredTripRatingHistory"] = value;
        }

        private string DateFormat
        {
            get
            {
                CultureInfo cultureInfo = new CultureInfo(HttpContext.Current.Request.UserLanguages[0]);
                return cultureInfo.DateTimeFormat.ShortDatePattern;
            }
        }


        #endregion

        #region " Page Events "

        protected void Page_Load(object sender, EventArgs e)
        {

            Session["PlayerDashBoard"] = null;
            if (Session["UserSessionData"] == null) Response.Redirect("Login.aspx");
            if (Session["GROUPPERMISSIONS"] == null) { Response.Redirect("Login.aspx"); }

            if (Session["PlayerId"] == null)
            {
                Response.Redirect("Home.aspx", true);
            }
            if (this.ValidatePageOnInitialization("VIEWTRIPSTAB", "TRIPS", ref _objSessionInfoPage, ref objGroupPermissionInfo, CommonPopup))
            {
                try
                {
                    btnTripSummary.Visible = objGroupPermissionInfo.VIEWTRIPHIST;

                    if (!Page.IsPostBack)
                    {
                        _propertyGroups = null;
                        _tripCardDetails = null;
                        _allRatingData = null;
                        _filterRatingData = null;

                        DefaultTripsTab();
                        if (dvTripPlayerRatings.Visible)
                        {
                            BindAllDataForTripRatings(true, true);
                        }
                    }

                    if (Session[AppConstants.TRIP_SELECTED_TripNumber] != null
                    && long.TryParse(Session[AppConstants.TRIP_SELECTED_TripNumber].ToString(), out long tripNumber))
                    {
                        DefaultTripsTab("btnPlayerRatings");
                        BindControlsData();
                        SearchTripsAndTripRatings(false, true);
                        Session[AppConstants.TRIP_SELECTED_TripNumber] = null;
                    }
                    ddlPropertyGroup.SetDropdownTitle(_propertyGroups);
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        protected void tripHistryTab_Click(object sender, EventArgs e)
        {
            Session[AppConstants.TRIP_DATA_POINT] = null;
            var linkId = ((LinkButton)sender).ID;
            DefaultTripsTab(linkId);
        }

        protected void lnkSearch_Click(object sender, EventArgs e)
        {
            SearchTripsAndTripRatings(false, true);
        }

        protected void txtRatingId_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtRatingId.Text))
            {
                txtTripNumber.Text = string.Empty;
                txtFromDate.Text = string.Empty;
                txtToDate.Text = string.Empty;

                txtTripNumber.Enabled = false;
                txtFromDate.Enabled = false;
                txtToDate.Enabled = false;
                ddlPropertyGroup.Enabled = false;
                ddlRatingType.Enabled = false;
            }
            else
            {
                txtTripNumber.Enabled = true;
                txtFromDate.Enabled = true;
                txtToDate.Enabled = true;
                ddlPropertyGroup.Enabled = true;
                ddlRatingType.Enabled = true;

                BindPropertyGroup();
                BindRatingTypes();
                SelectAllRatingAndProperties();
                ddlPropertyGroup.SetDropdownTitle(_propertyGroups);
            }
        }

        #endregion

        #region " Navigation of Trip  "

        private void BindControlsData()
        {
            if (Session[AppConstants.TRIP_SELECTED_TripNumber] != null
                && long.TryParse(Session[AppConstants.TRIP_SELECTED_TripNumber].ToString(), out long tripNumber))
            {
                txtTripNumber.Text = Session[AppConstants.TRIP_SELECTED_TripNumber].ToString();
                if (Session[AppConstants.TRIP_SELECTED_PROPERTIES] != null)
                {
                    List<long> tripIds = (List<long>)Session[AppConstants.TRIP_SELECTED_PROPERTIES];
                    if (!tripIds.IsNullOrEmpty())
                    {
                        foreach (ListItem property in ddlPropertyGroup.Items)
                        {
                            bool IsPropertySelected = false;
                            IsPropertySelected = tripIds.Any(x => x == Convert.ToInt64(property.Value));
                            property.Selected = IsPropertySelected;
                        }
                    }
                }
                if (Session[AppConstants.TRIP_SELECTED_RATING_TYPE] != null)
                {
                    List<RatingType> ratingTypes = (List<RatingType>)Session[AppConstants.TRIP_SELECTED_RATING_TYPE];
                    if (!ratingTypes.IsNullOrEmpty())
                    {
                        foreach (ListItem rating in ddlRatingType.Items)
                        {
                            bool IsPropertySelected = false;
                            IsPropertySelected = ratingTypes.Any(x => x.RatingTypeID == Convert.ToInt64(rating.Value));
                            rating.Selected = IsPropertySelected;
                        }
                    }
                }
            }
        }

        #endregion

        #region " Trip Ratings Function's "

        private void DefaultTripsTab(string linkId = "Default")
        {
            //This is a safeguard in the code to handle cases where a user does not have the required permissions
            //but manages to enable the Trip History link using browser developer tools (Inspect Element) or JavaScript manipulation.
            if (linkId == "btnTripSummary" && !objGroupPermissionInfo.VIEWTRIPHIST)
            {
                linkId = "btnPlyrTrpHstry";
            }

            btnPlyrTrpHstry.RemoveCssClass("active");
            btnPlayerRatings.RemoveCssClass("active");
            btnActivityCharts.RemoveCssClass("active");
            btnTripSummary.RemoveCssClass("active");
            ResetTripRatingControls(false);
            switch (linkId)
            {
                case "btnPlyrTrpHstry":
                case "Default":
                    btnPlyrTrpHstry.AddCssClass("active");
                    plyrTripHstry.Visible = true;
                    dvTripPlayerRatings.Visible = false;
                    divPlayerChart.Visible = false;
                    divTripSummary.Visible = false;
                    ucUserSeletedGraph.LoadTrips();
                    break;
                case "btnPlayerRatings":
                    btnPlayerRatings.AddCssClass("active");
                    plyrTripHstry.Visible = false;
                    dvTripPlayerRatings.Visible = true;
                    divPlayerChart.Visible = false;
                    divTripSummary.Visible = false;
                    BindPropertyGroup();
                    BindRatingTypes();
                    SelectAllRatingAndProperties();
                    SearchTripsAndTripRatings(true, true);
                    ddlPropertyGroup.SetDropdownTitle(_propertyGroups);
                    break;
                case "btnActivityCharts":
                    btnActivityCharts.AddCssClass("active");
                    plyrTripHstry.Visible = false;
                    dvTripPlayerRatings.Visible = false;
                    divPlayerChart.Visible = true;
                    divTripSummary.Visible = false;
                    ucPlayerChart.LoadCharts();
                    break;
                case "btnTripSummary":
                    btnTripSummary.AddCssClass("active");
                    plyrTripHstry.Visible = false;
                    dvTripPlayerRatings.Visible = false;
                    divPlayerChart.Visible = false;
                    divTripSummary.Visible = true;
                    ucPlayerLTDTripSummary.LoadLTDGrid();
                    break;
            }
        }

        private void SearchTripsAndTripRatings(bool isMaxTripNumber, bool isSearch = false)
        {
            _tripCardDetails = null;
            _allRatingData = null;
            _filterRatingData = null;
            BindAllDataForTripRatings(isMaxTripNumber, isSearch);
        }

        protected decimal GetDecimalFormat(string decimalNo)
        {
            var isNumeric = int.TryParse(decimalNo, out _);

            return isNumeric ? Convert.ToDecimal(decimalNo) : Convert.ToDecimal(decimalNo.Remove(0, 1));
        }

        protected string GetFormatedString(decimal amount, string currency = "$")
        {
            bool isNegative = amount < 0;

            if (isNegative)
            {
                amount = -amount;
            }

            string formattedAmount;
            if (isNegative)
            {
                formattedAmount = $"({currency ?? "$"}{amount})";
            }
            else
            {
                formattedAmount = $"{currency}{Math.Abs(amount)}";
            }

            return formattedAmount;
        }

        private void BindAllDataForTripRatings(bool isMaxTripNumber, bool isSearch)
        {
            BindTripDetailCard(isMaxTripNumber, isSearch);
            BindTripRatingCards(isMaxTripNumber, isSearch);
            ResetTripRatingControls(isSearch);
        }

        private void BindTripDetailCard(bool isMaxTripNumber, bool isSearch)
        {
            try
            {
                if (_tripCardDetails == null || isSearch)
                {
                    IEnumerable<RatingDataPoints> lstOfRatingDataPnts = ApiHelper.RestApiAccess.GetTripDataPointsAndDetails(GetTripRatingData(isMaxTripNumber));

                    if (lstOfRatingDataPnts != null && lstOfRatingDataPnts.Count() > 0)
                    {
                        List<RatingDataPoints> ratingDataPoints = lstOfRatingDataPnts.ToList();
                        List<RatingDataPoints> ratingDatas = new List<RatingDataPoints>();
                        foreach (var dtValue in ratingDataPoints)
                        {
                            if (dtValue.TotalNoOfTrips == 0) continue;
                            if (dtValue.Name.Equals(NumberofRatedDays, StringComparison.InvariantCultureIgnoreCase)) continue;

                            string colName;
                            string colValue;
                            (colName, colValue) = GetFormattedDataPointLabel(dtValue.Name, dtValue.Value);
                            ratingDatas.Add(new RatingDataPoints()
                            {
                                Name = colName,
                                Value = colValue,
                                TotalNoOfTrips = dtValue.TotalNoOfTrips,
                                TotalNoOfProperties = dtValue.TotalNoOfProperties,
                                TripStartDate = Convert.ToDateTime(dtValue.TripStartDate.ToString(DateFormat)),
                                TripEndDate = Convert.ToDateTime(dtValue.TripEndDate.ToString(DateFormat))
                            });
                        }
                        _tripCardDetails = ratingDatas.OrderBy(x => x.Name).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private (string, string) GetFormattedDataPointLabel(string dataPointName, string dataPointVal)
        {
            string updatedName = string.Empty;
            string dataPointValue = string.Empty;
            if (dataPointName.Equals(TheoWin, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"Total {LabelNameTheoWin}";
                dataPointValue = GetFormatedString(Convert.ToDecimal(dataPointVal));
            }
            else if (dataPointName.Equals(ActualWinORLoss, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"Total {LabelNameActualWinORLoss}";
                dataPointValue = GetFormatedString(Convert.ToDecimal(dataPointVal));
            }
            else if (dataPointName.Equals(Spend, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"Total {Spend}";
                dataPointValue = GetFormatedString(Convert.ToDecimal(dataPointVal));
            }
            else if (dataPointName.Equals(NumberofRatedDays, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"{LabelNameNumberofRatedDays}";
                dataPointValue = dataPointVal;
            }
            else if (dataPointName.Equals(TimePlayed, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"Total {LabelNameTimePlayed}";
                TimeSpan time = TimeSpan.FromSeconds(Convert.ToDouble(dataPointVal));
                dataPointValue = time.ToString(@"hh\:mm\:ss");
            }
            else if (dataPointName.Equals(AvgDailyTheo, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"Total {LabelNameAvgDailyTheo}";
                dataPointValue = GetFormatedString(Convert.ToDecimal(dataPointVal));
            }
            else if (dataPointName.Equals(AvgDailyWin, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"Total {LabelNameAvgDailyWin}";
                dataPointValue = GetFormatedString(Convert.ToDecimal(dataPointVal));
            }
            else if (dataPointName.Equals(AvgDailySpend, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"Total {LabelNameAvgDailySpend}";
                dataPointValue = GetFormatedString(Convert.ToDecimal(dataPointVal));
            }
            else if (dataPointName.Equals(CoinIn, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"{TripDataPointsConstants.COIN_IN_DISPLAYNAME}";
                dataPointValue = GetFormatedString(Convert.ToDecimal(dataPointVal));
            }
            else if (dataPointName.Equals(TotalWager, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"Total {LabelNameTotalWager}";
                dataPointValue = GetFormatedString(Convert.ToDecimal(dataPointVal));
            }
            else if (dataPointName.Equals(TheoWin, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"Total {LabelNameTheoWin}";
                dataPointValue = GetFormatedString(Convert.ToDecimal(dataPointVal));
            }
            else if (dataPointName.Equals(AverageBet, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"Total {LabelNameAverageBet}";
                dataPointValue = GetFormatedString(Convert.ToDecimal(dataPointVal));
            }
            else if (dataPointName.Equals(Jackpots, StringComparison.InvariantCultureIgnoreCase))
            {
                updatedName = $"{LabelNameJackpots}";
                dataPointValue = GetFormatedString(Convert.ToDecimal(dataPointVal));
            }

            return (string.IsNullOrEmpty(updatedName) ? dataPointName : updatedName, dataPointValue);
        }

        private void BindTripRatingCards(bool isMaxTripNumber, bool isSearch)
        {
            try
            {
                if (_allRatingData == null || isSearch)
                {
                    IEnumerable<Dictionary<string, object>> lstOfRatingData = ApiHelper.RestApiAccess.GetTripRatingData(GetTripRatingData(isMaxTripNumber));

                    long ratingID = 0;
                    Dictionary<long, List<KeyValuePair>> collectionOfRatings = new Dictionary<long, List<KeyValuePair>>();

                    if (lstOfRatingData != null && lstOfRatingData.Count() > 0)
                    {
                        foreach (var dictionary in lstOfRatingData)
                        {
                            List<KeyValuePair> listOfRating = new List<KeyValuePair>();
                            foreach (var ratingData in dictionary)
                            {
                                if (ratingData.Key == STATUS)
                                {
                                    var statusValue = ratingData.Value;
                                    if (Convert.ToString(statusValue) != NA)
                                    {
                                        switch (Convert.ToString(ratingData.Value))
                                        {
                                            case PROCESSED:
                                            case IGNORED:
                                                listOfRating.Add(new KeyValuePair() { Key = ratingData.Key, Value = $"{EXCESSIVE_COIN_IN_RATING} - {ratingData.Value}" });
                                                break;

                                            default:
                                                listOfRating.Add(new KeyValuePair() { Key = ratingData.Key, Value = $"{EXCESSIVE_COIN_IN_RATING} - {UN_PROCESSED}" });
                                                break;
                                        }
                                    }
                                }

                                if (!string.IsNullOrEmpty(Convert.ToString(ratingData.Value))
                                    && ratingData.Key != STATUS
                                    && ratingData.Key != OLD_RATINGID)
                                {
                                    KeyValuePair keyValuePair = new KeyValuePair
                                    {
                                        Key = ratingData.Key.Equals(GAMEDATE, StringComparison.InvariantCultureIgnoreCase) ? LabelNameGamingDte : ratingData.Key
                                    };

                                    if (ratingData.Key.Equals(TimePlayed, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        keyValuePair.Key = LabelNameTimePlayed;
                                        TimeSpan time = TimeSpan.FromSeconds(Convert.ToDouble(ratingData.Value));
                                        keyValuePair.Value = time.ToString(@"hh\:mm\:ss");
                                    }
                                    else if (ratingData.Key.IsIn(CREATEDDATE, GAMEDATE))
                                    {
                                        keyValuePair.Value = Convert.ToDateTime(ratingData.Value.ToString()).ToString(DateFormat);
                                    }
                                    else if (ratingData.Key.IsIn(ENDDATETIME, STARTDATETIME, TRANDATETIME))
                                    {
                                        keyValuePair.Value = Convert.ToDateTime(ratingData.Value.ToString()).ToString(DateFormat + " HH:mm tt");
                                    }
                                    else
                                    {
                                        if (ratingData.Key != PROPERTY_NAME
                                            && ratingData.Value.ToString().Contains("-"))
                                        {
                                            string negativeVal = ratingData.Value.ToString();
                                            negativeVal = negativeVal.Replace("-", string.Empty);
                                            keyValuePair.Value = $"({negativeVal})";
                                        }
                                        else
                                        {
                                            if (ratingData.Key.Equals("Rating ID", StringComparison.InvariantCultureIgnoreCase))
                                            {
                                                ratingID = Convert.ToInt64(ratingData.Value);
                                            }
                                            keyValuePair.Value = ratingData.Value.ToString();
                                        }
                                    }
                                    listOfRating.Add(keyValuePair);
                                }
                            }
                            collectionOfRatings.Add(ratingID, listOfRating);
                        }
                        _allRatingData = new Dictionary<long, List<KeyValuePair>>();
                        foreach (var item in collectionOfRatings.OrderByDescending(k => k.Key))
                        {
                            _allRatingData.Add(item.Key, item.Value);
                        }
                        _filterRatingData = _allRatingData;
                    }

                    if (_allRatingData == null)
                    {
                        dvPaging.Visible = false;
                    }
                    else
                    {
                        dvPaging.Visible = _allRatingData.Count > NOOFRATINGSPERPAGE;
                        if (dvPaging.Visible)
                        {
                            GetPagingNumberFromList(_allRatingData.Count);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                dvPaging.Visible = false;
            }
        }

        private void GetPagingNumberFromList(int numberOfRatings)
        {
            if (numberOfRatings > 0)
            {
                int page = numberOfRatings / NOOFRATINGSPERPAGE;
                int remainPage = numberOfRatings % NOOFRATINGSPERPAGE;
                if (remainPage != 0)
                {
                    page++;
                }

                var source = new Dictionary<int, int>();

                for (int i = 1; i <= page; i++)
                {
                    source.Add(i, i);
                }

                ddlPaging.DataSource = source;
                ddlPaging.DataValueField = "Key";
                ddlPaging.DataTextField = "Value";
                ddlPaging.DataBind();
                ddlPaging.Items.Insert(0, "Go To Page");
            }
        }
        private TripRatingSearchOption GetTripRatingData(bool isMaxNumber)
        {
            TripRatingSearchOption ratingSearchOption = new TripRatingSearchOption
            {
                PlayerID = Convert.ToInt64(Session["PlayerId"])
            };
            if (string.IsNullOrEmpty(txtTripNumber.Text))
            {
                ratingSearchOption.Tripnumber = null;
            }
            else
            {
                ratingSearchOption.Tripnumber = Convert.ToInt64(txtTripNumber.Text);
            }
            if (string.IsNullOrEmpty(txtRatingId.Text))
            {
                ratingSearchOption.RatingId = null;
            }
            else
            {
                ratingSearchOption.RatingId = Convert.ToInt64(txtRatingId.Text);
                SelectAllRatingAndProperties();
            }
            if (string.IsNullOrEmpty(txtFromDate.Text))
            {
                if (!string.IsNullOrEmpty(txtToDate.Text))
                    ratingSearchOption.FromDate = SqlDateTime.MinValue.Value;
                else
                    ratingSearchOption.FromDate = null;
            }
            else
            {
                ratingSearchOption.FromDate = Convert.ToDateTime(txtFromDate.Text);
            }
            if (string.IsNullOrEmpty(txtToDate.Text))
            {
                if (!string.IsNullOrEmpty(txtFromDate.Text))
                    ratingSearchOption.ToDate = DateTime.Now.AddDays(1);
                else
                    ratingSearchOption.ToDate = null;
            }
            else
            {
                ratingSearchOption.ToDate = Convert.ToDateTime(txtToDate.Text).AddDays(1);
            }
            ratingSearchOption.IsMaxTripNumber = isMaxNumber;
            ratingSearchOption.Properties = GetAllSelectedPropertyIds();
            ratingSearchOption.RatingTypes = GetAllSelectedRatingIds();
            return ratingSearchOption;
        }

        private void ResetTripRatingControls(bool isSearch)
        {
            if (!isSearch)
            {
                txtTripNumber.Text = String.Empty;
                txtRatingId.Text = String.Empty;
                txtFromDate.Text = String.Empty;
                txtToDate.Text = String.Empty;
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

                ddlPropertyGroup.Items.Clear();
                if (propertyGroups != null && propertyGroups.Count != 0)
                {
                    ddlPropertyGroup.DataSource = propertyGroups.OrderBy(p => p.Name);
                    ddlPropertyGroup.DataTextField = "Name";
                    ddlPropertyGroup.DataValueField = "ID";
                    ddlPropertyGroup.DataBind();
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
                List<RatingType> ratingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();
                ratingTypes.RemoveAll(x => x.RatingTypeName.IsIn(AppConstants.ManSlotRatingType
                , AppConstants.Parimutuel
                , AppConstants.ManTableRatingType
                , AppConstants.CardSpendRatingType
                , AppConstants.VoidTableRatingType
                , AppConstants.OtherRatingType));

                ddlRatingType.Items.Clear();
                if (ratingTypes != null && ratingTypes.Count != 0)
                {
                    ddlRatingType.DataSource = ratingTypes.OrderBy(p => p.RatingTypeName);
                    ddlRatingType.DataTextField = "RatingTypeName";
                    ddlRatingType.DataValueField = "RatingTypeID";
                    ddlRatingType.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void SelectAllRatingAndProperties()
        {
            foreach (ListItem property in ddlPropertyGroup.Items)
            {
                property.Selected = true;
            }
            foreach (ListItem rating in ddlRatingType.Items)
            {
                rating.Selected = true;
            }
        }
        private List<Ati.Buckets.Models.BO.TripConfiguration.Property> GetAllSelectedPropertyIds()
        {
            List<Property> selectedProperties = new List<Property>();
            var selected = ddlPropertyGroup.Items.Cast<ListItem>().Where(item => item.Selected).Count();
            if (selected > 0)
            {
                foreach (ListItem item in ddlPropertyGroup.Items)
                {
                    if (item.Selected && long.TryParse(item.Value, out long pgroupId))
                    {
                        var propertyGroup = _propertyGroups.FirstOrDefault(p => p.ID.Equals(pgroupId));
                        if (!selectedProperties.Any(p => p.PropertyGroupId.Equals(propertyGroup.TransactionPropertyGroupID)))
                        {
                            selectedProperties.Add(new Property()
                            {
                                PropertyGroupId = propertyGroup.TransactionPropertyGroupID,
                                PropertyId = 0,
                            });
                        }
                    }
                }
            }
            return selectedProperties;
        }

        private List<RatingType> GetAllSelectedRatingIds()
        {
            List<RatingType> selectedRatingTypes = new List<RatingType>();
            var ratingsSelected = ddlRatingType.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (ratingsSelected > 0)
            {
                foreach (ListItem item in ddlRatingType.Items)
                {
                    if (item.Selected)
                    {
                        RatingType ratingIds = new RatingType { RatingTypeID = Convert.ToInt32(item.Value), RatingTypeName = item.Text };
                        selectedRatingTypes.Add(ratingIds);
                    }
                }
            }
            return selectedRatingTypes;
        }

        #endregion

        #region " Paging With Ratings "

        private void GetNextRatingsFromPage(int pageNumber = 0)
        {
            if (pageNumber != 0)
            {
                pageNumber--;
            }

            int pageNo = pageNumber;
            int numberOfObjectsPerPage = NOOFRATINGSPERPAGE;

            _filterRatingData = new Dictionary<long, List<KeyValuePair>>();
            foreach (var item in _allRatingData.Skip(numberOfObjectsPerPage * pageNo).Take(numberOfObjectsPerPage))
            {
                _filterRatingData.Add(item.Key, item.Value);
            }
        }

        protected void btnFirstTrp_Click(object sender, EventArgs e)
        {
            GetNextRatingsFromPage();
            ddlPaging.SelectedIndex = 0;
            lblFrstTrp.Attributes.Remove("class");
            lblFrstTrp.Attributes.Add("class", "btn paging-active paging-btn");
            lblLstTrp.Attributes.Add("class", "btn paging-bg paging-btn");
            lblNxtTrp.Attributes.Add("class", "btn paging-bg");
        }

        protected void btnLstTrp_Click(object sender, EventArgs e)
        {
            int lastPageNo = ddlPaging.Items.Count - 1;
            GetNextRatingsFromPage(lastPageNo);
            ddlPaging.SelectedIndex = 0;
            lblLstTrp.Attributes.Remove("class");
            lblLstTrp.Attributes.Add("class", "btn paging-active paging-btn");
            lblFrstTrp.Attributes.Add("class", "btn paging-bg paging-btn");
            lblNxtTrp.Attributes.Add("class", "btn paging-bg");
        }

        protected void ddlPaging_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPaging.SelectedIndex != 0)
            {
                GetNextRatingsFromPage(Convert.ToInt32(ddlPaging.SelectedItem.Text));
                lblNxtTrp.Attributes.Remove("class");
                lblNxtTrp.Attributes.Add("class", "btn paging-active");
                lblFrstTrp.Attributes.Add("class", "btn paging-bg paging-btn");
                lblLstTrp.Attributes.Add("class", "btn paging-bg paging-btn");
            }
            if (ddlPaging.SelectedIndex == 0)
                btnFirstTrp_Click(null, null);
        }

        #endregion
    }
}

