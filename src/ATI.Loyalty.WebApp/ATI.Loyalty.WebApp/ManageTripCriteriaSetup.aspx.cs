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
using HA.HALo.WebApp;
using System.Drawing;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.CommonBase;
using Newtonsoft.Json;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageTripCriteriaSetup : BasePage
    {
        #region Declarations
        private GroupPermissionInfo groupPermission = null;
        enum ActiveFilter { Active, Inactive, All }     

        private const string COUNTRY = "Country";
        private const string STATE = "State";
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
                    SearchTrips();
                    BindCountry();
                    SetControl(false);
                }
            }
            else
            {
                Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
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

            txtStateIncluded.Enabled = Enabled;
            txtStateIncluded.Text = string.Empty;
            lstStateIncluded.Enabled = Enabled;

            txtStateNotIncluded.Enabled = Enabled;
            txtStateNotIncluded.Text = string.Empty;
            lstStateNotIncluded.Enabled = Enabled;

            txtCityIncluded.Text = string.Empty;
            txtCityIncluded.Enabled = Enabled;
            lstCityIncluded.Enabled = Enabled;

            txtCityNotIncluded.Text = string.Empty;
            txtCityNotIncluded.Enabled = Enabled;
            lstCityNotIncluded.Enabled = Enabled;

            ddlcountry.Enabled = Enabled;
            ddlcountry.SelectedIndex = -1;

            lstStateIncluded.Items.Clear();
            lstStateIncluded.DataSource = null;
            lstStateIncluded.DataBind();
            lstCityIncluded.Items.Clear();
            lstCityIncluded.DataSource = null;
            lstCityIncluded.DataBind();
            lstStateNotIncluded.Items.Clear();
            lstStateNotIncluded.DataSource = null;
            lstStateNotIncluded.DataBind();
            lstCityNotIncluded.Items.Clear();
            lstCityNotIncluded.DataSource = null;
            lstCityNotIncluded.DataBind();
        }


        #endregion

        #region Page data getting and binding

        private void BindCountry()
        {
            try
            {
                var countries = ApiHelper.RestApiAccess.GetAllCountry();
                if (countries != null && countries.Count > 0)
                {
                    UIUtility.BindDropDown(ddlcountry, countries, GlobalConstants.COUNTRY_NAME, GlobalConstants.COUNTRY_CODE_MASTER_ID);                    
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void SearchTrips()
        {
            try
            {
                List<TripDefinition> list = ApiHelper.RestApiAccess.GetAllTrips();
                if (txtFilter.Text != "") list = list.FindAll(x => x.Name.ToLower().Contains(txtFilter.Text.ToLower()));
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text.ToString()))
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

                UIUtility.BindListBox(lstTrips, list.OrderBy(p => p.Name), CommonSharedRef.GlobalConstants.NAME, CommonSharedRef.GlobalConstants.ID);
                UIUtility.AddTooltipOnListboxItems(lstTrips);
                
            }
            catch (Exception ex)
            {
                CommonSharedRef.LoggingManager.WriteError(ex.ToString());
            }
            finally
            {
                btnSave.Visible = false;
            }            
        }        

        protected void lstTrips_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //Reset All the Controls
                ResetControls();
                //Get the Selected Trip Details
                long selectedTripID = Convert.ToInt64(lstTrips.SelectedValue);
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
                        ddlcountry.SelectedValue = tripDetails.Country.CountryCodeMasterID.ToString();
                        FillStatesNotIncluded(tripDetails.Country.CountryCodeMasterID);
                        pnlState.Enabled = true;
                    }       
                    else
                    {
                        pnlState.Enabled = false;
                    }

                    if(tripDetails.States != null && tripDetails.States.Count > 0)
                    {
                        UIUtility.BindListBox(lstStateIncluded, tripDetails.States.OrderBy(p => p.StateCodeDesc), STATE_CODE_DESC, STATE_CODE_ID);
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
                        UIUtility.BindListBox(lstCityIncluded, tripDetails.Cities.OrderBy(p => p.CityCodeDesc), CITY_CODE_DESC, CITY_CODE_ID);
                        UIUtility.AddTooltipOnListboxItems(lstCityIncluded);
                        UIUtility.RemoveAlreadyExistingItemsFromListbox(tripDetails.Cities.Select(x => x.CityCodeID).ToList(), lstCityNotIncluded);                       
                    }
                }               
            }
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex);
            }            
        }             

        private void FillStatesNotIncluded(long CountryCodeId)
        {
            try
            {
                if(CountryCodeId > 0)
                {
                    pnlState.Enabled = true;
                    List<State> states = ApiHelper.RestApiAccess.GetAllStatesByCountryId(CountryCodeId);
                    if (states != null && states.Count >= 0)
                    {
                        UIUtility.BindListBox(lstStateNotIncluded, states.OrderBy(p => p.StateCodeDesc), STATE_CODE_DESC, STATE_CODE_ID);
                        UIUtility.AddTooltipOnListboxItems(lstStateNotIncluded);                        
                    }
                }
                else
                {
                    pnlState.Enabled = false;
                    pnlCity.Enabled = false;
                }
            }
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void FillCityNotIncluded(List<long> SelectedStateCodeIds)
        {
            try
            {
                if(SelectedStateCodeIds.Count > 0)
                {
                    pnlCity.Enabled = true;
                    string jsonSelectedStateCodeIds = JsonConvert.SerializeObject(SelectedStateCodeIds);
                    List<City> cities = ApiHelper.RestApiAccess.GetAllCitiesByStatesCodeIds(jsonSelectedStateCodeIds);
                    if(cities != null && cities.Count >=0)
                    {
                        UIUtility.BindListBox(lstCityNotIncluded, cities.OrderBy(p => p.CityCodeDesc), CITY_CODE_DESC, CITY_CODE_ID);
                        UIUtility.AddTooltipOnListboxItems(lstCityNotIncluded);
                        List<long> IncludedCityCodeIds = new List<long>();
                        foreach(ListItem item in lstCityIncluded.Items)
                        {
                            IncludedCityCodeIds.Add(Convert.ToInt64(item.Value));
                        }
                        UIUtility.RemoveAlreadyExistingItemsFromListbox(IncludedCityCodeIds, lstCityNotIncluded);
                    }
                }   
                else
                {
                    pnlCity.Enabled = false;
                }
            }
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        public enum ListBoxOperationType
        {
            AddOne,
            AddAll,
            RemoveOne,
            RemoveAll
        }
        
        private void DoListboxItemsMoveOperation(ListBox first, ListBox Second, ListBoxOperationType listBoxOperationType)
        {
            int Count = first.Items.Count - 1;
            for (int i = 0; i <= Count; i++)
            {
                switch(listBoxOperationType)
                {
                    case ListBoxOperationType.AddOne:
                        if (i < first.Items.Count && first.Items[i].Selected)
                        {
                            Second.Items.Add(first.Items[i]);
                            Second.ClearSelection();
                            first.Items.Remove(first.Items[i]);
                            break;
                        }
                        break;

                    case ListBoxOperationType.AddAll:
                        Second.Items.Add(first.Items[Count - i]);
                        first.Items.Remove(first.Items[Count - i]);
                        break;

                    case ListBoxOperationType.RemoveOne:
                        if (i < first.Items.Count && first.Items[i].Selected)
                        {
                            ListItem item = first.Items[i];
                            Second.Items.Add(item);
                            Second.ClearSelection();
                            first.Items.Remove(item);
                            break;
                        }
                        break;

                    case ListBoxOperationType.RemoveAll:
                        Second.Items.Add(first.Items[Count - i]);
                        first.Items.Remove(first.Items[Count - i]);
                        break;
                }
                
            }
        }

        protected void imgAddAll_Command(object sender, CommandEventArgs e)
        {
            string parameter = e.CommandArgument.ToString();
            ListBox listBox1;
            ListBox listBox2;
            List<ListBox> lstBox = GetListBox(parameter);
            if (lstBox != null && lstBox.Any())
            {
                DoListboxItemsMoveOperation(lstBox[0], lstBox[1], ListBoxOperationType.AddAll);
                //listBox1 = lstBox[0];
                //listBox2 = lstBox[1];
                //while (listBox1.Items.Count != 0)
                //{
                //    for (int i = 0; i < listBox1.Items.Count; i++)
                //    {
                //        listBox2.Items.Add(listBox1.Items[i]);
                //        listBox1.Items.Remove(listBox1.Items[i]);
                //    }
                //}
                if (parameter == STATE)
                {
                    FillCityNotIncludedBasedOnStateIncluded();
                }
            }
        }

        protected void imgAddOne_Command(object sender, CommandEventArgs e)
        {
            string parameter = e.CommandArgument.ToString();
            ListBox listBox1;
            ListBox listBox2;
            List<ListBox> lstBox = GetListBox(parameter);
            if (lstBox != null && lstBox.Any())
            {
                DoListboxItemsMoveOperation(lstBox[0], lstBox[1], ListBoxOperationType.AddOne);
                //listBox1 = lstBox[0];
                //listBox2 = lstBox[1];
                //for (int i = listBox1.Items.Count - 1; i >= 0; i--)
                //{
                //    if (listBox1.Items[i].Selected)
                //    {
                //        listBox2.Items.Add(listBox1.Items[i]);
                //        listBox2.ClearSelection();
                //        listBox1.Items.Remove(listBox1.Items[i]);
                //    }
                //}
                if (parameter == STATE)
                {
                    FillCityNotIncludedBasedOnStateIncluded();
                }
            }
        }

        protected void imgRemoveAll_Command(object sender, CommandEventArgs e)
        {
            string parameter = e.CommandArgument.ToString();
            ListBox listBox1;
            ListBox listBox2;
            List<ListBox> lstBox = GetListBox(parameter);
            if (lstBox != null && lstBox.Any())
            {
                DoListboxItemsMoveOperation(lstBox[1], lstBox[0], ListBoxOperationType.RemoveAll);
                //listBox1 = lstBox[0];
                //listBox2 = lstBox[1];
                //while (listBox2.Items.Count != 0)
                //{
                //    for (int i = 0; i < listBox2.Items.Count; i++)
                //    {
                //        listBox1.Items.Add(listBox2.Items[i]);
                //        listBox2.Items.Remove(listBox2.Items[i]);
                //    }
                //}
                if (parameter == STATE)
                {
                    FillCityNotIncludedBasedOnStateIncluded();
                }
            }
        }

        protected void imgRemoveOne_Command(object sender, CommandEventArgs e)
        {
            string parameter = e.CommandArgument.ToString();
            ListBox listBox1;
            ListBox listBox2;
            List<ListBox> lstBox = GetListBox(parameter);
            if (lstBox != null && lstBox.Any())
            {
                DoListboxItemsMoveOperation(lstBox[1], lstBox[0], ListBoxOperationType.RemoveOne);
                //listBox1 = lstBox[0];
                //listBox2 = lstBox[1];
                //for (int i = listBox2.Items.Count - 1; i >= 0; i--)
                //{
                //    if (listBox2.Items[i].Selected)
                //    {
                //        ListItem item = listBox2.Items[i];
                //        listBox1.Items.Add(item);
                //        listBox1.ClearSelection();
                //        listBox2.Items.Remove(item);
                //    }
                //}
                if (parameter == STATE)
                {
                    FillCityNotIncludedBasedOnStateIncluded();
                }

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
            if (paramterName == "State")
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
        }
        
        protected void ddlcountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                long selectedCountryID = Convert.ToInt64(ddlcountry.SelectedValue);
                FillStatesNotIncluded(selectedCountryID);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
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
                long CountryCodeId = Convert.ToInt64(ddlcountry.SelectedValue);                
                tripCriteria.Country = new Country() { CountryCodeMasterID = CountryCodeId };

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

                InsertOrUpdateTripCriteria(tripCriteria);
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
            if (ddlcountry.SelectedValue == GlobalConstants.NEGONE)
            {
                lblTripCriteriaErrorMessage.Text = "Country is required to save trip criteria settings.";
                return false;
            }

            return true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            DisableControls();
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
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
            for (int i = 0; i < lstStateIncluded.Items.Count; i++)
            {
                lstCities.Add(new City { CityCodeID = Convert.ToInt64(lstStateIncluded.Items[i].Value), CityCode = lstStateIncluded.Items[i].Text.Trim() });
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

        public bool HasTripCriteriaChanged()
        {
            bool isChanged = false;
            try
            {
                if (lstTrips.SelectedIndex >= 0)
                {
                    TripCriteria tripCriteria = ApiHelper.RestApiAccess.GetTripCriteriaById(Convert.ToInt64(lstTrips.SelectedValue));
                    if (tripCriteria != null)
                    {
                        if (tripCriteria.Country != null && tripCriteria.Country.CountryCodeMasterID != Convert.ToInt64(ddlcountry.SelectedValue))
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