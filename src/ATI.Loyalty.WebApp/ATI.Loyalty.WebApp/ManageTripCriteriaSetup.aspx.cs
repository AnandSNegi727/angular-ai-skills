using ATI.Loyalty.WebApp.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TripsModelsRef = Ati.Buckets.Models.BO.TripConfiguration.TripCriteria;
using CommonSharedRef = ATI.Loyalty.Common.Shared;
using Ati.Buckets.Models.BO.TripConfiguration.TripCriteria;
using Ati.Buckets.Models.BO.TripConfiguration;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp;
using System.Drawing;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.CommonBase;
using Newtonsoft.Json;
using ATI.Loyalty.WebApp.App_Constants;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageTripCriteriaSetup : BasePage
    {
        #region Variable, Properties and View State
        private GroupPermissionInfo groupPermission = null;
        enum ActiveFilter { Active, Inactive, All }
        public enum ListBoxOperationType
        {
            AddOne,
            AddAll,
            RemoveOne,
            RemoveAll
        }

        public List<City> cities
        {
            get
            {
                return ViewState[CITIES] != null ? (List<City>)ViewState[CITIES] : new List<City>();
            }
            set
            {
                ViewState[CITIES] = value;
            }
        }

        private List<Country> Countries
        {
            get => (ViewState[COUNTRY] != null) ? (List<Country>)ViewState[COUNTRY] : new List<Country>();
            set => ViewState[COUNTRY] = value;
        }      

        public long SelectedTripId { get; set; }

        private bool IsCreateMode = false;

        private const string COUNTRY = "Country";
        private const string COUNTRY_CODE_ID = "CountryCodeID";
        private const string STATE = "State";
        private const string CITIES = "Cities";
        private const string STATE_CODE_DESC = "StateCodeDesc";
        private const string STATE_CODE_ID = "StateCodeID";
        private const string CITY_CODE_ID = "CityCodeID";
        private const string CITY_CODE_DESC = "CityCodeDesc";
        private const string TITLE = "title";
        private const string COUNTRY_UNITED_STATES = "United States";
        #endregion

        #region Page Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (groupPermission != null && groupPermission.MANAGETRIPDEFINITION)
            {
                if (!IsPostBack)
                {
                    if (Request.QueryString["trpId"] != null
                    && long.TryParse(Request.QueryString["trpId"], out long tripId))
                    {
                        SelectedTripId = tripId;
                    }   
                    
                    if(Request.QueryString[AppConstants.IS_CREATE_MODE] != null
                    && bool.TryParse(Request.QueryString[AppConstants.IS_CREATE_MODE], out IsCreateMode))

                    SearchTrips();
                    BindCountry();                    
                    lstTrips.SelectedValue = SelectedTripId.ToString();
                    lstTrips_SelectedIndexChanged(null, null);
                }
            }
            else
            {
                Response.Redirect("Error.aspx");
            }
        }

        #endregion

        #region Enable Disable control

        private void DisableControls()
        {
            SetControl(false);
        }

        private void ResetControls()
        {
            btnSave.Visible = true;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;          

            SetControl(true);
        }

        private void SetControl(bool Enabled)
        {
            txtTripCriteriaTripType.Text = string.Empty;
            txtTripCriteriaTripName.Text = string.Empty;
            txtTripCriteriaTripDescription.Text = string.Empty;
            lblTripCriteriaErrorMessage.Text = string.Empty;
            txtFilter.Text = string.Empty;

            ddlcountry.Enabled = Enabled;
            ddlcountry.SelectedIndex = -1;

            SetControlStatePanel(Enabled);
            SetControlCityPanel(Enabled);
        }

        private void SetControlStatePanel(bool Enabled)
        {
            txtStateIncluded.Enabled = Enabled;
            txtStateIncluded.Text = string.Empty;
            lstStateIncluded.Enabled = Enabled;

            txtStateNotIncluded.Enabled = Enabled;
            txtStateNotIncluded.Text = string.Empty;
            lstStateNotIncluded.Enabled = Enabled;

            lstStateIncluded.Items.Clear();
            lstStateIncluded.DataSource = null;
            lstStateIncluded.DataBind();

            lstStateNotIncluded.Items.Clear();
            lstStateNotIncluded.DataSource = null;
            lstStateNotIncluded.DataBind();
        }

        private void SetControlCityPanel(bool Enabled)
        {
            EnableDisableCityContol(Enabled);
            ClearCityListData();
        }

        private void EnableDisableCityContol(bool Enabled)
        {
            txtCityIncluded.Text = string.Empty;
            txtCityIncluded.Enabled = Enabled;
            lstCityIncluded.Enabled = Enabled;

            txtCityNotIncluded.Text = string.Empty;
            txtCityNotIncluded.Enabled = Enabled;
            lstCityNotIncluded.Enabled = Enabled;
        }

        private void ClearCityListData()
        {
            lstCityIncluded.Items.Clear();
            lstCityIncluded.DataSource = null;
            lstCityIncluded.DataBind();

            lstCityNotIncluded.Items.Clear();
            lstCityNotIncluded.DataSource = null;
            lstCityNotIncluded.DataBind();
        }

        private void SetDefaultCountry()
        {
            try
            {
                if(ddlcountry.Items != null && IsCreateMode)
                {
                    foreach (ListItem item in ddlcountry.Items)
                    {
                        if (item.Text.Equals(COUNTRY_UNITED_STATES, StringComparison.CurrentCultureIgnoreCase))
                        {
                            ddlcountry.SelectedValue = item.Value;
                            FillStatesNotIncluded(GetCountryCodeMasterId(Convert.ToInt64(item.Value)));
                            break;
                        }
                    }
                }     
                else
                {
                    ddlcountry.SelectedIndex = -1;
                    ddlcountry_SelectedIndexChanged(null, null);
                }
            }
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }


        #endregion

        #region Page events, inforamation loading and binding

        private void BindCountry()
        {
            try
            {
                var countries = ApiHelper.RestApiAccess.GetAllCountry();
                Countries = countries;
                if (countries != null && countries.Count > 0)
                {
                    UIUtility.BindDropDown(ddlcountry, countries, GlobalConstants.COUNTRY_NAME, COUNTRY_CODE_ID, Globalize("All"));                    
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private void SearchTrips()
        {
            try
            {
                List<TripDefinition> tripDefinitions = new List<TripDefinition>();
                List<TripDefinition> trips = ApiHelper.RestApiAccess.GetAllTrips();
                if (txtFilter.Text != "") trips = trips.FindAll(x => x.Name.ToLower().Contains(txtFilter.Text.ToLower()));
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text.ToString()))
                {
                    case ActiveFilter.Active:
                        trips = trips.FindAll(x => x.Active);
                        break;
                    case ActiveFilter.Inactive:
                        trips = trips.FindAll(x => !x.Active);
                        break;
                    case ActiveFilter.All:
                        break;
                }

                if (trips != null && trips.Count > 0)
                {
                    foreach (var trip in trips)
                    {
                        trip.Name = trip.Active ? $"{trip.Name} ({trip.SortOrder})" : trip.Name;
                        tripDefinitions.Add(trip);
                    }
                }

                UIUtility.BindListBox(lstTrips, tripDefinitions.OrderBy(t => t.SortOrder), CommonSharedRef.GlobalConstants.NAME, CommonSharedRef.GlobalConstants.ID);
                UIUtility.AddTooltipOnListboxItems(lstTrips);
                
            }
            catch (Exception ex)
            {
                CommonSharedRef.LoggingManager.WriteError(ex.ToString());
            }                       
        }        

        protected void lstTrips_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if(sender != null)
                   IsCreateMode = false;
                //Reset All the Controls
                ResetControls();
                SetDefaultCountry();
                SetControlCityPanel(false);
                UIUtility.AddTooltipOnListboxItems(lstTrips);                
                //Get the Selected Trip Details
                long selectedTripID = 0;
                if (!string.IsNullOrEmpty(lstTrips.SelectedValue))
                {
                    selectedTripID = Convert.ToInt64(lstTrips.SelectedValue);
                }                         
                if(selectedTripID > 0)
                {
                    TripCriteria tripDetails = ApiHelper.RestApiAccess.GetTripCriteriaById(selectedTripID);
                    if (tripDetails != null)
                    {
                        txtTripCriteriaTripName.Text = tripDetails.TripDefinitionName;
                        txtTripCriteriaTripName.ToolTip = tripDetails.TripDefinitionName;
                        txtTripCriteriaTripType.Text = tripDetails.TripTypeName;
                        txtTripCriteriaTripType.ToolTip = tripDetails.TripTypeName;
                        txtTripCriteriaTripDescription.Text = tripDetails.TripDefinitionDescription;
                        txtTripCriteriaTripDescription.ToolTip = tripDetails.TripDefinitionDescription;
                        if(tripDetails.Country != null)
                        {
                            long selectedCountryID = GetCountryCodeId(tripDetails.Country.CountryCodeId);
                            if(selectedCountryID > 0)
                            {
                                ddlcountry.SelectedValue = selectedCountryID.ToString();
                                FillStatesNotIncluded(tripDetails.Country.CountryCodeId);
                                pnlState.Enabled = true;
                            }                                                       
                        }                           

                        if(tripDetails.States != null && tripDetails.States.Count > 0)
                        {
                            UIUtility.BindListBox(lstStateIncluded, tripDetails.States.Where(p => !string.IsNullOrEmpty(p.StateCodeDesc)).OrderBy(p => p.StateCodeDesc), STATE_CODE_DESC, STATE_CODE_ID);
                            UIUtility.AddTooltipOnListboxItems(lstStateIncluded);
                            UIUtility.RemoveAlreadyExistingItemsFromListbox(tripDetails.States.Select(x => x.StateCodeID).ToList(), lstStateNotIncluded);
                            FillCityNotIncluded(tripDetails.States.Select(x => x.StateCodeID).ToList());
                            pnlCity.Enabled = true;
                        }          
                        else
                        {
                            pnlCity.Enabled = false;
                        }

                        if (tripDetails.Cities != null && tripDetails.Cities.Count > 0)
                        {
                            UIUtility.BindListBox(lstCityIncluded, tripDetails.Cities.Where(p => !string.IsNullOrEmpty(p.CityCodeDesc)).OrderBy(p => p.CityCodeDesc), CITY_CODE_DESC, CITY_CODE_ID);
                            UIUtility.AddTooltipOnListboxItems(lstCityIncluded);
                            UIUtility.RemoveAlreadyExistingItemsFromListbox(tripDetails.Cities.Select(x => x.CityCodeID).ToList(), lstCityNotIncluded);
                        }
                    }
                }                        
            }
            catch(Exception ex)
            {
                lblTripCriteriaErrorMessage.Text = Localize("ERROR_SEE_LOG_FOR_MORE_DETAILS");
                lblTripCriteriaErrorMessage.ForeColor = System.Drawing.Color.Red;
                LoggingManager.WriteError(ex.ToString());                
            }            
        }        
        
        /// <summary>
        /// This method gets the country code id from based on viewstate country code master id.
        /// </summary>
        /// <param name="CountryCodeMasterId"></param>
        /// <returns></returns>
        private long GetCountryCodeId(long CountryCodeMasterId)
        {
            long selectedCountryID = 0;
            var Country = Countries.Where(x => x.CountryCodeMasterID == CountryCodeMasterId).FirstOrDefault();
            if (Country != null)
                selectedCountryID = Country.CountryCodeId;
            return selectedCountryID;
        }

        private long GetCountryCodeMasterId(long CountryCodeId)
        {
            long selectedCountryCodeMasterID = 0;
            var Country = Countries.Where(x => x.CountryCodeId == CountryCodeId).FirstOrDefault();
            if (Country != null)
                selectedCountryCodeMasterID = Country.CountryCodeMasterID;
            return selectedCountryCodeMasterID;
        }

        private void FillStatesNotIncluded(long CountryCodeId)
        {
            try
            {
                if(CountryCodeId > 0)
                {                    
                    List<State> states = ApiHelper.RestApiAccess.GetAllStatesByCountryId(CountryCodeId);
                    if (states != null && states.Count > 0)
                    {
                        pnlState.Enabled = true;
                        SetControlStatePanel(true);
                        UIUtility.BindListBox(lstStateNotIncluded, states.Where(p => !string.IsNullOrEmpty(p.StateCodeDesc)).OrderBy(p => p.StateCodeDesc), STATE_CODE_DESC, STATE_CODE_ID);
                        UIUtility.AddTooltipOnListboxItems(lstStateNotIncluded);                        
                    }
                    else
                    {
                        SetControlStatePanel(false);
                        SetControlCityPanel(false);
                    }
                }
                else
                {
                    pnlState.Enabled = false;
                    pnlCity.Enabled = false;
                    SetControlStatePanel(false);
                    SetControlCityPanel(false);
                }
            }
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private void FillCityNotIncluded(List<long> SelectedStateCodeIds)
        {
            try
            {               
                if(SelectedStateCodeIds.Count > 0)
                {                    
                    string jsonSelectedStateCodeIds = JsonConvert.SerializeObject(SelectedStateCodeIds);
                    List<City> cities = ApiHelper.RestApiAccess.GetAllCitiesByStatesCodeIds(jsonSelectedStateCodeIds);
                    if(cities != null && cities.Count > 0)
                    {
                        pnlCity.Enabled = true;
                        EnableDisableCityContol(true);
                        UIUtility.BindListBox(lstCityNotIncluded, cities.Where(p => !string.IsNullOrEmpty(p.CityCodeDesc)).OrderBy(p => p.CityCodeDesc), CITY_CODE_DESC, CITY_CODE_ID);
                        UIUtility.AddTooltipOnListboxItems(lstCityNotIncluded);

                        List<long> IncludedCityCodeIds = new List<long>();
                        foreach(ListItem item in lstCityIncluded.Items)
                        {
                            IncludedCityCodeIds.Add(Convert.ToInt64(item.Value));
                        }
                        UIUtility.RemoveAlreadyExistingItemsFromListbox(IncludedCityCodeIds, lstCityNotIncluded);

                        List<long> citiesToRemoveFromIncludedList = new List<long>();                        
                        if(this.cities != null)
                        {
                            foreach (var city in this.cities)
                            {
                                if (!SelectedStateCodeIds.Any(p => p == city.StateCodeID))
                                    citiesToRemoveFromIncludedList.Add(city.CityCodeID);
                            }
                            UIUtility.RemoveAlreadyExistingItemsFromListbox(citiesToRemoveFromIncludedList, lstCityIncluded);
                        }                        
                        this.cities = cities;
                    }
                    else
                    {
                        pnlCity.Enabled = false;
                        SetControlCityPanel(false);
                    }
                }   
                else
                {
                    pnlCity.Enabled = false;
                    SetControlCityPanel(false);
                }
            }
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }        
        
        private void DoListboxItemsMoveOperation(ListBox first, ListBox Second, ListBoxOperationType listBoxOperationType)
        {          
            switch(listBoxOperationType)
                {
                    case ListBoxOperationType.AddOne:
                    for (int i = first.Items.Count - 1; i >= 0; i--)
                    {
                        if (first.Items[i].Selected)
                        {
                            Second.Items.Add(first.Items[i]);
                            Second.ClearSelection();
                            first.Items.Remove(first.Items[i]);
                        }
                    }                    
                    break;

                    case ListBoxOperationType.AddAll:
                    while (first.Items.Count != 0)
                    {
                        for (int i = 0; i < first.Items.Count; i++)
                        {
                            Second.Items.Add(first.Items[i]);
                            first.Items.Remove(first.Items[i]);
                        }
                    }                    
                    break;

                    case ListBoxOperationType.RemoveOne:
                    for (int i = Second.Items.Count - 1; i >= 0; i--)
                    {
                        if (Second.Items[i].Selected)
                        {
                            ListItem item = Second.Items[i];
                            first.Items.Add(item);
                            first.ClearSelection();
                            Second.Items.Remove(item);
                        }
                    }
                    break;

                    case ListBoxOperationType.RemoveAll:
                    while (Second.Items.Count != 0)
                    {
                        for (int i = 0; i < Second.Items.Count; i++)
                        {
                            first.Items.Add(Second.Items[i]);
                            Second.Items.Remove(Second.Items[i]);
                        }
                    }
                    break;
                }                          
        }

        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            MoveItems(sender, ListBoxOperationType.AddOne);
        }       
        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            MoveItems(sender, ListBoxOperationType.AddAll);
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            MoveItems(sender, ListBoxOperationType.RemoveAll);
        }

        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            MoveItems(sender, ListBoxOperationType.RemoveOne);
        }

        private void MoveItems(object sender, ListBoxOperationType listBoxOperationType)
        {
            try
            {
                LinkButton lBtn = sender as LinkButton;
                if (lBtn != null)
                {
                    string parameter = lBtn.CommandArgument;
                    List<ListBox> lstBox = GetListBox(parameter);                    
                    if (lstBox != null && lstBox.Any())
                    {
                        DoListboxItemsMoveOperation(lstBox[0], lstBox[1], listBoxOperationType);
                        UIUtility.AddTooltipOnListboxItems(lstCityIncluded);
                        UIUtility.AddTooltipOnListboxItems(lstCityNotIncluded);
                        UIUtility.AddTooltipOnListboxItems(lstStateIncluded);
                        UIUtility.AddTooltipOnListboxItems(lstStateNotIncluded);
                        lstCityIncluded.SortListboxAlphabetically();
                        lstCityNotIncluded.SortListboxAlphabetically();
                        lstStateIncluded.SortListboxAlphabetically();
                        lstStateNotIncluded.SortListboxAlphabetically();
                        if (parameter == STATE)
                        {
                            ClearSearchTextState();
                            FillCityNotIncludedBasedOnStateIncluded();
                        }
                        else
                        {
                            ClearSearchTextCity();
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }            
        }

        private void FillCityNotIncludedBasedOnStateIncluded()
        {
            List<long> includedStateCodeIds = new List<long>();
            for (int i = 0; i < lstStateIncluded.Items.Count; i++)
            {
                includedStateCodeIds.Add(Convert.ToInt64(lstStateIncluded.Items[i].Value));
            }
            FillCityNotIncluded(includedStateCodeIds);
        }        

        private List<ListBox> GetListBox(string paramterName)
        {
            List<ListBox> lstBox = new List<ListBox>();                        
            if (paramterName == STATE)
            {
                lstBox.Insert(0, lstStateNotIncluded);
                lstBox.Insert(1, lstStateIncluded);                
            }
            if (paramterName == CommonSharedRef.GlobalConstants.CITY)
            {
                lstBox.Insert(0, lstCityNotIncluded);
                lstBox.Insert(1, lstCityIncluded);
            }                    
            return lstBox;
        }        

        protected void lstStateNotIncluded_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {                       
            SearchTrips();            
            lstTrips_SelectedIndexChanged(null, null);
        }
        
        protected void ddlcountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblTripCriteriaErrorMessage.Text = string.Empty;                               
                FillStatesNotIncluded(GetCountryCodeMasterId(Convert.ToInt64(ddlcountry.SelectedValue)));
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private void ClearSearchTextState()
        {
            txtStateIncluded.Text = string.Empty;
            txtStateNotIncluded.Text = string.Empty;
        }

        private void ClearSearchTextCity()
        {
            txtCityIncluded.Text = string.Empty;
            txtCityNotIncluded.Text= string.Empty;
        }

        #endregion

        #region Save/Update and Validation related

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateTriptCriteriaSetup())
            {               
                TripCriteria tripCriteria = new TripCriteria();
                tripCriteria.TripDefinitionID = Convert.ToInt64(lstTrips.SelectedValue);
                tripCriteria.TripDefinitionName = txtTripCriteriaTripName.Text;
                tripCriteria.TripDefinitionDescription = txtTripCriteriaTripDescription.Text;
                tripCriteria.TripTypeName = txtTripCriteriaTripType.Text;

                List<Country> countryDetails = new List<Country>();
                long selectedCountryID = GetCountryCodeMasterId(Convert.ToInt64(ddlcountry.SelectedValue));                               
                if (selectedCountryID > 0)
                {
                    tripCriteria.Country = new Country() { CountryCodeId = selectedCountryID };
                }
                else
                {
                    tripCriteria.Country = new Country();
                }                                 

                List<State> stateDetails = new List<State>();
                for (int i = 0; i < lstStateIncluded.Items.Count; i++)
                {
                    stateDetails.Add(new State { StateCodeID = Convert.ToInt64(lstStateIncluded.Items[i].Value) });
                }
                tripCriteria.States = stateDetails;

                List<City> cityDetails = new List<City>();
                for (int i = 0; i < lstCityIncluded.Items.Count; i++)
                {
                    cityDetails.Add(new City { CityCodeID = Convert.ToInt64(lstCityIncluded.Items[i].Value) });
                }
                tripCriteria.Cities = cityDetails; 
                
                if(!HasTripCriteriaChanged(flag: true) && tripCriteria.Country.CountryCodeId == 0 && tripCriteria.States.Count == 0 && tripCriteria.Cities.Count == 0)
                {
                    lblTripCriteriaErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblTripCriteriaErrorMessage.Text = Localize("NO_CHANGES_TO_SAVE");
                }
                else
                {
                    InsertOrUpdateTripCriteria(tripCriteria);
                }                
            }
        }

        private void InsertOrUpdateTripCriteria(TripCriteria tripCriteria)
        {
            try
            {
                long result = -1;
                result = ApiHelper.RestApiAccess.CreateOrUpdateTripCriteriaAsync(tripCriteria);

                if (result > 0)
                {                    
                    SearchTrips();

                    if(tripCriteria.Country.CountryCodeId == 0)
                    {
                        lstTrips.SelectedValue = tripCriteria.TripDefinitionID != 0 ? tripCriteria.TripDefinitionID.ToString() : result.ToString();
                        ddlcountry.SelectedIndex = 0;
                        ddlcountry_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        lstTrips.SelectedValue = tripCriteria.TripDefinitionID != 0 ? tripCriteria.TripDefinitionID.ToString() : result.ToString();
                        lstTrips_SelectedIndexChanged(null, null);
                    }                                       

                    lblTripCriteriaErrorMessage.ForeColor = System.Drawing.Color.Green;
                    lblTripCriteriaErrorMessage.Text = Localize("TRIP_CRITERIA_SAVED_SUCCESSFULLY");
                }
                else
                {
                    lblTripCriteriaErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblTripCriteriaErrorMessage.Text = Localize("ERROR_IN_SAVING_TRIP_CRITERIA");
                }
            }
            catch(Exception ex)
            {
                lblTripCriteriaErrorMessage.Text = Localize("ERROR_SEE_LOG_FOR_MORE_DETAILS");
                lblTripCriteriaErrorMessage.ForeColor = System.Drawing.Color.Red;
                CommonSharedRef.LoggingManager.WriteError(ex.ToString());
            }
        }

        private bool ValidateTriptCriteriaSetup()
        {
            lblTripCriteriaErrorMessage.ForeColor = Color.Red;
            if(lstTrips.SelectedIndex == -1)
            {
                lblTripCriteriaErrorMessage.Text = Localize("PLEASE_SELECT_TRIP");
                return false;
            }            
            if(!HasTripCriteriaChanged(flag:true))
            {
                lblTripCriteriaErrorMessage.Text = Localize("NO_CHANGES_TO_SAVE");
                return false;
            }            

            return true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {            
            lstTrips.SelectedIndex = -1;
            lstTrips_SelectedIndexChanged(null, null);
        }

        private bool HasStatesInTripCriteriaChanged(List<State> States)
        {
            bool isChanged = false;
            var lstStates = new List<State>();
            for (int i = 0; i < lstStateIncluded.Items.Count; i++)
            {
                lstStates.Add(new State { StateCodeID = Convert.ToInt64(lstStateIncluded.Items[i].Value), StateCodeDesc = lstStateIncluded.Items[i].Text.Trim() });
            }
            foreach (var state in States)
            {
                if (!lstStates.Where(x => x.StateCodeID == state.StateCodeID).Any())
                {
                    isChanged = true;
                    break;
                }
            }

            foreach (var state in lstStates)
            {
                if (!States.Where(x => x.StateCodeID == state.StateCodeID).Any())
                {
                    isChanged = true;
                    break;
                }
            }
            return isChanged;
        }

        private bool HasCitiesInTripCriteriaChanged(List<City> cities)
        {
            bool isChanged = false;
            var lstCities = new List<City>();
            for (int i = 0; i < lstCityIncluded.Items.Count; i++)
            {
                lstCities.Add(new City { CityCodeID = Convert.ToInt64(lstCityIncluded.Items[i].Value), CityCode = lstCityIncluded.Items[i].Text.Trim() });
            }
            foreach (var city in cities)
            {
                if (!lstCities.Where(x => x.CityCodeID == city.CityCodeID).Any())
                {
                    isChanged = true;
                    break;
                }
            }

            foreach (var city in lstCities)
            {
                if (!cities.Where(x => x.CityCodeID == city.CityCodeID).Any())
                {
                    isChanged = true;
                    break;
                }
            }
            return isChanged;
        }

        public bool HasTripCriteriaChanged(bool flag = false)
        {
            bool isChanged = false;
            try
            {
                if (lstTrips.SelectedIndex >= 0)
                {
                    TripCriteria tripCriteria = ApiHelper.RestApiAccess.GetTripCriteriaById(Convert.ToInt64(lstTrips.SelectedValue));
                    if (tripCriteria != null)
                    {
                        if (tripCriteria.Country != null && tripCriteria.Country.CountryCodeId != Convert.ToInt64(ddlcountry.SelectedValue))
                        {
                            long selectedCountryID = GetCountryCodeId(tripCriteria.Country.CountryCodeId);
                            if (selectedCountryID != Convert.ToInt64(ddlcountry.SelectedValue))
                                isChanged = true;                                                                                  
                        }
                        else if (flag && tripCriteria.Country == null && Convert.ToInt64(ddlcountry.SelectedValue) > 0)
                        {
                            isChanged = true;
                        }
                        if (HasStatesInTripCriteriaChanged(tripCriteria.States))
                        {
                            isChanged = true;
                        }
                        if (HasCitiesInTripCriteriaChanged(tripCriteria.Cities))
                        {
                            isChanged = true;
                        }
                    }
                }                
            }
            catch (Exception ex)
            {
                CommonSharedRef.LoggingManager.WriteError(ex.ToString());
            }            
            return isChanged;
        }        

        #endregion        
    }
}