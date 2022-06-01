using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class ManualTierExpiration_popup : System.Web.UI.Page
    {
        /// <summary>
        /// The batch identifier
        /// </summary>
        private long BatchID;
        /// <summary>
        /// The batch number
        /// </summary>
        private long BatchNum;
        /// <summary>
        /// The manual tier expiration manager
        /// </summary>
        ManualTierExpirationManager _manualTierExpirationManager = new ManualTierExpirationManager();
        /// <summary>
        /// The object session information
        /// </summary>
        SessionInfo objSessionInfo = new SessionInfo();
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            RunProgressBar();

            Session["CloseBtn0"] = string.Empty;

            if (lblFailedToUpdate.Text != "0")
            {
                EnableBtnReprocess();
            }
            else
            {
                DisableBtnReprocess();
            }

            if (hdncancel.Value == "1")
                DisableBtnCancel();

        }

        /// <summary>
        /// Runs the progress bar.
        /// </summary>
        public void RunProgressBar()
        {
            BatchNum = _manualTierExpirationManager.LastRunningBatchId();
            if (BatchNum > 0)
                Timer1.Enabled = true;

        }

        /// <summary>
        /// Disables the BTN reprocess.
        /// </summary>
        private void DisableBtnReprocess()
        {
            btnReprocesFailures.Enabled = false;
            btnReprocesFailures.RemoveCssClass("btn");
            btnReprocesFailures.RemoveCssClass("large-btn");
            btnReprocesFailures.AddCssClass("InactiveCommandButton");
        }

        /// <summary>
        /// Enables the BTN reprocess.
        /// </summary>
        protected void EnableBtnReprocess()
        {
            btnReprocesFailures.Enabled = true;
            btnReprocesFailures.RemoveCssClass("InactiveCommandButton");
            btnReprocesFailures.AddCssClass("btn");
            btnReprocesFailures.AddCssClass("large-btn");
        }

        /// <summary>
        /// Disables the BTN cancel.
        /// </summary>
        protected void DisableBtnCancel()
        {
            btnCancelProcessing.Enabled = false;
            btnCancelProcessing.RemoveCssClass("btn");
            btnCancelProcessing.RemoveCssClass("large-btn");
            btnCancelProcessing.AddCssClass("InactiveCommandButton");
        }

        /// <summary>
        /// Enables the BTN cancel.
        /// </summary>
        protected void EnableBtnCancel()
        {
            btnCancelProcessing.Enabled = true;
            btnCancelProcessing.RemoveCssClass("InactiveCommandButton");
            btnCancelProcessing.AddCssClass("btn");
            btnCancelProcessing.AddCssClass("large-btn");
        }

        /// <summary>
        /// Handles the OnClick event of the btnReprocesFailures control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnReprocesFailures_OnClick(object sender, EventArgs e)
        {
            ViewState["ExpirationCommand"] = "ReprocessFailures";
            ViewState["CloseCmd"] = "CloseCmd";
            lblconfirmText.Text = "Are you sure you want to reprocess failures processing?";
            wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        /// <summary>
        /// Handles the OnClick event of the btnCancelProcessing control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelProcessing_OnClick(object sender, EventArgs e)
        {
            ViewState["ExpirationCommand"] = "CancelProcessing";
            lblconfirmText.Text = "Are you sure you want to cancel processing?";
            btnConfirm.Text = "Yes";
            wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

        }

        /// <summary>
        /// Handles the OnClick event of the btnClose control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClose_OnClick(object sender, EventArgs e)
        {
            ViewState["ExpirationCommand"] = "CloseProcessing";
            ViewState["CloseCmd"] = "CloseCmd";
            lblconfirmText.Text = "Are you sure you want to close this window?";
            wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        /// <summary>
        /// Handles the OnClick event of the btnNo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnNo_OnClick(object sender, EventArgs e)
        {
            switch ((string)ViewState["ExpirationCommand"])
            {
                case "CancelProcessing":
                    wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    lblconfirmText.Text = string.Empty;
                    break;
                case "CloseProcessing":
                    wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    lblconfirmText.Text = string.Empty;
                    Session["CloseBtn0"] = string.Empty;
                    break;
                case "ReprocessFailures":
                    wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    lblconfirmText.Text = string.Empty;
                    break;
            }
        }

        /// <summary>
        /// Handles the OnClick event of the btnConfirm control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnConfirm_OnClick(object sender, EventArgs e)
        {
            switch ((string)ViewState["ExpirationCommand"])
            {
                case "CancelProcessing":
                    BatchID = _manualTierExpirationManager.LastRunningBatchId();
                    _manualTierExpirationManager.CancelTierProcess(BatchID);
                    wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    lblconfirmText.Text = string.Empty;
                    Session["CloseBtn0"] = string.Empty;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
                    break;
                case "CloseProcessing":
                    wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    Session["CloseBtn0"] = "CloseBtn0";
                    lblconfirmText.Text = string.Empty;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
                    break;
                case "ReprocessFailures":
                    BatchID = _manualTierExpirationManager.LastRunningBatchId();
                    _manualTierExpirationManager.ReprocessFailure(BatchID);
                    wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    lblconfirmText.Text = string.Empty;
                    bar.Style["width"] = "0px";
                    BarCount.Text = "0/0 0%";
                    lblTotalClub.Text = "0";
                    lblProcessedandUpdated.Text = "0";
                    lblUpforExpiration.Text = "0";
                    lblFailedToUpdate.Text = "0";
                    btnReprocesFailures.Enabled = false;
                    btnCancelProcessing.Enabled = true;
                    Timer1.Enabled = true;
                    break;
            }
        }

        /// <summary>
        /// Handles the Ticked event of the timer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void timer_Ticked(object sender, EventArgs e)
        {
            if (BatchNum != 0)
            {
                ManualTierExpirationManager _manualTierExpirationMgr = new ManualTierExpirationManager();
                DataSet ds = _manualTierExpirationMgr.GetTierExpirationDetail_ByBatchID(BatchNum);
                var ProcessedCount = Convert.ToDecimal(ds.Tables[0].Rows[0]["ProcessedCount"]);
                var TotalCount = Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalCount"]);
                BarCount.Text = Convert.ToString(ProcessedCount + "/" + TotalCount + "   " + Math.Round((ProcessedCount / TotalCount) * 100, 2) + "%");
                lblTotalClub.Text = Convert.ToString(ds.Tables[0].Rows[0]["TotalClub"]);
                lblProcessedandUpdated.Text = Convert.ToString(ds.Tables[0].Rows[0]["Processed"]);
                lblUpforExpiration.Text = Convert.ToString(ds.Tables[0].Rows[0]["TotalCount"]);
                lblFailedToUpdate.Text = Convert.ToString(ds.Tables[0].Rows[0]["Error"]);
                if (TotalCount != ProcessedCount)
                {
                    bar.Style["width"] = ((Convert.ToInt32(ds.Tables[0].Rows[0]["ProcessedCount"]) * (300 / Convert.ToDecimal(Convert.ToString(ds.Tables[0].Rows[0]["TotalCount"]) == "0" ? 1 : Convert.ToInt32(ds.Tables[0].Rows[0]["TotalCount"])))).ToString() + "px");
                    EnableBtnCancel();
                    hdncancel.Value = "0";
                }
                else
                {
                    hdncancel.Value = "1";
                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["Error"]) > 0)
                    {
                        EnableBtnReprocess();
                    }
                    DisableBtnCancel();
                    bar.Style["width"] = "300px";
                    Timer1.Enabled = false;
                }

            }
        }
    }
}