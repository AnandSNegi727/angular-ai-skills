using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.DAL;

namespace ATI.Loyalty.WebApp
{
    public partial class SystemServiceMonitor : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Session["PlayerId"] != null)
                    Session["PlayerId"] = null;

                wdwChart.Visible = false;
            }
            MonitorDAL dal = new MonitorDAL();
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh Screen", string.Format("setTimeout(reloadscreen, 4000);", dal.GetHealthViewRefreshTime()), true);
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