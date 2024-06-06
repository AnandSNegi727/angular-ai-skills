using BUSINESS.DAL;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;


namespace ATI.Loyalty.WebApp
{
    public partial class CampaignEmailNotification : BasePage
    {
        GroupPermissionInfo _objGroupPermission;
        private readonly CampaignNotificationManager _manager = new CampaignNotificationManager();
        SessionInfo _objGetSessionInfo;
        private List<LetterTemplateToken> _objTokens;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            { if (this.ValidatePageOnInitialization("MANAGEEMAILNOTIFICATIONS", "MANAGE EMAIL NOTIFICATIONS", ref _objGetSessionInfo, ref _objGroupPermission, CommonPopup))
                {
                    #region Permissions
                    if (!_objGroupPermission.MANAGEEMAILNOTIFICATIONS)
                    {
                        btnSaveEmail.Enabled = false;
                        btnSavePrePostApproval.Enabled = false;
                    }
                    #endregion

                    #region Is Not Postback
                    if (!IsPostBack)
                    {

                        pnlEmailAddress.Visible = true;
                        btnEmailAddress.AddCssClass("active");
                        btnPreApproval.RemoveCssClass("active");
                        btnPostApproval.RemoveCssClass("active");
                        BindSideList(null);
                        btnSaveEmail.Enabled = false;
                    }
                    if (_objTokens == null) _objTokens = _manager.GetEmailNotificationTemplateToken();
                    #endregion
                    lblPrePostMsg.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "CampaignEmailNotification", ex.Message);
            }
        }


        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected void btnEmailAddress_Click(object sender, EventArgs e)
        {
            try
            {
                pnlEmailAddress.Visible = true;
                btnAdd.Visible = true;
                pnlPostApproval.Visible = pnlPrePostApproval.Visible = false;
                btnEmailAddress.AddCssClass("active");
                btnPreApproval.RemoveCssClass("active");
                btnPostApproval.RemoveCssClass("active");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnEmailAddress_Click", "CampaignEmailNotification", ex.Message);
            }
        }

        protected void btnPreApproval_Click(object sender, EventArgs e)
        {
            try
            {

                txtTemplateHtml.Text = string.Empty;
                lblMsgHeader.Text = "Create the Pre-Approval message using the text and token controls below";
                pnlPrePostApproval.Visible = true;
                btnAdd.Visible = false;
                pnlPostApproval.Visible = pnlEmailAddress.Visible = false;
                btnEmailAddress.RemoveCssClass("active");
                btnPreApproval.AddCssClass("active");
                btnPostApproval.RemoveCssClass("active");
                BindToken();
                hdnPrePostApproval.Value = "PREAPPROVAL";
                BindPrePostTemplate();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPreApproval_Click", "CampaignEmailNotification", ex.Message);
            }
        }

        protected void btnPostApproval_Click(object sender, EventArgs e)
        {
            try
            {
                txtTemplateHtml.Text = string.Empty;
                lblMsgHeader.Text = "Create the Post-Approval message using the text and token controls below";
                pnlPrePostApproval.Visible = true;
                btnAdd.Visible = false;
                pnlPostApproval.Visible = pnlEmailAddress.Visible = false;
                btnEmailAddress.RemoveCssClass("active");
                btnPreApproval.RemoveCssClass("active");
                btnPostApproval.AddCssClass("active");
                BindToken();
                hdnPrePostApproval.Value = "POSTAPPROVAL";
                BindPrePostTemplate();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPostApproval_Click", "CampaignEmailNotification", ex.Message);
            }
        }

        void BindToken()
        {
            try
            {
                List<CampaignEmailNotificationToken> objCampaignEmailToken = new List<CampaignEmailNotificationToken>();
                objCampaignEmailToken.Add(new CampaignEmailNotificationToken { TokenHeader = "<Campaign Name>", TokenValue = "<Campaign Name>" });
                objCampaignEmailToken.Add(new CampaignEmailNotificationToken { TokenHeader = "<Campaign Code>", TokenValue = "<Campaign Code>" });
                objCampaignEmailToken.Add(new CampaignEmailNotificationToken { TokenHeader = "<Campaign ID>", TokenValue = "<Campaign ID>" });
                objCampaignEmailToken.Add(new CampaignEmailNotificationToken { TokenHeader = "<Start Date>", TokenValue = "<Start Date>" });
                objCampaignEmailToken.Add(new CampaignEmailNotificationToken { TokenHeader = "<Start Time>", TokenValue = "<Start Time>" });
                objCampaignEmailToken.Add(new CampaignEmailNotificationToken { TokenHeader = "<End Date>", TokenValue = "<End Date>" });
                objCampaignEmailToken.Add(new CampaignEmailNotificationToken { TokenHeader = "<End Time>", TokenValue = "<End Time>" });
                objCampaignEmailToken.Add(new CampaignEmailNotificationToken { TokenHeader = "<Property/Property Groups>", TokenValue = "<Property/Property Groups>" });
                objCampaignEmailToken.Add(new CampaignEmailNotificationToken { TokenHeader = "<Status>", TokenValue = "<Status>" });
                StringBuilder sbHTML = new StringBuilder();
                foreach (CampaignEmailNotificationToken one in objCampaignEmailToken)
                {
                    sbHTML.AppendFormat("<tr><td><input type=\"button\" class=\"btn btn-sm btn-success\" onclick=\"insertObject('{1}');\" value=\"Insert\" /></td><td></td><td>{0}</td></tr>", HTMLToken(one.TokenHeader), one.TokenValue);
                }
                litTokensHTML.Text = sbHTML.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindToken", "CampaignEmailNotification", ex.Message);
            }
        }

        protected void btnAdd_Click(object sender,EventArgs e)
        {
            try
            {
                ResetCtrl();
                if (!_objGroupPermission.MANAGEEMAILNOTIFICATIONS)
                    btnSaveEmail.Enabled = false;
                else
                    btnSaveEmail.Enabled = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAdd_Click", "CampaignEmailNotification", ex.Message);
            }
        }



        private void BindSideList(long? ID)
        {
            try
            {
                bool? status = null;
                if (!string.IsNullOrEmpty(hdnActiveStatus.Value))
                {
                    status = Convert.ToBoolean(hdnActiveStatus.Value);
                }

                lstDisplayName.DataSource = _manager.GetAllNotificationEmail(ID, status, txtFilter.Text);
                lstDisplayName.DataTextField = "DisplayName";
                lstDisplayName.DataValueField = "ID";
                lstDisplayName.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindSideList", "CampaignEmailNotification", ex.Message);
            }
        }

        protected void lstDisplayName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblErrorMsg.Text = "";
                CampaignNotificationEmail obj = _manager.GetAllNotificationEmail(Convert.ToInt64(lstDisplayName.SelectedValue), null, null).FirstOrDefault();
                if (obj != null)
                {
                    hdnEmailAddID.Value = Convert.ToString(obj.ID);
                    txtDisplayName.Text = obj.DisplayName;
                    txtEmailAddress.Text = obj.EmailAddress;
                    chkActive.Checked = obj.Active;

                    if (_objGroupPermission.MANAGEEMAILNOTIFICATIONS)
                        btnSaveEmail.Enabled = true;
                    else
                        btnSaveEmail.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstDisplayName_SelectedIndexChanged", "CampaignEmailNotification", ex.Message);
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblErrorMsg.Text = "";
            hdnActiveStatus.Value = string.Empty;
            if (ddlStatus.SelectedItem.Text.Equals("Active", StringComparison.InvariantCultureIgnoreCase))
            {
                hdnActiveStatus.Value = "true";
            }
            if (ddlStatus.SelectedItem.Text.Equals("Inactive", StringComparison.InvariantCultureIgnoreCase))
            {

                hdnActiveStatus.Value = "false";
            }
            BindSideList(null);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                hdnEmailAddID.Value = "";
                chkActive.Checked = true;
                txtDisplayName.Text = "";
                txtEmailAddress.Text = "";
                lblErrorMsg.Text = "";
                txtFilter.Text = "";
                btnSaveEmail.Enabled = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnCancel_Click", "CampaignEmailNotification", ex.Message);
            }
        }

        protected void btnSaveEmail_Click(object sender, EventArgs e)
        {
            try
            {
                _objGetSessionInfo = new SessionInfo();
                if (Session["UserSessionData"] != null)
                {
                    _objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                }

                if (IsValidate())
                {
                    CampaignNotificationEmail obj = new CampaignNotificationEmail();
                    obj.ID = Convert.ToInt64(hdnEmailAddID.Value);
                    obj.Active = chkActive.Checked;
                    obj.DisplayName = txtDisplayName.Text;
                    obj.EmailAddress = txtEmailAddress.Text;
                    obj.CreatedBy = _objGetSessionInfo.LoginName;
                    Int64 result = _manager.InsertUpdateNotificationEmail(obj);
                    if (result > 0)
                    {
                        ResetCtrl();
                        lblErrorMsg.Text = "Successfully Added";
                        lblErrorMsg.ForeColor = System.Drawing.Color.Green;
                    }
                    BindSideList(null);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSaveEmail_Click", "CampaignEmailNotification", ex.Message);
            }
        }

        void ResetCtrl()
        {
            try
            {
                txtDisplayName.Text = "";
                txtEmailAddress.Text = "";
                hdnEmailAddID.Value = "0";
                lblErrorMsg.Text = "";
                chkActive.Checked = true;
                BindSideList(null);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ResetCtrl", "CampaignEmailNotification", ex.Message);
            }
        }

        private bool IsValidate()
        {
            bool validate = true;
            try
            {
                var lbl = new Label();

                if (FormValidator.IsRequired(txtDisplayName, lbl, "Display Name"))
                {
                    lblErrorMsg.Text = lbl.Text;
                    validate = false;
                    return validate;
                }

                if (FormValidator.IsRequired(txtEmailAddress, lbl, "Email Address"))
                {
                    lblErrorMsg.Text = lbl.Text;
                    validate = false;
                    return validate;
                }
                else
                {
                    if (FormValidator.IsValidSpecificEmail(txtEmailAddress.Text, lbl, "Email Address"))
                    {
                        lblErrorMsg.Text = lbl.Text;
                        validate = false;
                        return validate;
                    }
                    else
                    {
                        validate = true;
                        lblErrorMsg.Text = (string.Format("{0}", string.Empty));

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsValidate", "CampaignEmailNotification", ex.Message);
            }
            return validate;
        }



        protected void rptToken_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            try
            {
                Button btnTokenValue = (Button)e.Item.FindControl("btnTokenValue");
                if (btnTokenValue != null)
                {
                    txtTemplateHtml.Text = txtTemplateHtml.Text + "@" + btnTokenValue.CommandArgument.ToString() + " ";
                    btnPreview.Enabled = true;
                    // btnSavePrePostApproval.Enabled = true;
                    txtTemplateHtml.Focus();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("rptToken_ItemCommand", "CampaignEmailNotification", ex.Message);
            }
        }

        protected void btnSavePrePostApproval_Click(object sender, EventArgs e)
        {
            try
            {
                txtTemplateHtml.Text = hndPrePostContent.Value;
                if (hdnPrePostApproval.Value == "PREAPPROVAL")
                {

                    CampaignNotificationTemplate obj = new CampaignNotificationTemplate();
                    obj.NotificationType = "PREAPPROVAL";
                    obj.Template = hdnPreviewStatus.Value == "true" ? txtTemplateHtml.Text : string.Empty;
                    obj.ID = Convert.ToInt64(hdnTemplateID.Value);
                    obj.UpdatedBy = _objGetSessionInfo.LoginName;
                    obj.CreatedBy = _objGetSessionInfo.LoginName;
                    Int64 result = _manager.InsUpsNotificationTemplate(obj);
                    if (result > 0)
                    {
                        lblPrePostMsg.Text = "Successfully Updated";
                        lblPrePostMsg.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                        lblPrePostMsg.Text = "Not Updated";


                }
                else if (hdnPrePostApproval.Value == "POSTAPPROVAL")
                {

                    CampaignNotificationTemplate obj = new CampaignNotificationTemplate();
                    obj.NotificationType = "POSTAPPROVAL";
                    obj.Template = hdnPreviewStatus.Value == "true" ? txtTemplateHtml.Text : string.Empty;
                    obj.ID = Convert.ToInt64(hdnTemplateID.Value);
                    obj.UpdatedBy = _objGetSessionInfo.LoginName;
                    obj.CreatedBy = _objGetSessionInfo.LoginName;
                    Int64 result = _manager.InsUpsNotificationTemplate(obj);
                    if (result > 0)
                    {
                        lblPrePostMsg.Text = "Successfully Updated";
                        lblPrePostMsg.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                        lblPrePostMsg.Text = "Not Updated";


                }
                BindPrePostTemplate();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSavePrePostApproval_Click", "CampaignEmailNotification", ex.Message);
            }
        }

        void BindPrePostTemplate()
        {
            try
            {
                DataSet ds = _manager.GetNotificationTemplate(null, Convert.ToString(hdnPrePostApproval.Value));
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    txtTemplateHtml.Text = ds.Tables[0].Rows[0]["Template"].ToString();
                    hdnTemplateID.Value = ds.Tables[0].Rows[0]["ID"].ToString();

                    if (string.IsNullOrEmpty(ConvertTextFromHtml(txtTemplateHtml.Text)))
                    {
                        btnPreview.Enabled = false;
                        hdnPreviewStatus.Value = "false";
                    }
                    else
                    {
                        btnPreview.Enabled = true;
                        hdnPreviewStatus.Value = "true";
                    }
                }
                else
                {
                    hdnTemplateID.Value = "0";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPrePostTemplate", "CampaignEmailNotification", ex.Message);
            }
        }

        protected void btnCancelPrePostApproval_Click(object sender, EventArgs e)
        {
            try
            {
                txtTemplateHtml.Text = string.Empty;
                BindToken();
                BindPrePostTemplate();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnCancelPrePostApproval_Click", "CampaignEmailNotification", ex.Message);
            }
        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {
            try
            {
               txtTemplateHtml.Text = hndPrePostContent.Value;
                string formatedScript = Html2DB(txtTemplateHtml.Text, false, true, true);

                if (SafeJS(formatedScript))
                {
                    lblPreview.Text = formatedScript;
                    if (hdnPrePostApproval.Value == "POSTAPPROVAL")
                    {
                        wdgPrePostPreview.Header.CaptionText = "Post - Approval Preview Email Notification";
                    }
                    else if (hdnPrePostApproval.Value == "PREAPPROVAL")
                    {
                        wdgPrePostPreview.Header.CaptionText = "Pre - Approval Preview Email Notification";
                    }
                    txtTemplateHtml.Focus = false;
                    wdgPrePostPreview.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                    btnPreview.Enabled = true;

                }
                else
                    lblErrorMsg.Text = "Invalid characters in the template";
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPreview_Click", "CampaignEmailNotification", ex.Message);
            }
        }

        private string Html2DB(string input, bool useToken = true, bool useSample = false, bool userLogo = false)
        {
            string output = input;
            try
            {
                foreach (LetterTemplateToken token in _objTokens)
                {
                    if (useSample)
                        output = output.Replace(HTMLToken(token.Token), token.Sample);
                    else if (useToken)
                        output = output.Replace(HTMLToken(token.Token), token.Token);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Html2DB", "CampaignEmailNotification", ex.Message);
            }
            return output.Replace("'", "&apos;").Replace("\r", "\\r").Replace("\n", "\\n"); ;
        }
        private string HTMLToken(string input)
        {
            string output = string.Empty;
            try
            {
                output = input.Replace("<", "&lt;").Replace(">", "&gt;");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("HTMLToken", "CampaignEmailNotification", ex.Message);
            }
            return output;
        }

        private bool SafeJS(string one)
        {
            if (one.Contains("\r")) return false;
            if (one.Contains("\n")) return false;
            if (one.Contains("'")) return false;
            return true;
        }

        private string ConvertTextFromHtml(string source)
        {
            char[] array = new char[source.Length];
            int arrayIndex = 0;
            bool inside = false;

            for (int i = 0; i < source.Length; i++)
            {
                char let = source[i];
                if (let == '<')
                {
                    inside = true;
                    continue;
                }
                if (let == '>')
                {
                    inside = false;
                    continue;
                }
                if (!inside)
                {
                    array[arrayIndex] = let;
                    arrayIndex++;
                }
            }
            return new string(array, 0, arrayIndex);
        }

      
    }
}