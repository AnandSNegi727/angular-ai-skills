using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Rewards.DAL;
using Entity;
using System.Data.Common;
using System.Data;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.Business;
using System.Transactions;
using System.Data.SqlClient;
using System.Web.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;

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
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            _db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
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
                        tripConfig.Properties = new List<Entity.Property>();
                        while (reader.Read())
                        {
                            Entity.Property prop = new Entity.Property();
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
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_GetTrips");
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
                if (ex.Number != 90036)
                {
                    tripIdentity = -1;
                }
                ErrorLoggerDAL.ErrorLog("InsertTrip", "TripConfigDAL", ex.Message);
            }
            catch (Exception ex)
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
                using (TransactionScope scope = new TransactionScope())
                {
                    db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }

            }
            catch (SqlException ex)
            {
                tripIdentity = ex.Number;
                if (ex.Number != 90036)
                {
                    tripIdentity = -1;
                }
                ErrorLoggerDAL.ErrorLog("InsertTrip", "TripConfigDAL", ex.Message);
            }
            catch (Exception ex)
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

        public long InsertTripType(TripType tripType)
        {
            long tripTypeEntity = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_TripTypeMaster_mrg");
            if (tripType.TripTypeID > 0)
            {
                db.AddInParameter(dbCommand, "@TripTypeID", DbType.Int64, tripType.TripTypeID);
            }
            db.AddInParameter(dbCommand, "@Name", DbType.String, tripType.TripTypeName);
            db.AddInParameter(dbCommand, "@Description", DbType.String, tripType.TripTypeDescription);
            db.AddInParameter(dbCommand, "@UserID", DbType.Int32, tripType.UserId);
            db.AddInParameter(dbCommand, "@MenuID", DbType.Int64, tripType.MenuId);


            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }

            }
            catch (SqlException ex)
            {
                tripTypeEntity = ex.Number;
                if (ex.Number != 90058)
                {
                    tripTypeEntity = -1;
                }
                ErrorLoggerDAL.ErrorLog("InsertTripType", "TripConfigDAL", ex.Message);
            }
            catch (Exception ex)
            {
                tripTypeEntity = -1;
                ErrorLoggerDAL.ErrorLog("InsertTripType", "TripConfigDAL", ex.Message);
            }
            return tripTypeEntity;
        }

        public long InsertTripPropertyGroup(TripPropertyGroup tripPropertyGroup)
        {
            long returnId = -1;
            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;

                    using (var objSqlCon = new SqlConnection(strConnectionString))
                    {
                        SqlCommand sqlCommand = new SqlCommand("dbo.usp_TripPropertyGroups_mrg", objSqlCon);
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        sqlCommand.Parameters.AddWithValue("@TripPropertyGroupName", tripPropertyGroup.TripPropertyGroupName);
                        sqlCommand.Parameters.AddWithValue("@TripPropertyGroupDescription", tripPropertyGroup.TripPropertyGroupDescription);
                        sqlCommand.Parameters.AddWithValue("@Active", tripPropertyGroup.IsActiveTripPropertyGroup);
                        if (tripPropertyGroup.TripPropertyGroupID > 0)
                        {
                            sqlCommand.Parameters.AddWithValue("@TripPropertyGroupID", tripPropertyGroup.TripPropertyGroupID);
                        }
                        sqlCommand.Parameters.AddWithValue("@UserID", tripPropertyGroup.UserId);
                        sqlCommand.Parameters.AddWithValue("@MenuID", tripPropertyGroup.MenuId);

                        DataTable tvpDatatable = new DataTable();
                        tvpDatatable.Columns.Add("PropertyID", typeof(long));
                        if (tripPropertyGroup.PropertyIds != null && tripPropertyGroup.PropertyIds.Count > 0)
                        {
                            foreach (var propertyId in tripPropertyGroup.PropertyIds)
                            {
                                tvpDatatable.Rows.Add(propertyId.PropertyId);
                            }
                        }
                        SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@TripPropertyGroupsList", tvpDatatable);
                        tvpParam.SqlDbType = SqlDbType.Structured;

                        if (objSqlCon.State != ConnectionState.Open)
                            objSqlCon.Open();
                        sqlCommand.ExecuteNonQuery();
                        scope.Complete();
                        returnId = 1;
                    }
                }
                catch (SqlException ex)
                {
                    returnId = ex.Number;
                    if (ex.Number != 90059 && ex.Number != 90060)
                    {
                        returnId = -1;
                    }
                    ErrorLoggerDAL.ErrorLog("InsertTripType", "TripConfigDAL", ex.Message);
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("ApplyExceptions", this.GetType().Name, ex.Message);
                    scope.Complete();
                    returnId = -1;
                }
            }
            return returnId;
            #endregion
        }

        public List<TripType> GetTripTypeById(long Id)
        {
            List<TripType> lstTripType = new List<TripType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_TripTypeMaster_sel");
            try
            {
                if (Id > 0)
                {
                    db.AddInParameter(dbCommand, "@TripTypeMasterID", DbType.Int64, Id);
                }
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        TripType tripType = new TripType();
                        tripType.TripTypeID = reader.GetInt64(reader.GetOrdinal("ID"));
                        tripType.TripTypeName = reader.GetString(reader.GetOrdinal("Name"));
                        tripType.TripTypeDescription = reader.GetString(reader.GetOrdinal("Description"));
                        lstTripType.Add(tripType);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTripTypeById", "TripConfigDAL", ex.Message);
            }
            return lstTripType;
        }
        public List<TripPropertyGroup> GetTripPropertyGroupById(long Id)
        {
            List<TripPropertyGroup> lstTripPropertyGroup = new List<TripPropertyGroup>();
            List<Entity.Property> lstProperties = new List<Entity.Property>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_TripPropertyGroups_sel");
            try
            {
                if (Id > 0)
                {
                    db.AddInParameter(dbCommand, "@TripPropertyGroupID", DbType.Int16, Id);
                }
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        TripPropertyGroup trippropertyGroup = new TripPropertyGroup();
                        trippropertyGroup.TripPropertyGroupID = reader.GetInt16(reader.GetOrdinal("TripPropertyGroupID"));
                        trippropertyGroup.TripPropertyGroupName = reader.GetString(reader.GetOrdinal("TripPropertyGroupName"));
                        trippropertyGroup.TripPropertyGroupDescription = reader.GetString(reader.GetOrdinal("TripPropertyGroupDescription"));
                        trippropertyGroup.IsActiveTripPropertyGroup = reader.GetBoolean(reader.GetOrdinal("IsActive"));
                        lstTripPropertyGroup.Add(trippropertyGroup);
                    }

                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            Entity.Property property = new Entity.Property();
                            property.PropertyName = reader.GetString(reader.GetOrdinal("PropertyName"));
                            property.PropertyId = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                            lstProperties.Add(property);
                        }
                    }

                    //if ID is -1 then we will fetch only the signatures for listbox
                    if (Id != -1 && lstTripPropertyGroup != null && lstTripPropertyGroup.Any())
                    {
                        lstTripPropertyGroup[0].PropertyIds = lstProperties;
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTripPropertyGroupById", "TripConfigDAL", ex.Message);
            }
            return lstTripPropertyGroup;
        }
    }
}
