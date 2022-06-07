using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Business.Utilities;
using DAL = BUSINESS.DAL;
using System.Globalization;

namespace ATI.Loyalty.WebApp.UserControls.Filters
{
    public partial class uc_SingleDate : System.Web.UI.UserControl, IReportUserControl
    {
        public ReportFilter FilterInfo { get; set; }

        public void Bind(object dataSource, string dataTextField, string dataValueField)
        {

        }
        
        public string GetQueryString()
        {
            string toDate = string.Empty;
            string fromDate = string.Empty;
            string returnDate = string.Empty;

			if (FilterInfo.Attributes.ContainsKey(ReportAttribute.DefaultValue) && !FilterInfo.Attributes.ContainsKey(ReportAttribute.IsGaming))
			{
				var localPropDateTime = DateTime.Parse(ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyCurrentDateTimeOffset(Convert.ToInt64(Session["DefaultProp"])).ToString());
				toDate = localPropDateTime.ToString("MM/dd/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture);
				returnDate = $"&{(string)GetLocalResourceObject("lblToDate")}{Server.UrlEncode(toDate)}";
			}
			else if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsGaming) 
				&& FilterInfo.Attributes.ContainsKey(ReportAttribute.DefaultValue)
				&& Int64.TryParse(FilterInfo.Attributes[ReportAttribute.DefaultValue], out long defaultVal))
			{
				DateTimeOffset dto = DateTimeOffset.Now.AddDays(-1);
				string defaultValue = FilterInfo.Attributes[ReportAttribute.DefaultValue].ToString();
				DateTime dateTimeOffesetGaming = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyGamingDate((Convert.ToInt64(Session["DefaultProp"])), dto); //datetimeoff.Substring(0, datetimeoff.Length - 3);
				toDate = dateTimeOffesetGaming.ToString();
				DateTime toDateGaming = Convert.ToDateTime(dateTimeOffesetGaming);
				fromDate = toDateGaming.AddDays(-defaultVal).ToString();
				returnDate = $"&{(string)GetLocalResourceObject("lblToDate")}{Server.UrlEncode(toDate)}&{(string)GetLocalResourceObject("lblFromDate")}{Server.UrlEncode(fromDate)}";
			}
			else if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsGaming) 
				&& FilterInfo.Attributes.ContainsKey(ReportAttribute.DefaultValue) 
				&& FilterInfo.Attributes[ReportAttribute.DefaultValue].Equals("CurrentGamingDate", StringComparison.InvariantCultureIgnoreCase))
			{
				var localPropGamingDate = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyGamingDate(Convert.ToInt64(Session["DefaultProp"]), DateTimeOffset.Now);
				toDate = localPropGamingDate.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
				returnDate = $"&{(string)GetLocalResourceObject("lblToDate")}{Server.UrlEncode(toDate)}";
			}
            
            return returnDate;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsVisible) && !Convert.ToBoolean(FilterInfo.Attributes[ReportAttribute.IsVisible]))
            {
                divEndDate.Visible = false;

            }
        }
    }
}