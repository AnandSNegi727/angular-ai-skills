using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using Infragistics.Web.UI.GridControls;

namespace ATI.Loyalty.WebApp
{
    public partial class UtFlagPopUp : System.Web.UI.Page
    {
        #region Variable Declaration
        long playerID = 0;
        long propertyID = 0;
        #endregion
        
        #region Protected Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            playerID = Convert.ToInt64(Session["PlayerId"]);
            propertyID = Convert.ToInt64(Session["DefaultProp"]);

            if (!IsPostBack)
            {
                if (playerID != 0)
                {
                    DataTable dt = PlayerDAL.GetPlayerFlagUtDetails(playerID, propertyID);
                    reservationGrid.DataSource = dt;
                    reservationGrid.DataBind();
                    //Get the Player Name
                    if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["FullName"] != null)
                    {
                        lblText.Text = dt.Rows[0]["FullName"].ToString();
                    }
                }
            }
        }

        protected void reservationGrid_PageIndexChanged(object sender, PagingEventArgs e)
        {
            playerID = Convert.ToInt64(Session["PlayerId"]);
            propertyID = Convert.ToInt64(Session["DefaultProp"]);

            if (playerID != 0)
            {
                DataTable dt = PlayerDAL.GetPlayerFlagUtDetails(playerID, propertyID);
                reservationGrid.DataSource = dt;
                reservationGrid.DataBind();
                //Get the Player Name
                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["FullName"] != null)
                {
                    lblText.Text = dt.Rows[0]["FullName"].ToString();
                }
            }
        }
        #endregion

    }
}