using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.Framework.Data;
using Infragistics.Web.UI.GridControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class CorporateRewardPlayerSearch : System.Web.UI.Page
    {
        static IDPair rows;

        #region Protected Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserSessionData"] == null)
                {
                    Response.Redirect("Login.aspx");
                }
                if (!IsPostBack)
                {
                    BindGrid(new List<PlayerSearchDetails>());
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "CorporateRewardPlayerSearch.aspx.cs", ex.Message);
            }
        }
        protected void btnSearchClick(object sender, EventArgs e)
        {            
            try
            {
                string externalPlayerID = string.Empty;
                PlayerSearchCriteria criteria = new PlayerSearchCriteria();
                criteria.UniversalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtPlayerID.Text, out externalPlayerID);
                criteria.FirstName = txtFirstName.Text;
                criteria.LastName = txtLastName.Text;
                criteria.Tier = -1;
                DateTime tempDOB;
                criteria.DOB = string.IsNullOrWhiteSpace(txtDOB.Text) || !DateTime.TryParse(txtDOB.Text.Trim(), out tempDOB) ? DateTime.MinValue : tempDOB;
                ScheduledTourDAL dal = new ScheduledTourDAL();
                List<PlayerSearchDetails> players = dal.GetPlayerDetails(criteria);

                BindGrid(players);
                updPanl.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSearchClick", "CorporateRewardPlayerSearch.aspx.cs", ex.Message);
            }
        }
        protected void gdSearch_OnPageIndexChanged(object sender, PagingEventArgs e)
        {
            BindGridAfterPagingAndFiltering();
        }
        protected void gridSearch_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            rows = e.CurrentSelectedRows.GetIDPair(0);
        }
        protected void btnSelect_Click(object sender, EventArgs e)
        {
            try
            {
                if (gdSearch.Behaviors.Selection.SelectedRows.Count < 1)
                    return;
                string universalPlayerID = ((object[])(rows["key"]))[0].ToString();
                GridRecord one = gdSearch.Behaviors.Selection.SelectedRows[0];
                var onekey = ((DataRecord)one.DataItem).GetValue("FirstName");
                var twokey = ((DataRecord)one.DataItem).GetValue("LastName");
                Session["Selected_Player_FullName"] = onekey.ToString().Trim() + " " + twokey.ToString().Trim();
                Session["Selected_CorporateReward_Player"] = universalPlayerID;
                rows = null;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerAssign", "PlayerAssign();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSelect_Click", "CorporateRewardPlayerSearch.aspx.cs", ex.Message);
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "closePopUp", "closePopUp();", true);
        }
        #endregion

        #region Private Methods
        private void BindGrid(List<PlayerSearchDetails> players)
        {
            gdSearch.DataSource = players;
            gdSearch.DataBind();
        }
        #endregion

        protected void gdSearch_DataFiltered(object sender, FilteredEventArgs e)
        {
            try
            {
                if (gdSearch.Rows.Count > 0)
                    BindGridAfterPagingAndFiltering();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("gdSearch_DataFiltered", "CorporateRewardPlayerSearch.aspx.cs", ex.Message);
            }
        }

        protected void gdSearch_ColumnSorted(object sender, SortingEventArgs e)
        {
            try
            {
                if (gdSearch.Rows.Count > 0)
                    BindGridAfterPagingAndFiltering();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("gdSearch_ColumnSorted", "CorporateRewardPlayerSearch.aspx.cs", ex.Message);
            }
        }

        private void BindGridAfterPagingAndFiltering()
        {
            try
            {
                PlayerSearchCriteria criteria = new PlayerSearchCriteria();
                criteria.UniversalPlayerID = txtPlayerID.Text;
                criteria.FirstName = txtFirstName.Text;
                criteria.LastName = txtLastName.Text;
                criteria.Tier = -1;
                DateTime tempDOB;
                criteria.DOB = string.IsNullOrWhiteSpace(txtDOB.Text) || !DateTime.TryParse(txtDOB.Text.Trim(), out tempDOB) ? DateTime.MinValue : tempDOB;
                ScheduledTourDAL dal = new ScheduledTourDAL();
                List<PlayerSearchDetails> players = dal.GetPlayerDetails(criteria);

                BindGrid(players);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("gdSearch_ColumnSorted", "CorporateRewardPlayerSearch.aspx.cs", ex.Message);
            }
        }
    }
}