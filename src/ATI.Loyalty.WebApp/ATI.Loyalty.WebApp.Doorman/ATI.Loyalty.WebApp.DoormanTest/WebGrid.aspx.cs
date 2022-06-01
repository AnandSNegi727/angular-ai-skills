using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Lounge.DAL;
using ATI.Loyalty.Lounge.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using ATI.Loyalty.Common.Sql;
namespace LoungeTest
{
    public partial class WebGrid : System.Web.UI.Page
    {
        //GroupPermissionInfo objGroupPermission;


        SqlDbConnectFactory conn;

        protected void Page_Load(object sender, EventArgs e)
        {
            string loungecnn = ConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ToString();
            //"data source=UNIV-MHG-DB1;initial catalog=HaloCoreDB;user id=haadmin;password=House.adv10;";
            conn = new SqlDbConnectFactory(loungecnn);
            BindLounge(1);
        }

        private void BindLounge(long PropertyID)
        {
            LoungeDAL dal = new LoungeDAL(conn);
            List<LoungeObject> list = dal.GetLoungeList(null, PropertyID);
            WebDataGrid1.DataSource = list;
            WebDataGrid1.DataBind();
        }

    }
}