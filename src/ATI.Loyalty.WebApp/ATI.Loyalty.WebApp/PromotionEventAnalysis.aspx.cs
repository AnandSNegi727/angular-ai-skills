using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;

namespace ATI.Loyalty.WebApp
{
    public partial class PromotionEventAnalysis : System.Web.UI.Page
    {
        PromotionAnalysisManager objManager = new PromotionAnalysisManager();
        GroupPermissionInfo objGroupPermission;
        enum ActiveFilter { Active, Inactive, All }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");
            if (!IsPostBack)
            {
                pnlEventAnalysisDetail.Visible = true;
                pnlPlayerStats.Visible = false;
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
                SearchPromotion();
                Reset();
                hidTabName.Value = "Event Analysis";
                DisplayTab();
                lblMessage.Text = string.Empty;
            }
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if(!objGroupPermission.VIEWPROMOTIONANALYSIS)
            {

            }
            if (!objGroupPermission.EXPORTPLAYERSTATS)
            {
                btnExportPlayerStats.Visible = false;
            }
        }

        #region Tabs
        private void DisplayTab()
        {
            if (btnEventAnalysis.CssClass.Contains("bg-color"))
                btnEventAnalysis.RemoveCssClass("bg-color");
            if (btnPlayerStats.CssClass.Contains("bg-color"))
                btnPlayerStats.RemoveCssClass("bg-color");

            switch (hidTabName.Value)
            {
                case "Event Analysis":
                    btnEventAnalysis.AddCssClass("bg-color");
                    break;
                case "Player Stats":
                    btnPlayerStats.AddCssClass("bg-color");
                    break;

            }
        }
        protected void btnEventAnalysis_Click(object sender, EventArgs e)
        {
            hidTabName.Value = "Event Analysis";
            DisplayTab();
            pnlEventAnalysisDetail.Visible = true;
            pnlPlayerStats.Visible = false;
            //Response.Redirect("PromotionEventAnalysis.aspx");
        }
        protected void btnPlayerStats_Click(object sender, EventArgs e)
        {
            hidTabName.Value = "Player Stats";
            DisplayTab();
            pnlEventAnalysisDetail.Visible = false;
            pnlPlayerStats.Visible = true;
            //Response.Redirect("PromotionPlayerStats.aspx");
        }
        #endregion Tabs

        private void SearchPromotion()
        {
            try
            {
                lblMessage.Text = string.Empty;
                List<PromotionAnalysisEntity> list = objManager.GetAllPromotions();
                if (txtFilter.Text != "")
                    list = list.FindAll(X => X.Promotion.ToLower().Contains(txtFilter.Text.ToLower()));
                btnActive.CssClass = "LINKOFF";
                btnInActive.CssClass = "LINKOFF";
                btnAll.CssClass = "LINKOFF";
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), hidActiveFilter.Value.ToString()))
                {
                    case ActiveFilter.Active:
                        list = list.FindAll(x => x.Active);
                        btnActive.CssClass = "LINKON";
                        break;
                    case ActiveFilter.Inactive:
                        list = list.FindAll(x => !x.Active);
                        btnInActive.CssClass = "LINKON";
                        break;
                    case ActiveFilter.All:
                        btnAll.CssClass = "LINKON";
                        break;
                }
                lstPromotion.DataSource = list;
                lstPromotion.DataTextField = "Promotion";
                lstPromotion.DataValueField = "Id";
                lstPromotion.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchProperty", "PromotionEventAnalysis", ex.Message);
            }

            Reset();
        }

        protected void Reset()
        {
            txtTotalEntries.Text = string.Empty;
            txtActivatEntries.Text = string.Empty;
            txtAvailableEntries.Text = string.Empty;
            lblMessage.Text = string.Empty;
        }

        protected void lstPromotion_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
            Reset();
            PromotionAnalysisEntity objPromotionAnalysis = objManager.GetPromotionDetailById(Convert.ToInt64(lstPromotion.SelectedValue));

            txtTotalEntries.Text = objPromotionAnalysis.TotalEntries.ToString();
            txtActivatEntries.Text = objPromotionAnalysis.TotalActivatedEnties.ToString();
            txtAvailableEntries.Text = objPromotionAnalysis.TotalAvailableEnties.ToString();
            hdnPromotionId.Value = lstPromotion.SelectedValue;
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            SearchPromotion();
        }

        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            SearchPromotion();
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            SearchPromotion();
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            SearchPromotion();
        }

        private void BindPlayerStats()
        {
            try
            {
                DateTime FromDate = DateTime.Now;
                DateTime ToDate = DateTime.Now;
                if (!string.IsNullOrEmpty(txtFromDate.Text))
                    FromDate = Convert.ToDateTime(txtFromDate.Text);
                if (!string.IsNullOrEmpty(txtToDate.Text))
                    ToDate = Convert.ToDateTime(txtToDate.Text);
                DataSet ds = objManager.GetPromoEventPlayerStats(Convert.ToInt64(hdnPromotionId.Value), FromDate, ToDate, txtUserId.Text, Convert.ToInt64(ddlType.SelectedValue));
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    wdgPlayerStats.ClearDataSource();
                    wdgPlayerStats.DataSource = ds;
                    wdgPlayerStats.DataBind();
                }
                else
                {
                    wdgPlayerStats.ClearDataSource();
                    wdgPlayerStats.DataSource = null;
                    wdgPlayerStats.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPickXPromoEvent", "DashBoardPromotions", ex.Message);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindPlayerStats();
        }

        protected void btnPlayerStatsExportExcel_Click(object sender, EventArgs e)
        {
            Infragistics.Documents.Excel.WorkbookFormat excelFormat = Infragistics.Documents.Excel.WorkbookFormat.Excel2007;
            Infragistics.Documents.Excel.Workbook wBook = new Infragistics.Documents.Excel.Workbook(excelFormat);

            this.WebExcelExporter.DownloadName = "PlayerStats";
            this.WebExcelExporter.Export(this.wdgPlayerStats, wBook);
        }
    }
}