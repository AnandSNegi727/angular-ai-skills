using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Manager
{
    public class CampaignNotificationManager
    {
        #region Begin Region for Campaign Notification Email
        public List<CampaignNotificationEmail> GetAllNotificationEmail(long? ID, bool? status, string search)
        {
            CampaignNotificationEmailDAL objCampaignNotificationEmailDAL = new CampaignNotificationEmailDAL();
            List<CampaignNotificationEmail> lstCampaignEmail = objCampaignNotificationEmailDAL.GetAllNotificationEmail(ID, status, search);
            return lstCampaignEmail;
        }

        public long InsertUpdateNotificationEmail(CampaignNotificationEmail objCampaignEmailAddress)
        {
            CampaignNotificationEmailDAL objCampaignNotificationEmailDAL = new CampaignNotificationEmailDAL();
            long result = objCampaignNotificationEmailDAL.InsertUpdateNotificationEmail(objCampaignEmailAddress);
            return result;
        }
        #endregion End Region for Campaign Notification Email


        #region Begin Region for Campaign Notification Template
        public DataSet GetNotificationTemplate(long? id, string NotificationType)
        {
            CampaignNotificationTemplateDAL objCampaignNotificationTemplateDAL = new CampaignNotificationTemplateDAL();
            var ds = objCampaignNotificationTemplateDAL.GetNotificationTemplate(id, NotificationType);
            return ds;
        }

        public long InsUpsNotificationTemplate(CampaignNotificationTemplate objNotificationTemplate)
        {
            CampaignNotificationTemplateDAL objCampaignNotificationTemplateDAL = new CampaignNotificationTemplateDAL();
            long result = objCampaignNotificationTemplateDAL.InsUpsNotificationTemplate(objNotificationTemplate);
            return result;
        }
        public List<LetterTemplateToken> GetEmailNotificationTemplateToken()
        {
            CampaignNotificationTemplateDAL objCampaignNotificationTemplateDAL = new CampaignNotificationTemplateDAL();
            List<LetterTemplateToken> lstToken = objCampaignNotificationTemplateDAL.GetEmailNotificationTemplateToken();
            return lstToken;
        }

        #endregion End Region for Campaign Notification Template


        #region Begin Region for Campaign Notification Type
        public DataSet GetNotificationType()
        {
            CampaignNotificationTypeDAL objCampaignNotificationTypeDAL = new CampaignNotificationTypeDAL();
            var ds = objCampaignNotificationTypeDAL.GetNotificationType();
            return ds;
        }

        public long InsUpsNotificationType(CampaignNotificationType objNotificationType)
        {
            CampaignNotificationTypeDAL objCampaignNotificationTypeDAL = new CampaignNotificationTypeDAL();
            long result = objCampaignNotificationTypeDAL.InsUpsNotificationType(objNotificationType);
            return result;
        }

        #endregion End Region for Campaign Notification Type
    }
}
