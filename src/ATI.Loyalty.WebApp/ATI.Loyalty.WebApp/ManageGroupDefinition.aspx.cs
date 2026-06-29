using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Api.ResponseModel;
using Ati.Buckets.Models.BO.TripConfiguration.TripCriteria;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.Messages;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.BO.Host;
using ATI.Loyalty.Models.Constants.Bus;
using ATI.Loyalty.Models.Enums.GroupsAndRewards;
using ATI.Loyalty.Models.Messages.Request.Transactions;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.Manager;
using Newtonsoft.Json;
using Group = ATI.Loyalty.Models.BO.Group.Group;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageGroupDefinition : BasePage
    {

        #region CommonConstants
        private const string WEBSITE_REGEX = "^(http:\\/\\/www\\.|https:\\/\\/www\\.|http:\\/\\/|https:\\/\\/)?[a-z0-9]+([\\-\\.]{1}[a-z0-9]+)*\\.[a-z]{2,5}(:[0-9]{1,5})?(\\/.*)?$";
        private const string COUNTRY = "Country";
        private const string COUNTRY_CODE_ID = "CountryCodeID";
        private const string STATE_CODE_DESC = "StateCodeDesc";
        private const string STATE_CODE_ID = "StateCodeID";
        private const string CITY_CODE_ID = "CityCodeID";
        private const string CITY_CODE_DESC = "CityCodeDesc";
        private const string HOSTID = "HostID";
        private const string HOSTNAME = "HostName";
        private const string GROUPTYPEID = "GroupTypeId";
        private const string GROUPTYPENAME = "GroupTypeName";
        private const string GROUPEDITID = "GroupEditId";
        private const string GroupBenefits = "tx.groupbenefits";
        #endregion

        #region ResxKeys
        private const string MANDATORYGROUPNAME = "MANDATORYGROUPNAME";
        private const string MANDATORYGROUPTYPE = "MANDATORYGROUPTYPE";
        private const string MANDATORYSTARTDATE = "MANDATORYSTARTDATE";
        private const string MANDATORYENDDATE = "MANDATORYENDDATE";
        private const string INVALIDSTARTDATE = "INVALIDSTARTDATE";
        private const string INVALIDENDDATE = "INVALIDENDDATE";
        private const string PASTSTARTDATE = "PASTSTARTDATE";
        private const string PASTENDDATE = "PASTENDDATE";
        private const string DATEVALIDATIONERROR = "DATEVALIDATIONERROR";
        private const string GROUPNAMEVALIDATION = "GROUPNAMEVALIDATION";
        private const string PROPERTYMANDATORY = "PROPERTYMANDATORY";
        private const string WEBSITEVALIDATION = "WEBSITEVALIDATION";
        private const string GROUPSAVED = "GROUPSAVED";
        private const string CONTACTADMINONERROR = "ContactAdminOnError";
        private const string GROUPDATECHANGEWARNING = "GROUPDATECHANGEWARNING";
        private const string GROUPPROPERTIESCHANGEWARNING = "GROUPPROPERTIESCHANGEWARNING";
        #endregion

        private const string PENDINGGROUPFORSAVE = "PendingGroupForSave";
        private const string PENDINGGROUPHASSTARTED = "PendingGroupHasStarted";

        private GroupPermissionInfo groupPermission = null;
        private PropertyManager _objPropertyManager = new PropertyManager();
        private Group groupForEdit;
        private List<Property> allProperties;

        private List<Country> Countries
        {
            get => (ViewState[COUNTRY] != null) ? (List<Country>)ViewState[COUNTRY] : new List<Country>();
            set => ViewState[COUNTRY] = value;
        }
        private int GroupEditId
        {
            get => (ViewState[GROUPEDITID] != null) ? (int)ViewState[GROUPEDITID] : (int)0;
            set => ViewState[GROUPEDITID] = value;
        }
        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (groupPermission != null && (groupPermission.GROUPMANAGEMENT || groupPermission.VIEWGROUPMANAGEMENT))
            {
                if (!IsPostBack)
                {
                    BindGroupTypes();
                    BindCountry();
                    BindProperties();
                    BindHosts();
                    HandleEditGroup();
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        private void HandleEditGroup()
        {
            Session["GroupRewardBenefitId"] = null;
            if (Session["GroupMasterId"] != null && Convert.ToInt32(Session["GroupMasterId"]) > 0)
            {
                var groupId = GroupEditId = Convert.ToInt32(Session["GroupMasterId"]);

                groupForEdit = ApiHelper.RestApiAccess.GetGroupById(groupId);
                groupForEdit = CheckGroupEndDate(groupForEdit);
                Session["GroupInfo"] = groupForEdit;
                RestoreControlsState(groupForEdit);

                IEnumerable<GroupBenefit> selectedBenfits = ApiHelper.RestApiAccess.GetGroupOptionBenefits(groupForEdit.GroupMasterID);
                IEnumerable<GroupMasterBenefits> benefits = ApiHelper.RestApiAccess.GetMasterBenefits()?.FindAll(x => x.Active);

                var rewardBenefit = benefits?.FirstOrDefault(b => b.BenefitName.Equals(FixedBenefits.Rewards.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase));
                if (rewardBenefit != null)
                {
                    Session["GroupRewardBenefitId"] = selectedBenfits.Where(b => b.BenefitID == rewardBenefit.BenefitID)?.FirstOrDefault()?.OtherBenefitTypeID;
                }
            }
        }

        private Group CheckGroupEndDate(Group group)
        {
            bool groupExpired = true;
            foreach (var propertyId in group.GroupProperties)
            {
                var propertyCurrentDateTime = TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propertyId);

                if (propertyCurrentDateTime.Date < group.EndDate.Value.Date.AddDays(1))
                {
                    groupExpired = false;
                    break;
                }
            }
            group.GroupExpired = groupExpired;
            return group;
        }

        public bool IsGroupSaved()
        {
            return (Session["GroupMasterId"] != null && Convert.ToInt32(Session["GroupMasterId"]) > 0);
        }
        public bool IsGroupDefinitionChanged()
        {
            bool isChanged = false;
            try
            {
                var group = (Group)Session["GroupInfo"];
                if (group != null)
                {
                    if (!string.Equals(group.GroupName, txtGroupName.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                    || !string.Equals(group.GroupTypeID, ddlGroupType.SelectedValue, StringComparison.OrdinalIgnoreCase)
                    || group.StartDate == null && !string.IsNullOrEmpty(txtGroupStartDate.Text)
                    || group.EndDate == null && !string.IsNullOrEmpty(txtGroupEndDate.Text)
                    || !group.StartDate.Value.Date.ToShortDateString().Equals(txtGroupStartDate.Text)
                    || !group.EndDate.Value.Date.ToShortDateString().Equals(txtGroupEndDate.Text)
                    || (group.GroupAddress != null && !string.IsNullOrEmpty(group.GroupAddress.Address1) && !group.GroupAddress.Address1.Equals(txtAddress1.Text))
                    || (group.GroupAddress != null && string.IsNullOrEmpty(group.GroupAddress.Address1) && !string.IsNullOrEmpty(txtAddress1.Text))
                    || (group.GroupAddress != null && !string.IsNullOrEmpty(group.GroupAddress.Address2) && !group.GroupAddress.Address2.Equals(txtAddress2.Text))
                    || (group.GroupAddress != null && string.IsNullOrEmpty(group.GroupAddress.Address2) && !string.IsNullOrEmpty(txtAddress2.Text))
                    || group.GroupAddress != null && group.GroupAddress.CountryCodeID.HasValue && !group.GroupAddress.CountryCodeID.ToString().Equals(ddlcountry.SelectedValue)
                    || group.GroupAddress != null && !group.GroupAddress.CountryCodeID.HasValue && !string.IsNullOrEmpty(ddlcountry.SelectedItem.Text) && ddlcountry.SelectedIndex != 0
                    || group.GroupAddress != null && group.GroupAddress.StateCodeID.HasValue && !group.GroupAddress.StateCodeID.ToString().Equals(ddlState.SelectedValue)
                    || group.GroupAddress != null && !group.GroupAddress.StateCodeID.HasValue && !string.IsNullOrEmpty(ddlState.SelectedItem.Text) && ddlState.SelectedIndex != 0
                    || group.GroupAddress != null && group.GroupAddress.CityCodeID.HasValue && !group.GroupAddress.CityCodeID.ToString().Equals(ddlCity.SelectedValue)
                    || group.GroupAddress != null && !group.GroupAddress.CityCodeID.HasValue && !string.IsNullOrEmpty(ddlCity.SelectedItem.Text) && ddlCity.SelectedIndex != 0
                    || group.GroupAddress != null && !string.IsNullOrEmpty(group.GroupAddress.ZipCode) && !group.GroupAddress.ZipCode.Equals(txtZip.Text)
                    || group.GroupAddress != null && string.IsNullOrEmpty(group.GroupAddress.ZipCode) && !string.IsNullOrEmpty(txtZip.Text)
                    || group.GroupAttribute != null && !string.IsNullOrEmpty(group.GroupAttribute.Website) && !group.GroupAttribute.Website.Equals(txtWebsite.Text)
                    || group.GroupAttribute != null && !string.IsNullOrEmpty(group.GroupAttribute.Note) && !group.GroupAttribute.Note.Equals(txtNote.Text)
                    || group.GroupAttribute != null && string.IsNullOrEmpty(group.GroupAttribute.Website) && !string.IsNullOrEmpty(txtWebsite.Text)
                    || group.GroupAttribute != null && string.IsNullOrEmpty(group.GroupAttribute.Note) && !string.IsNullOrEmpty(txtNote.Text)
                    || group.GroupAttribute != null && !string.IsNullOrEmpty(group.GroupAttribute.Description) && !group.GroupAttribute.Description.Equals(txtGroupDescription.Text)
                    || group.GroupAttribute != null && string.IsNullOrEmpty(group.GroupAttribute.Description) && !string.IsNullOrEmpty(txtGroupDescription.Text)
                    || !group.Active.Equals(chkActive.Checked)
                    || IsPropertyChanged(group.GroupProperties)
                    || IsHostsChanged(group.GroupHosts))
                    {
                        isChanged = true;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtGroupName.Text.Trim())
                    || !string.Equals("-1", ddlGroupType.SelectedValue, StringComparison.OrdinalIgnoreCase)
                    || !string.IsNullOrEmpty(txtGroupStartDate.Text)
                    | !string.IsNullOrEmpty(txtGroupEndDate.Text)
                    || !string.IsNullOrEmpty(txtAddress1.Text)
                    || !string.IsNullOrEmpty(txtAddress2.Text)
                    || !string.IsNullOrEmpty(ddlcountry.SelectedItem.Text) && ddlcountry.SelectedIndex != 0
                    || !string.IsNullOrEmpty(ddlState.SelectedItem.Text) && ddlState.SelectedIndex != 0
                    || !string.IsNullOrEmpty(ddlCity.SelectedItem.Text) && ddlCity.SelectedIndex != 0
                    || !string.IsNullOrEmpty(txtZip.Text)
                    || !string.IsNullOrEmpty(txtGroupDescription.Text)
                    || !string.IsNullOrEmpty(txtWebsite.Text)
                    || !string.IsNullOrEmpty(txtNote.Text)
                    || !chkActive.Checked
                    || lstPropertiesIncluded.Items.Count > 0
                    || GetHosts().Count > 0)
                    {
                        isChanged = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckFormChanges", "ManageGroupDefinition", ex.ToString());
            }
            return isChanged;
        }

        private bool IsPropertyChanged(List<long> propertyGroups)
        {
            propertyGroups = FilterGroupActiveProperties(propertyGroups);
            var isPropertyChanged = false;
            if (lstPropertiesIncluded.Items.Count != propertyGroups.Count) { isPropertyChanged = true; return isPropertyChanged; }

            var propertyGroupIds = propertyGroups.Select(p => p);
            if (propertyGroupIds != null)
            {
                foreach (ListItem item in lstPropertiesIncluded.Items)
                {
                    long.TryParse(item.Value, out long id);

                    if (!propertyGroupIds.Contains(id))
                    {
                        isPropertyChanged = true;
                        break;
                    }
                }
            }
            return isPropertyChanged;
        }

        private List<long> FilterGroupActiveProperties(List<long> propertyGroupsIds)
        {
            List<long> filterGroupActiveProperties = new List<long>();
            var allProperties = GetAllPropertiesList();
            foreach (var property in allProperties)
            {
                if (propertyGroupsIds.Contains(property.PropertyID))
                {
                    filterGroupActiveProperties.Add(property.PropertyID);
                }
            }
            return filterGroupActiveProperties;
        }

        private bool IsHostsChanged(List<long> hosts)
        {
            List<long> newHosts = GetHosts();
            var isHostChanged = false;
            if (newHosts.Count != hosts.Distinct().ToList().Count) { isHostChanged = true; return isHostChanged; }

            var hostIds = hosts.Select(p => p);
            if (hostIds != null)
            {
                foreach (var id in newHosts)
                {
                    if (!hostIds.Contains(id))
                    {
                        isHostChanged = true;
                        break;
                    }
                }
            }
            return isHostChanged;

        }

        private void RestoreControlsState(Group groupForEdit)
        {
            txtGroupName.Text = groupForEdit.GroupName;
            txtGroupStartDate.Text = groupForEdit.StartDate.Value.Date.ToString();
            txtGroupEndDate.Text = groupForEdit.EndDate.Value.Date.ToString();

            DisableFieldsIfGroupStarted(groupForEdit);

            ddlGroupType.SelectedValue = groupForEdit.GroupTypeID;
            if (groupForEdit.GroupAddress != null)
            {
                txtAddress1.Text = groupForEdit.GroupAddress.Address1;
                txtAddress2.Text = groupForEdit.GroupAddress.Address2;
                if (groupForEdit.GroupAddress.CountryCodeID.HasValue)
                {
                    ddlcountry.SelectedValue = groupForEdit.GroupAddress.CountryCodeID.Value.ToString();
                }
                ddlCountry_SelectedIndexChanged(null, null);
                if (groupForEdit.GroupAddress.StateCodeID.HasValue)
                {
                    ddlState.SelectedValue = groupForEdit.GroupAddress.StateCodeID.Value.ToString();
                }
                else
                {
                    ddlState.SelectedIndex = -1;
                }
                ddlState_SelectedIndexChanged(null, null);
                if (groupForEdit.GroupAddress.CityCodeID.HasValue)
                {
                    ddlCity.SelectedValue = groupForEdit.GroupAddress.CityCodeID.Value.ToString();
                }
                else
                {
                    ddlCity.SelectedIndex = -1;
                }
                txtZip.Text = groupForEdit.GroupAddress.ZipCode;
            }
            if (groupForEdit.GroupAttribute != null)
            {
                txtWebsite.Text = groupForEdit.GroupAttribute.Website;
                txtGroupDescription.Text = groupForEdit.GroupAttribute.Description;
                txtNote.Text = groupForEdit.GroupAttribute.Note;
            }
            chkActive.Checked = groupForEdit.Active.Value;
            SetIncludedProperties(groupForEdit);
            CheckGroupUpdatePermissions();
        }

        private void CheckGroupUpdatePermissions()
        {
            if (groupPermission.VIEWGROUPMANAGEMENT && !groupPermission.GROUPMANAGEMENT)
                btnSave.Enabled = false;
        }

        private void DisableFieldsIfGroupStarted(Group group)
        {
            DateTime currentDefaultPropertyDateTime = GetCurrentDefaultPropertyDateTime();
            if (group.StartDate.Value.Date <= currentDefaultPropertyDateTime.Date)
            {
                txtGroupStartDate.Enabled = false;
                txtGroupEndDate.Enabled = false;
                lstExcludedProperties.Enabled = false;
                lstPropertiesIncluded.Enabled = false;
                btnAddAllProperty.Enabled = false;
                btnRemoveAllProperty.Enabled = false;
                btnAddOneProperty.Enabled = false;
                btnRemoveOneProperty.Enabled = false;
            }
            chkActive.Enabled = !group.Active.Value ? false : groupPermission.DEACTIVATEGROUP;

        }

        private void SetIncludedProperties(Group groupForEdit)
        {
            List<Property> selectedProperties = new List<Property>();
            List<Property> remainingProperties = allProperties;
            foreach (var propertyId in groupForEdit.GroupProperties)
            {
                var matchedProperty = allProperties.Where(p => p.PropertyID == propertyId).FirstOrDefault();
                if (matchedProperty != null)
                {
                    selectedProperties.Add(matchedProperty);
                    remainingProperties.RemoveAll(p => p.PropertyID == propertyId);
                }
            }
            BindListBoxProperties(lstPropertiesIncluded, selectedProperties);
            BindListBoxProperties(lstExcludedProperties, remainingProperties);
            BindHosts();
            SetSelectedHosts(groupForEdit);
        }

        private void SetSelectedHosts(Group groupForEdit)
        {
            if (groupForEdit.GroupHosts != null && groupForEdit.GroupHosts.Count > 0)
            {
                foreach (var hostId in groupForEdit.GroupHosts)
                {
                    if (lstBoxHost.Items.FindByValue(hostId.ToString()) != null)
                        lstBoxHost.Items.FindByValue(hostId.ToString()).Selected = true;
                }
            }
        }

        private void BindGroupTypes()
        {
            try
            {
                IEnumerable<GroupType> groupTypes = ApiHelper.RestApiAccess.GetGroupTypes(new Models.BO.Filter.Group.GroupTypeFilter() { Active = true });
                if (groupTypes != null && groupTypes.Count() > 0)
                {
                    UIUtility.BindDropDown(ddlGroupType, groupTypes, GROUPTYPENAME, GROUPTYPEID);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private void FillStatesNotIncluded(long CountryCodeId)
        {
            try
            {
                if (CountryCodeId > 0)
                {
                    List<State> states = ApiHelper.RestApiAccess.GetAllStatesByCountryId(CountryCodeId);
                    if (states != null && states.Count > 0)
                    {
                        UIUtility.BindDropDown(ddlState, states, STATE_CODE_DESC, STATE_CODE_ID);
                    }
                    else
                    {
                        UIUtility.BindDropDown(ddlState, new List<State>(), STATE_CODE_DESC, STATE_CODE_ID);
                    }
                }
                else
                {
                    UIUtility.BindDropDown(ddlState, new List<State>(), STATE_CODE_DESC, STATE_CODE_ID);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }
        private long GetCountryCodeMasterId(long CountryCodeId)
        {
            long selectedCountryCodeMasterID = 0;
            var Country = Countries.Where(x => x.CountryCodeId == CountryCodeId).FirstOrDefault();
            if (Country != null)
                selectedCountryCodeMasterID = Country.CountryCodeMasterID;
            return selectedCountryCodeMasterID;
        }
        private void BindCountry()
        {
            try
            {
                var countries = ApiHelper.RestApiAccess.GetAllCountry();
                Countries = countries;
                if (countries != null && countries.Count > 0)
                {
                    UIUtility.BindDropDown(ddlcountry, countries, GlobalConstants.COUNTRY_NAME, COUNTRY_CODE_ID);
                }
                UIUtility.BindDropDown(ddlState, new List<State>(), STATE_CODE_DESC, STATE_CODE_ID);
                UIUtility.BindDropDown(ddlCity, new List<City>(), CITY_CODE_DESC, CITY_CODE_ID);

            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }
        protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ddlState.Items.Clear();
                ddlCity.Items.Clear();
                FillStatesNotIncluded(GetCountryCodeMasterId(Convert.ToInt64(ddlcountry.SelectedValue)));
                UIUtility.BindDropDown(ddlCity, new List<City>(), CITY_CODE_DESC, CITY_CODE_ID);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }
        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ddlCity.Items.Clear();
                var states = new List<long>();
                bool isValidStateId = Int64.TryParse(ddlState.SelectedValue, out long stateId);
                if (isValidStateId && stateId >= 0)
                {
                    states.Add(Convert.ToInt64(ddlState.SelectedValue));
                    FillCityNotIncluded(states);
                }
                else
                {
                    UIUtility.BindDropDown(ddlCity, new List<City>(), CITY_CODE_DESC, CITY_CODE_ID);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private void FillCityNotIncluded(List<long> selectedStateCodeIds)
        {
            try
            {
                if (selectedStateCodeIds.Count > 0)
                {
                    string jsonSelectedStateCodeIds = JsonConvert.SerializeObject(selectedStateCodeIds);
                    List<City> cities = ApiHelper.RestApiAccess.GetAllCitiesByStatesCodeIds(jsonSelectedStateCodeIds);
                    if (cities != null && cities.Count > 0)
                    {
                        UIUtility.BindDropDown(ddlCity, cities.Where(p => !string.IsNullOrEmpty(p.CityCodeDesc)).OrderBy(p => p.CityCodeDesc), CITY_CODE_DESC, CITY_CODE_ID);
                    }
                    else
                    {
                        UIUtility.BindDropDown(ddlCity, new List<City>(), CITY_CODE_DESC, CITY_CODE_ID);
                    }
                }
                else
                {
                    UIUtility.BindDropDown(ddlCity, new List<City>(), CITY_CODE_DESC, CITY_CODE_ID);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }
        protected void btnAddOneProperty_Command(object sender, CommandEventArgs e)
        {
            for (int i = lstExcludedProperties.Items.Count - 1; i >= 0; i--)
            {
                if (lstExcludedProperties.Items[i].Selected)
                {
                    lstPropertiesIncluded.Items.Add(lstExcludedProperties.Items[i]);
                    lstPropertiesIncluded.ClearSelection();
                    lstExcludedProperties.Items.Remove(lstExcludedProperties.Items[i]);
                    ClearSearchText();
                }
            }
            BindHosts();
        }

        protected void btnAddAllProperty_Command(object sender, CommandEventArgs e)
        {
            while (lstExcludedProperties.Items.Count != 0)
            {
                for (int i = 0; i < lstExcludedProperties.Items.Count; i++)
                {
                    lstPropertiesIncluded.Items.Add(lstExcludedProperties.Items[i]);
                    lstExcludedProperties.Items.Remove(lstExcludedProperties.Items[i]);
                }
            }
            lstPropertiesIncluded.ClearSelection();
            ClearSearchText();
            BindHosts();
        }

        protected void btnRemoveAllProperty_Command(object sender, CommandEventArgs e)
        {
            while (lstPropertiesIncluded.Items.Count != 0)
            {
                for (int i = 0; i < lstPropertiesIncluded.Items.Count; i++)
                {
                    lstExcludedProperties.Items.Add(lstPropertiesIncluded.Items[i]);
                    lstPropertiesIncluded.Items.Remove(lstPropertiesIncluded.Items[i]);
                }
            }
            ClearSearchText();
            BindHosts();
        }

        protected void btnRemoveOneProperty_Command(object sender, CommandEventArgs e)
        {
            for (int i = lstPropertiesIncluded.Items.Count - 1; i >= 0; i--)
            {
                if (lstPropertiesIncluded.Items[i].Selected)
                {
                    ListItem item = lstPropertiesIncluded.Items[i];
                    lstExcludedProperties.Items.Add(item);
                    lstExcludedProperties.ClearSelection();
                    lstPropertiesIncluded.Items.Remove(item);
                }
            }
            ClearSearchText();
            BindHosts();
        }
        private void ClearSearchText()
        {
            txtExcludedProperties.Text = string.Empty;
            txtIncludedProperties.Text = string.Empty;
            lblMessage.Text = string.Empty;
        }
        private void BindProperties()
        {
            try
            {
                allProperties = new List<Property>();
                var objConfigurationPropertyManager = new ConfigurationPropertyManager();
                var sbPropertyList = (StringBuilder)Session["LoginProperties"];
                DataSet dsProperty = new DataSet();
                dsProperty = objConfigurationPropertyManager.getConfigurationProperty(sbPropertyList.ToString(), false);
                if (dsProperty != null && dsProperty.Tables[0] != null && dsProperty.Tables[0].Rows.Count > 0)
                {
                    DataTable table = dsProperty.Tables[0];
                    allProperties = ConversionHelper.ConvertDataTableToList<Property>(table);
                    BindListBoxProperties(lstExcludedProperties, allProperties);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<Property> GetAllPropertiesList()
        {
            var allProperties = new List<Property>();
            DataSet ds = _objPropertyManager.GetAllProperty(0);
            if (ds != null && ds.Tables[0] != null)
            {
                DataTable table = ds.Tables[0];
                allProperties = ConversionHelper.ConvertDataTableToList<Property>(table);
            }
            return allProperties;
        }

        private void BindListBoxProperties(ListBox listBox, List<Property> properties)
        {
            listBox.DataSource = properties?.OrderBy(p => p.PropertyName);
            listBox.DataValueField = "PropertyID";
            listBox.DataTextField = "PropertyName";
            listBox.DataBind();
        }

        private void BindHosts()
        {
            try
            {
                lstBoxHost.Items.Clear();
                var propertyIds = GetSelectedPropertyIds();
                if (propertyIds.Count() > 0)
                {
                    IEnumerable<Host> hosts = ApiHelper.RestApiAccess.GetHostByPropertyId(propertyIds);

                    if (hosts != null && hosts.Count() > 0)
                    {
                        lstBoxHost.DataSource = hosts;
                        lstBoxHost.DataTextField = HOSTNAME;
                        lstBoxHost.DataValueField = HOSTID;
                        lstBoxHost.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private IEnumerable<long> GetSelectedPropertyIds()
        {
            List<long> propertyIds = new List<long>();
            for (int i = lstPropertiesIncluded.Items.Count - 1; i >= 0; i--)
            {
                Int64.TryParse(lstPropertiesIncluded.Items[i].Value.ToString(), out long propertyId);
                propertyIds.Add(propertyId);
            }
            return propertyIds;
        }

        private void ShowValidationModal(string message)
        {
            lblValidationMessage.Text = message;
            upValidationModal.Update();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowValidationModal", "ShowValidationModal();", true);
        }

        private bool ValidateForm()
        {
            lblMessageGroup.ForeColor = System.Drawing.Color.Red;
            if (string.IsNullOrWhiteSpace(txtGroupName.Text))
            {
                lblMessageGroup.Text = Localize(MANDATORYGROUPNAME);
                return false;
            }
            if (ddlGroupType.SelectedIndex == 0)
            {
                lblMessageGroup.Text = Localize(MANDATORYGROUPTYPE);
                return false;
            }

            var groupStartDate = txtGroupStartDate.Text;
            var groupEndDate = txtGroupEndDate.Text;
            var dateValidationMessage = ValidateDates(groupStartDate, groupEndDate);

            if (!string.IsNullOrWhiteSpace(dateValidationMessage))
            {
                lblMessageGroup.Text = Localize(dateValidationMessage);
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txtWebsite.Text) && !Regex.Match(txtWebsite.Text, WEBSITE_REGEX).Success)
            {
                lblMessageGroup.Text = Localize(WEBSITEVALIDATION);
                return false;
            }
            if (lstPropertiesIncluded.Items.Count == 0)
            {
                lblMessageGroup.Text = Localize(PROPERTYMANDATORY);
                return false;
            }

            return true;
        }

        private string ValidateDates(string groupStartDate, string groupEndDate)
        {
            if (txtGroupStartDate.Enabled)
            {
                if (string.IsNullOrWhiteSpace(groupStartDate))
                    return MANDATORYSTARTDATE;
                if (string.IsNullOrWhiteSpace(groupEndDate))
                    return MANDATORYENDDATE;
                if (!DateTime.TryParse(groupStartDate, out DateTime startDate))
                    return INVALIDSTARTDATE;
                if (!DateTime.TryParse(groupEndDate, out DateTime endDate))
                    return INVALIDENDDATE;
                DateTime currentPropertyDateTime = GetCurrentDefaultPropertyDateTime();

                if (currentPropertyDateTime.Date > startDate.Date)
                    return PASTSTARTDATE;
                if (currentPropertyDateTime.Date > endDate.Date)
                    return PASTENDDATE;
                if (startDate.Date > endDate.Date)
                    return DATEVALIDATIONERROR;
            }
            return String.Empty;
        }

        private DateTime GetCurrentDefaultPropertyDateTime()
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);
            var currentPropertyDateTime = TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propID);
            return currentPropertyDateTime;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool hasGroupStarted = false;
            var oldGroup = (Group)Session["GroupInfo"];
            if (ValidateForm())
            {
                lblMessageGroup.Text = String.Empty;

                Group groupForCreation = new Group();
                if (GroupEditId > 0)
                {
                    groupForCreation.GroupMasterID = GroupEditId;
                    groupForCreation.UpdatedDTO = new DateTimeOffset(GetCurrentDefaultPropertyDateTime());
                    groupForCreation.UpdatedBy = SessionUserId;

                    DateTime dtMinPropertyStartDate = DateTime.MaxValue;
                    foreach (var propertyId in GetSelectedPropertyIds().ToList())
                    {
                        DateTime propertyDateTime = TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propertyId);
                        if (dtMinPropertyStartDate > propertyDateTime)
                        {
                            dtMinPropertyStartDate = propertyDateTime;
                        }
                    }
                    if (dtMinPropertyStartDate != DateTime.MaxValue && dtMinPropertyStartDate.Date >= ConvertToDateTime(txtGroupStartDate.Text))
                    {
                        hasGroupStarted = true;
                    }
                }
                else
                {
                    groupForCreation.CreatedDTO = new DateTimeOffset(GetCurrentDefaultPropertyDateTime());
                    groupForCreation.CreatedBy = SessionUserId;
                }

                groupForCreation.GroupName = txtGroupName.Text.Trim();
                groupForCreation.GroupTypeID = ddlGroupType.SelectedItem.Value;
                groupForCreation.GroupAddress = new Models.BO.MasterData.Address();
                groupForCreation.GroupAddress.Address1 = string.IsNullOrWhiteSpace(txtAddress1.Text) ? null : txtAddress1.Text;
                groupForCreation.GroupAddress.Address2 = string.IsNullOrWhiteSpace(txtAddress2.Text) ? null : txtAddress2.Text;
                groupForCreation.GroupAddress.CountryCodeID = GetDdlSelectedValue(ddlcountry);
                groupForCreation.GroupAddress.StateCodeID = GetDdlSelectedValue(ddlState);
                groupForCreation.GroupAddress.CityCodeID = GetDdlSelectedValue(ddlCity);
                groupForCreation.GroupAddress.ZipCode = string.IsNullOrWhiteSpace(txtZip.Text) ? null : txtZip.Text;
                groupForCreation.Active = chkActive.Checked;
                groupForCreation.GroupHosts = GetHosts();
                groupForCreation.GroupProperties = GetSelectedPropertyIds().ToList();
                groupForCreation.StartDate = ConvertToDateTime(txtGroupStartDate.Text);
                groupForCreation.EndDate = !chkActive.Checked && hasGroupStarted ? GetCurrentDefaultPropertyDateTime() : ConvertToDateTime(txtGroupEndDate.Text);

                GroupAttribute groupAttribute = new GroupAttribute();
                groupAttribute.Note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text;
                groupAttribute.Website = string.IsNullOrWhiteSpace(txtWebsite.Text) ? null : txtWebsite.Text;
                groupAttribute.Description = string.IsNullOrWhiteSpace(txtGroupDescription.Text) ? null : txtGroupDescription.Text;
                groupAttribute.Status = chkActive.Checked ? "Active" : "Deactivate";
                groupForCreation.GroupAttribute = groupAttribute;
                groupForCreation.InterfaceID = InterfacesEnum.OasisLoyaltyWeb;

                try
                {
                    bool startDateChanged = oldGroup.StartDate.HasValue && groupForCreation.StartDate.HasValue
                                               && oldGroup.StartDate.Value.Date != groupForCreation.StartDate.Value.Date;
                    bool endDateChanged = oldGroup.EndDate.HasValue && groupForCreation.EndDate.HasValue
                                          && oldGroup.EndDate.Value.Date != groupForCreation.EndDate.Value.Date;

                    bool propertiesChanged = oldGroup.GroupProperties != null && groupForCreation.GroupProperties != null
                                                && !oldGroup.GroupProperties.OrderBy(p => p).SequenceEqual(groupForCreation.GroupProperties.OrderBy(p => p));

                    if ((oldGroup != null && !hasGroupStarted) || (oldGroup != null && hasGroupStarted && (startDateChanged || endDateChanged || propertiesChanged)))
                    {                        
                        if (startDateChanged || endDateChanged)
                        {
                            Session[PENDINGGROUPFORSAVE] = groupForCreation;
                            Session[PENDINGGROUPHASSTARTED] = hasGroupStarted;
                            ShowValidationModal(Localize(GROUPDATECHANGEWARNING));
                            return;
                        }
                       
                        if (propertiesChanged)
                        {
                            Session[PENDINGGROUPFORSAVE] = groupForCreation;
                            Session[PENDINGGROUPHASSTARTED] = hasGroupStarted;
                            ShowValidationModal(Localize(GROUPPROPERTIESCHANGEWARNING));
                            return;
                        }
                    }

                    SaveGroup(groupForCreation, hasGroupStarted);
                }
                catch (Exception ex)
                {
                    LoggingManager.WriteError(ex.ToString());
                    bool errorParsedSuccessfully = false;
                    ErrorModel errorModel = null;
                    try
                    {
                        errorParsedSuccessfully = WebAppPageHelper.TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                    }
                    catch (Exception parsingException)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, parsingException.ToString());
                    }
                    if (errorParsedSuccessfully && errorModel != null && !string.IsNullOrWhiteSpace(errorModel.ErrorCode)
                                                                      && errorModel.ErrorCode.Equals(((int)ErrorMessageEnum.GroupAlreadyExist).ToString()))
                    {
                        lblMessageGroup.Text = Localize(GROUPNAMEVALIDATION);
                    }
                    else
                    {
                        lblMessageGroup.Text = Globalize(CONTACTADMINONERROR);
                    }
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {            
            Response.Redirect("ManageGroupDefinition.aspx");
        }


        private long? GetDdlSelectedValue(DropDownList dropDownList)
        {
            if (dropDownList.SelectedIndex <= 0)
                return null;
            return Convert.ToInt64(dropDownList.SelectedItem.Value);
        }

        private List<long> GetHosts()
        {
            List<long> hosts = new List<long>();
            foreach (ListItem item in lstBoxHost.Items)
            {
                if (item.Selected)
                {
                    hosts.Add(Convert.ToInt64(item.Value));
                }
            }
            return hosts;
        }

        private DateTime? ConvertToDateTime(string textDate)
        {
            DateTime.TryParse(textDate, out DateTime dateTime);
            return dateTime;
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            var groupForCreation = (Group)Session[PENDINGGROUPFORSAVE];
            bool hasGroupStarted = Session[PENDINGGROUPHASSTARTED] != null && (bool)Session[PENDINGGROUPHASSTARTED];
            if (groupForCreation != null)
            {
                Session[PENDINGGROUPFORSAVE] = null;
                Session[PENDINGGROUPHASSTARTED] = null;
                try
                {
                    SaveGroup(groupForCreation, hasGroupStarted);
                    upValidationModal.Update();
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "HideValidationModal", "HideValidationModal();", true);
                }
                catch (Exception ex)
                {
                    LoggingManager.WriteError(ex.ToString());
                    bool errorParsedSuccessfully = false;
                    ErrorModel errorModel = null;
                    try
                    {
                        errorParsedSuccessfully = WebAppPageHelper.TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                    }
                    catch (Exception parsingException)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, parsingException.ToString());
                    }
                    if (errorParsedSuccessfully && errorModel != null && !string.IsNullOrWhiteSpace(errorModel.ErrorCode)
                                                                      && errorModel.ErrorCode.Equals(((int)ErrorMessageEnum.GroupAlreadyExist).ToString()))
                    {
                        lblMessageGroup.Text = Localize(GROUPNAMEVALIDATION);
                    }
                    else
                    {
                        lblMessageGroup.Text = Globalize(CONTACTADMINONERROR);
                    }
                }
            }
        }

        private void SaveGroup(Group groupForCreation, bool hasGroupStarted)
        {
            var res = ApiHelper.RestApiAccess.CreateOrUpdateGroup(groupForCreation);
            lblMessageGroup.ForeColor = System.Drawing.Color.Green;
            lblMessageGroup.Text = Localize(GROUPSAVED);

            groupForCreation.GroupMasterID = Convert.ToInt32(res);
            Session["GroupMasterId"] = groupForCreation.GroupMasterID;
            GroupEditId = groupForCreation.GroupMasterID;
            groupForCreation = CheckGroupEndDate(groupForCreation);
            Session["GroupInfo"] = groupForCreation;

            if (!chkActive.Checked && hasGroupStarted)
            {
                txtGroupEndDate.Text = groupForCreation.EndDate.Value.Date.ToString();
                //Remove Group Benefits
                GroupBenefitsAssignmentRemovalRequest benefitsAssignmentRequest = new GroupBenefitsAssignmentRemovalRequest();
                benefitsAssignmentRequest.PropertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
                benefitsAssignmentRequest.CurrentDate = GetCurrentDefaultPropertyDateTime();
                benefitsAssignmentRequest.UserID = (int)ApiHelper.SessionUserId;
                benefitsAssignmentRequest.GroupMasterID = groupForCreation.GroupMasterID;
                benefitsAssignmentRequest.RemoveGroupBenefits = true;
                ApiHelper.RestApiAccess.PostPublisherMessage(benefitsAssignmentRequest, GroupBenefits, MessageType.GroupBenefits);
                //Expiration process
                ExpireGroupTransactionsRequestMessage groupTransactionsRequestMessage = new ExpireGroupTransactionsRequestMessage();
                groupTransactionsRequestMessage.UserId = (int)ApiHelper.SessionUserId;
                ApiHelper.RestApiAccess.PostPublisherMessage(groupTransactionsRequestMessage, BusConstant.RoutingKey.TransactionAdjustments, MessageType.ExpireGroupTransactions);
            }
        }
    }
}