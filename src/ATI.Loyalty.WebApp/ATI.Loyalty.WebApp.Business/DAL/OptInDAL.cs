using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using HA.Flex.DAL;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class OptInDAL
    {
        #region GetCurrentOptin

        public class currentoptin
        {
            public long OptInTypeID { get; set; }
            public string OptInTypeDesc { get; set; }
            public bool Active { get; set; }
        }

        public static List<currentoptin> GetCurrentOptin1(long playerID)
        {
            return new List<currentoptin>();
        }
        public static DataSet GetCurrentOptin(long playerID)
        {
            DataSet ds = new DataSet();

            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Optin_GetCurrent");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCurrentOptin", "CompDAL", ex.Message);
            }
            return ds;

        }

        public static int USP_UC_PL_RegistrationOptins_Insert(string UniversalPlayerID, int OptinTypeID, bool Flag)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("USP_UC_PL_RegistrationOptins_Insert");
            try
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalPlayerID);
                db.AddInParameter(dbCommand, "@OptinTypeID", DbType.Int32, OptinTypeID);
                db.AddInParameter(dbCommand, "@Flag", DbType.Boolean, Flag);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_RegistrationOptins_Insert", "OptInDAL", ex.Message);
                return 0;
            }
        }
        #endregion
    }
}
