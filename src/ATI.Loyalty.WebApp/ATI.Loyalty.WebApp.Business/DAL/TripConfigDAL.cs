using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.DAL;
using Entity;
using System.Data.Common;
using System.Data;
using BUSINESS.Interfaces;
using HA.HALo.WebApp.Utitlity;
using HA.HALo.WebApp.Business;
using System.Transactions;
using System.Data.SqlClient;

namespace BUSINESS.DAL
{
    public class TripConfigDAL : ITripConfigDal
    {
        #region Member Variables

        private readonly Database _db;
        private readonly LogDAL _logger;
        #endregion

        #region Constructor

        public TripConfigDAL()
        {
            _db = DatabaseFactory.CreateDatabase(ATI.Loyalty.Common.Shared.GlobalConstants.HALOCoreCnnString);
            _logger = new LogDAL();
        }

        #endregion

        #region Static Methods
        /// <summary>
        /// Gets the trip details by identifier.
        /// </summary>
        /// <param name="tripID">The trip identifier.</param>
        /// <returns></returns>
        public TripConfiguration GetTripDetailsById(long tripID)
        {
            TripConfiguration tripConfig = new TripConfiguration();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("DBO.usp_UC_X_GetTripDetails");
            db.AddInParameter(dbCommand, "@TripID", DbType.Int64, tripID);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        tripConfig.TripID = tripID;
                        tripConfig.Name = reader.GetString(reader.GetOrdinal("Name"));
                        tripConfig.Description = reader.GetString(reader.GetOrdinal("Description"));
                        tripConfig.MaxDays = reader.GetInt64(reader.GetOrdinal("MaxDays"));
                        tripConfig.InactivityDays = reader.GetInt64(reader.GetOrdinal("InactivityDays"));
                        tripConfig.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        tripConfig.UseGamingDate = reader.GetBoolean(reader.GetOrdinal("UseGamingDate"));
                        tripConfig.SortOrder = reader.GetInt64(reader.GetOrdinal("SortOrder"));
                        tripConfig.CloseAtCheckout = DataParser.GetSafeBool(reader, "CloseAtCheckout", false);
                        tripConfig.TripTypeID = DataParser.GetSafeLong(reader, "TripTypeMasterID", 0);
                    }

                    if (reader.NextResult())
                    {
                        tripConfig.TripEvents = new List<TripEvents>();
                        while (reader.Read())
                        {
                            TripEvents tripEvent = new TripEvents();
                            tripEvent.TripEventID = reader.GetInt64(reader.GetOrdinal("TripEventID")); ;
                            tripEvent.Name = reader.GetString(reader.GetOrdinal("Name"));
                            tripConfig.TripEvents.Add(tripEvent);
                        }
                    }

                    if (reader.NextResult())
                    {
                        tripConfig.Properties = new List<Property>();
                        while (reader.Read())
                        {
                            Property prop = new Property();
                            prop.PropertyId = reader.GetInt64(reader.GetOrdinal("PropertyID")); ;
                            prop.PropertyName = reader.GetString(reader.GetOrdinal("PropertyName"));
                            tripConfig.Properties.Add(prop);
                        }
                    }

                    if (reader.NextResult())
                    {
                        tripConfig.BucketsBalances = new List<AdjustBalanceBuckets>();
                        while (reader.Read())
                        {
                            AdjustBalanceBuckets adjBucketBalance = new AdjustBalanceBuckets();

                            adjBucketBalance.Name = reader.GetString(reader.GetOrdinal("Name"));
                            adjBucketBalance.BucketViewID = reader.GetInt16(reader.GetOrdinal("BucketViewID"));
                            tripConfig.BucketsBalances.Add(adjBucketBalance);
                        }
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTripDetailsByID", "TripConfigDAL", ex.Message);
            }
            return tripConfig;
        }

        /// <summary>
        /// Gets the trips configuration.
        /// </summary>
        /// <returns></returns>
        public List<TripConfiguration> GetTripsConfiguration()
        {
            List<TripConfiguration> trips = new List<TripConfiguration>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("DBO.usp_UC_X_GetTrips");
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        TripConfiguration trip = new TripConfiguration();
                        trip.TripID = reader.GetInt64(reader.GetOrdinal("ID"));
                        trip.Name = reader.GetString(reader.GetOrdinal("Name"));
                        trip.Description = reader.GetString(reader.GetOrdinal("Description"));
                        trip.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        trips.Add(trip);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTrips", "TripConfigDAL", ex.Message);
            }
            return trips;
        }

        /// <summary>
        /// Gets the events.
        /// </summary>
        /// <returns></returns>
        public List<TripEvents> GetEvents()
        {
            List<TripEvents> events = new List<TripEvents>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("DBO.usp_UC_X_GetTripEvents");
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        TripEvents eventDetail = new TripEvents();
                        eventDetail.TripEventID = reader.GetInt64(reader.GetOrdinal("TripEventID"));
                        eventDetail.Name = reader.GetString(reader.GetOrdinal("Name"));
                        eventDetail.DisplayName = reader.GetString(reader.GetOrdinal("DisplayName"));
                        events.Add(eventDetail);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTrips", "TripConfigDAL", ex.Message);
            }
            return events;
        }

        /// <summary>
        /// Inserts the trip.
        /// </summary>
        /// <param name="tripConfig">The trip configuration.</param>
        /// <returns></returns>
        public long InsertTrip(TripConfiguration tripConfig)
        {
            long tripIdentity = -1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_TripDetails_Insert");

            db.AddInParameter(dbCommand, "@Name", DbType.String, tripConfig.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, tripConfig.Description);
            db.AddInParameter(dbCommand, "@MaxDays", DbType.Int64, tripConfig.MaxDays);
            db.AddInParameter(dbCommand, "@InactivityDays", DbType.Int64, tripConfig.InactivityDays);
            db.AddInParameter(dbCommand, "@SortOrder", DbType.Int64, tripConfig.SortOrder);
            db.AddInParameter(dbCommand, "@UseGamingDate", DbType.Boolean, tripConfig.UseGamingDate);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, tripConfig.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, tripConfig.CreatedBy);
            db.AddInParameter(dbCommand, "@EventIDs", DbType.String, tripConfig.EventsIds);
            db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, tripConfig.PropertyIds);
            db.AddInParameter(dbCommand, "@BucketIDs", DbType.String, tripConfig.buckets);
            db.AddInParameter(dbCommand, "@TripTypeID", DbType.Int64, tripConfig.TripTypeID);
            db.AddInParameter(dbCommand, "@CloseAtCheckout", DbType.Boolean, tripConfig.CloseAtCheckout);
            db.AddInParameter(dbCommand, "@MenuID", DbType.Int64, tripConfig.MenuId);
            db.AddOutParameter(dbCommand, "@TripID", DbType.Int64, 0);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                     db.ExecuteScalar(dbCommand);
                    var tripID = Convert.ToInt64(db.GetParameterValue(dbCommand, "@TripID"));                    
                    tripIdentity = (long)tripID;
                    scope.Complete();
                }
            }
            catch (SqlException ex)
            {
                tripIdentity = ex.Number;
                if(ex.Number != 90036)
                {
                    tripIdentity = -1;
                }
                ErrorLoggerDAL.ErrorLog("InsertTrip", "TripConfigDAL", ex.Message);
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertTrip", "TripConfigDAL", ex.Message);
            }
            return tripIdentity;
        }

        /// <summary>
        /// Updates the trip.
        /// </summary>
        /// <param name="tripConfig">The trip configuration.</param>
        /// <returns></returns>
        public long UpdateTrip(TripConfiguration tripConfig)
        {
            long tripIdentity = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_TripDetails_Update");

            db.AddInParameter(dbCommand, "@TripID", DbType.Int64, tripConfig.TripID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, tripConfig.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, tripConfig.Description);
            db.AddInParameter(dbCommand, "@MaxDays", DbType.Int64, tripConfig.MaxDays);
            db.AddInParameter(dbCommand, "@InactivityDays", DbType.Int64, tripConfig.InactivityDays);
            db.AddInParameter(dbCommand, "@SortOrder", DbType.Int64, tripConfig.SortOrder);
            db.AddInParameter(dbCommand, "@UseGamingDate", DbType.Boolean, tripConfig.UseGamingDate);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, tripConfig.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, tripConfig.CreatedBy);
            db.AddInParameter(dbCommand, "@EventIDs", DbType.String, tripConfig.EventsIds);
            db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, tripConfig.PropertyIds);
            db.AddInParameter(dbCommand, "@BucketIDs", DbType.String, tripConfig.buckets);
            db.AddInParameter(dbCommand, "@TripTypeID", DbType.Int64, tripConfig.TripTypeID);
            db.AddInParameter(dbCommand, "@CloseAtCheckout", DbType.Boolean, tripConfig.CloseAtCheckout);
            db.AddInParameter(dbCommand, "@MenuID", DbType.Int64, tripConfig.MenuId);

            try
            {
                using(TransactionScope scope = new TransactionScope())
                {
                    db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }
                
            }
            catch (SqlException ex)
            {
                tripIdentity = ex.Number;
                if(ex.Number != 90036)
                {
                    tripIdentity = -1;
                }
                ErrorLoggerDAL.ErrorLog("InsertTrip", "TripConfigDAL", ex.Message);
            }
            catch(Exception ex)
            {
                tripIdentity = -1;
                ErrorLoggerDAL.ErrorLog("InsertTrip", "TripConfigDAL", ex.Message);
            }
            return tripIdentity;
        }

        /// <summary>
        /// Gets the trip type list.
        /// </summary>
        /// <returns></returns>
        public DataSet GetTripTypeList()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_GetTripTypes]");

            try
            {
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTripTypeList", "TripConfigDAL", ex.Message);
            }
            return ds;
        }
        #endregion
    }
}
