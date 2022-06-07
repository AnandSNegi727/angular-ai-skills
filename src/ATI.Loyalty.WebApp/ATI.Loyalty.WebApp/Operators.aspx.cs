using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using Infragistics.Web.UI.Framework.Data;

namespace ATI.Loyalty.WebApp
{
    public partial class Operators : System.Web.UI.Page
    {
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

            if (groupPermission != null && groupPermission.TM_MANAGEOPERATOR)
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
        /// Handles the Click event of the btnView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnView_Click(object sender, EventArgs e)
        {
            long selectedOperatorId = -1;

            if (operatorGrid.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = operatorGrid.Behaviors.Selection.SelectedRows[0];
                var onekey = ((DataRecord)one.DataItem).GetValue("ID");
                selectedOperatorId = Convert.ToInt64(onekey);
                Session["OperatorId_View"] = selectedOperatorId;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('VIEWOPERATOR');", true);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAddOperator control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddOperator_Click(object sender, EventArgs e)
        {
            Session["OperatorId_View"] = -1;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('ADDOPERATOR');", true);
        }

        #endregion

        #region Private Methods
        /// <summary>
        /// Binds the grid.
        /// </summary>
        private void BindGrid()
        {
            //Here we will be calling Data Layer to fetch the Data
            OperatorsDal dal = new OperatorsDal();
            DataTable dtOperatorsSummary = dal.GetOperatorsSummary();
            Session["OperatorSummary"] = dtOperatorsSummary;
            operatorGrid.DataSource = dtOperatorsSummary;
            operatorGrid.DataBind();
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

            operatorGrid.Behaviors.Paging.PageIndex = 0;

            DataTable dtOperatorSummary = (DataTable)Session["OperatorSummary"];
            DataView dv = new DataView(dtOperatorSummary);
            dv.RowFilter = "Active = 1";
            operatorGrid.DataSource = dv;
            operatorGrid.DataBind();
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

            operatorGrid.Behaviors.Paging.PageIndex = 0;

            DataTable dtOperatorSummary = (DataTable)Session["OperatorSummary"];
            DataView dv = new DataView(dtOperatorSummary);
            dv.RowFilter = "Active = 0";
            operatorGrid.DataSource = dv;
            operatorGrid.DataBind();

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

            operatorGrid.Behaviors.Paging.PageIndex = 0;

            DataTable dtOperatorSummary = (DataTable)Session["OperatorSummary"];
            operatorGrid.DataSource = dtOperatorSummary;
            operatorGrid.DataBind();

            ViewState["Filter"] = "lnkAll";


        }

        protected void operatorGrid_PageIndexChanged(object sender, PagingEventArgs e)
        {
            if (ViewState["Filter"] != null)
            {
                DataTable dtOperatorSummary = (DataTable)Session["OperatorSummary"];
                DataView dv = new DataView(dtOperatorSummary);
                string filter = ViewState["Filter"].ToString();
                switch (filter)
                {
                    case "lnkActive":
                        //lnkActive_Click(null, null);                       

                        // DataTable dtOperatorSummary = (DataTable)Session["OperatorSummary"];

                        dv.RowFilter = "Active = 1";
                        operatorGrid.DataSource = dv;
                        operatorGrid.DataBind();

                        break;
                    case "lnkInActive":
                        //lnkInactive_Click(null, null);

                        dv = new DataView(dtOperatorSummary);
                        dv.RowFilter = "Active = 0";
                        operatorGrid.DataSource = dv;
                        operatorGrid.DataBind();
                        break;
                    case "lnkAll":
                        // lnkAll_Click(null, null);                      
                        operatorGrid.DataSource = dtOperatorSummary;
                        operatorGrid.DataBind();
                        break;

                }
            }
        }

        protected void operatorGrid_DataFiltered(object sender, FilteredEventArgs e)
        {
            BindGrid();
        }

        protected void operatorGrid_ColumnSorted(object sender, SortingEventArgs e)
        {
            if (ViewState["Filter"] != null)
            {
                DataTable dtOperatorSummary = (DataTable)Session["OperatorSummary"];
                DataView dv = new DataView(dtOperatorSummary);
                string filter = ViewState["Filter"].ToString();
                switch (filter)
                {
                    case "lnkActive":
                        dv.RowFilter = "Active = 1";
                        operatorGrid.DataSource = dv;
                        operatorGrid.DataBind();

                        break;
                    case "lnkInActive":
                        dv = new DataView(dtOperatorSummary);
                        dv.RowFilter = "Active = 0";
                        operatorGrid.DataSource = dv;
                        operatorGrid.DataBind();
                        break;
                    case "lnkAll":
                        operatorGrid.DataSource = dtOperatorSummary;
                        operatorGrid.DataBind();
                        break;

                }
            }
        }
    }
}