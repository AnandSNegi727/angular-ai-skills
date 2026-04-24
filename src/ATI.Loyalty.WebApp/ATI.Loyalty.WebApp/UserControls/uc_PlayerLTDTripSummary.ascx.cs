using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripDetailedView;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Config.TripConfiguration.LTDTripHistory;
using ATI.Loyalty.Models.BO.Config.TripConfiguration.SearchOption;
using ATI.Loyalty.Models.Enums;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Entity.Trips;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using CommonDataHelper = ATI.Loyalty.Common.Data.Helper;
using CommonShared = ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_PlayerLTDTripSummary : BaseUserControl
    {
        #region // Page constants and properties 

        private readonly IExpenseRevenueDAL _expenseRevenueDAL = null;
        protected const short PAGE_SIZE = 4;

        public uc_PlayerLTDTripSummary()
        {
            _expenseRevenueDAL = new ExpenseRevenueDAL(CommonShared.GlobalConstants.LOYALTYCONNSTRING);
        }

        private List<BucketViewInfo> _bucketViewCollection => BucketApiHandler.ApiAccess.GetAllBucketViews();

        private IEnumerable<PropertyGroups> PropertyGroups
        {
            get => (ViewState["PropertyGroups"] != null) ? (IEnumerable<PropertyGroups>)ViewState["PropertyGroups"] : null;
            set => ViewState["PropertyGroups"] = value;
        }

        private List<TripPeriodAttributes> TripPeriodAttributes
        {
            get => (ViewState["TripPeriodAttributes"] != null) ? (List<TripPeriodAttributes>)ViewState["TripPeriodAttributes"] : null;
            set => ViewState["TripPeriodAttributes"] = value;
        }

        private List<RatingType> RatingTypes
        {
            get => (ViewState["RatingTypes"] != null) ? (List<RatingType>)ViewState["RatingTypes"] : null;
            set => ViewState["RatingTypes"] = value;
        }

        private int UniversalPromoBucketViewId => _bucketViewCollection.FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture))?.Id ?? 0;

        private long PlayerID => Convert.ToInt64(Session["PlayerId"]);

        private int SessionUserId => Convert.ToInt32(Session["LoginUserId"]);

        private TripDetailedView _tripDetailedViewConfiguration
        {
            get => (ViewState["TripDetailedView"] != null) ? (TripDetailedView)ViewState["TripDetailedView"] : null;
            set => ViewState["TripDetailedView"] = value;
        }

        protected LifeToDateTripHistory _totalTripDetails
        {
            get => (ViewState["LifeToTripHistory"] != null)
                    ? (LifeToDateTripHistory)ViewState["LifeToTripHistory"]
                    : null;
            set => ViewState["LifeToTripHistory"] = value;
        }

        protected List<SingleTripHistory> _singleTripDetails
        {
            get => (ViewState["SingleTripHistory"] != null)
                    ? (List<SingleTripHistory>)ViewState["SingleTripHistory"]
                    : null;
            set => ViewState["SingleTripHistory"] = value;
        }

        protected List<SingleTripHistory> _filteredTripHistory
        {
            get => (ViewState["_filteredTripHistory"] != null)
                    ? (List<SingleTripHistory>)ViewState["_filteredTripHistory"]
                    : null;
            set => ViewState["_filteredTripHistory"] = value;
        }

        protected List<BucketViewDetail> _lifeToTripBucketsHistory
        {
            get => (ViewState["BucketViewDetails"] != null)
                    ? (List<BucketViewDetail>)ViewState["BucketViewDetails"]
                    : null;
            set => ViewState["BucketViewDetails"] = value;
        }

        protected string UniPromoBucketViewName => _bucketViewCollection.FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture))?.DisplayName ?? string.Empty;

        protected string TierPointBucketViewName => _bucketViewCollection.FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.DisplayName ?? string.Empty;

        #endregion

        #region // Page Events 


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (_tripDetailedViewConfiguration == null)
                {
                    _tripDetailedViewConfiguration = ApiHelper.RestApiAccess.GetTripDetailByType(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER, true, true, true, SessionUserId);
                }

                BindDateRange();
                BindPropertyGroup();
                BindRatingTypes();
                BindTripDetailSettings();
            }
            ddlProperty.SetDropdownTitle(PropertyGroups);
            ShowHidePeriodValueControl();
        }

        protected void BtnTripHistorySearch_Click(object sender, EventArgs e)
        {
            LoadLTDGrid();
        }

        protected void LnkTrpNmbr_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Request.Url.Query))
                return;

            if (!string.IsNullOrEmpty(hidTripNumber.Value)
                && long.TryParse(hidTripNumber.Value, out long tripNumber))
            {
                Session[AppConstants.TRIP_SELECTED_PROPERTIES] = GetSelectedPropertyGroupIds();
                Session[AppConstants.TRIP_SELECTED_RATING_TYPE] = GetSelectedRatingTypeIds();
                Session[AppConstants.TRIP_SELECTED_TripNumber] = tripNumber;
                string RedirectionUrl = $"DashBoardTrips.aspx?UPlayerId={Session[CommonShared.GlobalConstants.UniversalPlayerId_Str]}&PlayerId={Session[CommonShared.GlobalConstants.PLAYER_ID]}&";
                Response.Redirect(RedirectionUrl, false);
            }
        }

        #endregion

        #region // Public Methods

        public void LoadLTDGrid()
        {
            try
            {
                if (_tripDetailedViewConfiguration != null &&
                   _tripDetailedViewConfiguration.DataPointAttributeValues.IsNullOrEmpty() &&
                   _tripDetailedViewConfiguration.PeriodAttributeValues.IsNullOrEmpty() &&
                   _tripDetailedViewConfiguration.TripConfigurationSettings.IsNullOrEmpty())
                    return;

                if (!IsValidSearch()) return;

                short defaultPrecision = 2;
                decimal profitability = 0;
                short profitabilityAmountPrecision = 0;
                string profitabilitySelectedCurrencySymbol = string.Empty;
                var dateRangeFilterText = ddldbTripsDateRange.SelectedItem.Text;

                var searchCriteria = GetLtdSearchOption();
                PlayerLTDTripHistory ltdTripHistory = ApiHelper.RestApiAccess.GetLTDTripHistory(searchCriteria);

                if (ltdTripHistory != null
                    && !ltdTripHistory.TripDetails.IsNullOrEmpty())
                {
                    if (dateRangeFilterText.Equals(AppConstants.MTD)
                        || dateRangeFilterText.Equals(AppConstants.YTD)
                        || dateRangeFilterText.Equals(AppConstants.LastMonthPeriodAttribute)
                        || dateRangeFilterText.Equals(AppConstants.LastDaysPeriodAttribute))
                    {
                        searchCriteria.ToDate = searchCriteria.ToDate.Value.AddDays(-1);
                        ltdTripHistory.TripDetails = ltdTripHistory.TripDetails
                            .Where(x => (x.StartDate.ToUniversalTime().Date >= searchCriteria.FromDate.Value.Date && x.StartDate.ToUniversalTime().Date <= searchCriteria.ToDate.Value.Date)
                                     || (x.EndDate.ToUniversalTime().Date >= searchCriteria.FromDate.Value.Date && x.EndDate.ToUniversalTime().Date <= searchCriteria.ToDate.Value.Date)).ToList();
                    }
                }

                if (ltdTripHistory != null
                    && !ltdTripHistory.TripDetails.IsNullOrEmpty())
                {
                    if (!ltdTripHistory.BucketViewDetails.IsNullOrEmpty())
                    {
                        _lifeToTripBucketsHistory = new List<BucketViewDetail>();
                        var tripList = ltdTripHistory.BucketViewDetails.GroupBy(p => p.TripNumber).ToList();

                        if (dateRangeFilterText.Equals(AppConstants.LastTripPeriodAttribute)
                            && int.TryParse(txtTripPeriodValue.Text, out int pValue))
                        {
                            ltdTripHistory.BucketViewDetails = new List<BucketViewDetail>();
                            tripList = tripList?.OrderByDescending(t => t.Key)?.Take(pValue).ToList();
                            foreach (var ltdGroupItem in tripList)
                            {
                                ltdTripHistory.BucketViewDetails.AddRange(ltdGroupItem.ToList());
                            }
                        }

                        if (!tripList.IsNullOrEmpty())
                        {
                            foreach (var trip in tripList)
                            {
                                var lifeToTripBucketsHistory = new List<BucketViewDetail>();

                                foreach (var bckt in trip)
                                {
                                    if (!lifeToTripBucketsHistory.Any(b => b.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID))
                                    {
                                        var currencySymbol = ltdTripHistory.BucketViewDetails.FirstOrDefault(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber && !string.IsNullOrEmpty(x.CurrencySymbol))?.CurrencySymbol;
                                        defaultPrecision = string.IsNullOrEmpty(bckt.DataPrecision.ToString()) ? defaultPrecision : (short)bckt.DataPrecision;

                                        BucketViewDetail viewDetails = new BucketViewDetail
                                        {
                                            TripNumber = bckt.TripNumber,
                                            ConsolidatedOrDefaultBvID = bckt.ConsolidatedOrDefaultBvID,
                                            BucketViewDisplayName = bckt.BucketViewDisplayName,
                                            BucketViewName = bckt.BucketViewName,
                                            DataPrecision = bckt.DataPrecision,
                                            CurrencySymbol = currencySymbol,
                                            PromoAdjusted = GetFormattedAmount(ltdTripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.PromoAdjusted), defaultPrecision),
                                            PromoBalanceUsed = GetFormattedAmount(ltdTripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.PromoBalanceUsed), string.IsNullOrEmpty(bckt.DataPrecision.ToString()) ? defaultPrecision : (short)bckt.DataPrecision),
                                            Earning = GetFormattedAmount(ltdTripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.Earning), defaultPrecision),
                                            Adjusted = GetFormattedAmount(ltdTripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.Adjusted), defaultPrecision),
                                            TierPoints = GetFormattedAmount(ltdTripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.TierPoints), defaultPrecision),
                                            CompRedeemed = GetFormattedAmount(ltdTripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.CompRedeemed), defaultPrecision),
                                            PrizeRedeemed = GetFormattedAmount(ltdTripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.PrizeRedeemed), defaultPrecision),
                                            BucketAwardsRedeemed = GetFormattedAmount(ltdTripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.BucketAwardsRedeemed), defaultPrecision),
                                            PointEarned = GetFormattedAmount(ltdTripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.Earning) + ltdTripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.Adjusted), defaultPrecision),
                                            BucketCategory = string.IsNullOrEmpty(bckt.BucketCategory) ? bckt.BucketCategory : bckt.BucketCategory.Trim()
                                        };
                                        lifeToTripBucketsHistory.Add(viewDetails);
                                    }
                                }
                                _lifeToTripBucketsHistory.AddRange(lifeToTripBucketsHistory);
                            }
                        }

                        #region //Total trip history calculation

                        var firstTrip = ltdTripHistory?.TripDetails?.FirstOrDefault();
                        if (firstTrip != null)
                        {
                            profitability = firstTrip.Profitability;
                            profitabilityAmountPrecision = firstTrip.ProfitabilityAmountPrecision;
                            profitabilitySelectedCurrencySymbol = firstTrip.ProfitabilitySelectedCurrencySymbol;
                        }

                        var bucketViewGroup = _lifeToTripBucketsHistory.GroupBy(lf => lf.ConsolidatedOrDefaultBvID).ToList();
                        var bucketViewListMain = new List<BucketViewDetail>();
                        if (bucketViewGroup != null)
                        {
                            foreach (var bckt in bucketViewGroup)
                            {
                                List<BucketViewDetail> result = bckt.ToList<BucketViewDetail>();
                                var models = new BucketViewDetail()
                                {
                                    TripNumber = result.FirstOrDefault().TripNumber,
                                    ConsolidatedOrDefaultBvID = bckt.FirstOrDefault().ConsolidatedOrDefaultBvID,
                                    BucketViewDisplayName = bckt.FirstOrDefault().BucketViewDisplayName,
                                    BucketViewName = bckt.FirstOrDefault().BucketViewName,
                                    DataPrecision = bckt.FirstOrDefault().DataPrecision,
                                    CurrencySymbol = bckt.FirstOrDefault().CurrencySymbol,
                                    PromoAdjusted = bckt.Sum(b => b.PromoAdjusted),
                                    PromoBalanceUsed = bckt.Sum(b => b.PromoBalanceUsed),
                                    Earning = bckt.Sum(b => b.Earning),
                                    Adjusted = bckt.Sum(b => b.Adjusted),
                                    TierPoints = bckt.Sum(b => b.TierPoints),
                                    CompRedeemed = bckt.Sum(b => b.CompRedeemed),
                                    PrizeRedeemed = bckt.Sum(b => b.PrizeRedeemed),
                                    BucketAwardsRedeemed = bckt.Sum(b => b.BucketAwardsRedeemed),
                                    PointEarned = bckt.Sum(b => b.PointEarned),
                                    BucketCategory = bckt.FirstOrDefault().BucketCategory,
                                };

                                bucketViewListMain.Add(models);
                            }
                        }

                        var tldTripDetailsGroups = ltdTripHistory.TripDetails.GroupBy(t => t.Trip);
                        if (dateRangeFilterText.Equals(AppConstants.LastTripPeriodAttribute)
                            && int.TryParse(txtTripPeriodValue.Text, out int bValue))
                        {
                            tldTripDetailsGroups = tldTripDetailsGroups?.OrderByDescending(t => t.Key)?.Take(bValue).ToList();
                            ltdTripHistory.TripDetails = new List<PlayerLTDTripDetail>();
                            foreach (var ltdGroup in tldTripDetailsGroups)
                            {
                                ltdTripHistory.TripDetails.AddRange(ltdGroup.ToList());
                            }
                        }

                        _totalTripDetails = new LifeToDateTripHistory
                        {
                            // Total Trip history details
                            TotalTrips = tldTripDetailsGroups.Count(),
                            TotalProperties = ltdTripHistory.TripDetails.GroupBy(l => l.PropertyID).Count(),
                            StartDate = ltdTripHistory.TripDetails.Min(x => x.StartDate).ToShortDateString(),
                            EndDate = ltdTripHistory.TripDetails.Max(x => x.EndDate).ToShortDateString(),
                            DaysPlayed = ltdTripHistory.TripDetails.GroupBy(t => t.Trip).Sum(x => x.FirstOrDefault().DaysPlayed),
                            TheoWin = FormatUtility.GetFormattedAmount(ltdTripHistory.TripDetails.Sum(x => x.TheoWin), profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
                            ActualWin = FormatUtility.GetFormattedAmount(ltdTripHistory.TripDetails.Sum(x => x.ActualWin), profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
                            Profitability = FormatUtility.GetFormattedAmount(profitability, profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
                            ProfitabilityToolTip = FormatUtility.GetFormattedAmount(profitability, profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol),
                            PromoAdjusted = FormatUtility.GetFormattedAmount(bucketViewListMain.Sum(x => x.PromoAdjusted), Convert.ToInt16(bucketViewListMain.Where(p => !string.IsNullOrEmpty(p.BucketCategory) && p.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision), bucketViewListMain.Where(x => !string.IsNullOrEmpty(x.CurrencySymbol) && !string.IsNullOrEmpty(x.BucketCategory) && x.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol, IstrimExpected: true),
                            PromoBalanceUsed = FormatUtility.GetFormattedAmount(bucketViewListMain.Sum(x => x.PromoBalanceUsed), Convert.ToInt16(bucketViewListMain.Where(p => !string.IsNullOrEmpty(p.BucketCategory) && p.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision), bucketViewListMain.Where(x => !string.IsNullOrEmpty(x.CurrencySymbol) && !string.IsNullOrEmpty(x.BucketCategory) && x.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol, IstrimExpected: true),
                            TierPoints = FormatUtility.GetFormattedAmount(bucketViewListMain.Sum(x => x.TierPoints), Convert.ToInt16(bucketViewListMain.Where(t => !string.IsNullOrEmpty(t.BucketCategory) && t.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision), bucketViewListMain.Where(x => !string.IsNullOrEmpty(x.CurrencySymbol) && !string.IsNullOrEmpty(x.BucketCategory) && x.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol, IstrimExpected: true),
                            TripBucketViewDetails = bucketViewListMain
                        };

                        #endregion
                    }

                    #region // Single Trip history data

                    //For Single Trip history use _singleTripDetails viewstate
                    _singleTripDetails = new List<SingleTripHistory>();
                    var ltdTripHistoryGroups = ltdTripHistory.TripDetails.GroupBy(x => x.Trip).ToList();
                    if (dateRangeFilterText.Equals(AppConstants.LastTripPeriodAttribute)
                           && int.TryParse(txtTripPeriodValue.Text, out int value))
                    {
                        ltdTripHistoryGroups = ltdTripHistoryGroups?.OrderByDescending(t => t.Key)?.Take(value).ToList();
                    }

                    ltdTripHistoryGroups?.ForEach(tripGroup =>
                    {
                        var trip = tripGroup.First();
                        (string propCode, string propName) = GetProperty(tripGroup.ToList());
                        var offerRedeemed = GetOffersRedeemedValue(trip.Trip, ltdTripHistory.BucketViewDetails);
                        SingleTripHistory objsingletrip = new SingleTripHistory
                        {
                            TripNumber = trip.Trip,
                            PropertyID = trip.PropertyID,
                            Property = propName,
                            PropertyCode = propCode,
                            StartDate = trip.StartDate.ToShortDateString(),
                            EndDate = trip.EndDate.ToShortDateString().Equals(DateTime.MinValue.Date.ToShortDateString()) ? string.Empty : trip.EndDate.ToShortDateString(),
                            DaysPlayed = GetNumberOfDays(tripGroup.ToList()),
                            TheoWin = FormatUtility.GetFormattedAmount(tripGroup.Sum(t => t.TheoWin), profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
                            ActualWin = FormatUtility.GetFormattedAmount(tripGroup.Sum(t => t.ActualWin), profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),

                            IsOfferRedmdNegtve = offerRedeemed < 0,
                            OffersRedeemed = FormatUtility.GetFormattedAmount(offerRedeemed, defaultPrecision, trip.NonPromoOfferCurrency, IstrimExpected: true),

                            TripStatus = trip.TripStatus,
                            TripType = trip.TripType,

                            IsPromoAdjustedNegtve = _lifeToTripBucketsHistory?.Where(xc => xc.TripNumber == trip.Trip && !string.IsNullOrEmpty(xc.BucketCategory) && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.PromoAdjusted < 0,
                            PromoAdjusted = FormatUtility.GetFormattedAmount(_lifeToTripBucketsHistory?.Where(xc => xc.TripNumber == trip.Trip && !string.IsNullOrEmpty(xc.BucketCategory) && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.PromoAdjusted ?? Convert.ToDecimal(0.00),
                                                                             Convert.ToInt16(_lifeToTripBucketsHistory?.Where(p => p.TripNumber == trip.Trip && !string.IsNullOrEmpty(p.BucketCategory) && p.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision),
                                                                             _lifeToTripBucketsHistory?.Where(xc => xc.TripNumber == trip.Trip && !string.IsNullOrEmpty(xc.BucketCategory) && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol,
                                                                             IstrimExpected: true),

                            IsPromoBlncdUsdNegtve = _lifeToTripBucketsHistory?.Where(xc => xc.TripNumber == trip.Trip && !string.IsNullOrEmpty(xc.BucketCategory) && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.PromoBalanceUsed < 0,
                            PromoBalanceUsed = FormatUtility.GetFormattedAmount(_lifeToTripBucketsHistory?.Where(xc => xc.TripNumber == trip.Trip && !string.IsNullOrEmpty(xc.BucketCategory) && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.PromoBalanceUsed ?? Convert.ToDecimal(0.00),
                                                                             Convert.ToInt16(_lifeToTripBucketsHistory?.Where(p => p.TripNumber == trip.Trip && !string.IsNullOrEmpty(p.BucketCategory) && p.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision),
                                                                             _lifeToTripBucketsHistory?.Where(xc => xc.TripNumber == trip.Trip && !string.IsNullOrEmpty(xc.BucketCategory) && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol,
                                                                             IstrimExpected: true),

                            IsTierPntErnNegtve = _lifeToTripBucketsHistory?.Where(xc => xc.TripNumber == trip.Trip && !string.IsNullOrEmpty(xc.BucketCategory) && xc.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.TierPoints < 0,
                            TierPointEarn = FormatUtility.GetFormattedAmount(_lifeToTripBucketsHistory?.Where(xc => xc.TripNumber == trip.Trip && !string.IsNullOrEmpty(xc.BucketCategory) && xc.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.TierPoints ?? Convert.ToDecimal(0.00),
                                                                             Convert.ToInt16(_lifeToTripBucketsHistory?.Where(t => t.TripNumber == trip.Trip && !string.IsNullOrEmpty(t.BucketCategory) && t.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision),
                                                                             _lifeToTripBucketsHistory?.Where(xc => xc.TripNumber == trip.Trip && !string.IsNullOrEmpty(xc.BucketCategory) && xc.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol,
                                                                             IstrimExpected: true),

                            BucketAwardsRedeemed = _lifeToTripBucketsHistory?.Where(xc => xc.TripNumber == trip.Trip).FirstOrDefault()?.BucketAwardsRedeemed ?? Convert.ToDecimal(0.00),
                        };
                        _singleTripDetails.Add(objsingletrip);
                    });
                    _singleTripDetails = _singleTripDetails.OrderByDescending(x => x.TripNumber).ToList();

                    _filteredTripHistory = _singleTripDetails;
                    #endregion
                }
                else
                {
                    ResetLTDHistory();
                }
            }
            catch (Exception ex)
            {
                ResetLTDHistory();
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            dvPaging.Visible = !_singleTripDetails.IsNullOrEmpty() && _singleTripDetails.Count > PAGE_SIZE;
            if (dvPaging.Visible)
            {
                GetPagingNumberFromList(_singleTripDetails.Count);
            }

        }

        private decimal GetOffersRedeemedValue(long tripNumber, List<BucketViewDetail> bucketViewDetails)
        {
            decimal offersRedeemed = 0;
            if (!bucketViewDetails.IsNullOrEmpty())
            {
                var tripDetails = bucketViewDetails.Where(x => x.TripNumber == tripNumber);
                if (!tripDetails.IsNullOrEmpty())
                {
                    offersRedeemed = tripDetails.Sum(x => x.OffersRedeemed);
                }
            }
            return offersRedeemed;
        }

        #endregion

        #region // Protected Methods

        protected string GetFormatedString(string currency, decimal amount)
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
                formattedAmount = $"{currency}({Math.Abs(amount)})";
            }

            return formattedAmount;
        }

        protected string GetBucketViewDisplayName(string bucketViewName, string postfix)
        {
            string displayName = $"{bucketViewName} {postfix}";
            if (displayName.Length > 20)
            {
                displayName = $"{displayName.Substring(0, 17)}...";
            }
            return displayName;
        }


        #endregion

        #region // Private Methods

        private int GetNumberOfDays(List<PlayerLTDTripDetail> tripDetail)
        {
            var numberOfDays = tripDetail.FirstOrDefault(t => t.DaysPlayed != 0)?.DaysPlayed ?? 0;
            return numberOfDays;
        }


        private (string, string) GetProperty(List<PlayerLTDTripDetail> tripDetails)
        {
            if (tripDetails == null || tripDetails.Count == 0) return (String.Empty, String.Empty);
            List<long> tripPropertyIds = tripDetails.GroupBy(t => t.PropertyID)?.Select(t => t.Key).ToList();
            IEnumerable<Property> porpertyCollection = PropertyGroups.SelectMany(b => b.PropertyGroupsProperties).Distinct();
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

        private void ResetLTDHistory()
        {
            _totalTripDetails = null;
            _lifeToTripBucketsHistory = null;
            _singleTripDetails = null;
            _filteredTripHistory = null;
        }

        private void BindDateRange()
        {
            if (TripPeriodAttributes.IsNullOrEmpty())
            {
                TripPeriodAttributes = ApiHelper.RestApiAccess.GetAllPeriodAttributes(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER);
            }

            if (!TripPeriodAttributes.IsNullOrEmpty())
            {
                ddldbTripsDateRange.DataTextField = "TripPeriodAttributeDisplayName";
                ddldbTripsDateRange.DataValueField = "TripPeriodAttributeID";
                ddldbTripsDateRange.DataSource = TripPeriodAttributes;
                ddldbTripsDateRange.DataBind();
            }
        }

        private void BindRatingTypes()
        {
            try
            {
                if (RatingTypes.IsNullOrEmpty())
                {
                    List<RatingType> ratingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();
                    ratingTypes.RemoveAll(x => x.RatingTypeName.IsIn(AppConstants.ManSlotRatingType,
                                                                    AppConstants.ManTableRatingType,
                                                                    AppConstants.CardSpendRatingType,
                                                                    AppConstants.VoidTableRatingType,
                                                                    AppConstants.OtherRatingType,
                                                                    AppConstants.Parimutuel));
                    RatingTypes = ratingTypes;
                }

                ddlTripRatingType.Items.Clear();
                if (!RatingTypes.IsNullOrEmpty())
                {
                    ddlTripRatingType.DataSource = RatingTypes.OrderBy(p => p.RatingTypeName);
                    ddlTripRatingType.DataTextField = AppConstants.RatingDataField;
                    ddlTripRatingType.DataValueField = AppConstants.RatingValueField;
                    ddlTripRatingType.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<RatingType> GetSelectedRatingTypes()
        {
            List<RatingType> selectedRatingTypes = new List<RatingType>();
            bool includeAllRatingTypes = ddlTripRatingType.Items.Cast<ListItem>().Count(item => item.Selected) == 0 ? true : false;

            foreach (ListItem item in ddlTripRatingType.Items)
            {
                if ((item.Selected || includeAllRatingTypes) && long.TryParse(item.Value, out long raingTypeId))
                {
                    selectedRatingTypes.Add(new RatingType() { RatingTypeID = raingTypeId });
                }
            }
            return selectedRatingTypes;
        }

        private List<RatingType> GetSelectedRatingTypeIds()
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

        private void BindPropertyGroup()
        {
            try
            {
                ddlProperty.Items.Clear();

                if (PropertyGroups.IsNullOrEmpty())
                {
                    PropertyGroups = ApiHelper.RestApiAccess.GetAllPropertyGroups(true);
                }
                List<PropertyGroups> propertyGroups = PropertyGroups?.Where(p => p.Active).ToList();

                if (!propertyGroups.IsNullOrEmpty())
                {
                    ddlProperty.DataSource = propertyGroups.OrderBy(p => p.Name);
                    ddlProperty.DataTextField = CommonShared.GlobalConstants.NAME;
                    ddlProperty.DataValueField = CommonShared.GlobalConstants.ID;
                    ddlProperty.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<Property> GetSelectedProperties()
        {
            List<Property> selectedProperties = new List<Property>();

            bool includeAllProperty = ddlProperty.Items.Cast<ListItem>().Count(item => item.Selected) == 0 ? true : false;

            foreach (ListItem item in ddlProperty.Items)
            {
                if ((item.Selected || includeAllProperty) && long.TryParse(item.Value, out long pgroupId))
                {
                    var propertyGroup = PropertyGroups.FirstOrDefault(p => p.ID.Equals(pgroupId));
                    if (!selectedProperties.Any(p => p.PropertyGroupId == propertyGroup.TransactionPropertyGroupID))
                    {
                        selectedProperties.Add(new Property()
                        {
                            PropertyGroupId = propertyGroup.TransactionPropertyGroupID,
                            PropertyId = propertyGroup.PropertyGroupsProperties.FirstOrDefault().PropertyId,
                        });
                    }
                }
            }
            return selectedProperties;
        }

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
                        txtFromDate.Text = periodAttribute.Value1;
                        txtToDate.Text = periodAttribute.Value2;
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

        private void SetDateRangeValuePlaceHolderText(string ddlSelectedItemText)
        {
            txtTripPeriodValue.MaxLength = 3;
            //Last trips(Range 1 - 999), Last days(Range 1 - 1825), Last months(Range 1 - 60), MTD, YTD, LTD(60 months)
            if (ddlSelectedItemText.Equals(AppConstants.LastDaysPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                txtTripPeriodValue.MaxLength = 4;
                txtTripPeriodValue.Attributes.Add("placeholder", "Range 1-1825");
            }
            else if (ddlSelectedItemText.Equals(AppConstants.LastMonthPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                txtTripPeriodValue.Attributes.Add("placeholder", "Range 1-60");
            }
            else if (ddlSelectedItemText.Equals(AppConstants.LastTripPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                txtTripPeriodValue.Attributes.Add("placeholder", "Range 1-999"); 
            }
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
                        case AppConstants.Custom :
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

        private TripDataSearchOption GetLtdSearchOption()
        {
            int.TryParse(txtTripPeriodValue.Text, out int value);
            (DateTime fromDate, DateTime toDate) = GetDateRange(ddldbTripsDateRange.SelectedItem.Text, value);

            var searchOption = new TripDataSearchOption()
            {
                FromDate = fromDate,
                ToDate = toDate.AddDays(1),
                PlayerID = PlayerID,
                ProfitabilityBucketViewIds = GetProfitabilityBucketViewIds(),
                PromoBucketViewID = (short)UniversalPromoBucketViewId,
                Properties = GetSelectedProperties(),
                RatingTypes = GetSelectedRatingTypes(),
                LastTripCount = ddldbTripsDateRange.SelectedItem.Text.Equals(AppConstants.LastTripPeriodAttribute, StringComparison.InvariantCulture) ? Convert.ToInt16(txtTripPeriodValue.Text) : (short)0
            };

            if (ddldbTripsDateRange.SelectedItem.Text.Equals(AppConstants.CURRENT_TRIP, StringComparison.InvariantCulture))
            {
                searchOption.TripStatusID = (int)TripStatus.Open;
            }
            else
            {
                searchOption.TripStatusID = null;
            }

            return searchOption;
        }

        private (DateTime, DateTime) GetDateRange(string periodAttribute, int value)
        {
            DateTime currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[CommonShared.GlobalConstants.DEFAULTPROP]));
            DateTime tripEndDate = currentPropertyDateTime;
            DateTime startDate = DateTime.Now;
            switch (periodAttribute)
            {
                case AppConstants.LastTripPeriodAttribute:
                case AppConstants.CURRENT_TRIP:
                    startDate = currentPropertyDateTime.AddMonths(-AppConstants.MaxMonthAllowed);
                    break;
                case AppConstants.LTD:
                    startDate = (DateTime)SqlDateTime.MinValue;

                    break;
                case AppConstants.LastMonthPeriodAttribute:
                    startDate = currentPropertyDateTime.AddMonths(-value);
                    break;
                case AppConstants.LastDaysPeriodAttribute:
                    startDate = currentPropertyDateTime.AddDays(-value);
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

        private List<short> GetProfitabilityBucketViewIds()
        {
            var bucketViewIds = new List<short>();
            try
            {
                (int loginPropertyId, string timeZone) = GetTimeZoneAndLoginPropertyID();
                var propertyDateTime = WebAppPageHelper.GetPropertyDateTime(loginPropertyId);
                var bucketViews = _expenseRevenueDAL.GetAllValidBucketViewsForProfitability(SessionUserId, GetAdGroupList(), propertyDateTime);
                bucketViewIds = bucketViews.IsNullOrEmpty() ? new List<short>() : bucketViews.Select(x => (short)x.Id).ToList();
                return bucketViewIds;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return bucketViewIds;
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

        private (int, string) GetTimeZoneAndLoginPropertyID()
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);

            string timeZone = CommonDataHelper.TimeZoneHelper.GetTimeZoneByPropertyId(propID);

            timeZone = GetShortTimeZoneFormat(timeZone);

            return (Convert.ToInt32(propID), timeZone);
        }

        private string GetShortTimeZoneFormat(string timeZoneStandardName)
        {
            string[] TimeZoneElements = timeZoneStandardName.Split(' ');
            string shortTimeZone = String.Empty;
            foreach (string element in TimeZoneElements)
            {
                //copies the first element of each word
                shortTimeZone += element[0];
            }
            return shortTimeZone; 
        }

        private decimal GetFormattedAmount(decimal amount, int tierPointDataPrecision)
        {
            string formattedAmount = FormatUtility.GetFormattedAmount(String.Empty, amount, tierPointDataPrecision);
            return Convert.ToDecimal(formattedAmount);
        }

        private bool IsValidSearch()
        {
            bool isValid = true;
            lblMessage.Attributes.Add("class", "");
            lblMessage.ForeColor = new System.Drawing.Color();
            lblMessage.Text = String.Empty;

            var properties = GetSelectedProperties();
            var ratingTypes = GetSelectedRatingTypes();

            if (ratingTypes.IsNullOrEmpty())
            {
                isValid = false;
                lblMessage.Text = Localize("MSG_RAING_TYPE");
            }
            else if (properties.IsNullOrEmpty())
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
            if(ddldbTripsDateRange.SelectedItem.Text== AppConstants.Custom)

            {
                if (string.IsNullOrEmpty(txtFromDate.Text) || string.IsNullOrEmpty(txtToDate.Text))
                {
                    isValid = false;
                    lblMessage.Text = Localize("EmptyDateErr");
                }
                else if (!txtFromDate.Text.IsNullOrEmpty() && !txtToDate.Text.IsNullOrEmpty() && DateTime.Parse(txtFromDate.Text) > DateTime.Parse(txtToDate.Text))
                {
                    isValid = false;
                    lblMessage.Text = Localize("InvalidDateErr");
                }
            }
            if (!isValid)
            {
                lblMessage.Attributes.Add("class", "error");
                divNoTripData.Visible = false;
                divNoTripDataHistory.Visible = false;
            }
            else
            {

                divNoTripData.Visible = true;
                divNoTripDataHistory.Visible = true;
            }
            return isValid;
        }


        #endregion

        #region // Paging With Ratings

        private void GetNextRecordsFromPage(int pageNumber = 0)
        {
            if (pageNumber != 0) { pageNumber--; }
            int pageNo = pageNumber;
            int numberOfObjectsPerPage = PAGE_SIZE;

            _filteredTripHistory = new List<SingleTripHistory>();
            foreach (var item in _singleTripDetails.Skip(numberOfObjectsPerPage * pageNo).Take(numberOfObjectsPerPage))
            {
                _filteredTripHistory.Add(item);
            }
        }

        protected void btnFirstTrp_Click(object sender, EventArgs e)
        {
            GetNextRecordsFromPage();
            ddlPaging.SelectedIndex = 0;
            lblFrstTrp.Attributes.Remove("class");
            lblFrstTrp.Attributes.Add("class", "btn paging-active paging-btn");
            lblLstTrp.Attributes.Add("class", "btn paging-bg paging-btn");
            lblNxtTrp.Attributes.Add("class", "btn paging-bg");
        }

        protected void btnLstTrp_Click(object sender, EventArgs e)
        {
            int lastPageNo = ddlPaging.Items.Count - 1;
            GetNextRecordsFromPage(lastPageNo);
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
                GetNextRecordsFromPage(Convert.ToInt32(ddlPaging.SelectedItem.Text));
                lblNxtTrp.Attributes.Remove("class");
                lblNxtTrp.Attributes.Add("class", "btn paging-active");
                lblFrstTrp.Attributes.Add("class", "btn paging-bg paging-btn");
                lblLstTrp.Attributes.Add("class", "btn paging-bg paging-btn");
            }
            if (ddlPaging.SelectedIndex == 0)
                btnFirstTrp_Click(null, null);
        }

        private void GetPagingNumberFromList(int recordCount)
        {
            if (recordCount > 0)
            {
                int page = recordCount / PAGE_SIZE;
                int remainPage = recordCount % PAGE_SIZE;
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
                ddlPaging.Items.Insert(0, Localize("GO_TO_PAGE"));
            }
        }

        #endregion
    }
}