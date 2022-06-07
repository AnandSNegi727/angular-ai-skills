using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerLodgingDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            BindData();
        }
        private void BindData()
        {
            PlayerManager objPlayerManager = new PlayerManager();
            var PlayerID = Convert.ToInt64(Session["PlayerId"]); ;
            var PropertyID = Convert.ToInt64(Session["DefaultProp"]);
            var LodgingDetails = objPlayerManager.GetPlayerFlagLDDetails(PlayerID, PropertyID);
            if (LodgingDetails.Tables != null && LodgingDetails.Tables.Count > 0 && LodgingDetails.Tables[0].Rows!= null && LodgingDetails.Tables[0].Rows.Count > 0)
            {
                txtPlayerFirstName.Text = string.IsNullOrWhiteSpace(Convert.ToString(LodgingDetails.Tables[0].Rows[0][4])) ? string.Empty : Convert.ToString(LodgingDetails.Tables[0].Rows[0][4]);
                txtLastName.Text = string.IsNullOrWhiteSpace(Convert.ToString(LodgingDetails.Tables[0].Rows[0][5])) ? string.Empty : Convert.ToString(LodgingDetails.Tables[0].Rows[0][5]);

                if (!string.IsNullOrEmpty(Convert.ToString(LodgingDetails.Tables[0].Rows[0][1])))
                {
                    txtArrival.Text = Convert.ToDateTime(LodgingDetails.Tables[0].Rows[0][1]).ToShortDateString();
                }

                if (!string.IsNullOrEmpty(Convert.ToString(LodgingDetails.Tables[0].Rows[0][2])))
                {
                    txtDepartue.Text = Convert.ToDateTime(LodgingDetails.Tables[0].Rows[0][2]).ToShortDateString();
                }
            }
        }
    }
}