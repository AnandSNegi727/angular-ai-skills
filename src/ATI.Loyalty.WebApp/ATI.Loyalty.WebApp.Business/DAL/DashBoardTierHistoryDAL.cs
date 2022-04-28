using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Reflection;
using BUSINESS.Interfaces;
using BUSINESS.Utitlity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace HA.HALo.WebApp.Business
{
    /// <summary>
    /// DashBoardTierHistoryDAL Class
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IDashboardTierHistoryDAL" />
    public class DashBoardTierHistoryDAL : IDashboardTierHistoryDAL
    {

        public List<TierHistory> GetTierHistory(long PlayerID)
        {
            List<TierHistory> lstTierHistry = new List<TierHistory>();
            _ = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("usp_getTierStatusHistory");
                if (PlayerID != 0)
                    db.AddInParameter(dbCommand, "PlayerID", DbType.Int64, PlayerID);
                DataSet dataSet = db.ExecuteDataSet(dbCommand);
                if (dataSet != null && dataSet.Tables.Count >= 1)
                {
                    lstTierHistry = ConversionHelper.ConvertDataTableToList<TierHistory>(dataSet.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return lstTierHistry;

        }

    }
    [Serializable]
    public class TierHistory
    {
        public long PlayerTierHistID { get; set; }
        public long PlayerId { get; set; }
        public string UniversalPlayerid { get; set; }
        public string FromTier { get; set; }
        public string ToTier { get; set; }
        public string DATE { get; set; }
        public string TransactionType { get; set; }
        public string CreatedBy { get; set; }
        public string TierReason { get; set; }
        public string TierLockType { get; set; }
        public string LockUntil { get; set; }
        public string Comments { get; set; }
    }
}
