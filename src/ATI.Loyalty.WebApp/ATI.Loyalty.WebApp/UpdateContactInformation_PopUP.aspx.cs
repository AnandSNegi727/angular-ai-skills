using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.App_Constants;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class UpdateContactInformation_PopUP : System.Web.UI.Page
    {
        #region Private constants
        /// <summary>
        /// The one
        /// </summary>
        private const string ONE = "1";
        /// <summary>
        /// The four
        /// </summary>
        private const string FOUR = "4";
        /// <summary>
        /// The five
        /// </summary>
        private const string FIVE = "5";
        /// <summary>
        /// The account identifier
        /// </summary>
        private const string ACCOUNT_IDENTIFIER = "Account Identifier";
        /// <summary>
        /// The social type
        /// </summary>
        private const string SOCIAL_TYPE = "Social Type";
        /// <summary>
        /// The duplicate social type
        /// </summary>
        private const string DUPLICATE_SOCIAL_TYPE = "Social Type cannot be duplicate.";
        /// <summary>
        /// The playerid
        /// </summary>
        private const string PLAYERID = "PlayerId";
        #endregion

        #region Variables & Objects
        /// <summary>
        /// The update contact information manager
        /// </summary>
        UpdateContactInformationManager UpdateContactInformationManager = new UpdateContactInformationManager();
        /// <summary>
        /// The other criterias
        /// </summary>
        OtherCriteria OtherCriterias = null;
        /// <summary>
        /// The manager
        /// </summary>
        EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo _objSessionInfo;
        /// <summary>
        /// The string universal player identifier
        /// </summary>
        string str_UniversalPlayerID = "";
        /// <summary>
        /// The player identifier
        /// </summary>
        long playerID = 0;
        /// <summary>
        /// The player social entity
        /// </summary>
        ContactSocial playerSocialEntity = null;
        #endregion

        #region Page Events
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            _objSessionInfo = new SessionInfo();

            if (Session["UserSessionData"] != null)
            {
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];
            }
            if (!IsPostBack)
            {
                OtherCriterias = manager.GetOtherCriteria();
                Session["PlayerSocialEntity"] = null;
                str_UniversalPlayerID = Convert.ToString(Session["str_UniversalPlayerID"]);
                playerID = Convert.ToInt64(Session["PlayerId"]);
                string id = Request.QueryString["id"];
                hdnPlayerSocialID.Value = id;
                List<ContactSocial> lstPlayerSocial = null;
                getPlayerSocialType();
                if (Convert.ToInt64(id) > 0)
                {
                    BindStatus();
                    lstPlayerSocial = UpdateContactInformationDAL.getPlayerSocial(playerID, Convert.ToInt64(id));
                    if (lstPlayerSocial != null && lstPlayerSocial.Count > 0)
                    {
                        ContactSocial lstSocial = lstPlayerSocial[0];
                        ddlSocialType.SelectedValue = Convert.ToString(lstSocial.SocialTypeID);
                        txtAccountIdentifier.Text = lstSocial.AccountIdentifier;
                        chkPreferred.Checked = Convert.ToBoolean(lstSocial.Preferred);
                        chkPreference.Checked =Convert.ToBoolean(lstSocial.GlobalPreferences);
                        ddlStatus.SelectedValue = Convert.ToString(lstSocial.ContactStatusTypeID) == string.Empty ? "0" : Convert.ToString(lstSocial.ContactStatusTypeID);
                        chkOptIn.Checked = lstSocial.OptIn;
                        hdnAccountIdentifier.Value = lstSocial.AccountIdentifier;
                        hdnSocialType.Value = Convert.ToString(lstSocial.SocialTypeID);
                        Session["PlayerSocialEntity"] = lstSocial;
                        
                    }
                }
                else
                {
                    ResetAll();
                    BindStatus();
                }
            }
            lblErrorMsg.Text = "";
        }

        /// <summary>
        /// Resets all.
        /// </summary>
        protected void ResetAll()
        {
            ddlSocialType.SelectedIndex = 0;
            txtAccountIdentifier.Text = string.Empty;
            chkPreferred.Checked = false;
            chkPreference.Checked = false;
            chkBadContact.Checked = false;
            chkOptIn.Checked = OtherCriterias != null ? OtherCriterias.DefaultOptIn : false;
        }

        /// <summary>
        /// Handles the Click event of the btnProceed control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnProceed_Click(object sender, EventArgs e)
        {
            UpdateContactInfoSocial();
            if (hdnSuccess.Value == "success")
            {
                lblSaveChanges.Visible = false;
                btnProceedCancel.Visible = false;
                btnProceed.Visible = false;
                btnAfterUpdate.Visible = true;
                lblAfterUpdate.Visible = true;
                hdnSuccess.Value = null;
                if (Convert.ToInt64(hdnPlayerSocialID.Value) <= 0)
                {
                    lblAfterUpdate.Text = "The Contact Information has been inserted.";
                }
                else
                {
                    lblAfterUpdate.Text = "The Contact Information has been updated.";
                }
                Session[AppConstants.PANELTOSHOW] = AppConstants.Social;
                System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh", "RefreshDashBoard();", true);
            }
            else
            {
                lblError.Visible = true;
                lblSaveChanges.Visible = false;
                btnProceedCancel.Visible = false;
                btnProceed.Visible = false;
                lblAfterUpdate.Visible = false;
                btnAfterUpdate.Visible = true;
                hdnSuccess.Value = null;
            }
            wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        /// <summary>
        /// Handles the Click event of the btnAfterUpdate control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAfterUpdate_Click(object sender, EventArgs e)
        {
            resetControls();
            if (Request.QueryString["Tag"] == "ContactInfo")
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopupContact", "CancelPopupContact();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
            }
        }
        /// <summary>
        /// Handles the Click event of the btnProceedCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnProceedCancel_Click(object sender, EventArgs e)
        {
            wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        /// <summary>
        /// Binds the status.
        /// </summary>
        private void BindStatus()
        {

            DataSet ds = EnrollmentDAL.GetContactTypeStatus();
            if (ds != null && ds.Tables[0] != null)
            {
                ds.Tables[0].DefaultView.Sort = "ID asc";
                var dataSource = ds.Tables[0].DefaultView.ToTable();
                BindDropDown(ddlStatus, dataSource, "ID", "Description");
                ddlStatus.SelectedValue = "0";
            }
            else
            {
                var li = new ListItem { Text = "-- Select --", Value = "-1" };
                ddlStatus.Items.Insert(0, li);
            }

        }

        /// <summary>
        /// Handles the Click event of the btnSaveSocial control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSaveSocial_Click(object sender, EventArgs e)
        {
            if (ValidateFormEntries())
            {
                hdnCheckCancel.Value = "0";
                wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnDiscardCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDiscardCancel_Click(object sender, EventArgs e)
        {

            if (hdnCheckCancel.Value == "1")
            {
                WebCancelDialog.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            }
            else
            {
                wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                WebCancelDialog.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnDiscardOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDiscardOk_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["Tag"] == "ContactInfo")
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopupContact", "CancelPopupContact();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
            }
        }
        /// <summary>
        /// Handles the Click event of the btnCancelSocial control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelSocial_Click(object sender, EventArgs e)
        {
            ContactSocial playerSocial = FillData();
            playerSocialEntity = (ContactSocial)Session["PlayerSocialEntity"];

            if (((Convert.ToInt64(hdnPlayerSocialID.Value) > 0) &&
                (playerSocialEntity.SocialTypeID != playerSocial.SocialTypeID
                || playerSocialEntity.AccountIdentifier != playerSocial.AccountIdentifier
                || playerSocialEntity.Preferred != playerSocial.Preferred
                || playerSocialEntity.Status != playerSocial.Status
                || playerSocialEntity.GlobalPreferences != playerSocial.GlobalPreferences
                || playerSocialEntity.OptIn != playerSocial.OptIn
                || playerSocialEntity.BadSocial != playerSocial.BadSocial))
                || ((Convert.ToInt64(hdnPlayerSocialID.Value) <= 0) &&
                (playerSocial.SocialTypeID != -1
                || playerSocial.AccountIdentifier != ""
                || playerSocial.Preferred != false
                || playerSocial.Status != true
                || playerSocial.GlobalPreferences != false
                || playerSocial.OptIn != false
                || playerSocial.BadSocial != false
                )))
            {
                hdnCheckCancel.Value = "1";
                WebCancelDialog.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            else
            {
                if (Request.QueryString["Tag"] == "ContactInfo")
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopupContact", "CancelPopupContact();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
                }
            }
        }
        #endregion

        #region Page Methods
        /// <summary>
        /// Fills the data.
        /// </summary>
        /// <returns></returns>
        private ContactSocial FillData()
        {
            ContactSocial UpdateSocialDetails = new ContactSocial();
            UpdateSocialDetails.PlayerSocialID = Convert.ToInt64(hdnPlayerSocialID.Value);
            UpdateSocialDetails.SocialTypeID = Convert.ToInt64(ddlSocialType.SelectedValue);
            UpdateSocialDetails.AccountIdentifier = txtAccountIdentifier.Text;
            UpdateSocialDetails.Status = true;
            UpdateSocialDetails.Preferred = chkPreferred.Checked;
            UpdateSocialDetails.GlobalPreferences = chkPreference.Checked;
            UpdateSocialDetails.UpdatedDate = DateTime.Now;
            UpdateSocialDetails.UpdatedBy = _objSessionInfo.LoginName;
            UpdateSocialDetails.CreatedDate = DateTime.Now;
            UpdateSocialDetails.CreatedBy = _objSessionInfo.LoginName;
            UpdateSocialDetails.PlayerID = Convert.ToInt64(Session["PlayerId"]);
            UpdateSocialDetails.OptIn = chkOptIn.Checked;
            UpdateSocialDetails.ContactStatusTypeID = Convert.ToInt32(ddlStatus.SelectedValue) > 0 ? Convert.ToInt32(ddlStatus.SelectedValue) : (long?)null;
            return UpdateSocialDetails;
        }

        /// <summary>
        /// Updates the contact information social.
        /// </summary>
        public void UpdateContactInfoSocial()
        {
            long PlayerID = 0;
            ContactSocial UpdateSocialDetails = new ContactSocial();
            UpdateSocialDetails = FillData();

            if (Convert.ToInt64(hdnPlayerSocialID.Value) > 0)
            {
                PlayerID = UpdateContactInformationManager.UpdateContactInfoSocial(UpdateSocialDetails);
            }
            else
            {
                PlayerID = UpdateContactInformationManager.InsertContactInfoSocial(UpdateSocialDetails);
            }
            if (PlayerID > 0)
            {
                hdnSuccess.Value = "success";
            }
            else
            {
                hdnSuccess.Value = "error";
            }
        }

        /// <summary>
        /// Gets the type of the player social.
        /// </summary>
        public void getPlayerSocialType()
        {
            try
            {
                DataSet ds = UpdateContactInformationDAL.GetSocialTypeList();
                if (ds != null && ds.Tables[0] != null)
                {
                    BindDropDown(ddlSocialType, ds.Tables[0], "SocialTypeID", "SocialTypeDesc");
                }
                else
                {
                    var li = new ListItem { Text = "-- Select --", Value = "0" };
                    ddlSocialType.Items.Insert(0, li);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSocialType", "Update Social Contact Info", ex.Message);
            }

        }

        /// <summary>
        /// Resets the controls.
        /// </summary>
        public void resetControls()
        {
            lblSaveChanges.Visible = true;
            btnProceedCancel.Visible = true;
            btnProceed.Visible = true;
            btnAfterUpdate.Visible = false;
            lblAfterUpdate.Visible = false;
            lblError.Visible = false;
        }



        /// <summary>
        /// Validates the form entries.
        /// </summary>
        /// <returns></returns>
        private bool ValidateFormEntries()
        {
            try
            {
                if (!(ddlStatus.SelectedValue == ONE || ddlStatus.SelectedValue == FOUR))
                {
                    if (FormValidator.IsRequired(txtAccountIdentifier, lblErrorMsg, ACCOUNT_IDENTIFIER))
                        return false;
                }
                if (FormValidator.IsDropdownSelected(ddlSocialType, lblErrorMsg, SOCIAL_TYPE))
                    return false;
                if (FormValidator.IsRequired(txtAccountIdentifier, lblErrorMsg, ACCOUNT_IDENTIFIER) && (!string.IsNullOrEmpty(txtAccountIdentifier.Text) || ddlStatus.SelectedValue != FOUR))
                    return false;

                if (IsPreferredRequired(Convert.ToInt64(Request.QueryString["id"])) && Convert.ToInt64(hdnPlayerSocialID.Value) <= 0 && !chkPreferred.Checked)
                {
                    lblErrorMsg.Text = GlobalConstants.PlayerPreferredRequired;
                    return false;
                }

                bool result = ValidateType(Convert.ToInt64(Session[PLAYERID]), Convert.ToInt64(hdnPlayerSocialID.Value), ddlSocialType.SelectedItem.Text);
                if (!result)
                {
                    lblErrorMsg.Text = DUPLICATE_SOCIAL_TYPE;
                    return false;
                }
            }

            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidateSocial", "UpdateContactInformation_PopUP", ex.Message);
                return false;
            }
            return true;
        }
        #endregion

        #region Binding Methods
        /// <summary>
        /// Binds the drop down.
        /// </summary>
        /// <param name="drpObject">The DRP object.</param>
        /// <param name="dataBinder">The data binder.</param>
        /// <param name="value">The value.</param>
        /// <param name="text">The text.</param>
        /// <param name="customSelectText">The custom select text.</param>
        private void BindDropDown(DropDownList drpObject, object dataBinder, string value, string text, string customSelectText = "-- Select --")
        {
            try
            {
                drpObject.DataSource = dataBinder;
                drpObject.DataTextField = text;
                drpObject.DataValueField = value;
                drpObject.DataBind();
                var li = new ListItem { Text = customSelectText, Value = "0" };
                drpObject.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDropDown", "Update SMS Contact Info Page", ex.Message);
            }
        }
        #endregion

        /// <summary>
        /// Validates the type.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="playerSocialID">The player social identifier.</param>
        /// <param name="socialType">Type of the social.</param>
        /// <returns></returns>
        private bool ValidateType(long playerID, long playerSocialID, string socialType)
        {
            bool result = false;

            List<ContactSocial> lstPlayerAddressCI = (List<ContactSocial>)Session["CISocialList"];
            if (playerSocialID == 0)
            {
                result = lstPlayerAddressCI.Where(x => x.Type == socialType).Count() < 1;
            }
            else
            {
                bool IsSame = false;
                IsSame = lstPlayerAddressCI.Where(x => x.PlayerSocialID == playerSocialID && x.Type == socialType).Count() > 0;
                if (IsSame)
                {
                    result = lstPlayerAddressCI.Where(x => x.Type == socialType).Count() <= 1;

                }
                else
                {
                    result = lstPlayerAddressCI.Where(x => x.Type == socialType).Count() < 1;
                }
            }
            return result;
        }


        /// <summary>
        /// Check whether preferred required
        /// </summary>
        /// <param name="playerSocialId"></param>
        /// <returns></returns>
        private bool IsPreferredRequired(long playerSocialId)
        {
            bool result = true;
            var lstContactSocial = (List<ContactSocial>)Session["CISocialList"];
            if (lstContactSocial != null && lstContactSocial.Count > 0)
            {
                lstContactSocial = lstContactSocial.Where(x => x.Preferred == true).ToList();
                if (lstContactSocial.Count > 0 && (playerSocialId == 0 || lstContactSocial[0].PlayerSocialID != playerSocialId))
                {
                    result = false;
                }
            }
            return result;
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStatus.SelectedItem != null)
            {
                if (ddlStatus.SelectedValue == FOUR)
                {
                    ResetAll();
                    ddlSocialType.SelectedIndex = 0;
                }
                else if (ddlStatus.SelectedValue == FIVE)
                {
                    chkOptIn.Checked = false;
                    chkPreferred.Checked = false;
                }
            }
        }
    }
}