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
    public class PrefrenceCategoryDAL
    {
        public readonly Database _db;
        public readonly LogDAL _logger;

        public PrefrenceCategoryDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        public long Insert_PreferenceCategory(PreferenceCategoryEntity entity)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_PreferenceCategory_Insert");         
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, entity.Name);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
            _db.AddInParameter(dbCommand, "@PropertyID", DbType.AnsiString, entity.PropertyIDList);
            _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, entity.CreatedBy);
            _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, entity.CreatedDate);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, DBNull.Value);
            _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DBNull.Value);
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
                _logger.InsertLog("PreferenceCategoryDAL", "Insert_PreferenceCategory", ex);
                saved = 0;
            }
            return saved;
        }
        public long Update_PreferenceCategory(PreferenceCategoryEntity entity)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_PreferenceCategory_Update");
            _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DBNull.Value);
            _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, entity.UpdatedDate);
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, entity.ID);
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, entity.Name);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
            _db.AddInParameter(dbCommand, "@PropertyID", DbType.AnsiString, entity.PropertyIDList);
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
                _logger.InsertLog("PreferenceCategoryDAL", "Update_PrefrenceCategory", ex);
                saved = 0;
            }
            return saved;
        }

        public DataSet GetAllPreferenceCategory()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PreferenceCategory_GetAll");               
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, null);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, null);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, null);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PreferenceCategoryDAL", "GetAllPreferenceCategory", ex.Message);
            }
            return ds;
        }

        public DataSet GetAllPreferenceCategory(long? ID = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PreferenceCategory_GetAll");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, null);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, null);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PreferenceCategoryDAL", "GetAllPreferenceCategory", ex.Message);
            }
            return ds;
        }

        public DataSet GetAllPreferenceCategory(string Name, bool? Active)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PreferenceCategory_GetAll");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, null);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, Name);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Active);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PreferenceCategoryDAL", "GetAllPreferenceCategory", ex.Message);
            }
            return ds;
        }

        public DataSet GetAllPreferenceCategoryProperty(long? ID = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PreferenceCategoryProperty_GetAll");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PreferenceCategoryDAL", "GetAllPreferenceCategoryProperty", ex.Message);
            }
            return ds;
        }
    }
}
