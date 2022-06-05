using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Doorman.DAL;
using ATI.Loyalty.Doorman.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using ATI.Loyalty.Common.Sql;
namespace DoormanTest
{
    public partial class WebGrid : System.Web.UI.Page
    {
       
        SqlDbConnectFactory conn;

        protected void Page_Load(object sender, EventArgs e)
        {
            string loungecnn = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();            
            conn = new SqlDbConnectFactory(loungecnn);
            BindLounge(1);
        }

        private void BindLounge(long PropertyID)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> list = dal.GetLoungeList(null, PropertyID);
            WebDataGrid1.DataSource = list;
            WebDataGrid1.DataBind();
        }

    }
}