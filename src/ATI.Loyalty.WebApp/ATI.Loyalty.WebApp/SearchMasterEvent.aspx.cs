using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Infragistics.Web.UI.GridControls;
using System.Data;
using Entity;
using BUSINESS.DAL;

namespace ATI.Loyalty.WebApp.EventManagement
{
    public partial class SearchMasterEvent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gridSearchMasterEvent.DataSource = new DataTable();
                gridSearchMasterEvent.DataBind();
                PopulateStaus();
                
            }
        }

        private void PopulateStaus()
        {
            DataSet ds = new DataSet();
            ds = new EventManagementDal().GetStatus();
            if (ds != null && ds.Tables[0] != null)
            {
                DataTable table = ds.Tables[0];
                DataRow defaultRow = table.NewRow();
                defaultRow["EventStatus"] = "Select";
                defaultRow["EventStatusID"] = -1;
                table.Rows.InsertAt(defaultRow, 0);
                ddlStatus.DataSource = ds.Tables[0];
                ddlStatus.DataTextField = "EventStatus";
                ddlStatus.DataValueField = "EventStatusID";
                ddlStatus.DataBind();
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtMasterEventName.Text = string.Empty;
            txtMasterEventCode.Text = string.Empty;
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            ddlStatus.SelectedIndex = -1;
            gridSearchMasterEvent.ClearDataSource();
            gridSearchMasterEvent.DataBind();
            DataTable dt = new DataTable();
            dt.Columns.Add("EventMasterID");
            dt.Columns.Add("MasterEventName");
            dt.Columns.Add("MasterEventCode");
            dt.Columns.Add("StartDate");
            dt.Columns.Add("EndDate");
            dt.Columns.Add("Status");
            gridSearchMasterEvent.DataSource = dt;
            gridSearchMasterEvent.DataBind();

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            EVTMasterEventSearchCriteria criteria = new EVTMasterEventSearchCriteria();

            criteria.MasterEventName = txtMasterEventName.Text;
            criteria.MasterEventCode = txtMasterEventCode.Text;
            criteria.EventStatus = Convert.ToInt32(ddlStatus.SelectedValue);
            DateTime tempStartDate;
            DateTime tempEndDate;
            criteria.StartDate = string.IsNullOrWhiteSpace(txtStartDate.Text) || !DateTime.TryParse(txtStartDate.Text.Trim(), out tempStartDate) ? DateTime.MinValue : tempStartDate;
            criteria.EndDate = string.IsNullOrWhiteSpace(txtEndDate.Text) || !DateTime.TryParse(txtEndDate.Text.Trim(), out tempEndDate) ? DateTime.MinValue : tempEndDate;

            EventManagementDal dal = new EventManagementDal();
            List<EVTMasterEventSearchCriteria> masters = dal.GetMasterDetails(criteria);

            BindGrid(masters);
        }

        private void BindGrid(List<EVTMasterEventSearchCriteria> master)
        {
            gridSearchMasterEvent.DataSource = master;
            gridSearchMasterEvent.DataBind();
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            if (gridSearchMasterEvent.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord objgrd = gridSearchMasterEvent.Behaviors.Selection.SelectedRows[0];
                string EventMasterID = objgrd.Items[0].Text;
               // gridSearchMasterEvent.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }

        }

        protected void gridSearchMasterEvent_PageIndexChanged(object sender, PagingEventArgs e)
        {

        }

    }
}