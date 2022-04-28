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
    public class PlayerInterestDAL
    {
        public readonly Database _db;
        public readonly LogDAL _logger;

        public PlayerInterestDAL()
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
                _logger.InsertLog("PlayerInterestDAL", "Interest_InsAndUpdate", ex);
                saved = 0;
            }
            return saved;
        }

        public DataSet GetAllPlayerInterest(long playerID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Interest_GetSelected");
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerInterestDAL", "GetAllPlayerInterest", ex.Message);
            }
            return ds;
        }

        public DataSet GetAllInterest(long playerID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Interest_GetUnSelected");
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerInterestDAL", "GetAllInterest", ex.Message);
            }
            return ds;
        }


    }
}
