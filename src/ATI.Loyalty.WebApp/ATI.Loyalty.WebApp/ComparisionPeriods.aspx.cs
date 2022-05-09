using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ComparisionPeriods : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            BindMasterData();
        }

        private void BindMasterData()
        {
            ddlPeriod1.Items.Insert(0, "Current Trip");
            ddlPeriod1.SelectedIndex = 0;
            ddlPeriod2.Items.Insert(0, "Last Trip");
            ddlPeriod2.SelectedIndex = 0;
            ddlPeriod3.Items.Insert(0, "Last Days");
            ddlPeriod3.SelectedIndex = 0;
            ddlPeriod4.Items.Insert(0, "Last Month");
            ddlPeriod4.SelectedIndex = 0;
            ddlPeriod6.Items.Insert(0, "-Select-");
            ddlPeriod6.SelectedIndex = 0;
            ddlPeriod5.Items.Insert(0, "Custom Date");
            ddlPeriod5.SelectedIndex = 0;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}