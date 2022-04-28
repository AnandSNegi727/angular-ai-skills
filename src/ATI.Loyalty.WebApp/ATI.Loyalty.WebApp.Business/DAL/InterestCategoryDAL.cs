using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.Configuration;
using Entity;
using ATI.Loyalty.Common.Authentication;
using HA.Flex.DAL;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class InterestCategoryDAL
    {
        public readonly Database _db;
        public readonly LogDAL _logger;

        public InterestCategoryDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        public long Insert_InterestCategory(InterestCategoryEntity entity)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_InterestCategory_Insert");
            _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, entity.CreatedDate);
            _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DBNull.Value);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, entity.Name);
            _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, entity.CreatedBy);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, DBNull.Value);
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
                _logger.InsertLog("InterestCategoryDAL", "Insert_InterestCategory", ex);
                saved = 0;
            }
            return saved;
        }
        public long Update_InterestCategory(InterestCategoryEntity entity)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_InterestCategory_Update");
            _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DBNull.Value);
            _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, entity.UpdatedDate);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, entity.ID);
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, entity.Name);
            _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, DBNull.Value);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, entity.UpdatedBy);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                //if (obj != null)
                //{
                //    saved = (long)obj;
                //}
            }
            catch (Exception ex)
            {
                _logger.InsertLog("InterestCategoryDAL", "Update_InterestCategory", ex);
                saved = 0;
            }
            return saved;
        }

        public DataSet GetAllInterestCategory()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_InterestCategory_GetAll");
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, null);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, null);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, null);
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, null);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, null);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, null);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, null);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InterestCategoryDAL", "GetAllInterestCategory", ex.Message);
            }
            return ds;
        }

        public DataSet GetAllInterestCategory(long? ID = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_InterestCategory_GetAll");
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DBNull.Value);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DBNull.Value);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, DBNull.Value);
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, DBNull.Value);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, DBNull.Value);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, DBNull.Value);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InterestCategoryDAL", "GetAllInterestCategory", ex.Message);
            }
            return ds;
        }

        public DataSet GetAllInterestCategory(string Name)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_InterestCategory_GetAll");
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DBNull.Value);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DBNull.Value);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, DBNull.Value);
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, DBNull.Value);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, Name);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, DBNull.Value);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, DBNull.Value);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InterestCategoryDAL", "GetAllInterestCategory", ex.Message);
            }
            return ds;
        }
    }
}
