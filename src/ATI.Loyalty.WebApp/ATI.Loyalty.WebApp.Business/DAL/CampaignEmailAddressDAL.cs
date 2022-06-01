using Entity;
using ATI.Loyalty.WebApp.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS.DAL
{
    public class CampaignEmailAddressDAL
    {
        static List<CampaignEmailAddress> lstEmailAddress = new List<CampaignEmailAddress>();
        //for 
        public static List<CampaignEmailAddress> GetAllEmailAddress(bool? status,string search)
        {
            List<CampaignEmailAddress> objEmailAddress = new List<CampaignEmailAddress>();
            try
            {
                if (string.IsNullOrEmpty(search))
                {
                    if(status != null)
                    {
                        objEmailAddress = lstEmailAddress.ToList();//to get All the record
                    }
                    else
                    {
                        objEmailAddress = lstEmailAddress.Where(x => x.IsActive == status).ToList();//to get all the record on the basic of active or inactive status
                    }
                    
                }
                else
                {
                    objEmailAddress = lstEmailAddress.Where(x => x.IsActive == status && x.DisplayName == search).ToList();
                }
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllEmailAddress", "CampaignEmailAddressDAL", ex.Message);
            }
            return lstEmailAddress;
        }
        //for DropDown
        public static List<CampaignEmailAddress> GetEmailAddress()
        {
            List<CampaignEmailAddress> objEmailAddress = new List<CampaignEmailAddress>();
            try
            {
                objEmailAddress = lstEmailAddress.Where(x => x.IsActive == true).ToList();//get all active status the record
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEmailAddress", "CampaignEmailAddressDAL", ex.Message);
            }
            return objEmailAddress;
        }

        public static long InsertEmailAddress(CampaignEmailAddress objCampaignEmailAddress)
        {
            long result = 0;
            try
            {
                objCampaignEmailAddress.CreatedBy = "lmetest";
                objCampaignEmailAddress.CreatedDate = DateTime.Now;
                lstEmailAddress.Add(objCampaignEmailAddress);
                result = 1;
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertCampaignEmailAddress", "CampaignEmailAddressDAL", ex.Message);
                result = 0;
            }
            return result;
        }

        public static long UpdateEmailAddress(CampaignEmailAddress objCampaignEmailAddress)
        {
            long result = 0;
            try
            {
                int index = lstEmailAddress.IndexOf(objCampaignEmailAddress);
                lstEmailAddress[index].EmailAddressId = objCampaignEmailAddress.EmailAddressId;
                lstEmailAddress[index].EmailAddress = objCampaignEmailAddress.EmailAddress;
                lstEmailAddress[index].DisplayName = objCampaignEmailAddress.DisplayName;
                lstEmailAddress[index].UpdatedBy = "lmetest";
                lstEmailAddress[index].UpdatedDate = DateTime.Now;
                var list = lstEmailAddress.ToList();
                result = 1;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateCampaignEmailAddress", "CampaignEmailAddressDAL", ex.Message);
            }
            return result;
        }

    }
}
