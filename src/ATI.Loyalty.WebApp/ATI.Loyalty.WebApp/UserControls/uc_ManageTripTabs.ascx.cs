using HA.HALo.WebApp;
using HA.HALo.WebApp.CommonBase;
using HA.HALo.WebApp.UserControls;
using System;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_ManageTripTabs : BaseUserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                HighlightTab();
            }          
        }
        private void HighlightTab()
        {
            int? tabId = Request.QueryString["tab"] != null ? Convert.ToInt16(Request.QueryString["tab"].ToString()) : 0;
            btnTrip.CssClass = "nav-link";
            btnTripCriteria.CssClass = "nav-link";
            btnTripPropertyGroup.CssClass = "nav-link";
            btnTripStart.CssClass = "nav-link";
            btnTripType.CssClass = "nav-link";
            btnTripViews.CssClass = "nav-link";
            btnTripsDetailView.CssClass = "nav-link";
            switch (tabId)
            {
                case 1:
                    btnTrip.AddCssClass("active");
                    break;

                case 2:
                    btnTripType.AddCssClass("active");
                    break;

                case 3:
                    btnTripCriteria.AddCssClass("active");
                    break;

                case 4:
                    btnTripStart.AddCssClass("active");
                    break;

                case 5:
                    btnTripPropertyGroup.AddCssClass("active");
                    break;

                case 6:
                    btnTripViews.AddCssClass("active");
                    break;

                case 7:
                    btnTripsDetailView.AddCssClass("active");
                    break;

                default:
                    btnTrip.AddCssClass("active");
                    break;
            }
        }
    }
}