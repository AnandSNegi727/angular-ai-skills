using System;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using BUSINESS.DAL;
using Infragistics.Web.UI.GridControls;
using System.Text;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class EVTManageEvents :BasePage
    {
        #region Private Variables
        private GroupPermissionInfo _groupPermission = null;
        private new StringBuilder Events = new StringBuilder();
        SessionInfo objSessionInfo;

        #endregion

        #region Page Load
        /// <summary>
        /// Page Load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (this.ValidatePageOnInitialization("EVENTBLOCKMANAGEMENT", "CONFIGURE EVENT", ref objSessionInfo, ref _groupPermission, CommonPopup))
            {

                btnView.Enabled = _groupPermission.EBM_MASTEREVENTVIEW;
                btnAdd.Enabled = _groupPermission.EBM_MASTEREVENTTABEDIT;
                if (!IsPostBack)
                {
                    ucManageEventTabs.MasterEventButton.Visible = _groupPermission.EBM_MASTEREVENTTABVIEW;
                    ucManageEventTabs.ScheduleButton.Visible = _groupPermission.EBM_SCHEDULETABVIEW;
                    ucManageEventTabs.EventTypeButton.Visible = _groupPermission.EBM_EVENTTYPETABVIEW;

                }
                BindGrid(ConcatenateCheckBoxItems());
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion

        #region Control Events
        /// <summary>
        /// Binds the grid.
        /// </summary>
        private void BindGrid(string value = null)
        {            
            DataTable dt = new EventManagementDal().GetMasterEventDetails(value);
            foreach (DataRow dr in dt.Rows)
            {
                dr["enddate"] = string.Format("{0:MM/dd/yyyy}", dr["enddate"]);
            }
            gridMasterEvent.DataSource = dt;
            gridMasterEvent.DataBind();
        }

        /// <summary>
        /// Open Search Page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Response.Redirect("EVTManageEventsSearch.aspx", true);
        }

        /// <summary>
        /// Open Master Event Entry Form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Response.Redirect("EVTManageEventsEdit.aspx", true);
        }

        /// <summary>
        /// Open Master Entry Form In Edit Mode
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnView_OnClick(object sender, EventArgs e)
        {
            if (gridMasterEvent.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord objgrd = gridMasterEvent.Behaviors.Selection.SelectedRows[0];
                string eventMasterId = objgrd.Items[0].Text;
                Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + eventMasterId, true);
            }
        }
        #endregion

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
                Events.Append("1");
            if (chkActive.Checked)
                Events.Append(",2");
            if (chkInactive.Checked)
                Events.Append(",3");
            if (chkExpired.Checked)
                Events.Append(",4");
            return Events.ToString();
        }
    }
}