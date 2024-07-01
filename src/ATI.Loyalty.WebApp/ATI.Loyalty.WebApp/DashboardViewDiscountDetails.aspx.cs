using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Entity;
using BUSINESS.Manager;
using Infragistics.Web.UI.GridControls;
using Infragistics.Web.UI.Framework.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;


namespace ATI.Loyalty.WebApp
{
    public partial class DashboardViewDiscountDetails : BasePage
    {
        #region Private Variables
        GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfoPage = null;
        #endregion

        #region Protected Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserSessionData"] == null)
            {
                Response.Redirect("Login.aspx", false);
            }

            if (Session[GlobalConstants.PLAYERID] == null)
            {
                Response.Redirect("Home.aspx", true);
            }

            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (this.ValidatePageOnInitialization("VIEWPLAYERDISCOUNTS", "Discounts", ref _objSessionInfoPage, ref _objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    if (_objGroupPermission.VIEWPLAYERDISCOUNTS)
                    {
                        btnAvailableDiscounts.Visible = true;
                        btnDiscountHistory.Visible = true;
                        BindAvailableDiscountGrid();
                    }
                    else
                    {
                        btnAvailableDiscounts.Visible = false;
                        btnDiscountHistory.Visible = false;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
                        Response.Redirect("Error.aspx");
                    }
                }
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected void btnDiscountHistory_Click(object sender, EventArgs e)
        {
            btnDiscountHistory.AddCssClass("btn-info");
            btnDiscountHistory.RemoveCssClass("btn-outline-info");

            btnAvailableDiscounts.AddCssClass("btn-outline-info");
            btnAvailableDiscounts.RemoveCssClass("btn-info");
            BindDiscountHistoryGrid();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
        }

        protected void btnAvailableDiscounts_Click(object sender, EventArgs e)
        {
            btnAvailableDiscounts.AddCssClass("btn-info");
            btnAvailableDiscounts.RemoveCssClass("btn-outline-info");

            btnDiscountHistory.RemoveCssClass("btn-info");
            btnDiscountHistory.AddCssClass("btn-outline-info");

            BindAvailableDiscountGrid();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
        }

        #endregion

        #region Private Methods
        private void BindAvailableDiscountGrid()
        {
            whdgDiscountHistory.Enabled = false;
            whdgDiscountHistory.Visible = false;
            whdgAvailableDiscounts.Enabled = true;
            whdgAvailableDiscounts.Visible = true;

            List<DiscountDetail> discountDetail = new List<DiscountDetail>();
            DiscountManager dsManager = new DiscountManager();
            if (Session["str_UniversalPlayerID"] != null)
            {
                discountDetail = dsManager.GetAvailableDiscount(Convert.ToString(Session["str_UniversalPlayerID"]));
                whdgAvailableDiscounts.DataSource = discountDetail;
                whdgAvailableDiscounts.DataBind();
            }
        }

        private void BindDiscountHistoryGrid()
        {
            whdgAvailableDiscounts.Enabled = false;
            whdgAvailableDiscounts.Visible = false;
            whdgDiscountHistory.Enabled = true;
            whdgDiscountHistory.Visible = true;
            List<DiscountDetail> discountDetail = new List<DiscountDetail>();
            DiscountManager dsManager = new DiscountManager();
            if (Session["str_UniversalPlayerID"] != null)
            {
                discountDetail = dsManager.GetDiscountHistory(Convert.ToString(Session["str_UniversalPlayerID"]), 0);
                whdgDiscountHistory.DataSource = discountDetail;
                whdgDiscountHistory.DataBind();
            }
        }
        #endregion

        protected void whdgAvailableDiscounts_PageIndexChanged(object sender, PagingEventArgs e)
        {
            btnAvailableDiscounts_Click(null, null);
        }
        protected void whdgAvailableDiscounts_ColumnSorted(object sender, SortingEventArgs e)
        {
            btnAvailableDiscounts_Click(null, null);
        }
        protected void whdgAvailableDiscounts_DataFiltered(object sender, FilteredEventArgs e)
        {
            btnAvailableDiscounts_Click(null, null);
        }

        protected void whdgDiscountHistory_PageIndexChanged(object sender, PagingEventArgs e)
        {
            btnDiscountHistory_Click(null, null);
        }

        protected void whdgDiscountHistory_DataFiltered(object sender, FilteredEventArgs e)
        {
            btnDiscountHistory_Click(null, null);
        }
        protected void whdgDiscountHistory_ColumnSorted(object sender, SortingEventArgs e)
        {
            btnDiscountHistory_Click(null, null);
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            if (whdgAvailableDiscounts.Enabled && whdgAvailableDiscounts.Visible)
            {
                if (whdgAvailableDiscounts.Behaviors.Selection.SelectedRows.Count < 1) return;
                GridRecord one = whdgAvailableDiscounts.Behaviors.Selection.SelectedRows[0];
                var onekey = ((DataRecord)one.DataItem).GetValue("DiscountID");
                Session["DiscountID"] = Convert.ToInt64(onekey.ToString());
                string discountName = ((DataRecord)one.DataItem).GetValue("DiscountName").ToString();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('AVAILABLEDISCOUNT','" + discountName + "');", true);
                btnAvailableDiscounts_Click(null, null);
            }
            else
            {
                if (whdgDiscountHistory.Behaviors.Selection.SelectedRows.Count < 1) return;
                GridRecord two = whdgDiscountHistory.Behaviors.Selection.SelectedRows[0];
                var twokey = ((DataRecord)two.DataItem).GetValue("DiscountHistoryID");
                string discountName = ((DataRecord)two.DataItem).GetValue("DiscountName").ToString();
                Session["DiscountHistoryID"] = Convert.ToInt64(twokey.ToString());
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('DISCOUNTHISTORY', '" + discountName + "' );", true);
                btnDiscountHistory_Click(null, null);
            }

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
        }

    }
}