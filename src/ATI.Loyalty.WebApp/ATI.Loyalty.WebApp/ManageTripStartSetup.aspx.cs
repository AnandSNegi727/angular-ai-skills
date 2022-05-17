using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Manager;
using Entity;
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

namespace ATI.Loyalty.WebApp
{
    public partial class ManageTripStartSetup : BasePage
    {
        #region " Variable, Properties and View State "

        string balance_AdjustmentValue = "7";
        string checkIn_Value = "5";
        const string BUCKET_VIEWS = "BucketsViews";
        const string BUCKET_INFO_KEY = "BucketInfo";

        enum ActiveFilter { Active, Inactive, All }
        private List<TripEvents> includedEvents
        {
            get { return (List<TripEvents>)ViewState["includedEvents"]; }
            set { ViewState["includedEvents"] = value; }
        }

        private List<AdjustBalanceBuckets> includedBucketViews
        {
            get { return (List<AdjustBalanceBuckets>)ViewState["includedBuckets"]; }
            set { ViewState["includedBuckets"] = value; }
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

        TripConfigManager objTripConfigMgr = new TripConfigManager();
        #endregion

        #region " Page Events "

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTripData();
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindTripData();
        }

        protected void lstTrips_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Reset All the Controls
            ResetAndBindControls();

            //Get the Selected Trip Details
            long selectedTripID = Convert.ToInt64(lstTrips.SelectedValue);
            TripConfiguration tripDetails = GetTripStartDetailsFromAPIById(selectedTripID);
            if (tripDetails != null)
            {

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
                List<TripConfiguration> list = objTripConfigMgr.GetTripsConfiguration();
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
                lstTrips.DataSource = list;
                lstTrips.DataTextField = "Name";
                lstTrips.DataValueField = "TripID";
                lstTrips.DataBind();

                ResetAndBindControls();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchTrips", "ManageTripStartSetup", ex.Message);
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
            includedEvents = new List<TripEvents>();
            includedBucketViews = new List<AdjustBalanceBuckets>();

            txtEventNotIncluded.Text = string.Empty;
            txtEventIncluded.Text = string.Empty;
            txtNotIncludedBuckets.Text = string.Empty;
            txtIncludedBuckets.Text = string.Empty;

            btnSave.Enabled = true;
            btnCancel.Enabled = true;

            List<TripEvents> tripEvents = new List<TripEvents>();
            tripEvents = objTripConfigMgr.GetEvents();

            lstEventsNotIncluded.DataSource = tripEvents.OrderBy(x => x.Name).ToList();
            lstEventsNotIncluded.DataTextField = "DisplayName";
            lstEventsNotIncluded.DataValueField = "TripEventID";
            lstEventsNotIncluded.DataBind();
            SetFieldValue(tripEvents);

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

        }

        private void SetFieldValue(List<TripEvents> tripEvents)
        {
            if (tripEvents.Count > 0)
            {
                balance_AdjustmentValue = tripEvents.FirstOrDefault(x => x.DisplayName.Equals("Balance Adjustment"))?.TripEventID.ToString();
                checkIn_Value = tripEvents.FirstOrDefault(x => x.DisplayName.Equals("Check In"))?.TripEventID.ToString();
            }
        }

        private void EnableDisableBuckets(bool enable)
        {
            pnlFltrBuckts.Enabled = enable;
        }

        private void ApplyEventFilter(TripConfiguration tripDetails)
        {
            List<TripEvents> configuredTripEvents = new List<TripEvents>();

            //Get all the Trip Events from Master Table.
            List<TripEvents> tripEvents = objTripConfigMgr.GetEvents();
            if (tripDetails.TripEvents != null)
            {
                configuredTripEvents = tripDetails.TripEvents;
            }

            configuredTripEvents.ForEach(x =>
            {
                x.DisplayName = tripEvents.Where(y => y.TripEventID == x.TripEventID)?.FirstOrDefault()?.DisplayName;
            });

            //Filtering the Non Linked Events.
            tripEvents.RemoveAll(x => configuredTripEvents.Any(y => y.TripEventID == x.TripEventID));
            List<TripEvents> lstEventsNotLinked = tripEvents.FindAll(x => x.DisplayName.ToLower().Contains(txtEventNotIncluded.Text.ToLower()));

            //Filtering the Linked Events
            List<TripEvents> lstEventsLinked = configuredTripEvents.FindAll(x => x.Name.ToLower().Contains(txtEventIncluded.Text.ToLower()));

            //Binding the Linked Events
            lstEventsIncluded.DataSource = lstEventsLinked.OrderBy(x => x.Name).ToList();
            lstEventsIncluded.DataTextField = "DisplayName";
            lstEventsIncluded.DataValueField = "TripEventID";
            lstEventsIncluded.DataBind();

            //Binding the Non Linked Events
            lstEventsNotIncluded.DataSource = lstEventsNotLinked.OrderBy(x => x.Name).ToList();
            lstEventsNotIncluded.DataTextField = "DisplayName";
            lstEventsNotIncluded.DataValueField = "TripEventID";
            lstEventsNotIncluded.DataBind();
        }

        private void ApplyBucketEventFilter(TripConfiguration tripDetails)
        {
            List<AdjustBalanceBuckets> mappedBuckets = new List<AdjustBalanceBuckets>();

            //Get all the Trip Events from Master Table.
            List<BucketViewInfo> bucketViews = _bucketViewCollection ?? new List<EBBucketViewInfo>();
            if (tripDetails.BucketsBalances != null)
            {
                mappedBuckets = tripDetails.BucketsBalances;
            }
            else
            {
                mappedBuckets = includedBucketViews;
            }
            //Filtering the Non Linked Events.
            bucketViews.RemoveAll(x => mappedBuckets.Any(y => y.BucketViewID == x.Id));
            List<BucketViewInfo> bucketNotIncluded = bucketViews.FindAll(x => x.Name.ToLower().Contains(txtNotIncludedBuckets.Text.ToLower()));

            //Filtering the Linked Events
            List<AdjustBalanceBuckets> mappedLstBucketsIncluded = mappedBuckets.FindAll(x => x.Name.ToLower().Contains(txtIncludedBuckets.Text.ToLower()));

            //Binding the Linked Events
            lstBucketsIncluded.DataSource = mappedLstBucketsIncluded.OrderBy(x => x.Name).ToList();
            lstBucketsIncluded.DataTextField = "Name";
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
                    includedEvents = new List<TripEvents>();
                }
            }
            includedBucketViews = new List<AdjustBalanceBuckets>();
            chkCloseTrip.Checked = false;
            chkCloseTrip.Visible = false;
            EnableDisableBuckets(false);
            ApplyBucketEventFilter(new TripConfiguration());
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
                        includedBucketViews = new List<AdjustBalanceBuckets>();
                        EnableDisableBuckets(false);
                        ApplyBucketEventFilter(new TripConfiguration());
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
                        includedBucketViews = new List<AdjustBalanceBuckets>();
                        List<BucketViewInfo> buckketViewInfo = _bucketViewCollection ?? new List<EBBucketViewInfo>();
                        foreach (var bucketView in buckketViewInfo)
                        {
                            includedBucketViews.Add(new AdjustBalanceBuckets { BucketViewID = bucketView.Id, Name = bucketView.DisplayName });
                        }
                        EnableDisableBuckets(true);
                        ApplyBucketEventFilter(new TripConfiguration());
                    }
                    if (lstEventsNotIncluded.Items[i].Value.Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
                    {
                        chkCloseTrip.Checked = true;
                        chkCloseTrip.Visible = true;
                    }
                    includedEvents.Add(new TripEvents() { Name = lstEventsNotIncluded.Items[i].Text, TripEventID = Convert.ToInt64(lstEventsNotIncluded.Items[i].Value) });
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
                    includedEvents.Add(new TripEvents() { Name = lstEventsNotIncluded.Items[i].Text, TripEventID = Convert.ToInt64(lstEventsNotIncluded.Items[i].Value) });
                    lstEventsNotIncluded.Items.Remove(lstEventsNotIncluded.Items[i]);
                }
            }
            includedBucketViews = new List<AdjustBalanceBuckets>();
            List<BucketViewInfo> buckketViewInfo = _bucketViewCollection ?? new List<EBBucketViewInfo>();
            foreach (var bucketView in buckketViewInfo)
            {
                includedBucketViews.Add(new AdjustBalanceBuckets { BucketViewID = bucketView.Id, Name = bucketView.DisplayName });
            }
            chkCloseTrip.Checked = true;
            chkCloseTrip.Visible = true;
            EnableDisableBuckets(true);
            ApplyBucketEventFilter(new TripConfiguration());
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
                    includedBucketViews.Add(new AdjustBalanceBuckets() { Name = lstBucketsNotIncluded.Items[i].Text, BucketViewID = Convert.ToInt64(lstBucketsNotIncluded.Items[i].Value) });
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
                    includedBucketViews.Add(new AdjustBalanceBuckets() { Name = lstBucketsNotIncluded.Items[i].Text, BucketViewID = Convert.ToInt64(lstBucketsNotIncluded.Items[i].Value) });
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
                    includedBucketViews = new List<AdjustBalanceBuckets>();
                }
            }
        }
        #endregion

        #endregion

        #region " CRUD Operation Events "

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string errorMsg = string.Empty;
            if (!ValidateTripStartSetup(out errorMsg))
            {
                lblErrorMsg.Text = errorMsg;
                lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }
        }

        #endregion

        #region " API Functions "

        private TripConfiguration GetTripStartDetailsFromAPIById(long selectedTripID)
        {
            throw new NotImplementedException();
        }

        private int InsertUpdateTripStartData(TripConfiguration tripConfiguration, long selectedTripID)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}