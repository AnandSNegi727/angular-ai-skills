using Api.ResponseModel;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Filter.Group;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using CommonSharedRef = ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_MasterOptions : BaseUserControl
    {
        private const string MasterOptions = "O";
        private const string GROUPTYPEMETADATA = "GroupTypeMetaData";
        private const string PropertyInfo = "PropertyInfo";
        private const string MasterOptionConfiguration = "C";
        private const string GroupType = "G";

        public List<GroupMasterBenefits> MasterBenefits
        {
            get
            {
                return (ViewState["MasterBenefits"] != null) ? (List<GroupMasterBenefits>)ViewState["MasterBenefits"] : null;
            }
            set
            {
                ViewState["MasterBenefits"] = value;
            }
        }

        public List<GroupMasterConfigurationDetail> MasterConfigurationDetails
        {
            get
            {
                return (ViewState["MasterConfigurationDetails"] != null) ? (List<GroupMasterConfigurationDetail>)ViewState["MasterConfigurationDetails"] : null;
            }
            set
            {
                ViewState["MasterConfigurationDetails"] = value;
            }
        }

        public List<GroupMasterConfiguration> MasterConfiguration
        {
            get
            {
                return (ViewState["MasterConfiguration"] != null) ? (List<GroupMasterConfiguration>)ViewState["MasterConfiguration"] : null;
            }
            set
            {
                ViewState["MasterConfiguration"] = value;
            }
        }

        public List<GroupType> MasterGroupTypes
        {
            get
            {
                return (ViewState["MasterGroupTypes"] != null) ? (List<GroupType>)ViewState["MasterGroupTypes"] : null;
            }
            set
            {
                ViewState["MasterGroupTypes"] = value;
            }
        }

        public ListBox LstData { get { return lstData; } }
        public TextBox TxtFilter { get { return txtFilter; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {                
                InitialSetup();
            }            
        }

        public void InitialSetup()
        {
            radioButton_CheckedChanged(rbBenefits, null);
            FetchListItemsToBind(MasterOptions);
            ddlStatus_SelectedIndexChanged(null, null);
        }

        private void BindDropDownOptions()
        {
            try
            {
                List<GroupMasterConfiguration> groupMasterConfigurations = ApiHelper.RestApiAccess.GetGroupMasterConfigurationOptions();
                ddlOption.DataSource = groupMasterConfigurations;
                ddlOption.DataTextField = "ConfigName";
                ddlOption.DataValueField = "MasterConfigID";
                ddlOption.DataBind();
                MasterConfiguration = groupMasterConfigurations;
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            
        }

        private void FetchListItemsToBind(string text,int optionId = 0)
        {
            try
            {
                switch (text)
                {
                    case MasterOptions:
                        List<GroupMasterBenefits> masterBenefits = ApiHelper.RestApiAccess.GetMasterBenefits();
                        BindListBox(masterBenefits, "BenefitName", "BenefitID");
                        MasterBenefits = masterBenefits;
                        break;
                    case MasterOptionConfiguration:
                        List<GroupMasterConfigurationDetail> masterConfigurationDetail = ApiHelper.RestApiAccess.GetMasterConfigurationOptionDetailsbyOptionId(optionId);
                        BindListBox(masterConfigurationDetail, "OptionName", "MasterConfigDetailID");
                        MasterConfigurationDetails = masterConfigurationDetail;
                        break;
                    case GroupType:
                        GroupTypeFilter groupTypeFilter = new GroupTypeFilter();
                        List<GroupType> groupTypes = ApiHelper.RestApiAccess.GetGroupTypes(groupTypeFilter)?.ToList();
                        BindListBox(groupTypes, "GroupTypeName", "GroupTypeId");
                        MasterGroupTypes = groupTypes;
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }           
        }

        private void BindListBox(object dataSource, string textValue, string dataValue)
        {
            lstData.DataSource = null;
            lstData.DataSource = dataSource;
            lstData.DataTextField = textValue;
            lstData.DataValueField = dataValue;
            lstData.DataBind();
            UIUtility.AddTooltipOnListboxItems(lstData);
        }

        private void ResetControls()
        {
            txtName.Text = String.Empty;
            txtDescription.Text = String.Empty;
            lblErrorMessage.Text = String.Empty;
            chkActive.Checked = true;
            txtName.Enabled = true;
            txtDescription.Enabled = true;
            chkActive.Enabled = true;
            btnSave.Enabled = true;
            lstData.ClearSelection();
            ddlStatus.SelectedValue = "Active";
            ddlStatus_SelectedIndexChanged(null, null);
        }

        protected void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            ResetControls();
            rbBenefits.Checked = false;
            rbOptions.Checked = false;
            rbGroupType.Checked = false;
            ddlOption.Visible = false;
            try
            {
                string accessKey = (sender as RadioButton).AccessKey;

                switch (accessKey)
                {
                    case MasterOptions:
                        rbBenefits.Checked = true;
                        break;
                    case MasterOptionConfiguration:
                        rbOptions.Checked = true;
                        ddlOption.Visible = true;
                        BindDropDownOptions();
                        break;
                    case GroupType:
                        rbGroupType.Checked = true;
                        break;

                }
                FetchListItemsToBind(accessKey, ddlOption.Visible ? Convert.ToInt32(ddlOption.SelectedValue) : (int)0);
                ddlStatus_SelectedIndexChanged(null, null);
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControls();          
        }

        private bool ValidateControls()
        {
            bool result = true;
            if(string.IsNullOrWhiteSpace(txtName.Text.Trim()))
            {
                lblErrorMessage.Text = Localize("NAME_NOT_EMPTY");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if(string.IsNullOrEmpty(lstData.SelectedValue) && !chkActive.Checked)
            {
                lblErrorMessage.Text = Localize("CANNOT_ADD_INACTIVE");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txtName.Text.Trim())
                           && txtName.Text.ContainsSpecificSpecialCharacters())
            {
                lblErrorMessage.Text = Localize("NO_SPECIAL_CHARACTERS");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtDescription.Text.Trim())
                           && txtDescription.Text.ContainsSpecificSpecialCharacters())
            {
                lblErrorMessage.Text = Localize("DESC_NO_SPECIAL_CHARACTERS");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return result;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                bool isValid = ValidateControls();
                int selectedValue = 0;
                long result = 0;
                if(isValid)
                {
                    if (rbBenefits.Checked)
                    {
                        GroupMasterBenefits masterBenefits = new GroupMasterBenefits();
                        selectedValue = !string.IsNullOrEmpty(lstData.SelectedValue) ? Convert.ToInt32(lstData.SelectedValue) : (int)0;
                        if (selectedValue > 0)
                        {
                            var selectedMasterbenefit = MasterBenefits.Where(x => x.BenefitID == selectedValue).FirstOrDefault();
                            masterBenefits.BenefitID = selectedValue;
                            masterBenefits.BenefitName = txtName.Text.Trim();
                            masterBenefits.BenefitDescription = txtDescription.Text.Trim();
                            masterBenefits.Active = chkActive.Checked;
                            masterBenefits.IsConfigurable = selectedMasterbenefit.IsConfigurable;
                            masterBenefits.IsEditable = selectedMasterbenefit.IsEditable;
                            result = ApiHelper.RestApiAccess.UpdateMasterBenefit(masterBenefits, selectedValue);
                        }
                        else
                        {
                            masterBenefits.BenefitName = txtName.Text.Trim();
                            masterBenefits.BenefitDescription = txtDescription.Text.Trim();
                            masterBenefits.Active = chkActive.Checked;
                            masterBenefits.IsConfigurable = true;
                            masterBenefits.IsEditable = true;
                            result = ApiHelper.RestApiAccess.CreateMasterBenefit(masterBenefits);
                            masterBenefits.BenefitID = (int)result;
                        }
                        MasterBenefits = ApiHelper.RestApiAccess.GetMasterBenefits(forceReload: true);
                        BindListBox(MasterBenefits, "BenefitName", "BenefitID");
                        ResetControls();
                    }
                    if (rbOptions.Checked)
                    {
                        GroupMasterConfigurationDetail masterConfigurationDetail = new GroupMasterConfigurationDetail();
                        selectedValue = !string.IsNullOrEmpty(lstData.SelectedValue) ? Convert.ToInt32(lstData.SelectedValue) : (int)0;
                        if (selectedValue > 0)
                        {
                            masterConfigurationDetail.MasterConfigDetailID = selectedValue;
                            masterConfigurationDetail.MasterConfigID = Convert.ToInt32(ddlOption.SelectedValue);
                            masterConfigurationDetail.OptionName = txtName.Text.Trim();
                            masterConfigurationDetail.OptionDescription = txtDescription.Text.Trim();
                            masterConfigurationDetail.Active = chkActive.Checked;
                            result = ApiHelper.RestApiAccess.UpdateMasterBenefit(masterConfigurationDetail, selectedValue);
                            MasterConfigurationDetails.Remove(MasterConfigurationDetails.FirstOrDefault(x => x.MasterConfigDetailID == selectedValue));
                        }
                        else
                        {
                            masterConfigurationDetail.MasterConfigID = Convert.ToInt32(ddlOption.SelectedValue);
                            masterConfigurationDetail.OptionName = txtName.Text.Trim();
                            masterConfigurationDetail.OptionDescription = txtDescription.Text.Trim();
                            masterConfigurationDetail.Active = chkActive.Checked;
                            result = ApiHelper.RestApiAccess.CreateMasterBenefit(masterConfigurationDetail);
                            masterConfigurationDetail.MasterConfigDetailID = (int)result;
                        }
                        MasterConfigurationDetails.Add(masterConfigurationDetail);
                        BindListBox(MasterConfigurationDetails, "OptionName", "MasterConfigDetailID");
                        ResetControls();
                    }
                    if (rbGroupType.Checked)
                    {
                        GroupType groupType = new GroupType();
                        selectedValue = !string.IsNullOrEmpty(lstData.SelectedValue) ? Convert.ToInt32(lstData.SelectedValue) : (int)0;
                        if (selectedValue > 0)
                        {
                            groupType.GroupTypeId = selectedValue;
                            groupType.GroupTypeName = txtName.Text.Trim();
                            groupType.GroupTypeDescription = txtDescription.Text.Trim();
                            groupType.Active = chkActive.Checked;
                            groupType.UpdatedDate = DateTime.Now;
                            result = ApiHelper.RestApiAccess.UpdateGroupType(groupType, selectedValue);
                        }
                        else
                        {
                            groupType.GroupTypeName = txtName.Text.Trim();
                            groupType.GroupTypeDescription = txtDescription.Text.Trim();
                            groupType.Active = chkActive.Checked;
                            groupType.UpdatedDate = DateTime.Now;
                            result = ApiHelper.RestApiAccess.CreateGroupType(groupType);
                            groupType.GroupTypeId = (int)result;
                        }
                        MasterGroupTypes = ApiHelper.RestApiAccess.GetGroupTypes(new GroupTypeFilter() { ForceReload = true })?.ToList();
                        BindListBox(MasterGroupTypes, "GroupTypeName", "GroupTypeID");
                        InvalidateCache();
                        ResetControls();
                    }
                    lblErrorMessage.Text = selectedValue > 0 ? Localize("UPDATESUCCESS") : Localize("SAVESUCCESS");
                    lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                }
               
            }
            catch(Exception ex)
            {
                ErrorModel errorModel = null;
                bool IsSucess = TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                if (IsSucess && errorModel != null)
                {
                    lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblErrorMessage.Text = errorModel.Detail;
                }
                else
                {
                    lblErrorMessage.Text = Localize("ERROR");
                    lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                    CommonSharedRef.LoggingManager.WriteError(ex.Message);
                }
            }
        }
        private bool TryParseHttpResponseExceptionMessage(string ExceptionMessage, out ErrorModel errorModel)
        {
            bool ParseSucess = false;
            errorModel = null;
            try
            {
                if (!string.IsNullOrEmpty(ExceptionMessage))
                {
                    string[] errors = ExceptionMessage.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                    if (errors != null && errors.Length == 3)
                    {
                        var apiResponseModelInstance = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiResponseModel<string>>(errors[2]);
                        if (apiResponseModelInstance != null && !apiResponseModelInstance.Success && apiResponseModelInstance.Errors.Count > 0)
                        {
                            ErrorModel errorModelInstance = apiResponseModelInstance.Errors[0];
                            if (errorModelInstance != null && (Convert.ToInt32(errorModelInstance.ErrorCode) == 90071 || Convert.ToInt32(errorModelInstance.ErrorCode) == 90072 || Convert.ToInt32(errorModelInstance.ErrorCode) == 90073))
                            {
                                errorModel = errorModelInstance;
                                ParseSucess = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonSharedRef.LoggingManager.WriteError(ex);
            }
            return ParseSucess;
        }

        protected void btnAddData_Click(object sender, EventArgs e)
        {
            ResetControls();
        }

        protected void ddlOption_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetControls();
            FetchListItemsToBind(MasterOptionConfiguration, ddlOption.Visible ? Convert.ToInt32(ddlOption.SelectedValue) : (int)0);
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {                
                txtFilter.Text = string.Empty;
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text.ToString()))
                {
                    case ActiveFilter.Active:
                        if (rbBenefits.Checked)
                        {
                            List<GroupMasterBenefits> list = MasterBenefits;
                            if (!string.IsNullOrEmpty(txtFilter.Text))
                                list = list.FindAll(x => x.BenefitName.ToLower().Contains(txtFilter.Text.ToLower()));
                            list = list.Where(x => x.Active == true).ToList();
                            BindListBox(list, "BenefitName", "BenefitID");
                        }
                        else if (rbGroupType.Checked)
                        {
                            var activeGroup = MasterGroupTypes;
                            if (!string.IsNullOrEmpty(txtFilter.Text))
                                activeGroup = activeGroup.FindAll(x => x.GroupTypeName.ToLower().Contains(txtFilter.Text.ToLower()));
                            activeGroup = activeGroup.Where(x => x.Active == true).ToList();
                            BindListBox(activeGroup, "GroupTypeName", "GroupTypeID");
                        }
                        else
                        {
                            var activeOptionDetails = MasterConfigurationDetails;
                            if (!string.IsNullOrEmpty(txtFilter.Text))
                                activeOptionDetails = activeOptionDetails.FindAll(x => x.OptionName.ToLower().Contains(txtFilter.Text.ToLower()));
                            activeOptionDetails = activeOptionDetails.Where(x => x.Active == true).ToList();
                            BindListBox(activeOptionDetails, "OptionName", "MasterConfigDetailID");
                        }
                        break;
                    case ActiveFilter.Inactive:
                        if (rbBenefits.Checked)
                        {
                            List<GroupMasterBenefits> list = MasterBenefits;
                            if (!string.IsNullOrEmpty(txtFilter.Text))
                                list = list.FindAll(x => x.BenefitName.ToLower().Contains(txtFilter.Text.ToLower()));
                            list = list.Where(x => x.Active == false).ToList();
                            BindListBox(list, "BenefitName", "BenefitID");
                        }
                        else if (rbGroupType.Checked)
                        {
                            var activeGroup = MasterGroupTypes;
                            if (!string.IsNullOrEmpty(txtFilter.Text))
                                activeGroup = activeGroup.FindAll(x => x.GroupTypeName.ToLower().Contains(txtFilter.Text.ToLower()));
                            activeGroup = activeGroup.Where(x => x.Active == false).ToList();
                            BindListBox(activeGroup, "GroupTypeName", "GroupTypeID");
                        }
                        else
                        {
                            var activeOptionDetails = MasterConfigurationDetails;
                            if (!string.IsNullOrEmpty(txtFilter.Text))
                                activeOptionDetails = activeOptionDetails.FindAll(x => x.OptionName.ToLower().Contains(txtFilter.Text.ToLower()));
                            activeOptionDetails = activeOptionDetails.Where(x => x.Active == false).ToList();
                            BindListBox(activeOptionDetails, "OptionName", "MasterConfigDetailID");
                        }
                        break;
                    case ActiveFilter.All:
                        if (rbBenefits.Checked)
                        {
                            List<GroupMasterBenefits> list = MasterBenefits;
                            if (!string.IsNullOrEmpty(txtFilter.Text))
                                list = list.FindAll(x => x.BenefitName.ToLower().Contains(txtFilter.Text.ToLower()));
                            BindListBox(list, "BenefitName", "BenefitID");
                        }
                        else if (rbGroupType.Checked)
                        {
                            var activeGroup = MasterGroupTypes;
                            if (!string.IsNullOrEmpty(txtFilter.Text))
                                activeGroup = activeGroup.FindAll(x => x.GroupTypeName.ToLower().Contains(txtFilter.Text.ToLower()));
                            BindListBox(activeGroup, "GroupTypeName", "GroupTypeID");
                        }
                        else
                        {
                            var activeOptionDetails = MasterConfigurationDetails;
                            if (!string.IsNullOrEmpty(txtFilter.Text))
                                activeOptionDetails = activeOptionDetails.FindAll(x => x.OptionName.ToLower().Contains(txtFilter.Text.ToLower()));
                            BindListBox(activeOptionDetails, "OptionName", "MasterConfigDetailID");
                        }
                        break;
                }                
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
           
        }

        protected void lstData_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblErrorMessage.Text = String.Empty;
                txtFilter.Text = string.Empty;
                if (rbBenefits.Checked)
                {
                    int selectedValue = Convert.ToInt32(lstData.SelectedValue);
                    if (selectedValue > 0)
                    {
                        var masterBenefit = MasterBenefits?.Where(x => x.BenefitID == selectedValue)?.FirstOrDefault();
                        if (masterBenefit != null)
                        {
                            txtName.Text = masterBenefit.BenefitName;
                            txtDescription.Text = masterBenefit.BenefitDescription;
                            chkActive.Checked = masterBenefit.Active;
                            txtName.Enabled = txtDescription.Enabled = chkActive.Enabled = btnSave.Enabled = masterBenefit.IsEditable;
                        }
                    }

                }
                if (rbOptions.Checked)
                {
                    int selectedValue = Convert.ToInt32(lstData.SelectedValue);
                    if (selectedValue > 0)
                    {
                        var masterOptions = MasterConfigurationDetails?.Where(x => x.MasterConfigDetailID == selectedValue)?.FirstOrDefault();
                        if (masterOptions != null)
                        {
                            txtName.Text = masterOptions.OptionName;
                            txtDescription.Text = masterOptions.OptionDescription;
                            chkActive.Checked = masterOptions.Active;
                        }
                    }

                }
                if (rbGroupType.Checked)
                {
                    int selectedValue = Convert.ToInt32(lstData.SelectedValue);
                    if (selectedValue > 0)
                    {
                        var masterGroupType = MasterGroupTypes?.Where(x => x.GroupTypeId == selectedValue)?.FirstOrDefault();
                        if (masterGroupType != null)
                        {
                            txtName.Text = masterGroupType.GroupTypeName;
                            txtDescription.Text = masterGroupType.GroupTypeDescription;
                            chkActive.Checked = masterGroupType.Active;
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }          
        }

        public bool IsMasterConfigurationChanged()
        {
            bool isChanged = false;
            int selectedValue = 0;
            if (lstData != null && lstData.SelectedItem != null && !String.IsNullOrEmpty(txtName.Text))
            {
                selectedValue = Convert.ToInt32(lstData.SelectedValue);
            
                try
                {

                    if (rbBenefits.Checked)
                    {
                        List<GroupMasterBenefits> groupMasterBenefits = ApiHelper.RestApiAccess.GetMasterBenefits();
                        GroupMasterBenefits masterBenefit = groupMasterBenefits.FirstOrDefault(x => x.BenefitID == selectedValue);

                        if (groupMasterBenefits != null && groupMasterBenefits.Count() != lstData.Items.Count
                            || (groupMasterBenefits == null && lstData.Items.Count > 0)
                            || !string.Equals(masterBenefit.BenefitName, txtName.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            || !string.Equals(masterBenefit.BenefitDescription, txtDescription.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            || !masterBenefit.Active.Equals(chkActive.Checked)
                            )
                        {
                            isChanged = true;
                        }
                    }
                    if (rbOptions.Checked)
                    {
                        int optionId = ddlOption.Visible ? Convert.ToInt32(ddlOption.SelectedValue) : 0;
                        List<GroupMasterConfigurationDetail> groupMasterConfigurationDetails = ApiHelper.RestApiAccess.GetMasterConfigurationOptionDetailsbyOptionId(optionId);
                        GroupMasterConfigurationDetail groupMasterConfig = groupMasterConfigurationDetails.FirstOrDefault(x => x.MasterConfigDetailID == selectedValue);

                        if (groupMasterConfigurationDetails != null && groupMasterConfigurationDetails.Count() != lstData.Items.Count
                            || (groupMasterConfigurationDetails == null && lstData.Items.Count > 0)
                            || !string.Equals(groupMasterConfig.OptionName, txtName.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            || !string.Equals(groupMasterConfig.OptionDescription, txtDescription.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            || !groupMasterConfig.Active.Equals(chkActive.Checked)
                            )
                        {
                            isChanged = true;
                        }
                    }
                    if (rbGroupType.Checked)
                    {
                        GroupTypeFilter groupTypeFilter = new GroupTypeFilter();
                        List<GroupType> groupTypes = ApiHelper.RestApiAccess.GetGroupTypes(groupTypeFilter)?.ToList();
                        GroupType groupType = groupTypes.FirstOrDefault(x => x.GroupTypeId == selectedValue);

                        if (groupTypes != null && groupTypes.Count() != lstData.Items.Count
                            || (groupTypes == null && lstData.Items.Count > 0)
                            || !string.Equals(groupType.GroupTypeName, txtName.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            || !string.Equals(groupType.GroupTypeDescription, txtDescription.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            || !groupType.Active.Equals(chkActive.Checked)
                            )
                        {
                            isChanged = true;
                        }
                    }

                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("CheckFormChanges", "ManageGroupConfigurations", ex.ToString());
                }
            }
            return isChanged;
        }

        private void InvalidateCache()
        {
            #region Invalidate cache
            List<string> cacheKeys = new List<string>();
            cacheKeys.Add(GROUPTYPEMETADATA);
            try
            {
                ApiHelper.RestApiAccess.InvalidateCache(cacheKeys, PropertyInfo);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
            #endregion
        }
    }
}