using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using EBBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EBBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.WebApp.Common;
using TripsModelsRef = Ati.Buckets.Models.BO.TripConfiguration;
using BUSINESS.Utility;
using BUSINESS.Enums;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Authentication;
using System.Data;
using System.Text;
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using BUSINESS.ExtendedBucketModels;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageTripDetailedView : BasePage
    {
        //TO DO- will remove commented code which is not required for Detailed View Just UI is updated

        #region " Variable, Properties and View State "

        //string balance_AdjustmentValue = "7";
        //string checkIn_Value = "5";
        //const string BUCKET_VIEWS = "BucketsViews";
        //const string BUCKET_INFO_KEY = "BucketInfo";
        //const string USER_SESSION_DATA = "UserSessionData";

        //const string TRIP_SESSION_EVENTS = "includedEvents";
        //const string TRIP_SESSION_BUCKETS = "includedBuckets";
        //const string BALANCE_ADJUSTMENT_KEY = "Balance Adjustment";
        //const string CHECK_IN_KEY = "Check In";
        //public static bool IsTripStartCreate { get; set; }

        //enum ActiveFilter { Active, Inactive, All }
        //private List<TripsModelsRef.TripEvents> includedEvents
        //{
        //    get { return (List<TripsModelsRef.TripEvents>)Session[TRIP_SESSION_EVENTS]; }
        //    set { Session[TRIP_SESSION_EVENTS] = value; }
        //}

        //private List<TripsModelsRef.BucketEvents> includedBucketViews
        //{
        //    get { return (List<TripsModelsRef.BucketEvents>)Session[TRIP_SESSION_BUCKETS]; }
        //    set { Session[TRIP_SESSION_BUCKETS] = value; }
        //}

        //private List<EBBucketInfo> _bucketInfoCollection
        //{
        //    get
        //    {
        //        List<EBBucketInfo> bucketInfos = ViewState[BUCKET_INFO_KEY] as List<EBBucketInfo>;
        //        if (bucketInfos.IsNullOrEmpty())
        //        {
        //            bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
        //            ViewState[BUCKET_INFO_KEY] = bucketInfos;
        //        }

        //        return bucketInfos;
        //    }
        //    set
        //    {
        //        ViewState[BUCKET_INFO_KEY] = value;
        //    }
        //}

        //public long SelectedTripId { get; set; }

        //TripConfigManager objTripConfigMgr = new TripConfigManager();
        #endregion

        #region " Page Events "

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAndResetPageControls();
            }
        }

        //protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    BindTripData();
        //    ResetAndBindControls();
        //}

        //protected void lstTrips_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        //Reset All the Controls
        //        ResetAndBindControls();

        //        //Get the Selected Trip Details
        //        long selectedTripID = 0;
        //        if (!string.IsNullOrEmpty(lstTrips.SelectedValue))
        //        {
        //            selectedTripID = Convert.ToInt64(lstTrips.SelectedValue);
        //        }
        //        TripsModelsRef.TripStart tripDetails = GetTripStartDetailsFromAPIById(selectedTripID);
        //        if (tripDetails != null && !string.IsNullOrEmpty(tripDetails.Name))
        //        {
        //            txtTripStartTripName.Text = txtTripStartTripName.ToolTip = tripDetails.Name;
        //            txtTripStartTripDescription.Text = txtTripStartTripDescription.ToolTip = tripDetails.Description;
        //            txtTripStartTripType.Text = txtTripStartTripType.ToolTip = tripDetails.TripTypeName;
        //            chkCloseTrip.Checked = tripDetails.CloseAtCheckout;
        //            IsTripStartCreate = true;

        //            //Bind Events
        //            if (tripDetails.TripsEvents.Count > 0)
        //            {
        //                IsTripStartCreate = false;
        //                ApplyEventFilter(tripDetails);
        //            }

        //            //Bind Bucketfilter
        //            if (tripDetails.BucketEvents.Count > 0)
        //            {
        //                ApplyBucketEventFilter(tripDetails);
        //                EnableDisableBuckets(true);
        //            }
        //            btnSave.Enabled = true;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
        //    }
        //}

        //protected void btnCancel_Click(object sender, EventArgs e)
        //{
        //    lstTrips_SelectedIndexChanged(null, null);
        //}

        #endregion

        #region " Page level functions "

        //public bool IsTripStartChanged()
        //{
        //    bool isChanged = false;
        //    try
        //    {
        //        if (lstTrips.SelectedIndex >= 0)
        //        {
        //            TripsModelsRef.TripStart tripStart = ApiHelper.RestApiAccess.GetTripStartById(Convert.ToInt64(lstTrips.SelectedValue));
        //            if (tripStart != null)
        //            {
        //                if (!tripStart.CloseAtCheckout.Equals(chkCloseTrip.Checked)
        //                    || IsEventChanged(tripStart.TripsEvents)
        //                    || IsBucketChanged(tripStart.BucketEvents))
        //                {
        //                    isChanged = true;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

        //    }
        //    return isChanged;
        //}

        //private bool IsEventChanged(List<TripsModelsRef.TripEvents> tripEvents)
        //{
        //    var isEventsChanged = false;
        //    if (lstEventsIncluded.Items.Count != tripEvents.Count) { isEventsChanged = true; return isEventsChanged; }

        //    foreach (ListItem item in lstEventsIncluded.Items)
        //    {
        //        long.TryParse(item.Value, out long id);
        //        if (tripEvents.Any(p => p.TripEventID != id))
        //        {
        //            isEventsChanged = true;
        //            break;
        //        }
        //    }
        //    return isEventsChanged;

        //}

        //private bool IsBucketChanged(List<TripsModelsRef.BucketEvents> bucketEvents)
        //{
        //    var isBucketChanged = false;
        //    if (lstBucketsIncluded.Items.Count != bucketEvents.Count) { isBucketChanged = true; return isBucketChanged; }

        //    foreach (ListItem item in lstBucketsIncluded.Items)
        //    {
        //        long.TryParse(item.Value, out long id);
        //        if (bucketEvents.Any(p => p.BucketViewID != id))
        //        {
        //            isBucketChanged = true;
        //            break;
        //        }
        //    }
        //    return isBucketChanged;

        //}
        //private void BindTripData()
        //{
        //    try
        //    {
        //        var trips = ApiHelper.RestApiAccess.GetAllTrips();
        //        List<TripsModelsRef.TripDefinition> tripDefinitions = new List<TripsModelsRef.TripDefinition>();

        //        if (!string.IsNullOrEmpty(txtFilter.Text)) trips = trips.FindAll(x => x.Name.ToLower().Contains(txtFilter.Text.ToLower()));
        //        switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text.ToString()))
        //        {
        //            case ActiveFilter.Active:
        //                trips = trips.FindAll(x => x.Active);
        //                break;
        //            case ActiveFilter.Inactive:
        //                trips = trips.FindAll(x => !x.Active);
        //                break;
        //            case ActiveFilter.All:
        //                break;
        //        }

        //        if (trips != null && trips.Count > 0)
        //        {
        //            foreach (var trip in trips)
        //            {
        //                trip.Name = $"{trip.Name} ({trip.SortOrder})";
        //                tripDefinitions.Add(trip);
        //            }
        //        }

        //        lstTrips.DataSource = tripDefinitions.OrderBy(t => t.SortOrder);
        //        lstTrips.DataTextField = "Name";
        //        lstTrips.DataValueField = "ID";
        //        lstTrips.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
        //    }
        //}

        //private bool ValidateTripStartSetup(out string errorMsg)
        //{
        //    bool isValidated = true;
        //    errorMsg = string.Empty;
        //    if (string.IsNullOrEmpty(txtTripStartTripName.Text) &&
        //        string.IsNullOrEmpty(txtTripStartTripDescription.Text) &&
        //        string.IsNullOrEmpty(txtTripStartTripType.Text))
        //    {
        //        isValidated = false;
        //        errorMsg = Localize("Trip_Select_Validation");
        //    }
        //    else if (lstEventsIncluded.Items.Count == 0)
        //    {
        //        isValidated = false;
        //        errorMsg = Localize("Event_Select_Validation");
        //    }
        //    else if (lstEventsIncluded.Items.Count > 0)
        //    {
        //        if (lstEventsIncluded.Items.Cast<ListItem>().Any(x => x.Value.Equals(balance_AdjustmentValue, StringComparison.InvariantCultureIgnoreCase)) && lstBucketsIncluded.Items.Count == 0)
        //        {
        //            isValidated = false;
        //            errorMsg = Localize("Bucket_Select_Validation");
        //        }
        //    }
        //    return isValidated;
        //}

        //private void ResetAndBindControls()
        //{
        //    includedEvents = new List<TripsModelsRef.TripEvents>();
        //    includedBucketViews = new List<TripsModelsRef.BucketEvents>();
        //    ClearSearchText();

        //    var tripEvents = ApiHelper.RestApiAccess.GetAllEventsType();

        //    if (tripEvents != null)
        //    {
        //        List<LookupInfo> lookupInfos = new List<LookupInfo>();

        //        tripEvents.ForEach(a =>
        //        {
        //            lookupInfos.Add(
        //                 new LookupInfo()
        //                 {
        //                     ID = a.TripEventID,
        //                     Name = a.DisplayName
        //                 });
        //        });

        //        lstEventsNotIncluded.DataSource = lookupInfos.OrderBy(x => x.Name).ToList();
        //        lstEventsNotIncluded.DataTextField = "Name";
        //        lstEventsNotIncluded.DataValueField = "ID";
        //        lstEventsNotIncluded.DataBind();
        //        balance_AdjustmentValue = lookupInfos.FirstOrDefault(x => x.Name.Equals(BALANCE_ADJUSTMENT_KEY))?.ID.ToString();
        //        checkIn_Value = lookupInfos.FirstOrDefault(x => x.Name.Equals(CHECK_IN_KEY))?.ID.ToString();
        //    }

        //    //Remove the Selected Events
        //    lstEventsIncluded.Items.Clear();
        //    chkCloseTrip.Checked = false;
        //    chkCloseTrip.Visible = false;

        //    //Remove the Selected Buckets
        //    lstBucketsIncluded.Items.Clear();
        //    EnableDisableBuckets(false);

        //    lstBucketsNotIncluded.DataSource = GetAllBucketViews().OrderBy(x => x.DisplayName).ToList() ?? new List<EBBucketViewInfo>();
        //    lstBucketsNotIncluded.DataTextField = "DisplayName";
        //    lstBucketsNotIncluded.DataValueField = "Id";
        //    lstBucketsNotIncluded.DataBind();

        //    btnSave.Enabled = false;
        //}

        //private void ClearSearchText()
        //{
        //    txtFilter.Text = String.Empty;
        //    txtEventNotIncluded.Text = string.Empty;
        //    txtEventIncluded.Text = string.Empty;
        //    txtNotIncludedBuckets.Text = string.Empty;
        //    txtIncludedBuckets.Text = string.Empty;
        //    lblErrorMsg.Text = String.Empty;
        //}

        //private void EnableDisableBuckets(bool enable)
        //{
        //    pnlFltrBuckts.Enabled = enable;
        //}

        //private void ApplyEventFilter(TripsModelsRef.TripStart tripDetails)
        //{
        //    List<TripsModelsRef.TripEvents> configuredTripEvents = new List<TripsModelsRef.TripEvents>();

        //    //Get all the Trip Events from Master Table.
        //    var tripEvents = ApiHelper.RestApiAccess.GetAllEventsType();
        //    if (tripDetails.TripsEvents != null)
        //    {
        //        configuredTripEvents = tripDetails.TripsEvents;
        //    }

        //    configuredTripEvents.ForEach(x =>
        //    {
        //        x.DisplayName = tripEvents.Where(y => y.TripEventID == x.TripEventID)?.FirstOrDefault()?.DisplayName;
        //    });

        //    //Filtering the Non Linked Events.
        //    tripEvents.RemoveAll(x => configuredTripEvents.Any(y => y.TripEventID == x.TripEventID));
        //    var lstEventsNotLinked = tripEvents.FindAll(x => x.DisplayName.ToLower().Contains(txtEventNotIncluded.Text.ToLower()));

        //    //Filtering the Linked Events
        //    List<TripsModelsRef.TripEvents> lstEventsLinked = configuredTripEvents.FindAll(x => x.TripEventName.ToLower().Contains(txtEventIncluded.Text.ToLower()));

        //    //Hide and Visible Closetripchecout
        //    string checkInValue = lstEventsLinked.FirstOrDefault(x => x.DisplayName.Equals(CHECK_IN_KEY))?.TripEventID.ToString();
        //    if (!string.IsNullOrEmpty(checkInValue) && checkInValue.Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
        //    {
        //        chkCloseTrip.Visible = true;
        //    }
        //    else
        //    {
        //        chkCloseTrip.Visible = false;
        //    }

        //    //Binding the Linked Events
        //    lstEventsIncluded.DataSource = lstEventsLinked.OrderBy(x => x.DisplayName).ToList();
        //    lstEventsIncluded.DataTextField = "DisplayName";
        //    lstEventsIncluded.DataValueField = "TripEventID";
        //    lstEventsIncluded.DataBind();

        //    //Binding the Non Linked Events
        //    lstEventsNotIncluded.DataSource = lstEventsNotLinked.OrderBy(x => x.DisplayName).ToList();
        //    lstEventsNotIncluded.DataTextField = "DisplayName";
        //    lstEventsNotIncluded.DataValueField = "TripEventID";
        //    lstEventsNotIncluded.DataBind();
        //}

        //private void ApplyBucketEventFilter(TripsModelsRef.TripStart tripDetails)
        //{
        //    List<TripsModelsRef.BucketEvents> mappedBuckets = new List<TripsModelsRef.BucketEvents>();

        //    //Get all the Trip Events from Master Table.
        //    List<EBBucketViewInfo> bucketViews = new List<EBBucketViewInfo>();
        //    bucketViews = GetAllBucketViews();
        //    if (tripDetails.BucketEvents != null)
        //    {
        //        mappedBuckets = tripDetails.BucketEvents;
        //    }
        //    else
        //    {
        //        mappedBuckets = includedBucketViews;
        //    }
        //    //Filtering the Non Linked Events.
        //    bucketViews.RemoveAll(x => mappedBuckets.Any(y => y.BucketViewID == x.Id));
        //    List<BucketViewInfo> bucketNotIncluded = bucketViews.FindAll(x => x.Name.ToLower().Contains(txtNotIncludedBuckets.Text.ToLower()));

        //    //Filtering the Linked Events
        //    List<TripsModelsRef.BucketEvents> mappedLstBucketsIncluded = mappedBuckets.FindAll(x => x.TripBucketViewName.ToLower().Contains(txtIncludedBuckets.Text.ToLower()));

        //    //Binding the Linked Events
        //    lstBucketsIncluded.DataSource = mappedLstBucketsIncluded.OrderBy(x => x.TripBucketViewName).ToList();
        //    lstBucketsIncluded.DataTextField = "TripBucketViewName";
        //    lstBucketsIncluded.DataValueField = "BucketViewID";
        //    lstBucketsIncluded.DataBind();

        //    //Binding the Non Linked Events
        //    lstBucketsNotIncluded.DataSource = bucketNotIncluded.OrderBy(x => x.DisplayName).ToList();
        //    lstBucketsNotIncluded.DataTextField = "DisplayName";
        //    lstBucketsNotIncluded.DataValueField = "Id";
        //    lstBucketsNotIncluded.DataBind();
        //}

        //private List<EBBucketViewInfo> GetAllBucketViews()
        //{
        //    List<EBBucketViewInfo> bucketViewInfos = new List<EBBucketViewInfo>();
        //    if (_bucketInfoCollection == null)
        //    {
        //        _bucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
        //    }

        //    List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
        //    if (extendedBucketViewList != null)
        //    {
        //        extendedBucketViewList = extendedBucketViewList.Where(x =>
        //            x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
        //        List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> lstValidBucketViews = ValidateBucketViews(extendedBucketViewList);
        //        bucketViewInfos = lstValidBucketViews;
        //    }
        //    return bucketViewInfos;
        //}

        //private List<long> GetAdGroupList()
        //{
        //    List<long> groupList = new List<long>();
        //    SessionInfo objSessionInfo = new SessionInfo();
        //    List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
        //    objSessionInfo = (SessionInfo)Session["UserSessionData"];
        //    if (objSessionInfo != null)
        //    {
        //        AccessControlManager objaccesscontrolmanager = new AccessControlManager();
        //        DataSet dsADUserGroups = null;
        //        if (objSessionInfo.GlobalPrivilege == false)
        //        {
        //            StringBuilder sb = (StringBuilder)Session["LoginProperties"];
        //            dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
        //            if (objSessionInfo.lstActiveDirGrpInfo != null)
        //            {
        //                adGroupList = objSessionInfo.lstActiveDirGrpInfo;
        //            }
        //        }
        //        else
        //        {
        //            dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
        //            if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
        //            {
        //                foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
        //                {
        //                    ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
        //                    groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
        //                    groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
        //                    adGroupList.Add(groupInfo);
        //                }
        //            }
        //        }
        //    }

        //    if (adGroupList != null && adGroupList.Any())
        //    {
        //        List<string> lstADGroups = objSessionInfo.ADGroups.ToString().Split(',').ToList();
        //        if (lstADGroups != null && lstADGroups.Any())
        //        {
        //            foreach (var groupName in lstADGroups)
        //            {
        //                var adGroup = adGroupList.Where(x => x.GroupName == groupName).FirstOrDefault();
        //                if (adGroup != null)
        //                {
        //                    groupList.Add(adGroup.GroupId);
        //                }
        //            }
        //        }
        //    }
        //    return groupList;
        //}
        //private List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        //{
        //    // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
        //    // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

        //    List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = bucketViewsList;

        //    Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
        //    Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
        //    Dictionary<long, bool> dictFreePlay = new Dictionary<long, bool>();
        //    Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
        //    var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));
        //    _bucketInfoCollection.ForEach(bkt =>
        //    {
        //        if (!dictBucketStatus.ContainsKey(bkt.ID))
        //        {
        //            dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
        //        }
        //    });
        //    var bucketViewsWithActiveBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
        //    var consolidatedBucketViews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

        //    consolidatedBucketViews.ForEach(x =>
        //    {
        //        var validBucketInfo = new List<BucketViewBucketInfo>();
        //        x.BucketInfo.ToList().ForEach(y =>
        //        {
        //            if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
        //            {
        //                var lst = new List<int>() { x.Id };
        //                dictBucketViewBucketMapping.Add(y.Id, lst);
        //            }
        //            else
        //            {
        //                dictBucketViewBucketMapping[y.Id].Add(x.Id);
        //            }

        //            if (dictBucketStatus[y.Id])
        //            {
        //                validBucketInfo.Add(y);
        //            }
        //        });
        //        if (validBucketInfo.Any())
        //        {
        //            x.BucketInfo = validBucketInfo;
        //        }
        //    });

        //    var defaultbucketviews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();

        //    defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

        //    defaultbucketviews.AddRange(consolidatedBucketViews);

        //    List<long> adGroupList = GetAdGroupList();

        //    defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

        //    defaultbucketviews.ForEach(x =>
        //    {
        //        int id = x.BucketInfo.FirstOrDefault().Id;
        //        var info = _bucketInfoCollection?.FirstOrDefault(y => y.ID == id);
        //        if (!dictFreePlay.ContainsKey(x.Id))
        //        {
        //            bool isFreeplay = info != null && info.IsFreeplay;
        //            dictFreePlay.Add(x.Id, isFreeplay);
        //        }
        //        if (!dictAuthorisation.ContainsKey(x.Id))
        //        {
        //            bool isFunctionAuth = info != null && info.IsFunctionalAuthorization;
        //            dictAuthorisation.Add(x.Id, isFunctionAuth);
        //        }
        //    });

        //    defaultbucketviews = defaultbucketviews != null ? BucketViewHelper.FilterOutPointInTimeBucketViews(defaultbucketviews) : defaultbucketviews;
        //    Session["FreePlayDict"] = dictFreePlay;
        //    Session["AuthorisationDict"] = dictAuthorisation;
        //    return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        //}

        //private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime, bool IsStarted = false)
        //{
        //    var bucketStatuses = !IsStarted ? new[] { BucketStatus.Active } : new[] { BucketStatus.Started };
        //    (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
        //    return status;
        //}

        private void BindAndResetPageControls()
        {
            ResetAllControls();
            BindPropertyGroup();
            BindPeriodAttributes();
            BindRatingTypes();
            BindTripDataPoints();
        }

        private void ResetAllControls()
        {
            ddlPropertyGroup.Items.Clear();
            ddlRatingType.Items.Clear();
            ddlDateRange.Items.Clear();
            lstDtaPntNotIncluded.Items.Clear(); 
            lstDtPntIncluded.Items.Clear();
            txtDtaPntNotIncluded.Text = String.Empty;
            txtDtaPntIncluded.Text = String.Empty;
        }

        private void BindPropertyGroup()
        {
            try
            {
                List<TripsModelsRef.PropertyGroups> propertyGroups = ApiHelper.RestApiAccess.GetAllPropertyGroups(true)?.Where(x => x.Active).ToList();

                ddlPropertyGroup.Items.Clear();
                if (propertyGroups != null && propertyGroups.Count != 0)
                {
                    ddlPropertyGroup.DataSource = propertyGroups.OrderBy(p => p.Name);
                    ddlPropertyGroup.DataTextField = "Name";
                    ddlPropertyGroup.DataValueField = "ID";
                    ddlPropertyGroup.DataBind();

                    //foreach (ListItem item in ddlPropertyGroup.Items)
                    //{
                    //    if (item.Value != "-1")
                    //    {
                    //        item.Attributes.Add("title", item.Text);
                    //    }
                    //}
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindRatingTypes()
        {
            try
            {
                List<RatingType> ratingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();

                ddlRatingType.Items.Clear();
                if (ratingTypes != null && ratingTypes.Count != 0)
                {
                    ddlRatingType.DataSource = ratingTypes.OrderBy(p => p.RatingTypeName);
                    ddlRatingType.DataTextField = "RatingTypeName";
                    ddlRatingType.DataValueField = "RatingTypeID";
                    ddlRatingType.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindPeriodAttributes()
        {
            try
            {
                List<TripPeriodAttributes> periodAttributes = ApiHelper.RestApiAccess.GetAllPeriodAttributes();

                ddlDateRange.Items.Clear();
                if (periodAttributes != null && periodAttributes.Count != 0)
                {
                    ddlDateRange.DataSource = periodAttributes.OrderBy(p => p.TripPeriodAttributeDisplayName);
                    ddlDateRange.DataTextField = "TripPeriodAttributeDisplayName";
                    ddlDateRange.DataValueField = "TripPeriodAttributeID";
                    ddlDateRange.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindTripDataPoints()
        {
            try
            {
                List<TripDataPoints> periodAttributes = ApiHelper.RestApiAccess.GetAllTripDataPoints();

                lstDtaPntNotIncluded.Items.Clear();
                if (periodAttributes != null && periodAttributes.Count != 0)
                {
                    lstDtaPntNotIncluded.DataSource = periodAttributes.OrderBy(p => p.TripDataPointDisplayName);
                    lstDtaPntNotIncluded.DataTextField = "TripDataPointDisplayName";
                    lstDtaPntNotIncluded.DataValueField = "TripDataPointID";
                    lstDtaPntNotIncluded.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<BucketIds> GetSelectedBuckets()
        {
            List<BucketIds> selectedBuckets = new List<BucketIds>();
            var bucketsSeleted = ddlPropertyGroup.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (bucketsSeleted > 0)
            {
                foreach (ListItem item in ddlPropertyGroup.Items)
                {
                    if (item.Selected)
                    {
                        BucketIds bucket = new BucketIds { BucketId = Convert.ToInt32(item.Value) };
                        selectedBuckets.Add(bucket);
                    }
                }
            }
            return selectedBuckets;
        }

        #endregion

        #region " List Box Events "

        #region Event List Box
        /// <summary>
        /// Handles the Click event of the btnRemoveAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        //protected void btnRemoveAll_Click(object sender, EventArgs e)
        //{
        //    while (lstEventsIncluded.Items.Count != 0)
        //    {
        //        for (int i = 0; i < lstEventsIncluded.Items.Count; i++)
        //        {
        //            lstEventsNotIncluded.Items.Add(lstEventsIncluded.Items[i]);
        //            lstEventsIncluded.Items.Remove(lstEventsIncluded.Items[i]);
        //            includedEvents = new List<TripsModelsRef.TripEvents>();
        //        }
        //    }
        //    includedBucketViews = new List<TripsModelsRef.BucketEvents>();
        //    chkCloseTrip.Checked = false;
        //    chkCloseTrip.Visible = false;
        //    EnableDisableBuckets(false);
        //    ApplyBucketEventFilter(new TripsModelsRef.TripStart());
        //    ClearSearchText();
        //}

        ///// <summary>
        ///// Handles the Click event of the btnRemoveOne control.
        ///// </summary>
        ///// <param name="sender">The source of the event.</param>
        ///// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        //protected void btnRemoveOne_Click(object sender, EventArgs e)
        //{
        //    for (int i = lstEventsIncluded.Items.Count - 1; i >= 0; i--)
        //    {
        //        if (lstEventsIncluded.Items[i].Selected)
        //        {
        //            if (lstEventsIncluded.Items[i].Value == balance_AdjustmentValue)
        //            {
        //                includedBucketViews = new List<TripsModelsRef.BucketEvents>();
        //                EnableDisableBuckets(false);
        //                lstBucketsIncluded.Items.Clear();
        //                lstBucketsNotIncluded.DataSource = GetAllBucketViews().OrderBy(x => x.DisplayName).ToList() ?? new List<EBBucketViewInfo>();
        //                lstBucketsNotIncluded.DataTextField = "DisplayName";
        //                lstBucketsNotIncluded.DataValueField = "Id";
        //                lstBucketsNotIncluded.DataBind();
        //            }
        //            if (lstEventsIncluded.Items[i].Value.Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
        //            {
        //                chkCloseTrip.Checked = false;
        //                chkCloseTrip.Visible = false;
        //            }
        //            ListItem item = lstEventsIncluded.Items[i];
        //            lstEventsNotIncluded.Items.Add(item);
        //            lstEventsNotIncluded.ClearSelection();
        //            lstEventsIncluded.Items.Remove(item);
        //            includedEvents.Remove(includedEvents.Where(a => a.TripEventID == Convert.ToInt64(item.Value)).FirstOrDefault());
        //        }
        //    }
        //    ClearSearchText();
        //}

        ///// <summary>
        ///// Handles the Click event of the btnAddOne control.
        ///// </summary>
        ///// <param name="sender">The source of the event.</param>
        ///// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        //protected void btnAddOne_Click(object sender, EventArgs e)
        //{
        //    for (int i = lstEventsNotIncluded.Items.Count - 1; i >= 0; i--)
        //    {
        //        if (lstEventsNotIncluded.Items[i].Selected)
        //        {
        //            lstEventsIncluded.Items.Add(lstEventsNotIncluded.Items[i]);
        //            if (lstEventsNotIncluded.Items[i].Value.Equals(balance_AdjustmentValue))
        //            {
        //                includedBucketViews = new List<TripsModelsRef.BucketEvents>();
        //                List<BucketViewInfo> buckketViewInfo = new List<EBBucketViewInfo>();
        //                buckketViewInfo = GetAllBucketViews();
        //                foreach (var bucketView in buckketViewInfo)
        //                {
        //                    includedBucketViews.Add(new TripsModelsRef.BucketEvents { BucketViewID = bucketView.Id, TripBucketViewName = bucketView.DisplayName });
        //                }
        //                EnableDisableBuckets(true);
        //                ApplyBucketEventFilter(new TripsModelsRef.TripStart());
        //            }
        //            if (lstEventsNotIncluded.Items[i].Value.Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
        //            {
        //                chkCloseTrip.Checked = true;
        //                chkCloseTrip.Visible = true;
        //            }
        //            includedEvents.Add(new TripsModelsRef.TripEvents() { TripEventName = lstEventsNotIncluded.Items[i].Text, TripEventID = Convert.ToInt64(lstEventsNotIncluded.Items[i].Value) });
        //            lstEventsIncluded.ClearSelection();
        //            lstEventsNotIncluded.Items.Remove(lstEventsNotIncluded.Items[i]);
        //        }
        //    }
        //    ClearSearchText();
        //}

        ///// <summary>
        ///// Handles the Click event of the btnAddAll control.
        ///// </summary>
        ///// <param name="sender">The source of the event.</param>
        ///// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        //protected void btnAddAll_Click(object sender, EventArgs e)
        //{
        //    while (lstEventsNotIncluded.Items.Count != 0)
        //    {
        //        for (int i = 0; i < lstEventsNotIncluded.Items.Count; i++)
        //        {
        //            lstEventsIncluded.Items.Add(lstEventsNotIncluded.Items[i]);
        //            includedEvents.Add(new TripsModelsRef.TripEvents() { TripEventName = lstEventsNotIncluded.Items[i].Text, TripEventID = Convert.ToInt64(lstEventsNotIncluded.Items[i].Value) });
        //            lstEventsNotIncluded.Items.Remove(lstEventsNotIncluded.Items[i]);
        //        }
        //    }
        //    includedBucketViews = new List<TripsModelsRef.BucketEvents>();
        //    List<BucketViewInfo> buckketViewInfo = GetAllBucketViews();
        //    foreach (var bucketView in buckketViewInfo)
        //    {
        //        includedBucketViews.Add(new TripsModelsRef.BucketEvents { BucketViewID = bucketView.Id, TripBucketViewName = bucketView.DisplayName });
        //    }
        //    chkCloseTrip.Checked = true;
        //    chkCloseTrip.Visible = true;
        //    EnableDisableBuckets(true);
        //    ApplyBucketEventFilter(new TripsModelsRef.TripStart());
        //    ClearSearchText();
        //}
        #endregion

        #endregion

        #region " CRUD Operation Events "

        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string errorMsg = string.Empty;
        //        if (!ValidateTripStartSetup(out errorMsg))
        //        {
        //            lblErrorMsg.Text = errorMsg;
        //            lblErrorMsg.ForeColor = System.Drawing.Color.Red;
        //            return;
        //        }
        //        else
        //        {
        //            long selectedTripID = Convert.ToInt64(lstTrips.SelectedValue);
        //            InsertUpdateTripStartData(GetTripStartModelData(), selectedTripID, IsTripStartCreate);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
        //    }

        //}

        //private TripsModelsRef.TripStart GetTripStartModelData()
        //{
        //    HA.HALo.WebApp.Entity.SessionInfo sessionInfo = null;
        //    if (Session[USER_SESSION_DATA] != null)
        //    {
        //        sessionInfo = (HA.HALo.WebApp.Entity.SessionInfo)Session[USER_SESSION_DATA];
        //    }

        //    TripsModelsRef.TripStart tripStart = new TripsModelsRef.TripStart();


        //    if (Session[USER_SESSION_DATA] != null)
        //    {
        //        sessionInfo = (HA.HALo.WebApp.Entity.SessionInfo)Session[USER_SESSION_DATA];
        //        tripStart.CreatedBy = sessionInfo.LoginName;
        //        tripStart.CreatedDate = DateTime.Now.ToString();
        //    }

        //    //Get selected event list
        //    var tripEventsList = new List<TripsModelsRef.TripEvents>();
        //    foreach (ListItem item in lstEventsIncluded.Items)
        //    {
        //        if (long.TryParse(item.Value, out long tripEventId))
        //        {
        //            if (tripEventId.ToString().Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
        //            {
        //                tripStart.CloseAtCheckout = chkCloseTrip.Checked;
        //            }
        //            tripEventsList.Add(new TripsModelsRef.TripEvents() { TripEventID = tripEventId });
        //        }
        //    }

        //    //Get selected bucket list
        //    var tripBucketList = new List<TripsModelsRef.BucketEvents>();
        //    foreach (ListItem item in lstBucketsIncluded.Items)
        //    {
        //        if (int.TryParse(item.Value, out int tripBucketId))
        //        {
        //            tripBucketList.Add(new TripsModelsRef.BucketEvents() { BucketViewID = tripBucketId });
        //        }
        //    }

        //    tripStart.TripsEvents = tripEventsList;
        //    tripStart.BucketEvents = tripBucketList;

        //    return tripStart;
        //}
        #endregion

        #region " API Functions "

        private TripsModelsRef.TripStart GetTripStartDetailsFromAPIById(long selectedTripID)
        {
            TripsModelsRef.TripStart tripStart = new TripsModelsRef.TripStart();
            if (selectedTripID > 0)
            {
                tripStart = ApiHelper.RestApiAccess.GetTripStartById(selectedTripID);
            }
            return tripStart;
        }

        //private long InsertUpdateTripStartData(TripsModelsRef.TripStart tripStart, long selectedTripID, bool isCreateOnly)
        //{
        //    long result = -1;
        //    tripStart.TripId = selectedTripID;
        //    if (isCreateOnly)
        //    {
        //        result = ApiHelper.RestApiAccess.CreateTripStart(tripStart);
        //    }
        //    else if (!isCreateOnly)
        //    {
        //        result = ApiHelper.RestApiAccess.UpdateTripStart(selectedTripID, tripStart);
        //    }

        //    if (result == -1)
        //    {
        //        lblErrorMsg.ForeColor = System.Drawing.Color.Red;
        //        lblErrorMsg.Text = Localize("Error_InSaving");
        //    }
        //    else
        //    {
        //        lstTrips.SelectedItem.Value = result.ToString();
        //        lstTrips_SelectedIndexChanged(null, null);
        //        lblErrorMsg.Text = Localize("TripStart_Save_Msg");
        //        lblErrorMsg.ForeColor = System.Drawing.Color.Green;
        //    }
        //    return result;
        //}

        #endregion
    }
}