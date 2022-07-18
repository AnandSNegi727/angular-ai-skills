using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.Interface;
using BUSINESS.ExtendedBucketModels;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using TripConfig = Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;

namespace ATI.Loyalty.WebApp.Business
{
    public class TripManager
    {
        #region Member Variable
        private readonly ITripDal _tripDal = null;
        private readonly IExpenseRevenueDAL _expenseRevenueDAL = null;


        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="TripManager"/> class.
        /// </summary>
        public TripManager()
        {
            _tripDal = new TripDAL();
            _expenseRevenueDAL = new ExpenseRevenueDAL(GlobalConstants.PennDB);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TripManager"/> class.
        /// </summary>
        /// <param name="dbops">The dbops.</param>
        public TripManager(ITripDal dbops)
        {
            _tripDal = dbops;
        }
        #endregion

        #region  GETTRIPHISTORYDETAILS 

        /// <summary>
        /// Gets the trips details.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="user">The user.</param>
        /// <returns></returns>
        public DataSet GetTripsDetails(int playerID, string user)
        {
            return _tripDal.GetTripsDetails(playerID, user);
        }

        /// <summary>
        /// Usps the uc pl trip history trips.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet USP_UC_PL_TripHistory_Trips(long playerID, DateTime? fromDate, DateTime? toDate)
        {
            return _tripDal.USP_UC_PL_TripHistory_Trips(playerID, fromDate, toDate);
        }
        public DataSet GetAllTripHistoryWithBuckets(long playerID, DateTime? tripStartDate, DateTime? tripEndDate, List<BucketIds> buckets, int userId, DateTime currentPropertyDateTime, List<long> adGroupIds)
        {

            var bucketViews = _expenseRevenueDAL.GetAllValidBucketViewsForProfitability(userId, adGroupIds, currentPropertyDateTime);
            List<short> bucketViewIds = bucketViews.IsNullOrEmpty() ? new List<short>() : bucketViews.Select(x => (short)x.Id).ToList();
            return _tripDal.GetAllTripHistoryWithBuckets(playerID, tripStartDate, tripEndDate, buckets, bucketViewIds);
        }
        /// <summary>
        /// Usps the uc pl trip history trip rating.
        /// </summary>
        /// <param name="ratingid">The ratingid.</param>
        /// <returns></returns>
        public DataSet USP_UC_PL_TripHistory_TripRating(long ratingid)
        {
            return _tripDal.USP_UC_PL_TripHistory_TripRating(ratingid);
        }
        /// <summary>
        /// Usps the uc pl trip history trip rating list.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="tripnumber">The tripnumber.</param>
        /// <param name="propertyid">The propertyid.</param>
        /// <returns></returns>
        public DataSet USP_UC_PL_TripHistory_TripRatingList(bool IsRatingCards, long playerID, long? tripnumber, long? ratingId, DateTime? gamingDate, bool useGameDate, List<Properties> propertyIds, List<RatingIds> dataPoints)
        {
            return _tripDal.USP_UC_PL_TripHistory_TripRatingList(IsRatingCards,playerID, tripnumber, ratingId, gamingDate,useGameDate, propertyIds, dataPoints);
        }
        /// <summary>
        /// Gets the trip history details.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="presetParameter">The preset parameter.</param>
        /// <param name="presetValue">The preset value.</param>
        /// <returns></returns>
        public DataSet GetTripHistoryDetails(long propertyId, long playerID, DateTime fromDate, DateTime toDate, int tierPointBucketViewID, int presetValue, DataTable dtBucketViews)
        {
            return _tripDal.GetTripHistoryDetails(propertyId, playerID, fromDate, toDate, tierPointBucketViewID, presetValue, dtBucketViews);
        }
        /// <summary>
        /// Usps the uc x property get by key.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        public DataSet usp_UC_X_Property_GetByKey(long propertyId)
        {
            return _tripDal.usp_UC_X_Property_GetByKey(propertyId);
        }
        /// <summary>
        /// Usps the uc pl trip history trip.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="tripnumber">The tripnumber.</param>
        /// <param name="propertyid">The propertyid.</param>
        /// <returns></returns>
        public DataView USP_UC_PL_TripHistory_Trip(long playerID, long tripnumber, long propertyid)
        {
            DataView dv = _tripDal.USP_UC_PL_TripHistory_Trips(playerID, null, null).Tables[0].DefaultView;
            dv.RowFilter = string.Format("trip={0} and propertyid={1}", tripnumber, propertyid);
            return dv;
        }
        #endregion

        #region GetTripUserDataDisplay

        /// <summary>
        /// Gets the trip user data display.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <returns></returns>
        public DataSet GetTripUserDataDisplay(TripHistoryGetRequest tripHistoryGetRequest)
        {
            return _tripDal.GetTripUserDataDisplay(tripHistoryGetRequest);
        }

        /// <summary>
        /// Usps the uc pl trip history insert user setting.
        /// </summary>
        /// <param name="loginName">Name of the login.</param>
        /// <param name="settingType">Type of the setting.</param>
        /// <param name="setting">The setting.</param>
        /// <returns></returns>
        public DataSet USP_UC_PL_TripHistory_InsertUserSetting(string loginName, List<string> settingType, List<string> setting)
        {
            return _tripDal.USP_UC_PL_TripHistory_InsertUserSetting(loginName, settingType, setting);
        }

        /// <summary>
        /// Usps the uc pl trip history get user setting.
        /// </summary>
        /// <param name="loginName">Name of the login.</param>
        /// <returns></returns>
        public DataSet USP_UC_PL_TripHistory_GetUserSetting(string loginName)
        {
            return _tripDal.USP_UC_PL_TripHistory_GetUserSetting(loginName);
        }

        /// <summary>
        /// Usps the uc pl trip history get active trip.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet USP_UC_PL_TripHistory_getActiveTrip(long playerID)
        {
            return TripDAL.USP_UC_PL_TripHistory_getActiveTrip(playerID);
        }
        #endregion
    }

    [Serializable]
    public class TripDetails
    {
        public long Trip { get; set; }
        public long PropertyID { get; set; }
        public string Property { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DaysPlayed { get; set; }
        public decimal TheoWin { get; set; }
        public decimal ActualWin { get; set; }
        public string TripStatus { get; set; }
        public string TripType { get; set; }
        public decimal Profitability { get; set; }
        public decimal OffersRedeemed { get; set; }
        public short ProfitabilityAmountPrecision { get; set; }
        public string ProfitabilitySelectedCurrencySymbol { get; set; }
        public string NonPromoOfferCurrency { get; set; }
    }

    [Serializable]
    public class BucketViewDetails
    {
        public long TripNumber { get; set; }
        public long ConsolidatedOrDefaultBvID { get; set; }
        public string BucketViewDisplayName { get; set; }
        public string BucketViewName { get; set; }
        public int DataPrecision { get; set; }
        public string BucketCategory { get; set; }
        public decimal TierPoints { get; set; }
        public string CurrencySymbol { get; set; }
        public decimal CompRedeemed { get; set; }
        public decimal BucketAwardsRedeemed { get; set; }
        public decimal PrizeRedeemed { get; set; }
        public decimal PromoAdjusted { get; set; }
        public decimal PromoBalanceUsed { get; set; }
        public decimal Earning { get; set; }
        public decimal Adjusted { get; set; }
        public decimal PointEarned { get; set; }
    }

    [Serializable]
    public class TripHistory
    {
        public TripHistory()
        {
            TripDetails = new List<TripDetails>();
            BucketViewDetails = new List<BucketViewDetails>();
        }
        public List<TripDetails> TripDetails { get; set; }
        public List<BucketViewDetails> BucketViewDetails { get; set; }
    }

    [Serializable]
    public class SingleTripHistory
    {
        public long TripNumber { get; set; }
        public long PropertyID { get; set; }
        public string Property { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int DaysPlayed { get; set; }
        public string TheoWin { get; set; }
        public string ActualWin { get; set; }
        public string TripStatus { get; set; }
        public string TripType { get; set; }
        public decimal BucketAwardsRedeemed { get; set; }
        public string PromoAdjusted { get; set; }
        public string PromoBalanceUsed { get; set; }
        public string TierPointEarn { get; set; }
        public string OffersRedeemed { get; set; }
        public bool IsPromoAdjustedNegtve { get; set; }
        public bool IsPromoBlncdUsdNegtve { get; set; }
        public bool IsTierPntErnNegtve { get; set; }
        public bool IsOfferRedmdNegtve { get; set; }
    }


    [Serializable]
    public class LifeToTripHistory
    {
        public int TotalTrips { get; set; }
        public int TotalProperties { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int DaysPlayed { get; set; }
        public string TheoWin { get; set; }
        public string ActualWin { get; set; }
        public string Profitability { get; set; }
        public string ProfitabilityToolTip { get; set; }
        public string PromoAdjusted { get; set; }
        public string PromoBalanceUsed { get; set; }
        public string TierPoints { get; set; }

        public List<BucketViewDetails> TripBucketViewDetails { get; set; }

        public LifeToTripHistory()
        {
            TripBucketViewDetails = new List<BucketViewDetails>();
        }
    }

    [Serializable]
    public class TripCard
    {
        public long TripNumber { get; set; }
        public string TripType { get; set; }
        public string TripStatus { get; set; }
        public string PropertyName { get; set; }
    }



    [Serializable]
    public class RatingDataPoints
    {
        public string Name { get; set; }

        public string Value { get; set; }
    }

    [Serializable]
    public class TripCardDetails
    {
        public List<TripCard> TripCardData { get; set; }
        public List<RatingDataPoints> TripRatingPoint { get; set; }

    }

    [Serializable]
    public class Properties
    {
        public long PropertyID { get; set; }
    }
}
