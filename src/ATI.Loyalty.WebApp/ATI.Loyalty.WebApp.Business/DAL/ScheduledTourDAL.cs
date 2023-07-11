using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using BUSINESS.Interfaces;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System.Data.OleDb;
using System.Transactions;
using System.Windows;

namespace BUSINESS.DAL
{
    /// <summary>
    /// 
    /// </summary>
    public class ScheduledTourDAL : IScheduledTourDAL
    {
        /// <summary>
        /// Gets the remove manifest reason.
        /// </summary>
        /// <returns></returns>
        public DataSet GetRemoveManifestReason()
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("BUS.usp_UC_X_RemoveManifestReason_Get");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferReason", "DashBoardOfferDAL", ex.Message);
            }

            return ds;

        }

        public DataTable GetScheduledTourSummaryForGroups(TourSearchCriteria criteria)
        {
            DataSet dsScheduledTourSummary = null;
            DataTable dt = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("BUS.usp_UC_X_GetAllScheduledTourForGroup");
            if (criteria.StartDate != null && criteria.StartDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, criteria.StartDate);
            }
            if (criteria.EndDate != null && criteria.EndDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, criteria.EndDate);
            }
            try
            {
                dsScheduledTourSummary = db.ExecuteDataSet(dbCommand);
                if (dsScheduledTourSummary != null && dsScheduledTourSummary.Tables != null && dsScheduledTourSummary.Tables.Count > 0)
                {
                    dt = dsScheduledTourSummary.Tables[0];
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetScheduledTourSummaryForGroups", "ScheduledTourDAL", ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Ges the scheduled tour summary.
        /// </summary>
        /// <param name="criteria">The criteria.</param>
        /// <returns></returns>
        public DataTable GeScheduledTourSummary(TourSearchCriteria criteria)
        {
            DataSet dsScheduledTourSummary = null;
            DataTable dt = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetAllScheduledTour]");
            if (criteria.StartDate != null && criteria.StartDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, criteria.StartDate);
            }
            if (criteria.EndDate != null && criteria.EndDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, criteria.EndDate);
            }
            if (criteria.ArrivalTime != null)
            {
                db.AddInParameter(dbCommand, "@ArrivalTime", DbType.String, criteria.ArrivalTime.ToString());
            }
            if (criteria.DepartTime != null)
            {
                db.AddInParameter(dbCommand, "@DepartTime", DbType.String, criteria.DepartTime.ToString());
            }
            if (!string.IsNullOrWhiteSpace(criteria.Operator))
            {
                db.AddInParameter(dbCommand, "@Operator", DbType.String, criteria.Operator);
            }
            if (!string.IsNullOrWhiteSpace(criteria.Carrier))
            {
                db.AddInParameter(dbCommand, "@Carrier", DbType.String, criteria.Carrier);
            }
            if (!string.IsNullOrWhiteSpace(criteria.Agreement))
            {
                db.AddInParameter(dbCommand, "@Agreement", DbType.String, criteria.Agreement);
            }
            if (criteria.Confirm != null)
            {
                db.AddInParameter(dbCommand, "@Confirmation", DbType.Int64, criteria.Confirm);
            }
            try
            {
                dsScheduledTourSummary = db.ExecuteDataSet(dbCommand);
                if (dsScheduledTourSummary != null && dsScheduledTourSummary.Tables != null && dsScheduledTourSummary.Tables.Count > 0)
                {
                    dt = dsScheduledTourSummary.Tables[0];
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetScheduledTourSummary", "ScheduledTourDAL", ex.Message);
            }
            return dt;
        }


        /// <summary>
        /// Gets the tour details by tour identifier.
        /// </summary>
        /// <param name="tourID">The tour identifier.</param>
        /// <returns></returns>
        public Tour GetTourDetailsByTourID(long tourID)
        {
            Tour tour = null;
            DataTable dtTourDetails = null;
            DataTable dtTourOfferDetails = null;
            DataTable dtTourPlayerDetails = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[BUS].[usp_UCXTourDetails_sel]");
            db.AddInParameter(dbCommand, "@TourID", DbType.Int64, tourID);
            try
            {
                DataSet dsTourDetails = db.ExecuteDataSet(dbCommand);
                if (dsTourDetails != null && dsTourDetails.Tables != null && dsTourDetails.Tables.Count > 0)
                {
                    dtTourDetails = dsTourDetails.Tables[0];
                    if (dtTourDetails.Rows.Count > 0)
                    {
                        tour = new Tour();
                        tour.ID = tourID;
                        tour.AgreementName = dtTourDetails.Rows[0]["AgreementName"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["AgreementName"].ToString();
                        tour.PropertyName = dtTourDetails.Rows[0]["PropertyName"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["PropertyName"].ToString();
                        tour.OperatorName = dtTourDetails.Rows[0]["OperatorName"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["OperatorName"].ToString();
                        tour.CarrierName = dtTourDetails.Rows[0]["CarrierName"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["CarrierName"].ToString();
                        tour.OperatorContact = dtTourDetails.Rows[0]["OperatorContact"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["OperatorContact"].ToString();
                        tour.CarrierContact = dtTourDetails.Rows[0]["CarrierContact"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["CarrierContact"].ToString();
                        tour.CityOfOrigin = dtTourDetails.Rows[0]["CityOfOrigin"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["CityOfOrigin"].ToString();
                        tour.OperatorType = dtTourDetails.Rows[0]["OperatorType"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["OperatorType"].ToString();
                        tour.ScheduleType = dtTourDetails.Rows[0]["ScheduleType"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["ScheduleType"].ToString();
                        tour.PassengersEnrolled = dtTourDetails.Rows[0]["PassengersEnrolled"] == DBNull.Value ? 0 : int.Parse(dtTourDetails.Rows[0]["PassengersEnrolled"].ToString());
                        tour.MaxPassengers = dtTourDetails.Rows[0]["MaxPassengers"] == DBNull.Value ? 0 : int.Parse(dtTourDetails.Rows[0]["MaxPassengers"].ToString());
                        tour.ScheduleName = dtTourDetails.Rows[0]["ScheduleName"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["ScheduleName"].ToString();
                        tour.StartDate = dtTourDetails.Rows[0]["StartDate"] == DBNull.Value ? DateTime.MinValue : DateTime.Parse(dtTourDetails.Rows[0]["StartDate"].ToString());
                        tour.TourArrival = dtTourDetails.Rows[0]["TourArrival"] == DBNull.Value ? TimeSpan.Zero : TimeSpan.Parse(dtTourDetails.Rows[0]["TourArrival"].ToString());
                        tour.EndDate = dtTourDetails.Rows[0]["EndDate"] == DBNull.Value ? DateTime.MinValue : DateTime.Parse(dtTourDetails.Rows[0]["EndDate"].ToString());
                        tour.TourDepart = dtTourDetails.Rows[0]["TourDepart"] == DBNull.Value ? TimeSpan.Zero : TimeSpan.Parse(dtTourDetails.Rows[0]["TourDepart"].ToString());
                        tour.NumberOfNights = dtTourDetails.Rows[0]["NumberOfNights"] == DBNull.Value ? 0 : int.Parse(dtTourDetails.Rows[0]["NumberOfNights"].ToString());
                        tour.LetterName = dtTourDetails.Rows[0]["LetterTemplate"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["LetterTemplate"].ToString();
                        tour.Status = dtTourDetails.Rows[0]["Status"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["Status"].ToString();
                        tour.Notes = dtTourDetails.Rows[0]["Notes"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["Notes"].ToString();
                        tour.CommissionStrategy = dtTourDetails.Rows[0]["CommissionStrategy"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["CommissionStrategy"].ToString();
                        tour.TieredStrategyID = dtTourDetails.Rows[0]["TieredStrategyID"] == DBNull.Value ? 0 : Convert.ToInt64(dtTourDetails.Rows[0]["TieredStrategyID"].ToString());
                        tour.AgreementID = dtTourDetails.Rows[0]["AgreementID"] == DBNull.Value ? 0 : Convert.ToInt64(dtTourDetails.Rows[0]["AgreementID"].ToString());
                        tour.AgreementScheduleID = dtTourDetails.Rows[0]["AgreementScheduleID"] == DBNull.Value ? 0 : Convert.ToInt64(dtTourDetails.Rows[0]["AgreementScheduleID"].ToString());
                        tour.PropertyID = dtTourDetails.Rows[0]["PropertyID"] == DBNull.Value ? 0 : Convert.ToInt64(dtTourDetails.Rows[0]["PropertyID"].ToString());
                        tour.Amount = dtTourDetails.Rows[0]["Amount"] == DBNull.Value ? 0 : Convert.ToDecimal(dtTourDetails.Rows[0]["Amount"].ToString());
                        tour.Meals = dtTourDetails.Rows[0]["Meals"] == DBNull.Value ? 0 : Convert.ToDecimal(dtTourDetails.Rows[0]["Meals"].ToString());
                        tour.OtherDebt = dtTourDetails.Rows[0]["OtherDebt"] == DBNull.Value ? 0 : Convert.ToDecimal(dtTourDetails.Rows[0]["OtherDebt"].ToString());
                        tour.AdCoOp = dtTourDetails.Rows[0]["AdCoOp"] == DBNull.Value ? 0 : Convert.ToDecimal(dtTourDetails.Rows[0]["AdCoOp"].ToString());
                        tour.OperatorAddress = dtTourDetails.Rows[0]["OperatorAddress"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["OperatorAddress"].ToString();
                        tour.CarrierAddress = dtTourDetails.Rows[0]["CarrierAddress"] == DBNull.Value ? string.Empty : dtTourDetails.Rows[0]["CarrierAddress"].ToString();
                        tour.TourScheduleStatus = dtTourDetails.Rows[0]["TourScheduleStatus"] == DBNull.Value ? true : Convert.ToBoolean(dtTourDetails.Rows[0]["TourScheduleStatus"]);
                        
                        tour.ConfirmationNumber = tourID;
                        if (dsTourDetails.Tables.Count > 1)
                        {
                            dtTourOfferDetails = dsTourDetails.Tables[1];
                            if (dtTourOfferDetails.Rows.Count > 0)
                            {
                                tour.Benefits = new List<Benefit>();
                                foreach (DataRow row in dtTourOfferDetails.Rows)
                                {
                                    tour.Benefits.Add(new Benefit
                                    {
                                        BenefitId = row["BenefitID"] == DBNull.Value ? 0 : (long)row["BenefitID"],
                                        BenefitType = Convert.ToChar(row["BenefitType"]),
                                        BenefitName = row["BenefitName"] == DBNull.Value ? string.Empty : row["BenefitName"].ToString(),
                                        BucketViewID = row["BucketViewID"] == DBNull.Value ? 0 : int.Parse(row["BucketViewID"].ToString())
                                });
                                }
                            }
                        }
                        if (dsTourDetails.Tables.Count > 2)
                        {
                            dtTourPlayerDetails = dsTourDetails.Tables[2];
                            if (dtTourPlayerDetails.Rows.Count > 0)
                            {
                                tour.TourPlayerDetailsList = new List<TourPlayerDetails>();
                                foreach (DataRow row in dtTourPlayerDetails.Rows)
                                {
                                    TourPlayerDetails playerDetails = new TourPlayerDetails();
                                    playerDetails.UniversalPlayerID = row["UniversalPlayerID"] == DBNull.Value ? string.Empty : row["UniversalPlayerID"].ToString();
                                    playerDetails.FirstName = row["FirstName"] == DBNull.Value ? string.Empty : row["FirstName"].ToString();
                                    playerDetails.LastName = row["LastName"] == DBNull.Value ? string.Empty : row["LastName"].ToString();
                                    playerDetails.DOB = row["BirthDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["BirthDate"].ToString());
                                    playerDetails.Address = row["Address"] == DBNull.Value ? string.Empty : row["Address"].ToString();
                                    playerDetails.City = row["City"] == DBNull.Value ? string.Empty : row["City"].ToString();
                                    playerDetails.State = row["State"] == DBNull.Value ? string.Empty : row["State"].ToString();
                                    playerDetails.Tier = row["TierName"] == DBNull.Value ? string.Empty : row["TierName"].ToString();
                                    playerDetails.GroupName = row["GroupName"] == DBNull.Value ? string.Empty : row["GroupName"].ToString();
                                    playerDetails.CardNumber = row["CardNumber"] == DBNull.Value ? string.Empty : row["CardNumber"].ToString();
                                    playerDetails.ZipCode = row["ZipCode"] == DBNull.Value ? string.Empty : row["ZipCode"].ToString();
                                    playerDetails.Country = row["Country"] == DBNull.Value ? string.Empty : row["Country"].ToString();
                                    playerDetails.CreatedBy = row["CreatedBy"] == DBNull.Value ? string.Empty : row["CreatedBy"].ToString();
                                    playerDetails.CreatedDate = row["CreatedDate"] == DBNull.Value ? string.Empty : row["CreatedDate"].ToString();
                                    tour.TourPlayerDetailsList.Add(playerDetails);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTourDetailsByTourID", "ScheduledTourDAL", ex.Message);
            }
            return tour;
        }


        /// <summary>
        /// Updates the tour details.
        /// </summary>
        /// <param name="tour">The tour.</param>
        public void UpdateTourDetails(Tour tour)
        {

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateTourDetails]");
            db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, tour.StartDate);
            db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, tour.EndDate);
            db.AddInParameter(dbCommand, "@TourID", DbType.Int64, tour.TourID);
            db.AddInParameter(dbCommand, "@LetterTemplateID", DbType.Int64, tour.LetterTemplateID);
            db.AddInParameter(dbCommand, "@Notes", DbType.String, tour.Notes);
            db.AddInParameter(dbCommand, "@Status", DbType.StringFixedLength, Convert.ToChar(tour.Status));
            db.AddInParameter(dbCommand, "@NumberOfNights", DbType.Int32, Convert.ToChar(tour.NumberOfNights));
            db.AddInParameter(dbCommand, "@AdCoOp", DbType.Decimal, tour.AdCoOp);
            db.AddInParameter(dbCommand, "@Meals", DbType.Decimal, tour.Meals);
            db.AddInParameter(dbCommand, "@OtherDebt", DbType.Decimal, tour.OtherDebt);
            db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int32, tour.Benefits[0].BucketViewID);


            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateTourDetails", "ScheduleTourDal", ex.Message);
            }

        }


        /// <summary>
        /// Gets the player details by universal identifier.
        /// </summary>
        /// <param name="universalID">The universal identifier.</param>
        /// <returns></returns>
        public TourPlayerDetails GetPlayerDetailsByUniversalID(string universalID)
        {
            TourPlayerDetails tourPlayerDetails = null;
            DataSet dsTourPlayerDetails = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetPlayerDetailsByUniversalID]");
            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.StringFixedLength, universalID);
            try
            {
                dsTourPlayerDetails = db.ExecuteDataSet(dbCommand);
                if (dsTourPlayerDetails != null && dsTourPlayerDetails.Tables != null && dsTourPlayerDetails.Tables.Count > 0)
                {
                    DataTable dtPlayerDetails = dsTourPlayerDetails.Tables[0];
                    if (dtPlayerDetails != null && dtPlayerDetails.Rows != null && dtPlayerDetails.Rows.Count > 0)
                    {
                        DataRow row = dtPlayerDetails.Rows[0];
                        tourPlayerDetails = new TourPlayerDetails();
                        tourPlayerDetails.PlayerID = row["PlayerID"] == DBNull.Value ? 0 : Convert.ToInt64(row["PlayerID"].ToString());
                        tourPlayerDetails.UniversalPlayerID = row["UniversalPlayerID"] == DBNull.Value ? string.Empty : row["UniversalPlayerID"].ToString();
                        tourPlayerDetails.FirstName = row["FirstName"] == DBNull.Value ? string.Empty : row["FirstName"].ToString();
                        tourPlayerDetails.LastName = row["LastName"] == DBNull.Value ? string.Empty : row["LastName"].ToString();
                        tourPlayerDetails.DOB = row["BirthDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["BirthDate"].ToString());
                        tourPlayerDetails.Address = row["Address"] == DBNull.Value ? string.Empty : row["Address"].ToString();
                        tourPlayerDetails.City = row["City"] == DBNull.Value ? string.Empty : row["City"].ToString();
                        tourPlayerDetails.State = row["State"] == DBNull.Value ? string.Empty : row["State"].ToString();
                        tourPlayerDetails.Tier = row["TierName"] == DBNull.Value ? string.Empty : row["TierName"].ToString();
                        tourPlayerDetails.CardNumber = row["CardNumber"] == DBNull.Value ? string.Empty : row["CardNumber"].ToString();
                        tourPlayerDetails.ZipCode = row["ZipCode"] == DBNull.Value ? string.Empty : row["ZipCode"].ToString();
                        tourPlayerDetails.Country = row["Country"] == DBNull.Value ? string.Empty : row["Country"].ToString();

                        if (dsTourPlayerDetails.Tables.Count > 1)
                        {
                            DataTable dtPlayeScheduleDetails = dsTourPlayerDetails.Tables[1];
                            if (dtPlayeScheduleDetails != null && dtPlayeScheduleDetails.Rows != null && dtPlayeScheduleDetails.Rows.Count > 0)
                            {
                                tourPlayerDetails.PlayerSchedules = new List<PlayerScheduleDetail>();
                                foreach (DataRow scheduleRow in dtPlayeScheduleDetails.Rows)
                                {
                                    PlayerScheduleDetail scheduleDetail = new PlayerScheduleDetail();
                                    scheduleDetail.TourID = scheduleRow["ID"] == DBNull.Value ? 0 : Convert.ToInt64(scheduleRow["ID"].ToString());
                                    scheduleDetail.ScheduleName = scheduleRow["ScheduleName"] == DBNull.Value ? string.Empty : scheduleRow["ScheduleName"].ToString();
                                    scheduleDetail.StartDate = scheduleRow["StartDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(scheduleRow["StartDate"].ToString());
                                    scheduleDetail.EndDate = scheduleRow["EndDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(scheduleRow["EndDate"].ToString());
                                    scheduleDetail.TourArrival = scheduleRow["TourArrival"] == DBNull.Value ? TimeSpan.Zero : TimeSpan.Parse(scheduleRow["TourArrival"].ToString());
                                    scheduleDetail.TourDepart = scheduleRow["TourDepart"] == DBNull.Value ? TimeSpan.Zero : TimeSpan.Parse(scheduleRow["TourDepart"].ToString());
                                    tourPlayerDetails.PlayerSchedules.Add(scheduleDetail);
                                }
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCarrierDetails", "CarrierDal", ex.Message);
            }
            return tourPlayerDetails;
        }


        /// <summary>
        /// Removes the player from manifest.
        /// </summary>
        /// <param name="tourId">The tour identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        public bool RemovePlayerFromManifest(long tourId, string universalPlayerId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_RemovePlayerFromManifest]");
            db.AddInParameter(dbCommand, "@TourID", DbType.Int64, tourId);
            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerId);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("RemovePlayerFromManifest", "ScheduledTourDAL", ex.Message);
                return false;
            }
        }


        /// <summary>
        /// Adds the player to tour.
        /// </summary>
        /// <param name="tourID">The tour identifier.</param>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="userName">Name of the user.</param>
        /// <returns></returns>
        public string AddPlayerToTour(long tourID, long playerID, string userName, bool dapOverridePermission, long propertyId)
        {
            string result = String.Empty;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertPlayerTourDetails]");
            try
            {

                db.AddInParameter(dbCommand, "@TourID", DbType.Int64, tourID);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                db.AddInParameter(dbCommand, "@Createdby", DbType.String, userName);
                db.AddInParameter(dbCommand, "@DapOverridePermission", DbType.Boolean, dapOverridePermission);
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);
                db.AddOutParameter(dbCommand, "@result", DbType.String, 3);
                object PlayerResult = db.ExecuteScalar(dbCommand);
                result = PlayerResult.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AddPlayerToTour", "ScheduledTourDAL", ex.Message);
            }
            return result;
        }


        /// <summary>
        /// Gets the player details.
        /// </summary>
        /// <param name="searchCriteria">The search criteria.</param>
        /// <returns></returns>
        public List<PlayerSearchDetails> GetPlayerDetails(PlayerSearchCriteria searchCriteria)
        {
            List<PlayerSearchDetails> playerSearchDetail = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_PL_SearchPlayer]");
            if (!string.IsNullOrWhiteSpace(searchCriteria.FirstName))
            {
                db.AddInParameter(dbCommand, "@FirstName", DbType.String, searchCriteria.FirstName);
            }
            if (!string.IsNullOrWhiteSpace(searchCriteria.LastName))
            {
                db.AddInParameter(dbCommand, "@LastName", DbType.String, searchCriteria.LastName);
            }
            if (searchCriteria.DOB != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@DOB", DbType.DateTime, searchCriteria.DOB);
            }
            if (searchCriteria.Tier != -1)
            {
                db.AddInParameter(dbCommand, "@Tier", DbType.Int64, searchCriteria.Tier);
            }
            if (!string.IsNullOrWhiteSpace(searchCriteria.State))
            {
                db.AddInParameter(dbCommand, "@State", DbType.String, searchCriteria.State);
            }
            if (!string.IsNullOrWhiteSpace(searchCriteria.UniversalPlayerID))
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, searchCriteria.UniversalPlayerID);
            }
            if (!string.IsNullOrWhiteSpace(searchCriteria.Address))
            {
                db.AddInParameter(dbCommand, "@Address", DbType.String, searchCriteria.Address);
            }
            if (!string.IsNullOrWhiteSpace(searchCriteria.City))
            {
                db.AddInParameter(dbCommand, "@City", DbType.String, searchCriteria.City);
            }
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        playerSearchDetail = new List<PlayerSearchDetails>();
                        while (dataReader.Read())
                        {
                            PlayerSearchDetails details = new PlayerSearchDetails();
                            details.UniversalPlayerID = dataReader["UniversalPlayerID"] == DBNull.Value ? string.Empty : dataReader["UniversalPlayerID"].ToString().Trim();
                            details.FirstName = dataReader["FirstName"] == DBNull.Value ? string.Empty : dataReader["FirstName"].ToString().Trim();
                            details.LastName = dataReader["LastName"] == DBNull.Value ? string.Empty : dataReader["LastName"].ToString().Trim();
                            if (dataReader["BirthDate"] != DBNull.Value)
                            {
                                details.BirthDate = Convert.ToDateTime(dataReader["BirthDate"]);
                            }
                            details.Address1 = dataReader["Address1"] == DBNull.Value ? string.Empty : dataReader["Address1"].ToString().Trim();
                            details.Address2 = dataReader["Address2"] == DBNull.Value ? string.Empty : dataReader["Address2"].ToString().Trim();
                            details.City = dataReader["City"] == DBNull.Value ? string.Empty : dataReader["City"].ToString().Trim();
                            details.State = dataReader["StateCodeDesc"] == DBNull.Value ? string.Empty : dataReader["StateCodeDesc"].ToString().Trim();
                            details.TierName = dataReader["TierName"] == DBNull.Value ? string.Empty : dataReader["TierName"].ToString().Trim();
                            details.MiddleInitial = dataReader["MiddleName"] == DBNull.Value ? string.Empty : dataReader["MiddleName"].ToString().Trim();
                            details.StateCode = dataReader["StateCode"] == DBNull.Value ? string.Empty : dataReader["StateCode"].ToString().Trim();
                            details.Property = dataReader["PropertyName"] == DBNull.Value ? string.Empty : dataReader["PropertyName"].ToString().Trim();
                            playerSearchDetail.Add(details);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerDetails", "ScheduledTourDAL", ex.Message);
            }
            return playerSearchDetail;
        }

        /// <summary>
        /// Updates the tour commission strategy.
        /// </summary>
        /// <param name="tourId">The tour identifier.</param>
        /// <param name="commissionType">Type of the commission.</param>
        /// <param name="amount">The amount.</param>
        /// <param name="tieredStrategyId">The tiered strategy identifier.</param>
        /// <returns></returns>
        public bool UpdateTourCommissionStrategy(long tourId, string commissionType, decimal amount, long? tieredStrategyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateTourCommissionStrategy]");
            db.AddInParameter(dbCommand, "@TourID", DbType.Int64, tourId);
            db.AddInParameter(dbCommand, "@CommissionType", DbType.StringFixedLength, commissionType);
            db.AddInParameter(dbCommand, "@Amount", DbType.Decimal, amount);
            db.AddInParameter(dbCommand, "@TieredStrategyID", DbType.Int64, tieredStrategyId);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateTourCommissionStrategy", "ScheduledTourDAL", ex.Message);
                return false;
            }
        }


        /// <summary>
        /// Marks the tour as arrived.
        /// </summary>
        /// <param name="tourId">The tour identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="restrictedPropertyId">The property identifier.</param>
        /// <param name="issuancePropertyId">The issuance property identifier.</param>
        /// <param name="playerID"></param>
        /// <returns></returns>
        public bool MarkTourAsArrived(long tourId, string createdBy, long restrictedPropertyId, long issuancePropertyId, long? playerID, bool dapOverride = false, bool hasPrivateOfferPermission = false, bool hasPrivateAwardPermission = false)
        {
            int result = -1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_PLAYERBENEFITS_INS]");
            db.AddInParameter(dbCommand, "@TourID", DbType.Int64, tourId);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, createdBy);
            db.AddInParameter(dbCommand, "@IssuancePropertyId", DbType.Int64, issuancePropertyId);
            db.AddInParameter(dbCommand, "@IsDapOverride", DbType.Boolean, dapOverride);
            db.AddInParameter(dbCommand, "@IsPrivateOfferPermission", DbType.Boolean, hasPrivateOfferPermission);
            db.AddInParameter(dbCommand, "@IsPrivateAwardPermission", DbType.Boolean, hasPrivateAwardPermission);
            if (playerID != null)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            }
            try
            {
                result = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateTourCommissionStrategy", "ScheduledTourDAL", ex.Message);
            }
            return result > 0;
        }


        /// <summary>
        /// Gets the player details by tour identifier.
        /// </summary>
        /// <param name="tourID">The tour identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        public List<TourPlayerDetails> GetPlayerDetailsByTourID(long tourID, string universalPlayerID)
        {
            List<TourPlayerDetails> playerDetails = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetPlayerInATour]");
            db.AddInParameter(dbCommand, "@TourID", DbType.Int64, tourID);
            if (!String.IsNullOrEmpty(universalPlayerID))
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerID);
            }
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        playerDetails = new List<TourPlayerDetails>();
                        while (dataReader.Read())
                        {
                            TourPlayerDetails playerDetail = new TourPlayerDetails();
                            playerDetail.PlayerID = dataReader["PlayerID"] == DBNull.Value ? 0 : Convert.ToInt64(dataReader["PlayerID"]);
                            playerDetail.UniversalPlayerID = dataReader["UniversalPlayerID"] == DBNull.Value ? string.Empty : dataReader["UniversalPlayerID"].ToString();
                            playerDetail.FirstName = dataReader["FirstName"] == DBNull.Value ? string.Empty : dataReader["FirstName"].ToString();
                            playerDetail.LastName = dataReader["LastName"] == DBNull.Value ? string.Empty : dataReader["LastName"].ToString();
                            playerDetail.DOB = dataReader["BirthDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(dataReader["BirthDate"].ToString());
                            playerDetail.Address = dataReader["Address"] == DBNull.Value ? string.Empty : dataReader["Address"].ToString();
                            playerDetail.City = dataReader["City"] == DBNull.Value ? string.Empty : dataReader["City"].ToString();
                            playerDetail.State = dataReader["State"] == DBNull.Value ? string.Empty : dataReader["State"].ToString();
                            playerDetail.Tier = dataReader["TierName"] == DBNull.Value ? string.Empty : dataReader["TierName"].ToString();
                            playerDetail.CardNumber = dataReader["CardNumber"] == DBNull.Value ? string.Empty : dataReader["CardNumber"].ToString();
                            playerDetail.ZipCode = dataReader["ZipCode"] == DBNull.Value ? string.Empty : dataReader["ZipCode"].ToString();
                            playerDetail.Country = dataReader["Country"] == DBNull.Value ? string.Empty : dataReader["Country"].ToString();
                            playerDetails.Add(playerDetail);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerDetailsByTourID", "ScheduledTourDAL", ex.Message);
            }
            return playerDetails;
        }


        /// <summary>
        /// Gets the active offer master.
        /// </summary>
        /// <returns></returns>
        public List<MasterOffer> GetActiveOfferMaster()
        {
            List<MasterOffer> offers = new List<MasterOffer>();
            DataSet dsMasterOffers;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("[OFR].[USP_UC_X_GetAllActiveOffers]");
                dsMasterOffers = db.ExecuteDataSet(dbCommand);

                if (dsMasterOffers != null && dsMasterOffers.Tables.Count > 0)
                {
                    foreach (DataRow offer in dsMasterOffers.Tables[0].AsEnumerable())
                    {
                        MasterOffer masterOffer = new MasterOffer();
                        masterOffer.OfferMasterId = SafeDataUtil.SafeLong(offer["OfferId"]);
                        masterOffer.OfferTypeId = SafeDataUtil.SafeLong(offer["offertypeid"]);
                        masterOffer.OfferName = SafeDataUtil.SafeString(offer["offername"]);
                        masterOffer.OfferCode = SafeDataUtil.SafeString(offer["OfferCode"]);
                        masterOffer.OfferTypeName = SafeDataUtil.SafeString(offer["offertypename"]);
                        masterOffer.AvailableStartDate = SafeDataUtil.SafeDateTime(offer["AvailableStartDate"]);
                        masterOffer.AvailableEndDate = SafeDataUtil.SafeDateTime(offer["AvailableEndDate"]);
                        masterOffer.IsKiosk = SafeDataUtil.SafeBool(offer["IsKiosk"].ToString());
                        masterOffer.IsPrivate = SafeDataUtil.SafeBool(offer["IsPrivate"].ToString());

                        offers.Add(masterOffer);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return offers;
        }


        public Dictionary<long, List<int>> GetBucketViewIdForCompItems(long? compItemId = null)
        {
            Dictionary<long, List<int>> compBucketViewsMapping = new Dictionary<long, List<int>>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_CompItemBucketViews_sel");
            db.AddInParameter(dbCommand, "@CompItemID", DbType.Int64, compItemId);
            try
            {
                using (var resultSet = db.ExecuteDataSet(dbCommand))
                {
                    if (resultSet.HasData(0))
                    {
                        foreach (DataRow row in resultSet.Tables[0].Rows)
                        {
                            long compId = DBUtil.Parse<long>(row["CompItemID"], 0);
                            int bucketViewId = DBUtil.Parse<int>(row["BucketViewID"], 0);
                            if (compBucketViewsMapping.ContainsKey(compId))
                            {
                                compBucketViewsMapping[compId].Add(bucketViewId);
                            }
                            else
                            {
                                compBucketViewsMapping.Add(compId, new List<int>() { bucketViewId });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return compBucketViewsMapping;
        }
        public bool AddGroupsToTour(List<int> groupMasterIds, long tourId, int userId, long? menuId, bool hasDapOverridePermission)
        {
            int result = -1;
            List<int> groups = new List<int>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);

            var dbCommand = db.GetStoredProcCommand("[BUS].[usp_PlayerGroupTour_mrg]");
            var tGroupMasterID = new DataTable();
            tGroupMasterID.Columns.Add("GroupMasterID", typeof(int));

            if (groupMasterIds.Any())
            {
                foreach (var groupid in groupMasterIds)
                {
                    var tGroupMasterIDRow = tGroupMasterID.NewRow();
                    tGroupMasterIDRow["GroupMasterID"] = groupid;
                    tGroupMasterID.Rows.Add(tGroupMasterIDRow);
                }
            }

            database.AddInParameter(dbCommand, "@TourID", DbType.Int64, tourId);
            database.AddInParameter(dbCommand, "@UserId", DbType.Int32, userId);
            if (menuId.HasValue)
                database.AddInParameter(dbCommand, "@MenuID", DbType.Int64, menuId);

            database.AddInParameter(dbCommand, "@GroupMasterIDs", SqlDbType.Structured, tGroupMasterID);
            database.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, hasDapOverridePermission);


            try
            {

                using (TransactionScope scope = new TransactionScope())
                {
                    using (dbCommand)
                    {
                        result = database.ExecuteNonQuery(dbCommand);

                    }

                    scope.Complete();
                }


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("createFunctionGroup", "ScheduledTourDal", ex.Message);
            }

            return result > 0;

        }
    }
}