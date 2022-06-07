#region Namespaces
using System;
using System.Data;
using System.Data.Common;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Rewards.DAL;
using System.Collections.Generic;
using ATI.Loyalty.Common.Shared;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

#endregion Namespaces
namespace BUSINESS.DAL
{
    public class HostPlayerDetailDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        ///     Initializes a new instance of this class.
        /// </summary>
        public HostPlayerDetailDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            _db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            _logger = new LogDAL();
        }
        #endregion

        #region Constants

        private const string USP_UC_PL_PlayerHostDetail_Bulk_Primary_Update = "USP_UC_PL_PlayerHostDetail_Bulk_Primary_Update";
        private const string USP_UC_RPT_HostUploadErrors = "USP_UC_RPT_HostUploadErrors";

        #endregion

        #region Get Data Operations
        /// <summary>
        /// Get Active Host List
        /// </summary>
        /// <returns>returns all active hosts in the system</returns>
        public HostEntity GetActiveHostList()
        {
            var lst = new HostEntity();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_H_Host_GetActive");
                 using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        lst = new HostEntity
                        {
                            ID = DataParser.GetSafeLong(reader, "ID", 0),

                            FirstName = DataParser.GetSafeString(reader, "FirstName", string.Empty),

                            MiddleName = DataParser.GetSafeString(reader, "MiddleName", string.Empty),

                            LastName = DataParser.GetSafeString(reader, "LastName", string.Empty),

                            HostTypeID = DataParser.GetSafeLong(reader, "HostTypeID", 0),

                            Description = DataParser.GetSafeString(reader, "Description", string.Empty),

                            Photo = DataParser.GetSafeBytes(reader, "Photo", null),

                            URL = DataParser.GetSafeString(reader, "URL", string.Empty),

                            OfficeTelephone = DataParser.GetSafeString(reader, "OfficeTelephone", string.Empty),

                            MobileTelephone = DataParser.GetSafeString(reader, "MobileTelephone", string.Empty),

                            Email = DataParser.GetSafeString(reader, "Email", string.Empty),

                            Active = DataParser.GetSafeBool(reader, "Active", true),

                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),

                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostPlayerDetailDAL", "GetActiveHostList", ex);
            }
            return lst;
        }

        /// <summary>
        /// Get Player List filtered by Host
        /// </summary>
        /// <param name="hostId"></param>
        /// <returns>returns the list of players currently assigned to the designated host</returns>
        public DataSet GetPlayerListByHost(long hostId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_Host_GetPlayerList");
                _db.AddInParameter(dbCommand, "@hostID ", DbType.Int64, hostId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostPlayerDetailDAL", "GetPlayerListByHost", ex);
            }
            return ds;
        }


        public List<HostEntity> GetHost()
        {
            var list = new List<HostEntity>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_H_Host_GetActive");
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new HostEntity
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            FirstName = DataParser.GetSafeString(reader, "FirstName", String.Empty),
                            MiddleName = DataParser.GetSafeString(reader, "MiddleName", String.Empty),
                            LastName = DataParser.GetSafeString(reader, "LastName", String.Empty),
                            Description = DataParser.GetSafeString(reader, "Description", string.Empty),
                            HostTypeID = DataParser.GetSafeLong(reader, "HostTypeID", 0),
                            URL = DataParser.GetSafeString(reader, "URL", string.Empty),
                            OfficeTelephone = DataParser.GetSafeString(reader, "OfficeTelephone", string.Empty),
                            MobileTelephone = DataParser.GetSafeString(reader, "MobileTelephone", string.Empty),
                            Email = DataParser.GetSafeString(reader, "Email", string.Empty),
                            Active = DataParser.GetSafeBool(reader, "Active", false),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.Now),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now),
                            HostFullName = DataParser.GetSafeString(reader, "FirstName", String.Empty) + " " + DataParser.GetSafeString(reader, "LastName", String.Empty),
                        };
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostPlayerDetailDAL", "GetHost", ex);
            }

            return list;
        }

        public List<HostEntity> GetHostActive()
        {
            var list = new List<HostEntity>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_Host_GetActiveHost");
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new HostEntity
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            HostFullName = DataParser.GetSafeString(reader, "FirstName", String.Empty) + " " + DataParser.GetSafeString(reader, "LastName", String.Empty),
                        };
                        list.Add(data);
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostPlayerDetailDAL", "GetHost", ex);
            }

            return list;
        }

        public DataSet GetHostDetail(long hostId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_Host_GetByHostID");
                _db.AddInParameter(dbCommand, "@ID ", DbType.Int64, hostId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostPlayerDetailDAL", "GetHostDetail", ex);
            }
            return ds;
        }

        public long PlayerHostDetail_Primary_Update(long playerId, string userId, long? sourcePropertyID, DataTable dtPrimaryHosts)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_PlayerHostDetail_Primary_Update");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@Source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@SourcePropertyID", DbType.Int64, sourcePropertyID);
            db.AddInParameter(dbCommand, "@UserID", DbType.String, userId);
            db.AddInParameter(dbCommand, "@tvpPrimaryHosts", SqlDbType.Structured, dtPrimaryHosts);
            try
            {
                var obj = long.TryParse(Convert.ToString(db.ExecuteScalar(dbCommand)), out saved);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "PlayerHostDetail_Primary_Update", ex);
                saved = 0;
            }
            return saved;
        }

        public DataSet PlayerHostDetailBulkPrimaryUpdate(string userId, long? sourcePropertyID, string fileName, bool isDapOverride, DataTable dtPrimaryHosts)
        {
            var ds = new DataSet();
            int timeout = 1200; // 20 minutes CommandTimeOut as bulkupload might take time.
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PlayerHostDetail_Bulk_Primary_Update);
            dbCommand.CommandTimeout = timeout;
            db.AddInParameter(dbCommand, "@Source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@SourcePropertyID", DbType.Int64, sourcePropertyID);
            db.AddInParameter(dbCommand, "@UserID", DbType.String, userId);
            db.AddInParameter(dbCommand, "@FileName", DbType.String, fileName);
            db.AddInParameter(dbCommand, "@IsDapOverride", DbType.Boolean, isDapOverride);
            db.AddInParameter(dbCommand, "@tvpBulkPrimaryHosts", SqlDbType.Structured, dtPrimaryHosts);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "PlayerHostDetailBulkPrimaryUpdate", ex);
            }
            return ds;
        }

        public DataSet GetHostUploadErrorsByUploadId(long uploadId)
        {
            var ds = new DataSet();
            DbCommand dbCommand = _db.GetStoredProcCommand(USP_UC_RPT_HostUploadErrors);
            _db.AddInParameter(dbCommand, "@UploadId ", DbType.Int64, uploadId);
            try
            {
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "GetHostUploadErrorsByUploadId", ex);
            }
            return ds;
        }
        #endregion Get Data Operations

    }
}