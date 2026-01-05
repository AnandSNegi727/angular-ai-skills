using System;
using System.Collections.Generic;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using Infragistics.Web.UI.GridControls;
using System.Text;
using System.Web.UI;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class EVTEventScheduleSummary : BasePage
    {
        public ucEventBlock EventBlock { get { return ucEventBlock; } }
        private GroupPermissionInfo groupPermission = null;
        private StringBuilder StringEvents = new StringBuilder();
        SessionInfo objSessionInfo;

        protected void Page_Load(object sender, EventArgs e)
        {
            LoggingManager.WriteInfo("EVTEventScheduleSummary Page_Load Method initiated");
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (this.ValidatePageOnInitialization("EBM_EVENTSCHEDULEVIEW", "EVENT SCHEDULE", ref objSessionInfo, ref groupPermission, CommonPopup))
            {

                if (groupPermission != null)
                {
                    ucManageEventTabs.MasterEventButton.Visible = groupPermission.EBM_MASTEREVENTTABVIEW;
                    ucManageEventTabs.ScheduleButton.Visible = groupPermission.EBM_SCHEDULETABVIEW;
                    ucManageEventTabs.EventTypeButton.Visible = groupPermission.EBM_EVENTTYPETABVIEW;
                }
                BindGrid(ConcatenateCheckBoxItems());

            }
            LoggingManager.WriteInfo("EVTEventScheduleSummary Page_Load Method excution completed");
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        protected void Sorting_ColumnSorted(object sender, SortingEventArgs e)
        {
            if (e.SortedColumns.Count > 0)
            {
                BindSearchGrid1();
                SortedColumnInfo column = e.SortedColumns[0];
                string headerText = this.grdEventSchedule.Columns[column.ColumnKey].Header.Text;
            }
        }


        private void BindGrid(String status = null)
        {
            EventScheduleSummaryDAL dal = new EventScheduleSummaryDAL();
            ScheduleSummaryGrid.DataSource = dal.GetEventScheduleSummary(status);
            ScheduleSummaryGrid.DataBind();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearControl();
            BindSearchScheduleGrid();
            PopulatePropertyDropdown();
            PopulateStatusDropDown();
            PopulateEventTypeDropdown();
        }

        protected void ClearControl()
        {
            txtMasterEventName.Text = string.Empty;
            txtMasterEventCode.Text = string.Empty;
            ddlEventType.SelectedValue = "-1";
            txtEventName.Text = string.Empty;
            txtEventCode.Text = string.Empty;
            txtOfferStartDate.Text = string.Empty;
            txtOfferEndDate.Text = string.Empty;
            txtHostName.Text = string.Empty;
            ddlEventType.SelectedValue = "-1";
            ddlProperty.SelectedValue = "-1";

        }

        protected void btnEventScheduleSearch_Click(object sender, EventArgs e)
        {
            grdEventSchedule.Behaviors.Paging.PageIndex = 0;
            grdEventSchedule.Behaviors.Sorting.SortedColumns.Clear();
            grdEventSchedule.Behaviors.Filtering.ClearBehaviorColumnInfo();
            grdEventSchedule.Behaviors.Filtering.ColumnFilters.Clear();
            grdEventSchedule.Behaviors.Filtering.ApplyFilter();
            grdEventSchedule.ClearDataSource();
            BindSearchGrid1();
        }

        private void BindSearchGrid1()
        {
            EventScheduleSearchCriteria criteria = new EventScheduleSearchCriteria();
            if (!string.IsNullOrWhiteSpace(txtMasterEventName.Text))
            {
                criteria.MasterEventName = txtMasterEventName.Text;
            }
            if (!string.IsNullOrWhiteSpace(txtMasterEventCode.Text))
            {
                criteria.MasterEventCode = txtMasterEventCode.Text;
            }
            if (ddlStatus.SelectedValue != "-1")
            {
                criteria.Status = Convert.ToInt64(ddlStatus.SelectedValue);
            }
            if (!string.IsNullOrWhiteSpace(txtEventName.Text))
            {
                criteria.EventName = txtEventName.Text;
            }
            if (!string.IsNullOrWhiteSpace(txtEventCode.Text))
            {
                criteria.EventCode = txtEventCode.Text;
            }
            DateTime startDate;
            if (!string.IsNullOrWhiteSpace(txtOfferStartDate.Text) && DateTime.TryParse(txtOfferStartDate.Text, out startDate))
            {
                criteria.EventStartDate = startDate;
            }
            DateTime endDate;
            if (!string.IsNullOrWhiteSpace(txtOfferEndDate.Text) && DateTime.TryParse(txtOfferEndDate.Text, out endDate))
            {
                criteria.EventEndDateTime = endDate;
            }
            if (!string.IsNullOrWhiteSpace(txtHostName.Text))
            {
                criteria.HostName = txtHostName.Text;
            }
            if (ddlEventType.SelectedValue != "-1")
            {
                criteria.EventType = Convert.ToInt64(ddlEventType.SelectedValue);
            }
            if (ddlProperty.SelectedValue != "-1")
            {
                criteria.PropertyID = Convert.ToInt64(ddlProperty.SelectedValue);
            }

            EventScheduleSummaryDAL dal = new EventScheduleSummaryDAL();
            List<EventSchedule> scheduleList = dal.GetSearchResults(criteria);
            BindSearchGrid(scheduleList);
        }

        protected void ScheduleSummaryGrid_OnPageIndexChanged(object sender, PagingEventArgs e)
        {
            BindSearchGrid1();
        }

        protected void grdEventSchedule_OnDataFilter(object sender, FilteringEventArgs e)
        {
            BindSearchGrid1();
        }

        private void BindSearchGrid(List<EventSchedule> scheduleList)
        {
            grdEventSchedule.DataSource = scheduleList;
            grdEventSchedule.DataBind();
        }

        protected void btnSearchScheduleSummary_Click(object sender, EventArgs e)
        {
            BindSearchScheduleGrid();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "EventSchedulePopUp", "EventSchedulePopUp('Event Schedule Search');", true);
            PopulatePropertyDropdown();
            PopulateStatusDropDown();
            PopulateEventTypeDropdown();
        }

        private void BindSearchScheduleGrid()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("EventScheduleID");
            dt.Columns.Add("EventName");
            dt.Columns.Add("EventTypeCode");
            dt.Columns.Add("ScheduleStartTime");
            dt.Columns.Add("ScheduleEndTime");
            dt.Columns.Add("EventType");
            dt.Columns.Add("PropertyName");
            dt.Columns.Add("HostName");
            dt.Columns.Add("ScheduleStatus");
            grdEventSchedule.DataSource = dt;
            grdEventSchedule.DataBind();
        }

        private void PopulateEventTypeDropdown()
        {
            EventScheduleSummaryDAL dal = new EventScheduleSummaryDAL();
            List<ATI.Loyalty.WebApp.Entity.EventType> eventTypeList = dal.GetEventTypes();
            ATI.Loyalty.WebApp.Entity.EventType selectEventType = new ATI.Loyalty.WebApp.Entity.EventType { EventTypeName = "Select", EventTypeID = -1 };
            eventTypeList.Insert(0, selectEventType);
            ddlEventType.DataSource = eventTypeList;
            ddlEventType.DataTextField = "EventTypeName";
            ddlEventType.DataValueField = "EventTypeID";
            ddlEventType.DataBind();
        }

        private void PopulateStatusDropDown()
        {
            EventScheduleSummaryDAL dal = new EventScheduleSummaryDAL();
            List<EventStatus> statusList = dal.GetEventStatus();
            EventStatus selectStatus = new EventStatus { EventStatusName = "Select", EventStatusID = -1 };
            statusList.Insert(0, selectStatus);
            ddlStatus.DataSource = statusList;
            ddlStatus.DataTextField = "EventStatusName";
            ddlStatus.DataValueField = "EventStatusID";
            ddlStatus.DataBind();
        }

        private void PopulatePropertyDropdown()
        {
            EventManagementDal objEventManagementDal = new EventManagementDal();
            var propertyIds = Session["AssignedProperties"];
            var dsProperties = objEventManagementDal.GetEventGroupProperty(propertyIds.ToString());
            if (dsProperties != null && dsProperties.Tables != null && dsProperties.Tables.Count > 0)
            {
                DataRow selectRow = dsProperties.Tables[0].NewRow();
                selectRow["Name"] = "Select";
                selectRow["PropertyID"] = "-1";
                dsProperties.Tables[0].Rows.InsertAt(selectRow, 0);
                ddlProperty.DataSource = dsProperties.Tables[0];
                ddlProperty.DataTextField = "Name";
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataBind();
            }
        }

        protected void btnScheduleSearchCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divEventScheduleSearch');", true);
        }

        protected void grdEventSchedule_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            btnScheduleView.Visible = true;
        }

        protected void ScheduleSummaryGrid_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            if (!groupPermission.EBM_EVENTSCHEDULEVIEW)
                btnViewSearchSchedule.Visible = false;
            else
            btnViewSearchSchedule.Visible = true;
        }


        protected void btnScheduleView_Click(object sender, EventArgs e)
        {
            if (grdEventSchedule.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = grdEventSchedule.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                long EventScheduleID = Convert.ToInt64(onekey[0]);
                Session["EventScheduleID"] = EventScheduleID;
                Response.Redirect("EVTManageOnetimeSchedule.aspx?EventScheduleID=" + EventScheduleID, false);
            }
        }


        protected void btnViewSearchSchedule_Click(object sender, EventArgs e)
        {
            if (ScheduleSummaryGrid.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = ScheduleSummaryGrid.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                long EventScheduleID = Convert.ToInt64(onekey[0]);
                Session["EventScheduleID"] = EventScheduleID;
                Response.Redirect("EVTManageOnetimeSchedule.aspx?EventScheduleID=" + EventScheduleID, false);
            }
        }

        public void OpenOfferSearchPopup(string control)
        {
            ucEventOfferSearch.Contorl = control;
            ucEventOfferSearch.ResetControl();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AddChangePopup", "AddChangePopup('Offer Search');", true);
            updPnlOfferSearch.Update();
        }

        public void CloseOfferSearchPopup()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAddChangeModalPopup');", true);
        }

        public void OpenViewEventSchedulePopup()
        {
            //wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        public void CloseViewEventSchedulePopup()
        {
            //wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        public void OpenBlockPopup()
        {
            ucEventBlock.ResetControlls();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchEventManagePopUp", "LaunchEventManagePopUp('Event Block- New');", true);
            pnlManageCompRedeemModalPopup.Update();
        }

        public void CloseBlockPopup()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divEventBlockPopup');", true);
        }

        protected void chkNew_CheckedChanged(object sender, EventArgs e)
        {
            String val = string.Empty;
            if (chkNew.Checked == true)
            {
                val = "1,";
            }
            if (chkActive.Checked == true)
            {
                val += "2,";
            }
            if (chkInactive.Checked == true)
            {
                val += "3,";
            }
            if (chkExpired.Checked == true)
            {
                val += "4";
            }
            val = val.TrimEnd(',');
            BindGrid(val);
        }

        private string ConcatenateCheckBoxItems()
        {
            if (chkNew.Checked)
                StringEvents.Append("1");
            if (chkActive.Checked)
                StringEvents.Append(",2");
            if (chkInactive.Checked)
                StringEvents.Append(",3");
            if (chkExpired.Checked)
                StringEvents.Append(",4");
            return StringEvents.ToString();
        }
    }
}