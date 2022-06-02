using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using Infragistics.Web.UI.Framework.Data;
using System.Text;

namespace ATI.Loyalty.WebApp
{
    public partial class Schedules : System.Web.UI.Page
    {
        #region Constant
        private const double Future_Date = 14.5;
        #endregion

        #region Private Variables

        private GroupPermissionInfo groupPermission = null;

        #endregion

        #region Protected Methods
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (groupPermission != null && groupPermission.TM_VIEWSCHEDULE)
            {
                if (IsPostBack == false)
                {
                    BindGrid();
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
                    lnkActive_Click(null, null);

                    ViewState["Filter"] = "lnkActive";
                }
            }
            else
            {
                Response.Redirect("Error.aspx");
            }


           
        }

        /// <summary>
        /// Handles the Click event of the btnAddSchedule control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSearchSchedule_Click(object sender, EventArgs e)
        {
            Session["ToPage"] = "ViewTour";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('TOURSEARCH');", true);

        }

        /// <summary>
        /// Handles the Click event of the btnView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnView_Click(object sender, EventArgs e)
        {
    
            long selectedScheduleId = -1;

            if (scheduleGrid.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = scheduleGrid.Behaviors.Selection.SelectedRows[0];
                var onekey = ((DataRecord)one.DataItem).GetValue("ID");
                selectedScheduleId = Convert.ToInt64(onekey);
                Session["TourId_View"] = selectedScheduleId;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('VIEWTOURDETAILS');", true);

            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Binds the grid.
        /// </summary>
        private void BindGrid()
        {
            //Here we will be calling Data Layer to fetch the Data           
            DateTime startDate = DateTime.Today;
            DateTime endDate = DateTime.Today.AddDays(Future_Date);
            DataTable dt = new ScheduledTourDAL().GeScheduledTourSummary(new TourSearchCriteria() { StartDate = startDate, EndDate = endDate });
            Session["ScheduleSummary"] = dt;
            scheduleGrid.DataSource = dt;
            scheduleGrid.DataBind();
        }
        #endregion

        protected void lnkActive_Click(object sender, EventArgs e)
        {
            lblInactve.Attributes.Remove("class");
            lblAll.Attributes.Remove("class");
            lblActve.Attributes.Remove("class");

            lblInactve.Attributes.Add("class", "btn bg-olive");
            lblAll.Attributes.Add("class", "btn bg-olive");
            lblActve.Attributes.Add("class", "btn bg-olive active");

            scheduleGrid.Behaviors.Paging.PageIndex = 0;

            DataTable dtScheduleSummary = (DataTable)Session["ScheduleSummary"];
            DataView dv = new DataView(dtScheduleSummary);
            dv.RowFilter = "Status <> 'InActive'";
            scheduleGrid.DataSource = dv;
            scheduleGrid.DataBind();
            ViewState["Filter"] = "lnkActive";
        }

        protected void lnkInactive_Click(object sender, EventArgs e)
        {
            lblInactve.Attributes.Remove("class");
            lblAll.Attributes.Remove("class");
            lblActve.Attributes.Remove("class");

            lblInactve.Attributes.Add("class", "btn bg-olive active");
            lblAll.Attributes.Add("class", "btn bg-olive");
            lblActve.Attributes.Add("class", "btn bg-olive");

            scheduleGrid.Behaviors.Paging.PageIndex = 0;

            DataTable dtScheduleSummary = (DataTable)Session["ScheduleSummary"];
            DataView dv = new DataView(dtScheduleSummary);
            dv.RowFilter = "Status = 'InActive'";
            scheduleGrid.DataSource = dv;
            scheduleGrid.DataBind();

            ViewState["Filter"] = "lnkInActive";


        }

        protected void lnkAll_Click(object sender, EventArgs e)
        {
            lblInactve.Attributes.Remove("class");
            lblAll.Attributes.Remove("class");
            lblActve.Attributes.Remove("class");

            lblInactve.Attributes.Add("class", "btn bg-olive");
            lblAll.Attributes.Add("class", "btn bg-olive active");
            lblActve.Attributes.Add("class", "btn bg-olive");

            scheduleGrid.Behaviors.Paging.PageIndex = 0;

            DataTable dtScheduleSummary = (DataTable)Session["ScheduleSummary"];
            scheduleGrid.DataSource = dtScheduleSummary;
            scheduleGrid.DataBind();

            ViewState["Filter"] = "lnkAll";


        }
        protected void scheduleGrid_PageIndexChanged(object sender, PagingEventArgs e)
        {
            if (ViewState["Filter"] != null)
            {
                DataTable dtScheduleSummary = (DataTable)Session["ScheduleSummary"];
                DataView dv = new DataView(dtScheduleSummary);
                string filter = ViewState["Filter"].ToString();
                switch (filter)
                {
                    case "lnkActive":
                        //lnkActive_Click(null, null);                       

                        // DataTable dtOperatorSummary = (DataTable)Session["OperatorSummary"];

                        dv.RowFilter = "Status <> 'InActive'";
                        scheduleGrid.DataSource = dv;
                        scheduleGrid.DataBind();

                        break;
                    case "lnkInActive":
                        //lnkInactive_Click(null, null);

                        dv = new DataView(dtScheduleSummary);
                        dv.RowFilter = "Status = 'InActive'";
                        scheduleGrid.DataSource = dv;
                        scheduleGrid.DataBind();
                        break;
                    case "lnkAll":
                        // lnkAll_Click(null, null);                      
                        scheduleGrid.DataSource = dtScheduleSummary;
                        scheduleGrid.DataBind();
                        break;

                }
            }
        }
        protected void scheduleGrid_DataFiltered(object sender, FilteredEventArgs e)
        {
            BindGrid();
        }
        protected void scheduleGrid_ColumnSorted(object sender, SortingEventArgs e)
        {
            if (ViewState["Filter"] != null)
            {
                DataTable dtScheduleSummary = (DataTable)Session["ScheduleSummary"];
                DataView dv = new DataView(dtScheduleSummary);
                string filter = ViewState["Filter"].ToString();
                switch (filter)
                {
                    case "lnkActive":
                        dv.RowFilter = "Status <> 'InActive'";
                        scheduleGrid.DataSource = dv;
                        scheduleGrid.DataBind();

                        break;
                    case "lnkInActive":
                        dv = new DataView(dtScheduleSummary);
                        dv.RowFilter = "Status = 'InActive'";
                        scheduleGrid.DataSource = dv;
                        scheduleGrid.DataBind();
                        break;
                    case "lnkAll":
                        scheduleGrid.DataSource = dtScheduleSummary;
                        scheduleGrid.DataBind();
                        break;

                }
            }
        }
        protected void scheduleGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(scheduleGrid, "Select$" + e.Row.RowIndex);
                e.Row.ToolTip = "Click to select this row.";
            }
        }

        protected void scheduleGrid_Sorting(object sender, GridViewSortEventArgs e)
        {
            DataTable dt = scheduleGrid.DataSource as DataTable;

            if (dt != null)
            {

                //Sort the data.
                dt.DefaultView.Sort = e.SortExpression + " " + GetSortDirection(e.SortExpression);
                scheduleGrid.DataSource = dt;
                scheduleGrid.DataBind();
            }
        }

        private string GetSortDirection(string column)
        {

            // By default, set the sort direction to ascending.
            string sortDirection = "ASC";

            // Retrieve the last column that was sorted.
            string sortExpression = ViewState["SortExpression"] as string;

            if (sortExpression != null)
            {
                // Check if the same column is being sorted.
                // Otherwise, the default value can be returned.
                if (sortExpression == column)
                {
                    string lastDirection = ViewState["SortDirection"] as string;
                    if ((lastDirection != null) && (lastDirection == "ASC"))
                    {
                        sortDirection = "DESC";
                    }
                }
            }

            // Save new values in ViewState.
            ViewState["SortDirection"] = sortDirection;
            ViewState["SortExpression"] = column;

            return sortDirection;
        }
    }
}