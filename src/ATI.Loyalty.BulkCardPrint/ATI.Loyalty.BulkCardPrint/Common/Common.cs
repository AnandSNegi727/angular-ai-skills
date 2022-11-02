using System;
using System.Configuration;

namespace BatchEnrollCardPrint.Common
{
    public class CommonMethod
    {
        public static string GetTierExpirationDate_OCP(bool canprint, string expirationdate)
        {
            string resultdate = string.Empty;
            string dateformat = ConfigurationManager.AppSettings["OCP_DATEFORMAT"]; ;
            string expdate_label = ConfigurationManager.AppSettings["OCP_DATELABEL"];
            if (string.IsNullOrWhiteSpace(dateformat)) { dateformat = "MM/dd/yy"; }

            DateTime expDate = string.IsNullOrEmpty(expirationdate) == true ? DateTime.MinValue : Convert.ToDateTime(expirationdate);
            if (canprint)
            {
                resultdate = expdate_label + (expDate == DateTime.MinValue ? "" : dateformat == "" ? expDate.ToString() : expDate.ToString(dateformat));
            }
            else
            {
                resultdate = "";
            }
            return resultdate;
        }
    }
}
