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
        /// Usps the uc pl trip history trip rating list.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="tripnumber">The tripnumber.</param>
        /// <param name="propertyid">The propertyid.</param>
        /// <returns></returns>
        public DataSet USP_UC_PL_TripHistory_TripRatingList(bool IsRatingCards, long playerID, long? tripnumber, long? ratingId, DateTime? gamingDate, bool useGameDate, List<Ati.Buckets.Models.BO.TripConfiguration.Property> propertyIds, List<RatingIds> dataPoints)
        {
            return _tripDal.USP_UC_PL_TripHistory_TripRatingList(IsRatingCards,playerID, tripnumber, ratingId, gamingDate,useGameDate, propertyIds, dataPoints);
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
}
