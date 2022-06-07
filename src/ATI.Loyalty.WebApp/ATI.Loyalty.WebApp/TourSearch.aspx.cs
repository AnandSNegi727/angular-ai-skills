using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;

namespace ATI.Loyalty.WebApp
{
    public partial class TourSearch1 : System.Web.UI.Page
    {
        #region Protected Methods
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataTable dtSearch = new DataTable();
                gdSearch.DataSource = dtSearch;
                gdSearch.DataBind();
            }
            else
            {
                Control ButtonID = GetPostBackControl(this);
                if (ButtonID != null)
                {
                    if (ButtonID.ID == "btnSelect")
                    {
                        btnSelect_Click(null, null);
                    }
                    if (ButtonID.ID == "btnCancel")
                    {

                    }
                }
                    else
                    {
                        btnSearchTour_Click(null, null);
                    }
                
            }
            
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Close", "Close();", true);
        }

        public static Control GetPostBackControl(Page page)
        {
            Control control = null;

            string ctrlname = page.Request.Params.Get("__EVENTTARGET");
            if (ctrlname != null && ctrlname != string.Empty)
            {
                control = page.FindControl(ctrlname);
            }
            else
            {
                foreach (string ctl in page.Request.Form)
                {
                    Control c = page.FindControl(ctl);
                    if (c is System.Web.UI.WebControls.Button)
                    {
                        control = c;
                        break;
                    }
                }
            }
            return control;
        }

        /// <summary>
        /// Handles the Click event of the txtClear control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void txtClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        /// <summary>
        /// Handles the RowDataBound event of the gdSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="GridViewRowEventArgs"/> instance containing the event data.</param>
        protected void gdSearch_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gdSearch, "Select$" + e.Row.RowIndex);
                e.Row.ToolTip = "Click to select this row.";
            }
        }

        /// <summary>
        /// Handles the PageIndexChanging event of the scheduleGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="GridViewPageEventArgs"/> instance containing the event data.</param>
        protected void scheduleGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            // gdSearch.PageIndex = e.NewPageIndex;
            //Bind Grid
            btnSearchTour_Click(null, null);
        }

        /// <summary>
        /// Handles the Click event of the btnSearchTour control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSearchTour_Click(object sender, EventArgs e)
        {
            ScheduledTourDAL scheduledTourDAL = new ScheduledTourDAL();
            TourSearchCriteria searchCriteria = FetchSearchCriteria();
            DataTable dtResult = scheduledTourDAL.GeScheduledTourSummary(searchCriteria);
            DataColumn dcCombined = new DataColumn("Combined");
            dcCombined.Expression = string.Format("{0} + '-' + {1}", "ID", "ScheduleName");
            dtResult.Columns.Add(dcCombined);
            BindGrid(dtResult);
        }

        protected void btnSelect_Click(object sender, EventArgs e)
        {
            long selectedTourId = -1;
            if (gdSearch.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = gdSearch.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey[0].ToString();
                string[] splittedValues = onekey.ToString().Split('-');
                selectedTourId = Convert.ToInt64(splittedValues[0]);
                Session["TourId_View"] = selectedTourId;
                if (Session["ToPage"] != null && Session["ToPage"].Equals("ViewTour"))
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('VIEWTOUR');", true);
                }
                else
                {
                    Session["WasProfitabilityTourSearched"] = true;
                    if (Session["ToPage"].Equals("Profitability1"))
                    {
                        Session["Profitability1"] = onekey;
                    }
                    else
                    {
                        
                        Session["Profitability2"] = onekey;
                    }
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('PROFITABILITY');", true);
                }
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Binds the grid.
        /// </summary>
        /// <param name="searchResult">The search result.</param>
        private void BindGrid(DataTable searchResult)
        {
            gdSearch.ClearDataSource();
            gdSearch.DataSource = searchResult;
            gdSearch.DataBind();
        }

        /// <summary>
        /// Clears the controls.
        /// </summary>
        private void ClearControls()
        {
            txtAgreement.Text = string.Empty;
            txtStartDate.Text = string.Empty;
            txtOperator.Text = string.Empty;
            txtArrivalTime.Text = string.Empty;
            txtCarrier.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            txtConfirmation.Text = string.Empty;
            txtDepartTime.Text = string.Empty;
            gdSearch.ClearDataSource();
            gdSearch.DataSource = new DataTable();
            gdSearch.DataBind();
        }

        /// <summary>
        /// Fetches the search criteria.
        /// </summary>
        /// <returns></returns>
        private TourSearchCriteria FetchSearchCriteria()
        {
            TourSearchCriteria criteria = new TourSearchCriteria();
            DateTime tempDateTime;
            long tempLong;
            if (string.IsNullOrWhiteSpace(txtAgreement.Text))
            {
                criteria.Agreement = null;
            }
            else
            {
                criteria.Agreement = txtAgreement.Text;
            }
            if (string.IsNullOrWhiteSpace(txtStartDate.Text))
            {
                criteria.StartDate = null;
            }
            else
            {

                criteria.StartDate = DateTime.TryParse(txtStartDate.Text, out tempDateTime) ? tempDateTime : DateTime.MinValue;
            }
            if (string.IsNullOrWhiteSpace(txtOperator.Text))
            {
                criteria.Operator = null;
            }
            else
            {
                criteria.Operator = txtOperator.Text;
            }
            if (string.IsNullOrWhiteSpace(txtArrivalTime.Text))
            {
                criteria.ArrivalTime = null;
            }
            else
            {
                criteria.ArrivalTime = DateTime.ParseExact(txtArrivalTime.Text, "hh:mm tt", CultureInfo.InvariantCulture).TimeOfDay;
            }
            if (string.IsNullOrWhiteSpace(txtCarrier.Text))
            {
                criteria.Carrier = null;
            }
            else
            {
                criteria.Carrier = txtCarrier.Text;
            }
            if (string.IsNullOrWhiteSpace(txtEndDate.Text))
            {
                criteria.EndDate = null;
            }
            else
            {
                criteria.EndDate = DateTime.TryParse(txtEndDate.Text, out tempDateTime) ? tempDateTime : DateTime.MinValue;
            }
            if (string.IsNullOrWhiteSpace(txtConfirmation.Text) || !(Int64.TryParse(txtConfirmation.Text, out tempLong)))
            {
                criteria.Confirm = null;
            }
            else
            {
                criteria.Confirm = tempLong;

            }
            if (string.IsNullOrWhiteSpace(txtDepartTime.Text))
            {
                criteria.DepartTime = null;
            }
            else
            {
                criteria.DepartTime = DateTime.ParseExact(txtDepartTime.Text, "hh:mm tt", CultureInfo.InvariantCulture).TimeOfDay;
            }
            return criteria;
        }

        #endregion

        protected void gdSearch_PageIndexChanged(object sender, PagingEventArgs e)
        {
            ScheduledTourDAL scheduledTourDAL = new ScheduledTourDAL();
            TourSearchCriteria searchCriteria = FetchSearchCriteria();
            DataTable dtResult = scheduledTourDAL.GeScheduledTourSummary(searchCriteria);
            DataColumn dcCombined = new DataColumn("Combined");
            dcCombined.Expression = string.Format("{0} + '-' + {1}", "ID", "ScheduleName");
            dtResult.Columns.Add(dcCombined);

            gdSearch.DataSource = dtResult;
            gdSearch.DataBind();
        }

        protected void gdSearch_DataFiltered(object sender, FilteredEventArgs e)
        {
            btnSearchTour_Click(null, null);
        }

    }
}