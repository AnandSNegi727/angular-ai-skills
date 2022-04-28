using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.Business
{
    public class DashboardPlayPlusDAL
    {
        #region GetPlayPlusByPlayerID
        public static DataSet GetPlayPlusTransaction(long PlayerID)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[PPC].[PP_X_Transaction_GetByPlayerID]");
                db.AddInParameter(dbCommand, "PlayerID", DbType.Int64, PlayerID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayPlusTransaction", "DashboardPlayPlusDAL", ex.Message);
            }

            return ds;

        }
        #endregion


        public static DataSet GetPlayPlusDetail(long PlayerID)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[HPY].[PP_PL_PayPlus_GetByPlayerID]");
                db.AddInParameter(dbCommand, "PlayerID", DbType.Int64, PlayerID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayPlusDetail", "DashboardPlayPlusDAL", ex.Message);
            }

            return ds;

        }

        public static int CheckPlayPlusFlag(long PlayerID)
        {
            int res = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[HPY].[PP_PL_PayPlusFlag_GetByPlayerID]");
                db.AddInParameter(dbCommand, "PlayerID", DbType.Int64, PlayerID);
                res = Convert.ToInt32(db.ExecuteScalar(dbCommand));

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayPlusDetail", "DashboardPlayPlusDAL", ex.Message);
            }

            return res;
        }
    }
}
