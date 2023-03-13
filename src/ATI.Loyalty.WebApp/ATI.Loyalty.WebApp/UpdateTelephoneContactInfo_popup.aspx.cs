using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Manager;
using BUSINESS.SyncPlayer;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using System.Reflection;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class UpdateTelephoneContactInfo_popup : System.Web.UI.Page
    {

        #region Private constants
        /// <summary>
        /// The phone number too short
        /// </summary>
        private const string PHONE_NUMBER_TOO_SHORT = "Phone number is too short";
        /// <summary>
        /// The phone number too long
        /// </summary>
        private const string PHONE_NUMBER_TOO_LONG = "Phone number is too long";
        /// <summary>
        /// The phone type duplicate
        /// </summary>
        private const string PHONE_TYPE_DUPLICATE = "Phone Type cannot be duplicate.";
        /// <summary>
        /// The save changes
        /// </summary>
        private const string SAVE_CHANGES = "Are you sure you want to save these changes?";
        /// <summary>
        /// The update telephone con
        /// </summary>
        private const string UPDATE_TELEPHONE_CON = "UpdateTelphoneCon";
        /// <summary>
        /// The PNL save
        /// </summary>
        private const string PNL_SAVE = "pnlSave";
        /// <summary>
        /// The player phone type
        /// </summary>
        private const string PLAYER_PHONE_TYPE = "Player Phone Type";
        /// <summary>
        /// The player phone status
        /// </summary>
        private const string PLAYER_PHONE_STATUS = "Player Phone Status";
        /// <summary>
        /// The number
        /// </summary>
        private const string NUMBER = "Number";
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
        /// The playerid
        /// </summary>
        private const string PLAYERID = "PlayerId";

        private const string LST_PLAYER_PHONE = "lstPlayerPhone";

        private const string CONTACT_INFO = "ContactInfo";

        private const string CI_PHONE_LIST = "CIPhoneList";

        private const string TAG = "Tag";
        #endregion

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo _objSessionInfo;
        /// <summary>
        /// The LST player phone
        /// </summary>
        PlayerPhone lstPlayerPhone = null;
        /// <summary>
        /// The other criterias
        /// </summary>
        OtherCriteria OtherCriterias = null;
        /// <summary>
        /// The manager
        /// </summary>
        EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();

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

            if (!Page.IsPostBack)
            {
                OtherCriterias = manager.GetOtherCriteria();
                Session[LST_PLAYER_PHONE] = null;
                string id = Request.QueryString["id"];
                hdnPlayerPhoneID.Value = id;
                if (Convert.ToInt64(id) > 0)
                {
                    BindPhoneStatus();
                    GetTelephoneContactInfo(Convert.ToInt64(id));
                }
                else
                {
                    GetPhoneType(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]), null);
                    BindPhoneStatus();
                    ResetAll();
                }
            }
            lblPlayerPhoneMessage.Text = "";
        }

        /// <summary>
        /// Resets all.
        /// </summary>
        protected void ResetAll()
        {
            txtTelephoneNumber.Text = string.Empty;
            chkPreference.Checked = false;
            chkPrefered.Checked = false;
            ChkOptin.Checked = OtherCriterias != null? OtherCriterias.DefaultOptIn:false;
            foreach (ListItem item in drpTelephoneStatus.Items)
            {
                if (item.Text == "None Provided")
                {
                    drpTelephoneStatus.SelectedValue = item.Value;
                    break;
                }
            }
        }


        /// <summary>
        /// Handles the OnClick event of the btnSavePhone control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSavePhone_OnClick(object sender, EventArgs e)
        {
            if (FormValidator.IsDropdownSelected(drpPlayerPhoneType, lblPlayerPhoneMessage, PLAYER_PHONE_TYPE))
            {
                return;
            }
            if (drpTelephoneStatus.SelectedValue == "0" && FormValidator.IsDropdownSelected(drpTelephoneStatus, lblPlayerPhoneMessage, PLAYER_PHONE_STATUS))
            {
                return;
            }
            if (!(drpTelephoneStatus.SelectedValue == ONE || drpTelephoneStatus.SelectedValue == FOUR))
            {
                if (FormValidator.IsRequired(txtTelephoneNumber, lblPlayerPhoneMessage, NUMBER))
                    return;
            }
            if (txtTelephoneNumber.Text.Length > 0 && txtTelephoneNumber.Text.Length < 7)
            {
                lblPlayerPhoneMessage.Text = PHONE_NUMBER_TOO_SHORT;
                return;
            }
            if (txtTelephoneNumber.Text.Length > 14)
            {
                lblPlayerPhoneMessage.Text = PHONE_NUMBER_TOO_LONG;
                return;
            }
            Regex rx = new Regex(AppConstants.MatchPhonePattern);
            if ((!string.IsNullOrEmpty(txtTelephoneNumber.Text) || drpTelephoneStatus.SelectedValue != FOUR) && !rx.IsMatch(txtTelephoneNumber.Text))
            {
                lblPlayerPhoneMessage.Text = "Telephone Number is not in valid format e.g. (xxx)xxx-xxxx";
                return;
            }
           
            bool result = ValidateType(Convert.ToInt64(Session[PLAYERID]), Convert.ToInt64(hdnPlayerPhoneID.Value), drpPlayerPhoneType.SelectedItem.Text);
            if (!result)
            {
                lblPlayerPhoneMessage.Text = PHONE_TYPE_DUPLICATE;
                return;
            }

            if (drpTelephoneStatus.SelectedValue.IsIn(AppConstants.FOUR, AppConstants.FIVE) && (chkPrefered.Checked || ChkOptin.Checked))
            {
                lblPlayerPhoneMessage.Text = $"Cannot be selected as preferred/Opt-In for {drpTelephoneStatus.SelectedItem.Text} status.";
                return;
            }

            if (drpTelephoneStatus.SelectedValue.IsIn("4") && !string.IsNullOrEmpty(txtTelephoneNumber.Text))
            {
                lblPlayerPhoneMessage.Text = $"{drpTelephoneStatus.SelectedItem.Text} status cannot have Telephone number.";
                return ;
            }

            var telephonesList = (List<PlayerPhone>)Session["CIPhoneList"];

            if ((drpTelephoneStatus.SelectedValue.IsIn(AppConstants.TWO) 
                                    && !chkPrefered.Checked
                                    && IsPreferredRequired(Convert.ToInt64(hdnPlayerPhoneID.Value)))
                  || (Convert.ToInt64(hdnPlayerPhoneID.Value) <= 0
                                    && !drpTelephoneStatus.SelectedValue.IsIn(AppConstants.TWO)
                                    && !telephonesList.Any(x => x.Preferred.GetValueOrDefault(false))))
            {
                lblPlayerPhoneMessage.Text = "1 preferred telephone is required.";
                return;
            }

            lblconfirmText.Text = SAVE_CHANGES;
            Session[UPDATE_TELEPHONE_CON] = PNL_SAVE;
            wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

            lblconfirmText.Text = SAVE_CHANGES;
            Session[UPDATE_TELEPHONE_CON] = PNL_SAVE;
            wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

        }

        /// <summary>
        /// Handles the OnClick event of the btnCancelPhone control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelPhone_OnClick(object sender, EventArgs e)
        {
            PlayerPhone playerPhone = GetPlayerPhoneData();
            lstPlayerPhone = (PlayerPhone)Session[LST_PLAYER_PHONE];
            if (((Convert.ToInt64(hdnPlayerPhoneID.Value) > 0) && (lstPlayerPhone.PhoneNumber != playerPhone.PhoneNumber
                || lstPlayerPhone.PhoneTypeID != playerPhone.PhoneTypeID
                || lstPlayerPhone.Active != playerPhone.Active
                || lstPlayerPhone.Primary != playerPhone.Primary
                || lstPlayerPhone.GlobalPrefrence != playerPhone.GlobalPrefrence
                || lstPlayerPhone.OptIn != playerPhone.OptIn
                || lstPlayerPhone.BadPhone != playerPhone.BadPhone))
                || ((Convert.ToInt64(hdnPlayerPhoneID.Value) <= 0) &&
                (playerPhone.PhoneNumber != ""
                || playerPhone.Active != true
                || playerPhone.PhoneTypeID != -1
                || playerPhone.Primary != false
                || playerPhone.GlobalPrefrence != false
                || playerPhone.OptIn != false
                || playerPhone.BadPhone != false
                )))
            {
                lblconfirmText.Text = "Are you sure you want to discard your changes?";
                Session[UPDATE_TELEPHONE_CON] = "pnlCancel";
                wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            else
            {
                wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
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

        /// <summary>
        /// Handles the OnClick event of the btnConfirm control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnConfirm_OnClick(object sender, EventArgs e)
        {
            long PlayerID = 0;
            string strMsg;
            wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            if ((string)Session[UPDATE_TELEPHONE_CON] == "pnlSave")
            {
                PlayerPhone playerPhone = GetPlayerPhoneData();

                if (Convert.ToInt64(hdnPlayerPhoneID.Value) > 0)
                {
                    strMsg = "updated.";
                    playerPhone.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    playerPhone.userId = _objSessionInfo.LoginName;
                    playerPhone.authorizerID = null;
                    PlayerID = UpdateContactInformationDAL.UpdatePlayerPhone(playerPhone);
                }
                else
                {
                    strMsg = "inserted.";
                    playerPhone.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    playerPhone.userId = _objSessionInfo.LoginName;
                    playerPhone.authorizerID = null;
                    PlayerID = UpdateContactInformationDAL.InsertPlayerPhone(playerPhone);
                }
                if (PlayerID > 0)
                {
                    string UniversalPlayerId = Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]);
                    try
                    {
                        long loginUserId;
                        var loginId = Convert.ToString(HttpContext.Current.Session[GlobalConstants.LOGIN_USER_ID]);
                        long.TryParse(loginId, out loginUserId);
                        new Thread(() =>
                        {
                            try
                            {
                                SyncPlayerData syncPlayer = new SyncPlayerData(Convert.ToInt64(Session[GlobalConstants.PLAYERID]), UniversalPlayerId, "", _objSessionInfo.LoginName, 0, true, true, true, true, false, true, true);
                                syncPlayer.SyncPlayer(loginUserId);
                            }
                            catch (Exception ex)
                            {
                                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                            }
                        }
                        ).Start();
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                    }
                    lblupdateStatus.Text = "The Contact Information has been " + strMsg;
                    wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                    Session[AppConstants.PANELTOSHOW] = AppConstants.Telephone;
                    System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh", "RefreshDashBoard();", true);
                }
                else
                {
                    lblupdateStatus.Text = "Something went wrong.";
                    wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
            }
            else if ((string)Session[UPDATE_TELEPHONE_CON] == "pnlCancel")
            {
                lblconfirmText.Text = string.Empty;
                Session[UPDATE_TELEPHONE_CON] = string.Empty;
                if (Request.QueryString[TAG] == CONTACT_INFO)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopupContact", "CancelPopupContact();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
                }
            }

            lblconfirmText.Text = string.Empty;
            Session[UPDATE_TELEPHONE_CON] = string.Empty;
        }

        /// <summary>
        /// Handles the OnClick event of the btnNo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnNo_OnClick(object sender, EventArgs e)
        {
            wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            if ((string)Session[UPDATE_TELEPHONE_CON] == "pnlSave")
            {
                lblconfirmText.Text = string.Empty;
                Session[UPDATE_TELEPHONE_CON] = string.Empty;
            }
            else if ((string)Session[UPDATE_TELEPHONE_CON] == "pnlCancel")
            {
                lblconfirmText.Text = string.Empty;
                Session[UPDATE_TELEPHONE_CON] = string.Empty;
            }

            lblconfirmText.Text = string.Empty;
            Session[UPDATE_TELEPHONE_CON] = string.Empty;
        }

        /// <summary>
        /// Handles the OnClick event of the btnYes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnYes_OnClick(object sender, EventArgs e)
        {
            wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            if (Request.QueryString[TAG] == CONTACT_INFO)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopupContact", "CancelPopupContact();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
            }
        }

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

        /// <summary>
        /// Binds the phone status.
        /// </summary>
        private void BindPhoneStatus()
        {
            try
            {
                DataSet ds = EnrollmentDAL.GetContactTypeStatus();
                ds.Tables[0].DefaultView.Sort = AppConstants.ID_SortOrderASC;
                var dataSource = ds.Tables[0].DefaultView.ToTable();
                drpTelephoneStatus.DataSource = dataSource;
                drpTelephoneStatus.DataTextField = GlobalConstants.DESCRIPTION;
                drpTelephoneStatus.DataValueField = GlobalConstants.ID;
                drpTelephoneStatus.DataBind();
                var li = new ListItem { Text = "-- Select --", Value = "0" };
                drpTelephoneStatus.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        /// <summary>
        /// Gets the type of the phone.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="PhoneTypeId">The phone type identifier.</param>
        private void GetPhoneType(long? propertyId = null, long? PhoneTypeId = null)
        {
            try
            {
                DataSet ds = UpdateContactInformationDAL.GetPhoneTypeList(propertyId, PhoneTypeId);
                if (ds != null && ds.Tables[0] != null)
                {
                    BindDropDown(drpPlayerPhoneType, ds.Tables[0], "PhoneTypeID", "PhoneTypeDesc");
                }
                else
                {
                    var li = new ListItem { Text = GlobalConstants.SELECT, Value = GlobalConstants.ZERO };
                    drpPlayerPhoneType.Items.Insert(0, li);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Gets the telephone contact information.
        /// </summary>
        /// <param name="id">The identifier.</param>
        protected void GetTelephoneContactInfo(long id)
        {
            lstPlayerPhone = UpdateContactInformationDAL.GetPhoneById(id);
            if (lstPlayerPhone != null)
            {
                GetPhoneType(null, lstPlayerPhone.PhoneTypeID);
                drpPlayerPhoneType.SelectedValue = Convert.ToString(lstPlayerPhone.PhoneTypeID);
                txtTelephoneNumber.Text = lstPlayerPhone.FormattedPhoneNumber;
                if (lstPlayerPhone.Preferred != null) chkPrefered.Checked = (bool)lstPlayerPhone.Preferred;
                chkPreference.Checked = Convert.ToBoolean(lstPlayerPhone.GlobalPrefrence);
                ChkOptin.Checked = lstPlayerPhone.OptIn;
                Session[LST_PLAYER_PHONE] = lstPlayerPhone;
                drpTelephoneStatus.SelectedValue = lstPlayerPhone.ContactStatusTypeID.ToString();
            }
        }

        /// <summary>
        /// Gets the player phone data.
        /// </summary>
        /// <returns></returns>
        public PlayerPhone GetPlayerPhoneData()
        {
            string phoneNo;
            var playerPhone = new PlayerPhone();
            playerPhone.PlayerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
            playerPhone.ID = Convert.ToInt64(hdnPlayerPhoneID.Value);
            playerPhone.ContactStatusTypeID = Convert.ToInt64(drpTelephoneStatus.SelectedValue);
            playerPhone.Active = true;
            playerPhone.GlobalPrefrence = chkPreference.Checked;
            playerPhone.PhoneTypeID = Convert.ToInt64(drpPlayerPhoneType.SelectedValue);
            var v = txtTelephoneNumber.Text;
            phoneNo = new string(v.Where(char.IsDigit).ToArray());
            if (phoneNo.Length == 11 && phoneNo.Substring(0, 1) == ONE) phoneNo = phoneNo.Substring(1);
            playerPhone.PhoneNumber = phoneNo;
            playerPhone.UpdatedDate = DateTime.Now;
            playerPhone.UpdatedBy = _objSessionInfo.LoginName;
            playerPhone.CreatedDate = DateTime.Now;
            playerPhone.CreatedBy = _objSessionInfo.LoginName;
            playerPhone.OptIn = ChkOptin.Checked;
            playerPhone.Preferred = chkPrefered.Checked;
            playerPhone.GlobalPrefrence = chkPreference.Checked;
            playerPhone.BadPhone = drpTelephoneStatus.SelectedItem.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
            playerPhone.ExcludePhone = drpTelephoneStatus.SelectedItem.Text.Equals(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(),StringComparison.InvariantCultureIgnoreCase);
            return playerPhone;
        }
        #endregion

        /// <summary>
        /// Validates the type.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="playerPhoneID">The player phone identifier.</param>
        /// <param name="phoneType">Type of the phone.</param>
        /// <returns></returns>
        private bool ValidateType(long playerID, long playerPhoneID, string phoneType)
        {
            bool result = false;

            List<PlayerPhone> lstPlayerAddressCI = (List<PlayerPhone>)Session[CI_PHONE_LIST];
            if (playerPhoneID == 0)
            {
                result = lstPlayerAddressCI.Where(x => x.PhoneTypeDesc == phoneType).Count() < 1;
            }
            else
            {
                bool IsSame = false;
                IsSame = lstPlayerAddressCI.Where(x => x.ID == playerPhoneID && x.PhoneTypeDesc == phoneType).Count() > 0;
                if (IsSame)
                {
                    result = lstPlayerAddressCI.Where(x => x.PhoneTypeDesc == phoneType).Count() <= 1;

                }
                else
                {
                    result = lstPlayerAddressCI.Where(x => x.PhoneTypeDesc == phoneType).Count() < 1;
                }
            }
            return result;
        }

        protected void drpTelephoneStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(drpTelephoneStatus.SelectedItem != null)
            {
                if(drpTelephoneStatus.SelectedValue == FOUR)
                {
                    ResetAll();
                }
                else if (drpTelephoneStatus.SelectedValue == FIVE)
                {
                    ChkOptin.Checked = false;
                    chkPrefered.Checked = false;
                }
            }
        }

        /// <summary>
        /// Check whether preferred required
        /// </summary>
        /// <param name="playerPhoneId"></param>
        /// <returns></returns>
        private bool IsPreferredRequired(long playerPhoneId)
        {
            bool result = true;
            var lstPlayerPhone = (List<PlayerPhone>)Session[CI_PHONE_LIST];
            if (lstPlayerPhone != null && lstPlayerPhone.Count > 0)
            {
                lstPlayerPhone = lstPlayerPhone.Where(x => x.Preferred == true).ToList();
                if (lstPlayerPhone != null && lstPlayerPhone.Count > 0)
                {
                    result = lstPlayerPhone[0].ID == playerPhoneId;
                }
            }
            return result;
        }
    }
}