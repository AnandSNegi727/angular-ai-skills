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
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.CommonBase;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.UserControls;

namespace HA.HALo.WebApp.Player_Enrollment_Configuration
{
    public partial class ucEnrollmentDefaults : BaseUserControl
    {
        #region Private constants                          
        private const string MenuName = "PlayerEnrollmentConfiguration";

        #endregion

        #region Variables, Properties & Objects

        readonly EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();

        #endregion Variables, Properties & Objects

        #region Page Load

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindIdentificationType();
                BindDefaultEnrollmentType();
                BindAddress();
                BindCountry();
                BindSMSType();
                BindEmailType();
                BindSocialNetworkType();
                BindTelephoneType();
                BindEnrollmentDefault();
                lblMsg.Text = "";
                lblMsg.Font.Bold = true;
                lblMsg.Font.Size = 10;
                lblMsg.Style["display"] = "block";
            }
        }

        #endregion Page Load

        #region Get / Display

        private void BindEnrollmentDefault()
        {
            EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
            try
            {
                List<EnrollmentDefault> enrollmentDefaultList = manager.GetEnrollmentDefault();
                if (enrollmentDefaultList != null && enrollmentDefaultList.Count > 0)
                {
                    foreach (var enrollmentDefault in enrollmentDefaultList)
                    {
                        switch (enrollmentDefault.EnrollmentDefaultKey.StringParseToEnum(EnrollmentDefaultEnums.None))
                        {
                            case EnrollmentDefaultEnums.AccountType:
                                ddlDefaultEnrollmentType.SelectedValue = enrollmentDefault.EnrollmentDefaultValue.ToString();
                                chkDefaultEnrollmentType.Checked = enrollmentDefault.Active;
                                break;
                            case EnrollmentDefaultEnums.IdentificationType:
                                ddlIdentificationType.SelectedValue = enrollmentDefault.EnrollmentDefaultValue.ToString();
                                chkDefaultIdentificationType.Checked = enrollmentDefault.Active;
                                break;
                            case EnrollmentDefaultEnums.AddressType:
                                ddlAddressType.SelectedValue = enrollmentDefault.EnrollmentDefaultValue.ToString();
                                chkDefaultAddressType.Checked = enrollmentDefault.Active;
                                break;
                            case EnrollmentDefaultEnums.CountryType:
                                ddlCountry.SelectedValue = enrollmentDefault.EnrollmentDefaultValue.ToString();
                                chkDefaultCountryType.Checked = enrollmentDefault.Active;
                                break;
                            case EnrollmentDefaultEnums.EmailType:
                                ddlEmailType.SelectedValue = enrollmentDefault.EnrollmentDefaultValue.ToString();
                                chkDefaultEmailType.Checked = enrollmentDefault.Active;
                                break;
                            case EnrollmentDefaultEnums.SocialNetworkType:
                                ddlSocialNetworkType.SelectedValue = enrollmentDefault.EnrollmentDefaultValue.ToString();
                                chkDefaultSocialNetworkType.Checked = enrollmentDefault.Active;
                                break;
                            case EnrollmentDefaultEnums.SMSType:
                                ddlSMSType.SelectedValue = enrollmentDefault.EnrollmentDefaultValue.ToString();
                                chkDefaultSMSType.Checked = enrollmentDefault.Active;
                                break;
                            case EnrollmentDefaultEnums.TelephoneType:
                                ddlTelephoneType.SelectedValue = enrollmentDefault.EnrollmentDefaultValue.ToString();
                                chkDefaultTelephoneType.Checked = enrollmentDefault.Active;
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindDefaultEnrollmentType()
        {
            try
            {
                DataSet ds = manager.GetAccountTypeMaster(null);
                if (ds.HasData())
                {
                    BindDropDown(ddlDefaultEnrollmentType, ds.Tables[0], GlobalConstants.ID, GlobalConstants.NAME);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindIdentificationType()
        {
            try
            {
                DataSet ds = manager.GetIdentificationType(null);
                if (ds.HasData())
                {
                    //Removing SSN from identification type drop down.
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {                        
                        if (Convert.ToBoolean(row["IsSSN"] == DBNull.Value ? false : row["IsSSN"]))
                            row.Delete();
                    }
                    ds.AcceptChanges();

                    BindDropDown(ddlIdentificationType, ds.Tables[0], GlobalConstants.IDENTIFICATION_MASTER_TYPE_ID, GlobalConstants.IDENTIFICATION_TYPE_TYPE);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindAddress()
        {
            try
            {
                DataSet ds = manager.GetAddressType();
                if (ds.HasData())
                {
                    BindDropDown(ddlAddressType, ds.Tables[0], GlobalConstants.ADDRESS_TYPE_MASTER_ID, GlobalConstants.ADDRESS_TYPE_MASTER);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindCountry()
        {
            try
            {
                DataSet ds = manager.GetCountryCode();
                if (ds.HasData())
                {
                    BindDropDown(ddlCountry, ds.Tables[0], GlobalConstants.COUNTRY_CODE_MASTER_ID, GlobalConstants.COUNTRY_NAME);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindSMSType()
        {
            try
            {
                DataSet ds = EnrollmentDAL.GetSmsTypeList();
                if (ds.HasData())
                {
                    BindDropDown(ddlSMSType, ds.Tables[0], GlobalConstants.SMS_TYPE_ID, GlobalConstants.SMS_TYPE);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindTelephoneType()
        {
            try
            {
                DataSet ds = manager.GetTelephoneType();
                if (ds.HasData())
                {
                    BindDropDown(ddlTelephoneType, ds.Tables[0], GlobalConstants.PHONE_TYPE_MASTER_ID, GlobalConstants.PHONE_TYPE_MASTER);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindSocialNetworkType()
        {
            try
            {
                DataSet ds = EnrollmentDAL.GetSocialTypeList();
                if (ds.HasData())
                {
                    BindDropDown(ddlSocialNetworkType, ds.Tables[0], GlobalConstants.SOCIAL_TYPE_ID, GlobalConstants.SOCIAL_TYPE);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindEmailType()
        {
            try
            {
                DataSet ds = manager.GetEmailType();
                if (ds.HasData())
                {
                    BindDropDown(ddlEmailType, ds.Tables[0], GlobalConstants.EMAIL_TYPE_MASTER_ID, GlobalConstants.EMAIL_TYPE_MASTER);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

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
                if (!string.IsNullOrWhiteSpace(customSelectText))
                {
                    var li = new ListItem { Text = customSelectText, Value = GlobalConstants.NEGONE };
                    drpObject.Items.Insert(0, li);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        #endregion Get / Display   

        #region Save / Updated        

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            long record = 0;
            long MenuID = 0;
            try
            {
                if (IsValidate())
                {
                    List<MenuDetailsInfo> menuList = MenuDAL.getAccessMenu(Session["ADGroupList"] as string, false);
                    MenuID = Convert.ToInt64(menuList?.Find(x => x.MenuName.ToUpper() == MenuName)?.AccessMenuId.ToString());

                    EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
                    SessionInfo objSessionInfo = new SessionInfo();
                    objSessionInfo = (SessionInfo)Session[GlobalConstants.USER_SESSION_DATA];

                    List<EnrollmentDefault> EnrollmentDefaultList = new List<EnrollmentDefault>();

                    EnrollmentDefault EnrollmentDefault = new EnrollmentDefault();
                    EnrollmentDefault.EnrollmentDefaultKey = EnrollmentDefaultEnums.AccountType.GetDisplayName();
                    EnrollmentDefault.Active = chkDefaultEnrollmentType.Checked;
                    EnrollmentDefault.EnrollmentDefaultValue = Convert.ToInt32(ddlDefaultEnrollmentType.SelectedValue);
                    EnrollmentDefaultList.Add(EnrollmentDefault);

                    EnrollmentDefault = new EnrollmentDefault();
                    EnrollmentDefault.EnrollmentDefaultKey = EnrollmentDefaultEnums.IdentificationType.GetDisplayName();
                    EnrollmentDefault.Active = chkDefaultIdentificationType.Checked;
                    EnrollmentDefault.EnrollmentDefaultValue = Convert.ToInt32(ddlIdentificationType.SelectedValue);
                    EnrollmentDefaultList.Add(EnrollmentDefault);

                    EnrollmentDefault = new EnrollmentDefault();
                    EnrollmentDefault.EnrollmentDefaultKey = EnrollmentDefaultEnums.AddressType.GetDisplayName();
                    EnrollmentDefault.Active = chkDefaultAddressType.Checked;
                    EnrollmentDefault.EnrollmentDefaultValue = Convert.ToInt32(ddlAddressType.SelectedValue);
                    EnrollmentDefaultList.Add(EnrollmentDefault);

                    EnrollmentDefault = new EnrollmentDefault();
                    EnrollmentDefault.EnrollmentDefaultKey = EnrollmentDefaultEnums.CountryType.GetDisplayName();
                    EnrollmentDefault.Active = chkDefaultCountryType.Checked;
                    EnrollmentDefault.EnrollmentDefaultValue = Convert.ToInt32(ddlCountry.SelectedValue);
                    EnrollmentDefaultList.Add(EnrollmentDefault);

                    EnrollmentDefault = new EnrollmentDefault();
                    EnrollmentDefault.EnrollmentDefaultKey = EnrollmentDefaultEnums.EmailType.GetDisplayName();
                    EnrollmentDefault.Active = chkDefaultEmailType.Checked;
                    EnrollmentDefault.EnrollmentDefaultValue = Convert.ToInt32(ddlEmailType.SelectedValue);
                    EnrollmentDefaultList.Add(EnrollmentDefault);

                    EnrollmentDefault = new EnrollmentDefault();
                    EnrollmentDefault.EnrollmentDefaultKey = EnrollmentDefaultEnums.SMSType.GetDisplayName();
                    EnrollmentDefault.Active = chkDefaultSMSType.Checked;
                    EnrollmentDefault.EnrollmentDefaultValue = Convert.ToInt32(ddlSMSType.SelectedValue);
                    EnrollmentDefaultList.Add(EnrollmentDefault);

                    EnrollmentDefault = new EnrollmentDefault();
                    EnrollmentDefault.EnrollmentDefaultKey = EnrollmentDefaultEnums.SocialNetworkType.GetDisplayName();
                    EnrollmentDefault.Active = chkDefaultSocialNetworkType.Checked;
                    EnrollmentDefault.EnrollmentDefaultValue = Convert.ToInt32(ddlSocialNetworkType.SelectedValue);
                    EnrollmentDefaultList.Add(EnrollmentDefault);

                    EnrollmentDefault = new EnrollmentDefault();
                    EnrollmentDefault.EnrollmentDefaultKey = EnrollmentDefaultEnums.TelephoneType.GetDisplayName();
                    EnrollmentDefault.Active = chkDefaultTelephoneType.Checked;
                    EnrollmentDefault.EnrollmentDefaultValue = Convert.ToInt32(ddlTelephoneType.SelectedValue);
                    EnrollmentDefaultList.Add(EnrollmentDefault);


                    record = manager.InsertOrUpdateEnrollmentDefault(EnrollmentDefaultList, Convert.ToInt64(Session[GlobalConstants.LOGIN_USER_ID]), MenuID);
                    if (record > 0)
                    {
                        lblMsg.Text = Localize("ENROLLMENT_DEFAULTS_SUCCESSFUL");
                        lblMsg.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblMsg.Text = Localize("ERROR_IN_SAVING");
                        lblMsg.ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lblMsg.Text = string.Empty;
            BindEnrollmentDefault();
        }

        #endregion Save / Update        

        #region Validations

        /// <summary>
        /// Determines whether this instance is validate.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if this instance is validate; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidate()
        {
            lblMsg.ForeColor = Color.Red;
            if (ddlDefaultEnrollmentType.SelectedValue == GlobalConstants.NEGONE)
            {
                lblMsg.Text = Localize("DEFAULT_ENROLLMENT_TYPE_IS_REQUIRED");
                return false;
            }
            if (ddlIdentificationType.SelectedValue == GlobalConstants.NEGONE)
            {
                lblMsg.Text = Localize("DEFAULT_IDENTIFICATION_TYPE_IS_REQUIRED");
                return false;
            }
            if (ddlSocialNetworkType.SelectedValue == GlobalConstants.NEGONE)
            {
                lblMsg.Text = Localize("DEFAULT_SOCIAL_NETWORK_TYPE_IS_REQUIRED");
                return false;
            }
            if (ddlEmailType.SelectedValue == GlobalConstants.NEGONE)
            {
                lblMsg.Text = Localize("DEFAULT_EMAIL_TYPE_IS_REQUIRED");
                return false;
            }
            if (ddlSMSType.SelectedValue == GlobalConstants.NEGONE)
            {
                lblMsg.Text = Localize("DEFAULT_SMS_TYPE_IS_REQUIRED");
                return false;
            }
            if (ddlCountry.SelectedValue == GlobalConstants.NEGONE)
            {
                lblMsg.Text = Localize("DEFAULT_COUNTRY_TYPE_IS_REQUIRED");
                return false;
            }
            if (ddlAddressType.SelectedValue == GlobalConstants.NEGONE)
            {
                lblMsg.Text = Localize("DEFAULT_ADDRESS_TYPE_IS_REQUIRED");
                return false;
            }
            return true;
        }


        #endregion Validations       
    }
}
