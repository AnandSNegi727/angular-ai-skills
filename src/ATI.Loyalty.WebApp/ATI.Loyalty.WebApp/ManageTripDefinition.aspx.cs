using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Windows;
using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.Utility;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using TripsModelsRef = Ati.Buckets.Models.BO.TripConfiguration;
using CommonSharedRef = ATI.Loyalty.Common.Shared;
using Api.ResponseModel;
using Ati.Buckets.Models.Enums;
using System.Text.RegularExpressions;
using ATI.Loyalty.Rewards.DAL;
using BUSINESS.DAL;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared;
using Ati.Buckets.Models.BO.TripConfiguration;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageTripDefinition : BasePage
    {
        #region Private Constants

        private const string USER_SESSION_DATA = "UserSessionData";

        #endregion

        #region Private Variables

        private GroupPermissionInfo groupPermission = null;

        public string Trip_Action
        {
            get
            {
                return (ViewState["Trip_Action"] != null) ? (string)ViewState["Trip_Action"] : null;
            }
            set
            {
                ViewState["Trip_Action"] = value;
            }
        }

        #endregion

        #region Declarations

        enum ActiveFilter { Active, Inactive, All }

        #endregion

        #region Protected Methods

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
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
                    hidActiveFilter.Value = ActiveFilter.All.ToString();
                    SearchTrips();
                    lblMessageGroup.Text = string.Empty;

                    BindTripTypes();
                    BindPropertyGroup();
                    ddlTripType.SelectedIndex = 0;

                    chkGamingDate.Checked = StaticGlobalInfo.objConfigInfo.UseGamingDateForTrips;
                    chkGamingDate.Enabled = false;
                    hdnSelectedTripId.Value = "0";
                }
            }
            else
            {
                Response.Redirect("Error.aspx");
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAddTripDefinition control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void BtnAddTripDefinition_Click(object sender, EventArgs e)
        {
            lstTrips.SelectedIndex = -1;
            if (pnlTrip.Visible)
            {
                pnlTrip.Enabled = true;
                txtTripName.Enabled = true;
                txtTripDescription.Enabled = true;
                txtInactivity.Enabled = true;
                chkActive.Enabled = true;
                chkActive.Checked = true;
                txtSortOrder.Enabled = true;
                txtMaxDays.Enabled = true;
                ddlTripType.Enabled = true;
                lstTripPropertiesIncluded.Enabled = true;
                txtIncludedTripProperties.Enabled = true;
                lstTripPropertiesNotIncluded.Enabled = true;
                txtNotIncludedTripProperties.Enabled = true;
                lstTripPropertiesIncluded.Items.Clear();
                lstTripPropertiesIncluded.DataSource = null;
                lstTripPropertiesIncluded.DataBind();
                BindPropertyGroup();
            }

            ResetControls();
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstTrips control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstTrips_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetControls();
            long selectedTripID = Convert.ToInt64(lstTrips.SelectedValue);
            TripDefinition tripDetails = ApiHelper.RestApiAccess.GetTripById(selectedTripID);
            if (tripDetails != null && pnlTrip.Visible)
            {
                pnlTrip.Enabled = true;
                txtTripName.Text = tripDetails.Name;
                txtTripDescription.Text = tripDetails.Description;
                txtInactivity.Text = tripDetails.InactivityDays.ToString();
                txtMaxDays.Text = tripDetails.MaxDays.ToString();
                chkActive.Checked = tripDetails.Active;
                txtSortOrder.Text = tripDetails.Active ? tripDetails.SortOrder.ToString() : String.Empty;
                chkGamingDate.Checked = StaticGlobalInfo.objConfigInfo.UseGamingDateForTrips;
                BindTripTypes(tripDetails.TripTypeMasterID);
                BindPropertyGroup(tripDetails.PropertyGroups);
                hdnSelectedTripId.Value = $"{selectedTripID}";
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstTrips.SelectedIndex = -1;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            ResetControls();
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                SessionInfo sessionInfo = null;
                if (Session[USER_SESSION_DATA] != null)
                {
                    sessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                }
                if (pnlTrip.Visible)
                {
                    #region Trip 
                    TripDefinition tripDefinition = new TripDefinition
                    {
                        Name = txtTripName.Text.Trim(),
                        Description = txtTripDescription.Text.Trim(),
                        Active = chkActive.Checked,
                        InactivityDays = Convert.ToInt32(txtInactivity.Text),
                        MaxDays = Convert.ToInt32(txtMaxDays.Text),
                        SortOrder = Convert.ToInt32(txtSortOrder.Text),
                        UseGamingDate = chkGamingDate.Checked,
                        TripTypeMasterID = Convert.ToInt64(ddlTripType.SelectedValue),
                        PropertyGroups = GetPropertyGroups()
                    };
                    if (Session[USER_SESSION_DATA] != null)
                    {
                        sessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                        tripDefinition.CreatedBy = sessionInfo.LoginName;
                        tripDefinition.UpdatedBy = sessionInfo.LoginName;
                    }

                    InsertUpdateTripDefinition(tripDefinition);
                    #endregion
                }
            }
        }

        private List<PropertyGroups> GetPropertyGroups()
        {
            var propertyGroups = new List<PropertyGroups>();
            foreach (ListItem item in lstTripPropertiesIncluded.Items)
            {
                if (long.TryParse(item.Value, out long propertyGroupId))
                {
                    propertyGroups.Add(new PropertyGroups() { ID = propertyGroupId });
                }
            }

            return propertyGroups;
        }

        protected void btnCancelMessage_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HidePopUp();", true);
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (pnlTrip.Visible)
            {
                ResetControls();
                SearchTrips();
            }
        }

        protected void btnAddOneProperty_Command(object sender, CommandEventArgs e)
        {
            var selectedItem = lstTripPropertiesNotIncluded.SelectedItem;
            if (selectedItem != null)
            {
                lstTripPropertiesIncluded.Items.Add(selectedItem);
                lstTripPropertiesNotIncluded.Items.Remove(selectedItem);
            }
        }

        protected void btnAddAllProperty_Command(object sender, CommandEventArgs e)
        {
            while (lstTripPropertiesNotIncluded.Items.Count != 0)
            {
                for (int i = 0; i < lstTripPropertiesNotIncluded.Items.Count; i++)
                {
                    lstTripPropertiesIncluded.Items.Add(lstTripPropertiesNotIncluded.Items[i]);
                    lstTripPropertiesNotIncluded.Items.Remove(lstTripPropertiesNotIncluded.Items[i]);
                }
            }
        }

        protected void btnRemoveAllProperty_Command(object sender, CommandEventArgs e)
        {
            while (lstTripPropertiesIncluded.Items.Count != 0)
            {
                for (int i = 0; i < lstTripPropertiesIncluded.Items.Count; i++)
                {
                    lstTripPropertiesNotIncluded.Items.Add(lstTripPropertiesIncluded.Items[i]);
                    lstTripPropertiesIncluded.Items.Remove(lstTripPropertiesIncluded.Items[i]);
                }
            }
        }

        protected void btnRemoveOneProperty_Command(object sender, CommandEventArgs e)
        {
            var selectedItem = lstTripPropertiesIncluded.SelectedItem;
            if (selectedItem != null)
            {
                lstTripPropertiesNotIncluded.Items.Add(selectedItem);
                lstTripPropertiesIncluded.Items.Remove(selectedItem);
            }
        }

        protected void lstTripSearch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        #endregion

        private void InsertUpdateTripDefinition(TripsModelsRef.TripDefinition tripDefinition)
        {
            try
            {
                long result = -1;
                if (lstTrips.SelectedIndex != -1)
                {
                    tripDefinition.ID = Convert.ToInt64(lstTrips.SelectedValue);
                    result = ApiHelper.RestApiAccess.UpdateTrip(tripDefinition.ID, tripDefinition);
                }
                else
                {
                    result = ApiHelper.RestApiAccess.CreateTrip(tripDefinition);
                    hdnSelectedTripId.Value = result.ToString();
                    //Redirect to trip start page.
                    uc_ManageTripTabs.DoLinkActivation("btnTripStart");
                }

                if (result > 0)
                {
                    SearchTrips();
                    SetSelectedItemInTripsLbox(tripDefinition.Active, tripDefinition.ID != 0 ? tripDefinition.ID.ToString() : result.ToString());                    

                    lblMessageGroup.ForeColor = System.Drawing.Color.Green;
                    lblMessageGroup.Text = tripDefinition.ID != 0 ? Localize("TRIP_DEFINITION_UPDATED_SUCCESSFULLY") : Localize("TRIP_DEFINITION_SAVED_SUCCESSFULLY");
                }
                else
                {
                    lblMessageGroup.Text = Localize("ERROR_IN_SAVING");
                }
            }
            catch (Exception ex)
            {
                bool IsSucess = TryParseHttpResponseExceptionMessage(ex.Message, out ErrorModel errorModel);
                if (IsSucess && errorModel != null)
                {
                    lblMessageGroup.Text = errorModel.Detail;
                }
                else
                {
                    lblMessageGroup.Text = Localize("ERROR_SEE_LOG_FOR_MORE_DETAILS");
                    CommonSharedRef.LoggingManager.WriteError(ex);
                }
            }
        }

        private void SetSelectedItemInTripsLbox(bool Active, string Id)
        {
            var SelectedFilter = (ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text.ToString());
            switch(SelectedFilter)
            {
                case ActiveFilter.All:
                    lstTrips.SelectedValue = Id;
                    lstTrips_SelectedIndexChanged(null, null);
                    break;

                case ActiveFilter.Active:
                    if(Active)
                    {
                        lstTrips.SelectedValue = Id;
                        lstTrips_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        ResetControls();
                    }
                    break;

                case ActiveFilter.Inactive:
                    if(!Active)
                    {
                        lstTrips.SelectedValue = Id;
                        lstTrips_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        ResetControls();
                    }
                    break;
            }            
        }

        #region Validation

        private bool ValidateForm()
        {
            lblMessageGroup.ForeColor = System.Drawing.Color.Red;
            if (string.IsNullOrEmpty(txtTripName.Text))
            {
                lblMessageGroup.Text = Localize("TRIP_NAME_CANNOT_BE_LEFT_BLANK");
                return false;
            }
            if (!string.IsNullOrEmpty(txtTripName.Text)
                && txtTripName.Text.ContainsSpecialCharacters())
            {
                lblMessageGroup.Text = Localize("TRIP_NAME_CANNOT_CONTAIN_SPECIAL_CHARACTER");
                return false;
            }
            if (!string.IsNullOrEmpty(txtTripDescription.Text)
                && txtTripDescription.Text.ContainsSpecialCharacters())
            {
                lblMessageGroup.Text = Localize("TRIP_DESCRIPTION_CANNOT_CONTAIN_SPECIAL_CHARACTER");
                return false;
            }
            if (ddlTripType.SelectedIndex <= 0)
            {
                lblMessageGroup.Text = Localize("TRIP_TYPE_CANNOT_BE_LEFT_BLANK");
                return false;
            }
            int.TryParse(txtMaxDays.Text, out int maxDays);
            if (maxDays <= 0)
            {
                lblMessageGroup.Text = Localize("MAXDAYS_SHOULD_NOT_BE_ZERO");
                return false;
            }
            int.TryParse(txtInactivity.Text, out int inactiveDays);
            if (inactiveDays <= 0)
            {
                lblMessageGroup.Text = Localize("INACTIVITY_SHOULD_NOT_BE_ZERO");
                return false;
            }

            if (lstTripPropertiesIncluded.Items.Count <= 0)
            {
                lblMessageGroup.Text = Localize("PROPERTY_SHOULD_NOT_BE_EMPTY");
                return false;
            }
            int.TryParse(txtSortOrder.Text, out int sortOrder);
            if (sortOrder <= 0)
            {
                lblMessageGroup.Text = Localize("SORT_ORDER_SHOULD_NOT_BE_ZERO");
                return false;
            }
            if(!IsTripDefinitionChanged())
            {
                lblMessageGroup.Text = Localize("NO_CHANGES_TO_SAVE");
                return false;
            }
            return true;
        }

        public bool IsTripDefinitionChanged()
        {
            bool isChanged = false;
            try
            {
                if (lstTrips.SelectedIndex >= 0)
                {
                    TripsModelsRef.TripDefinition tripDefinition = ApiHelper.RestApiAccess.GetTripById(Convert.ToInt64(lstTrips.SelectedValue));
                    if (tripDefinition != null)
                    {
                        if (!string.Equals(tripDefinition.Name, txtTripName.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            || !string.Equals(tripDefinition.Description, txtTripDescription.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            || !tripDefinition.TripTypeMasterID.Equals(Convert.ToInt64(ddlTripType.SelectedValue))
                            || !tripDefinition.MaxDays.Equals(Convert.ToInt32(txtMaxDays.Text))
                            || !tripDefinition.InactivityDays.Equals(Convert.ToInt32(txtInactivity.Text))
                            || !tripDefinition.SortOrder.Equals(Convert.ToInt32(txtSortOrder.Text))
                            || !tripDefinition.Active.Equals(chkActive.Checked)
                            || IsPropertyChanged(tripDefinition.PropertyGroups))
                        {
                            isChanged = true;
                        }
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtTripName.Text.Trim())
                        || !string.IsNullOrEmpty(txtTripDescription.Text.Trim())
                        || !string.IsNullOrEmpty(txtMaxDays.Text)
                        || !string.IsNullOrEmpty(txtInactivity.Text)
                        || !string.IsNullOrEmpty(txtSortOrder.Text)
                        || ddlTripType.SelectedIndex != 0
                        || lstTripPropertiesIncluded.Items.Count > 0)
                    {
                        isChanged = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckFormChanges", "ManageTripDefinition", ex.ToString());
            }
            return isChanged;
        }

        #endregion

        #region Private Methods      

        private bool IsPropertyChanged(List<TripsModelsRef.PropertyGroups> propertyGroups)
        {
            var isPropertyChanged = false;
            if (lstTripPropertiesIncluded.Items.Count != propertyGroups.Count) { isPropertyChanged = true; return isPropertyChanged; }
            
            var propertyGroupIds = propertyGroups.Select(p => p.ID);
            if(propertyGroupIds != null)
            {
                foreach (ListItem item in lstTripPropertiesIncluded.Items)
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

        private void SearchTrips()
        {
            try
            {
                var trips = ApiHelper.RestApiAccess.GetAllTrips();
                List<TripsModelsRef.TripDefinition> tripDefinitions = new List<TripsModelsRef.TripDefinition>();

                if (!string.IsNullOrEmpty(txtFilter.Text)) trips = trips.FindAll(x => x.Name.ToLower().Contains(txtFilter.Text.ToLower()));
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

                lstTrips.DataSource = tripDefinitions.OrderBy(t => t.SortOrder);
                lstTrips.DataTextField = "Name";
                lstTrips.DataValueField = "ID";
                lstTrips.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "ManageTripDefinition", ex.ToString());
            }
            finally
            {
            }
        }

        private void ResetControls()
        {
            if (pnlTrip.Visible)
            {
                txtFilter.Text = string.Empty;
                txtTripName.Text = String.Empty;
                txtTripName.Enabled = true;
                txtTripDescription.Text = String.Empty;
                txtTripDescription.Enabled = true;
                txtInactivity.Text = String.Empty;
                txtInactivity.Enabled = true;
                txtMaxDays.Text = String.Empty;
                txtMaxDays.Enabled = true;
                txtSortOrder.Text = String.Empty;
                chkActive.Checked = true;
                chkActive.Enabled = true;
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
                txtSortOrder.Enabled = true;
                ddlTripType.Enabled = true;
                ddlTripType.SelectedIndex = 0;
                lstTripPropertiesIncluded.Enabled = true;
                lstTripPropertiesIncluded.Items.Clear();
                lstTripPropertiesNotIncluded.Enabled = true;
                txtIncludedTripProperties.Text = string.Empty;
                txtIncludedTripProperties.Enabled = true;
                txtNotIncludedTripProperties.Text = string.Empty;
                txtNotIncludedTripProperties.Enabled = true;
                hdnSelectedTripId.Value = "0";
            }
            lblMessageGroup.Text = string.Empty;
            btnSave.Visible = true;
        }

        private void DisableControls()
        {
            if (pnlTrip.Visible)
            {
                txtTripName.Text = String.Empty;
                txtTripName.Enabled = false;
                txtTripDescription.Text = String.Empty;
                txtTripDescription.Enabled = false;
                txtInactivity.Text = String.Empty;
                txtInactivity.Enabled = false;
                txtMaxDays.Text = String.Empty;
                txtMaxDays.Enabled = false;
                txtSortOrder.Text = String.Empty;
                txtSortOrder.Enabled = false;
                ddlTripType.Enabled = false;
                ddlTripType.SelectedIndex = 0;
                chkActive.Checked = false;
                chkActive.Enabled = false;
                chkGamingDate.Checked = false;
                chkGamingDate.Enabled = false;
                btnSave.Enabled = false;
                btnSave.Visible = false;
                btnCancel.Enabled = false;
                lstTripPropertiesNotIncluded.Enabled = false;
                lstTripPropertiesIncluded.Enabled = false;
                lstTripPropertiesIncluded.Items.Clear();
                txtIncludedTripProperties.Text = string.Empty;
                txtIncludedTripProperties.Enabled = false;
                txtNotIncludedTripProperties.Text = string.Empty;
                txtNotIncludedTripProperties.Enabled = false;

                pnlTrip.Enabled = false;
            }
        }

        /// <summary>
        /// Populates the property groups 
        /// </summary>
        private void BindPropertyGroup(List<TripsModelsRef.PropertyGroups> propertyGroupsIds = null)
        {
            try
            {
                List<TripsModelsRef.PropertyGroups> propertiesIncluded = new List<PropertyGroups>();
                List<TripsModelsRef.PropertyGroups> propertiesNotIncluded = new List<PropertyGroups>();
                List<TripsModelsRef.PropertyGroups> propertyGroups = ApiHelper.RestApiAccess.GetAllPropertyGroups(true);

                propertiesNotIncluded.AddRange(propertyGroups.Where(p => p.Active));

                if ((propertyGroupsIds != null && propertyGroupsIds.Count > 0)
                     && propertyGroups != null && propertyGroups.Count > 0)
                {
                    propertiesIncluded = new List<PropertyGroups>();
                    foreach (var pgroup in propertyGroups)
                    {
                        if (propertyGroupsIds.Any(p => p.ID.Equals(pgroup.ID)))
                        {
                            propertiesIncluded.Add(pgroup);
                            if (propertiesNotIncluded.Any(q => q.ID == pgroup.ID)) propertiesNotIncluded.Remove(pgroup);
                        }
                    }
                }

                lstTripPropertiesIncluded.Items.Clear();
                if (propertiesIncluded != null && propertiesIncluded.Count != 0)
                {
                    lstTripPropertiesIncluded.DataSource = propertiesIncluded.OrderBy(p => p.Name);
                    lstTripPropertiesIncluded.DataTextField = "Name";
                    lstTripPropertiesIncluded.DataValueField = "ID";
                    lstTripPropertiesIncluded.DataBind();
                }

                lstTripPropertiesNotIncluded.Items.Clear();
                if (propertiesNotIncluded != null && propertiesNotIncluded.Count != 0)
                {
                    lstTripPropertiesNotIncluded.DataSource = propertiesNotIncluded.OrderBy(p => p.Name);
                    lstTripPropertiesNotIncluded.DataTextField = "Name";
                    lstTripPropertiesNotIncluded.DataValueField = "ID";
                    lstTripPropertiesNotIncluded.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindTripTypes(long tripTypeId = 0)
        {
            try
            {
                List<TripsModelsRef.TripType> tripTypes = ApiHelper.RestApiAccess.GetAllTripTypes();
                if (tripTypes != null && tripTypes.Count > 0)
                {
                    ddlTripType.DataSource = tripTypes.OrderBy(t => t.Name);
                    ddlTripType.DataTextField = "Name";
                    ddlTripType.DataValueField = "ID";
                    ddlTripType.DataBind();
                }
                ddlTripType.Items.Insert(0, new ListItem() { Text = Localize("SELECT_TRIP_TYPE"), Value = "0" });

                if (!tripTypeId.Equals(0)) { ddlTripType.SelectedValue = tripTypeId.ToString(); }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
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
                            errorModel = apiResponseModelInstance.Errors[0];
                            ParseSucess = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return ParseSucess;
        }

        #endregion
    }
}
