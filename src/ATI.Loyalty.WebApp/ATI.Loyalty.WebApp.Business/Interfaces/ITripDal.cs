using ATI.Loyalty.WebApp.Business;
using BUSINESS.ExtendedBucketModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface ITripDal
    {
        /// <summary>
        /// Gets the trips details.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="user">The user.</param>
        /// <returns></returns>
        DataSet GetTripsDetails(int playerID, string user);

        /// <summary>
        /// Usps the uc pl trip history trips.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        DataSet USP_UC_PL_TripHistory_Trips(long playerID, DateTime? fromDate, DateTime? toDate);

        DataSet GetAllTripHistoryWithBuckets(long playerID, DateTime? tripStartDate, DateTime? tripEndDate, List<BucketIds> buckets, List<short> profitabilityBucketViewIds);

        /// <summary>
        /// Usps the uc pl trip history trip rating.
        /// </summary>
        /// <param name="ratingid">The ratingid.</param>
        /// <returns></returns>
        DataSet USP_UC_PL_TripHistory_TripRating(long ratingid);

        /// <summary>
        /// Usps the uc pl trip history trip rating list.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="tripnumber">The tripnumber.</param>
        /// <param name="propertyid">The propertyid.</param>
        /// <returns></returns>
        DataSet USP_UC_PL_TripHistory_TripRatingList(bool IsRatingCards, long playerID, long? tripnumber, long? ratingId, DateTime? gamingDate, bool useGameDate, List<Properties> propertyIds, List<RatingIds> dataPoints);

        /// <summary>
        /// Usps the uc x property get by key.
        /// </summary>
        /// <param name="propertyid">The propertyid.</param>
        /// <returns></returns>
        DataSet usp_UC_X_Property_GetByKey(long propertyid);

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
        DataSet GetTripHistoryDetails(long propertyId, long playerID, DateTime fromDate, DateTime toDate, int tierPointBucketViewID, int presetValue, DataTable dtBucketViews);

        /// <summary>
        /// Gets the trip user data display.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <returns></returns>
        DataSet GetTripUserDataDisplay(TripHistoryGetRequest tripHistoryGetRequest);

        /// <summary>
        /// Usps the uc pl trip history insert user setting.
        /// </summary>
        /// <param name="loginName">Name of the login.</param>
        /// <param name="settingType">Type of the setting.</param>
        /// <param name="setting">The setting.</param>
        /// <returns></returns>
        DataSet USP_UC_PL_TripHistory_InsertUserSetting(string loginName, List<string> settingType, List<string> setting);

        /// <summary>
        /// Usps the uc pl trip history get user setting.
        /// </summary>
        /// <param name="loginName">Name of the login.</param>
        /// <returns></returns>
        DataSet USP_UC_PL_TripHistory_GetUserSetting(string loginName);
    }
}

