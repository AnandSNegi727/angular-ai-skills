using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity;
using HA.HALo.WebApp.Business;
using HA.Flex.DAL;
using HA.Flex.Data.Achiever;

namespace HA.HALo.WebApp
{


    public partial class ViewAchieverRedemption_Popup : System.Web.UI.Page
    {        
        AchieverDAL dal = new AchieverDAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            BindList();
        }

        private void BindList()
        {
            long playerID = Convert.ToInt64(Session["PlayerId"]);
            List<AchieverRedemptions> list = dal.ListAchieverRedemptions(playerID, 10000);
            wdgList.ClearDataSource();
            wdgList.DataSource = list;
            wdgList.DataBind();
        }
    }
}