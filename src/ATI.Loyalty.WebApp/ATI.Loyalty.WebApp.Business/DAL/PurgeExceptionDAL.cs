using System;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using ATI.Loyalty.WebApp.Entity;
using System.Data;

namespace ATI.Loyalty.WebApp.Business
{
   public class PurgeExceptionDAL
    {
        public DataSet InsertPurgeException(PurgeException objEntity)
        {           
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            var iret=new DataSet();
            dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_Purge_Insert]");
            try
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerId", DbType.AnsiString, objEntity.UniversalPlayerId);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);                
                iret= db.ExecuteDataSet(dbCommand);                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertPurgeException", "PurgeExceptionDAL", ex.Message);
                return iret;
            }
            return iret;
        }

        public DataSet DeletePurgeException(PurgeException objEntity)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            var iret = new DataSet();
            dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_Purge_Delete]");
            try
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerId", DbType.AnsiString, objEntity.UniversalPlayerId);                
                iret = db.ExecuteDataSet(dbCommand);             
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeletePurgeException", "PurgeExceptionDAL", ex.Message);              
            }
            return iret;
        }

        public DataSet GetAllPurgeException()
        {
            var ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_Purge_GetAll]");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetException", "FormDAL", ex.Message);
            }
            return ds;
        }
    }
}