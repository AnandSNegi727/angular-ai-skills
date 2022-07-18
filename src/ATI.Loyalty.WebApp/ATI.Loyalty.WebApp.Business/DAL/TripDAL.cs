using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using System.Data.SqlClient;
using ConnectionString = BUSINESS.Config.ConnectionString;
using ATI.Loyalty.Common.Shared.Helpers;
using BUSINESS.ExtendedBucketModels;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using ATI.Loyalty.Common.Data.TVPs;
using ATI.Loyalty.Common.Shared.Utilities;
using System.Reflection;

namespace ATI.Loyalty.WebApp.Business
{
    public class TripDAL : ITripDal
    {
        #region GETTRIPHISTORYDETAILS

        /// <summary>
        /// Gets the trips details.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="user">The user.</param>
        /// <returns></returns>
        public DataSet GetTripsDetails(int playerID, string user)
        {
            DataSet dsComp = new DataSet();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TripHistory_Get");

            if (playerID != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int32, playerID);
            }

            try
            {
                dsComp = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTripHistory", "TripDAL", ex.Message);
            }
            return dsComp;

        }

        /// <summary>
        /// Usps the uc pl trip history trips.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet USP_UC_PL_TripHistory_Trips(long playerID, DateTime? fromDate, DateTime? toDate)
        {
            DataSet ds = new DataSet();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TripHistory_Trips");

            if (playerID != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                if (fromDate.HasValue) db.AddInParameter(dbCommand, "@TripStartDate", DbType.DateTime, fromDate);
                if (toDate.HasValue) db.AddInParameter(dbCommand, "@TripEndDate", DbType.DateTime, toDate);
            }

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_TripHistory_Trips", "TripDAL", ex.Message);
            }
            return ds;

        }
        public DataSet GetAllTripHistoryWithBuckets(long playerID, DateTime? tripStartDate, DateTime? tripEndDate, List<BucketIds> buckets, List<short> profitabilityBucketViewIds)
        {
            DataSet dsTrip = new DataSet();
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString.LoyaltyConnectionString))
                {
                    using (SqlCommand command = new SqlCommand { CommandText = "USP_UC_PL_TripHistory_Trips", CommandType = CommandType.StoredProcedure, Connection = connection })
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@playerID", Value = playerID, SqlDbType = SqlDbType.BigInt });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@TripStartDate", Value = tripStartDate, SqlDbType = SqlDbType.DateTime });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@TripEndDate", Value = tripEndDate, SqlDbType = SqlDbType.DateTime });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@BucketViewIDs", Value = buckets.ToDataTable(), SqlDbType = SqlDbType.Structured, TypeName = "dbo.tBucketViewID" });
                        if (!profitabilityBucketViewIds.IsNullOrEmpty())
                        {
                            var itemsToPass = profitabilityBucketViewIds.Select(b => new BucketViewIdDetail() { BucketViewId = b });
                            TVP_BucketViewId dataPointStatusTvp = new TVP_BucketViewId(ATI.Loyalty.Common.Shared.GlobalConstants.BucketViewId_TVP);
                            dataPointStatusTvp.AddRange(itemsToPass);
                            command.Parameters.Add(dataPointStatusTvp.GetInputParameter<BucketViewIdDetail>("@LoggedInUserActiveBucketViews", itemsToPass));
                        }
                        if (command.Connection.State != ConnectionState.Open)
                        {
                            command.Connection.Open();
                        }

                        SqlDataAdapter da = new SqlDataAdapter
                        {
                            SelectCommand = command
                        };

                        da.Fill(dsTrip);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllTripHistoryWithBuckets", "TripDAL", ex.Message);
            }
            return dsTrip;
        }
        /// <summary>
        /// Usps the uc pl trip history trip rating.
        /// </summary>
        /// <param name="ratingid">The ratingid.</param>
        /// <returns></returns>
        public DataSet USP_UC_PL_TripHistory_TripRating(long ratingid)
        {
            DataSet ds = new DataSet();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TripHistory_TripRating");

            if (ratingid != 0)
            {
                db.AddInParameter(dbCommand, "@ratingid", DbType.Int64, ratingid);
            }

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_TripHistory_TripRating", "TripDAL", ex.Message);
            }
            return ds;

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
            DataSet dsTrip = new DataSet();
            string commandText = IsRatingCards ? "dbo.usp_UC_PL_TripHistory_TripRating" : "dbo.usp_TripDetailPlayerRatings_Sel";

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString.LoyaltyConnectionString))
                {
                    using (SqlCommand command = new SqlCommand { CommandText = commandText, CommandType = CommandType.StoredProcedure, Connection = connection })
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@PlayerID", Value = playerID, SqlDbType = SqlDbType.BigInt });

                        if (tripnumber == 0)
                            command.Parameters.Add(new SqlParameter { ParameterName = "@TripNumber", Value = null });
                        else
                            command.Parameters.Add(new SqlParameter { ParameterName = "@TripNumber", Value = tripnumber, SqlDbType = SqlDbType.BigInt });

                        command.Parameters.Add(new SqlParameter { ParameterName = "@Properties", Value = propertyIds.ToDataTable(), SqlDbType = SqlDbType.Structured, TypeName = "dbo.tProperties" });

                       

                        if (IsRatingCards)
                        {
                            if (ratingId == 0)
                                command.Parameters.Add(new SqlParameter { ParameterName = "@RatingID", Value = null });
                            else
                                command.Parameters.Add(new SqlParameter { ParameterName = "@RatingID", Value = ratingId, SqlDbType = SqlDbType.BigInt });

                            if (string.IsNullOrEmpty(gamingDate.ToString()))
                                command.Parameters.Add(new SqlParameter { ParameterName = "@GameDate", Value = null });
                            else
                                command.Parameters.Add(new SqlParameter { ParameterName = "@GameDate", Value = gamingDate, SqlDbType = SqlDbType.DateTime });

                            //command.Parameters.Add(new SqlParameter { ParameterName = "@UseGamingDate ", Value = useGameDate, SqlDbType = SqlDbType.Bit });

                            command.Parameters.Add(new SqlParameter { ParameterName = "@RatingTypeID", Value = dataPoints.ToDataTable(), SqlDbType = SqlDbType.Structured, TypeName = "dbo.tRatingTypeID" });
                        }

                        if (command.Connection.State != ConnectionState.Open)
                        {
                            command.Connection.Open();
                        }

                        SqlDataAdapter da = new SqlDataAdapter
                        {
                            SelectCommand = command
                        };

                        da.Fill(dsTrip);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return dsTrip;
        }
        /// <summary>
        /// Usps the uc x property get by key.
        /// </summary>
        /// <param name="propertyid">The propertyid.</param>
        /// <returns></returns>
        public DataSet usp_UC_X_Property_GetByKey(long propertyid)
        {
            DataSet ds = new DataSet();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_GetByKey");

            if (propertyid != 0)
            {
                db.AddInParameter(dbCommand, "@propertyid", DbType.Int64, propertyid);
            }

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("usp_UC_X_Property_GetByKey", "TripDAL", ex.Message);
            }
            return ds;

        }

        #endregion

        #region GETTRIPHISTORY DASHBOARD DETAILS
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
            DataSet dsComp = new DataSet();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_TripHistory_Dashboard");

            if (playerID != 0 && fromDate != null && toDate != null)
            {
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerID);
                db.AddInParameter(dbCommand, "@TierPointBucketViewID", DbType.Int32, tierPointBucketViewID);

                if (presetValue == 0)
                    db.AddInParameter(dbCommand, "@PresetValue", DbType.Int32, null);
                else
                    db.AddInParameter(dbCommand, "@PresetValue", DbType.Int32, presetValue);

                db.AddInParameter(dbCommand, "@BucketViews", SqlDbType.Structured, dtBucketViews);

                if (fromDate.Date != DateTime.MinValue.Date)
                    db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, fromDate);
                else
                    db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, null);
                if (toDate.Date != DateTime.MinValue.Date)
                    db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, toDate);
                else
                    db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, null);

            }

            try
            {
                dsComp = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTripHistory", "TripDAL", ex.Message);
            }
            return dsComp;
        }
        #endregion

        #region GetTripUserDataDisplay2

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
            DataSet dsTrip = new DataSet();
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString.LoyaltyConnectionString))
                {
                    using (SqlCommand command = new SqlCommand { CommandText = "EB.usp_TripHistoryBuildGrid_sel", CommandType = CommandType.StoredProcedure, Connection = connection })
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@PlayerID", Value = tripHistoryGetRequest.PlayerID, SqlDbType = SqlDbType.BigInt });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@FromDate", Value = tripHistoryGetRequest.FromDate, SqlDbType = SqlDbType.DateTime });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@ToDate", Value = tripHistoryGetRequest.ToDate, SqlDbType = SqlDbType.DateTime });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@Properties", Value = tripHistoryGetRequest.PropertyIds.ToDataTable(), SqlDbType = SqlDbType.Structured, TypeName = "dbo.tProperties" });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@BucketViews", Value = tripHistoryGetRequest.BucketIds.ToDataTable(), SqlDbType = SqlDbType.Structured, TypeName = "dbo.tBucketViewID" });

                        if (command.Connection.State != ConnectionState.Open)
                        {
                            command.Connection.Open();
                        }

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;

                        da.Fill(dsTrip);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTripUserDataDisplay", "TripDAL", ex.Message);
            }
            return dsTrip;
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

            DataSet dsComp = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TripHistory_InsertUserSetting");

            string settingTypeString, settingString;
            settingString = settingTypeString = "";

            if (settingType.Count == setting.Count)
            {
                for (int i = 0; i < settingType.Count; i++)
                {
                    if (settingType[i].IndexOf(',') == -1 && setting[i].IndexOf(',') == -1)
                    {
                        settingTypeString += string.Format("{0},", settingType[i]);
                        settingString += string.Format("{0},", setting[i]);
                    }
                }
            }

            if (loginName.Length > 255)
                loginName = loginName.Substring(0, 255);

            db.AddInParameter(dbCommand, "@loginName", DbType.String, loginName);
            db.AddInParameter(dbCommand, "@settingType", DbType.String, settingTypeString);
            db.AddInParameter(dbCommand, "@setting", DbType.String, settingString);

            try
            {
                dsComp = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_TripHistory_InsertUserSetting", "TripDAL", ex.Message);
            }
            return dsComp;
        }

        /// <summary>
        /// Usps the uc pl trip history get user setting.
        /// </summary>
        /// <param name="loginName">Name of the login.</param>
        /// <returns></returns>
        public DataSet USP_UC_PL_TripHistory_GetUserSetting(string loginName)
        {
            DataSet dsComp = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TripHistory_GetUserSetting");

            if (loginName.Length > 255)
                loginName = loginName.Substring(0, 255);

            db.AddInParameter(dbCommand, "@loginName", DbType.String, loginName);

            try
            {
                dsComp = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_TripHistory_GetUserSetting", "TripDAL", ex.Message);
            }
            return dsComp;
        }

        /// <summary>
        /// Usps the uc pl trip history get active trip.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public static DataSet USP_UC_PL_TripHistory_getActiveTrip(long playerID)
        {
            DataSet dsComp = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TripHistory_getActiveTrip");

            db.AddInParameter(dbCommand, "@playerID", DbType.Int64, playerID);

            try
            {
                dsComp = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_TripHistory_getActiveTrip", "TripDAL", ex.Message);
            }
            return dsComp;
        }
        #endregion
    }
}