using Ati.Buckets.Models.BO.TripConfiguration.TripCriteria;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using ClosedXML.Excel;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.BO.Host;
using Group = ATI.Loyalty.Models.BO.Group.Group;
using System.Runtime.Serialization.Json;
using Ati.Buckets.Models.Enums;
using System.Reflection;
using Api.ResponseModel;
using ATI.Loyalty.WebApp.Utils;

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
        #endregion

        private GroupPermissionInfo groupPermission = null;
        private PropertyManager _objPropertyManager = new PropertyManager();
       
        private List<Country> Countries
        {
            get => (ViewState[COUNTRY] != null) ? (List<Country>)ViewState[COUNTRY] : new List<Country>();
            set => ViewState[COUNTRY] = value;
        }      
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (groupPermission != null && groupPermission.GROUPMANAGEMENT)
            {
                if (!IsPostBack)
                {
                    BindGroupTypes();
                    BindCountry();
                    BindProperties();
                    BindHosts();
                }
            }
            else
            {
                Response.Redirect("Error.aspx");
            }
        }

        private void BindGroupTypes()
        {
            try
            {
                IEnumerable<GroupType> groupTypes = ApiHelper.RestApiAccess.GetGroupTypes(new Models.BO.Filter.Group.GroupTypeFilter());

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
                states.Add(Convert.ToInt64(ddlState.SelectedValue));
                FillCityNotIncluded(states);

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
                DataSet ds = _objPropertyManager.GetAllProperty(0);
                if (ds != null && ds.Tables[0] != null)
                {
                    DataTable table = ds.Tables[0];
                    table.DefaultView.Sort = "PropertyName";
                    table = table.DefaultView.ToTable();
                    lstExcludedProperties.DataSource = ds.Tables[0];
                    lstExcludedProperties.DataValueField = "PropertyID";
                    lstExcludedProperties.DataTextField = "PropertyName";
                    lstExcludedProperties.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindProperties", "ManageGroupDefinition", ex.Message);
            }
        }
        private void BindHosts()
        {
            try
            {
                lstBoxHost.Items.Clear();
                var propertyIds=GetSelectedPropertyIds();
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
            List<long> propertyIds= new List<long>();
            for (int i = lstPropertiesIncluded.Items.Count - 1; i >= 0; i--)
            {
                Int64.TryParse(lstPropertiesIncluded.Items[i].Value.ToString(), out long propertyId);
                propertyIds.Add(propertyId);
            }
            return propertyIds;
        }

        private bool ValidateForm()
        {
            lblMessageGroup.ForeColor = System.Drawing.Color.Red;
            if(string.IsNullOrWhiteSpace(txtGroupName.Text))
            {
                lblMessageGroup.Text = Localize(MANDATORYGROUPNAME);
                return false;
            }
            if(ddlGroupType.SelectedIndex == 0)
            {
                lblMessageGroup.Text = Localize(MANDATORYGROUPTYPE);
                return false;
            }        

            var groupStartDate = txtGroupStartDate.Text;
            var groupEndDate = txtGroupEndDate.Text;
            var dateValidationMessage=ValidateDates(groupStartDate, groupEndDate);

            if (!string.IsNullOrWhiteSpace(dateValidationMessage))
            {
                lblMessageGroup.Text = Localize(dateValidationMessage);
                return false;
            }
            if(!string.IsNullOrWhiteSpace(txtWebsite.Text) && !Regex.Match(txtWebsite.Text, WEBSITE_REGEX).Success)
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
            if (string.IsNullOrWhiteSpace(groupStartDate))
                return MANDATORYSTARTDATE;
            if (string.IsNullOrWhiteSpace(groupEndDate))
                return MANDATORYENDDATE;
            if (!DateTime.TryParse(groupStartDate, out DateTime startDate))
                return INVALIDSTARTDATE;
            if (!DateTime.TryParse(groupEndDate, out DateTime endDate))
                return INVALIDENDDATE;

            long propID = Convert.ToInt64(Session["DefaultProp"]);
            var currentPropertyDateTime= TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propID);

            if (currentPropertyDateTime.Date > startDate.Date)
                return PASTSTARTDATE;
            if (currentPropertyDateTime.Date > endDate.Date)
                return PASTENDDATE;
            if (startDate.Date > endDate.Date)
                return DATEVALIDATIONERROR;

            return String.Empty;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {           
            if (ValidateForm())
            {
                lblMessageGroup.Text = String.Empty;

                Group groupForCreation = new Group();
                
                groupForCreation.GroupName = txtGroupName.Text;
                groupForCreation.GroupTypeID= ddlGroupType.SelectedItem.Value;
                groupForCreation.GroupAddress = new Models.BO.MasterData.Address();
                groupForCreation.GroupAddress.Address1= string.IsNullOrWhiteSpace(txtAddress1.Text)?null: txtAddress1.Text;
                groupForCreation.GroupAddress.Address2= string.IsNullOrWhiteSpace(txtAddress2.Text) ? null : txtAddress2.Text;
                groupForCreation.GroupAddress.CountryCodeID = GetDdlSelectedValue(ddlcountry);
                groupForCreation.GroupAddress.StateCodeID = GetDdlSelectedValue(ddlState);
                groupForCreation.GroupAddress.CityCodeID = GetDdlSelectedValue(ddlCity);
                groupForCreation.GroupAddress.ZipCodeID = string.IsNullOrWhiteSpace(txtZip.Text) ? null : txtZip.Text;
                groupForCreation.Active= chkActive.Checked;
                groupForCreation.GroupHosts = GetHosts();
                groupForCreation.GroupProperties = GetSelectedPropertyIds().ToList();
                groupForCreation.StartDate = ConvertToDateTime(txtGroupStartDate.Text);
                groupForCreation.EndDate = ConvertToDateTime(txtGroupEndDate.Text);

                GroupAttribute groupAttribute = new GroupAttribute();
                groupAttribute.Note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text;
                groupAttribute.Website = string.IsNullOrWhiteSpace(txtWebsite.Text) ? null : txtWebsite.Text;
                groupAttribute.RewardCode = string.IsNullOrWhiteSpace(txtRewardCode.Text) ? null : txtRewardCode.Text;

                groupForCreation.GroupAttribute = groupAttribute;

                try
                {
                    var res = ApiHelper.RestApiAccess.CreateOrUpdateGroup(groupForCreation);
                    lblMessageGroup.ForeColor = System.Drawing.Color.Green;
                    lblMessageGroup.Text = Localize(GROUPSAVED);
                }
                catch(Exception ex)
                {
                    LoggingManager.WriteError(ex.ToString());
                    bool errorParsedSuccessfully=false;
                    ErrorModel errorModel = null;
                    try
                    {
                        errorParsedSuccessfully = WebAppPageHelper.TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                    }
                    catch (Exception parsingException)
                    {                        
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, parsingException.ToString());
                    }
                    if (errorParsedSuccessfully && errorModel != null && errorModel.ErrorCode.Equals(((int)ErrorMessageEnum.GroupAlreadyExist).ToString()))
                    {
                        lblMessageGroup.Text = Localize(GROUPNAMEVALIDATION);
                    }                                   
                }
            }
        }        
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControls();
            lstExcludedProperties.Items.Clear();
            BindProperties();
            lblMessageGroup.Text=String.Empty;
        }

        private void ResetControls()
        {
            EmptyTextBox(txtGroupName);
            EmptyTextBox(txtGroupStartDate);
            EmptyTextBox(txtGroupEndDate);
            EmptyTextBox(txtAddress1);
            EmptyTextBox(txtAddress2);
            EmptyTextBox(txtZip);
            EmptyTextBox(txtWebsite);
            EmptyTextBox(txtRewardCode);
            EmptyTextBox(txtNote);
            ResetDropDownSelection(ddlGroupType);            
            ResetDropDownSelection(ddlcountry);            
            ResetDropDownSelection(ddlState);            
            ResetDropDownSelection(ddlCity);
            EmptyDropDownList(ddlState);
            EmptyDropDownList(ddlCity);
            ResetListBox(lstBoxHost);
            ResetListBox(lstPropertiesIncluded);            

        }

        private void EmptyDropDownList(DropDownList dropDownList)
        {
            dropDownList.Items.Clear();
        }

        private void ResetListBox(ListBox listBox)
        {
            listBox.Items.Clear();
        }

        private void ResetDropDownSelection(DropDownList dropDownList)
        {
            if (dropDownList != null && dropDownList.Items.Count > 0)
            {
                dropDownList.SelectedIndex = 0;
            }
        }

        private void EmptyTextBox(TextBox txtGroupName)
        {
            txtGroupName.Text = string.Empty;
        }

        private long? GetDdlSelectedValue(DropDownList dropDownList)
        {
            if (dropDownList.SelectedIndex <=0)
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

        private DateTimeOffset? ConvertToDateTime(string textDate)
        {
            DateTime.TryParse(textDate, out DateTime dateTime);            
            return dateTime;
        }
    }
}