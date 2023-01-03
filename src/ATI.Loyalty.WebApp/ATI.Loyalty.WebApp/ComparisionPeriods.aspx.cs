using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ComparisionPeriods : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                string TripPrdAttributeType = "0";
                if(Session["TripPrdAttributeType"] != null && !string.IsNullOrEmpty(Session["TripPrdAttributeType"].ToString()))
                {
                    TripPrdAttributeType = Session["TripPrdAttributeType"].ToString();
                }                
                ucComparisonPeriods.TripPrdAttributeType = char.Parse(TripPrdAttributeType);
                bool ShowPopertyRatingPanel = true;
                if(Session["ShowPopertyRatingPanel"] != null)
                {
                    ShowPopertyRatingPanel = Convert.ToBoolean(Session["ShowPopertyRatingPanel"]);
                }
                ucComparisonPeriods.ShowPropertyRatingPanel = ShowPopertyRatingPanel;
            }            
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}