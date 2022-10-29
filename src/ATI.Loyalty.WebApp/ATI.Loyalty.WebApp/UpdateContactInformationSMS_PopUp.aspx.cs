using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using System.Reflection;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class UpdateContactInformationSMS_PopUp : System.Web.UI.Page
    {

        #region Private Constants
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
        /// The number
        /// </summary>
        private const string NUMBER = "Number";
        /// <summary>
        /// The SMS type
        /// </summary>
        private const string SMS_TYPE = "SMS Type";
        /// <summary>
        /// The correct phone format
        /// </summary>
        private const string CORRECT_PHONE_FORMAT = "Please enter the correct phone number format";
        /// <summary>
        /// The duplicate SMS type
        /// </summary>
        private const string DUPLICATE_SMS_TYPE = "SMS Type cannot be duplicate.";
        /// <summary>
        /// The playerid
        /// </summary>
        private const string PLAYER_SMS_ENTITY = "PlayerSMSEntity";
        private const string CONTACT_INFO = "ContactInfo";
        private const string TAG = "Tag";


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
        /// The player identifier
        /// </summary>
        long playerID = 0;
        /// <summary>
        /// The player SMS entity
        /// </summary>
        ContactSMS PlayerSMSEntity = null;
        /// <summary>
        /// The string universal player identifier
        /// </summary>
        string str_UniversalPlayerID = "";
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

            if (Session[GlobalConstants.USERSESSIONDATA] != null)
            {
                _objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
            }
            if (!IsPostBack)
            {
                OtherCriterias = manager.GetOtherCriteria();
                Session[PLAYER_SMS_ENTITY] = null;
                str_UniversalPlayerID = Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]);
                playerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
                string id = Request.QueryString["id"];
                hdnPlayerSMSID.Value = id;
                getPlayerSMSType();
                if (Convert.ToInt64(id) > 0)
                {
                    BindStatus();
                    List<ContactSMS> lstPlayerSMS = null;
                    lstPlayerSMS = UpdateContactInformationDAL.getPlayerSMS(playerID, Convert.ToInt64(id));
                    if (lstPlayerSMS != null && lstPlayerSMS.Count > 0)
                    {
                        ContactSMS lstSMS = lstPlayerSMS[0];
                        ddlSMSType.SelectedValue = Convert.ToString(lstSMS.SmsTypeID);
                        txtNumber.Text = lstSMS.Number;
                        chkPreferred.Checked = Convert.ToBoolean(lstSMS.Preferred);
                        chkPreference.Checked = Convert.ToBoolean(lstSMS.GlobalPreferences);
                        ddlStatus.SelectedValue = string.IsNullOrEmpty(Convert.ToString(lstSMS.ContactStatusTypeID)) ? "0" : Convert.ToString(lstSMS.ContactStatusTypeID);
                        chkOptin.Checked = lstSMS.OptIn;
                        hdnSMSType.Value = Convert.ToString(lstSMS.SmsTypeID);
                        hdnSMSNumber.Value = lstSMS.Number;
                        Session[PLAYER_SMS_ENTITY] = lstSMS;
                    }
                }
                else
                {
                    BindStatus();
                    ResetAll();
                }
            }
            lblErrorMsg.Text = "";
        }

        /// <summary>
        /// Binds the status.
        /// </summary>
        private void BindStatus()
        {

            DataSet ds = EnrollmentDAL.GetContactTypeStatus();
            if (ds != null && ds.Tables[0] != null)
            {
                ds.Tables[0].DefaultView.Sort = AppConstants.ID_SortOrderASC;
                var dataSource = ds.Tables[0].DefaultView.ToTable();
                BindDropDown(ddlStatus, dataSource, GlobalConstants.ID, GlobalConstants.DESCRIPTION);
                ddlStatus.SelectedValue = ONE;
            }
            else
            {
                var li = new ListItem { Text = GlobalConstants.SELECT, Value = "-1" };
                ddlStatus.Items.Insert(0, li);
            }

        }

        /// <summary>
        /// Resets all.
        /// </summary>
        protected void ResetAll()
        {
            ddlSMSType.SelectedIndex = 0;
            txtNumber.Text = string.Empty;
            chkPreference.Checked = false;
            chkPreferred.Checked = false;
            chkOptin.Checked = OtherCriterias != null ? OtherCriterias.DefaultOptIn : false;
        }

        /// <summary>
        /// Handles the Click event of the btnProceed control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnProceed_Click(object sender, EventArgs e)
        {
            UpdateContactInfoSMS();
            if (hdnSuccess.Value.Equals(GlobalConstants.SUCCESS, StringComparison.InvariantCultureIgnoreCase))
            {
                lblSaveChanges.Visible = false;
                btnProceedCancel.Visible = false;
                btnProceed.Visible = false;
                btnAfterUpdate.Visible = true;
                lblAfterUpdate.Visible = true;
                hdnSuccess.Value = null;
                var a = hdnSuccess.Value;
                if (Convert.ToInt64(hdnPlayerSMSID.Value) <= 0)
                {
                    lblAfterUpdate.Text = "The Contact Information has been inserted.";
                }
                else
                {
                    lblAfterUpdate.Text = "The Contact Information has been updated.";
                }
                Session[AppConstants.SMS] = AppConstants.SMS;
                System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh", "RefreshDashBoard();", true);
            }
            else
            {
                lblError.Visible = true;
                lblSaveChanges.Visible = false;
                btnProceedCancel.Visible = false;
                btnProceed.Visible = false;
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
            if (Request.QueryString[TAG] == CONTACT_INFO)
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
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateFormEntries())
            {
                hdnCheckCancel.Value = GlobalConstants.ZERO;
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
            if (hdnCheckCancel.Value == ONE)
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
            if (Request.QueryString[TAG] == CONTACT_INFO)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopupContact", "CancelPopupContact();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ContactSMS playerSMS = FillData();
            PlayerSMSEntity = (ContactSMS)Session[PLAYER_SMS_ENTITY];
            if (((Convert.ToInt64(hdnPlayerSMSID.Value) > 0) && (PlayerSMSEntity.Number != playerSMS.Number
                || PlayerSMSEntity.SmsTypeID != playerSMS.SmsTypeID
                || PlayerSMSEntity.Preferred != playerSMS.Preferred
                || PlayerSMSEntity.Status != playerSMS.Status
                || PlayerSMSEntity.GlobalPreferences != playerSMS.GlobalPreferences
                || PlayerSMSEntity.OptIn != playerSMS.OptIn
                || PlayerSMSEntity.BadSMS != playerSMS.BadSMS))
                || ((Convert.ToInt64(hdnPlayerSMSID.Value) <= 0) &&
                (playerSMS.Number != ""
                || playerSMS.SmsTypeID != -1
                || playerSMS.Status != true
                || playerSMS.Preferred != false
                || playerSMS.GlobalPreferences != false
                || playerSMS.OptIn != false
                || playerSMS.BadSMS != false
                )))
            {
                hdnCheckCancel.Value = ONE;
                WebCancelDialog.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            else
            {
                if (Request.QueryString[TAG] == CONTACT_INFO)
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
        private ContactSMS FillData()
        {
            ContactSMS UpdateSMSDetails = new ContactSMS();
            UpdateSMSDetails.PlayerSMSID = Convert.ToInt64(hdnPlayerSMSID.Value);
            UpdateSMSDetails.SmsTypeID = Convert.ToInt64(ddlSMSType.SelectedValue);
            UpdateSMSDetails.Number = txtNumber.Text.Replace("(", "").Replace(")", "").Replace(" ", "").Replace("-", "");
            UpdateSMSDetails.Status = true ; 
            UpdateSMSDetails.Preferred = chkPreferred.Checked;
            UpdateSMSDetails.GlobalPreferences = chkPreference.Checked;
            UpdateSMSDetails.CreatedDate = DateTime.Now;
            UpdateSMSDetails.CreatedBy = _objSessionInfo.LoginName;
            UpdateSMSDetails.UpdatedDate = DateTime.Now;
            UpdateSMSDetails.UpdatedBy = _objSessionInfo.LoginName;
            UpdateSMSDetails.PlayerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
            UpdateSMSDetails.OptIn = chkOptin.Checked;
            UpdateSMSDetails.ContactStatusTypeID = Convert.ToInt64(ddlStatus.SelectedValue);
            UpdateSMSDetails.BadSMS = Convert.ToInt64(ddlStatus.SelectedValue) == 5;
            return UpdateSMSDetails;
        }

        /// <summary>
        /// Updates the contact information SMS.
        /// </summary>
        public void UpdateContactInfoSMS()
        {
            long PlayerID = 0;
            ContactSMS UpdateSMSDetails;
            UpdateSMSDetails = FillData();

            if (Convert.ToInt64(hdnPlayerSMSID.Value) > 0)
            {
                PlayerID = UpdateContactInformationManager.UpdateContactInfoSMS(UpdateSMSDetails);
            }
            else
            {
                PlayerID = UpdateContactInformationManager.InsertContactInfoSMS(UpdateSMSDetails);
            }
            if (PlayerID > 0)
            {
                hdnSuccess.Value = GlobalConstants.SUCCESS;
            }
            else
            {
                hdnSuccess.Value = GlobalConstants.ERROR;
            }
        }

        /// <summary>
        /// Gets the type of the player SMS.
        /// </summary>
        public void getPlayerSMSType()
        {
            try
            {
                DataSet ds = UpdateContactInformationDAL.GetSMSTypeList();
                if (ds != null && ds.Tables[0] != null)
                {
                    BindDropDown(ddlSMSType, ds.Tables[0], "SMSTypeID", "SMSTypeDesc");
                }
                else
                {
                    var li = new ListItem { Text = GlobalConstants.SELECT, Value = GlobalConstants.ZERO };
                    ddlSMSType.Items.Insert(0, li);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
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
        public bool ValidateFormEntries()
        {
            try
            {
                if (!(ddlStatus.SelectedValue== ONE || ddlStatus.SelectedValue== FOUR))
                {
                    if (FormValidator.IsRequired(txtNumber, lblErrorMsg, NUMBER))
                        return false;
                }
                if (FormValidator.IsDropdownSelected(ddlSMSType, lblErrorMsg, SMS_TYPE))
                    return false;

                if (ddlStatus.SelectedValue == "0" && FormValidator.IsDropdownSelected(ddlStatus, lblErrorMsg, "SMS status"))
                    return false;

                if (FormValidator.IsRequired(txtNumber, lblErrorMsg, NUMBER) && !string.IsNullOrEmpty(txtNumber.Text))
                    return false;

                if ((!string.IsNullOrEmpty(txtNumber.Text) || ddlStatus.SelectedValue != FOUR) && !Regex.IsMatch(txtNumber.Text, @"^[0-9]{1,15}$"))
                {
                    lblErrorMsg.Text = CORRECT_PHONE_FORMAT;
                    return false;
                }
                
                bool result = ValidateType(Convert.ToInt64(Session[GlobalConstants.PLAYERID]), Convert.ToInt64(hdnPlayerSMSID.Value), ddlSMSType.SelectedItem.Text);
                if (!result)
                {
                    lblErrorMsg.Text = DUPLICATE_SMS_TYPE;
                    return false;
                }

                if (IsPreferredRequired(Convert.ToInt64(Request.QueryString["id"])) && Convert.ToInt64(hdnPlayerSMSID.Value) <= 0 && !chkPreferred.Checked)
                {
                    lblErrorMsg.Text = GlobalConstants.PlayerPreferredRequired;
                    return false;
                }
                if (ddlStatus.SelectedValue.IsIn(AppConstants.FOUR, AppConstants.FIVE) && (chkPreferred.Checked || chkOptin.Checked))
                {
                    lblErrorMsg.Text = $"{ddlStatus.SelectedItem.Text} sms account status cannot be preferred.";
                    return false;
                }

                var lstSMS = (List<ContactSMS>)Session["CISmsList"];

                if ((ddlStatus.SelectedValue.IsIn(AppConstants.TWO)
                                        && !chkPreferred.Checked
                                        && !lstSMS.Any(x => x.Preferred.GetValueOrDefault(false)))
                    || (Convert.ToInt64(hdnPlayerSMSID.Value) <= 0
                                        && !ddlStatus.SelectedValue.IsIn(AppConstants.TWO)
                                        && !lstSMS.Any(x => x.Preferred.GetValueOrDefault(false))))
                {
                    lblErrorMsg.Text = "1 preferred sms is required.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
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
                var li = new ListItem { Text = customSelectText, Value = "-1" };
                drpObject.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        #endregion

        /// <summary>
        /// Validates the type.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="playerSmsID">The player SMS identifier.</param>
        /// <param name="smsType">Type of the SMS.</param>
        /// <returns></returns>
        private bool ValidateType(long playerID, long playerSmsID, string smsType)
        {
            bool result = false;

            List<ContactSMS> lstPlayerAddressCI = (List<ContactSMS>)Session["CISmsList"];
            if (playerSmsID == 0)
            {
                result = lstPlayerAddressCI.Where(x => x.Type == smsType).Count() < 1;
            }
            else
            {
                bool IsSame = false;
                IsSame = lstPlayerAddressCI.Where(x => x.PlayerSMSID == playerSmsID && x.Type == smsType).Count() > 0;
                if (IsSame)
                {
                    result = lstPlayerAddressCI.Where(x => x.Type == smsType).Count() <= 1;

                }
                else
                {
                    result = lstPlayerAddressCI.Where(x => x.Type == smsType).Count() < 1;
                }
            }
            return result;
        }


        /// <summary>
        /// Check whether preferred required
        /// </summary>
        /// <param name="playerSmsId"></param>
        /// <returns></returns>
        private bool IsPreferredRequired(long playerSmsId)
        {
            bool result = true;
            var lstContactSMS = (List<ContactSMS>)Session["CISmsList"];
            if (playerSmsId > 0 && lstContactSMS != null && lstContactSMS.Count > 0)
            {                 
                if (lstContactSMS.Any(x => x.PlayerSMSID == playerSmsId))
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
                    txtNumber.Text = string.Empty;
                    chkPreferred.Checked = false;
                    chkOptin.Checked = OtherCriterias != null ? OtherCriterias.DefaultOptIn : false;
                }
                else if (ddlStatus.SelectedValue == FIVE)
                {
                    chkOptin.Checked = false;
                    chkPreferred.Checked = false;
                }
            }
        }
    }
}