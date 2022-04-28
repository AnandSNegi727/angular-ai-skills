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
    public class HostFlagDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        ///     Initializes a new instance of this class.
        /// </summary>
        public HostFlagDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region CRUD Operations
        public DataSet GetAllHostFlag()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_HostFlag_GetActive");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostFlagDAL", "GetAllHostFlag", ex);
            }
            return ds;
        }

        public long HostFlag_Insert(string hostFlagName, string createdBy)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_HostFlag_Insert");
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, hostFlagName);
            _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, createdBy);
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
                _logger.InsertLog("HostFlagDAL", "HostFlag_Insert", ex);
                saved = 0;
            }
            return saved;
        }

        public long HostFlag_Update(long Id, string hostFlagName, string updatedBy)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_HostFlag_Update");
            _db.AddInParameter(dbCommand, "@ID", DbType.AnsiString, Id);
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, hostFlagName);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, updatedBy);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostFlagDAL", "HostFlag_Update", ex);
                saved = 0;
            }
            return saved;
        }

        public long HostFlag_Delete(long Id)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_X_HostFlag_Delete");
            _db.AddInParameter(dbCommand, "@ID", DbType.AnsiString, Id);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);

            }
            catch (Exception ex)
            {
                _logger.InsertLog("HostFlagDAL", "HostFlag_Delete", ex);
                saved = 0;
            }
            return saved;
        }

        #endregion CRUD Operations
    }
}
