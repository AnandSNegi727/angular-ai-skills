using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Manager;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.CommonBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using EBBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EBBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using ATI.Loyalty.Common.Shared.Utilities;
using HA.HALo.WebApp.CommonHelper;
using HA.HALo.WebApp.Utils;
using HA.Flex.DAL;
using ATI.Loyalty.WebApp.Common;
using TripsModelsRef = Ati.Buckets.Models.BO.TripConfiguration;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageTripStartSetup : BasePage
    {
        #region " Variable, Properties and View State "

        string balance_AdjustmentValue = "7";
        string checkIn_Value = "5";
        const string BUCKET_VIEWS = "BucketsViews";
        const string BUCKET_INFO_KEY = "BucketInfo";
        const string USER_SESSION_DATA = "UserSessionData";
        public static bool IsTripStartCreate { get; set; }

        enum ActiveFilter { Active, Inactive, All }
        private List<TripsModelsRef.TripEvents> includedEvents
        {
            get { return (List<TripsModelsRef.TripEvents>)Session["includedEvents"]; }
            set { Session["includedEvents"] = value; }
        }

        private List<TripsModelsRef.BucketEvents> includedBucketViews
        {
            get { return (List<TripsModelsRef.BucketEvents>)Session["includedBuckets"]; }
            set { Session["includedBuckets"] = value; }
        }

        private List<EBBucketViewInfo> _bucketViewCollection
        {
            get
            {
                List<EBBucketViewInfo> extendedBVList = ViewState[BUCKET_VIEWS] as List<EBBucketViewInfo>;
                if (extendedBVList.IsNullOrEmpty())
                {
                    var bucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews();
                    extendedBVList = this.GetValidBucketViews(bucketViewCollection, this._bucketInfoCollection, WebAppPageHelper.GetPropertyDateTime(this.DefaultPropertyId));
                    ViewState[BUCKET_VIEWS] = extendedBVList;
                }

                return extendedBVList;
            }
            set
            {
                ViewState[BUCKET_VIEWS] = value;
            }
        }

        private List<EBBucketInfo> _bucketInfoCollection
        {
            get
            {
                List<EBBucketInfo> bucketInfos = ViewState[BUCKET_INFO_KEY] as List<EBBucketInfo>;
                if (bucketInfos.IsNullOrEmpty())
                {
                    bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                    ViewState[BUCKET_INFO_KEY] = bucketInfos;
                }

                return bucketInfos;
            }
            set
            {
                ViewState[BUCKET_INFO_KEY] = value;
            }
        }

        private long DefaultPropertyId
        {
            get
            {
                long.TryParse(Session[Loyalty.Common.Shared.GlobalConstants.DEFAULTPROP].ToString(), out long propertyId);
                return propertyId;
            }
        }

        public long SelectedTripId { get; set; }

        TripConfigManager objTripConfigMgr = new TripConfigManager();
        #endregion

        #region " Page Events "

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["trpId"] != null
                    && long.TryParse(Request.QueryString["trpId"], out long tripId))
                {
                    SelectedTripId = tripId;
                }
                BindTripData();
                lstTrips.SelectedValue = SelectedTripId.ToString();
                lstTrips_SelectedIndexChanged(null, null);
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindTripData();
        }

        protected void lstTrips_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //Reset All the Controls
                ResetAndBindControls();

                //Get the Selected Trip Details
                long selectedTripID = Convert.ToInt64(lstTrips.SelectedValue);
                TripsModelsRef.TripStart tripDetails = GetTripStartDetailsFromAPIById(selectedTripID);
                if (tripDetails != null)
                {
                    txtTripStartTripName.Text = txtTripStartTripName.ToolTip = tripDetails.Name;
                    txtTripStartTripDescription.Text = txtTripStartTripDescription.ToolTip = tripDetails.Description;
                    txtTripStartTripType.Text = txtTripStartTripType.ToolTip = tripDetails.TripTypeName;
                    chkCloseTrip.Checked = tripDetails.CloseAtCheckout;
                    IsTripStartCreate = true;

                    //Bind Events
                    if (tripDetails.TripsEvents.Count > 0)
                    {
                        IsTripStartCreate = false;
                        ApplyEventFilter(tripDetails);
                    }

                    //Bind Bucketfilter
                    if (tripDetails.BucketEvents.Count > 0)
                    {
                        ApplyBucketEventFilter(tripDetails);
                        EnableDisableBuckets(true);
                    }
                }

                btnSave.Enabled = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetAndBindControls();
        }

        #endregion

        #region " Page level functions "

        private void BindTripData()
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
                        trip.Name = $"{trip.Name} ({trip.SortOrder})";
                        tripDefinitions.Add(trip);
                    }
                }

                lstTrips.DataSource = tripDefinitions.OrderBy(t => t.SortOrder);
                lstTrips.DataTextField = "Name";
                lstTrips.DataValueField = "ID";
                lstTrips.DataBind();

                ResetAndBindControls();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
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
                errorMsg = "Please select trip to save trip start.";
            }
            else if (lstEventsIncluded.Items.Count == 0)
            {
                isValidated = false;
                errorMsg = "Trip Start cannot be saved since it has no configured events. Kindly select event(s).";
            }
            else if (lstEventsIncluded.Items.Count > 0)
            {
                if (lstEventsIncluded.Items.Cast<ListItem>().Any(x => x.Value.Equals(balance_AdjustmentValue, StringComparison.InvariantCultureIgnoreCase)) && lstBucketsIncluded.Items.Count == 0)
                {
                    isValidated = false;
                    errorMsg = "Trip Start cannot be saved since it has no configured buckets. Kindly select bucket(s).";
                }
            }
            return isValidated;
        }

        private void ResetAndBindControls()
        {
            includedEvents = new List<TripsModelsRef.TripEvents>();
            includedBucketViews = new List<TripsModelsRef.BucketEvents>();

            txtEventNotIncluded.Text = string.Empty;
            txtEventIncluded.Text = string.Empty;
            txtNotIncludedBuckets.Text = string.Empty;
            txtIncludedBuckets.Text = string.Empty;
            lblErrorMsg.Text = String.Empty;

            //to do need to create API for this
            var tripEvents = objTripConfigMgr.GetEvents();

            if (tripEvents != null)
            {
                List<LookupInfo> lookupInfos = new List<LookupInfo>();

                tripEvents.ForEach(a =>
                {
                    lookupInfos.Add(
                         new LookupInfo()
                         {
                             ID = a.TripEventID,
                             Name = a.Name
                         });
                });

                lstEventsNotIncluded.DataSource = lookupInfos.OrderBy(x => x.Name).ToList();
                lstEventsNotIncluded.DataTextField = "Name";
                lstEventsNotIncluded.DataValueField = "ID";
                lstEventsNotIncluded.DataBind();
                balance_AdjustmentValue = lookupInfos.FirstOrDefault(x => x.Name.Equals("Balance Adjustment"))?.ID.ToString();
                checkIn_Value = lookupInfos.FirstOrDefault(x => x.Name.Equals("Check In"))?.ID.ToString();
            }

            //Remove the Selected Events
            lstEventsIncluded.Items.Clear();
            chkCloseTrip.Checked = false;
            chkCloseTrip.Visible = false;

            //Remove the Selected Buckets
            lstBucketsIncluded.Items.Clear();
            EnableDisableBuckets(false);

            lstBucketsNotIncluded.DataSource = _bucketViewCollection.OrderBy(x => x.DisplayName).ToList() ?? new List<EBBucketViewInfo>();
            lstBucketsNotIncluded.DataTextField = "DisplayName";
            lstBucketsNotIncluded.DataValueField = "Id";
            lstBucketsNotIncluded.DataBind();

            btnSave.Enabled = false;
        }

        private void EnableDisableBuckets(bool enable)
        {
            pnlFltrBuckts.Enabled = enable;
        }

        private void ApplyEventFilter(TripsModelsRef.TripStart tripDetails)
        {
            List<TripsModelsRef.TripEvents> configuredTripEvents = new List<TripsModelsRef.TripEvents>();

            //Get all the Trip Events from Master Table.
            var tripEvents = objTripConfigMgr.GetEvents();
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
            List<TripsModelsRef.TripEvents> lstEventsLinked = configuredTripEvents.FindAll(x => x.TripEventName.ToLower().Contains(txtEventIncluded.Text.ToLower()));

            //Hide and Visible Closetripchecout
            string checkInValue = lstEventsLinked.FirstOrDefault(x => x.DisplayName.Equals("Check In"))?.TripEventID.ToString();
            if (!string.IsNullOrEmpty(checkInValue) && checkInValue.Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
            {
                chkCloseTrip.Visible = true;
            }
            else
            {
                chkCloseTrip.Visible = false;
            }

            //Binding the Linked Events
            lstEventsIncluded.DataSource = lstEventsLinked.OrderBy(x => x.TripEventName).ToList();
            lstEventsIncluded.DataTextField = "DisplayName";
            lstEventsIncluded.DataValueField = "TripEventID";
            lstEventsIncluded.DataBind();

            //Binding the Non Linked Events
            lstEventsNotIncluded.DataSource = lstEventsNotLinked.OrderBy(x => x.Name).ToList();
            lstEventsNotIncluded.DataTextField = "DisplayName";
            lstEventsNotIncluded.DataValueField = "TripEventID";
            lstEventsNotIncluded.DataBind();
        }

        private void ApplyBucketEventFilter(TripsModelsRef.TripStart tripDetails)
        {
            List<TripsModelsRef.BucketEvents> mappedBuckets = new List<TripsModelsRef.BucketEvents>();

            //Get all the Trip Events from Master Table.
            List<BucketViewInfo> bucketViews = _bucketViewCollection ?? new List<EBBucketViewInfo>();
            if (tripDetails.BucketEvents != null)
            {
                mappedBuckets = tripDetails.BucketEvents;
            }
            else
            {
                mappedBuckets = includedBucketViews;
            }
            //Filtering the Non Linked Events.
            bucketViews.RemoveAll(x => mappedBuckets.Any(y => y.BucketViewID == x.Id));
            List<BucketViewInfo> bucketNotIncluded = bucketViews.FindAll(x => x.Name.ToLower().Contains(txtNotIncludedBuckets.Text.ToLower()));

            //Filtering the Linked Events
            List<TripsModelsRef.BucketEvents> mappedLstBucketsIncluded = mappedBuckets.FindAll(x => x.TripBucketViewName.ToLower().Contains(txtIncludedBuckets.Text.ToLower()));

            //Binding the Linked Events
            lstBucketsIncluded.DataSource = mappedLstBucketsIncluded.OrderBy(x => x.TripBucketViewName).ToList();
            lstBucketsIncluded.DataTextField = "TripBucketViewName";
            lstBucketsIncluded.DataValueField = "BucketViewID";
            lstBucketsIncluded.DataBind();

            //Binding the Non Linked Events
            lstBucketsNotIncluded.DataSource = bucketNotIncluded.OrderBy(x => x.DisplayName).ToList();
            lstBucketsNotIncluded.DataTextField = "DisplayName";
            lstBucketsNotIncluded.DataValueField = "Id";
            lstBucketsNotIncluded.DataBind();
        }

        public List<EBBucketViewInfo> GetValidBucketViews(List<EBBucketViewInfo> extendedBucketViewList, List<EBBucketInfo> allbuckets, DateTime propertyDateTime)
        {
            extendedBucketViewList = extendedBucketViewList.Where(b => b.IsActive && (!b.PrimaryBucketViewId.HasValue || b.PrimaryBucketViewId == 0)).ToList();
            Loyalty.Common.Shared.Entity.ValidateBucketViewRequest request = new Loyalty.Common.Shared.Entity.ValidateBucketViewRequest()
            {
                BucketViewsToValidate = extendedBucketViewList,
                Buckets = allbuckets,
                BucketViewAdGroups = null,
                BucketStatuses = new[] { BucketStatus.NotStarted, BucketStatus.Active },
                CurrentPropertyDateTime = propertyDateTime,
                ExcludeDComp = false,
                ExcludeFreePlayBuckets = false,
                ExcludePromo = false,
                ExcludeTierPoint = false
            };

            var response = Loyalty.Common.Data.BucketsApiHelper.BucketViewsHelper.Instance().ValidateBucketViews(request);
            extendedBucketViewList = response.ValidBucketViews;
            return extendedBucketViewList;
        }

        private List<LookupInfo> GetBucketInfo()
        {
            List<LookupInfo> list = new List<LookupInfo>();
            if (_bucketViewCollection != null)
            {
                _bucketViewCollection.ForEach(item =>
                {
                    LookupInfo bucket = new LookupInfo
                    {
                        Active = item.IsActive,
                        DisplayName = item.DisplayName,
                        Name = item.DisplayName,
                        ID = item.Id
                    };
                    list.Add(bucket);
                });

                if (list != null)
                {
                    list.OrderBy(l => l.Name);
                }
            }
            return list;
        }

        #endregion

        #region " List Box Events "

        #region Event List Box
        /// <summary>
        /// Handles the Click event of the btnRemoveAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            while (lstEventsIncluded.Items.Count != 0)
            {
                for (int i = 0; i < lstEventsIncluded.Items.Count; i++)
                {
                    lstEventsNotIncluded.Items.Add(lstEventsIncluded.Items[i]);
                    lstEventsIncluded.Items.Remove(lstEventsIncluded.Items[i]);
                    includedEvents = new List<TripsModelsRef.TripEvents>();
                }
            }
            includedBucketViews = new List<TripsModelsRef.BucketEvents>();
            chkCloseTrip.Checked = false;
            chkCloseTrip.Visible = false;
            EnableDisableBuckets(false);
            ApplyBucketEventFilter(new TripsModelsRef.TripStart());
        }

        /// <summary>
        /// Handles the Click event of the btnRemoveOne control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            for (int i = lstEventsIncluded.Items.Count - 1; i >= 0; i--)
            {
                if (lstEventsIncluded.Items[i].Selected)
                {
                    if (lstEventsIncluded.Items[i].Value == balance_AdjustmentValue)
                    {
                        includedBucketViews = new List<TripsModelsRef.BucketEvents>();
                        EnableDisableBuckets(false);
                        ApplyBucketEventFilter(new TripsModelsRef.TripStart());
                    }
                    if (lstEventsIncluded.Items[i].Value.Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
                    {
                        chkCloseTrip.Checked = false;
                        chkCloseTrip.Visible = false;
                    }
                    ListItem item = lstEventsIncluded.Items[i];
                    lstEventsNotIncluded.Items.Add(item);
                    lstEventsNotIncluded.ClearSelection();
                    lstEventsIncluded.Items.Remove(item);
                    includedEvents.Remove(includedEvents.Where(a => a.TripEventID == Convert.ToInt64(item.Value)).FirstOrDefault());
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAddOne control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            lblErrorMsg.Text = string.Empty;
            for (int i = lstEventsNotIncluded.Items.Count - 1; i >= 0; i--)
            {
                if (lstEventsNotIncluded.Items[i].Selected)
                {
                    lstEventsIncluded.Items.Add(lstEventsNotIncluded.Items[i]);
                    if (lstEventsNotIncluded.Items[i].Value.Equals(balance_AdjustmentValue))
                    {
                        includedBucketViews = new List<TripsModelsRef.BucketEvents>();
                        List<BucketViewInfo> buckketViewInfo = _bucketViewCollection ?? new List<EBBucketViewInfo>();
                        foreach (var bucketView in buckketViewInfo)
                        {
                            includedBucketViews.Add(new TripsModelsRef.BucketEvents { BucketViewID = bucketView.Id, TripBucketViewName = bucketView.DisplayName });
                        }
                        EnableDisableBuckets(true);
                        ApplyBucketEventFilter(new TripsModelsRef.TripStart());
                    }
                    if (lstEventsNotIncluded.Items[i].Value.Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
                    {
                        chkCloseTrip.Checked = true;
                        chkCloseTrip.Visible = true;
                    }
                    includedEvents.Add(new TripsModelsRef.TripEvents() { TripEventName = lstEventsNotIncluded.Items[i].Text, TripEventID = Convert.ToInt64(lstEventsNotIncluded.Items[i].Value) });
                    lstEventsIncluded.ClearSelection();
                    lstEventsNotIncluded.Items.Remove(lstEventsNotIncluded.Items[i]);
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAddAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            lblErrorMsg.Text = string.Empty;
            while (lstEventsNotIncluded.Items.Count != 0)
            {
                for (int i = 0; i < lstEventsNotIncluded.Items.Count; i++)
                {
                    lstEventsIncluded.Items.Add(lstEventsNotIncluded.Items[i]);
                    includedEvents.Add(new TripsModelsRef.TripEvents() { TripEventName = lstEventsNotIncluded.Items[i].Text, TripEventID = Convert.ToInt64(lstEventsNotIncluded.Items[i].Value) });
                    lstEventsNotIncluded.Items.Remove(lstEventsNotIncluded.Items[i]);
                }
            }
            includedBucketViews = new List<TripsModelsRef.BucketEvents>();
            List<BucketViewInfo> buckketViewInfo = _bucketViewCollection ?? new List<EBBucketViewInfo>();
            foreach (var bucketView in buckketViewInfo)
            {
                includedBucketViews.Add(new TripsModelsRef.BucketEvents { BucketViewID = bucketView.Id, TripBucketViewName = bucketView.DisplayName });
            }
            chkCloseTrip.Checked = true;
            chkCloseTrip.Visible = true;
            EnableDisableBuckets(true);
            ApplyBucketEventFilter(new TripsModelsRef.TripStart());
        }
        #endregion

        #region Bucket List Box 
        protected void imgAddOne_Click(object sender, EventArgs e)
        {
            lblErrorMsg.Text = string.Empty;
            for (int i = lstBucketsNotIncluded.Items.Count - 1; i >= 0; i--)
            {
                if (lstBucketsNotIncluded.Items[i].Selected)
                {
                    lstBucketsIncluded.Items.Add(lstBucketsNotIncluded.Items[i]);
                    includedBucketViews.Add(new TripsModelsRef.BucketEvents() { TripBucketViewName = lstBucketsNotIncluded.Items[i].Text, BucketViewID = Convert.ToInt32(lstBucketsNotIncluded.Items[i].Value) });
                    lstBucketsIncluded.ClearSelection();
                    lstBucketsNotIncluded.Items.Remove(lstBucketsNotIncluded.Items[i]);
                }
            }
        }

        protected void imgAddAll_Click(object sender, EventArgs e)
        {
            lblErrorMsg.Text = string.Empty;
            while (lstBucketsNotIncluded.Items.Count != 0)
            {
                for (int i = 0; i < lstBucketsNotIncluded.Items.Count; i++)
                {
                    lstBucketsIncluded.Items.Add(lstBucketsNotIncluded.Items[i]);
                    includedBucketViews.Add(new TripsModelsRef.BucketEvents() { TripBucketViewName = lstBucketsNotIncluded.Items[i].Text, BucketViewID = Convert.ToInt32(lstBucketsNotIncluded.Items[i].Value) });
                    lstBucketsNotIncluded.Items.Remove(lstBucketsNotIncluded.Items[i]);
                }
            }

            EnableDisableBuckets(true);
        }

        protected void imgRemoveOne_Click(object sender, EventArgs e)
        {
            for (int i = lstBucketsIncluded.Items.Count - 1; i >= 0; i--)
            {
                if (lstBucketsIncluded.Items[i].Selected)
                {
                    ListItem item = lstBucketsIncluded.Items[i];
                    lstBucketsNotIncluded.Items.Add(item);
                    lstBucketsNotIncluded.ClearSelection();
                    lstBucketsIncluded.Items.Remove(item);
                    includedBucketViews.Remove(includedBucketViews.Where(a => a.BucketViewID == Convert.ToInt64(item.Value)).FirstOrDefault());
                }
            }
        }

        protected void imgRemoveAll_Click(object sender, EventArgs e)
        {
            while (lstBucketsIncluded.Items.Count != 0)
            {
                for (int i = 0; i < lstBucketsIncluded.Items.Count; i++)
                {
                    lstBucketsNotIncluded.Items.Add(lstBucketsIncluded.Items[i]);
                    lstBucketsIncluded.Items.Remove(lstBucketsIncluded.Items[i]);
                    includedBucketViews = new List<TripsModelsRef.BucketEvents>();
                }
            }
        }
        #endregion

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
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        private TripsModelsRef.TripStart GetTripStartModelData()
        {
            HA.HALo.WebApp.Entity.SessionInfo sessionInfo = null;
            if (Session[USER_SESSION_DATA] != null)
            {
                sessionInfo = (HA.HALo.WebApp.Entity.SessionInfo)Session[USER_SESSION_DATA];
            }

            TripsModelsRef.TripStart tripStart = new TripsModelsRef.TripStart();


            if (Session[USER_SESSION_DATA] != null)
            {
                sessionInfo = (HA.HALo.WebApp.Entity.SessionInfo)Session[USER_SESSION_DATA];
                tripStart.CreatedBy = sessionInfo.LoginName;
                tripStart.CreatedDate = DateTime.Now.ToString();
            }

            //Get selected event list
            var tripEventsList = new List<TripsModelsRef.TripEvents>();
            foreach (ListItem item in lstEventsIncluded.Items)
            {
                if (long.TryParse(item.Value, out long tripEventId))
                {
                    if (tripEventId.ToString().Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
                    {
                        tripStart.CloseAtCheckout = chkCloseTrip.Checked;
                    }
                    tripEventsList.Add(new TripsModelsRef.TripEvents() { TripEventID = tripEventId });
                }
            }

            //Get selected bucket list
            var tripBucketList = new List<TripsModelsRef.BucketEvents>();
            foreach (ListItem item in lstBucketsIncluded.Items)
            {
                if (int.TryParse(item.Value, out int tripBucketId))
                {
                    tripBucketList.Add(new TripsModelsRef.BucketEvents() { BucketViewID = tripBucketId });
                }
            }

            tripStart.TripsEvents = tripEventsList;
            tripStart.BucketEvents = tripBucketList;

            return tripStart;
        }
        #endregion

        #region " API Functions "

        private TripsModelsRef.TripStart GetTripStartDetailsFromAPIById(long selectedTripID)
        {
            TripsModelsRef.TripStart tripStart;
            return tripStart = ApiHelper.RestApiAccess.GetTripStartById(selectedTripID);
        }

        private long InsertUpdateTripStartData(TripsModelsRef.TripStart tripStart, long selectedTripID, bool isCreateOnly)
        {
            long result = -1;
            tripStart.TripId = selectedTripID;
            if (isCreateOnly)
            {
                result = ApiHelper.RestApiAccess.CreateTripStart(tripStart);
            }
            else if (!isCreateOnly)
            {
                result = ApiHelper.RestApiAccess.UpdateTripStart(selectedTripID, tripStart);
            }

            if (result == -1)
            {
                lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                lblErrorMsg.Text = "Please check log.Some error occurred.";
            }
            else
            {
                lstTrips.SelectedItem.Value = result.ToString();
                lstTrips_SelectedIndexChanged(null, null);
                lblErrorMsg.Text = "Trip Start saved Successfully.";
                lblErrorMsg.ForeColor = System.Drawing.Color.Green;
            }
            return result;
        }

        #endregion
    }
}