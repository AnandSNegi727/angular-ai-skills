using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using Infragistics.Web.UI.GridControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp
{
    public partial class ScheduleTourSearch : System.Web.UI.Page
    {
        static IDPair rows;

        protected void Page_Load(object sender, EventArgs e)
        {
            BindGrid(null);
            if (!IsPostBack)
            {
                PopulateTier();
                BindGrid(new List<PlayerSearchDetails>());
            }
        }

        protected void grdSearch_OnPageIndexChanged(object sender, PagingEventArgs e)
        {
            PlayerSearchCriteria criteria = new PlayerSearchCriteria();
            criteria.UniversalPlayerID = txtUniversalId.Text;
            criteria.Address = txtAddress.Text;
            criteria.FirstName = txtFirstName.Text;
            criteria.City = txtCity.Text;
            criteria.LastName = txtLastName.Text;
            criteria.State = txtState.Text;
            DateTime tempDOB;
            criteria.DOB = string.IsNullOrWhiteSpace(txtDOB.Text) || !DateTime.TryParse(txtDOB.Text.Trim(), out tempDOB) ? DateTime.MinValue : tempDOB;
            criteria.Tier = Convert.ToInt64(ddlTier.SelectedValue);

            ScheduledTourDAL dal = new ScheduledTourDAL();
            List<PlayerSearchDetails> players = dal.GetPlayerDetails(criteria);

            BindGrid(players);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "hideProgressBar", "hideProgressBar();", true);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            PlayerSearchCriteria criteria = new PlayerSearchCriteria();
             string externalPlayerID = string.Empty;
            criteria.UniversalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtUniversalId.Text.Trim(),out externalPlayerID);
            criteria.Address = txtAddress.Text;
            criteria.FirstName = txtFirstName.Text;
            criteria.City = txtCity.Text;
            criteria.LastName = txtLastName.Text;
            criteria.State = txtState.Text;
            DateTime tempDOB;
            criteria.DOB = string.IsNullOrWhiteSpace(txtDOB.Text) || !DateTime.TryParse(txtDOB.Text.Trim(), out tempDOB) ? DateTime.MinValue : tempDOB;
            criteria.Tier = Convert.ToInt64(ddlTier.SelectedValue);

            ScheduledTourDAL dal = new ScheduledTourDAL();
            List<PlayerSearchDetails> players = dal.GetPlayerDetails(criteria);

            BindGrid(players);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "hideProgressBar", "hideProgressBar();", true);
        }

        protected void btnSelect_Click(object sender, EventArgs e)
        {
            if (gridSearch.Behaviors.Selection.SelectedRows.Count < 1)
                return;
            string universalPlayerID = ((object[])(rows["key"]))[0].ToString();
            Session["Selected_Tour_Player"] = new List<string> { universalPlayerID };
            rows = null;
            
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp();", true);
        }

        protected void gridSearch_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            rows = e.CurrentSelectedRows.GetIDPair(0);
        }

        #region Private Methods

        private void PopulateTier()
        {
            DataSet ds = EnrollPlayerDAL.GetTierList();
            if (ds != null && ds.Tables[0] != null)
            {
                DataTable table = ds.Tables[0];
                DataRow defaultRow = table.NewRow();
                defaultRow["TierName"] = "Select";
                defaultRow["TierID"] = -1;
                table.Rows.InsertAt(defaultRow, 0);
                ddlTier.DataSource = ds.Tables[0];
                ddlTier.DataTextField = "TierName";
                ddlTier.DataValueField = "TierID";
                ddlTier.DataBind();
            }
        }

        /// <summary>
        /// Binds the grid.
        /// </summary>
        private void BindGrid(List<PlayerSearchDetails> players)
        {
            gridSearch.DataSource = players;
            gridSearch.DataBind();
        }
        #endregion

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp();", true);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtUniversalId.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtState.Text = string.Empty;
            txtDOB.Text = string.Empty;
            ddlTier.SelectedValue = "-1";
            gridSearch.ClearDataSource();
            gridSearch.DataBind();
        }

    }

    
}