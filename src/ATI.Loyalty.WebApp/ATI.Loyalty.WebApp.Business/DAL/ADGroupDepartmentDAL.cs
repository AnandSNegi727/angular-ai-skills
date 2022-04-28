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
    public class ADGroupDepartmentDAL
    {
        public readonly Database _db;
        public readonly LogDAL _logger;

        public ADGroupDepartmentDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        public DataSet GetADGroupDepartmentXref(String adGroupIds, String adGroupNames)
        {

            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ADGroupDepartmentXref_Get");
                _db.AddInParameter(dbCommand, "@ADGroupIds", DbType.AnsiString, adGroupIds);
                _db.AddInParameter(dbCommand, "@ADGroupNames", DbType.AnsiString, adGroupNames);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ConfigPrizeDetailDAL", "GetADGroupDepartmentXref", ex.Message);
            }
            return ds;
        }

        public DataSet GetAllDepartment()
        {

            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Department_GetAll");
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ADGroupDepartmentDAL", "GetAllDepartment", ex.Message);
            }
            return ds;
        }

        public long ADGroupDepartmentXref_InsAndUpdate(long groupID, string deptList, string updatedBy)
        {

            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_X_ADGroupDepartmentref_InsAndUpdate");
            _db.AddInParameter(dbCommand, "@ADGroupID", DbType.Int64, groupID);
            _db.AddInParameter(dbCommand, "@DepartmentList", DbType.AnsiString, deptList);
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
                _logger.InsertLog("ADGroupDepartmentDAL", "USP_UC_X_ADGroupDepartmentref_InsAndUpdate", ex);
                saved = 0;
            }
            return saved;
        }

        public DataSet GetAllDepartmentByADGroup(long groupID)
        {

            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ADGroupDepartmentXRef_GetAll");
                _db.AddInParameter(dbCommand, "@ADGroupID", DbType.Int64, groupID);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ADGroupDepartmentDAL", "GetAllDepartmentByADGroup", ex.Message);
            }
            return ds;
        }

    }
}
