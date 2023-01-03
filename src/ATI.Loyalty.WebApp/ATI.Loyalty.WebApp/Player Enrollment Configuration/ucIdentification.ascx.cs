using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.UserControls;
using System.Reflection;

namespace ATI.Loyalty.WebApp.Player_Enrollment_Configuration
{
    public partial class ucIdentification : BaseUserControl
    {
        #region Variables, Properties & Objects
        GroupPermissionInfo _objGroupPermission;
        readonly EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
        private const string DangerText = "text-danger";
        private const string SuccessText = "text-success";
        #endregion

        #region Page Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            if (!Page.IsPostBack)
            {
                BindIdentificationType();
                if (lstIdentificationType.Items.Count > 0)
                {
                    lstIdentificationType.SelectedIndex = 0;
                    DisplayIdentificationTypeCiteria(Convert.ToInt64(lstIdentificationType.SelectedValue));
                }
            }
            lblStateWarning.Text = Localize("StateWarningMessage");
            lblStateWarning.Visible = true;
            lblMessage.Text = string.Empty;
            lblMessage.Visible = false;
            lblMessage.CssClass = string.Empty;

        }

        #endregion

        #region User defined functions

        private void ResetControl()
        {
            txtIdentificationTypeName.Text = string.Empty;

            rblRequiredIDNumber.Checked = false;
            rblOptionalIdNumber.Checked = false;
            rblVisibleIdNumber.Checked = false;

            rblRequiredDOB.Checked = false;
            rblOptionalDOB.Checked = false;
            rblVisibleDOB.Checked = false;

            rblRequiredExpirationDate.Checked = false;
            rblOptionalExpirationDate.Checked = false;
            rblVisibleExpirationDate.Checked = false;

            rblRequiredCountry.Checked = false;
            rblOptionalCountry.Checked = false;
            rblVisibleCountry.Checked = false;

            rblRequiredState.Checked = false;
            rblOptionalState.Checked = false;
            rblVisibleState.Checked = false;

            rblRequiredNationality.Checked = false;
            rblOptionalNationality.Checked = false;
            rblVisibleNationality.Checked = false;

            rblRequiredGender.Checked = false;
            rblOptionalGender.Checked = false;
            rblVisibleGender.Checked = false;

            
        }

        private void BindIdentificationType()
        {
            try
            {
                DataSet dsIdentificationTypeMaster;
                dsIdentificationTypeMaster = manager.GetIdentificationType(txtFilter.Text != "" ? txtFilter.Text.ToLower() : null);

                if (dsIdentificationTypeMaster.Tables.Count > 0 && dsIdentificationTypeMaster.Tables[0].Rows.Count > 0)
                {
                    lstIdentificationType.DataSource = dsIdentificationTypeMaster;
                    lstIdentificationType.DataTextField = "IdentificationTypeType";
                    lstIdentificationType.DataValueField = "IdentificationTypeMasterID";
                    lstIdentificationType.DataBind();

                }
                else
                {
                    lstIdentificationType.Items.Clear();
                    btnSaveIdent.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindIdentificationType", "ucIdentification Page", ex.Message);
            }
        }

        protected void lstIdentificationType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = string.Empty;
                lblMessage.CssClass = string.Empty;
                DisplayIdentificationTypeCiteria(Convert.ToInt64(lstIdentificationType.SelectedValue));
                txtIdentificationTypeName.ReadOnly = true;
                btnSaveIdent.Visible = _objGroupPermission.EDITIDENTIFICATIONTAB;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Identification", "ucIdentification Page", ex.Message);
            }
        }

        private void DisplayIdentificationTypeCiteria(long IdentificationTypeMasterID)
        {
            try
            {
                ResetControl();
                txtIdentificationTypeName.Text = lstIdentificationType.SelectedItem.Text;
                List<IdentificationTypeField> lstIdentificationFields = manager.GetIdentificationFields(IdentificationTypeMasterID);
                if (lstIdentificationFields.Count > 0)
                {
                    foreach (var FieldItems in lstIdentificationFields)
                    {
                        if (FieldItems.FieldName == "ID Number")
                        {
                            rblRequiredIDNumber.Checked = FieldItems.IsRequired;
                            rblOptionalIdNumber.Checked = FieldItems.IsOptional;
                            rblVisibleIdNumber.Checked = FieldItems.IsNotVisible;
                        }
                        else if (FieldItems.FieldName == "Date of Birth")
                        {
                            rblRequiredDOB.Checked = FieldItems.IsRequired;
                            rblOptionalDOB.Checked = FieldItems.IsOptional;
                            rblVisibleDOB.Checked = FieldItems.IsNotVisible;
                        }
                        else if (FieldItems.FieldName == "Expiration Date")
                        {
                            rblRequiredExpirationDate.Checked = FieldItems.IsRequired;
                            rblOptionalExpirationDate.Checked = FieldItems.IsOptional;
                            rblVisibleExpirationDate.Checked = FieldItems.IsNotVisible;
                        }
                        else if (FieldItems.FieldName == "Country")
                        {
                            rblRequiredCountry.Checked = FieldItems.IsRequired;
                            rblOptionalCountry.Checked = FieldItems.IsOptional;
                            rblVisibleCountry.Checked = FieldItems.IsNotVisible;
                        }
                        else if (FieldItems.FieldName == "State")
                        {
                            rblRequiredState.Checked = FieldItems.IsRequired;
                            rblOptionalState.Checked = FieldItems.IsOptional;
                            rblVisibleState.Checked = FieldItems.IsNotVisible;
                        }
                        else if (FieldItems.FieldName == "Nationality")
                        {
                            rblRequiredNationality.Checked = FieldItems.IsRequired;
                            rblOptionalNationality.Checked = FieldItems.IsOptional;
                            rblVisibleNationality.Checked = FieldItems.IsNotVisible;
                        }
                        else if (FieldItems.FieldName == "Gender")
                        {
                            rblRequiredGender.Checked = FieldItems.IsRequired;
                            rblOptionalGender.Checked = FieldItems.IsOptional;
                            rblVisibleGender.Checked = FieldItems.IsNotVisible;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DisplayIdentification", "ucIdentification Page", ex.Message);
            }
            btnSaveIdent.Visible = _objGroupPermission.EDITIDENTIFICATIONTAB;
        }

        protected void btnSaveIdent_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = string.Empty;
                lblMessage.Visible = false;
                if (ValidationIdentification())
                {
                    lblMessage.Text = string.Empty;
                    lblMessage.CssClass = string.Empty;
                    IdentificationCriteria identificationCriteria = new IdentificationCriteria();
                    identificationCriteria.IdentificationTypeName = txtIdentificationTypeName.Text;
                    if (lstIdentificationType.SelectedValue == "")
                        identificationCriteria.IdentificationTypeMasterID = 0;
                    else
                        identificationCriteria.IdentificationTypeMasterID = Convert.ToInt64(lstIdentificationType.SelectedValue);
                    identificationCriteria.IDNumberOptional = rblOptionalIdNumber.Checked;
                    identificationCriteria.IDNumberRequired = rblRequiredIDNumber.Checked;
                    identificationCriteria.IDNumberVisible = rblVisibleIdNumber.Checked;
                    identificationCriteria.DOBOptional = rblOptionalDOB.Checked;
                    identificationCriteria.DOBRequired = rblRequiredDOB.Checked;
                    identificationCriteria.DOBVisible = rblVisibleDOB.Checked;
                    identificationCriteria.ExpirationDateOptional = rblOptionalExpirationDate.Checked;
                    identificationCriteria.ExpirationDateRequired = rblRequiredExpirationDate.Checked;
                    identificationCriteria.ExpirationDateVisible = rblVisibleExpirationDate.Checked;
                    identificationCriteria.CountryOptional = rblOptionalCountry.Checked;
                    identificationCriteria.CountryRequired = rblRequiredCountry.Checked;
                    identificationCriteria.CountryVisible = rblVisibleCountry.Checked;
                    identificationCriteria.StateOptional = rblOptionalState.Checked;
                    identificationCriteria.StateRequired = rblRequiredState.Checked;
                    identificationCriteria.StateVisible = rblVisibleState.Checked;
                    identificationCriteria.NationalityOptional = rblOptionalNationality.Checked;
                    identificationCriteria.NationalityRequired = rblRequiredNationality.Checked;
                    identificationCriteria.NationalityVisible = rblVisibleNationality.Checked;
                    identificationCriteria.GenderOptional = rblOptionalGender.Checked;
                    identificationCriteria.GenderRequired = rblRequiredGender.Checked;
                    identificationCriteria.GenderVisible = rblVisibleGender.Checked;

                    long result = manager.InsertIdentificationCriteria(identificationCriteria);
                    if (result > 0)
                    {
                        ResetControl();
                        lblMessage.Visible = true;
                        lblMessage.Text = Localize("SaveIdentificationSuccessMessage");
                        lblMessage.CssClass = SuccessText;
                        txtFilter.Text = string.Empty;
                        BindIdentificationType();
                        if (lstIdentificationType.Items.Count > 0)
                        {
                            lstIdentificationType.SelectedIndex = 0;
                            DisplayIdentificationTypeCiteria(Convert.ToInt64(lstIdentificationType.SelectedValue));
                        }
                    }
                    else
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = Localize("SaveIdentificationErrorMessage");
                        lblMessage.CssClass = DangerText;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private bool ValidationIdentification()
        {
            lblMessage.Text = string.Empty;
            lblMessage.Visible = false;
            lblMessage.CssClass = string.Empty;
            if (string.IsNullOrEmpty(txtIdentificationTypeName.Text))
            {
                lblMessage.Text = Localize("IdentificationNameMessage");
                lblMessage.Visible = true;
                lblMessage.CssClass = DangerText;
                return false;
            }
            if (!rblRequiredIDNumber.Checked && !rblOptionalIdNumber.Checked && !rblVisibleIdNumber.Checked)
            {
                lblMessage.Text = Localize("IdNumberMessage");
                lblMessage.Visible = true;
                lblMessage.CssClass = DangerText;
                return false;
            }
            if (!rblRequiredDOB.Checked && !rblOptionalDOB.Checked && !rblVisibleDOB.Checked)
            {
                lblMessage.Text = Localize("DobMessage");
                lblMessage.Visible = true;
                lblMessage.CssClass = DangerText;
                return false;
            }
            if (!rblRequiredExpirationDate.Checked && !rblOptionalExpirationDate.Checked && !rblVisibleExpirationDate.Checked)
            {
                lblMessage.Text = Localize("ExpirationDateMessage");
                lblMessage.Visible = true;
                lblMessage.CssClass = DangerText;
                return false;
            }
            if (!rblRequiredCountry.Checked && !rblOptionalCountry.Checked && !rblVisibleCountry.Checked)
            {
                lblMessage.Text = Localize("CountryMessage");
                lblMessage.Visible = true;
                lblMessage.CssClass = DangerText;
                return false;
            }
            if (!rblRequiredState.Checked && !rblOptionalState.Checked && !rblVisibleState.Checked)
            {
                lblMessage.Text = Localize("StateMessage");
                lblMessage.Visible = true;
                lblMessage.CssClass = DangerText;
                return false;
            }
            if (!rblRequiredNationality.Checked && !rblOptionalNationality.Checked && !rblVisibleNationality.Checked)
            {
                lblMessage.Text = Localize("NationalityMessage");
                lblMessage.Visible = true;
                lblMessage.CssClass = DangerText;
                return false;
            }
            if (!rblRequiredGender.Checked && !rblOptionalGender.Checked && !rblVisibleGender.Checked)
            {
                lblMessage.Text = Localize("GenderMessage");
                lblMessage.Visible = true;
                lblMessage.CssClass = DangerText;
                return false;
            }
            return true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = string.Empty;
                lblMessage.Visible = false;
                lblMessage.CssClass = string.Empty;
                txtFilter.Text = string.Empty;
                ResetControl();
                BindIdentificationType();
                if (lstIdentificationType.Items.Count > 0)
                {
                    lstIdentificationType.SelectedIndex = 0;
                    DisplayIdentificationTypeCiteria(Convert.ToInt64(lstIdentificationType.SelectedValue));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Cancel", "ucIdentification Page", ex.Message);
            }
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ResetControl();
                lblMessage.Text = string.Empty;
                lblMessage.CssClass = string.Empty;
                lblMessage.Visible = false;
                BindIdentificationType();
                if (lstIdentificationType.Items.Count > 0)
                {
                    lstIdentificationType.SelectedIndex = 0;
                    DisplayIdentificationTypeCiteria(Convert.ToInt64(lstIdentificationType.SelectedValue));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ApplyFilter", "ucIdentification Page", ex.Message);
            }
        }

        #endregion

    }
}