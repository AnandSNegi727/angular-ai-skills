using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class ManualTierExpiration : System.Web.UI.Page
    {
        private bool status;
        private long BatchID;
        private long BatchNum;
        ManualTierExpirationManager _manualTierExpirationManager = new ManualTierExpirationManager();
        SessionInfo objSessionInfo = new SessionInfo();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");

            if (Session["UserSessionData"] != null)
            {
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
            }
            if (!IsPostBack)
            {
                wdgOverride.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                wdgExpireTierConfiramation.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                BindTierExpiration();
                status = _manualTierExpirationManager.LastRunningBatchStatus();
                if (status && (string)Session["CloseBtn0"] != "CloseBtn0")
                {
                    wdgOverride.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    wdgExpireTierConfiramation.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "TierExpirationPop", "TierExpirationPopup();", true);
                    BatchID = _manualTierExpirationManager.LastRunningBatchId();
                    BatchNum = _manualTierExpirationManager.LastRunningBatchId();
                }

                Session["CloseBtn0"] = string.Empty;
            }

            BindTierExpiration();
        }

        private void BindTierExpiration()
        {
            DataSet dsManualTierExpiration = new DataSet();
            dsManualTierExpiration = _manualTierExpirationManager.GetManualTierExpiratinConfigValue();
            if (dsManualTierExpiration != null && dsManualTierExpiration.Tables.Count > 0)
            {
                txtTierExpirationReq.Text = Convert.ToString(dsManualTierExpiration.Tables[0].Rows[0]["ManualTierExpiration"]);
                txtTierExpirationThres.Text = Convert.ToString(dsManualTierExpiration.Tables[0].Rows[0]["TierExpirationThres"]);
            }
            else
            {
                txtTierExpirationReq.Text = "NO";
                txtTierExpirationThres.Text = "NO";
            }
            if (txtTierExpirationThres.Text == "YES" && txtTierExpirationReq.Text == "YES")
            {
                btnTierExpiration.Enabled = true;
                btnTierExpiration.RemoveCssClass("InactiveCommandButton");
                btnTierExpiration.AddCssClass("btn");
                btnTierExpiration.AddCssClass("small");

            }
            else
            {
                btnTierExpiration.Enabled = false;
                btnTierExpiration.RemoveCssClass("btn");
                btnTierExpiration.RemoveCssClass("small");
                btnTierExpiration.AddCssClass("InactiveCommandButton");
            }
        }

        protected void ucOverride1_OnCancel(object sender, EventArgs e)
        {
            ucOverride1.OverrideTypeID = (long)OverRideType.ManualTierExpiration;
            wdgOverride.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void btnProceedCancel_OnClick(object sender, EventArgs e)
        {
            wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            Session["Invalidpassword"] = string.Empty;
        }

        protected void btnTierExpiration_OnClick(object sender, EventArgs e)
        {
            bool result = _manualTierExpirationManager.CheckTierExpiration();
            if (!result)
            {
                wdgExpireTierConfiramation.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                ViewState["ExpirationCommand"] = "NoExpireTier";
            }
            else
            {
                status = _manualTierExpirationManager.LastRunningBatchStatus();
                if (status)
                {
                    wdgOverride.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    wdgExpireTierConfiramation.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "TierExpirationPop", "TierExpirationPopup();", true);
                }
                else
                {
                    wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
                
            }
        }

        protected void btnProceed_OnClick(object sender, EventArgs e)
        {
            Session["Invalidpassword"] = string.Empty;
            wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            ucOverride1.OverrideTypeID = (long)OverRideType.ManualTierExpiration;
            if (ucOverride1.ShowUI)
                wdgOverride.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        protected void ucOverride1_OnOK(object sender, OverrideEventArgs e)
        {
            try
            {
                if ((string)Session["Invalidpassword"] != "InvalidPass")
                {
                    wdgOverride.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    status = _manualTierExpirationManager.LastRunningBatchStatus();
                    if (!status)
                    {
                        long result = _manualTierExpirationManager.TierExpirationBatchInsert(objSessionInfo.LoginName);
                        if (result == 0)
                        {
                            wdgExpireTierConfiramation.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                            lblconfirmText.Text = "The tier expiration process could not be started. Please contact technical support.";
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "TierExpirationPop", "TierExpirationPopup();", true);
                        }
                    }
                    else
                    {

                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "TierExpirationPop", "TierExpirationPopup();", true);
                    }

                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DoOverrideAction", GetType().Name, ex.Message);
            }
        }


        protected void btnConfirm_OnClick(object sender, EventArgs e)
        {
            wdgOverride.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            wdgExpireTierConfiramation.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            lblconfirmText.Text = "There are no expired tiers available.";
        }
        
    }
}