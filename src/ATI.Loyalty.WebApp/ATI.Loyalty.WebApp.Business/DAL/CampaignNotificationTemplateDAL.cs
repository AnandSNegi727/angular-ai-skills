using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace BUSINESS.DAL
{
    public class CampaignNotificationTemplateDAL
    {
        #region Begin Region for Variables, Properties & Objects Declaration
        private readonly Database _db;
        readonly LogDAL _logger;
        #endregion End Region for Varaiable Declaration

        public CampaignNotificationTemplateDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            _db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            _logger = new LogDAL();
        }

        #region Begin Region for GetNotificationTemplate based on Notification Type
        public DataSet GetNotificationTemplate(long? id, string NotificationType)
        {
            CampaignNotificationTemplate objEmailTemplate = new CampaignNotificationTemplate();
            var ds = new DataSet();

            DbCommand dbCommand = _db.GetStoredProcCommand("OFR.USP_UC_X_CampaignNotificationTemplate_Get");
            if (id != 0)
            {
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, id);
            }
            _db.AddInParameter(dbCommand, "@NotificationType", DbType.AnsiString, NotificationType);
            try
            {
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEmailTemplate", "CampaignEmailTemplateDAL", ex.Message);
            }


            return ds;
        }
        #endregion

        #region Begin Region for Insert Update Notification Template
        public long InsUpsNotificationTemplate(CampaignNotificationTemplate objNotificationTemplate)
        {
            long result = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("OFR.USP_UC_X_CampaignNotificationTemplate_InsUpd");
                if (objNotificationTemplate.ID != 0)
                {
                    //for update
                    _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, objNotificationTemplate.UpdatedBy);
                }
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, objNotificationTemplate.ID);
                _db.AddInParameter(dbCommand, "@Template", DbType.AnsiString, objNotificationTemplate.Template);
                _db.AddInParameter(dbCommand, "@NotificationType", DbType.AnsiString, objNotificationTemplate.NotificationType);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, objNotificationTemplate.CreatedBy);
                result = Convert.ToInt64(_db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsUpsTemplate", "CampaignEmailTemplateDAL", ex.Message);
            }
            return result;
        }
        #endregion End Region for Insert Update Notification Template

        #region LetterTemplateToken
        public List<LetterTemplateToken> GetEmailNotificationTemplateToken()
        {
            var objReturn = new List<LetterTemplateToken>();
            DbCommand dbCommand = _db.GetStoredProcCommand("[OFR].[USP_UC_X_CampaignNotificationToken_Get]");

            try
            {
                using (IDataReader dataReader = _db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new LetterTemplateToken
                        {
                            ID = DataParser.GetSafeLong(dataReader, "ID", 0),
                            Token = DataParser.GetSafeString(dataReader, "Token", string.Empty),
                            Sample = DataParser.GetSafeString(dataReader, "Sample", string.Empty),
                        };
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetLetterTemplateToken", "LetterTemplateDAL", ex.Message);
            }
            return objReturn;
        }
        #endregion

    }
}