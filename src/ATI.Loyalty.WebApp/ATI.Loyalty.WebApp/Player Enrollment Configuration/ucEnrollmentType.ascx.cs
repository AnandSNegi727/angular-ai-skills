using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Enums;
using HA.HALo.WebApp.UserControls;
using dBUtil = ATI.Loyalty.Common.Shared.Utilities.DBUtil;
using System.Text;

namespace HA.HALo.WebApp.Player_Enrollment_Configuration
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.UserControl" />
    public partial class ucEnrollmentType : BaseUserControl
    {

        #region Private constants
        /// <summary>
        /// The duplicate account type
        /// </summary>
        private const string DUPLICATE_ACCOUNT_TYPE = "Duplicate Enrollment Types cannot be saved.";
        /// <summary>
        /// The enrollment successful
        /// </summary>
        private const string ENROLLMENT_SUCCESSFUL = "Enrollment type successfully";
        /// <summary>
        /// The error in saving
        /// </summary>
        private const string ERROR_IN_SAVING = "An error has occurred and the changes could not be saved.";
        /// <summary>
        /// The saved
        /// </summary>
        private const string SAVED = "saved.";
        /// <summary>
        /// The updated
        /// </summary>
        private const string UPDATED = "updated.";
        /// <summary>
        /// Popup Confimation Message
        /// </summary>
        private const string CONFIRMATION_POPUP_MESSAGE = "Saving settings will overwrite enable default of Enrollment Type <b>{0}</b> of Property <b>{1}</b>. Are you sure you wanted to continue? ";
        /// <summary>
        /// Custom Text String
        /// </summary>
        private const string CUSTOM_TEXT = "CustomText";
        /// <summary>
        /// Account Type String
        /// </summary>
        private const string ACCOUNT_TYPE = "AccountType";
        /// <summary>
        /// Account Type Master String
        /// </summary>
        private const string ACCOUNT_TYPE_MASTER = "AccountTypeMaster";
        /// <summary>
        /// Menu Id
        /// </summary>
        private const string MenuName = "PlayerEnrollmentConfiguration";        
        #endregion
        #region Variables, Properties & Objects

        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo _objGroupPermission;
        /// <summary>
        /// The object enrollment conf manager
        /// </summary>
        EnrollmentConfigurationManager objEnrollmentConfManager = new EnrollmentConfigurationManager();
        /// <summary>
        /// 
        /// </summary>
        enum ActiveFilter { Active, Inactive, All }

        long MenuID;

        #endregion Variables, Properties & Objects

        #region Page Load

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (!IsPostBack)
            {
                List<MenuDetailsInfo> menuList = MenuDAL.getAccessMenu(Session["ADGroupList"] as string, false);
                MenuID = Convert.ToInt64(menuList?.Find(x => x.MenuName.ToUpper() == MenuName)?.AccessMenuId.ToString());

                lblErrorMsg.Text = "";
                ResetEnrollementType();
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
                BindActiveProperties();
                BindAccountTypeMaster();
                BindEnrollmentType();
                BindEnrollmentTypeField();

            }
        }

        #endregion Page Load

        #region Get / Display        

        /// <summary>
        /// Binds the active properties.
        /// </summary>
        private void BindActiveProperties()
        {
            try
            {
                //BindProperty
                PropertyManager propertyManager = new PropertyManager();
                var lstPropertyCollection = propertyManager.GetAllProperties(true);
                if (lstPropertyCollection != null)
                {
                    lstPropertyCollection.OrderBy(x => x.PropertyName).ToList();
                    lstProperty.DataSource = lstPropertyCollection;
                    lstProperty.DataTextField = GlobalConstants.PROPERTY_NAME;
                    lstProperty.DataValueField = GlobalConstants.PROPERTY_ID;
                    lstProperty.DataBind();
                }
            }
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex);
            }                   
        }

        /// <summary>
        /// Binds the account type master.
        /// </summary>
        private void BindAccountTypeMaster()
        {
            DataSet dsAccountTypeMaster = objEnrollmentConfManager.GetAccountTypeMaster(null);
            if (dsAccountTypeMaster.HasData())
            {
                ViewState[ACCOUNT_TYPE_MASTER] = dsAccountTypeMaster;

                var Rows = (from row in dsAccountTypeMaster.Tables[0].AsEnumerable()
                            orderby row["Name"] ascending
                            select row);
                DataTable dataTable = Rows.AsDataView().ToTable();

                UIUtility.BindDropDown(ddlAccountType, dataTable, GlobalConstants.NAME, GlobalConstants.ID, GlobalConstants.SELECT_ONE);
            }
        }

        /// <summary>
        /// Binds the enrollment type field.
        /// </summary>
        private void BindEnrollmentTypeField()
        {
            List<EnrollmentTypeField> lstTypeField = new List<EnrollmentTypeField>();
            lstTypeField = objEnrollmentConfManager.GetEnrollmentTypeField(null);
            if (lstTypeField != null && lstTypeField.Count > 0)
            {
                string[] Identity1 = lstTypeField[0].Name.Split('(');
                lblPlayerIdentity1.Text = Identity1[0];
                lblPlayerSubIdentity1.Text = "(" + Identity1[1];
                hdnPlayerIdentity1.Value = Convert.ToString(lstTypeField[0].EnrollmentTypeFieldID);

                string[] Identity2 = lstTypeField[1].Name.Split('(');
                lblPlayerIdentity2.Text = Identity2[0];
                lblPlayerSubIdentity2.Text = "(" + Identity2[1];
                hdnPlayerIdentity2.Value = Convert.ToString(lstTypeField[1].EnrollmentTypeFieldID);

                lblGender.Text = lstTypeField[2].Name;
                hdnGender.Value = Convert.ToString(lstTypeField[2].EnrollmentTypeFieldID);

                lblIdentification.Text = lstTypeField[3].Name;
                hdnIdentification.Value = Convert.ToString(lstTypeField[3].EnrollmentTypeFieldID);

                string[] Address = lstTypeField[4].Name.Split('(');
                lblAddress.Text = Address[0];
                lblSubAddress.Text = "(" + Address[1];
                hdnAddress.Value = Convert.ToString(lstTypeField[4].EnrollmentTypeFieldID);

                lblTelephone.Text = lstTypeField[5].Name;
                hdnTelephone.Value = Convert.ToString(lstTypeField[5].EnrollmentTypeFieldID);

                lblEmail.Text = lstTypeField[6].Name;
                hdnEmail.Value = Convert.ToString(lstTypeField[6].EnrollmentTypeFieldID);

                lblSocial.Text = lstTypeField[7].Name;
                hdnSocial.Value = Convert.ToString(lstTypeField[7].EnrollmentTypeFieldID);

                lblSMS.Text = lstTypeField[8].Name;
                hdnSMS.Value = Convert.ToString(lstTypeField[8].EnrollmentTypeFieldID);

                lblPin.Text = lstTypeField[9].Name;
                hdnPin.Value = Convert.ToString(lstTypeField[9].EnrollmentTypeFieldID);

                lblSSN.Text = lstTypeField[10].Name;
                hdnSSN.Value = Convert.ToString(lstTypeField[10].EnrollmentTypeFieldID);

                lblOccupation.Text = lstTypeField[11].Name;
                hdnOccupation.Value = Convert.ToString(lstTypeField[11].EnrollmentTypeFieldID);

                lblEnrollProp.Text = lstTypeField[12].Name;
                HdnFieldEnrollProp.Value = Convert.ToString(lstTypeField[12].EnrollmentTypeFieldID);
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindEnrollmentType();
        }

        /// <summary>
        /// Binds the type of the enrollment.
        /// </summary>
        private void BindEnrollmentType()
        {
            try
            {
                ResetEnrollementType();
                bool? pageFilterVar = null;
                var filter = (ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text);
                switch (filter)
                {
                    case ActiveFilter.Active:
                        pageFilterVar = true;
                        break;
                    case ActiveFilter.Inactive:
                        pageFilterVar = false;
                        break;
                    case ActiveFilter.All:
                        break;
                }

                DataSet dsEnrollmentType;
                using (dsEnrollmentType = new DataSet())
                {
                    dsEnrollmentType = objEnrollmentConfManager.GetEnrollmentType(null, txtFilter.Text != "" ? txtFilter.Text.ToLower() : null, pageFilterVar, null);

                    if (dsEnrollmentType.HasData())
                    {
                        dsEnrollmentType = RemoveDuplicateEnrollmentNames(dsEnrollmentType);
                        dsEnrollmentType = AddCustomTextDisplayOnAccountTypeListBox(dsEnrollmentType);
                        lstAccountType.DataSource = dsEnrollmentType;
                        lstAccountType.DataTextField = CUSTOM_TEXT;
                        lstAccountType.DataValueField = GlobalConstants.ID;
                        lstAccountType.DataBind();
                        ViewState[ACCOUNT_TYPE] = dsEnrollmentType;
                        SetColorInListBox();
                    }
                    else
                    {
                        lblErrorMsg.Text = "No Enrollment Type found.";
                        lstAccountType.Items.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }

            btnSave.Visible = false;
        }

        /// <summary>
        /// Displays the enrollment type criteria.
        /// </summary>
        /// <param name="AccountTypeID">The account type identifier.</param>
        private void DisplayEnrollmentTypeCriteria(long AccountTypeID)
        {
            ResetEnrollementType(true);
            EnrollmentTypeCriteria EnrollmentTypeCriteria = objEnrollmentConfManager.GetEnrollmentTypeCriteria(AccountTypeID);

            if (EnrollmentTypeCriteria.AccountTypeData != null)
            {
                var accountType = EnrollmentTypeCriteria.AccountTypeData.Where(p => p.ID == AccountTypeID).FirstOrDefault();
                if (accountType != null)
                {
                    txtEnrollmentName.Text = accountType.Name;
                    foreach (ListItem propItem in lstProperty.Items)
                    {
                        long propertyid = Convert.ToInt64(propItem.Value);
                        var exist = EnrollmentTypeCriteria.AccountTypeData.Any(p => p.PropertyID == propertyid);
                        if (exist)
                        {
                            propItem.Selected = true;
                        }
                    }
                    ddlAccountType.SelectedValue = Convert.ToString(accountType.AccountTypeMasterData.ID);
                    chkDefault.Checked = Convert.ToBoolean(accountType.IsEnrollmentDefault);
                    SetColorInListBox();
                    DisplayEnrollemtTypeField(EnrollmentTypeCriteria.EnrollmentTypeFieldList);
                }
            }
        }

        /// <summary>
        /// Displays the enrollemt type field.
        /// </summary>
        /// <param name="lstAccountTypeField">The LST account type field.</param>
        private void DisplayEnrollemtTypeField(List<EnrollmentTypeField> lstAccountTypeField)
        {
            if (lstAccountTypeField != null && lstAccountTypeField.Count > 0)
            {
                var objIdentity1 = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.PLAYER_IDENTITY_ONE).FirstOrDefault();
                if(objIdentity1 != null)
                {
                    string[] Identity1 = objIdentity1.Name.Split('(');
                    lblPlayerIdentity1.Text = Identity1[0];
                    lblPlayerSubIdentity1.Text = "(" + Identity1[1];
                    hdnPlayerIdentity1.Value = Convert.ToString(objIdentity1.EnrollmentTypeFieldID);
                    hdnPlayerIdentityCriteria1.Value = Convert.ToString(objIdentity1.EnrollmentTypeCriteriaID);
                    rdoRequirePlayerIdentity1.Checked = objIdentity1.IsRequired;
                    rdoOptionalPlayerIdentity1.Checked = objIdentity1.IsOptional;
                    rdoVisiblePlayerIdentity1.Checked = objIdentity1.IsNotVisible;
                }

                var objIdentity2 = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.PLAYER_IDENTITY_SECOND).FirstOrDefault();                
                if(objIdentity2 != null)
                {
                    string[] Identity2 = objIdentity2.Name.Split('(');
                    lblPlayerIdentity2.Text = Identity2[0];
                    lblPlayerSubIdentity2.Text = "(" + Identity2[1];
                    hdnPlayerIdentity2.Value = Convert.ToString(objIdentity2.EnrollmentTypeFieldID);
                    hdnPlayerIdentityCriteria2.Value = Convert.ToString(objIdentity2.EnrollmentTypeCriteriaID);
                    rdoRequirePlayerIdentity2.Checked = objIdentity2.IsRequired;
                    rdoOptionalPlayerIdentity2.Checked = objIdentity2.IsOptional;
                    rdoVisiblePlayerIdentity2.Checked = objIdentity2.IsNotVisible;
                }                

                var objGender = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.GENDER).FirstOrDefault();
                if(objGender != null)
                {
                    lblGender.Text = objGender.Name;
                    hdnGender.Value = Convert.ToString(objGender.EnrollmentTypeFieldID);
                    hdnGenderCriteria.Value = Convert.ToString(objGender.EnrollmentTypeCriteriaID);
                    rdoRequireGender.Checked = objGender.IsRequired;
                    rdoOptionalGender.Checked = objGender.IsOptional;
                    rdoVisibleGender.Checked = objGender.IsNotVisible;
                }                

                var objIdentification = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.IDENTIFICATION).FirstOrDefault();
                if(objIdentification != null)
                {
                    lblIdentification.Text = objIdentification.Name;
                    hdnIdentification.Value = Convert.ToString(objIdentification.EnrollmentTypeFieldID);
                    hdnIdentificationCriteria.Value = Convert.ToString(objIdentification.EnrollmentTypeCriteriaID);
                    rdoRequireIdentification.Checked = objIdentification.IsRequired;
                    rdoOptionalIdentification.Checked = objIdentification.IsOptional;
                    rdoVisibleIdentification.Checked = objIdentification.IsNotVisible;
                }                

                var objAddress = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.ADDRESS).FirstOrDefault();
                if(objAddress != null)
                {
                    string[] Address = objAddress.Name.Split('(');
                    lblAddress.Text = Address[0];
                    lblSubAddress.Text = "(" + Address[1];
                    hdnAddress.Value = Convert.ToString(objAddress.EnrollmentTypeFieldID);
                    rdoRequireAddress.Checked = objAddress.IsRequired;
                    hdnAddressCriteria.Value = Convert.ToString(objAddress.EnrollmentTypeCriteriaID);
                    rdoOptionalAddress.Checked = objAddress.IsOptional;
                    rdoVisibleAddress.Checked = objAddress.IsNotVisible;
                }                

                var objTelephone = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.TELEPHONE).FirstOrDefault();
                if(objTelephone != null)
                {
                    lblTelephone.Text = objTelephone.Name;
                    hdnTelephone.Value = Convert.ToString(objTelephone.EnrollmentTypeFieldID);
                    hdnTelephoneCriteria.Value = Convert.ToString(objTelephone.EnrollmentTypeCriteriaID);
                    rdoRequireTelephone.Checked = objTelephone.IsRequired;
                    rdoOptionalTelephone.Checked = objTelephone.IsOptional;
                    rdoVisibleTelephone.Checked = objTelephone.IsNotVisible;
                }                

                var objEmail = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.EMAIL_ADDRESS).FirstOrDefault();
                if(objEmail != null)
                {
                    lblEmail.Text = objEmail.Name;
                    hdnEmail.Value = Convert.ToString(objEmail.EnrollmentTypeFieldID);
                    hdnEmailCriteria.Value = Convert.ToString(objEmail.EnrollmentTypeCriteriaID);
                    rdoRequireEmail.Checked = objEmail.IsRequired;
                    rdoOptionalEmail.Checked = objEmail.IsOptional;
                    rdoVisibleEmail.Checked = objEmail.IsNotVisible;
                }                

                var objSocial = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.SOCIAL_WHITESPACE_NETWORK).FirstOrDefault();
                if(objSocial != null)
                {
                    lblSocial.Text = objSocial.Name;
                    hdnSocial.Value = Convert.ToString(objSocial.EnrollmentTypeFieldID);
                    hdnSocialCriteria.Value = Convert.ToString(objSocial.EnrollmentTypeCriteriaID);
                    rdoRequireSocial.Checked = objSocial.IsRequired;
                    rdoOptionalSocial.Checked = objSocial.IsOptional;
                    rdoVisibleSocial.Checked = objSocial.IsNotVisible;
                }                

                var objSMS = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.SMS).FirstOrDefault();
                if(objSMS != null)
                {
                    lblSMS.Text = objSMS.Name;
                    hdnSMS.Value = Convert.ToString(objSMS.EnrollmentTypeFieldID);
                    hdnSMSCriteria.Value = Convert.ToString(objSMS.EnrollmentTypeCriteriaID);
                    rdoRequireSMS.Checked = objSMS.IsRequired;
                    rdoOptionalSMS.Checked = objSMS.IsOptional;
                    rdoVisibleSMS.Checked = objSMS.IsNotVisible;
                }                

                var objPin = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.PIN).FirstOrDefault();
                if(objPin != null)
                {
                    lblPin.Text = objPin.Name;
                    hdnPin.Value = Convert.ToString(objPin.EnrollmentTypeFieldID);
                    hdnPinCriteria.Value = Convert.ToString(objPin.EnrollmentTypeCriteriaID);
                    rdoRequirePIN.Checked = objPin.IsRequired;
                    rdoOptionalPIN.Checked = objPin.IsOptional;
                    rdoVisiblePIN.Checked = objPin.IsNotVisible;
                }                

                var objSSN = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.SSN).FirstOrDefault();
                if(objSSN != null)
                {
                    lblSSN.Text = objSSN.Name;
                    hdnSSN.Value = Convert.ToString(objSSN.EnrollmentTypeFieldID);
                    hdnSSNCriteria.Value = Convert.ToString(objSSN.EnrollmentTypeCriteriaID);
                    rdoRequireSSN.Checked = objSSN.IsRequired;
                    rdoOptionalSSN.Checked = objSSN.IsOptional;
                    rdoVisibleSSN.Checked = objSSN.IsNotVisible;
                }                

                var objOccupation = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.OCCUPATION).FirstOrDefault();
                if(objOccupation != null)
                {
                    lblOccupation.Text = objOccupation.Name;
                    hdnOccupation.Value = Convert.ToString(objOccupation.EnrollmentTypeFieldID);
                    hdnOccupationCriteria.Value = Convert.ToString(objOccupation.EnrollmentTypeCriteriaID);
                    rdoRequireOccupation.Checked = objOccupation.IsRequired;
                    rdoOptionalOccupation.Checked = objOccupation.IsOptional;
                    rdoVisibleOccupation.Checked = objOccupation.IsNotVisible;
                }                
               
                var objEnrollProp = lstAccountTypeField.Where(x => x.FieldName == GlobalConstants.ENROLLMENT_PROPERTY).FirstOrDefault();
                if(objEnrollProp != null)
                {
                    lblEnrollProp.Text = objEnrollProp.Name;
                    HdnFieldEnrollProp.Value = Convert.ToString(objEnrollProp.EnrollmentTypeFieldID);
                    HdnFieldEnrollPropCriteria.Value = Convert.ToString(objEnrollProp.EnrollmentTypeCriteriaID);
                    rdoRequireEnrollProp.Checked = objEnrollProp.IsRequired;
                    rdoOptionalEnrollProp.Checked = objEnrollProp.IsOptional;
                    rdoVisibleEnrollProp.Checked = objEnrollProp.IsNotVisible;
                }                
            }
            else
            {
                hdnPlayerIdentityCriteria1.Value = "0";
                hdnPlayerIdentityCriteria2.Value = "0";
                hdnGenderCriteria.Value = "0";
                hdnIdentificationCriteria.Value = "0";
                hdnAddressCriteria.Value = "0";
                hdnTelephoneCriteria.Value = "0";
                hdnEmailCriteria.Value = "0";
                hdnSocialCriteria.Value = "0";
                hdnSMSCriteria.Value = "0";
                hdnPinCriteria.Value = "0";
                hdnSSNCriteria.Value = "0";
                hdnOccupationCriteria.Value = "0";
                HdnFieldEnrollPropCriteria.Value = "0";
            }
        }

        #endregion Get / Display

        #region Events

        /// <summary>
        /// Handles the Click event of the btnAddEnrollmentType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnAddEnrollmentType_Click(object sender, EventArgs e)
        {
            lblErrorMsg.Text = "";
            lstAccountType.SelectedIndex = -1;
            ResetEnrollementType(true);
            SetColorInListBox();
            btnSave.Visible = _objGroupPermission.EDITENROLLMENTTYPETAB;

        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstAccountType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstAccountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblErrorMsg.Text = "";
            DisplayEnrollmentTypeCriteria(Convert.ToInt64(lstAccountType.SelectedValue));
            btnSave.Visible = _objGroupPermission.EDITENROLLMENTTYPETAB;
        }

        #endregion Events

        #region Save / Updated

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsValidate())
                {
                    string MessageToDisplay = string.Empty;
                    if (chkDefault.Checked && checkPopupOpenRequired(out MessageToDisplay))
                    {
                        this.InvokeMessagePopup(ucMessage, true, true, Globalize(GlobalResourceKeys.NO_KEY), Globalize(GlobalResourceKeys.YES_KEY),
                            MessageToDisplay, Globalize(GlobalResourceKeys.CONFIRM_POPUP_HEADER_KEY), ModalType.Warning, isOnMasterPage: false);
                    }
                    else
                    {
                        Save();
                    }
                }
                else
                {
                    SetColorInListBox();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void Save()
        {
            try
            {
                lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                string msg = String.Empty;
                long ID = 0;
                SessionInfo objgetSessionInfo = null;
                objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
                AccountType accountType = new AccountType();
                accountType.Name = txtEnrollmentName.Text.Trim();
                List<long> SelectedPropertyIds = new List<long>();
                foreach (ListItem propItem in lstProperty.Items)
                {
                    if (propItem.Selected == true)
                        SelectedPropertyIds.Add(Convert.ToInt64(propItem.Value));
                }
                accountType.AccountTypeMasterData = new AccountTypeMaster();
                accountType.AccountTypeMasterData.ID = Convert.ToInt64(ddlAccountType.SelectedValue);
                accountType.Active = true;
                accountType.IsEnrollmentDefault = chkDefault.Checked;
                accountType.CreatedBy = objgetSessionInfo != null ? objgetSessionInfo.LoginName : string.Empty;
                accountType.UpdatedBy = objgetSessionInfo != null ? objgetSessionInfo.LoginName : string.Empty;
                if (lstAccountType.SelectedIndex == -1)
                {
                    ID = objEnrollmentConfManager.InsertAccountType(accountType, SelectedPropertyIds, MenuID);
                    if (ID > 0)
                    {
                        SaveUpdateEnrollmentCriteria(ID);
                        msg = SAVED;
                    }
                }
                else
                {
                    accountType.ID = Convert.ToInt64(lstAccountType.SelectedValue);
                    ID = objEnrollmentConfManager.UpdateAccountType(accountType, SelectedPropertyIds, MenuID);
                    if (ID > 0)
                    {
                        SaveUpdateEnrollmentCriteria(ID);
                        msg = UPDATED;
                    }
                }

                if (ID > 0)
                {
                    lblErrorMsg.Text = ENROLLMENT_SUCCESSFUL + " " + msg;
                    lblErrorMsg.ForeColor = System.Drawing.Color.Green;
                }
                else if (ID == 0)
                    lblErrorMsg.Text = DUPLICATE_ACCOUNT_TYPE;
                else
                    lblErrorMsg.Text = ERROR_IN_SAVING;

                BindEnrollmentType();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        /// <summary>
        /// Saves the update enrollment criteria.
        /// </summary>
        /// <param name="AccountTypeID">The account type identifier.</param>
        /// <returns></returns>
        private bool SaveUpdateEnrollmentCriteria(long AccountTypeID)
        {
            bool result = false;
            EnrollmentTypeCriteria enrollTypeCriteria = new EnrollmentTypeCriteria();
            AccountType accountType = new AccountType();
            accountType.ID = AccountTypeID;
            enrollTypeCriteria.AccountTypeData.Add(accountType);
            enrollTypeCriteria.EnrollmentTypeFieldList = new List<EnrollmentTypeField>()
                        {
                            new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(hdnPlayerIdentity1.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(hdnPlayerIdentityCriteria1.Value == ""? "0" :hdnPlayerIdentityCriteria1.Value),
                                Name = lblPlayerIdentity1.Text,
                                IsRequired = rdoRequirePlayerIdentity1.Checked,
                                IsOptional = rdoOptionalPlayerIdentity1.Checked,
                                IsNotVisible = rdoVisiblePlayerIdentity1.Checked
                            },
                            new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(hdnPlayerIdentity2.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(hdnPlayerIdentityCriteria2.Value == ""? "0" :hdnPlayerIdentityCriteria2.Value),
                                Name = lblPlayerIdentity2.Text,
                                IsRequired = rdoRequirePlayerIdentity2.Checked,
                                IsOptional = rdoOptionalPlayerIdentity2.Checked,
                                IsNotVisible = rdoVisiblePlayerIdentity2.Checked
                            },
                             new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(hdnGender.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(hdnGenderCriteria.Value == ""? "0" :hdnGenderCriteria.Value),
                                Name = lblGender.Text,
                                IsRequired = rdoRequireGender.Checked,
                                IsOptional = rdoOptionalGender.Checked,
                                IsNotVisible = rdoVisibleGender.Checked
                            },
                             new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(hdnIdentification.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(hdnIdentificationCriteria.Value == ""? "0" :hdnIdentificationCriteria.Value),
                                Name = lblIdentification.Text,
                                IsRequired = rdoRequireIdentification.Checked,
                                IsOptional = rdoOptionalIdentification.Checked,
                                IsNotVisible = rdoVisibleIdentification.Checked
                            },
                             new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(hdnAddress.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(hdnAddressCriteria.Value == ""? "0" :hdnAddressCriteria.Value),
                                Name = lblAddress.Text,
                                IsRequired = rdoRequireAddress.Checked,
                                IsOptional = rdoOptionalAddress.Checked,
                                IsNotVisible = rdoVisibleAddress.Checked
                            },
                             new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(hdnTelephone.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(hdnTelephoneCriteria.Value == ""? "0" :hdnTelephoneCriteria.Value),
                                Name = lblTelephone.Text,
                                IsRequired = rdoRequireTelephone.Checked,
                                IsOptional = rdoOptionalTelephone.Checked,
                                IsNotVisible = rdoVisibleTelephone.Checked
                            },
                            new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(hdnEmail.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(hdnEmailCriteria.Value == ""? "0" :hdnEmailCriteria.Value),
                                Name = lblEmail.Text,
                                IsRequired = rdoRequireEmail.Checked,
                                IsOptional = rdoOptionalEmail.Checked,
                                IsNotVisible = rdoVisibleEmail.Checked
                            },
                             new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(hdnSocial.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(hdnSocialCriteria.Value == ""? "0" :hdnSocialCriteria.Value),
                                Name = lblSocial.Text,
                                IsRequired = rdoRequireSocial.Checked,
                                IsOptional = rdoOptionalSocial.Checked,
                                IsNotVisible = rdoVisibleSocial.Checked
                            },
                             new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(hdnSMS.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(hdnSMSCriteria.Value == ""? "0" :hdnSMSCriteria.Value),
                                Name = lblSMS.Text,
                                IsRequired = rdoRequireSMS.Checked,
                                IsOptional = rdoOptionalSMS.Checked,
                                IsNotVisible = rdoVisibleSMS.Checked
                            },
                             new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(hdnPin.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(hdnPinCriteria.Value == ""? "0" :hdnPinCriteria.Value),
                                Name = lblPin.Text,
                                IsRequired = rdoRequirePIN.Checked,
                                IsOptional = rdoOptionalPIN.Checked,
                                IsNotVisible = rdoVisiblePIN.Checked
                            },
                             new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(hdnSSN.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(hdnSSNCriteria.Value == ""? "0" :hdnSSNCriteria.Value),
                                Name = lblSSN.Text,
                                IsRequired = rdoRequireSSN.Checked,
                                IsOptional = rdoOptionalSSN.Checked,
                                IsNotVisible = rdoVisibleSSN.Checked
                            },
                              new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(hdnOccupation.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(hdnOccupationCriteria.Value == ""? "0" :hdnOccupationCriteria.Value),
                                Name = lblOccupation.Text,
                                IsRequired = rdoRequireOccupation.Checked,
                                IsOptional = rdoOptionalOccupation.Checked,
                                IsNotVisible = rdoVisibleOccupation.Checked
                            },
                              new EnrollmentTypeField()
                            {
                                EnrollmentTypeFieldID = Convert.ToInt64(HdnFieldEnrollProp.Value),
                                EnrollmentTypeCriteriaID = Convert.ToInt64(HdnFieldEnrollPropCriteria.Value == ""? "0" :HdnFieldEnrollPropCriteria.Value),
                                Name = lblEnrollProp.Text,
                                IsRequired = rdoRequireEnrollProp.Checked,
                                IsOptional = rdoOptionalEnrollProp.Checked,
                                IsNotVisible = rdoVisibleEnrollProp.Checked
                            }
                        };

            SessionInfo objSessionInfo = new SessionInfo();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            enrollTypeCriteria.User = objSessionInfo.LoginName;

            if (lstAccountType.SelectedIndex == -1)
            {
                result = objEnrollmentConfManager.InsertEnrollmentTypeCriteria(enrollTypeCriteria);
            }
            else
            {
                result = objEnrollmentConfManager.UpdateEnrollmentTypeCriteria(enrollTypeCriteria);
            }
            return result;
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstAccountType.SelectedIndex = -1;
            ResetEnrollementType(false);
        }

        #endregion Save / Update

        #region Filter Criteria

        /// <summary>
        /// Handles the Click event of the btnActive control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            ApplyListBoxFilter();
        }

        /// <summary>
        /// Handles the Click event of the btnInactive control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            ApplyListBoxFilter();
        }

        /// <summary>
        /// Handles the Click event of the btnAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAll_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            ApplyListBoxFilter();
        }

        /// <summary>
        /// Handles the Click event of the btnApplyFilter control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        /// <summary>
        /// Applies the ListBox filter.
        /// </summary>
        private void ApplyListBoxFilter()
        {
            lblErrorMsg.Text = "";
            BindEnrollmentType();
        }

        #endregion Filter Criteria

        #region Validations

        public bool CheckDuplicateEnrollmentTypeNames()
        {
            bool returnValue = false;
            try
            {
                DataSet dsEnrollmentType = objEnrollmentConfManager.GetEnrollmentType(null, null, null, null);
                if (dsEnrollmentType.HasData())
                {
                    dsEnrollmentType = RemoveDuplicateEnrollmentNames(dsEnrollmentType);
                    if (dsEnrollmentType != null)
                    {
                        var rowCol = dsEnrollmentType.Tables[0].AsEnumerable();
                        var SelectedValue = (from r in rowCol
                                             where r.Field<System.String>(GlobalConstants.NAME) == txtEnrollmentName.Text.Trim()
                                             select r).FirstOrDefault();
                        if (SelectedValue != null)
                        {
                            if (lstAccountType.SelectedIndex == -1)
                            {
                                returnValue = true;
                            }
                            else
                            {
                                var AccountTypeID = Convert.ToInt64(SelectedValue[GlobalConstants.ID]);
                                if (Convert.ToInt64(lstAccountType.SelectedValue) != AccountTypeID)
                                {
                                    returnValue = true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            return returnValue;
        }

        /// <summary>
        /// Determines whether this instance is validate.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if this instance is validate; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidate()
        {
            lblErrorMsg.ForeColor = System.Drawing.Color.Red;
            if (IsRequired(txtEnrollmentName, "Enrollment Name")) return false;
            if (ddlAccountType.SelectedValue == "0")
            {
                lblErrorMsg.Text = "Account Type is required";
                return false;
            }
            if (string.IsNullOrEmpty(lstProperty.SelectedValue))
            {
                lblErrorMsg.Text = "Property is required";
                return false;
            }
            if (!(rdoRequirePlayerIdentity1.Checked || rdoOptionalPlayerIdentity1.Checked || rdoVisiblePlayerIdentity1.Checked))
            {
                lblErrorMsg.Text = "Please select an option for player identity 1";
                return false;
            }
            if (!(rdoRequirePlayerIdentity2.Checked || rdoOptionalPlayerIdentity2.Checked || rdoVisiblePlayerIdentity2.Checked))
            {
                lblErrorMsg.Text = "Please select an option for player identity 2";
                return false;
            }
            if (!(rdoRequireGender.Checked || rdoOptionalGender.Checked || rdoVisibleGender.Checked))
            {
                lblErrorMsg.Text = "Please select an option for gender";
                return false;
            }
            if (!(rdoRequireIdentification.Checked || rdoOptionalIdentification.Checked || rdoVisibleIdentification.Checked))
            {
                lblErrorMsg.Text = "Please select an option for identification";
                return false;
            }
            if (!(rdoRequireAddress.Checked || rdoOptionalAddress.Checked || rdoVisibleAddress.Checked))
            {
                lblErrorMsg.Text = "Please select an option for address";
                return false;
            }
            if (!(rdoRequireTelephone.Checked || rdoOptionalTelephone.Checked || rdoVisibleTelephone.Checked))
            {
                lblErrorMsg.Text = "Please select an option for telephone";
                return false;
            }
            if (!(rdoRequireEmail.Checked || rdoOptionalEmail.Checked || rdoVisibleEmail.Checked))
            {
                lblErrorMsg.Text = "Please select an option for email address";
                return false;
            }
            if (!(rdoRequireSocial.Checked || rdoOptionalSocial.Checked || rdoVisibleSocial.Checked))
            {
                lblErrorMsg.Text = "Please select an option for social network";
                return false;
            }
            if (!(rdoRequireSMS.Checked || rdoOptionalSMS.Checked || rdoVisibleSMS.Checked))
            {
                lblErrorMsg.Text = "Please select an option for sms";
                return false;
            }
            if (!(rdoRequirePIN.Checked || rdoOptionalPIN.Checked || rdoVisiblePIN.Checked))
            {
                lblErrorMsg.Text = "Please select an option for pin";
                return false;
            }
            if (!(rdoRequireSSN.Checked || rdoOptionalSSN.Checked || rdoVisibleSSN.Checked))
            {
                lblErrorMsg.Text = "Please select an option for SSN";

                return false;
            }
            if (!(rdoRequireOccupation.Checked || rdoOptionalOccupation.Checked || rdoVisibleOccupation.Checked))
            {
                lblErrorMsg.Text = "Please select an option for Occupation";
                return false;
            }
            if (!(rdoRequireEnrollProp.Checked || rdoOptionalEnrollProp.Checked || rdoVisibleEnrollProp.Checked))
            {
                lblErrorMsg.Text = "Please select an option for Enrollment Property";
                return false;
            }
            if (!(rdoRequireOccupation.Checked || rdoOptionalOccupation.Checked || rdoVisibleOccupation.Checked))
            {
                lblErrorMsg.Text = "Please select an option for Occupation";
                return false;
            }
            if (CheckDuplicateEnrollmentTypeNames())
            {
                lblErrorMsg.Text = "Enrollment type name already exist.";
                return false;
            }
            return true;
        }

        /// <summary>
        /// Determines whether the specified one is required.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <param name="Msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if the specified one is required; otherwise, <c>false</c>.
        /// </returns>
        private bool IsRequired(TextBox one, string Msg)
        {
            if (one.Text.Trim() == "")
            {
                var msg = Msg + " is required";
                lblErrorMsg.Text = msg;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Resets the type of the enrollement.
        /// </summary>
        /// <param name="flag">if set to <c>true</c> [flag].</param>
        public void ResetEnrollementType(bool flag = false)
        {
            txtEnrollmentName.Text = "";
            btnSave.Visible = flag;
            ddlAccountType.SelectedIndex = 0;
            foreach (ListItem property in lstProperty.Items)
            {
                property.Selected = false;
            }
            chkDefault.Checked = false;

            rdoRequirePlayerIdentity1.Checked = false;
            rdoOptionalPlayerIdentity1.Checked = false;
            rdoVisiblePlayerIdentity1.Checked = false;

            rdoRequirePlayerIdentity2.Checked = false;
            rdoOptionalPlayerIdentity2.Checked = false;
            rdoVisiblePlayerIdentity2.Checked = false;

            rdoRequireOccupation.Checked = false;
            rdoOptionalOccupation.Checked = false;
            rdoVisibleOccupation.Checked = false;

            rdoRequireGender.Checked = false;
            rdoOptionalGender.Checked = false;
            rdoVisibleGender.Checked = false;

            rdoRequireIdentification.Checked = false;
            rdoOptionalIdentification.Checked = false;
            rdoVisibleIdentification.Checked = false;

            rdoRequireAddress.Checked = false;
            rdoOptionalAddress.Checked = false;
            rdoVisibleAddress.Checked = false;

            rdoRequireTelephone.Checked = false;
            rdoOptionalTelephone.Checked = false;
            rdoVisibleTelephone.Checked = false;

            rdoRequireEmail.Checked = false;
            rdoOptionalEmail.Checked = false;
            rdoVisibleEmail.Checked = false;

            rdoRequireSocial.Checked = false;
            rdoOptionalSocial.Checked = false;
            rdoVisibleSocial.Checked = false;

            rdoRequireSMS.Checked = false;
            rdoOptionalSMS.Checked = false;
            rdoVisibleSMS.Checked = false;

            rdoRequirePIN.Checked = false;
            rdoOptionalPIN.Checked = false;
            rdoVisiblePIN.Checked = false;

            rdoRequireSSN.Checked = false;
            rdoOptionalSSN.Checked = false;
            rdoVisibleSSN.Checked = false;

            rdoRequireEnrollProp.Checked = false;
            rdoOptionalEnrollProp.Checked = false;
            rdoVisibleEnrollProp.Checked = false;
        }

        #endregion Validations

        #region Adding Custom Text and Color to Account Type Listbox.

        public void SetColorInListBox()
        {
            try
            {
                DataSet dataSet = (DataSet)ViewState[ACCOUNT_TYPE];
                if (dataSet.HasData())
                {
                    for (int i = 0; i <= lstAccountType.Items.Count - 1; i++)
                    {
                        var rowCol = dataSet.Tables[0].AsEnumerable();
                        var SelectedValue = (from r in rowCol
                                             where r.Field<Int64>(GlobalConstants.ID) == dBUtil.Parse<Int64>(lstAccountType.Items[i].Value)
                                             && r.Field<bool>(GlobalConstants.IS_ENROLLMENT_DEFAULT)
                                             select r).FirstOrDefault();
                        if (SelectedValue != null)
                        {
                            lstAccountType.Items[i].Attributes.Add("style", "color:green;");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        public DataSet RemoveDuplicateEnrollmentNames(DataSet dSet)
        {
            try
            {
                Dictionary<string, List<long>> dicRecord = new Dictionary<string, List<long>>();
                List<DataRow> toDelete = new List<DataRow>();
                if (dSet.HasData())
                {
                    foreach (DataRow row in dSet.Tables[0].Rows)
                    {
                        string EnrollmentTypeName = Convert.ToString(row[GlobalConstants.NAME]);
                        long AccountTypeMasterId = Convert.ToInt64(row[GlobalConstants.ACCOUNT_TYPE_MASTER_ID]);
                        if (dicRecord.ContainsKey(EnrollmentTypeName))
                        {
                            var AccountTypeMaterIds = dicRecord[EnrollmentTypeName];
                            if (!AccountTypeMaterIds.Contains(AccountTypeMasterId))
                            {
                                AccountTypeMaterIds.Add(AccountTypeMasterId);
                            }
                            else
                            {
                                toDelete.Add(row);                                
                            }
                        }
                        else
                        {
                            dicRecord.Add(EnrollmentTypeName, new List<long>() { AccountTypeMasterId });
                        }
                    }
                    dSet.AcceptChanges();

                    foreach (DataRow dr in toDelete)
                    {
                        dSet.Tables[0].Rows.Remove(dr);
                    }
                    dSet.AcceptChanges();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            return dSet;
        }

        private DataSet AddCustomTextDisplayOnAccountTypeListBox(DataSet dsEnrollmentType)
        {
            try
            {
                if (dsEnrollmentType.HasData())
                {
                    dsEnrollmentType.Tables.Add(new DataTable());
                    dsEnrollmentType.Tables[0].Columns.Add(CUSTOM_TEXT, typeof(string));
                    dsEnrollmentType.Tables[0].Columns[CUSTOM_TEXT].DefaultValue = string.Empty;
                    dsEnrollmentType.Tables[0].AcceptChanges();

                    DataSet dsAccountTypeMaster = (DataSet)ViewState[ACCOUNT_TYPE_MASTER];

                    foreach (DataRow row in dsEnrollmentType.Tables[0].Rows)
                    {
                        string AccountTypeName = string.Empty;
                        var rowCol = dsAccountTypeMaster.Tables[0].AsEnumerable();
                        var SelectedValue = (from r in rowCol
                                             where r.Field<Int64>(GlobalConstants.ID) == dBUtil.Parse<Int64>(row[GlobalConstants.ACCOUNT_TYPE_MASTER_ID])
                                             select r).FirstOrDefault();
                        if (SelectedValue != null)
                        {
                            AccountTypeName = dBUtil.Parse<string>(SelectedValue.ItemArray[1]);
                        }

                        row[CUSTOM_TEXT] = dBUtil.Parse<string>(row["Name"]) + " ( " + AccountTypeName + " )";

                        dsEnrollmentType.Tables[0].AcceptChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            return dsEnrollmentType;
        }

        private bool checkPopupOpenRequired(out string MessageToDisplay)
        {
            bool IsAlertPopupRequired = false;
            string AlreadyEnabledDefaultEnrollmentTypeName = string.Empty;
            string PropertyName = string.Empty;
            try
            {
                DataSet dsEnrollmentType = objEnrollmentConfManager.GetEnrollmentType(null, null, null, null);
                if (dsEnrollmentType.HasData())
                {
                    var rowCol = dsEnrollmentType.Tables[0].AsEnumerable();

                    StringBuilder propertyNames = new StringBuilder();
                    StringBuilder EnrollmentTypeName = new StringBuilder();
                    foreach (ListItem propItem in lstProperty.Items)
                    {
                        if (propItem.Selected == true)
                        {
                            propertyNames.Append(", " + Convert.ToString(propItem.Text));
                            var SelectedValue = (from r in rowCol
                                                 where r.Field<bool>(GlobalConstants.IS_ENROLLMENT_DEFAULT) && ddlAccountType.SelectedValue != null
                                                 && r.Field<Int64>(GlobalConstants.ACCOUNT_TYPE_MASTER_ID) == Convert.ToInt64(ddlAccountType.SelectedValue)
                                                 && r.Field<Int64>(GlobalConstants.PROPERTY_ID) == Convert.ToInt64(propItem.Value)
                                                 select r).FirstOrDefault();
                            if (SelectedValue != null)
                            {
                                if(!dBUtil.Parse<bool>(SelectedValue[GlobalConstants.IS_ENROLLMENT_DEFAULT]))
                                {
                                    IsAlertPopupRequired = true;
                                    EnrollmentTypeName.Append(", " + dBUtil.Parse<string>(SelectedValue.ItemArray[1]));
                                }                                
                            }
                        }
                    }

                    if (EnrollmentTypeName.Length != 0)
                        EnrollmentTypeName = EnrollmentTypeName.Remove(0, 2);

                    if (propertyNames.Length != 0)
                        propertyNames = propertyNames.Remove(0, 2);

                    PropertyName = propertyNames.ToString();
                    AlreadyEnabledDefaultEnrollmentTypeName = EnrollmentTypeName.ToString();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            MessageToDisplay = string.Format(CONFIRMATION_POPUP_MESSAGE, AlreadyEnabledDefaultEnrollmentTypeName, PropertyName);
            return IsAlertPopupRequired;
        }

        #endregion

        #region Confirmation Popup related 

        /// <summary>
		/// Handles the Cancel event of the ucMessage control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ucMessage_Cancel(object sender, EventArgs e)
        {
            SetColorInListBox();
        }

        /// <summary>
        /// Handles the Yes event of the deleteConfirmPopup control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ucMessage_Yes(object sender, EventArgs e)
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        #endregion


    }
}
