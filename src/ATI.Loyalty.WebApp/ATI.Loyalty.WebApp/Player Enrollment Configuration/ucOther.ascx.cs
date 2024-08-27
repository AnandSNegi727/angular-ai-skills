using System;
using System.Collections.Generic;
using System.Drawing;
using System.Web;
using System.Web.UI;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.UserControls;
using BUSINESS.Manager;
using Entity;
using Infragistics.Web.UI.ListControls;

namespace ATI.Loyalty.WebApp.Player_Enrollment_Configuration
{
    public partial class ucOther : BaseUserControl
    {
        #region Variables, Properties & Objects
        GroupPermissionInfo _objGroupPermission;
        readonly EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
        private SessionInfo objSessionInfo = null;
        private const string MenuName = "PLAYERENROLLMENTCONFIGURATION";
        private const string EnrollmentConfiguration = "-EnrollmentConfiguration";
        private const string PlayerInfo = "PlayerInfo";
        #endregion

        #region Page Events

        protected void Page_Load(object sender, EventArgs e)
        {
            lblErrorException.Text = string.Empty;
            lblRequiredMSG.Visible = false;
            lblRequiredMSG.Text = string.Empty;
            lblPOBOXError.Visible = false;
            lblPOBOXError.Text = string.Empty;
            //Set Permissions
            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
                _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];

            if (Session[GlobalConstants.USERSESSIONDATA] != null)
                objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
            else
                Response.Redirect("Login.aspx");
            btnSave.Visible = _objGroupPermission.EDITOTHERTAB;

            if (!Page.IsPostBack)
            {
                ResetControl();
                BindProperty();
                BindAddressType();
                BindOtherCriteria();
                //Bind Max Card Controls
                ConfigurationBLL configBll = new ConfigurationBLL();
                UC_X_Config configEnableMaxCard = configBll.LoadConfigurationByName(ConfigSectionNames.ENABLEMAXCARD);
                if (configEnableMaxCard != null && configEnableMaxCard.ConfigValue1.Equals(GlobalConstants.No, StringComparison.InvariantCultureIgnoreCase))
                {
                    txtMaxCards.Visible = false;
                    chkNoLimit.Visible = false;
                    lblMaxActiveCards.Visible = false;
                }
                UC_X_Config defaultOptIn = configBll.LoadConfigurationByName("DefaultOptInVisible");
                if (defaultOptIn != null && defaultOptIn.ConfigValue1.Equals(GlobalConstants.No, StringComparison.InvariantCultureIgnoreCase))
                {
                    chkDefaultOptIn.Visible = false;
                }
            }
        }

        #endregion

        #region USer defined functions
        private void ResetControl()
        {
            chkDefaultOptIn.Checked = false;
            chkEnableContactPreference.Checked = false;
            rblPrintOption1.Checked = false;
            rblPrintOption2.Checked = false;
            txtPrintOption1.Text = string.Empty;
            chkDuplicateChecking.Checked = false;
            chkPOBox.Checked = false;
            ClearPoBox();
            chkTemporaryAddress.Checked = false;
            txtminimumAge.Text = string.Empty;
            hdnEnrollmentOtherCriteriaID.Value = "0";
            hdnstatus.Value = "";
            lblErrorException.Text = string.Empty;
            lblRequiredMSG.Visible = false;
            lblRequiredMSG.Text = string.Empty;
            lblPOBOXError.Visible = false;
            lblPOBOXError.Text = string.Empty;

        }

        private void BindOtherCriteria()
        {
            try
            {
                OtherCriteria otherCriteria = manager.GetOtherCriteria();
                hdnEnrollmentOtherCriteriaID.Value = Convert.ToString(otherCriteria.EnrollmentOtherCriteriaID);
                chkEnableContactPreference.Checked = otherCriteria.EnableContactPreference;
                rblPrintOption1.Checked = otherCriteria.PromptDefault;
                rblPrintOption2.Checked = otherCriteria.PromptUserDefined;
                if (rblPrintOption1.Checked)
                    txtPrintOption1.Text = otherCriteria.DefaultCount.ToString();

                txtPrintOption1.Enabled = rblPrintOption1.Checked;
                chkDefaultOptIn.Checked = otherCriteria.DefaultOptIn;

                chkPOBox.Checked = otherCriteria.DisablePOBoxFor;
                ClearPoBox();
                if (otherCriteria.DisablePOBoxFor)
                {

                    if (!string.IsNullOrEmpty(otherCriteria.POBox))
                    {
                        string[] POBoxAddresses = otherCriteria.POBox.Split(',');
                        foreach (var AddressTypeID in POBoxAddresses)
                        {
                            DropDownItem item = ddlPOBoxProperty.Items.FindItemByValue(AddressTypeID);
                            item.Selected = true;
                        }
                    }
                }
                chkDuplicateChecking.Checked = otherCriteria.EnableDuplicateCheck;
                chkTemporaryAddress.Checked = otherCriteria.EnableTempAddress;
                txtminimumAge.Text = otherCriteria.MinEnrollmentAge.ToString();
                hdnExceptionCount.Value = Convert.ToString(otherCriteria.ExceptionCount);
                chkNoLimit.Checked = (otherCriteria.MaxActiveCards == 0);
                if (otherCriteria.MaxActiveCards > 0)
                {
                    txtMaxCards.Text = Convert.ToString(otherCriteria.MaxActiveCards);
                    chkNoLimit.Checked = false;
                }
                else
                {
                    txtMaxCards.Text = string.Empty;
                    chkNoLimit.Checked = true;
                    txtMaxCards.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindOtherCriteria", "Other Configuratiion Page", ex.Message);
            }
        }

        private void BindProperty()
        {
            try
            {
                List<ExceptionProperty> properties = manager.GetAllProperties();
                HttpContext.Current.Session["GetExceptionProperties"] = properties;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindProperty", "Other Configuratiion Page", ex.Message);
            }
        }

        private void ClearPoBox()
        {
            ddlPOBoxProperty.ClearSelection();
            ddlPOBoxProperty.SelectedItems.Clear();
            ddlPOBoxProperty.SelectedItemIndex = -1;
            ddlPOBoxProperty.SelectedValue = string.Empty;
        }

        private void BindAddressType()
        {
            try
            {
                var AddressType = manager.GetAddressType();
                ddlPOBoxProperty.DataSource = AddressType;
                ddlPOBoxProperty.TextField = "AddressTypeMaster";
                ddlPOBoxProperty.ValueField = "AddressTypeMasterID";
                ddlPOBoxProperty.DataBind();
                ddlPOBoxProperty.SelectedItemIndex = -1;
                ddlPOBoxProperty.SelectedValue = "";
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAddressType", "Other Configuratiion Page", ex.Message);
            }
        }

        public long InsertOtherCriteria(string userName)
        {
            long record = 0;
            try
            {
                txtMaxCards.Enabled = !chkNoLimit.Checked;
                txtPrintOption1.Enabled = rblPrintOption1.Checked;
                if (ValidateOtherCriteria())
                {
                    EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
                    OtherCriteria otherCriteria = new OtherCriteria();
                    otherCriteria.EnrollmentOtherCriteriaID = Convert.ToInt64(hdnEnrollmentOtherCriteriaID.Value);
                    otherCriteria.EnableContactPreference = chkEnableContactPreference.Checked;
                    otherCriteria.DefaultOptIn = chkDefaultOptIn.Checked;
                    otherCriteria.PromptDefault = rblPrintOption1.Checked;
                    otherCriteria.PromptUserDefined = rblPrintOption2.Checked;
                    if (rblPrintOption1.Checked)
                        otherCriteria.DefaultCount = Convert.ToInt32(txtPrintOption1.Text);

                    otherCriteria.EnableDuplicateCheck = chkDuplicateChecking.Checked;
                    otherCriteria.EnableTempAddress = chkTemporaryAddress.Checked;
                    otherCriteria.MinEnrollmentAge = Convert.ToInt32(txtminimumAge.Text);
                    otherCriteria.CreatedBy = userName;
                    otherCriteria.DisablePOBoxFor = chkPOBox.Checked;
                    otherCriteria.MaxActiveCards = chkNoLimit.Checked ? 0 : Convert.ToInt32(txtMaxCards.Text);
                    List<MenuDetailsInfo> menuList = MenuDAL.getAccessMenu(objSessionInfo.ADGroups, false);
                    otherCriteria.MenuId = menuList?.Find(x => x.MenuName.ToUpper() == MenuName)?.AccessMenuId ?? 0;
                    otherCriteria.UserId = Convert.ToInt32(Session["LoginUserId"]);
                    if (chkPOBox.Checked)
                    {
                        int count = ddlPOBoxProperty.SelectedItems.Count;
                        List<long> lstAddressType = new List<long>();
                        for (int i = 0; i < count; i++)
                        {
                            long AddressTypeID = Convert.ToInt64(ddlPOBoxProperty.SelectedItems[i].Value);
                            lstAddressType.Add(AddressTypeID);
                        }

                        long result = manager.InsertPOBOXAddressType(lstAddressType);
                    }
                    record = manager.InsertOtherCriteria(otherCriteria);
                    if (record > 0)
                    {
                        lblRequiredMSG.Text = string.Empty; ;
                        lblRequiredMSG.Visible = false;
                        lblErrorException.ForeColor = Color.Green;
                        lblErrorException.Text = "Other type updated successfully";
                        InvalidateEnrollmentAgeCache();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOtherCriteria", "Other Configuratiion Page", ex.Message);
            }
            return record;
        }

        private bool ValidateOtherCriteria()
        {
            if (!rblPrintOption1.Checked && !rblPrintOption2.Checked)
            {
                lblErrorException.Text = Localize("PrintCardOptionValidation");
                lblErrorException.ForeColor = Color.Red;
                return false;
            }
            else if (rblPrintOption1.Checked && string.IsNullOrEmpty(txtPrintOption1.Text))
            {
                lblErrorException.Text = Localize("DefaultCardValidation");
                lblErrorException.ForeColor = Color.Red;
                return false;
            }
            else if (rblPrintOption1.Checked && txtPrintOption1.Text == "0")
            {
                lblErrorException.Text = Localize("DefaultCardZeroValidation");
                lblErrorException.ForeColor = Color.Red;
                return false;
            }
            if (txtMaxCards.Visible && !string.IsNullOrEmpty(txtMaxCards.Text) && !string.IsNullOrEmpty(txtPrintOption1.Text) && Convert.ToInt32(txtMaxCards.Text) < Convert.ToInt32(txtPrintOption1.Text))
            {
                lblErrorException.Text = Localize("MaxAndDefaultCardValidation");
                lblErrorException.ForeColor = Color.Red;
                return false;
            }

            if (chkPOBox.Checked && ddlPOBoxProperty.SelectedItems.Count == 0)
            {
                lblPOBOXError.Text = "Required";
                lblPOBOXError.Visible = true;
                return false;
            }
            if (string.IsNullOrEmpty(txtminimumAge.Text) || Convert.ToInt32(txtminimumAge.Text) < 1)
            {
                lblRequiredMSG.Text = "Required";
                lblRequiredMSG.Visible = true;
                return false;
            }
            return true;
        }

        private void InvalidateEnrollmentAgeCache()
        {
            if (Session["GetExceptionProperties"] != null)
            {
                var properties = (List<ExceptionProperty>)Session["GetExceptionProperties"];
                List<string> cacheKeys = new List<string>();
                foreach (ExceptionProperty property in properties)
                {
                    cacheKeys.Add(property.PropertyID + EnrollmentConfiguration);
                }

                if (cacheKeys != null && cacheKeys.Count > 0)
                {
                    try
                    {
                        ApiHelper.RestApiAccess.InvalidateCache(cacheKeys, PlayerInfo);
                    }
                    catch (Exception ex)
                    {
                        LoggingManager.WriteError(ex);
                    }

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                lblErrorException.Text = string.Empty;
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)HttpContext.Current.Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);
                InsertOtherCriteria(strUserName);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "Other Configuratiion Page", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            BindOtherCriteria();
        }



        #endregion




    }
}