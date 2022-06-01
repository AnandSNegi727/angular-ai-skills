using System;
using System.Collections.Generic;
using Entity;
using System.Data;
using BUSINESS.DAL;
using Infragistics.Web.UI.GridControls;

namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class EVTManageEventsSearch : System.Web.UI.Page
    {
        #region Variable Declaration
        readonly EventManagementDal _objDal = new EventManagementDal();
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ClearControls();
                PopulateStatus();
            }
            else
            {
                DoSearch();
            }
        }

        private void PopulateStatus()
        {
            var ds = _objDal.GetStatus();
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

        private void ClearControls()
        {
            txtMasterEventName.Text = string.Empty;
            txtMasterEventCode.Text = string.Empty;
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            ddlStatus.SelectedIndex = -1;
            gridSearchMasterEvent.ClearDataSource();
            gridSearchMasterEvent.DataBind();
            using (var dt = new DataTable())
            {
                dt.Columns.Add("EventMasterID");
                dt.Columns.Add("MasterEventName");
                dt.Columns.Add("MasterEventCode");
                dt.Columns.Add("StartDate");
                dt.Columns.Add("EndDate");
                dt.Columns.Add("Status");
                gridSearchMasterEvent.DataSource = dt;
            }
            gridSearchMasterEvent.DataBind();
        }

        private void DoSearch()
        {
            var criteria = new EVTMasterEventSearchCriteria
            {
                MasterEventName = txtMasterEventName.Text,
                MasterEventCode = txtMasterEventCode.Text,
                EventStatus = Convert.ToInt32(ddlStatus.SelectedValue)
            };

            DateTime tempStartDate;
            DateTime tempEndDate;
            criteria.StartDate = string.IsNullOrWhiteSpace(txtStartDate.Text) || !DateTime.TryParse(txtStartDate.Text.Trim(), out tempStartDate) ? DateTime.MinValue : tempStartDate;
            criteria.EndDate = string.IsNullOrWhiteSpace(txtEndDate.Text) || !DateTime.TryParse(txtEndDate.Text.Trim(), out tempEndDate) ? DateTime.MinValue : tempEndDate;

            List<EVTMasterEventSearchCriteria> masters = _objDal.GetMasterDetails(criteria);

            BindGrid(masters);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DoSearch();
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
                string eventMasterId = objgrd.Items[0].Text;
                Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + eventMasterId, true);
            }
        }

        protected void gridSearchMasterEvent_PageIndexChanged(object sender, PagingEventArgs e)
        {
            DoSearch();
        }

        protected void btnCancel_OnClick(object sender, EventArgs e)
        {
            Response.Redirect("EVTManageEvents.aspx", true);
        }
    }
}