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
    public class PropertyDAPPlanDAL
    {
        public readonly Database _db;
        public readonly LogDAL _logger;

        public PropertyDAPPlanDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        public DataSet GetAllPropertyDAPPlanCategory(long? ID = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PropertyDAPPlanCategory_GetAll");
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
                ErrorLoggerDAL.ErrorLog("PropertyDAPPlanDAL", "GetAllPropertyDAPPlanCategory", ex.Message);
            }
            return ds;
        }

        public long PropertyDAPPlan_Insert(PropertyDAPPlanEntity obj)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            long saved = 0;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_StatusCode_Insert");
                _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, obj.PropertyID);
                _db.AddInParameter(dbCommand, "@StatusCode", DbType.AnsiString, obj.StatusCode);
                _db.AddInParameter(dbCommand, "@DaysValid", DbType.Int32, obj.DaysValid);
                _db.AddInParameter(dbCommand, "@Priority", DbType.Int32, obj.Priority);
                _db.AddInParameter(dbCommand, "@StatusCodeDesc", DbType.AnsiString, obj.StatusCodeDesc);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, obj.CreatedBy);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, obj.Active);
                _db.AddInParameter(dbCommand, "@IsLocalExclusion", DbType.Boolean, obj.IsLocalExclusion);
                var objResult = _db.ExecuteScalar(dbCommand);
                if (objResult != null)
                {
                    saved = (long)objResult;
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PropertyDAPPlanDAL", "usp_UC_X_StatusCode_Insert", ex);
                saved = 0;
            }
            return saved;
        }

        public long PropertyDAPPlan_Update(PropertyDAPPlanEntity obj)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            long saved = 0;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_StatusCode_Update");
                _db.AddInParameter(dbCommand, "@StatusCodeId", DbType.Int64, obj.StatusCodeId);
                _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, obj.PropertyID);
                _db.AddInParameter(dbCommand, "@StatusCode", DbType.AnsiString, obj.StatusCode);
                _db.AddInParameter(dbCommand, "@DaysValid", DbType.Int32, obj.DaysValid);
                _db.AddInParameter(dbCommand, "@Priority", DbType.Int32, obj.Priority);
                _db.AddInParameter(dbCommand, "@StatusCodeDesc", DbType.AnsiString, obj.StatusCodeDesc);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, obj.UpdatedBy);
                _db.AddInParameter(dbCommand, "@IsLocalExclusion", DbType.Boolean, obj.IsLocalExclusion);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, obj.Active);
                var objResult = _db.ExecuteScalar(dbCommand);
                if (objResult != null)
                {
                    saved = (long)objResult;
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PropertyDAPPlanDAL", "usp_UC_X_StatusCode_Update", ex);
                saved = 0;
            }
            return saved;
        }

        public DataSet PropertyDAPPlan_Get(PropertyDAPPlanEntity obj,long? PlayerID = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_StatusCode_GetAll");
                if (obj.StatusCodeId > 0)
                    _db.AddInParameter(dbCommand, "@StatusCodeId", DbType.Int64, obj.StatusCodeId);
                if (obj.PropertyID > 0)
                    _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, obj.PropertyID);
                if (PlayerID != null && PlayerID > 0)
                    _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);

                _db.AddInParameter(dbCommand, "@StatusCodeDesc", DbType.AnsiString, obj.StatusCodeDesc);
                _db.AddInParameter(dbCommand, "@IsLocalExclusion", DbType.Boolean, obj.IsLocalExclusion);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, obj.Active);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PropertyDAPPlanDAL", "GetAllPropertyDAPPlanCategory", ex.Message);
            }
            return ds;
        }

        public DataSet GetPropertyDAPbyPlayerID(long playerId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_GetPropertyDap");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertyDAPbyPlayerID", "PropertyDAL", ex.Message);
            }

            return ds;

        }

        public  List<PropertyDAPPlanEntity> GetAllStatusCodeList()
        {
            var result = new List<PropertyDAPPlanEntity>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_StatusCode_GetListAll]");
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new PropertyDAPPlanEntity
                        {
                            StatusCodeDesc = DataParser.GetSafeString(reader, "StatusCodeDesc", string.Empty),
                            StatusCodeId = DataParser.GetSafeLong(reader, "StatusCodeId", 0),
                            StatusCode = DataParser.GetSafeString(reader, "StatusCode", string.Empty),
                            PropertyID = DataParser.GetSafeLong(reader, "PropertyID", 0),
                        };
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PropertyDAPPlanDAL", "GetAllStatusCodeList", ex.Message);
            }
            return result;
        }


    }
}
