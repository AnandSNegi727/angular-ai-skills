using System;
using System.Web.UI;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_AdjustmentTransactionPopup : BaseUserControl
    {
        private const string NotAvailable = "N/A";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
            }
        }

        #region Adjustment popup 

        public void BindNonCompModalAndShowPopup(AdjustmentTransactionUIModel adjustmentTransactionUIModel, bool isRedeemNonCompPopup = false)
        {
            lblOutlet.Text = isRedeemNonCompPopup ? Localize("OUTLET_COLON") : Localize("OUTLET_EGM_COLON");
            txtTransactionType.Text = adjustmentTransactionUIModel.TransactionType;
            txtTransactionDate.Text = adjustmentTransactionUIModel.TransactionDateTime.ToString();
            txtAmount.Text = adjustmentTransactionUIModel.Amount;            
            outletDiv.Visible = isRedeemNonCompPopup;
            externalUserDiv.Visible = isRedeemNonCompPopup;
            txtOutlet.Text = adjustmentTransactionUIModel.Outlet ?? NotAvailable;
            txtGamingDate.Text = adjustmentTransactionUIModel.GamingDate.ToShortDateString();
            txtProperty.Text = adjustmentTransactionUIModel.PropertyName;
            txtBucketView.Text = adjustmentTransactionUIModel.Bucket;
            txtReason.Text = adjustmentTransactionUIModel.Reason;
            txtExternalUser.Text = adjustmentTransactionUIModel.ExternalUser ?? NotAvailable;
            dvComment.Visible = !isRedeemNonCompPopup;
            txtComment.Text = adjustmentTransactionUIModel.Comment;
            txtComment.ToolTip = adjustmentTransactionUIModel.Comment;

            string header = Localize("VIEW_DETAIL_HEADER");
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowNonCompModal('" + header + "','"+ txtTransactionType.Text + "');", true);
            upNonCompModal.Update();
        }

        #endregion

    }

}
