using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.BUSINESS;
using System.Threading;
using BUSINESS.SyncPlayer;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Resources;
using ATI.Loyalty.Common.Shared;
using BUSINESS.DAL;
using System.Drawing;
using System.Web;
using BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using System.Reflection;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Utility;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using ATI.Loyalty.WebApp.Entity.Enums;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using BUSINESS.Manager;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardContactInformation : BasePage
    {
        #region Private Constants
        /// <summary>
        /// The contact permission MSG
        /// </summary>
        private const string CONTACT_PERMISSION_MSG = "You don't have permission to view contact information, please contact to administrator.";
        /// <summary>
        /// The contact active tab
        /// </summary>
        private const string CONTACT_ACTIVE_TAB = "ContactActiveTab";       
        /// <summary>
        /// Archived
        /// </summary>
        private const string ARCHIVED = "ARCHIVED";      
        /// <summary>
        /// The credit limited
        /// </summary>
        private const string CREDIT_LIMITED = "IsCreditOrLimited";        
        /// <summary>
        /// The new flagtypename
        /// </summary>
        private const string NEW_FLAGTYPENAME = "Deceased";
        /// <summary>
        /// The isplayerdeceased
        /// </summary>
        private const string ISPLAYERDECEASED = "IsPlayerDeceased";
        /// <summary>
        /// The player identifier
        /// </summary>
        private long playerID = 0;
        /// <summary>
        /// The Archived alert
        /// </summary>
        private const string ARCHIVEDALERT = "ARCHIVEDALERT";
        /// <summary>
        /// The warn message
        /// </summary>
        /// 
        private const string NotAllowedAccountStatus = "NotAllowedAccountStatus";
        private const string CIAddressList = "CIAddressList";
        private const string CHK_OPT = "chkOpt";
        private const string Rbd_Preferred = "rdbPreferred";
        private const string PHONE = "Phone";
        private const string SOCIAL = "Social";
        private const string SMS = "SMS";
        private readonly Dictionary<string, string> ContactInfoControlIDSet = new Dictionary<string, string>
                                                                                {
                                                                                  { AppConstants.Email,AppConstants.Lnk_EmailAddress},
                                                                                  { AppConstants.Telephone,AppConstants.Lnk_Phone},
                                                                                  { AppConstants.Social,AppConstants.Lnk_Social},
                                                                                  { AppConstants.SMS,AppConstants.Lnk_SMS}
                                                                                 };


        private const string ContactVerificationColumn = "ContactVerificationStatusId";

        #endregion

        #region Variables & Objects
        private GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        private SessionInfo _objSessionInfo = new SessionInfo();
        private string _universalPlayerId = "";

        private PlayerStatusFlagsDAL objPlayerStatusFlagsDAL = new PlayerStatusFlagsDAL();
        private PlayerStatusFlags objPlayerStatusFlags = new PlayerStatusFlags();
        private GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
        private PlayerManager objPlayerManager = new PlayerManager();

        /// <summary>
        /// Gets or sets the enrollment type fields.
        /// </summary>
        /// <value>The enrollment type fields.</value>
        private EnrollmentTypeCriteria EnrollmentTypeFields
        {
            get
            {
                return ViewState["EnrollmentTypeFields"] != null ? (EnrollmentTypeCriteria)ViewState["EnrollmentTypeFields"] : new EnrollmentTypeCriteria();
            }
            set
            {
                ViewState["EnrollmentTypeFields"] = value;
            }
        }
        #endregion

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            btnDelete.Attributes.Add("onclick", "return DeleteConfirmation();");
            string groupList = string.Empty;
            if (Session[AppConstants.ADGroup_List] != null)
            {
                groupList = Convert.ToString(Session[AppConstants.ADGroup_List]);
            }
            if (Session[AppConstants.User_SessionData] != null)
            {
                _objSessionInfo = (SessionInfo)Session[AppConstants.User_SessionData];
            }
            if (Session[GlobalConstants.PLAYERID] == null)
            {
                Response.Redirect("Home.aspx", true);
            }
            objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(groupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
            if (this.ValidatePageOnInitialization("VIEWCONTACTINFOTAB", "CONTACT INFORMATION", ref _objSessionInfo, ref objGroupPermissionInfo, CommonPopup))
            {
                if (objGroupPermissionInfo.VIEWCONTACTINFORMATION)
                {
                    btnDelete.Attributes.Add("onclick", "return DeleteConfirmation();");
                    if (Session[AppConstants.Str_UniversalPlayerID] != null)
                        _universalPlayerId = Convert.ToString(Session[AppConstants.Str_UniversalPlayerID]);

                    hdnEditContactPermission.Value = objGroupPermissionInfo.EDITCONTACTINFORMATION.ToString();
                    hdnEditInfoPermission.Value = objGroupPermissionInfo.EDITCREDITACCOUNT.ToString();
                    hdnIsCredit.Value = Convert.ToString(Session[CREDIT_LIMITED]);
                    Session[ISPLAYERDECEASED] = objPlayerManager.PlayerDeceased(Convert.ToInt64(Session[GlobalConstants.PLAYERID]));
                    if (!IsPostBack)
                    {
                        if (_universalPlayerId != string.Empty)
                        {
                            BindEnrollmentCriteria();
                            BindPerferedContactInfo();
                            BindPlayerFlags();
                            chkPlayerStatus.Enabled = btnEdit.Enabled = btnDelete.Enabled = objGroupPermissionInfo.EDITCONTACTINFORMATION;
                            if (!objGroupPermissionInfo.EDITCONTACTINFORMATION)
                            {
                                btnAdd.Enabled = false;
                            }
                            if (Session[CONTACT_ACTIVE_TAB] != null)
                            {
                                LinkButton cssender = new LinkButton();
                                cssender.ID = Convert.ToString(Session[CONTACT_ACTIVE_TAB]);
                                //btnCommon_Click(cssender, null);
                                Session.Remove(CONTACT_ACTIVE_TAB);
                            }
                        }
                        var controlID = Convert.ToString(Session[AppConstants.PANELTOSHOW]);
                        Session[AppConstants.PANELTOSHOW] = string.Empty;
                        if (!string.IsNullOrEmpty(controlID) && ContactInfoControlIDSet.ContainsKey(controlID))
                        {
                            InitializeAndUpdateContactInfoPanels(ContactInfoControlIDSet[controlID]);
                        }
                    }
                    if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[AppConstants.ISCREDIT_OR_LIMITED]))
                    {
                        ValidateCreditCrLimitedPermissions();
                    }
                }
                else
                {
                    dvContactInformation.Visible = false;
                    dvError.Visible = true;
                    dvError.InnerText = CONTACT_PERMISSION_MSG;
                }
            }

            ScriptManager.RegisterStartupScript(Page, this.GetType(), AppConstants.STOP_PARENT, AppConstants.STOP_PARENT_METHOD, true);
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        /// <summary>
        /// Bind Player Flags
        /// </summary>
        private void BindPlayerFlags()
        {
            Int64 playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
            string filter = "FlagTypeName = 'Deceased' OR FlagTypeName= 'Do Not Contact'";
            DataSet dsStatus = objPlayerStatusFlagsDAL.GetPlayerStatusFlagsList(playerId);
            dsStatus.Tables[0].DefaultView.RowFilter = filter;
            DataTable dtStatus = dsStatus.Tables[0].DefaultView.ToTable();
            chkPlayerStatus.DataSource = dtStatus;
            chkPlayerStatus.DataValueField = "FlagTypeID";
            chkPlayerStatus.DataTextField = "FlagTypeName";
            chkPlayerStatus.DataBind();

            for (int i = 0; i < dtStatus.Rows.Count; i++)
            {
                bool isActive = Convert.ToBoolean(dtStatus.Rows[i][GlobalConstants.ACTIVE]);
                chkPlayerStatus.Items[i].Selected = isActive;

                if (chkPlayerStatus.Items[i].Text.Equals(NEW_FLAGTYPENAME, StringComparison.InvariantCultureIgnoreCase))
                {
                    chkPlayerStatus.Items[i].Text = NEW_FLAGTYPENAME;
                    Session[NEW_FLAGTYPENAME] = isActive;
                }
            }
        }

        #region Contact Tabs

        protected void wdgPhysicalAddress_InitializeRow(object sender, RowEventArgs e)
        {
            Int64 playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);

            wdgPhysicalAddress.Columns[ContactVerificationColumn].Hidden = !StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION;

            if (StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION)
            {
                List<PlayerAddress> listPlayerAdd = UpdateContactInformationDAL.GetPlayerAddress(playerId);                
                foreach (GridRecord rec in wdgPhysicalAddress.Rows)
                {
                    try
                    {
                        var contactVerificationStatus = (ImageButton)rec.Items[10]?.FindControl("ContactStatusButton");
                        if (contactVerificationStatus != null) 
                        {
                            if (StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION     
                                && Convert.ToInt16(listPlayerAdd[rec.Index].ContactVerificationStatusId) == Convert.ToInt16(ContactVerificationStatusEnum.VERIFIED))
                            {
                                contactVerificationStatus.ImageUrl = ContactVerificationConstant.VerifiedIconPath;
                                contactVerificationStatus.ToolTip = ContactVerificationConstant.VerifedToolTip;
                            }
                            else
                            {
                                contactVerificationStatus.ImageUrl = ContactVerificationConstant.UnVerifiedIconPath;
                                contactVerificationStatus.ToolTip = ContactVerificationConstant.UnVerifiedToolTip;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                    }                    
                }
            }
        }
        protected void WdgEmailAddress_InitializeRow(object sender, RowEventArgs e)
        {
            WdgEmailAddress.Columns[ContactVerificationColumn].Hidden = !StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION;

            if (StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION)
            {
                List<PlayerEmail> listPlayerEmail = UpdateContactInformationDAL.GetAllEmail(_universalPlayerId);
                foreach (GridRecord rec in WdgEmailAddress.Rows)
                {
                    try
                    {
                        var contactVerificationStatus = (ImageButton)rec.Items[5].FindControl("ContactStatusButton");
                        if (contactVerificationStatus != null)
                        {
                            if (StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION    
                                && Convert.ToInt16(listPlayerEmail[rec.Index].ContactVerificationStatusId) == Convert.ToInt16(ContactVerificationStatusEnum.VERIFIED))
                            {
                                contactVerificationStatus.ImageUrl = ContactVerificationConstant.VerifiedIconPath;
                                contactVerificationStatus.ToolTip = ContactVerificationConstant.VerifedToolTip;
                            }
                            else
                            {
                                contactVerificationStatus.ImageUrl = ContactVerificationConstant.UnVerifiedIconPath;
                                contactVerificationStatus.ToolTip = ContactVerificationConstant.UnVerifiedToolTip;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                    }
            }
            }
        }
        private void BindPhysicalAddress()
        {
            try
            {
                Session[CIAddressList] = null;
                Int64 playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
                List<PlayerAddress> listPlayerAdd = UpdateContactInformationDAL.GetPlayerAddress(playerId);
                if (listPlayerAdd != null)
                {
                    Session[CIAddressList] = listPlayerAdd;
                    wdgPhysicalAddress.ClearDataSource();
                    wdgPhysicalAddress.DataSource = listPlayerAdd;
                    wdgPhysicalAddress.DataBind();

                    foreach (GridRecord rec in wdgPhysicalAddress.Rows)
                    {
                        if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
                        {
                            var chkOptIn = (CheckBox)rec.Items[7].FindControl(CHK_OPT);
                            chkOptIn.Enabled = false;
                            var chkPreferred = (RadioButton)rec.Items[8].FindControl(Rbd_Preferred);
                            chkPreferred.Enabled = false;
                            var chkBad = (CheckBox)rec.Items[9].FindControl("chkBad");
                            chkBad.Enabled = false;
                        }
                        var hdnIsTempAddress = (HiddenField)rec.Items[8].FindControl("hdnIsTempAddress");
                        if (hdnIsTempAddress.Value.ToLower() == "true")
                        {
                            rec.Items[0].CssClass = "temporaryAddress";
                            rec.Items[1].CssClass = "temporaryAddress";
                            rec.Items[2].CssClass = "temporaryAddress";
                            rec.Items[3].CssClass = "temporaryAddress";
                            rec.Items[4].CssClass = "temporaryAddress";
                            rec.Items[5].CssClass = "temporaryAddress";
                            rec.Items[6].CssClass = "temporaryAddress";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindEmailAddress()
        {
            try
            {
                Session["CIEmailList"] = null;
                List<PlayerEmail> listPlayerEmail = UpdateContactInformationDAL.GetAllEmail(_universalPlayerId);
                if (listPlayerEmail != null)
                {
                    Session["CIEmailList"] = listPlayerEmail;
                    WdgEmailAddress.ClearDataSource();
                    WdgEmailAddress.DataSource = listPlayerEmail;
                    WdgEmailAddress.DataBind(); 
                    
                    foreach (GridRecord rec in WdgEmailAddress.Rows)
                    {
                        if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
                        {
                            var chkOptIn = (CheckBox)rec.Items[2].FindControl(CHK_OPT);
                            chkOptIn.Enabled = false;
                            var chkPreferred = (RadioButton)rec.Items[3].FindControl(Rbd_Preferred);
                            chkPreferred.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindPhone()
        {
            try
            {
                Session["CIPhoneList"] = null;
                List<PlayerPhone> listPlayerPhone = UpdateContactInformationDAL.getPlayerPhone(_universalPlayerId);
                if (listPlayerPhone != null)
                {
                    Session["CIPhoneList"] = listPlayerPhone;
                    wdgPhone.ClearDataSource();
                    wdgPhone.DataSource = listPlayerPhone;
                    wdgPhone.DataBind();

                    foreach (GridRecord rec in wdgPhone.Rows)
                    {
                        if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
                        {
                            var chkOptIn = (CheckBox)rec.Items[2].FindControl(CHK_OPT);
                            chkOptIn.Enabled = false;
                            var chkPreferred = (RadioButton)rec.Items[3].FindControl(Rbd_Preferred);
                            chkPreferred.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindSocial()
        {
            try
            {
                Session["CISocialList"] = null;
                Int64 playerId = Convert.ToInt64(Session["PlayerId"]);
                List<ContactSocial> listPlayerSocial = UpdateContactInformationDAL.getPlayerSocial(playerId, null);
                if (listPlayerSocial != null)
                {
                    Session["CISocialList"] = listPlayerSocial;
                    wdgSocial.ClearDataSource();
                    wdgSocial.DataSource = listPlayerSocial;
                    wdgSocial.DataBind();
                    foreach (GridRecord rec in wdgSocial.Rows)
                    {
                        if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
                        {
                            var chkOptIn = (CheckBox)rec.Items[2].FindControl(CHK_OPT);
                            chkOptIn.Enabled = false;
                            var chkPreferred = (RadioButton)rec.Items[3].FindControl(Rbd_Preferred);
                            chkPreferred.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindSms()
        {
            try
            {
                Session["CISmsList"] = null;
                Int64 playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
                List<ContactSMS> listPlayerSms = UpdateContactInformationDAL.getPlayerSMS(playerId, null);
                if (listPlayerSms != null)
                {
                    Session["CISmsList"] = listPlayerSms;
                    wdgSMS.ClearDataSource();
                    wdgSMS.DataSource = listPlayerSms;
                    wdgSMS.DataBind();
                    foreach (GridRecord rec in wdgSMS.Rows)
                    {
                        if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
                        {
                            var chkOptIn = (CheckBox)rec.Items[2].FindControl(CHK_OPT);
                            chkOptIn.Enabled = false;
                            var chkPreferred = (RadioButton)rec.Items[3].FindControl(Rbd_Preferred);
                            chkPreferred.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindEnrollmentCriteria()
        {
            if (Session[GlobalConstants.PLAYERID] != null)
            {
                var manager = new EnrollmentConfigurationManager();
                PlayerInfo playerInfo = EnrollmentDAL.GetPlayerInfo(Convert.ToInt64(Session[GlobalConstants.PLAYERID]));
                if (playerInfo != null && playerInfo.EnrollmentTypeId > 0)
                {
                    EnrollmentTypeFields = manager.GetEnrollmentTypeCriteria(playerInfo.EnrollmentTypeId);
                }
            }
        }

        private void BindPerferedContactInfo()
        {
            try
            {
                Int64 playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
                List<PlayerAddress> listPlayerAdd = UpdateContactInformationDAL.GetPlayerAddress(playerId);
                List<PlayerEmail> listPlayerEmail = UpdateContactInformationDAL.GetAllEmail(_universalPlayerId);
                List<PlayerPhone> listPlayerPhone = UpdateContactInformationDAL.getPlayerPhone(_universalPlayerId);
                List<ContactSMS> listPlayerSms = UpdateContactInformationDAL.getPlayerSMS(playerId, null);
                List<ContactSocial> listPlayerSocial = UpdateContactInformationDAL.getPlayerSocial(playerId, null);
                var lstGlobalListEntities = new List<ListEntity>();
                int count = 0;
                foreach (var item in listPlayerAdd)
                {
                    if (!item.IsTempAddress)
                    {
                        count = count + 1;
                    }
                }
                Session["NonTempAddress"] = count;
                Session["listPlayerAdd"] = listPlayerAdd.Count;
                var add = listPlayerAdd.FirstOrDefault(x => Convert.ToBoolean(x.Preferred));
                if (add != null)
                {
                    string strAddress2 = string.IsNullOrEmpty(add.Address2) ? "" : (" " + add.Address2);
                    string strAddress3 = string.IsNullOrEmpty(add.Address3) ? "" : (" " + add.Address3);
                    string strCity = string.IsNullOrEmpty(add.City) ? "" : (" " + add.City);
                    string strState = string.IsNullOrEmpty(add.StateCode) ? "" : (", " + add.StateCode);
                    string strZip = string.IsNullOrEmpty(add.ZipCode) ? "" : (" " + add.ZipCode);
                    string strcountry = string.IsNullOrEmpty(add.CountryCode) ? "" : (", " + add.CountryCode);
                    string completeaddress = add.Address1 + strAddress2 + strAddress3 + strCity + strState + strZip +
                                             strcountry;
                    lblAddress.Text = add.Address1;
                    optPhysicalAddress.Checked = Convert.ToBoolean(add.GlobalPrefrence);
                    optPhysicalAddress.Enabled = true;
                    lstGlobalListEntities.Add(new ListEntity { ID = add.ID, Name = "optPhysicalAddress" });
                }
                else
                    optPhysicalAddress.Checked = optPhysicalAddress.Enabled = false;

                var email = listPlayerEmail.FirstOrDefault(x => Convert.ToBoolean(x.Preferred));
                if (email != null)
                {
                    lblEmail.Text = email.EmailAddress;
                    optEmailAddress.Checked = Convert.ToBoolean(email.GlobalPrefrence);
                    optEmailAddress.Enabled = true;
                    lstGlobalListEntities.Add(new ListEntity { ID = email.ID, Name = "optEmailAddress" });
                }
                else
                    optEmailAddress.Checked = optEmailAddress.Enabled = false;

                var phone = listPlayerPhone.FirstOrDefault(x => Convert.ToBoolean(x.Preferred));
                if (phone != null)
                {
                    string phoneNumber = phone.FormattedPhoneNumber;
                    lblPhone.Text = phoneNumber;
                    optPhone.Checked = Convert.ToBoolean(phone.GlobalPrefrence);
                    optPhone.Enabled = true;
                    lstGlobalListEntities.Add(new ListEntity { ID = phone.ID, Name = "optPhone" });
                }
                else
                    optPhone.Checked = optPhone.Enabled = false;


                var social = listPlayerSocial.FirstOrDefault(x => Convert.ToBoolean(x.Preferred));
                if (social != null)
                {
                    lblSocialNetwork.Text = social.AccountIdentifier;
                    optSocial.Checked = Convert.ToBoolean(social.GlobalPreferences);
                    optSocial.Enabled = true;
                    lstGlobalListEntities.Add(new ListEntity { ID = social.PlayerSocialID, Name = "optSocial" });
                }
                else
                    optSocial.Checked = optSocial.Enabled = false;

                var sms = listPlayerSms.FirstOrDefault(x => Convert.ToBoolean(x.Preferred));
                if (sms != null)
                {
                    lblSMS.Text = sms.FormattedPhoneNumber;
                    optSMS.Checked = Convert.ToBoolean(sms.GlobalPreferences);
                    optSMS.Enabled = true;
                    lstGlobalListEntities.Add(new ListEntity { ID = sms.PlayerSMSID, Name = "optSMS" });
                }
                else
                    optSMS.Checked = optSMS.Enabled = false;

                ViewState["lstGlobalListEntities"] = lstGlobalListEntities;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion

        #region Button Events

        protected void btnCommon_Click(object sender, EventArgs e)
        {
            string buttonId = string.Empty;
            if (sender != null && sender is Button)
            {
                var ctrl = (Button)sender;
                buttonId = ctrl.ID;
            }
            else if (sender != null && sender is LinkButton)
            {
                var ctrl = (LinkButton)sender;
                buttonId = ctrl.ID;
            }
            InitializeAndUpdateContactInfoPanels(buttonId);
        }

        private void InitializeAndUpdateContactInfoPanels(string buttonId)
        {
            btnDelete.Visible = false;
            lblMessage.Text = String.Empty;
            hdnIsContactRequired.Value = String.Empty;
            btnEmailAddress.CssClass =
                btnPhone.CssClass = btnSocial.CssClass = btnSMS.CssClass = btnPhysicalAddress.CssClass = "btn btn-sm btn-block btn-outline-info";
            switch (buttonId)
            {
                case "lnkPhysicalAddress":
                case "btnPhysicalAddress":
                    btnAdd.OnClientClick = "ShowUpdateAddressContactPopup(0)";
                    pnlPhysical.Visible = pnlTabSection.Visible = true;
                    pnlEmailAddress.Visible = pnlPhone.Visible = pnlSocial.Visible = pnlSMS.Visible = false;
                    BindPhysicalAddress();
                    btnPhysicalAddress.AddCssClass("btn-info");
                    btnPhysicalAddress.RemoveCssClass("btn-outline-info");
                    Session["ContactActiveTab"] = "lnkPhysicalAddress";
                    ValidateCreditCrLimitedPermissions();
                    if (!objGroupPermissionInfo.EDITCONTACTINFORMATION)
                    {
                        btnAdd.Enabled = false;
                    }
                    btnEdit.Enabled = false;
                    btnDelete.Visible = objGroupPermissionInfo.EDITCONTACTINFORMATION;
                    btnDelete.Enabled = false;
                    if (wdgPhysicalAddress.Rows.Count == 1 && EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName.ToUpper() == "ADDRESS").IsRequired)
                    {
                        hdnIsContactRequired.Value = "TRUE";
                    }
                    break;
                case "lnkEmailAddress":
                case "btnEmailAddress":
                    btnSave.Enabled = true;
                    btnEdit.Enabled = false;
                    btnAdd.Enabled = true;
                    lblCrLtMsg.Visible = false;
                    btnAdd.OnClientClick = "ShowUpdateEmailContactPopup(0)";
                    pnlEmailAddress.Visible = pnlTabSection.Visible = true;
                    pnlPhone.Visible = pnlPhysical.Visible = pnlSocial.Visible = pnlSMS.Visible = false;
                    BindEmailAddress();
                    btnEmailAddress.AddCssClass("btn-info");
                    btnEmailAddress.RemoveCssClass("btn-outline-info");
                    ValidateCreditCrLimitedPermissions();
                    if (!objGroupPermissionInfo.EDITCONTACTINFORMATION)
                    {
                        btnAdd.Enabled = false;
                    }
                    Session["ContactActiveTab"] = "lnkEmailAddress";
                    btnDelete.Visible = objGroupPermissionInfo.EDITCONTACTINFORMATION;
                    btnDelete.Enabled = false;
                    if (WdgEmailAddress.Rows.Count == 1 && EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName.ToUpper() == "EMAIL ADDRESS").IsRequired)
                    {
                        hdnIsContactRequired.Value = "TRUE";
                    }
                    break;
                case "lnkPhone":
                case "btnPhone":
                    btnSave.Enabled = true;
                    btnEdit.Enabled = false;
                    btnAdd.Enabled = true;
                    lblCrLtMsg.Visible = false;
                    btnAdd.OnClientClick = "ShowUpdateTelephoneContactPopup(0)";
                    pnlPhone.Visible = pnlTabSection.Visible = true;
                    pnlPhysical.Visible = pnlEmailAddress.Visible = pnlSocial.Visible = pnlSMS.Visible = false;
                    BindPhone();
                    btnPhone.AddCssClass("btn-info");
                    btnPhone.RemoveCssClass("btn-outline-info");
                    ValidateCreditCrLimitedPermissions();
                    if (!objGroupPermissionInfo.EDITCONTACTINFORMATION)
                    {
                        btnAdd.Enabled = false;
                    }
                    Session["ContactActiveTab"] = "lnkPhone";
                    btnDelete.Visible = objGroupPermissionInfo.EDITCONTACTINFORMATION;
                    btnDelete.Enabled = false;
                    if (wdgPhone.Rows.Count == 1 && EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName.ToUpper() == "TELEPHONE").IsRequired)
                    {
                        hdnIsContactRequired.Value = "TRUE";
                    }
                    break;
                case "lnkSocial":
                case "btnSocial":
                    btnSave.Enabled = true;
                    btnEdit.Enabled = false;
                    btnAdd.Enabled = true;
                    lblCrLtMsg.Visible = false;
                    btnAdd.OnClientClick = "ShowUpdateSocialContactPopup(0)";
                    pnlSocial.Visible = pnlTabSection.Visible = true;
                    pnlPhysical.Visible = pnlEmailAddress.Visible = pnlPhone.Visible = pnlSMS.Visible = false;
                    BindSocial();
                    btnSocial.AddCssClass("btn-info");
                    btnSocial.RemoveCssClass("btn-outline-info");
                    ValidateCreditCrLimitedPermissions();
                    if (!objGroupPermissionInfo.EDITCONTACTINFORMATION)
                    {
                        btnAdd.Enabled = false;
                    }
                    btnDelete.Visible = objGroupPermissionInfo.EDITCONTACTINFORMATION;
                    btnDelete.Enabled = false;
                    if (wdgSocial.Rows.Count == 1 && EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName.ToUpper() == "SOCIAL NETWORK").IsRequired)
                    {
                        hdnIsContactRequired.Value = "TRUE";
                    }
                    Session["ContactActiveTab"] = "lnkSocial";
                    break;
                case "lnkSMS":
                case "btnSMS":
                    btnSave.Enabled = true;
                    btnEdit.Enabled = false;
                    btnAdd.Enabled = true;
                    lblCrLtMsg.Visible = false;
                    btnAdd.OnClientClick = "ShowUpdateSMSContactPopup(0)";
                    pnlSMS.Visible = pnlTabSection.Visible = true;
                    pnlPhysical.Visible = pnlEmailAddress.Visible = pnlPhone.Visible = pnlSocial.Visible = false;
                    BindSms();
                    btnSMS.AddCssClass("btn-info");
                    btnSMS.RemoveCssClass("btn-outline-info");
                    ValidateCreditCrLimitedPermissions();
                    if (!objGroupPermissionInfo.EDITCONTACTINFORMATION)
                    {
                        btnAdd.Enabled = false;
                    }
                    btnDelete.Visible = objGroupPermissionInfo.EDITCONTACTINFORMATION;
                    btnDelete.Enabled = false;
                    if (wdgSMS.Rows.Count == 1 && EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName.ToUpper() == "SMS").IsRequired)
                    {
                        hdnIsContactRequired.Value = "TRUE";
                    }
                    Session["ContactActiveTab"] = "lnkSMS";
                    break;
            }
        }

        private void ValidateCreditCrLimitedPermissions()
        {
            if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
            {
                btnSave.Enabled = false;
                btnEdit.Enabled = false;
                btnAdd.Enabled = false;
                btnCancel.Enabled = false;

                optPhysicalAddress.Enabled = false;
                optEmailAddress.Enabled = false;
                optPhone.Enabled = false;
                optSocial.Enabled = false;
                optSMS.Enabled = false;

                chkPlayerStatus.Enabled = false;

                lblCrLtMsg.Visible = Convert.ToBoolean(Session[CREDIT_LIMITED]);

                if (Session["IsCredit"] != null && Convert.ToBoolean(Session["IsCredit"]))
                    lblCrLtMsg.Text = Resource.CrLtPermissionDeniedErrMsg;
                else if (Session["IsLimited"] != null && Convert.ToBoolean(Session["IsLimited"]))
                    lblCrLtMsg.Text = Resource.CrLtPermissionDeniedErrMsg;
                else
                    lblCrLtMsg.Text = string.Empty;
            }
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (pnlPhysical.Visible == true && wdgPhysicalAddress.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgPhysicalAddress.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                string id = onekey[0].ToString();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowUpdateAddressContactPopup",
                    "ShowUpdateAddressContactPopup(" + id + ");", true);
            }
            else if (pnlEmailAddress.Visible == true && WdgEmailAddress.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = WdgEmailAddress.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                string id = onekey[0].ToString();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowUpdateEmailContactPopup",
                    "ShowUpdateEmailContactPopup(" + id + ");", true);
            }
            else if (pnlPhone.Visible == true && wdgPhone.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgPhone.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                string id = onekey[0].ToString();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowUpdateTelephoneContactPopup",
                    "ShowUpdateTelephoneContactPopup(" + id + ");", true);
            }
            else if (pnlSocial.Visible == true && wdgSocial.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgSocial.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                string id = onekey[0].ToString();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowUpdateSocialContactPopup",
                    "ShowUpdateSocialContactPopup(" + id + ");", true);
            }

            else if (pnlSMS.Visible == true && wdgSMS.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgSMS.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                string id = onekey[0].ToString();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowUpdateSMSContactPopup",
                    "ShowUpdateSMSContactPopup(" + id + ");", true);
            }
        }

        /// <summary>
        /// Handles the OnClick event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_OnClick(object sender, EventArgs e)
        {
            SaveContactInformationGrid();
        }

        private void SaveContactInformationGrid()
        {
            try
            {
                var playerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
                var addressesList = UpdateContactInformationDAL.GetPlayerAddress(playerID);
                var telephonesList = UpdateContactInformationDAL.getPlayerPhone(_universalPlayerId);
                var emailsList = UpdateContactInformationDAL.GetAllEmail(_universalPlayerId);
                var socialsList = UpdateContactInformationDAL.getPlayerSocial(playerID, null);
                var smsList = UpdateContactInformationDAL.getPlayerSMS(playerID, null);

                #region Update Player Flags
                PublishHelper publishHelper = new PublishHelper();
                long loginUserId;
                var loginId = Convert.ToString(HttpContext.Current.Session[GlobalConstants.LOGIN_USER_ID]);
                long.TryParse(loginId, out loginUserId);
                bool isPlayerDeceased = Convert.ToBoolean(Session[ISPLAYERDECEASED]);
                foreach (ListItem li in chkPlayerStatus.Items)
                {
                    DataSet ds = null;
                    objPlayerStatusFlags.FlagTypeID = Convert.ToInt64(li.Value);
                    objPlayerStatusFlags.Active = li.Selected;
                    objPlayerStatusFlags.PlayerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                    objPlayerStatusFlags.CreatedBy = _objSessionInfo.LoginName;
                    objPlayerStatusFlags.userId = _objSessionInfo.LoginName;
                    objPlayerStatusFlags.authorizerID = _objSessionInfo.LoginName;
                    objPlayerStatusFlags.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    objPlayerStatusFlagsDAL.UpdatePlayerStatusFlags(objPlayerStatusFlags);
                    if (li.Text == NEW_FLAGTYPENAME && li.Selected && !isPlayerDeceased)
                    {
                        ds = objPlayerManager.AddRemoveDeaceasedFlag(Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString()), true, _objSessionInfo.LoginName);
                    }
                    else if (li.Text == NEW_FLAGTYPENAME && !li.Selected && isPlayerDeceased)
                    {
                        ds = objPlayerManager.AddRemoveDeaceasedFlag(Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString()), false, _objSessionInfo.LoginName);
                    }
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        publishHelper.PublishMessageToOutbound(ds, Session[GlobalConstants.UniversalPlayerId_Str].ToString(), loginUserId);
                    }
                }
                SetMessage(Resource.Contact_Updated, true);
                #endregion

                #region Update Player Address Flags
                if (pnlPhysical.Visible)
                {
                    var objPlayerAddressList = new List<PlayerAddress>();
                    foreach (GridRecord rec in wdgPhysicalAddress.Rows)
                    {
                        object value = rec.DataKey[0];
                        var chkOpt = (CheckBox)rec.Items[7].FindControl(CHK_OPT);
                        var chkBad = (CheckBox)rec.Items[9].FindControl("chkBad");
                        var rdbPreferred = (RadioButton)rec.Items[8].FindControl(Rbd_Preferred); //
                        var isTemp = (HiddenField)rec.Items[8].FindControl("hdnIsTempAddress");
                        var ID = Convert.ToInt64(value);
                        var objPlayeraddress = addressesList.FirstOrDefault(x => x.ID == ID);

                        if (objPlayeraddress != null)
                        {
                            objPlayeraddress.Preferred = rdbPreferred.Checked;
                            objPlayeraddress.UpdatedBy = _objSessionInfo.LoginName;
                            objPlayeraddress.UpdatedDate = DateTime.Now;
                            objPlayeraddress.Active = true;
                            objPlayeraddress.Bad = chkBad.Checked;
                            objPlayeraddress.OptIn = chkOpt.Checked;
                            objPlayeraddress.GlobalPrefrence = null;
                            objPlayeraddress.PlayerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                            objPlayeraddress.IsTempAddress = Convert.ToBoolean(isTemp.Value);
                            objPlayeraddress.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                            objPlayeraddress.userId = _objSessionInfo.LoginName;
                            objPlayeraddress.authorizerID = null;
                            objPlayerAddressList.Add(objPlayeraddress);
                        }
                    }

                    Func<PlayerAddress, bool> validatePreferred = objPlayerAddress =>
                    {
                        var res = false;

                        if (objPlayerAddress.Bad && (objPlayerAddress.Preferred.GetValueOrDefault(false) || objPlayerAddress.OptIn))
                        {
                            SetMessage(Resource.BAD_STATUS_CANNOT_BE_SELECTED, false);
                            res = true;
                        }
                        return res;
                    };
                    if (objPlayerAddressList.Any(validatePreferred))
                    {
                        return;
                    }
                    else
                    {
                        objPlayerAddressList.ForEach(objPlayerAddress =>
                        {
                            UpdateContactInformationDAL.UpdateContactInformationMailDefault(objPlayerAddress);
                            if (objPlayerAddress.Bad)
                            {
                                ContactInformationHelper.ValidateAndUpdatePreferredContactInfo(objPlayerAddress.ID, GlobalConstants.ADDRESS, (List<PlayerAddress>)Session[CIAddressList]);
                            }
                        });
                    }

                    BindPhysicalAddress();
                }
                #endregion

                #region Update Player Email Flags

                if (pnlEmailAddress.Visible)
                {
                    var objPlayerEmailList = new List<PlayerEmail>();

                    foreach (GridRecord rec in WdgEmailAddress.Rows)
                    {
                        object value = rec.DataKey[0];
                        var chkOpt = (CheckBox)rec.Items[2].FindControl(CHK_OPT);
                        var rdbPreferred = (RadioButton)rec.Items[3].FindControl(Rbd_Preferred);
                        var ID = Convert.ToInt64(value);
                        var objPlayerEmail = emailsList.FirstOrDefault(x => x.ID == ID);
                        if (objPlayerEmail != null)
                        {
                            objPlayerEmail.Preferred = rdbPreferred.Checked;
                            objPlayerEmail.UpdatedBy = _objSessionInfo.LoginName;
                            objPlayerEmail.UpdatedDate = DateTime.Now;
                            objPlayerEmail.Active = true;
                            objPlayerEmail.OptIn = chkOpt.Checked;
                            objPlayerEmail.GlobalPrefrence = null;
                            objPlayerEmail.PlayerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                            objPlayerEmail.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                            objPlayerEmail.userId = _objSessionInfo.LoginName;
                            objPlayerEmail.authorizerID = null;
                            objPlayerEmailList.Add(objPlayerEmail);
                        }
                    }

                    Func<PlayerEmail, bool> validatePreferred = objPlayerEmail =>
                    {
                        var res = false;

                        if (objPlayerEmail.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()) && (objPlayerEmail.Preferred.GetValueOrDefault(false) || objPlayerEmail.OptIn))
                        {
                            var email = emailsList.FirstOrDefault(em => em.ID == objPlayerEmail.ID);
                            SetMessage($"Cannot be selected as preferred/Opt-In for {email.ContactStatusDesc} status", false);
                            res = true;
                        }
                        return res;
                    };
                    if (objPlayerEmailList.Any(validatePreferred))
                    {
                        return;
                    }
                    else
                    {
                        objPlayerEmailList.ForEach(objPlayerEmail => UpdateContactInformationDAL.UpdateContactInformationEmail(objPlayerEmail));
                    }

                    BindEmailAddress();
                }

                #endregion

                #region Update Player Phone Flags

                if (pnlPhone.Visible)
                {
                    var objPlayerPhoneList = new List<PlayerPhone>();

                    foreach (GridRecord rec in wdgPhone.Rows)
                    {
                        object value = rec.DataKey[0];
                        var chkOpt = (CheckBox)rec.Items[2].FindControl(CHK_OPT);
                        var rdbPreferred = (RadioButton)rec.Items[3].FindControl(Rbd_Preferred);
                        var ID = Convert.ToInt64(value);
                        var objPlayerPhone = telephonesList.FirstOrDefault(x => x.ID == ID);

                        if (objPlayerPhone != null)
                        {
                            objPlayerPhone.Preferred = rdbPreferred.Checked;
                            objPlayerPhone.UpdatedBy = _objSessionInfo.LoginName;
                            objPlayerPhone.UpdatedDate = DateTime.Now;
                            objPlayerPhone.OptIn = chkOpt.Checked;
                            objPlayerPhone.Active = true;
                            objPlayerPhone.GlobalPrefrence = null;
                            objPlayerPhone.PlayerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                            objPlayerPhone.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                            objPlayerPhone.userId = _objSessionInfo.LoginName;
                            objPlayerPhone.authorizerID = null;
                            objPlayerPhoneList.Add(objPlayerPhone);
                        }
                    }

                    Func<PlayerPhone, bool> validatePreferred = objPlayerPhone =>
                    {
                        var res = false;

                        if (objPlayerPhone.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()) && (objPlayerPhone.Preferred.GetValueOrDefault(false) || objPlayerPhone.OptIn))
                        {
                            var phone = telephonesList.FirstOrDefault(ph => ph.ID == objPlayerPhone.ID);
                            SetMessage($"Cannot be selected as preferred/Opt-In for {phone.ContactStatusDesc} status", false);
                            res = true;
                        }
                        return res;
                    };

                    if (objPlayerPhoneList.Any(validatePreferred))
                    {
                        return;
                    }
                    else
                    {
                        objPlayerPhoneList.ForEach(objPlayerPhone => UpdateContactInformationDAL.UpdatePlayerPhone(objPlayerPhone));
                    }

                    BindPhone();
                }

                #endregion

                #region Update Player Social Flags

                if (pnlSocial.Visible)
                {
                    var objContactSocialList = new List<ContactSocial>();
                    foreach (GridRecord rec in wdgSocial.Rows)
                    {
                        object value = rec.DataKey[0];
                        var chkOpt = (CheckBox)rec.Items[2].FindControl(CHK_OPT);
                        var rdbPreferred = (RadioButton)rec.Items[3].FindControl(Rbd_Preferred);
                        var PlayerSocialID = Convert.ToInt64(value);
                        var objContactSocial = socialsList.FirstOrDefault(x => x.PlayerSocialID == PlayerSocialID);

                        if (objContactSocial != null)
                        {
                            objContactSocial.Preferred = rdbPreferred.Checked;
                            objContactSocial.UpdatedBy = _objSessionInfo.LoginName;
                            objContactSocial.UpdatedDate = DateTime.Now;
                            objContactSocial.Status = true;
                            objContactSocial.OptIn = chkOpt.Checked;
                            objContactSocial.GlobalPreferences = null;
                            objContactSocial.PlayerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                            objContactSocialList.Add(objContactSocial);
                        }
                    }

                    Func<ContactSocial, bool> validatePreferred = objContactSocial =>
                    {
                        var res = false;

                        if (objContactSocial.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()) && (objContactSocial.Preferred.GetValueOrDefault(false) || objContactSocial.OptIn))
                        {
                            var social = socialsList.FirstOrDefault(sc => sc.PlayerSocialID == objContactSocial.PlayerSocialID);
                            SetMessage($"Cannot be selected as preferred/Opt-In for {social.ContactStatusDesc} status", false);
                            res = true;
                        }
                        return res;
                    };

                    if (objContactSocialList.Any(validatePreferred))
                    {
                        return;
                    }
                    else
                    {
                        objContactSocialList.ForEach(objContactSocial => UpdateContactInformationDAL.UpdateContactInfoSocial(objContactSocial));
                    }
                    BindSocial();
                }

                #endregion

                #region Update Player SMS Flags

                if (pnlSMS.Visible)
                {
                    var objContactSMSList = new List<ContactSMS>();
                    foreach (GridRecord rec in wdgSMS.Rows)
                    {
                        object value = rec.DataKey[0];
                        var chkOpt = (CheckBox)rec.Items[2].FindControl(CHK_OPT);
                        var rdbPreferred = (RadioButton)rec.Items[3].FindControl(Rbd_Preferred);

                        var PlayerSMSID = Convert.ToInt64(value);
                        var objContactSMS = smsList.FirstOrDefault(x => x.PlayerSMSID == PlayerSMSID);
                        if (objContactSMS != null)
                        {
                            objContactSMS.Preferred = rdbPreferred.Checked;
                            objContactSMS.UpdatedBy = _objSessionInfo.LoginName;
                            objContactSMS.UpdatedDate = DateTime.Now;
                            objContactSMS.OptIn = chkOpt.Checked;
                            objContactSMS.Status = true;
                            objContactSMS.GlobalPreferences = null;
                            objContactSMS.PlayerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                            objContactSMSList.Add(objContactSMS);
                        }
                    }

                    Func<ContactSMS, bool> validatePreferred = objContactSMS =>
                    {
                        var res = false;

                        if (objContactSMS.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()) && (objContactSMS.Preferred.GetValueOrDefault(false) || objContactSMS.OptIn))
                        {
                            var sms = smsList.FirstOrDefault(sc => sc.PlayerSMSID == objContactSMS.PlayerSMSID);
                            SetMessage($"Cannot be selected as preferred/Opt-In for {sms.ContactStatusDesc} status", false);
                            res = true;
                        }
                        return res;
                    };

                    if (objContactSMSList.Any(validatePreferred))
                    {
                        return;
                    }
                    else
                    {
                        objContactSMSList.ForEach(objContactSMS => UpdateContactInformationDAL.UpdateContactInfoSMS(objContactSMS));
                    }
                    BindSms();
                }
                #endregion

                SyncPlayerAfterUpdate(Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString()), _universalPlayerId);

                BindPerferedContactInfo();
                BindPlayerFlags();

                if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
                {
                    optPhysicalAddress.Enabled = false;
                }

                foreach (ListItem li in chkPlayerStatus.Items)
                {
                    if (li.Text == NEW_FLAGTYPENAME && li.Selected)
                        Session["IsCloseButton"] = null;
                        Response.Redirect($"PlayerDashBoard.aspx?UPlayerId={Session[GlobalConstants.UniversalPlayerId_Str]}&PlayerId={Session[GlobalConstants.PLAYER_ID]}");
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void SyncPlayerAfterUpdate(long playerID, string universalPlayerID)
        {
            try
            {
                long loginUserId;
                var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                long.TryParse(loginId, out loginUserId);
                new Thread(() =>
                {
                    try
                    {
                        //Sending 0 propertyID so that it can send the request to own CMS as well
                        SyncPlayerData syncPlayer = new SyncPlayerData(playerID, universalPlayerID, "", _objSessionInfo.LoginName, 0, true, true, true, true, false, true, true);
                        syncPlayer.SyncPlayer(loginUserId);
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                    }
                }
                ).Start();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void btnCancel_OnClick(object sender, EventArgs e)
        {
            BindPerferedContactInfo();
            BindPlayerFlags();
            pnlTabSection.Visible = false;
            if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
            {
                optPhysicalAddress.Enabled = false;
            }
            btnSave.Enabled = true;
        }

        #endregion

        protected void chkPlayerStatus_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            bool isDeceased = false;
            foreach (ListItem li in chkPlayerStatus.Items)
            {
                if (li.Text.ToUpper().Contains(NEW_FLAGTYPENAME) && li.Selected)
                {
                    isDeceased = true;
                }

            }
            if (!isDeceased) return;
            foreach (ListItem li in chkPlayerStatus.Items)
            {
                li.Selected = true;
            }
        }

        protected void optGlobalPreference_OnCheckedChanged(object sender, EventArgs e)
        {
            var opt = (RadioButton)sender;
            var lstGlobalListEntities = (List<ListEntity>)ViewState["lstGlobalListEntities"];
            var result = lstGlobalListEntities.FirstOrDefault(x => x.Name.Equals(opt.ID));

            if (result.Name == "optPhysicalAddress")
            {
                var objPlayerAddress = EnrollmentDAL.GetAddress(Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString()), Convert.ToInt64(result.ID)).FirstOrDefault(x => x.ID == Convert.ToInt64(result.ID));
                bool isTemporary = false;
                if (objPlayerAddress.TempAddressEndDateTime > DateTime.MinValue && objPlayerAddress.TempAddressStartDateTime > DateTime.MinValue)
                    isTemporary = true;
                else
                    isTemporary = false;

                if (objPlayerAddress != null)
                {
                    objPlayerAddress.ID = Convert.ToInt64(result.ID);
                    objPlayerAddress.Primary = true;
                    objPlayerAddress.GlobalPrefrence = true;
                    objPlayerAddress.UpdatedBy = _objSessionInfo.LoginName;
                    objPlayerAddress.UpdatedDate = DateTime.Now;
                    objPlayerAddress.Active = true;
                    objPlayerAddress.IsTempAddress = isTemporary;
                    objPlayerAddress.PlayerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                    objPlayerAddress.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    objPlayerAddress.userId = _objSessionInfo.LoginName;
                    objPlayerAddress.authorizerID = null;

                    if (objPlayerAddress.Bad && (objPlayerAddress.Preferred.GetValueOrDefault(false) || objPlayerAddress.OptIn || objPlayerAddress.GlobalPrefrence.GetValueOrDefault(false)))
                    {
                        SetMessage($"Cannot be selected as preferred/opt-in/global preference for Bad status", false);
                        return;
                    }
                    else
                    {
                        UpdateContactInformationDAL.UpdateContactInformationMailDefault(objPlayerAddress);
                    }
                }
            }
            else if (result.Name == "optEmailAddress")
            {
                var objPlayerEmail = EnrollmentDAL.GetEmail(Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString()), result.ID).FirstOrDefault();
                if(objPlayerEmail != null)
                {
                    objPlayerEmail.ID = Convert.ToInt64(result.ID);
                    objPlayerEmail.Primary = true;
                    objPlayerEmail.GlobalPrefrence = true;
                    objPlayerEmail.UpdatedBy = _objSessionInfo.LoginName;
                    objPlayerEmail.UpdatedDate = DateTime.Now;
                    objPlayerEmail.Active = true;
                    objPlayerEmail.PlayerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                    objPlayerEmail.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    objPlayerEmail.userId = _objSessionInfo.LoginName;
                    objPlayerEmail.authorizerID = null;

                    if (objPlayerEmail.ContactStatusTypeID.GetValueOrDefault(0).ToString().IsIn(AppConstants.FOUR, AppConstants.FIVE) && (objPlayerEmail.Preferred.GetValueOrDefault(false) || objPlayerEmail.OptIn || objPlayerEmail.GlobalPrefrence.GetValueOrDefault(false)))
                    {
                        SetMessage($"Cannot be selected as preferred/opt-in/global preference for {objPlayerEmail.ContactStatusDesc} status", false);
                        return;
                    }
                    else
                    {
                        UpdateContactInformationDAL.UpdateContactInformationEmail(objPlayerEmail);
                    }
                }
            }
            else if (result.Name == "optPhone")
            {
                var objPlayerPhone = EnrollmentDAL.GetPhone(Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString()), result.ID).FirstOrDefault();
                if(objPlayerPhone != null)
                {
                    objPlayerPhone.ID = Convert.ToInt64(result.ID);
                    objPlayerPhone.Primary = true;
                    objPlayerPhone.GlobalPrefrence = true;
                    objPlayerPhone.UpdatedBy = _objSessionInfo.LoginName;
                    objPlayerPhone.UpdatedDate = DateTime.Now;
                    objPlayerPhone.Active = true;
                    objPlayerPhone.PlayerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                    objPlayerPhone.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    objPlayerPhone.userId = _objSessionInfo.LoginName;
                    objPlayerPhone.authorizerID = null;

                    if (objPlayerPhone.ContactStatusTypeID.GetValueOrDefault(0).ToString().IsIn(AppConstants.FOUR, AppConstants.FIVE) && (objPlayerPhone.Preferred.GetValueOrDefault(false) || objPlayerPhone.OptIn || objPlayerPhone.GlobalPrefrence.GetValueOrDefault(false)))
                    {
                        SetMessage($"Cannot be selected as preferred/opt-in/global preference for {objPlayerPhone.ContactStatusDesc} status", false);
                        return;
                    }
                    else
                    {
                        UpdateContactInformationDAL.UpdatePlayerPhone(objPlayerPhone);
                    }
                }
            }
            else if (result.Name == "optSocial")
            {
                var objContactSocial = EnrollmentDAL.GetSocial(Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString()), result.ID).FirstOrDefault();
                if(objContactSocial != null)
                {
                    objContactSocial.PlayerSocialID = Convert.ToInt64(result.ID);
                    // Preferred = true,
                    objContactSocial.GlobalPreferences = true;
                    objContactSocial.UpdatedBy = _objSessionInfo.LoginName;
                    objContactSocial.UpdatedDate = DateTime.Now;
                    objContactSocial.Status = true;
                    objContactSocial.PlayerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());

                    if (objContactSocial.ContactStatusTypeID.GetValueOrDefault(0).ToString().IsIn(AppConstants.FOUR, AppConstants.FIVE) && (objContactSocial.Preferred.GetValueOrDefault(false) || objContactSocial.OptIn || objContactSocial.GlobalPreferences.GetValueOrDefault(false)))
                    {
                        SetMessage($"Cannot be selected as preferred/opt-in/global preference for {objContactSocial.ContactStatusDesc} status", false);
                        return;
                    }
                    else
                    {
                        UpdateContactInformationDAL.UpdateContactInfoSocial(objContactSocial);
                    }
                }
            }
            else if (result.Name == "optSMS")
            {
                var objContactSms = EnrollmentDAL.GetSms(Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString()), result.ID).FirstOrDefault();

                if(objContactSms != null)
                {
                    objContactSms.PlayerSMSID = Convert.ToInt64(result.ID);
                    //Preferred = true,
                    objContactSms.GlobalPreferences = true;
                    objContactSms.UpdatedBy = _objSessionInfo.LoginName;
                    objContactSms.UpdatedDate = DateTime.Now;
                    objContactSms.Status = true;
                    objContactSms.PlayerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());

                    if (objContactSms.ContactStatusTypeID.GetValueOrDefault(0).ToString().IsIn(AppConstants.FOUR, AppConstants.FIVE) && (objContactSms.Preferred.GetValueOrDefault(false) || objContactSms.OptIn || objContactSms.GlobalPreferences.GetValueOrDefault(false)))
                    {
                        SetMessage($"Cannot be selected as preferred/opt-in/global preference for {objContactSms.ContactStatusDesc} status", false);
                        return;
                    }
                    else
                    {
                        UpdateContactInformationDAL.UpdateContactInfoSMS(objContactSms);
                    }
                }
            }

            SyncPlayerAfterUpdate(Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString()), _universalPlayerId);
            SetMessage(Localize("CONTACT_UPDATE_MSG"), true);            
        }

        
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            SessionInfo _objSessionInfoPage = new SessionInfo();
            if (Session["UserSessionData"] != null)
            {
                _objSessionInfoPage = (SessionInfo)Session["UserSessionData"];
            }
            if (pnlPhysical.Visible && wdgPhysicalAddress.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgPhysicalAddress.Behaviors.Selection.SelectedRows[0];
                if (!IsValidContactInfoID(one, out var id))
                {
                    return;
                }

                EnrollmentDAL.DeleteAddress(new PlayerAddress
                {
                    ID = id,
                    Active = false,
                    sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null,
                    userId = _objSessionInfoPage.LoginName,
                    authorizerID = null
                });

                ContactInformationHelper.ValidateAndUpdatePreferredContactInfo(id, GlobalConstants.ADDRESS, (List<PlayerAddress>)Session[CIAddressList]);
                SetMessage(Localize("ADDRESS_DEL_MSG"), true);
            }
            else if (pnlEmailAddress.Visible && WdgEmailAddress.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = WdgEmailAddress.Behaviors.Selection.SelectedRows[0];
                if (!IsValidContactInfoID(one, out var id))
                {
                    return;
                }

                EnrollmentDAL.DeleteEmail(new PlayerEmail
                {
                    ID = id,
                    Active = false,
                    sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null,
                    userId = _objSessionInfoPage.LoginName,
                    authorizerID = null
                });

                ContactInformationHelper.ValidateAndUpdatePreferredContactInfo(id, GlobalConstants.EMAIL, (List<PlayerEmail>)Session["CIEmailList"]);
                Session[AppConstants.PANELTOSHOW] = AppConstants.Email;
                SetMessage(Localize("EMAIL_DEL_MSG"), true);
            }
            else if (pnlPhone.Visible && wdgPhone.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgPhone.Behaviors.Selection.SelectedRows[0];
                if (!IsValidContactInfoID(one, out var id))
                {
                    return;
                }

                EnrollmentDAL.DeletePhone(new PlayerPhone
                {
                    ID = id,
                    Active = false,
                    sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null,
                    userId = _objSessionInfoPage.LoginName,
                    authorizerID = null
                });

                ContactInformationHelper.ValidateAndUpdatePreferredContactInfo(id, GlobalConstants.PHONE, (List<PlayerPhone>)Session["CIPhoneList"]);
                Session[AppConstants.PANELTOSHOW] = AppConstants.Telephone;
                SetMessage(Localize("PHONE_DEL_MSG"), true);
            }
            else if (pnlSocial.Visible && wdgSocial.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgSocial.Behaviors.Selection.SelectedRows[0];
                if (!IsValidContactInfoID(one, out var id))
                {
                    return;
                }

                EnrollmentDAL.DeleteSocial(new ContactSocial
                {
                    PlayerSocialID = id,
                    Status = false
                });
                ContactInformationHelper.ValidateAndUpdatePreferredContactInfo(id, GlobalConstants.SOCIAL, (List<ContactSocial>)Session["CISocialList"]);
                Session[AppConstants.PANELTOSHOW] = AppConstants.Social;
                SetMessage(Localize("SOCIAL_DEL_MSG"), true);
            }
            else if (pnlSMS.Visible && wdgSMS.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgSMS.Behaviors.Selection.SelectedRows[0];
                if(!IsValidContactInfoID(one, out var id))
                {
                    return;
                }
                
                EnrollmentDAL.DeleteSms(new ContactSMS
                {
                    PlayerSMSID = id,
                    Status = false
                });

                ContactInformationHelper.ValidateAndUpdatePreferredContactInfo(id, GlobalConstants.SMS, (List<ContactSMS>)Session["CISmsList"]);
                Session[AppConstants.PANELTOSHOW] = AppConstants.SMS;
                SetMessage(Localize("SMS_DEL_MSG"), true);
            }
            SyncAndUpdateContactInfoAndPlayerDetails();
        }

        private bool IsValidContactInfoID(GridRecord one, out long id)
        {
            var onekey = one?.DataKey;
            id = 0;
            if (onekey == null)
            {
                return false;
            }
            id = Convert.ToInt64(onekey[0].ToString());
            if(id == 0)
            {
                return false;
            }
            return true;
        }

        private void SyncAndUpdateContactInfoAndPlayerDetails()
        {
            btnDelete.Visible = objGroupPermissionInfo.EDITCONTACTINFORMATION;
            btnDelete.Enabled = false;
            btnEdit.Visible = objGroupPermissionInfo.EDITCONTACTINFORMATION;
            btnEdit.Enabled = false;
            SyncPlayerAfterUpdate(Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString()), _universalPlayerId);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "RefreshPage", "RefreshPage();", true);
        }

        protected void wdgPhysicalAddress_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
            {
                ValidateCreditCrLimitedPermissions();
                return;
            }
            btnEdit.Enabled = objGroupPermissionInfo.EDITCONTACTINFORMATION;
        }

        protected void WdgEmailAddress_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
            {
               ValidateCreditCrLimitedPermissions();
                return;
            }
            btnEdit.Enabled = objGroupPermissionInfo.EDITCONTACTINFORMATION;
            btnDelete.Visible = objGroupPermissionInfo.EDITCONTACTINFORMATION;
            btnDelete.Enabled = objGroupPermissionInfo.EDITCONTACTINFORMATION;
            
        }

        protected void wdgPhone_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
            {
                ValidateCreditCrLimitedPermissions();
                return;
            }
            btnEdit.Enabled = objGroupPermissionInfo.EDITCONTACTINFORMATION;
            btnDelete.Visible = objGroupPermissionInfo.EDITCONTACTINFORMATION;
        }

        protected void wdgSocial_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
            {
                ValidateCreditCrLimitedPermissions();
                return;
            }
            btnEdit.Enabled = objGroupPermissionInfo.EDITCONTACTINFORMATION;
        }

        protected void wdgSMS_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            if (!objGroupPermissionInfo.EDITCREDITACCOUNT && Convert.ToBoolean(Session[CREDIT_LIMITED]))
            {
                ValidateCreditCrLimitedPermissions();
                return;
            }
            btnEdit.Enabled = objGroupPermissionInfo.EDITCONTACTINFORMATION;
        }

        private void ValidateAndUpdatePreferredContactInfo(long playerTypeID, string inputType)
        {
            var isPreferred = false;
            if (inputType.Equals(GlobalConstants.ADDRESS, StringComparison.InvariantCultureIgnoreCase))
            {
                List<PlayerAddress> lstPlayerAddressCI = (List<PlayerAddress>)Session[CIAddressList];
                isPreferred = lstPlayerAddressCI != null && lstPlayerAddressCI.Any(x => x.ID == playerTypeID && x.Active == true && x.Preferred == true);

                if (!isPreferred)
                {
                    return;
                }
                var newPreferredInfo = lstPlayerAddressCI.Where(x => x.ID != playerTypeID)?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                if (newPreferredInfo != null)
                {
                    newPreferredInfo.Preferred = true;
                    newPreferredInfo.UpdatedDate = DateTime.Now;
                    UpdateContactInformationDAL.UpdateContactInformationMailDefault(newPreferredInfo);
                }
            }
            else if (inputType.Equals(GlobalConstants.EMAIL, StringComparison.InvariantCultureIgnoreCase))
            {
                List<PlayerEmail> lstPlayerEmailCI = (List<PlayerEmail>)Session["CIEmailList"];
                isPreferred = lstPlayerEmailCI != null && lstPlayerEmailCI.Any(x => x.ID == playerTypeID && x.Active == true && x.Preferred == true);

                if (!isPreferred)
                {
                    return;
                }
                var newPreferredInfo = lstPlayerEmailCI.Where(x => x.ID != playerTypeID && !x.BadEmail && !x.ContactStatusTypeID.GetValueOrDefault(4).IsIn(4, 5))?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                if (newPreferredInfo != null)
                {
                    newPreferredInfo.Preferred = true;
                    newPreferredInfo.UpdatedDate = DateTime.Now;
                    UpdateContactInformationDAL.UpdateContactInformationEmail(newPreferredInfo);
                }
            }
            else if (inputType.Equals(PHONE, StringComparison.InvariantCultureIgnoreCase))
            {
                List<PlayerPhone> lstPlayerPhoneCI = (List<PlayerPhone>)Session["CIPhoneList"];
                isPreferred = lstPlayerPhoneCI != null && lstPlayerPhoneCI.Any(x => x.ID == playerTypeID && x.Active == true && x.Preferred == true);

                if (!isPreferred)
                {
                    return;
                }
                var newPreferredInfo = lstPlayerPhoneCI.Where(x => x.ID != playerTypeID && !x.BadPhone && !x.ContactStatusTypeID.GetValueOrDefault(4).IsIn(4, 5))?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                if (newPreferredInfo != null)
                {
                    newPreferredInfo.Preferred = true;
                    newPreferredInfo.UpdatedDate = DateTime.Now;
                    UpdateContactInformationDAL.UpdatePlayerPhone(newPreferredInfo);
                }
            }
            else if (inputType.Equals(SOCIAL, StringComparison.InvariantCultureIgnoreCase))
            {
                List<ContactSocial> lstPlayerSocialCI = (List<ContactSocial>)Session["CISocialList"];
                isPreferred = lstPlayerSocialCI != null && lstPlayerSocialCI.Any(x => x.PlayerSocialID == playerTypeID && x.Status == true && x.Preferred == true);

                if (!isPreferred)
                {
                    return;
                }
                var newPreferredInfo = lstPlayerSocialCI.Where(x => x.PlayerSocialID != playerTypeID && !x.BadSocial && !x.ContactStatusTypeID.GetValueOrDefault(4).IsIn(4, 5))?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                if (newPreferredInfo != null)
                {
                    newPreferredInfo.Preferred = true;
                    newPreferredInfo.UpdatedDate = DateTime.Now;
                    UpdateContactInformationDAL.UpdateContactInfoSocial(newPreferredInfo);
                }
            }
            else if (inputType.Equals(SMS, StringComparison.InvariantCultureIgnoreCase))
            {
                List<ContactSMS> lstPlayerSMSCI = (List<ContactSMS>)Session["CISmsList"];
                isPreferred = lstPlayerSMSCI != null && lstPlayerSMSCI.Any(x => x.PlayerSMSID == playerTypeID && x.Status == true && x.Preferred == true);

                if (!isPreferred)
                {
                    return;
                }
                var newPreferredInfo = lstPlayerSMSCI.Where(x => x.PlayerSMSID != playerTypeID && !x.BadSMS && !x.ContactStatusTypeID.GetValueOrDefault(4).IsIn(4, 5))?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                if (newPreferredInfo != null)
                {
                    newPreferredInfo.Preferred = true;
                    newPreferredInfo.UpdatedDate = DateTime.Now;
                    UpdateContactInformationDAL.UpdateContactInfoSMS(newPreferredInfo);
                }
            }
        }

        protected void Page_LoadComplete(object sender, EventArgs e)
        {
            if (!objGroupPermissionInfo.EDITCONTACTINFORMATION)
            {
                btnSave.Visible = optPhysicalAddress.Enabled = optEmailAddress.Enabled = optPhone.Enabled = optSocial.Enabled = optSMS.Enabled = false;
            }
        }

        /// <summary>
        /// Handles the Click event of the lnkEditEnroll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkEditEnroll_Click(object sender, EventArgs e)
        {
            try
            {
                if (Archived)
                {
                    Session[ARCHIVED] = Archived;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), ARCHIVEDALERT, "$(function(){showModelPopup('Alert', '', 'warn', '" + (string)GetGlobalResourceObject("Global", NotAllowedAccountStatus).ToString() + "');});", true);
                }
                else
                {
                    Response.Redirect("EnrollNewPlayer.aspx?Mode=Edit");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private bool Archived
        {
            get
            {
                if (Session["Archived"] != null)
                {
                    return (bool)Session["Archived"];
                }
                else
                {
                    playerID = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                    PlayerArchivalStatusDAL objPlayerArchivalStatus = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
                    DataTable dtPlayerArchivalStatus = null;
                    dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(playerID);
                    if ((dtPlayerArchivalStatus?.Rows?.Count ?? 0) > 0)
                    {
                        Archived = String.IsNullOrEmpty(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString()) ? false : Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString());
                    }
                    return Archived;
                }
            }
            set
            {
                Session["Archived"] = value;
            }
        }
        /// <summary>
        /// Update Alert on UI
        /// </summary>
        /// <param name="message"></param>
        /// <param name="success"></param>
        private void SetMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = success ? Color.Green : Color.Red;
        }
    }
}