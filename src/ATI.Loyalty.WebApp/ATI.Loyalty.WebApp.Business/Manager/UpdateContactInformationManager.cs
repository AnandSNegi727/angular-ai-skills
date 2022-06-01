using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using BUSINESS.Interface;
using Entity;

namespace ATI.Loyalty.WebApp.Business
{
    public class UpdateContactInformationManager
    {
        UpdateContactInformationDAL _Dal = new UpdateContactInformationDAL();

        #region  UpdateContactInformation

        //public DataSet GetCompDetails(int playerID, string user)
        //{
        //    return CompDAL.GetCompDetails(playerID, user);
        //}
        #endregion

        #region SMS
        public long UpdateContactInfoSMS(ContactSMS ContactSMS)
        {
            return UpdateContactInformationDAL.UpdateContactInfoSMS(ContactSMS);
        }
        public long InsertContactInfoSMS(ContactSMS ContactSMS)
        {
            return UpdateContactInformationDAL.InsertContactInfoSMS(ContactSMS);
        }
        #endregion
        #region Social
        public long UpdateContactInfoSocial(ContactSocial ContactSocial)
        {
            return UpdateContactInformationDAL.UpdateContactInfoSocial(ContactSocial);
        }

        public long InsertContactInfoSocial(ContactSocial ContactSocial)
        {
            return UpdateContactInformationDAL.InsertContactInfoSocial(ContactSocial);
        }
        #endregion
    }
}
