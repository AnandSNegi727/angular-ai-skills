using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class SystemServiceMonitor : BasePage
    {
        SessionInfo objSessionInfo;
        GroupPermissionInfo groupPermission = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            ListView1.Visible = false;
            wdwChart.Visible = false;
            if (this.ValidatePageOnInitialization("VIEWSERVICEMONITOR", "Add Agreement", ref objSessionInfo, ref groupPermission, CommonPopup))
            {
                ListView1.Visible = true;
                wdwChart.Visible = true;
                if (!Page.IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    wdwChart.Visible = false;
                }
                MonitorDAL dal = new MonitorDAL();
                //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh Screen", string.Format("setTimeout(reloadscreen, 4000);", dal.GetHealthViewRefreshTime()), true);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected void btnShowChart_Command(object sender, CommandEventArgs e)
        {
            //wdwChart.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            //wdwChart.Visible = true;
            //string[] one = e.CommandArgument.ToString().Split('|');
            //hidPropertyID.Value = one[0];
            //imgUp.Visible = Convert.ToBoolean(one[1]);
            //imgDown.Visible = !imgUp.Visible;
            //MonitorDAL dal = new MonitorDAL();
            //lblBaseline.Text = string.Format("{0} - Roundtrip Baseline: {1}", one[2], dal.GetHealthViewBaseLine());
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {

        }

        protected void cmdRefreshTime_Click(object sender, EventArgs e)
        {
            hidAutoRefresh.Value = DateTime.Now.ToString();
            //lblTime.Text = string.Format("Last update:{0}", DateTime.Now);
        }
    }
}