using Entity;
using ATI.Loyalty.WebApp.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS.DAL
{
    public class CampaignEmailTemplateDAL
    {
        static List<CampaignEmailTemplate> lstEmailTemplate = new List<CampaignEmailTemplate>();
        //
        public static CampaignEmailTemplate GetEmailTemplate(string templateType)
        {
            CampaignEmailTemplate objEmailTemplate = new CampaignEmailTemplate();
            try
            {
                objEmailTemplate = lstEmailTemplate.Where(x => x.TemplateType == templateType).FirstOrDefault();
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEmailTemplate", "CampaignEmailTemplateDAL", ex.Message);
            }
            return objEmailTemplate;
        }
        public static long InsUpsTemplate(CampaignEmailTemplate objEmailTemplate)
        {
            long result = 0;
            try
            {
                var TemplateData = lstEmailTemplate.Where(x => x.TemplateType == objEmailTemplate.TemplateType && x.IsActive == true).ToList();
                if (TemplateData.Any())
                {
                    int index = lstEmailTemplate.IndexOf(objEmailTemplate);
                    lstEmailTemplate[index].MailTemplate = objEmailTemplate.MailTemplate;
                    lstEmailTemplate[index].Tokens = objEmailTemplate.Tokens;
                }
                else
                {
                    lstEmailTemplate.Add(objEmailTemplate);
                }
                result =1;
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsUpsTemplate", "CampaignEmailTemplateDAL", ex.Message);
            }
            return result;
        }
    }
}
