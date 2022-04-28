using System;
using System.Data;
using System.Data.Common;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Collections.Generic;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    /// <summary>
    /// TourDAL
    /// </summary>
    public class TourDAL
    {
        /// <summary>
        /// Gets the specified Tour.
        /// </summary>
        /// <returns>
        /// Tour
        /// </returns>
        public Tour GetTourByID(long ID)
        {
            Tour tour = default(Tour);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetTour]");
                db.AddInParameter(dbCommand, "@TourID", DbType.Int64, ID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        tour = new Tour();
                        tour.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                        tour.AgreementID = DataParser.GetSafeLong(dataReader, "AgreementID", 0);
                        //tour.AgreementScheduleID = DataParser.GetSafeLong(dataReader, "AgreementScheduleID", 0);
                        tour.StartDate = DataParser.GetSafeDateTime(dataReader, "StartDate", DateTime.MinValue);
                        tour.EndDate = DataParser.GetSafeDateTime(dataReader, "EndDate", DateTime.MinValue);
                        tour.Status = DataParser.GetSafeString(dataReader, "Status", String.Empty);
                        tour.LetterTemplateID = DataParser.GetSafeLong(dataReader, "LetterTemplateID", 0);
                        tour.CommissionStrategy = DataParser.GetSafeString(dataReader, "CommissionStrategy", String.Empty);
                        tour.Amount = DataParser.GetSafeDecimal(dataReader, "Amount", 0);
                        tour.TieredStrategyID = DataParser.GetSafeLong(dataReader, "TieredStrategyID", 0);
                        tour.Notes = DataParser.GetSafeString(dataReader, "Notes", string.Empty);
                        tour.ManifestID = DataParser.GetSafeLong(dataReader, "ManifestID", 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTourByID", "TourDAL", ex.Message);
            }
            return tour;
        }

        /// <summary>
        /// Gets the specified Tour.
        /// </summary>
        /// <returns>
        /// Tour
        /// </returns>
        public static IEnumerable<Tour> GetScheduledToursByPlayerId(long PlayerID, bool? ActiveStatus = null)
        {
            IEnumerable<Tour> tours = default(IEnumerable<Tour>);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetScheduledToursByPlayerId]");
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);

                if (ActiveStatus != null)
                {
                    db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ActiveStatus);
                }

                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        List<Tour> lstTours = new List<Tour>();
                        while (dataReader.Read())
                        {
                            Tour tour = new Tour();
                            tour.AgreementID = DataParser.GetSafeLong(dataReader, "AgreementID", 0);
                            tour.Status = DataParser.GetSafeString(dataReader, "Status", String.Empty);
                            tour.ConfirmationNumber = DataParser.GetSafeLong(dataReader, "ConfirmationNumber", 0);
                            tour.ScheduleName = DataParser.GetSafeString(dataReader, "ScheduleName", String.Empty);
                            tour.OperatorName = DataParser.GetSafeString(dataReader, "OperatorName", String.Empty);
                            tour.CarrierName = DataParser.GetSafeString(dataReader, "CarrierName", String.Empty);
                            tour.TourArrival = DataParser.GetSafeTimeSpan(dataReader, "TourArrival", TimeSpan.Zero);
                            tour.TourDepart = DataParser.GetSafeTimeSpan(dataReader, "TourDepart", TimeSpan.Zero);
                            tour.StartDate = DataParser.GetSafeDateTime(dataReader, "ArrivalTime", DateTime.MinValue);
                            tour.EndDate = DataParser.GetSafeDateTime(dataReader, "DepartTime", DateTime.MaxValue);
                            tour.FirstOfferName = DataParser.GetSafeString(dataReader, "OfferName", String.Empty);
                            lstTours.Add(tour);
                        }
                        tours = lstTours.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTourByID", "TourDAL", ex.Message);
            }
            return tours;
        }

        /// <summary>
        /// Inserts the specified Tour.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long InsertTour(Tour tour)
        {
            long tourID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertTour]");
                PopulateCommandParams(tour, db, dbCommand);
                tourID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertTour", "TourDAL", ex.Message);
            }
            return tourID;
        }

        /// <summary>
        /// Updates the specified Tour.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long UpdateTour(Tour tour)
        {
            long tourID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateTour]");
                PopulateCommandParams(tour, db, dbCommand);
                tourID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateTour", "TourDAL", ex.Message);
            }
            return tourID;
        }

        private void PopulateCommandParams(Tour tour, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, tour.ID);
            db.AddInParameter(dbCommand, "@AgreementID", DbType.Int64, tour.AgreementID);
            //db.AddInParameter(dbCommand, "@AgreementScheduleID", DbType.Int64, tour.AgreementScheduleID);
            db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime2, tour.StartDate);
            db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime2, tour.EndDate);
            db.AddInParameter(dbCommand, "@Status", DbType.String, tour.Status);
            db.AddInParameter(dbCommand, "@LetterTemplateID", DbType.Int64, tour.LetterTemplateID);
            db.AddInParameter(dbCommand, "@CommissionStrategy", DbType.String, tour.CommissionStrategy);
            db.AddInParameter(dbCommand, "@Amount", DbType.Decimal, tour.Amount);
            db.AddInParameter(dbCommand, "@TieredStrategyID", DbType.Int64, tour.TieredStrategyID);
            db.AddInParameter(dbCommand, "@Notes", DbType.String, tour.Notes);
            //db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, tour.CreatedBy);
            //db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime2, tour.CreatedDate);
            //db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, tour.UpdatedBy);
            //db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime2, tour.UpdatedDate);
            //db.AddInParameter(dbCommand, "@ManifestID", DbType.String, tour.ManifestID);
        }
    }
}
