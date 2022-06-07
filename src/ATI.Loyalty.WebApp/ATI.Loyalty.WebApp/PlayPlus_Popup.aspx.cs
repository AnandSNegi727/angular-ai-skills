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
    public partial class PlayPlus_Popup : System.Web.UI.Page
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
                BindFields(playerId);
                Label5.Visible = lblAccountStatus.Text.ToLower() == "active" ? false : true;
                
            }
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
        }

        public void BindFields(long PlayerID)
        {
            try
            {
                DataSet ds = objPlayPlus.GetPlayPlusDetail(PlayerID);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    lblCreatedDate.Text = ds.Tables[0].Rows[0]["CreatedDate"].ToString();
                    lblLastActivity.Text = ds.Tables[0].Rows[0]["LastActivity"].ToString();
                    string result = ds.Tables[0].Rows[0]["AssociatedAccount"].ToString();
                    lblAssociatedAccount.Text = result.Substring(result.Length - 4).PadLeft(result.Length, '*');
                    lblAccountStatus.Text = ds.Tables[0].Rows[0]["AccountStatus"].ToString();
                    lblDate.Text = ds.Tables[0].Rows[0]["ActiveDate"].ToString();
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindFields", "PlayPlus_Popup", ex.Message);
            }
        }
    }
}