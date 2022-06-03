using System;
using System.Linq;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using System.Collections.Generic;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;

namespace ATI.Loyalty.WebApp
{
    public partial class TransportationGroupPopup : System.Web.UI.Page
    {
        private long PlayerId
        {
            get { return Convert.ToInt64(ViewState["PlayerId"] ?? 0); }
            set { ViewState["PlayerId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["PlayerID"] != null)
                {
                    PlayerId = Convert.ToInt64(Request.QueryString["PlayerID"]);
                    BindTransportationGroupByPlayerId(PlayerId);
                }
            }
        }

        private void BindTransportationGroupByPlayerId(long playerId)
        {
            var toursList = TourDAL.GetScheduledToursByPlayerId(playerId);

            if (toursList != null && toursList.ToList().Count > 0)
            {
                var grouped = toursList.GroupBy(c => new { 
                   c.AgreementName,
                   c.ScheduleName,                                    
                   c.ConfirmationNumber,
                   c.StartDate,
                   c.EndDate,
                   c.CarrierName,
                   c.OperatorName
                });

                var results = grouped.Select(c => new { 
                c.Key.AgreementName,
                c.Key.ScheduleName,
                c.Key.StartDate,
                c.Key.EndDate,
                c.Key.ConfirmationNumber,
                c.Key.OperatorName,
                c.Key.CarrierName,
                FirstOfferName =  string.Join(",", c.Select(x => x.FirstOfferName))
                });                

                rptScheduledTours.DataSource = results;
                rptScheduledTours.DataBind();
            }
        }
    }
}