using Entity;
using HA.Flex.DAL;
using ATI.Loyalty.Common.Shared;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Data;
using System.Data.Common;
namespace BUSINESS.DAL
{
    public class CampaignNotificationTypeDAL
    {
        #region Begin Region for Variables, Properties & Objects Declaration
        private readonly Database _db;
        readonly LogDAL _logger;
        #endregion End Region for Varaiable Declaration
        public CampaignNotificationTypeDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #region Begin Region for Get Notification Type
        public DataSet GetNotificationType()
        {
            CampaignNotificationType objEmailTemplate = new CampaignNotificationType();
            var ds = new DataSet();
            DbCommand dbCommand = _db.GetStoredProcCommand("OFR.USP_UC_X_CampaignNotificationType_Get");
            try
            {
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetNotificationType", "CampaignNotificationTypeDAL", ex.Message);
            }
            return ds;
        }
        #endregion

        #region Begin Region for Insert Update Notification Type
        public long InsUpsNotificationType(CampaignNotificationType objNotificationType)
        {
            long result = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("OFR.USP_UC_X_CampaignNotificationType_InsUpd");
                if (objNotificationType.ID != 0)
                {
                    //for update
                    _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, objNotificationType.UpdatedBy);
                }
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, objNotificationType.ID);
                _db.AddInParameter(dbCommand, "@NotificationType", DbType.AnsiString, objNotificationType.NotificationType);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, objNotificationType.CreatedBy);
                result = _db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsUpsNotificationType", "CampaignNotificationTypeDAL", ex.Message);
            }
            return result;
        }
        #endregion
    }
}
