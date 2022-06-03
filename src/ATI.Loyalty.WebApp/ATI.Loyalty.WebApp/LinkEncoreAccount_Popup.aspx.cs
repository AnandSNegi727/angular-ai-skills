using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Web.UI;
using BUSINESS.Utitlity;
using System.Data;

namespace ATI.Loyalty.WebApp
{
    public partial class LinkEncoreAccount_Popup : System.Web.UI.Page
    {
        long playerID = 0;
        PlayerManager objPlayerManager = new PlayerManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            playerID = Convert.ToInt64(Session["PlayerId"]);
        }

        protected void btnSearchPlayerEncoreId_Click(object sender, EventArgs e)
        {
            //SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            //try
            //{
            //    if (!string.IsNullOrEmpty(txtPlayerEncoreId.Text))
            //    {
            //        bool isParsed = false;                    
            //        string EncoreId = CardReader.GetEncoreID(txtPlayerEncoreId.Text.Trim(), out isParsed);
            //        txtPlayerEncoreId.Visible = false;
            //        if (EncoreId != null && EncoreId != "")
            //        {
            //            DataSet dsCheckCardTrack = objPlayerManager.CheckDuplicateEncoreId(playerID, null, txtPlayerEncoreId.Text.Trim());
            //            if (dsCheckCardTrack != null && dsCheckCardTrack.Tables.Count > 0)
            //            {
            //                if (Convert.ToString(dsCheckCardTrack.Tables[0].Rows[0]["Result"]) == "1")
            //                {
            //                    ViewState["EncoreId"] = null;
            //                    txtPlayerEncoreId.Visible = true;
            //                    lblErrorMessage.Visible = true;
            //                    lblErrorMessage.Text = Convert.ToString(dsCheckCardTrack.Tables[0].Rows[0]["Messages"]);
            //                    lblErrorMessage.Style.Add(HtmlTextWriterStyle.MarginLeft, "150px");
            //                }
            //                else
            //                {
            //                    ViewState["EncoreId"] = Convert.ToString(txtPlayerEncoreId.Text.Trim());
            //                    wdwConfirmation.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            //                    txtDisplayEncoreId.Text = Convert.ToString(Convert.ToInt64(EncoreId));
            //                }
            //            }

            //        }
            //        else
            //        {
            //            ViewState["EncoreId"] = null;   
            //            txtPlayerEncoreId.Visible = true;
            //            lblErrorMessage.Visible = true;
            //            lblErrorMessage.Text = "The card swipe data was not recognized. The card may be damaged or invalid.";
            //            lblErrorMessage.Style.Add(HtmlTextWriterStyle.MarginLeft, "85px");
            //        }
            //    }
            //    else
            //    {
            //        lblErrorMessage.Visible = true;
            //        lblErrorMessage.Text = "Please swipe card.";
            //        lblErrorMessage.Style.Add(HtmlTextWriterStyle.MarginLeft, "219px");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    ErrorLoggerDAL.ErrorLog("LinkEncoreAccount_Popup", "imgSearchPlayerEncoreId_Click", ex.Message);
            //}
            //finally
            //{
            //    txtPlayerEncoreId.Text = string.Empty;  
            //}
        }

        protected void btnPopupConfirm_Click(object sender, EventArgs e)
        {
            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            try
            {
                lblError.Visible = false;
                lblError.InnerText = string.Empty;
                if (!string.IsNullOrEmpty(txtDisplayEncoreId.Text))
                {
                    if ((txtDisplayEncoreId.Text).Length <= 12)
                    {
                        DataSet CheckDuplicate = objPlayerManager.CheckDuplicateEncoreId(playerID, Convert.ToString(Convert.ToInt64(txtDisplayEncoreId.Text)), null);

                        if (CheckDuplicate != null && CheckDuplicate.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(CheckDuplicate.Tables[0].Rows[0]["Result"]) == 1)
                            {
                                lblError.Visible = true;
                                lblError.InnerText = CheckDuplicate.Tables[0].Rows[0]["Messages"].ToString();
                            }
                            else
                            {
                                if (ViewState["EncoreId"] != null)
                                {
                                    long regValue = objPlayerManager.InsertCardTrackData(Convert.ToString(ViewState["EncoreId"]), playerID, objSessionInfo.LoginName);
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayeEncoreId", "Success();", true);
                                    txtPlayerEncoreId.Text = string.Empty;
                                    txtDisplayEncoreId.Text = string.Empty;
                                    ViewState["EncoreId"] = null;
                                }
                            }
                        }
                    }
                    else
                    {
                        lblError.Visible = true;
                        lblError.InnerText = "Please provide valid encore id";
                    }
                }
                else
                {
                    lblError.Visible = true;
                    lblError.InnerText = "Please enter Encore ID";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LinkEncoreAccount_Popup", "imgSearchPlayerEncoreId_Click", ex.Message);
            }
        }

        protected void btnPopupOverride_Click(object sender, EventArgs e)
        {
            txtDisplayEncoreId.Enabled = true;
            lblError.Visible = false;
            lblError.InnerText = string.Empty;
        }
    }
}