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
    public class HostTypeDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        ///     Initializes a new instance of this class.
        /// </summary>
        public HostTypeDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region CRUD Operations
        public DataSet GetActiveHostTypes()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_HostType_GetActive");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostTypeDAL", "GetActiveHostTypes", ex);
            }
            return ds;
        }

        public long HostType_Insert(string hostTypeName, long maximumPlayers, long hostsPerProperty, long hostsInTheUniverse, string createdBy)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_HostType_Insert");
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, hostTypeName);
            _db.AddInParameter(dbCommand, "@MaximumPlayers", DbType.Int64, maximumPlayers);
            _db.AddInParameter(dbCommand, "@HostsPerProperty", DbType.Int64, hostsPerProperty);
            _db.AddInParameter(dbCommand, "@HostsInTheUniverse", DbType.Int64, hostsInTheUniverse);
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
                _logger.InsertLog("HostLocationDAL", "HostType_Insert", ex);
                saved = 0;
            }
            return saved;
        }

        public long HostType_Update(long id,string hostTypeName, long maximumPlayers, long hostsPerProperty, long hostsInTheUniverse, string updatedBy)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_HostType_Update");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, id);
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, hostTypeName);
            _db.AddInParameter(dbCommand, "@MaximumPlayers", DbType.Int64, maximumPlayers);
            _db.AddInParameter(dbCommand, "@HostsPerProperty", DbType.Int64, hostsPerProperty);
            _db.AddInParameter(dbCommand, "@HostsInTheUniverse", DbType.Int64, hostsInTheUniverse);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, updatedBy);
            _db.AddInParameter(dbCommand, "@Active", DbType.AnsiString, true);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostLocationDAL", "HostType_Update", ex);
                saved = 0;
            }
            return saved;
        }

        public long HostType_Delete(long Id)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_HostType_Delete");
            _db.AddInParameter(dbCommand, "@ID", DbType.AnsiString, Id);
         
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
               
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostLocationDAL", "HostType_Delete", ex);
                saved = 0;
            }
            return saved;
        }

        #endregion CRUD Operations
    }
}
