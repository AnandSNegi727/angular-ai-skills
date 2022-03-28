using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity;
using HA.HALo.WebApp.Business;

namespace HA.HALo.WebApp
{


    public partial class ViewChoiceCreditSpendHistory_Popup : System.Web.UI.Page
    {        
        PlayerManager objPlayerManager = new PlayerManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            BindList();
        }

        private void BindList()
        {
            long playerID = Convert.ToInt64(Session["PlayerId"]);
            List<ChoiceCreditSpendHistory> list = objPlayerManager.GetPlayerChoiceCreditSpendHistory(playerID);
            wdgList.ClearDataSource();
            wdgList.DataSource = list;
            wdgList.DataBind();
        }
    }
}