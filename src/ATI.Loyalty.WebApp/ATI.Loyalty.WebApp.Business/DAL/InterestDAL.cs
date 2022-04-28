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
    public class InterestDAL
    {
        public readonly Database _db;
        public readonly LogDAL _logger;

        public InterestDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }

        public long Interest_InsAndUpdate(long playerID, string interestList, string updatedBy)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_PL_Interest_InsAndUpdate");
            _db.AddInParameter(dbCommand, "@playerID", DbType.Int64, playerID);
            _db.AddInParameter(dbCommand, "@interestList", DbType.AnsiString, interestList);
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
                _logger.InsertLog("InterestDAL", "Interest_InsAndUpdate", ex);
                saved = 0;
            }
            return saved;
        }

      
        public long Insert_Interest(InterestEntity entity)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_Interest_Insert");
            _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, entity.CreatedDate);
            _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DBNull.Value);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
            _db.AddInParameter(dbCommand, "@InterestCategoryID", DbType.Int64, entity.InterestCategoryID);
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
                _logger.InsertLog("InterestDAL", "Insert_Interest", ex);
                saved = 0;
            }
            return saved;
        }

        public long Update_Interest(InterestEntity entity)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_Interest_Update");
            _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DBNull.Value);
            _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, entity.UpdatedDate);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, entity.ID);
            _db.AddInParameter(dbCommand, "@InterestCategoryID", DbType.Int64, entity.InterestCategoryID);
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
                _logger.InsertLog("InterestDAL", "Update_Interest", ex);
                saved = 0;
            }
            return saved;
        }

        public DataSet GetAllInterest()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Interest_GetAll");
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DBNull.Value);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DBNull.Value);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, DBNull.Value);
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, DBNull.Value);
                _db.AddInParameter(dbCommand, "@InterestCategoryID", DbType.Int64, DBNull.Value);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, DBNull.Value);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, DBNull.Value);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, DBNull.Value);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InterestDAL", "GetAllInterest", ex.Message);
            }
            return ds;
        }

        public DataSet GetAllInterest(long? ID = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Interest_GetAll");
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DBNull.Value);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DBNull.Value);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, DBNull.Value);
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                _db.AddInParameter(dbCommand, "@InterestCategoryID", DbType.Int64, DBNull.Value);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, DBNull.Value);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, DBNull.Value);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, DBNull.Value);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InterestDAL", "GetAllInterest", ex.Message);
            }
            return ds;
        }

        public DataSet GetAllInterest(string Name)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Interest_GetAll");
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DBNull.Value);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DBNull.Value);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, DBNull.Value);
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, DBNull.Value);
                _db.AddInParameter(dbCommand, "@InterestCategoryID", DbType.Int64, DBNull.Value);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, Name);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, DBNull.Value);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, DBNull.Value);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InterestDAL", "GetAllInterest", ex.Message);
            }
            return ds;
        }

        public long Delete_Interest(long ID)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_Interest_Delete");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
           
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                
            }
            catch (Exception ex)
            {
                _logger.InsertLog("InterestDAL", "Insert_Interest", ex);
                saved = 0;
            }
            return saved;
        }

       



    }
}
