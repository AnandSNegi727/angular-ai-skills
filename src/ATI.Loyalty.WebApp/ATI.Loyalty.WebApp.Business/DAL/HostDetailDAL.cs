using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web.Configuration;
using Entity;
using ATI.Loyalty.Common.Authentication;
using HA.Flex.DAL;
using HA.HALo.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    /// <summary>
    /// CRUD Operation for Host Details and Association
    /// </summary>
    public class HostDetailDAL
    {
        #region Variables, Properties & Objects
        private readonly Database _db;
        private readonly LogDAL _logger;
        protected const int _batchSize = 100000;
        #endregion

        #region Constructor

        /// <summary>
        /// Creating Database object and Error Logger Object
        /// </summary>
        public HostDetailDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }

        #endregion

        #region Host Detail
        #region Get Data Operations
        public List<HostEntity> GetHost(ApplicationEnum.ListFilter listFilter, Int64? LocationID, bool? pullforView)
        {
            var list = new List<HostEntity>();
            DbCommand dbCommand = null;
            if (listFilter.ToString() == "Active")
                dbCommand = _db.GetStoredProcCommand("usp_UC_H_Host_GetActive");
            if (listFilter.ToString() == "Inactive")
                dbCommand = _db.GetStoredProcCommand("USP_UC_H_Host_GetInactive");
            try
            {
                _db.AddInParameter(dbCommand, "@LocationID", DbType.Int64, LocationID);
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
                            Photo = DataParser.GetSafeBytes(reader, "Photo", null),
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

                //if (pullforView)
                //{
                //    list.ForEach(x =>
                //    {                       
                //        x.HostTypeName = Convert.ToString(GetHostTypeInfo(x.HostTypeID).Tables[0].Rows[0]["Name"]);
                //    });
                //}
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostDetailDAL", "GetHostDetailList", ex);
            }

            return list;
        }

        public HostEntity GetHostDetailByhostId(Int64 hostID, bool? pullforView)
        {
            var list = new HostEntity();
            DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_H_Host_GetAll");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, hostID);
            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        list = new HostEntity
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            FirstName = DataParser.GetSafeString(reader, "FirstName", String.Empty),
                            MiddleName = DataParser.GetSafeString(reader, "MiddleName", String.Empty),
                            LastName = DataParser.GetSafeString(reader, "LastName", String.Empty),
                            Description = DataParser.GetSafeString(reader, "Description", string.Empty),
                            HostTypeID = DataParser.GetSafeLong(reader, "HostTypeID", 0),
                            Photo = DataParser.GetSafeBytes(reader, "Photo", null),
                            URL = DataParser.GetSafeString(reader, "URL", string.Empty),
                            OfficeTelephone = DataParser.GetSafeString(reader, "OfficeTelephone", string.Empty),
                            MobileTelephone = DataParser.GetSafeString(reader, "MobileTelephone", string.Empty),
                            ExternalID1 = DataParser.GetSafeString(reader, "ExternalID1", string.Empty),
                            ExternalID2 = DataParser.GetSafeString(reader, "ExternalID2", string.Empty),
                            Email = DataParser.GetSafeString(reader, "Email", string.Empty),
                            Active = DataParser.GetSafeBool(reader, "Active", false),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.Now),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now),
                            HostFullName = DataParser.GetSafeString(reader, "FirstName", String.Empty) + " " + DataParser.GetSafeString(reader, "LastName", String.Empty),
                            Extension = DataParser.GetSafeString(reader, "OfficeTelephoneExtension", string.Empty),
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostDetailDAL", "GetHostDetailList", ex);
            }

            return list;
        }

        public DataSet GetUniqueHostLocation()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_H_HostLocation_GetUnique");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostDetailDAL", "GetUniqueHostLocation", ex);
            }
            return ds;
        }

        public DataSet GetHostsByPlayerId(long playerId)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_PL_PlayerHost_GetByPlayerID");
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostDetailDAL", "GetHostsByPlayerId", ex);
            }
            return ds;
        }

        #endregion

        #region Insert/Update/Delete Operations

        /// <summary>
        /// Insert Host Detail
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public long InsertHostDetail(HostEntity entity)
        {
            long saved = 1;

            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_Host_Insert");
            _db.AddInParameter(dbCommand, "@FirstName", DbType.AnsiString, entity.FirstName);
            _db.AddInParameter(dbCommand, "@MiddleName", DbType.AnsiString, entity.MiddleName);
            _db.AddInParameter(dbCommand, "@LastName", DbType.AnsiString, entity.LastName);
            _db.AddInParameter(dbCommand, "@HostTypeID", DbType.Int64, entity.HostTypeID);
            _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, entity.Description);
            _db.AddInParameter(dbCommand, "@Photo", DbType.Binary, entity.Photo);
            _db.AddInParameter(dbCommand, "@URL", DbType.AnsiString, entity.URL);
            _db.AddInParameter(dbCommand, "@OfficeTelephone", DbType.AnsiString, entity.OfficeTelephone);
            _db.AddInParameter(dbCommand, "@MobileTelephone", DbType.AnsiString, entity.MobileTelephone);
            _db.AddInParameter(dbCommand, "@Email", DbType.AnsiString, entity.Email);
            _db.AddInParameter(dbCommand, "@ExternalID1", DbType.AnsiString, entity.ExternalID1);
            _db.AddInParameter(dbCommand, "@ExternalID2", DbType.AnsiString, entity.ExternalID2);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
            _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, entity.CreatedBy);
            _db.AddInParameter(dbCommand, "@OfficeExtension", DbType.AnsiString, entity.Extension);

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
                _logger.InsertLog("HostDetailDAL", "InsertHostDetail", ex);
                saved = 0;
            }

            return saved;
        }

        /// <summary>
        /// Update Host Detail
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public long UpdateHostDetail(HostEntity entity)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_Host_Update");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, entity.ID);
            _db.AddInParameter(dbCommand, "@FirstName", DbType.AnsiString, entity.FirstName);
            _db.AddInParameter(dbCommand, "@MiddleName", DbType.AnsiString, entity.MiddleName);
            _db.AddInParameter(dbCommand, "@LastName", DbType.AnsiString, entity.LastName);
            _db.AddInParameter(dbCommand, "@HostTypeID", DbType.Int64, entity.HostTypeID);
            _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, entity.Description);
            _db.AddInParameter(dbCommand, "@Photo", DbType.Binary, entity.Photo);
            _db.AddInParameter(dbCommand, "@URL", DbType.AnsiString, entity.URL);
            _db.AddInParameter(dbCommand, "@OfficeTelephone", DbType.AnsiString, entity.OfficeTelephone);
            _db.AddInParameter(dbCommand, "@MobileTelephone", DbType.AnsiString, entity.MobileTelephone);
            _db.AddInParameter(dbCommand, "@ExternalID1", DbType.AnsiString, entity.ExternalID1);
            _db.AddInParameter(dbCommand, "@ExternalID2", DbType.AnsiString, entity.ExternalID2);
            _db.AddInParameter(dbCommand, "@Email", DbType.AnsiString, entity.Email);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, entity.UpdatedBy);
            _db.AddInParameter(dbCommand, "@OfficeExtension", DbType.AnsiString, entity.Extension);

            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostDetailDAL", "UpdateHostDetail", ex);
                saved = 0;
            }

            return saved;
        }

        /// <summary>
        /// Update Host Photo
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public long UpdateHostPhoto(HostEntity entity)
        {
            long saved = 1;

            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_Host_SetPhoto");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, entity.ID);
            _db.AddInParameter(dbCommand, "@Photo", DbType.Binary, entity.Photo);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, entity.UpdatedBy);

            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostDetailDAL", "UpdateHostPhoto", ex);
                saved = 0;
            }
            return saved;
        }

        /// <summary>
        /// Delete Host Detail
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public long DeleteHostDetail(HostEntity entity)
        {
            long saved = 1;

            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_Host_Delete");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, entity.ID);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, entity.UpdatedBy);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostDetailDAL", "DeleteHostDetail", ex);
                saved = 0;
            }
            return saved;
        }
        #endregion
        #endregion

        #region Host Location Association
        public long SetHostLocation(long hostID, string LocationList, string updatedBy)
        {

            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_H_HostLocation_AddOrUpdate");
            _db.AddInParameter(dbCommand, "@hostID", DbType.Int64, hostID);
            _db.AddInParameter(dbCommand, "@LocationList", DbType.AnsiString, LocationList);
            _db.AddInParameter(dbCommand, "@updatedBy", DbType.AnsiString, updatedBy);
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
                _logger.InsertLog("HostDetailDAL", "SetHostLocation", ex);
                saved = 0;
            }
            return saved;
        }

        public List<ListEntity> GetAssignedHostLocation(long hostID)
        {
            var list = new List<ListEntity>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_H_HostLocation_GetAssigned");
                _db.AddInParameter(dbCommand, "@hostID", DbType.Int64, hostID);
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new ListEntity
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            Name = DataParser.GetSafeString(reader, "Name", String.Empty),
                        };
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostDetailDAL", "GetAssignedHostLocation", ex);
            }
            return list;
        }

        public List<ListEntity> GetUnAssignedHostLocation(long hostID)
        {
            var list = new List<ListEntity>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_H_HostLocation_GetUnassigned");
                _db.AddInParameter(dbCommand, "@hostID", DbType.Int64, hostID);
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new ListEntity
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            Name = DataParser.GetSafeString(reader, "Name", String.Empty),
                        };
                        list.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostDetailDAL", "GetUnAssignedHostLocation", ex);
            }
            return list;
        }

        #endregion

        #region Host Flag Association
        public long SetHostFlag(long hostID, string FlagList, string updatedBy)
        {

            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_H_HostFlag_AddOrUpdate");
            _db.AddInParameter(dbCommand, "@hostID", DbType.Int64, hostID);
            _db.AddInParameter(dbCommand, "@FlagList", DbType.AnsiString, FlagList);
            _db.AddInParameter(dbCommand, "@updatedBy", DbType.AnsiString, updatedBy);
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
                _logger.InsertLog("HostDetailDAL", "SetHostFlag", ex);
                saved = 0;
            }
            return saved;
        }

        public List<ListEntity> GetAssignedHostFlag(long hostID)
        {
            var list = new List<ListEntity>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_H_HostFlag_GetAssigned");
                _db.AddInParameter(dbCommand, "@hostID", DbType.Int64, hostID);
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new ListEntity
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            Name = DataParser.GetSafeString(reader, "Name", String.Empty),
                        };
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostDetailDAL", "GetAssignedHostFlag", ex);
            }
            return list;
        }

        public List<ListEntity> GetUnAssignedHostFlag(long hostID)
        {
            var list = new List<ListEntity>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_H_HostFlag_GetUnassigned");
                _db.AddInParameter(dbCommand, "@hostID", DbType.Int64, hostID);
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new ListEntity
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            Name = DataParser.GetSafeString(reader, "Name", String.Empty),
                        };
                        list.Add(data);
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostDetailDAL", "GetUnAssignedHostFlag", ex);
            }
            return list;
        }
        #endregion
    }
}