using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Common;
using Ati.Buckets.Models.BO.TripConfiguration;
using System.Data;
using System.Reflection;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageTripStartSetup : BasePage
    {
        #region " Variable, Properties and View State "
        SessionInfo objSessionInfo;
        GroupPermissionInfo objGroupPermission;
        string checkIn_Value = "5";
        const string USER_SESSION_DATA = "UserSessionData";

        const string TRIP_SESSION_EVENTS = "includedEvents";
        const string CHECK_IN_KEY = "Check In";
        public static bool IsTripStartCreate { get; set; }

        enum ActiveFilter { Active, Inactive, All }
        private List<TripEvents> includedEvents
        {
            get { return (List<TripEvents>)Session[TRIP_SESSION_EVENTS]; }
            set { Session[TRIP_SESSION_EVENTS] = value; }
        }

        public long SelectedTripId { get; set; }

        #endregion

        #region " Page Events "

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("MANAGETRIPDEFINITION", "Manage Trip Start", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    if (Request.QueryString["trpId"] != null
                        && long.TryParse(Request.QueryString["trpId"], out long tripId))
                    {
                        SelectedTripId = tripId;
                    }
                    BindTripData();
                    hdnSelectedTripId.Value = SelectedTripId.ToString();
                    lstTrips.SelectedValue = SelectedTripId.ToString();
                    lstTrips_SelectedIndexChanged(null, null);
                }
                ClearSearchText();
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindTripData();
            ClearTripsTextboxes();
            ResetAndBindControls();
        }

        protected void lstTrips_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //Reset All the Controls
                ResetAndBindControls();
                UIUtility.AddTooltipOnListboxItems(lstTrips);
                //Get the Selected Trip Details
                long selectedTripID = 0;
                if (!string.IsNullOrEmpty(lstTrips.SelectedValue))
                {
                    selectedTripID = Convert.ToInt64(lstTrips.SelectedValue);
                }
                TripStart tripDetails = GetTripStartDetailsFromAPIById(selectedTripID);
                if (tripDetails != null && !string.IsNullOrEmpty(tripDetails.Name))
                {
                    txtTripStartTripName.Text = txtTripStartTripName.ToolTip = tripDetails.Name;
                    txtTripStartTripDescription.Text = txtTripStartTripDescription.ToolTip = tripDetails.Description;
                    txtTripStartTripType.Text = txtTripStartTripType.ToolTip = tripDetails.TripTypeName;
                    chkCloseTrip.Checked = tripDetails.CloseAtCheckout;
                    IsTripStartCreate = true;
                    hdnSelectedTripId.Value = $"{selectedTripID}";
                    //Bind Events
                    if (tripDetails.TripsEvents.Count > 0)
                    {
                        IsTripStartCreate = false;
                        ApplyEventFilter(tripDetails);
                    }

                    btnSave.Enabled = true;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstTrips_SelectedIndexChanged(null, null);
        }

        #endregion

        #region " Page level functions "

        public bool IsTripStartChanged()
        {
            bool isChanged = false;
            try
            {
                if (lstTrips.SelectedIndex >= 0)
                {
                    TripStart tripStart = ApiHelper.RestApiAccess.GetTripStartById(Convert.ToInt64(lstTrips.SelectedValue));
                    if (tripStart != null)
                    {
                        if (!tripStart.CloseAtCheckout.Equals(chkCloseTrip.Checked)
                            || IsEventChanged(tripStart.TripsEvents))
                        {
                            isChanged = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

            }
            return isChanged;
        }

        private bool IsEventChanged(List<TripEvents> tripEvents)
        {
            var isEventsChanged = false;
            if (lstEventsIncluded.Items.Count != tripEvents.Count) { isEventsChanged = true; return isEventsChanged; }

            var tripEventsIds = tripEvents.Select(p => Convert.ToInt64(p.TripEventID));
            if (tripEventsIds != null)
            {
                foreach (ListItem item in lstEventsIncluded.Items)
                {
                    long.TryParse(item.Value, out long id);
                    if (!tripEventsIds.Contains(id))
                    {
                        isEventsChanged = true;
                        break;
                    }
                }
            }
            return isEventsChanged;

        }

        private void BindTripData()
        {
            try
            {
                var trips = ApiHelper.RestApiAccess.GetAllTrips();
                List<TripDefinition> tripDefinitions = new List<TripDefinition>();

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
                UIUtility.AddTooltipOnListboxItems(lstTrips);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private bool ValidateTripStartSetup(out string errorMsg)
        {
            bool isValidated = true;
            errorMsg = string.Empty;
            if (string.IsNullOrEmpty(txtTripStartTripName.Text) &&
                string.IsNullOrEmpty(txtTripStartTripDescription.Text) &&
                string.IsNullOrEmpty(txtTripStartTripType.Text))
            {
                isValidated = false;
                errorMsg = Localize("Trip_Select_Validation");
            }
            else if (lstEventsIncluded.Items.Count == 0)
            {
                isValidated = false;
                errorMsg = Localize("Event_Select_Validation");
            }
            if (!IsTripStartChanged())
            {
                isValidated = false;
                errorMsg = Localize("NO_CHANGES_TO_SAVE");
            }
            return isValidated;
        }

        private void ResetAndBindControls()
        {
            includedEvents = new List<TripEvents>();
            ClearSearchText();

            var tripEvents = ApiHelper.RestApiAccess.GetAllEventsType();

            if (tripEvents != null)
            {
                List<LookupInfo> lookupInfos = new List<LookupInfo>();

                tripEvents.ForEach(a =>
                {
                    lookupInfos.Add(
                         new LookupInfo()
                         {
                             ID = a.TripEventID,
                             Name = a.DisplayName
                         });
                });

                lstEventsNotIncluded.DataSource = lookupInfos.OrderBy(x => x.Name).ToList();
                lstEventsNotIncluded.DataTextField = "Name";
                lstEventsNotIncluded.DataValueField = "ID";
                lstEventsNotIncluded.DataBind();
                checkIn_Value = lookupInfos.FirstOrDefault(x => x.Name.Equals(CHECK_IN_KEY))?.ID.ToString();
            }

            //Remove the Selected Events
            lstEventsIncluded.Items.Clear();
            chkCloseTrip.Checked = false;
            chkCloseTrip.Visible = false;

            hdnSelectedTripId.Value = "0";

            btnSave.Enabled = false;
        }

        private void ClearTripsTextboxes()
        {
            txtTripStartTripName.Text = string.Empty;
            txtTripStartTripDescription.Text = string.Empty;
            txtTripStartTripType.Text = string.Empty;
        }

        private void ClearSearchText()
        {
            txtFilter.Text = String.Empty;
            txtEventNotIncluded.Text = string.Empty;
            txtEventIncluded.Text = string.Empty;
            lblErrorMsg.Text = String.Empty;
        }

        private void ApplyEventFilter(TripStart tripDetails)
        {
            List<TripEvents> configuredTripEvents = new List<TripEvents>();

            //Get all the Trip Events from Master Table.
            var tripEvents = ApiHelper.RestApiAccess.GetAllEventsType();
            if (tripDetails.TripsEvents != null)
            {
                configuredTripEvents = tripDetails.TripsEvents;
            }

            configuredTripEvents.ForEach(x =>
            {
                x.DisplayName = tripEvents.Where(y => y.TripEventID == x.TripEventID)?.FirstOrDefault()?.DisplayName;
            });

            //Filtering the Non Linked Events.
            tripEvents.RemoveAll(x => configuredTripEvents.Any(y => y.TripEventID == x.TripEventID));
            var lstEventsNotLinked = tripEvents.FindAll(x => x.DisplayName.ToLower().Contains(txtEventNotIncluded.Text.ToLower()));

            //Filtering the Linked Events
            List<TripEvents> lstEventsLinked = configuredTripEvents.FindAll(x => x.TripEventName.ToLower().Contains(txtEventIncluded.Text.ToLower()));

            //Hide and Visible Closetripchecout
            string checkInValue = lstEventsLinked.FirstOrDefault(x => x.DisplayName.Equals(CHECK_IN_KEY))?.TripEventID.ToString();
            if (!string.IsNullOrEmpty(checkInValue) && checkInValue.Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
            {
                chkCloseTrip.Visible = true;
            }
            else
            {
                chkCloseTrip.Visible = false;
            }

            //Binding the Linked Events
            lstEventsIncluded.DataSource = lstEventsLinked.OrderBy(x => x.DisplayName).ToList();
            lstEventsIncluded.DataTextField = "DisplayName";
            lstEventsIncluded.DataValueField = "TripEventID";
            lstEventsIncluded.DataBind();

            //Binding the Non Linked Events
            lstEventsNotIncluded.DataSource = lstEventsNotLinked.OrderBy(x => x.DisplayName).ToList();
            lstEventsNotIncluded.DataTextField = "DisplayName";
            lstEventsNotIncluded.DataValueField = "TripEventID";
            lstEventsNotIncluded.DataBind();
        }

        #endregion

        #region " Event List Box "

        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            MoveTripStartEventItems(true, GetLstEventsNotIncluded());
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            MoveAllEventItems(true);
        }

        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            MoveTripStartEventItems(false, GetLstEventsNotIncluded());
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            MoveAllEventItems(false);
        }

        private ListBox GetLstEventsNotIncluded()
        {
            return lstEventsNotIncluded;
        }

        private ListBox GetlstEventsIncluded()
        {
            return lstEventsIncluded;
        }

        private void MoveTripStartEventItems(bool isAdd, ListBox lstEventsNotIncluded)
        {
            try
            {
                ClearSearchText();
                if (isAdd)// means if you add items to the right box
                {
                    for (int i = lstEventsNotIncluded.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstEventsNotIncluded.Items[i].Selected)
                        {
                            if (lstEventsNotIncluded.Items[i].Value.Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
                            {
                                chkCloseTrip.Checked = true;
                                chkCloseTrip.Visible = true;
                            }
                            lstEventsIncluded.Items.Add(lstEventsNotIncluded.Items[i]);
                            lstEventsIncluded.ClearSelection();
                            lstEventsNotIncluded.Items.Remove(lstEventsNotIncluded.Items[i]);
                        }
                    }
                    SortListItems(GetlstEventsIncluded());
                }
                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = lstEventsIncluded.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstEventsIncluded.Items[i].Selected)
                        {
                            if (lstEventsIncluded.Items[i].Value.Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
                            {
                                chkCloseTrip.Checked = false;
                                chkCloseTrip.Visible = false;
                            }
                            lstEventsNotIncluded.Items.Add(lstEventsIncluded.Items[i]);
                            lstEventsNotIncluded.ClearSelection();
                            lstEventsIncluded.Items.Remove(lstEventsIncluded.Items[i]);
                        }
                    }
                    SortListItems(GetLstEventsNotIncluded());
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void MoveAllEventItems(bool isAddAll)
        {
            try
            {
                ClearSearchText();
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = lstEventsNotIncluded.Items.Count - 1; i >= 0; i--)
                    {
                        lstEventsIncluded.Items.Add(lstEventsNotIncluded.Items[i]);
                        lstEventsIncluded.ClearSelection();
                        lstEventsNotIncluded.Items.Remove(lstEventsNotIncluded.Items[i]);
                    }
                    chkCloseTrip.Checked = true;
                    chkCloseTrip.Visible = true;
                    SortListItems(GetlstEventsIncluded());
                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = lstEventsIncluded.Items.Count - 1; i >= 0; i--)
                    {
                        lstEventsNotIncluded.Items.Add(lstEventsIncluded.Items[i]);
                        lstEventsNotIncluded.ClearSelection();
                        lstEventsIncluded.Items.Remove(lstEventsIncluded.Items[i]);
                    }
                    chkCloseTrip.Checked = false;
                    chkCloseTrip.Visible = false;
                    SortListItems(GetLstEventsNotIncluded());
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void SortListItems(ListBox listBoxId)
        {
            List<ListItem> list = new List<ListItem>();

            foreach (ListItem li in listBoxId.Items)
            {
                list.Add(li);
            }

            List<ListItem> sorted = list.OrderBy(x => x.Text).ToList();

            listBoxId.Items.Clear();
            foreach (ListItem li in sorted)
            {
                listBoxId.Items.Add(li);
            }
        }

        #endregion

        #region " CRUD Operation Events "

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string errorMsg = string.Empty;
                if (!ValidateTripStartSetup(out errorMsg))
                {
                    lblErrorMsg.Text = errorMsg;
                    lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                else
                {
                    long selectedTripID = Convert.ToInt64(lstTrips.SelectedValue);
                    InsertUpdateTripStartData(GetTripStartModelData(), selectedTripID, IsTripStartCreate);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        private TripStart GetTripStartModelData()
        {
            TripStart tripStart = new TripStart();
           
            //Get selected event list
            var tripEventsList = new List<TripEvents>();
            foreach (ListItem item in lstEventsIncluded.Items)
            {
                if (long.TryParse(item.Value, out long tripEventId))
                {
                    if (tripEventId.ToString().Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
                    {
                        tripStart.CloseAtCheckout = chkCloseTrip.Checked;
                    }
                    tripEventsList.Add(new TripEvents() { TripEventID = tripEventId });
                }
            }

            tripStart.TripsEvents = tripEventsList;

            return tripStart;
        }

        #endregion

        #region " API Functions "

        private TripStart GetTripStartDetailsFromAPIById(long selectedTripID)
        {
            TripStart tripStart = new TripStart();
            if (selectedTripID > 0)
            {
                tripStart = ApiHelper.RestApiAccess.GetTripStartById(selectedTripID);
            }
            return tripStart;
        }

        private void InsertUpdateTripStartData(TripStart tripStart, long selectedTripID, bool isCreateOnly)
        {
            long result = 0;
            tripStart.TripId = selectedTripID;
            if (isCreateOnly)
            {
                result = ApiHelper.RestApiAccess.CreateTripStart(tripStart);
                hdnSelectedTripId.Value = selectedTripID.ToString();
                uc_ManageTripTabs.DoLinkActivation("btnTripCriteria", isSaveRedirect: true);
            }
            else if (!isCreateOnly)
            {
                result = ApiHelper.RestApiAccess.UpdateTripStart(selectedTripID, tripStart);
            }

            if (result == -1)
            {
                lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                lblErrorMsg.Text = Localize("Error_InSaving");
            }
            else
            {
                hdnSelectedTripId.Value = result.ToString();
                lstTrips.SelectedItem.Value = result.ToString();
                lstTrips_SelectedIndexChanged(null, null);
                lblErrorMsg.Text = Localize("TripStart_Save_Msg");
                lblErrorMsg.ForeColor = System.Drawing.Color.Green;

            }
        }

        #endregion
    } 
}