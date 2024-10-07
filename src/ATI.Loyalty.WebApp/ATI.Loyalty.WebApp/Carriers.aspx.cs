using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BUSINESS.DAL;
using System.Drawing;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using Infragistics.Web.UI.Framework.Data;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class Carriers : BasePage
    {
        #region Private Variables
        private GroupPermissionInfo groupPermission = null;
        SessionInfo objSessionInfo;

        #endregion

        #region Protected Methods
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            

            if (this.ValidatePageOnInitialization("TM_MANAGECARRIER", "MANAGE CARRIER", ref objSessionInfo, ref groupPermission, CommonPopup))
            {
                if (groupPermission != null && groupPermission.TM_MANAGECARRIER)
                {
                    if (IsPostBack == false)
                    {
                        BindGrid();
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
                        lnkActive_Click(null, null);
                    }
                }
                else
                {
                    Response.Redirect("Error.aspx");
                }
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }


        /// <summary>
        /// Handles the Click event of the btnView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnView_Click(object sender, EventArgs e)
        {
            long selectedCarrierId = -1;
            if (carrierGrid.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = carrierGrid.Behaviors.Selection.SelectedRows[0];
                var onekey = ((DataRecord)one.DataItem).GetValue("ID");
                selectedCarrierId = Convert.ToInt64(onekey);
                Session["CarrierId_View"] = selectedCarrierId;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('VIEWCARRIER');", true);
            }
            else
            {
                //Handling of row selection
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAddCarrier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddCarrier_Click(object sender, EventArgs e)
        {
            Session["CarrierId_View"] = -1;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('ADDCARRIER');", true);
        }


        protected void carrierGrid_InitializeRow(object sender, Infragistics.Web.UI.GridControls.RowEventArgs e)
        {
            DateTime insuranceExpirationDate;
            DateTime.TryParse(e.Row.Items[carrierGrid.Columns.FromKey("InsuranceExpiration").Index].Text, out insuranceExpirationDate);
            if (insuranceExpirationDate.Date <= DateTime.Now.AddDays(-1).Date && !insuranceExpirationDate.Equals(DateTime.MinValue))
            {
                e.Row.Items[carrierGrid.Columns.FromKey("InsuranceNumber").Index].CssClass = "clsRed";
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
            CarrierDal carrierDal = new CarrierDal();
            DataTable dtCarrierSummary = carrierDal.GetCarrierSummary();
            Session["CarrierSummary"] = dtCarrierSummary;
            carrierGrid.DataSource = dtCarrierSummary;
            carrierGrid.DataBind();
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

            carrierGrid.Behaviors.Paging.PageIndex = 0;
            DataTable dtCarrierSummary = (DataTable)Session["CarrierSummary"];
            DataView dv = new DataView(dtCarrierSummary);
            dv.RowFilter = "Active = 1";
            carrierGrid.DataSource = dv;
            carrierGrid.DataBind();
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

            carrierGrid.Behaviors.Paging.PageIndex = 0;

            DataTable dtCarrierSummary = (DataTable)Session["CarrierSummary"];
            DataView dv = new DataView(dtCarrierSummary);
            dv.RowFilter = "Active = 0";
            carrierGrid.DataSource = dv;
            carrierGrid.DataBind();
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

            carrierGrid.Behaviors.Paging.PageIndex = 0;
            DataTable dtCarrierSummary = (DataTable)Session["CarrierSummary"];
            carrierGrid.DataSource = dtCarrierSummary;
            carrierGrid.DataBind();
            ViewState["Filter"] = "lnkAll";
        }

        protected void carrierGrid_PageIndexChanged(object sender, PagingEventArgs e)
        {
            if (ViewState["Filter"] != null)
            {
                DataTable dtCarrierSummary = (DataTable)Session["CarrierSummary"];
                DataView dv = new DataView(dtCarrierSummary);
                string filter = ViewState["Filter"].ToString();
                switch (filter)
                {
                    case "lnkActive":
                        //lnkActive_Click(null, null);

                        dv.RowFilter = "Active = 1";
                        carrierGrid.DataSource = dv;
                        carrierGrid.DataBind();
                        break;
                    case "lnkInActive":
                        //lnkInactive_Click(null, null);
                        dv = new DataView(dtCarrierSummary);
                        dv.RowFilter = "Active = 0";
                        carrierGrid.DataSource = dv;
                        carrierGrid.DataBind();
                        break;
                    case "lnkAll":
                        // lnkAll_Click(null, null);
                        carrierGrid.DataSource = dtCarrierSummary;
                        carrierGrid.DataBind();
                        break;

                }

            }
        }

        protected void carrierGrid_DataFiltered(object sender, FilteredEventArgs e)
        {
            BindGrid();
        }



        protected void carrierGrid_ColumnSorted(object sender, SortingEventArgs e)
        {
            if (ViewState["Filter"] != null)
            {
                DataTable dtCarrierSummary = (DataTable)Session["CarrierSummary"];
                DataView dv = new DataView(dtCarrierSummary);
                string filter = ViewState["Filter"].ToString();
                switch (filter)
                {
                    case "lnkActive":
                        dv.RowFilter = "Active = 1";
                        carrierGrid.DataSource = dv;
                        carrierGrid.DataBind();
                        break;
                    case "lnkInActive":
                        dv = new DataView(dtCarrierSummary);
                        dv.RowFilter = "Active = 0";
                        carrierGrid.DataSource = dv;
                        carrierGrid.DataBind();
                        break;
                    case "lnkAll":
                        carrierGrid.DataSource = dtCarrierSummary;
                        carrierGrid.DataBind();
                        break;

                }

            }
        }
    }
}