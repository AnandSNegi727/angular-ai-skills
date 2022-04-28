#region Namespaces
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Configuration;
using Entity;
using ATI.Loyalty.Common.Authentication;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.DAL;
using ATI.Loyalty.Common.Shared;

#endregion Namespaces

namespace BUSINESS.DAL
{
    public class HostLocationDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        ///     Initializes a new instance of this class.
        /// </summary>
        public HostLocationDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region CRUD Operations
        /// <summary>
        /// Insert Host Location
        /// </summary>
        /// <param name="locationName"></param>
        /// <param name="propertyID"></param>
        /// <param name="createdBy"></param>
        /// <returns></returns>
        public long HostLocation_Insert(string locationName, long propertyID, string createdBy)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_HostLocation_Insert");
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, locationName);
            _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
            _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, createdBy);
            _db.AddInParameter(dbCommand, "@Active", DbType.AnsiString, true);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostLocationDAL", "HostLocation_Insert", ex);
                saved = 0;
            }
            return saved;
        }

        /// <summary>
        /// Update Host location
        /// </summary>
        /// <param name="locationName"></param>
        /// <param name="propertyID"></param>
        /// <param name="updatedBy"></param>
        /// <returns></returns>
        public long HostLocation_Update(long locationId,string locationName, long propertyID, string updatedBy)
        {
            long updated = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_HostLocation_Update");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, locationId);
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, locationName);
            _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, updatedBy);
            _db.AddInParameter(dbCommand, "@Active", DbType.AnsiString, true);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostLocationDAL", "HostLocation_Update", ex);
                updated = 0;
            }
            return updated;
        }

        /// <summary>
        /// Delete the Host Location 
        /// </summary>
        /// <param name="locationId"></param>
        /// <returns></returns>
        public long HostLocation_Delete(long locationId)
        {
            long deleted = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_HostLocation_Delete");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, locationId);

            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostLocationDAL", "HostLocation_Delete", ex);
                deleted = 0;
            }
            return deleted;
        }

        /// <summary>
        /// Get All Active Host Locations
        /// </summary>
        /// <returns>List of all active Host Locations</returns>
        public DataSet GetActiveHostLocation()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_HostLocation_GetActive");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostLocationDAL", "GetActiveHostLocation", ex);
            }
            return ds;
        }

        /// <summary>
        /// Get Active Properties
        /// </summary>
        /// <returns>List of all active Properties</returns>
        public DataSet GetActiveProperties()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_GetActive");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostLocationDAL", "GetActiveProperties", ex);
            }
            return ds;
        }

        #endregion CRUD Operations

    }
}
