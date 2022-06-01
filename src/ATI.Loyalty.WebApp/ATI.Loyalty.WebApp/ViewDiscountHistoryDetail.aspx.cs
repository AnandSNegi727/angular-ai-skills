using BUSINESS.Manager;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ViewDiscountHistoryDetail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                if(Session["DiscountHistoryID"] != null)
                {
                    GetDiscountHistory(Convert.ToInt64(Session["DiscountHistoryID"].ToString()));
                }
            }
        }

        private void ResetControls()
        {
            txtDiscountName.Text = string.Empty;
            txtDiscountStatus.Text = string.Empty;
            txtTransactionDate.Text = string.Empty;
            txtGamingDate.Text = string.Empty;
            txtTotalAmount.Text = string.Empty;
            txtDiscountAmount.Text = string.Empty;
            txtFlatAmount.Text = string.Empty;
            txtDiscountPercentage.Text = string.Empty;
            txtProperty.Text = string.Empty;
            txtOutlet.Text = string.Empty;
            txtRevenueCenter.Text = string.Empty;
            txtTerminal.Text = string.Empty;
            txtUser.Text = string.Empty;
        }

        private void GetDiscountHistory(long DiscountHistoryID)
        {
            DiscountManager discMgr = new DiscountManager();
            DiscountDetail dsDetail = new DiscountDetail();
            List<DiscountDetail> lstDsDetail = new List<DiscountDetail>();
            if (Session["str_UniversalPlayerID"] != null)
            {
                lstDsDetail = discMgr.GetDiscountHistory(Convert.ToString(Session["str_UniversalPlayerID"]), DiscountHistoryID);
            }
            if (lstDsDetail != null && lstDsDetail.Count > 0)
            {
                dsDetail = lstDsDetail[0];
                txtDiscountName.Text = dsDetail.DiscountName;
                txtDiscountStatus.Text = dsDetail.Status;
                txtTransactionDate.Text = dsDetail.StartDate == DateTime.MinValue ? string.Empty : dsDetail.StartDate.ToString();
                txtGamingDate.Text = dsDetail.EndDate == DateTime.MinValue ? string.Empty : dsDetail.EndDate.ToString();
                txtTotalAmount.Text = Math.Round(dsDetail.TotalAmount,2).ToString();
                txtDiscountAmount.Text = Math.Round(dsDetail.DiscountAmount,2).ToString();
                txtFlatAmount.Text = Math.Round(dsDetail.FlatAmount,2).ToString();
                txtDiscountPercentage.Text = Math.Round(dsDetail.Percentage,2).ToString();
                txtProperty.Text = dsDetail.Property;
                txtOutlet.Text = dsDetail.OutletID;
                txtRevenueCenter.Text = dsDetail.RevenueCenter;
                txtTerminal.Text = dsDetail.TerminalID;
                txtUser.Text = dsDetail.UserID;
                string title = string.Format("Discount History - [ {0} ]", dsDetail.DiscountName);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetGrandParentElementValue", "SetGrandParentElementValue('" + title + "');", true);
            }
        }
    }
}