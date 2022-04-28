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
    public class PlayerTypeDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        ///     Initializes a new instance of this class.
        /// </summary>
        public PlayerTypeDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region CRUD Operations
        public DataSet GetAllPlayerTypeDefinition()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PlayerTypeDefinition_GetActive");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerTypeDAL", "GetAllPlayerTypeDefinition", ex);
            }
            return ds;
        }

        public long PlayerType_Insert(string playerTypeName,  string createdBy)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_PlayerTypeDefinition_Insert");
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, playerTypeName);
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
                _logger.InsertLog("PlayerTypeDAL", "PlayerType_Insert", ex);
                saved = 0;
            }
            return saved;
        }

        public long PlayerType_Update(long Id,string playerTypeName, string updatedBy)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_PlayerTypeDefinition_Update");
            _db.AddInParameter(dbCommand, "@ID", DbType.AnsiString, Id);
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, playerTypeName);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, updatedBy);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
              
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerTypeDAL", "PlayerType_Update", ex);
                saved = 0;
            }
            return saved;
        }

        public long PlayerType_Delete(long Id)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_PlayerTypeDefinition_Delete");
            _db.AddInParameter(dbCommand, "@ID", DbType.AnsiString, Id);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerTypeDAL", "PlayerType_Delete", ex);
                saved = 0;
            }
            return saved;
        }

        #endregion CRUD Operations
    }
}
