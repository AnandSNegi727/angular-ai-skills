using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Manager;
using BUSINESS.SyncPlayer;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using System.Reflection;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using ATI.Loyalty.WebApp.Entity.Enums;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class UpdateContactInformationEmail_PopUp : System.Web.UI.Page
    {
        #region private constants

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

        #endregion
        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo _objSessionInfo;
        /// <summary>
        /// The LST player email
        /// </summary>
        List<PlayerEmail> lstPlayerEmail;
        /// <summary>
        /// The other criterias
        /// </summary>
        OtherCriteria OtherCriterias = null;
        /// <summary>
        /// The manager
        /// </summary>
        EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
        private const string lstPlatyerEmail = "lstPlayerEmail";
        private const string CIEmailList = "CIEmailList";
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            _objSessionInfo = new SessionInfo();
            this.txtEmailAddress.Text = Server.HtmlDecode(this.txtEmailAddress.Text);
            if (Session[GlobalConstants.USERSESSIONDATA] != null)
            {
                _objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
            }

            if (!IsPostBack)
            {
                OtherCriterias = manager.GetOtherCriteria();
                Session[lstPlatyerEmail] = null;
                string playerAddrID = Request.QueryString["id"];
                hdnPlayerEmailID.Value = playerAddrID;
                if (Convert.ToInt64(playerAddrID) > 0)
                {
                    BindFields(playerAddrID);
                }
                else
                {
                    GetEmailType(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]), null);
                    ResetAll();
                    BindStatus();
                }

            }
            lblErrorMsg.Text = string.Empty;
        }

        /// <summary>
        /// Resets all.
        /// </summary>
        protected void ResetAll()
        {
            ddlEmailType.SelectedIndex = 0;
            txtEmailAddress.Text = string.Empty;
            chkGlobalPreference.Checked = false;
            chkpreferred.Checked = false;
            lblErrorMsg.Text = string.Empty;
            ChkOptin.Checked = OtherCriterias != null ? OtherCriterias.DefaultOptIn : false;
        }

        /// <summary>
        /// responsible for fill querystring data into corresponding field
        /// </summary>
        /// <param name="playerAddID">The player add identifier.</param>
        protected void BindFields(string playerAddID)
        {
            try
            {
                string str_UniversalPlayerID = Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]);
                if (!string.IsNullOrEmpty(str_UniversalPlayerID))
                {
                    long playerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
                    lstPlayerEmail = new List<PlayerEmail>();
                    lstPlayerEmail = UpdateContactInformationDAL.GetAllEmail(str_UniversalPlayerID);
                    lstPlayerEmail = (from a in lstPlayerEmail
                                      where a.ID == Convert.ToInt64(playerAddID)
                                      select a).ToList<PlayerEmail>();
                    GetEmailType(null, lstPlayerEmail[0].EmailTypeId);
                    BindStatus();
                    ddlEmailType.SelectedValue = lstPlayerEmail[0].EmailTypeId.ToString();
                    txtEmailAddress.Text = lstPlayerEmail[0].EmailAddress.ToString();
                    ddlStatus.SelectedValue = Convert.ToString(lstPlayerEmail[0].ContactStatusTypeID) == "" ? "1" : Convert.ToString(lstPlayerEmail[0].ContactStatusTypeID);
                    var preferred = lstPlayerEmail[0].Preferred;
                    if (preferred != null) chkpreferred.Checked = (bool)preferred;
                    chkGlobalPreference.Checked = Convert.ToBoolean(lstPlayerEmail[0].GlobalPrefrence);
                    ChkOptin.Checked = lstPlayerEmail[0].OptIn;
                    hdnPlayerEmailVerificationStatus.Value = lstPlayerEmail[0].ContactVerificationStatusId.ToString();
                    Session[lstPlatyerEmail] = lstPlayerEmail;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        /// <summary>
        /// responsible for bind email type ddl
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="EmailTypeID">The email type identifier.</param>
        protected void GetEmailType(long? propertyId = null, long? EmailTypeID = null)
        {
            try
            {
                DataSet ds = UpdateContactInformationDAL.GetEmailTypeList(propertyId, EmailTypeID);
                if (ds != null && ds.Tables[0] != null)
                {
                    BindDropDown(ddlEmailType, ds.Tables[0], "EmailTypeID",
                        "EmailType");
                }
                else
                {
                    var li = new ListItem { Text = "-- Select --", Value = "-1" };
                    ddlEmailType.Items.Insert(0, li);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// open are you sure save changes pop up display
        /// </summary>
        private void BindStatus()
        {

            DataSet ds = EnrollmentDAL.GetContactTypeStatus();
            if (ds != null && ds.Tables[0] != null)
            {
                ds.Tables[0].DefaultView.Sort = AppConstants.ID_SortOrderASC;
                var dataSource = ds.Tables[0].DefaultView.ToTable();
                BindDropDown(ddlStatus, dataSource, GlobalConstants.ID, GlobalConstants.DESCRIPTION);
                ddlStatus.SelectedValue = "0";
            }
            else
            {
                var li = new ListItem { Text = "-- Select --", Value = "-1" };
                ddlStatus.Items.Insert(0, li);
            }

        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                PlayerEmail email = FillData();
                email.ReferenceNumber = new Guid().ToString();
                var playerEmail = new List<PlayerEmail>() { email };

                if (ValidateControl())
                {
                    if (StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION
                            && email != null
                            && IsEmailChanged(email)
                            && email.ContactVerificationStatusId != (byte)ContactVerificationStatusEnum.VERIFIED)
                    {
                        playerEmail = new List<PlayerEmail> { email };
                        uc_ContactInformationEmail.BindAddressAndEmailInGrid(new List<PlayerAddress>(), playerEmail);
                        if (uc_ContactInformationEmail.ContactVerifications.Count() > 0 )
                        {
                            uc_ContactInformationEmail.ShowContactVerification();
                            Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE] = ContactVerificationConstant.EMAIL;
                        }
                        else
                        {
                            SaveEmail(playerEmail);
                        }
                    }
                    else
                    {
                        SaveEmail(playerEmail);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private bool IsEmailChanged(PlayerEmail email)
        {
            if (Session[lstPlatyerEmail] == null) { return true; }
            var savedEmail = ((List<PlayerEmail>)Session[lstPlatyerEmail]).FirstOrDefault();
            if (savedEmail != null
                && !string.IsNullOrWhiteSpace(savedEmail.EmailAddress)
                && savedEmail.EmailAddress != email.EmailAddress)
            {
                email.ContactVerificationStatusId = (byte)ContactVerificationStatusEnum.NOTVERIFIED;
                return true;
            }
            return false;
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
                var li = new ListItem { Text = customSelectText, Value = "0" };
                drpObject.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        #endregion
        /// <summary>
        /// Handles the OnClick event of the btnConfirm control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnConfirm_OnClick(object sender, EventArgs e)
        {
            wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        /// <summary>
        /// Fills the data.
        /// </summary>
        /// <returns></returns>
        private PlayerEmail FillData()
        {
            PlayerEmail playerEmail = new PlayerEmail();
            playerEmail = new PlayerEmail();
            playerEmail.ID = Convert.ToInt64(hdnPlayerEmailID.Value);
            playerEmail.PlayerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
            playerEmail.EmailTypeId = Convert.ToInt64(ddlEmailType.SelectedValue);
            playerEmail.EmailTypeDesc = playerEmail.EmailTypeId > 0 ? ddlEmailType.SelectedItem.Text : string.Empty;
            playerEmail.EmailAddress = txtEmailAddress.Text;
            playerEmail.Active = true;
            playerEmail.UpdatedBy = _objSessionInfo.LoginName;
            playerEmail.UpdatedDate = DateTime.Now;
            playerEmail.CreatedBy = _objSessionInfo.LoginName;
            playerEmail.CreatedDate = DateTime.Now;
            playerEmail.GlobalPrefrence = chkGlobalPreference.Checked;
            playerEmail.OptIn = ChkOptin.Checked;
            playerEmail.Primary = chkpreferred.Checked;
            playerEmail.Preferred = chkpreferred.Checked;
            playerEmail.ContactStatusTypeID = Convert.ToInt64(ddlStatus.SelectedValue);
            playerEmail.BadEmail = ddlStatus.SelectedItem.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
            playerEmail.ExcludeEmail = ddlStatus.SelectedItem.Text.Equals(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
            playerEmail.ContactVerificationStatusId = !string.IsNullOrWhiteSpace(hdnPlayerEmailVerificationStatus.Value) ? Convert.ToByte(hdnPlayerEmailVerificationStatus.Value) : (byte)ContactVerificationStatusEnum.NOTVERIFIED;
            return playerEmail;
        }

        private PlayerEmail FillEmailData(List<PlayerEmail> playerEmails)
        {
            PlayerEmail playerEmail = new PlayerEmail();
            playerEmail = new PlayerEmail();
            playerEmail.ID = playerEmails[0].ID;
            playerEmail.PlayerId = playerEmails[0].PlayerId;
            playerEmail.EmailTypeId = playerEmails[0].EmailTypeId;
            playerEmail.EmailAddress = playerEmails[0].EmailAddress;
            playerEmail.Active = true;
            playerEmail.UpdatedBy = _objSessionInfo.LoginName;
            playerEmail.UpdatedDate = DateTime.Now;
            playerEmail.CreatedBy = _objSessionInfo.LoginName;
            playerEmail.CreatedDate = DateTime.Now;
            playerEmail.GlobalPrefrence = playerEmails[0].GlobalPrefrence;
            playerEmail.OptIn = playerEmails[0].OptIn;
            playerEmail.Primary = playerEmails[0].Primary;
            playerEmail.Preferred = playerEmails[0].Preferred;
            playerEmail.ContactStatusTypeID = playerEmails[0].ContactStatusTypeID;
            playerEmail.BadEmail = playerEmails[0].BadEmail;
            playerEmail.ExcludeEmail = playerEmails[0].ExcludeEmail;
            playerEmail.ContactVerificationStatusId = playerEmails[0].ContactVerificationStatusId;
            return playerEmail;
        }

        /// <summary>
        /// responsible for proceed for update information Email
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnProceed_OnClick(object sender, EventArgs e)
        {
            string strMsg;
            PlayerEmail objplayerEmail;
            try
            {
                long AddressID = 0;
                wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                objplayerEmail = FillData();

                if (Convert.ToInt64(hdnPlayerEmailID.Value) > 0)
                {
                    strMsg = "updated.";
                    objplayerEmail.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    objplayerEmail.userId = _objSessionInfo.LoginName;
                    objplayerEmail.authorizerID = null;
                    AddressID = UpdateContactInformationDAL.UpdateContactInformationEmail(objplayerEmail);
                }
                else
                {
                    strMsg = "inserted.";
                    objplayerEmail.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    objplayerEmail.userId = _objSessionInfo.LoginName;
                    objplayerEmail.authorizerID = null;
                    AddressID = UpdateContactInformationDAL.InsertContactInformationEmail(objplayerEmail);
                }
                if (AddressID > 0)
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
                                //Sending 0 propertyID so that it can send the request to own CMS as well
                                SyncPlayerData syncPlayer = new SyncPlayerData(Convert.ToInt64(Session[GlobalConstants.PLAYERID]), UniversalPlayerId, "", _objSessionInfo.LoginName, 0, true, true, true, true, false, true, true);
                                syncPlayer.SyncPlayer(loginUserId);
                            }
                            catch (Exception ex)
                            {
                                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                            }
                        }
                        ).Start();
                        //new PlayerManager().SyncPlayer(UniversalPlayerId, Session["DefaultProp"].ToString());
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                    }

                    lblupdateStatus.Text = "The Contact Information has been " + strMsg;
                    wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                    Session[AppConstants.PANELTOSHOW] = AppConstants.Email;
                    System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh", "RefreshDashBoard();", true);
                }
                else
                {
                    lblupdateStatus.Text = "Something went wrong.";
                    wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                objplayerEmail = null;
            }
        }

        public void SaveEmail(List<PlayerEmail> playerEmails)
        {
            string strMsg;
            PlayerEmail objplayerEmail;
            try
            {
                long AddressID = 0;
                wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                objplayerEmail = FillEmailData(playerEmails);

                if (Convert.ToInt64(hdnPlayerEmailID.Value) > 0)
                {
                    strMsg = "updated.";
                    objplayerEmail.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    objplayerEmail.userId = _objSessionInfo.LoginName;
                    objplayerEmail.authorizerID = null;
                    AddressID = UpdateContactInformationDAL.UpdateContactInformationEmail(objplayerEmail);
                }
                else
                {
                    strMsg = "inserted.";
                    objplayerEmail.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    objplayerEmail.userId = _objSessionInfo.LoginName;
                    objplayerEmail.authorizerID = null;
                    AddressID = UpdateContactInformationDAL.InsertContactInformationEmail(objplayerEmail);
                }
                if (AddressID > 0)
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
                                //Sending 0 propertyID so that it can send the request to own CMS as well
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
                    Session[AppConstants.PANELTOSHOW] = AppConstants.Email;
                    System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh", "RefreshDashBoard();", true);
                }
                else
                {
                    lblupdateStatus.Text = "Something went wrong.";
                    wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                objplayerEmail = null;
            }
        }
        /// <summary>
        /// Validates the control.
        /// </summary>
        /// <returns></returns>
        protected bool ValidateControl()
        {

            try
            {
                if (!(ddlStatus.SelectedValue == "0" || ddlStatus.SelectedValue == FOUR))
                {
                    if (FormValidator.IsRequired(txtEmailAddress, lblErrorMsg, "Email Address"))
                        return false;
                }
                if (!string.IsNullOrEmpty(txtEmailAddress.Text) && FormValidator.IsValidSpecificEmail(txtEmailAddress.Text, lblErrorMsg, "Email Address"))
                    return false;
                if ((!string.IsNullOrEmpty(txtEmailAddress.Text) || ddlStatus.SelectedValue != FOUR) && FormValidator.IsValidSpecificEmail(txtEmailAddress.Text, lblErrorMsg, "Email Address"))
                    return false;
                if (FormValidator.IsDropdownSelectedMail(ddlEmailType, lblErrorMsg, "Email Type"))
                    return false;
                if (ddlStatus.SelectedValue == "0" && FormValidator.IsDropdownSelectedMail(ddlStatus, lblErrorMsg, "Email Status"))
                    return false;

                bool result = ValidateType(Convert.ToInt64(Session[GlobalConstants.PLAYERID]), Convert.ToInt64(hdnPlayerEmailID.Value), ddlEmailType.SelectedItem.Text);
                if (!result)
                {
                    lblErrorMsg.Text = "Email Type cannot be duplicate.";
                    return false;
                }
                if (ddlStatus.SelectedValue.IsIn(AppConstants.FOUR, AppConstants.FIVE) && (chkpreferred.Checked || ChkOptin.Checked))
                {
                    lblErrorMsg.Text = $"Cannot be selected as preferred/Opt-In for {ddlStatus.SelectedItem.Text} status.";
                    return false;
                }

                var lstEmail = (List<PlayerEmail>)Session[CIEmailList];

                if ((ddlStatus.SelectedValue.IsIn(AppConstants.TWO)
                                        && !chkpreferred.Checked
                                        && IsPreferredRequired(Convert.ToInt64(hdnPlayerEmailID.Value)))
                    || (Convert.ToInt64(hdnPlayerEmailID.Value) <= 0
                                        && !ddlStatus.SelectedValue.IsIn(AppConstants.TWO)
                                        && !lstEmail.Any(x => x.Preferred.GetValueOrDefault(false))))
                {
                    lblErrorMsg.Text = "1 preferred email is required.";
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


        /// <summary>
        /// responsible for close pop up of update confirmation
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnNo_OnClick(object sender, EventArgs e)
        {
            wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        /// <summary>
        /// responsible for discard the update confirm
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDiscard_OnClick(object sender, EventArgs e)
        {
            wdgDiscardPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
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
        /// responsible for discard the update confirm cancel
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDiscardNo_OnClick(object sender, EventArgs e)
        {
            wdgDiscardPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        /// <summary>
        /// responsible for success or failure message close
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnYes_OnClick(object sender, EventArgs e)
        {
            wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;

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
        /// responsible for close the update contact information pop up close
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            PlayerEmail objplayerEmail = new PlayerEmail();
            objplayerEmail = FillData();
            lstPlayerEmail = (List<PlayerEmail>)Session[lstPlatyerEmail];
            if (((Convert.ToInt64(hdnPlayerEmailID.Value) > 0) &&
                 (lstPlayerEmail[0].EmailTypeId != objplayerEmail.EmailTypeId
                  || lstPlayerEmail[0].EmailAddress != objplayerEmail.EmailAddress
                  || lstPlayerEmail[0].Active != objplayerEmail.Active
                  || lstPlayerEmail[0].Primary != objplayerEmail.Primary
                  || lstPlayerEmail[0].GlobalPrefrence != objplayerEmail.GlobalPrefrence
                  || lstPlayerEmail[0].OptIn != objplayerEmail.OptIn
                  || lstPlayerEmail[0].BadEmail != objplayerEmail.BadEmail))
                || ((Convert.ToInt64(hdnPlayerEmailID.Value) <= 0) &&
                    (objplayerEmail.EmailTypeId != 0
                     || objplayerEmail.EmailAddress != ""
                     || objplayerEmail.Active != true
                     || objplayerEmail.Primary != false
                     || objplayerEmail.GlobalPrefrence != false
                     || objplayerEmail.OptIn != false
                     || objplayerEmail.BadEmail != false
                        )))
            {
                wdgDiscardPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            else
            {
                wdgDiscardPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;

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

        /// <summary>
        /// Validates the type.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="playerEmailID">The player email identifier.</param>
        /// <param name="emailType">Type of the email.</param>
        /// <returns></returns>
        private bool ValidateType(long playerID, long playerEmailID, string emailType)
        {
            bool result = false;

            List<PlayerEmail> lstPlayerAddressCI = (List<PlayerEmail>)Session[CIEmailList];
            if (playerEmailID == 0)
            {
                result = lstPlayerAddressCI.Where(x => x.EmailTypeDesc == emailType).Count() < 1;
            }
            else
            {
                bool IsSame = false;
                IsSame = lstPlayerAddressCI.Where(x => x.ID == playerEmailID && x.EmailTypeDesc == emailType).Count() > 0;
                if (IsSame)
                {
                    result = lstPlayerAddressCI.Where(x => x.EmailTypeDesc == emailType).Count() <= 1;

                }
                else
                {
                    result = lstPlayerAddressCI.Where(x => x.EmailTypeDesc == emailType).Count() < 1;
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
                    txtEmailAddress.Text = string.Empty;
                    chkpreferred.Checked = false;
                    ChkOptin.Checked = OtherCriterias != null ? OtherCriterias.DefaultOptIn : false;
                }
                else if (ddlStatus.SelectedValue == FIVE)
                {
                    ChkOptin.Checked = false;
                    chkpreferred.Checked = false;
                }
            }
        }

        /// <summary>
        /// Check whether preferred required
        /// </summary>
        /// <param name="playerEmailId"></param>
        /// <returns></returns>
        private bool IsPreferredRequired(long playerEmailId)
        {
            bool result = true;
            var lstPlayerEmail = (List<PlayerEmail>)Session[CIEmailList];
            if (lstPlayerEmail != null && lstPlayerEmail.Count > 0)
            {
                lstPlayerEmail = lstPlayerEmail.Where(x => x.Preferred == true).ToList();
                if (lstPlayerEmail != null && lstPlayerEmail.Count > 0)
                {
                    result = lstPlayerEmail[0].ID == playerEmailId;
                }
            }
            return result;
        }
    }
}