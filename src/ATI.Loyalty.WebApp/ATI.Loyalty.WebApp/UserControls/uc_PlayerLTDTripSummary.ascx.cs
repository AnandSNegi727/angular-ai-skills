using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Config.TripConfiguration.SearchOption;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonShared = ATI.Loyalty.Common.Shared;
using CommonDataHelper = ATI.Loyalty.Common.Data.Helper;
using ATI.Loyalty.Common.Business.System.Configuration;
using Ati.Buckets.Models.BO.TripConfiguration.TripDetailedView;
using ATI.Loyalty.Models.BO.Config.TripConfiguration.LTDTripHistory;
using ATI.Loyalty.WebApp.Entity.Trips;
using ATI.Loyalty.Models.Enums;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_PlayerLTDTripSummary : BaseUserControl
    {
        #region // Page constants and properties 

        private const string NON_PROMO_OFFER_CURRENCY = "NonPromoOfferCurrency";
        private readonly IExpenseRevenueDAL _expenseRevenueDAL = null;
        protected const short PAGE_SIZE = 4;

        public uc_PlayerLTDTripSummary()
        {
            _expenseRevenueDAL = new ExpenseRevenueDAL(CommonShared.GlobalConstants.PennDB);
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

        protected List<SingleTripHistory> _filteredTripHIstory
        {
            get => (ViewState["_filteredTripHIstory"] != null)
                    ? (List<SingleTripHistory>)ViewState["_filteredTripHIstory"]
                    : null;
            set => ViewState["_filteredTripHIstory"] = value;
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

            ShowHidePeriodValueControl();
        }

        protected void BtnTripHistorySearch_Click(object sender, EventArgs e)
        {
            LoadLTDGrid();
        }

        protected void DdldbTripsDateRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowHidePeriodValueControl();
            SetDateRangeValuePlaceHolderText(ddldbTripsDateRange.SelectedItem.Text);
            txtTripPeriodValue.Text = String.Empty;
            lblMessage.Text = String.Empty;
            updTripSummary.Update();
        }

        protected void LnkTrpNmbr_Click(object sender, EventArgs e)
        {
        }

        #endregion

        #region // Public Methods

        public void LoadLTDGrid()
        {
            try
            {
                if (!IsValidSearch()) return;

                short defaultPrecision = 2;
                var searchCriteria = GetLtdSearchOption();
                PlayerLTDTripHistory ltdTripHistory = ApiHelper.RestApiAccess.GetLTDTripHistory(searchCriteria);

                if (ltdTripHistory != null
                    && !ltdTripHistory.TripDetails.IsNullOrEmpty()
                    && !ltdTripHistory.BucketViewDetails.IsNullOrEmpty())
                {
                    _lifeToTripBucketsHistory = new List<BucketViewDetail>();
                    var tripList = ltdTripHistory.BucketViewDetails.GroupBy(p => p.TripNumber).ToList();

                    if (!tripList.IsNullOrEmpty())
                    {
                        foreach (var trip in tripList)
                        {
                            var lifeToTripBucketsHistory = new List<BucketViewDetail>();
                            if (trip != null)
                            {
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
                            }

                            _lifeToTripBucketsHistory.AddRange(lifeToTripBucketsHistory);
                        }
                    }

                    #region //Total trip history calculation

                    decimal profitability = 0;
                    short profitabilityAmountPrecision = 0;
                    string profitabilitySelectedCurrencySymbol = string.Empty;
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


                    _totalTripDetails = new LifeToDateTripHistory
                    {
                        // Total Trip history details
                        TotalTrips = ltdTripHistory.TripDetails.Count(),
                        TotalProperties = ltdTripHistory.TripDetails.GroupBy(x => x.PropertyID).Select(y => y.First()).Count(),
                        StartDate = ltdTripHistory.TripDetails.Min(x => x.StartDate).ToShortDateString(),
                        EndDate = ltdTripHistory.TripDetails.Max(x => x.EndDate).ToShortDateString(),
                        DaysPlayed = ltdTripHistory.TripDetails.Sum(x => x.DaysPlayed),
                        TheoWin = FormatUtility.GetFormattedAmount(ltdTripHistory.TripDetails.Sum(x => x.TheoWin), profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
                        ActualWin = FormatUtility.GetFormattedAmount(ltdTripHistory.TripDetails.Sum(x => x.ActualWin), profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
                        Profitability = FormatUtility.GetFormattedAmount(profitability, profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
                        ProfitabilityToolTip = FormatUtility.GetFormattedAmount(profitability, profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol),
                        PromoAdjusted = FormatUtility.GetFormattedAmount(bucketViewListMain.Sum(x => x.PromoAdjusted), Convert.ToInt16(bucketViewListMain.Where(p => p.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision), bucketViewListMain.Where(x => !string.IsNullOrEmpty(x.CurrencySymbol) && x.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol, IstrimExpected: true),
                        PromoBalanceUsed = FormatUtility.GetFormattedAmount(bucketViewListMain.Sum(x => x.PromoBalanceUsed), Convert.ToInt16(bucketViewListMain.Where(p => p.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision), bucketViewListMain.Where(x => !string.IsNullOrEmpty(x.CurrencySymbol) && x.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol, IstrimExpected: true),
                        TierPoints = FormatUtility.GetFormattedAmount(bucketViewListMain.Sum(x => x.TierPoints), Convert.ToInt16(bucketViewListMain.Where(t => t.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision), bucketViewListMain.Where(x => !string.IsNullOrEmpty(x.CurrencySymbol) && x.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol, IstrimExpected: true),
                        TripBucketViewDetails = bucketViewListMain
                    };

                    #endregion

                    #region // Single Trip history data

                    //For Single Trip history use _singleTripDetails viewstate
                    _singleTripDetails = new List<SingleTripHistory>();

                    ltdTripHistory.TripDetails?.ForEach(trip =>
                    {
                        SingleTripHistory objsingletrip = new SingleTripHistory
                        {
                            TripNumber = trip.Trip,
                            PropertyID = trip.PropertyID,
                            Property = trip.Property,
                            StartDate = trip.StartDate.ToShortDateString(),
                            EndDate = trip.EndDate.ToShortDateString().Equals(DateTime.MinValue.Date.ToShortDateString()) ? string.Empty : trip.EndDate.ToShortDateString(),
                            DaysPlayed = trip.DaysPlayed,
                            TheoWin = FormatUtility.GetFormattedAmount(trip.TheoWin, profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
                            ActualWin = FormatUtility.GetFormattedAmount(trip.ActualWin, profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
                            IsOfferRedmdNegtve = trip.OffersRedeemed < 0,
                            OffersRedeemed = FormatUtility.GetFormattedAmount(trip.OffersRedeemed, defaultPrecision, trip.NonPromoOfferCurrency, IstrimExpected: true),
                            TripStatus = trip.TripStatus,
                            TripType = trip.TripType,
                            IsPromoAdjustedNegtve = _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.PromoAdjusted < 0,
                            PromoAdjusted = FormatUtility.GetFormattedAmount(_lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.PromoAdjusted ?? Convert.ToDecimal(0.00),
                                                                             Convert.ToInt16(_lifeToTripBucketsHistory.Where(p => p.TripNumber == trip.Trip && p.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision),
                                                                             _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol,
                                                                             IstrimExpected: true),

                            IsPromoBlncdUsdNegtve = _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.PromoBalanceUsed < 0,
                            PromoBalanceUsed = FormatUtility.GetFormattedAmount(_lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.PromoBalanceUsed ?? Convert.ToDecimal(0.00),
                                                                             Convert.ToInt16(_lifeToTripBucketsHistory.Where(p => p.TripNumber == trip.Trip && p.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision),
                                                                             _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol,
                                                                             IstrimExpected: true),

                            IsTierPntErnNegtve = _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.TierPoints < 0,
                            TierPointEarn = FormatUtility.GetFormattedAmount(_lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.TierPoints ?? Convert.ToDecimal(0.00),
                                                                             Convert.ToInt16(_lifeToTripBucketsHistory.Where(t => t.TripNumber == trip.Trip && t.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision),
                                                                             _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol,
                                                                             IstrimExpected: true),

                            BucketAwardsRedeemed = _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip).FirstOrDefault()?.BucketAwardsRedeemed ?? Convert.ToDecimal(0.00),
                        };
                        _singleTripDetails.Add(objsingletrip);
                    });
                    _singleTripDetails = _singleTripDetails.OrderByDescending(x => x.TripNumber).ToList();

                    _filteredTripHIstory = _singleTripDetails;
                    #endregion
                }
                else
                {
                    _totalTripDetails = null;
                    _lifeToTripBucketsHistory = null;
                    _singleTripDetails = null;
                    _filteredTripHIstory = null;
                }

                dvPaging.Visible = !_singleTripDetails.IsNullOrEmpty() && _singleTripDetails.Count > PAGE_SIZE;
                if (dvPaging.Visible)
                {
                    GetPagingNumberFromList(_singleTripDetails.Count);
                }


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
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

        #endregion

        #region // Private Methods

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
            var li = new ListItem { Text = "Select", Value = "-1" };
            ddldbTripsDateRange.Items.Insert(0, li);
        }

        private void BindRatingTypes()
        {
            try
            {
                if (RatingTypes.IsNullOrEmpty())
                {
                    List<RatingType> ratingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();
                    ratingTypes.RemoveAll(x => x.RatingTypeName == AppConstants.ManSlotRatingType
                    || x.RatingTypeName == AppConstants.ManTableRatingType
                    || x.RatingTypeName == AppConstants.CardSpendRatingType
                    || x.RatingTypeName == AppConstants.VoidTableRatingType
                    || x.RatingTypeName == AppConstants.OtherRatingType);

                    RatingTypes = ratingTypes;
                }

                ddlTripRatingType.Items.Clear();
                if (!RatingTypes.IsNullOrEmpty())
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
                    ddlProperty.DataTextField = "Name";
                    ddlProperty.DataValueField = "ID";
                    ddlProperty.DataBind();

                    foreach (ListItem item in ddlProperty.Items)
                    {
                        if (item.Value != "-1")
                        {
                            List<Property> propertyGroupsProperties = propertyGroups.FirstOrDefault(p => p.ID.Equals(Convert.ToInt64(item.Value)))?.PropertyGroupsProperties;
                            if (!propertyGroupsProperties.IsNullOrEmpty())
                            {
                                var str = String.Join(", ", propertyGroupsProperties.Select(p => p.PropertyName));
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
                TripStatusID = ddldbTripsDateRange.SelectedItem.Text.Equals(AppConstants.CURRENT_TRIP, StringComparison.InvariantCulture) ? (int)TripStatus.Open : (int)TripStatus.Closed
            };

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
                case AppConstants.LTD:
                    startDate = currentPropertyDateTime.AddMonths(-AppConstants.MaxMonthAllowed);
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

            if (ddldbTripsDateRange.SelectedIndex == 0)
            {
                isValid = false;
                lblMessage.Text = Localize("MSG_DATE_RANGE");
            }
            else if (ratingTypes.IsNullOrEmpty())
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
                    lblMessage.Text = Localize("MSG_DAY_RANGE");
                }
                else if (ddldbTripsDateRange.SelectedItem.Text.Equals(AppConstants.LastMonthPeriodAttribute)
                     && dateRangeVal > AppConstants.DetailViewOverrideMaxLastMonthAllowed)
                {
                    isValid = false;
                    lblMessage.Text = Localize("MSG_MONTH_RANGE");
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

            if (!isValid)
            {
                lblMessage.Attributes.Add("class", "error");
            }
            return isValid;
        }


        #endregion

        #region " Paging With Ratings "

        private void GetNextRecordsFromPage(int pageNumber = 0)
        {
            if (pageNumber != 0) { pageNumber--; }
            int pageNo = pageNumber;
            int numberOfObjectsPerPage = PAGE_SIZE;

            _filteredTripHIstory = new List<SingleTripHistory>();
            foreach (var item in _singleTripDetails.Skip(numberOfObjectsPerPage * pageNo).Take(numberOfObjectsPerPage))
            {
                _filteredTripHIstory.Add(item);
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
                ddlPaging.Items.Insert(0, "Go To Page");
            }
        }

        #endregion
    }
}