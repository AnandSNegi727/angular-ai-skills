using Entity;
using HA.Flex.DAL;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class CampaignNotificationEmailDAL
    {
        #region Begin Region for Variables, Properties & Objects declaration
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion End Region for Variable declaration

        public CampaignNotificationEmailDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }

        #region Begin Region for Get All Notification Email
        public List<CampaignNotificationEmail> GetAllNotificationEmail(long? ID, bool? status, string search)
        {
            List<CampaignNotificationEmail> objEmailAddress = new List<CampaignNotificationEmail>();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("OFR.USP_UC_X_CampaignNotificationEmail_Get");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, status);
                _db.AddInParameter(dbCommand, "@DisplayName", DbType.AnsiString, search);
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var _objData = new CampaignNotificationEmail
                        {
                            ID = DataParser.GetSafeLong(reader, "ID", 0),
                            DisplayName = DataParser.GetSafeString(reader, "DisplayName", string.Empty),
                            EmailAddress = DataParser.GetSafeString(reader, "EmailAddress", string.Empty),
                            Active = DataParser.GetSafeBool(reader, "Active", true),
                        };
                        objEmailAddress.Add(_objData);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("GetAllEmailAddress", "CampaignEmailAddressDAL", ex);
            }
            return objEmailAddress;
        }
        #endregion End Region for Get All Notification Email

        #region Begin Region for Insert Update Notification Email
        public long InsertUpdateNotificationEmail(CampaignNotificationEmail objCampaignEmailAddress)
        {
            long result = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("OFR.USP_UC_X_CampaignNotificationEmail_InsUpd");
                if (objCampaignEmailAddress.ID != 0)
                {
                    _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, objCampaignEmailAddress.UpdatedBy);
                }
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, objCampaignEmailAddress.ID);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objCampaignEmailAddress.Active);
                _db.AddInParameter(dbCommand, "@DisplayName", DbType.AnsiString, objCampaignEmailAddress.DisplayName);
                _db.AddInParameter(dbCommand, "@EmailAddress", DbType.AnsiString, objCampaignEmailAddress.EmailAddress);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, objCampaignEmailAddress.CreatedBy);
                result = Convert.ToInt64(_db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertCampaignEmailAddress", "CampaignEmailAddressDAL", ex.Message);
            }
            return result;
        }
        #endregion End Region for Insert Notification Email
    }
}
