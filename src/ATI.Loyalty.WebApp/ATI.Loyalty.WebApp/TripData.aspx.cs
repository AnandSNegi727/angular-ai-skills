using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class TripData : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString != null
                && Request.QueryString["tripDataPointType"] != null
                && Char.TryParse(Request.QueryString["tripDataPointType"].ToString(), out char dataPointType))
            {
                ucTripDataPoints.TripDataPointType = dataPointType;
            }
        }
    }
}