using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class DashboardPlayPlus : System.Web.UI.Page
    {
        long playerId = 0;
        string UniversalPlayerID = "";
        GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        GroupPermissionInfo _objGroupPermission;
        DashboardPlayPlusManager objPlayPlus = new DashboardPlayPlusManager();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (Session["PlayerId"] != null)
            {
                playerId = Convert.ToInt64(Session["PlayerId"].ToString());
                UniversalPlayerID = Session["str_UniversalPlayerID"].ToString();
                BindPlayerPlayPlus(playerId);
            }
            else
            {
                Response.Redirect("Home.aspx", true);
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);

        }

        private void BindPlayerPlayPlus(long PlayerID)
        {
            try
            {
                DataSet ds = objPlayPlus.GetPlayPlusTransaction(PlayerID);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    wdgPlayerPlayPlus.ClearDataSource();
                    wdgPlayerPlayPlus.DataSource = ds;
                    wdgPlayerPlayPlus.DataBind();
                }
                else
                {
                    wdgPlayerPlayPlus.ClearDataSource();
                    wdgPlayerPlayPlus.DataSource = null;
                    wdgPlayerPlayPlus.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPlayerPlayPlus", "BindPlayerPlayPlus", ex.Message);
            }
        }

       
    }
}