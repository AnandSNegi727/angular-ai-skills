using Api.ResponseModel;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.Utility;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using TripsModelsRef = Ati.Buckets.Models.BO.TripConfiguration;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class TripPropertyGroup : BasePage
    {
        #region private constants
        private const string USER_SESSION_DATA = "UserSessionData";
        #endregion
        #region Private Variables
        private GroupPermissionInfo groupPermission = null;
        private SessionInfo objSessionInfo;
        PlayerManager objPlayerManager = new PlayerManager();
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (this.ValidatePageOnInitialization("MANAGETRIPDEFINITION", "Manage Trip Property Groups", ref objSessionInfo, ref groupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    SearchTripPropertyGroup();
                    chkPropertyGroupActive.Checked = true;
                    PopulateProperty(lstPropertyGroupsExclude);
                    lblTripPropertyGroupErrorMessage.Text = string.Empty;
                }
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        private void DisableControls()
        {
            lstPropertyGroupSearch.SelectedIndex = -1;
            chkPropertyGroupActive.Checked = true;
            chkPropertyGroupActive.Enabled = false;
            txtPropertyGroupName.Text = string.Empty;
            txtPropertyGroupName.Enabled = false;
            txtPropertyGroupDescription.Text = string.Empty;
            txtPropertyGroupDescription.Enabled = false;
            lstPropertyGroupsExclude.Enabled = false;
            lstPropertyGroupsInclude.Enabled = false;
            txtPropertyGroupsInclude.Text = string.Empty;
            txtPropertyGroupsInclude.Enabled = false;
            txtPropertyGroupsExclude.Text = string.Empty;
            txtPropertyGroupsExclude.Enabled = false;
            lstPropertyGroupsExclude.Enabled = false;
            lstPropertyGroupsInclude.Enabled = false;
            lblTripPropertyGroupErrorMessage.Text = string.Empty;
            lstPropertyGroupsInclude.Items.Clear();
            lstPropertyGroupsInclude.DataSource = null;
            lstPropertyGroupsInclude.DataBind();
            PopulateProperty(lstPropertyGroupsExclude);
        }
        private void PopulateProperty(ListBox lstBox, List<TripsModelsRef.Property> propertyIds = null)
        {
            short interfaceId = -1;
            List<Ati.Buckets.Models.BO.LoyaltyInterface> lstLoyaltyInterface = objPlayerManager.GetLoyaltyInterfaces();
            if (lstLoyaltyInterface != null && lstLoyaltyInterface.Any())
            {
                interfaceId = (Int16)lstLoyaltyInterface.Where(x => x.InterfaceName == "Trip").FirstOrDefault().InterfaceId;
            }
            List<TripsModelsRef.Property> availableProperties = objPlayerManager.GetAvailablePropertiesForPropertyGroups(interfaceId);
            List<TripsModelsRef.Property> validAvailableProperties = availableProperties;
            if (availableProperties != null && availableProperties.Any())
            {
                if (propertyIds != null && propertyIds.Any())
                {
                    foreach (var property in propertyIds)
                    {
                        if (availableProperties.Where(x => x.PropertyId == property.PropertyId).Any())
                        {
                            validAvailableProperties = validAvailableProperties.Where(x => x.PropertyId != property.PropertyId).ToList();
                        }
                    }
                }
                lstBox.DataSource = validAvailableProperties.OrderBy(p => p.PropertyName);
                lstBox.DataTextField = "PropertyName";
                lstBox.DataValueField = "PropertyID";
                lstBox.DataBind();

            }
        }

        private void SearchTripPropertyGroup()
        {
            try
            {
                List<TripsModelsRef.PropertyGroups> list = ApiHelper.RestApiAccess.GetAllPropertyGroups();
                if (txtPropertyGroupSearch.Text != "") list = list.FindAll(x => x.Name.ToLower().Contains(txtPropertyGroupSearch.Text.ToLower()));
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlPropertyGroupSearch.SelectedItem.Text.ToString()))
                {
                    case ActiveFilter.Active:
                        list = list.FindAll(x => x.Active);
                        break;
                    case ActiveFilter.Inactive:
                        list = list.FindAll(x => !x.Active);
                        break;
                    case ActiveFilter.All:
                        break;
                }

                lstPropertyGroupSearch.DataSource = list.OrderBy(p => p.Name);
                lstPropertyGroupSearch.DataTextField = "Name";
                lstPropertyGroupSearch.DataValueField = "ID";
                lstPropertyGroupSearch.DataBind();

                //Tooltip for all items of listbox
                foreach (ListItem lst in lstPropertyGroupSearch.Items)
                {
                    lst.Attributes.Add("title", lst.Text);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchTripPropertyGroup", "ManageTripDefinition", ex.Message);
            }
        }
        protected void btnAddTripDefinition_Click(object sender, EventArgs e)
        {
            lstPropertyGroupSearch.SelectedIndex = -1;
            ResetControls();
        }

        private void ResetControls()
        {
            txtPropertyGroupName.Text = string.Empty;
            txtPropertyGroupName.Enabled = true;
            txtPropertyGroupDescription.Text = string.Empty;
            txtPropertyGroupDescription.Enabled = true;
            chkPropertyGroupActive.Checked = true;
            chkPropertyGroupActive.Enabled = true;
            lstPropertyGroupsExclude.Enabled = true;
            lstPropertyGroupsInclude.Enabled = true;
            txtPropertyGroupsExclude.Enabled = true;
            txtPropertyGroupsExclude.Text = string.Empty;
            txtPropertyGroupsInclude.Enabled = true;
            txtPropertyGroupsInclude.Text = string.Empty;
            lblTripPropertyGroupErrorMessage.Text = string.Empty;
            lstPropertyGroupsInclude.Items.Clear();
            lstPropertyGroupsInclude.DataSource = null;
            lstPropertyGroupsInclude.DataBind();
            txtPropertyGroupSearch.Text = string.Empty;
            lblTripPropertyGroupErrorMessage.Text = String.Empty;
            PopulateProperty(lstPropertyGroupsExclude);
            lblTripPropertyGroupErrorMessage.Text = string.Empty;
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetControls();
            SearchTripPropertyGroup();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstPropertyGroupSearch.SelectedIndex = -1;
            ResetControls();
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                SessionInfo sessionInfo = null;
                if (Session[USER_SESSION_DATA] != null)
                {
                    sessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                }

                TripsModelsRef.PropertyGroups tripPropertyGroup = new TripsModelsRef.PropertyGroups();
                tripPropertyGroup.Active = chkPropertyGroupActive.Checked;
                tripPropertyGroup.Description = txtPropertyGroupDescription.Text.Trim();
                tripPropertyGroup.Name = txtPropertyGroupName.Text.Trim();
                List<TripsModelsRef.Property> lstProperties = new List<TripsModelsRef.Property>();

                for (int i = 0; i < lstPropertyGroupsInclude.Items.Count; i++)
                {
                    lstProperties.Add(new TripsModelsRef.Property { PropertyId = Convert.ToInt64(lstPropertyGroupsInclude.Items[i].Value) });
                }

                if (!lstProperties.IsNullOrEmpty()) lstProperties = lstProperties.OrderBy(p => p.PropertyId).ToList();

                tripPropertyGroup.PropertyGroupsProperties = lstProperties;
                InsertUpdatePropertyGroup(tripPropertyGroup, sessionInfo.LoginName);

            }
        }

        private bool ValidateForm()
        {
            ValidationsHelper validationhelper = new ValidationsHelper();
            if (string.IsNullOrWhiteSpace(txtPropertyGroupName.Text))
            {
                lblTripPropertyGroupErrorMessage.Text = Localize("EMPTY_PROPERTY_GROUP_NAME");
                lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (txtPropertyGroupName.Text.ContainsSpecificSpecialCharacters())
            {
                lblTripPropertyGroupErrorMessage.Text = Localize("GROUP_NAME_SPECIAL_CHARACTERS");
                lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (txtPropertyGroupDescription.Text.ContainsSpecificSpecialCharacters())
            {
                lblTripPropertyGroupErrorMessage.Text = Localize("GROUP_DESCRIPTION_SPECIAL_CHARACTERS");
                lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (lstPropertyGroupsInclude.Items.Count == 0)
            {
                lblTripPropertyGroupErrorMessage.Text = Localize("EMPTY_PROPERTY_GROUP");
                lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (IsPropertyGroupUnChanged())
            {
                lblTripPropertyGroupErrorMessage.Text = Localize("NO_CHANGES_TO_SAVE");
                lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return true;
        }

        public bool IsPropertyGroupUnChanged()
        {
            bool isUnchanged = false;
            try
            {
                if (lstPropertyGroupSearch.SelectedIndex >= 0)
                {
                    TripsModelsRef.PropertyGroups propertyGroups = ApiHelper.RestApiAccess.GetPropertyGroupById(Convert.ToInt64(lstPropertyGroupSearch.SelectedValue));
                    if (propertyGroups != null)
                    {
                        if (string.Equals(propertyGroups.Name, txtPropertyGroupName.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            && string.Equals(propertyGroups.Description, txtPropertyGroupDescription.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            && propertyGroups.Active == chkPropertyGroupActive.Checked
                            && !HasPropertiesInPropertyGroupChanged(propertyGroups.PropertyGroupsProperties))
                        {
                            isUnchanged = true;
                        }
                    }
                }
                else
                {
                    isUnchanged = txtPropertyGroupName.Text.Trim() == string.Empty
                                && txtPropertyGroupDescription.Text.Trim() == string.Empty
                                && chkPropertyGroupActive.Checked == true
                                && lstPropertyGroupsInclude.Items.Count == 0;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckFormChanges", "ManageTripDefinition", ex.Message);
            }
            return isUnchanged;
        }

        private bool HasPropertiesInPropertyGroupChanged(List<TripsModelsRef.Property> properties)
        {
            bool isChanged = false;
            var lstProperties = new List<TripsModelsRef.Property>();
            for (int i = 0; i < lstPropertyGroupsInclude.Items.Count; i++)
            {
                lstProperties.Add(new TripsModelsRef.Property { PropertyId = Convert.ToInt64(lstPropertyGroupsInclude.Items[i].Value), PropertyName = lstPropertyGroupsInclude.Items[i].Text.Trim() });
            }
            foreach (var property in properties)
            {
                if (!lstProperties.Where(x => x.PropertyId == property.PropertyId).Any())
                {
                    isChanged = true;
                    break;
                }
            }

            foreach (var property in lstProperties)
            {
                if (!properties.Where(x => x.PropertyId == property.PropertyId).Any())
                {
                    isChanged = true;
                    break;
                }
            }
            return isChanged;
        }

        protected void lstPropertyGroupSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            long selectedPropertyGroupId = Convert.ToInt64(lstPropertyGroupSearch.SelectedValue);
            if (selectedPropertyGroupId > 0)
            {
                TripsModelsRef.PropertyGroups tripPropertyGroupEntity = ApiHelper.RestApiAccess.GetPropertyGroupById(selectedPropertyGroupId);
                ResetControls();
                PopulateTripPropertyGroup(tripPropertyGroupEntity);
            }
        }

        private void PopulateTripPropertyGroup(TripsModelsRef.PropertyGroups tripPropertyGroup)
        {
            txtPropertyGroupName.Text = tripPropertyGroup.Name;
            txtPropertyGroupDescription.Text = tripPropertyGroup.Description;
            chkPropertyGroupActive.Checked = tripPropertyGroup.Active;

            PopulateProperty(lstPropertyGroupsExclude, tripPropertyGroup.PropertyGroupsProperties);
            lstPropertyGroupsInclude.DataSource = tripPropertyGroup.PropertyGroupsProperties;
            lstPropertyGroupsInclude.DataTextField = "PropertyName";
            lstPropertyGroupsInclude.DataValueField = "PropertyId";
            lstPropertyGroupsInclude.DataBind();
        }

        private void InsertUpdatePropertyGroup(TripsModelsRef.PropertyGroups propertyGroups, string createdBy)
        {
            try
            {
                long result = -1;
                if (lstPropertyGroupSearch.SelectedIndex != -1)
                {
                    propertyGroups.UpdatedBy = createdBy;
                    propertyGroups.ID = Convert.ToInt64(lstPropertyGroupSearch.SelectedValue);
                    result = ApiHelper.RestApiAccess.UpdatePropertyGroup(propertyGroups.ID, propertyGroups);
                }
                else
                {                    
                    propertyGroups.CreatedBy = createdBy;                    
                    result = ApiHelper.RestApiAccess.AddPropertyGroup(propertyGroups);
                }

                if (result > 0)
                {
                    SearchTripPropertyGroup();
                    SetUpdatedValueInPropertyLbox(propertyGroups.Active, propertyGroups.ID != 0 ? propertyGroups.ID.ToString() : result.ToString());

                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Green;
                    lblTripPropertyGroupErrorMessage.Text = Localize("PROPERTY_GROUP_SAVE_SUCCESS");
                }
                else
                {
                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblTripPropertyGroupErrorMessage.Text = Localize("PROPERTY_GROUP_SAVE_ERROR");
                }
            }
            catch (Exception ex)
            {
                ErrorModel errorModel = null;
                bool IsSucess = TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                if (IsSucess && errorModel != null)
                {
                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblTripPropertyGroupErrorMessage.Text = errorModel.Detail;
                }
                else
                {
                    lblTripPropertyGroupErrorMessage.Text = Localize("ERROR_SEE_LOG_FOR_MORE_DETAILS");
                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                    ErrorLoggerDAL.ErrorLog("InsertUpdatePropertyGroup", "ManageTripDefinition", ex.Message);
                }
            }
        }

        private void SetUpdatedValueInPropertyLbox(bool Active, string Id)
        {
            var SelectedFilter = (ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlPropertyGroupSearch.SelectedItem.Text.ToString());
            switch (SelectedFilter)
            {
                case ActiveFilter.All:
                    lstPropertyGroupSearch.SelectedValue = Id;
                    lstPropertyGroupSearch_SelectedIndexChanged(null, null);
                    break;

                case ActiveFilter.Active:
                    if (Active)
                    {
                        lstPropertyGroupSearch.SelectedValue = Id;
                        lstPropertyGroupSearch_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        ResetControls();
                    }
                    break;

                case ActiveFilter.Inactive:
                    if (!Active)
                    {
                        lstPropertyGroupSearch.SelectedValue = Id;
                        lstPropertyGroupSearch_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        ResetControls();
                    }
                    break;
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
                            if (errorModelInstance != null)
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
                ErrorLoggerDAL.ErrorLog("TryParseHttpResponseExceptionMessage", "ManageTripDefinition", ex.Message);
            }
            return ParseSucess;
        }
        protected void imgAddOne_Command(object sender, CommandEventArgs e)
        {
            for (int i = lstPropertyGroupsExclude.Items.Count - 1; i >= 0; i--)
            {
                if (lstPropertyGroupsExclude.Items[i].Selected)
                {
                    lstPropertyGroupsInclude.Items.Add(lstPropertyGroupsExclude.Items[i]);
                    lstPropertyGroupsInclude.ClearSelection();
                    lstPropertyGroupsExclude.Items.Remove(lstPropertyGroupsExclude.Items[i]);
                }
            }
            ClearSearchText();
        }

        protected void imgAddAll_Command(object sender, CommandEventArgs e)
        {
            while (lstPropertyGroupsExclude.Items.Count != 0)
            {
                for (int i = 0; i < lstPropertyGroupsExclude.Items.Count; i++)
                {
                    lstPropertyGroupsInclude.Items.Add(lstPropertyGroupsExclude.Items[i]);
                    lstPropertyGroupsExclude.Items.Remove(lstPropertyGroupsExclude.Items[i]);
                }
            }
            ClearSearchText();
        }

        protected void imgRemoveOne_Command(object sender, CommandEventArgs e)
        {
            string parameter = e.CommandArgument.ToString();
            for (int i = lstPropertyGroupsInclude.Items.Count - 1; i >= 0; i--)
            {
                if (lstPropertyGroupsInclude.Items[i].Selected)
                {
                    ListItem item = lstPropertyGroupsInclude.Items[i];
                    lstPropertyGroupsExclude.Items.Add(item);
                    lstPropertyGroupsExclude.ClearSelection();
                    lstPropertyGroupsInclude.Items.Remove(item);
                }
            }
            ClearSearchText();
        }

        protected void imgRemoveAll_Command(object sender, CommandEventArgs e)
        {
            while (lstPropertyGroupsInclude.Items.Count != 0)
            {
                for (int i = 0; i < lstPropertyGroupsInclude.Items.Count; i++)
                {
                    lstPropertyGroupsExclude.Items.Add(lstPropertyGroupsInclude.Items[i]);
                    lstPropertyGroupsInclude.Items.Remove(lstPropertyGroupsInclude.Items[i]);
                }
            }
            ClearSearchText();
        }

        private void ClearSearchText()
        {
            txtPropertyGroupsExclude.Text = string.Empty;
            txtPropertyGroupsInclude.Text = string.Empty;
            lblTripPropertyGroupErrorMessage.Text = string.Empty;
        }
    }
}