using System;
using System.Web.UI;
using System.Data;
using BUSINESS.DAL;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.Framework.Data;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class Agreements : BasePage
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

            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }


            if (this.ValidatePageOnInitialization("TM_VIEWAGREEMENT", "Add Agreement", ref objSessionInfo, ref groupPermission, CommonPopup))

            {
                if (groupPermission != null && groupPermission.TM_MANAGEAGREEMENT)
                {
                    if (IsPostBack == false)
                    {
                        btnAddAgreement.Visible = groupPermission.TM_ADDAGREEMENT;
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
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        /// <summary>
        /// Handles the Click event of the btnAddAgreement control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddAgreement_Click(object sender, EventArgs e)
        {
            Session["viewAgreementId"] = 0;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('ADDAGREEMENT');", true);
        }

        /// <summary>
        /// Handles the Click event of the btnView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnView_Click(object sender, EventArgs e)
        {
            long selectedCarrierId = -1;
            if (agreementGrid.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = agreementGrid.Behaviors.Selection.SelectedRows[0];
                var onekey = ((DataRecord)one.DataItem).GetValue("AgreementId");
                selectedCarrierId = Convert.ToInt64(onekey);
                Session["viewAgreementId"] = selectedCarrierId;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('VIEWAGREEMENT');", true);
            }
            else
            {
                //Handling of row selection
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
            AgreementsDAL agreementDal = new AgreementsDAL();
            DataTable dt = agreementDal.GetAgreementList();
            Session["AgreementSummary"] = dt;
            agreementGrid.DataSource = dt;
            agreementGrid.DataBind();
        }
        #endregion

        //protected void agreementGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(agreementGrid, "Select$" + e.Row.RowIndex);
        //        e.Row.ToolTip = "Click to select this row.";
        //    }
        //}

        //protected void agreementGrid_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    int selectedRow = agreementGrid.SelectedIndex;
        //}


        protected void carrierGrid_InitializeRow(object sender, Infragistics.Web.UI.GridControls.RowEventArgs e)
        {
            //DateTime insuranceExpirationDate;
            //DateTime.TryParse(e.Row.Items[agreementGrid.Columns.FromKey("InsuranceExpiration").Index].Text, out insuranceExpirationDate);
            //if (insuranceExpirationDate < DateTime.Now && !insuranceExpirationDate.Equals(DateTime.MinValue))
            //{
            //    e.Row.Items[agreementGrid.Columns.FromKey("InsuranceNumber").Index].CssClass = "clsRed";
            //}

        }

        protected void lnkActive_Click(object sender, EventArgs e)
        {
            lblInactve.Attributes.Remove("class");
            lblAll.Attributes.Remove("class");
            lblActve.Attributes.Remove("class");

            lblInactve.Attributes.Add("class", "btn bg-olive");
            lblAll.Attributes.Add("class", "btn bg-olive");
            lblActve.Attributes.Add("class", "btn bg-olive active");

            agreementGrid.Behaviors.Paging.PageIndex = 0;

            DataTable dtAgreementSummary = (DataTable)Session["AgreementSummary"];
            DataView dv = new DataView(dtAgreementSummary);
            dv.RowFilter = "Active = 1";
            agreementGrid.DataSource = dv;
            agreementGrid.DataBind();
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

            agreementGrid.Behaviors.Paging.PageIndex = 0;

            DataTable dtAgreementSummary = (DataTable)Session["AgreementSummary"];
            DataView dv = new DataView(dtAgreementSummary);
            dv.RowFilter = "Active <> 1";
            agreementGrid.DataSource = dv;
            agreementGrid.DataBind();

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

            agreementGrid.Behaviors.Paging.PageIndex = 0;

            DataTable dtAgreementSummary = (DataTable)Session["AgreementSummary"];
            agreementGrid.DataSource = dtAgreementSummary;
            agreementGrid.DataBind();

            ViewState["Filter"] = "lnkAll";


        }
        protected void agreementGrid_PageIndexChanged(object sender, PagingEventArgs e)
        {
            if (ViewState["Filter"] != null)
            {
                DataTable dtAgreementSummary = (DataTable)Session["AgreementSummary"];
                DataView dv = new DataView(dtAgreementSummary);
                string filter = ViewState["Filter"].ToString();
                switch (filter)
                {
                    case "lnkActive":
                        //lnkActive_Click(null, null);                       

                        // DataTable dtOperatorSummary = (DataTable)Session["OperatorSummary"];

                        dv.RowFilter = "Active = 1";
                        agreementGrid.DataSource = dv;
                        agreementGrid.DataBind();

                        break;
                    case "lnkInActive":
                        //lnkInactive_Click(null, null);

                        dv = new DataView(dtAgreementSummary);
                        dv.RowFilter = "Active <> 1";
                        agreementGrid.DataSource = dv;
                        agreementGrid.DataBind();
                        break;
                    case "lnkAll":
                        // lnkAll_Click(null, null);                      
                        agreementGrid.DataSource = dtAgreementSummary;
                        agreementGrid.DataBind();
                        break;

                }
            }
        }
        protected void agreementGrid_DataFiltered(object sender, FilteredEventArgs e)
        {
            BindGrid();
        }
        protected void agreementGrid_ColumnSorted(object sender, SortingEventArgs e)
        {
            if (ViewState["Filter"] != null)
            {
                DataTable dtAgreementSummary = (DataTable)Session["AgreementSummary"];
                DataView dv = new DataView(dtAgreementSummary);
                string filter = ViewState["Filter"].ToString();
                switch (filter)
                {
                    case "lnkActive":
                        dv.RowFilter = "Active = 1";
                        agreementGrid.DataSource = dv;
                        agreementGrid.DataBind();

                        break;
                    case "lnkInActive":
                        dv = new DataView(dtAgreementSummary);
                        dv.RowFilter = "Active <> 1";
                        agreementGrid.DataSource = dv;
                        agreementGrid.DataBind();
                        break;
                    case "lnkAll":
                        agreementGrid.DataSource = dtAgreementSummary;
                        agreementGrid.DataBind();
                        break;

                }
            }
        }


    }
}