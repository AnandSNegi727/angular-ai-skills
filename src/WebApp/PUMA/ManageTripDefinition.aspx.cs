using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.Utility;
using Entity;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.CommonBase;
using HA.HALo.WebApp.CommonHelper;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Utils;

namespace HA.HALo.WebApp
{
    public partial class ManageTripDefinition : BasePage
    {
        #region Private Constants
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string LODGER = "Lodger";
        private const string COMMA = ",";
        #endregion

        #region Private Variables
        private GroupPermissionInfo groupPermission = null;
        private const string BALANCE_ADJUSTMENT = "Balance Adjustment";
        private const string CHECKIN = "Check In";
        private const string CHECKOUT = "Check Out";
        PlayerManager objPlayerManager = new PlayerManager();
        TripConfigManager objTripConfigMgr = new TripConfigManager();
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
                    DisableControls();
                    hidActiveFilter.Value = ActiveFilter.Active.ToString();
                    SearchTrips();
                    lblMessageGroup.Text = string.Empty;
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
        protected void btnAddTripDefinition_Click(object sender, EventArgs e)
        {
            lstTrips.SelectedIndex = -1;
            ResetControls();
            PopulateProperty();
            PopulateTripType();
            Selection_Changed(null, null);
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstTrips control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstTrips_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Reset All the Controls
            ResetControls();

            //Get the Selected Trip Details
            long selectedTripID = Convert.ToInt64(lstTrips.SelectedValue);
            //Populate the Details in UI
            PopulateProperty();

            TripConfiguration tripDetails = objTripConfigMgr.GetTripDetailsById(selectedTripID);
            if (tripDetails != null)
            {
                includedEvents = tripDetails.TripEvents;
                includedBucketViews = tripDetails.BucketsBalances;
                PopulateEventsAndProperties(tripDetails);
                for (int i = 0; i < lstEventsIncluded.Items.Count; i++)
                {
                    if (lstEventsIncluded.Items[i].Text == BALANCE_ADJUSTMENT)
                    {
                        EnableDisableBuckets(true);
                    }
                }
                if (tripDetails.BucketsBalances != null && tripDetails.BucketsBalances.Count > 0)
                {
                    EnableDisableBuckets(true);
                    ApplyBucketEventFilter(tripDetails);
                }
            }
        }

        private void EnableDisableBuckets(bool enable)
        {
            txtNotIncludedBuckets.Enabled = enable;
            lstBucketsNotIncluded.Enabled = enable;
            imgAddOne.Enabled = enable;
            imgAddAll.Enabled = enable;
            imgRemoveOne.Enabled = enable;
            imgRemoveAll.Enabled = enable;
            txtIncludedBuckets.Enabled = enable;
            lstBucketsIncluded.Enabled = enable;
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
                    if (lstEventsIncluded.Items[i].Text == "Balance Adjustment")
                    {
                        includedBucketViews = new List<AdjustBalanceBuckets>();
                        EnableDisableBuckets(false);
                        ApplyBucketEventFilter(new TripConfiguration());
                    }
                    ListItem item = lstEventsIncluded.Items[i];
                    lstEventsNotIncluded.Items.Add(item);
                    lstEventsNotIncluded.ClearSelection();
                    lstEventsIncluded.Items.Remove(item);
                    includedEvents.Remove(includedEvents.Where(a => a.TripEventID == Convert.ToInt64(item.Value)).FirstOrDefault());
                }
            }
        }

        private List<BucketViewInfo> ValidateBucketViews()
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state
            List<BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                  ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0))?.ToList();

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);
                List<Ati.Buckets.Models.BO.BucketStore.BucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
                Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
                var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

                bucketInfos.ForEach(bkt =>
                {
                    if (!dictBucketStatus.ContainsKey(bkt.ID))
                    {
                        dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                    }
                });

                var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
                var consolidatedBucketViews = bucketViewsWithValidBuckets.Where(x => x.IsConsolidatedBucketView).ToList();

                consolidatedBucketViews.ForEach(x =>
                {
                    x.BucketInfo.ToList().ForEach(y =>
                    {
                        if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                        {
                            var lst = new List<int>() { x.Id };
                            dictBucketViewBucketMapping.Add(y.Id, lst);
                        }
                        else
                        {
                            dictBucketViewBucketMapping[y.Id].Add(x.Id);
                        }
                    });
                });

                var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
                defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();
                defaultbucketviews.AddRange(consolidatedBucketViews);

                return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
            }

            return new List<BucketViewInfo>();
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }
            var bucketStatuses = new BucketStatus[6];
            bucketStatuses = new[] { BucketStatus.Active, BucketStatus.NotStarted };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }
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
            EnableDisableBuckets(false);
            ApplyBucketEventFilter(new TripConfiguration());
        }


        protected void Selection_Changed(object sender, EventArgs e)
        {
            if (ddlTripType.SelectedItem.Text == LODGER)
            {
                chkCloseTrip.Visible = true;
                chkCloseTrip.Checked = true;
            }
            else
            {
                chkCloseTrip.Visible = false;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAddOne control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            lblMessageGroup.Text = string.Empty;
            for (int i = lstEventsNotIncluded.Items.Count - 1; i >= 0; i--)
            {
                if (lstEventsNotIncluded.Items[i].Selected)
                {
                    lstEventsIncluded.Items.Add(lstEventsNotIncluded.Items[i]);
                    if (lstEventsNotIncluded.Items[i].Text == "Balance Adjustment")
                    {
                        includedBucketViews = new List<AdjustBalanceBuckets>();
                        List<BucketViewInfo> buckketViewInfo = ValidateBucketViews();
                        foreach (var bucketView in buckketViewInfo)
                        {
                            includedBucketViews.Add(new AdjustBalanceBuckets { BucketViewID = bucketView.Id, Name = bucketView.DisplayName });
                        }
                        EnableDisableBuckets(true);
                        ApplyBucketEventFilter(new TripConfiguration());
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
            lblMessageGroup.Text = string.Empty;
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
            List<BucketViewInfo> buckketViewInfo = ValidateBucketViews();
            foreach (var bucketView in buckketViewInfo)
            {
                includedBucketViews.Add(new AdjustBalanceBuckets { BucketViewID = bucketView.Id, Name = bucketView.DisplayName });
            }
            EnableDisableBuckets(true);
            ApplyBucketEventFilter(new TripConfiguration());
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            txtTripName.Text = String.Empty;
            txtTripDescription.Text = String.Empty;
            txtInactivity.Text = String.Empty;
            txtMaxDays.Text = String.Empty;
            txtSortOrder.Text = String.Empty;
            chkActive.Checked = false;
            chkGamingDate.Checked = false;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            txtEventNotIncluded.Text = string.Empty;
            txtEventIncluded.Text = string.Empty;
            txtIncludedBuckets.Text = string.Empty;
            txtNotIncludedBuckets.Text = string.Empty;
            this.txtFilter.Text = string.Empty;
            lstEventsIncluded.Items.Clear();
            includedEvents = new List<TripEvents>();
            includedBucketViews = new List<AdjustBalanceBuckets>();
            ddlProperty.SelectedIndex = 0;
            List<TripEvents> tripEvents = objTripConfigMgr.GetEvents();
            lstEventsNotIncluded.DataSource = tripEvents.OrderBy(x => x.Name).ToList();
            lstEventsNotIncluded.DataTextField = "Name";
            lstEventsNotIncluded.DataValueField = "TripEventID";

            lstEventsNotIncluded.DataBind();
            lstEventsIncluded.DataBind();
            ddlProperty.DataBind();
            SearchTrips();
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            SessionInfo sessionInfo = null;
            TripConfiguration tripConfig = new TripConfiguration();

            tripConfig.Name = txtTripName.Text;
            tripConfig.Description = txtTripDescription.Text;
            tripConfig.Active = chkActive.Checked;
            tripConfig.InactivityDays = Convert.ToInt64(txtInactivity.Text);
            tripConfig.MaxDays = Convert.ToInt64(txtMaxDays.Text);
            tripConfig.SortOrder = Convert.ToInt64(txtSortOrder.Text);
            tripConfig.UseGamingDate = chkGamingDate.Checked;
            tripConfig.TripTypeID = Convert.ToInt64(ddlTripType.SelectedValue);
            tripConfig.CloseAtCheckout = ddlTripType.SelectedItem.Text.Equals(LODGER, StringComparison.InvariantCultureIgnoreCase) ? chkCloseTrip.Checked : true;

            if (Session[USER_SESSION_DATA] != null)
            {
                sessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                tripConfig.CreatedBy = sessionInfo.LoginName;
            }

            List<TripEvents> configuredTrips = new List<TripEvents>();

            // getting the configured event ids
            string eventIds = string.Empty;
            if (lstEventsIncluded.Items.Count > 0)
            {
                List<string> selectedEvents = (from ListItem events in lstEventsIncluded.Items
                                               select events.Value).ToList();

                eventIds = string.Join(COMMA, selectedEvents);
                tripConfig.EventsIds = eventIds;
            }

            string properties = string.Empty;

            if (ddlProperty.Items.Count > 0)
            {
                var propertList = GetSelectedProperty();
                properties = string.Join(COMMA, propertList);
                tripConfig.PropertyIds = properties;
            }

            bool isBalanceAdjustment = false;
            bool isHotelCheckInCheckOut = false;
            for (int i = 0; i < lstEventsIncluded.Items.Count; i++)
            {
                if (lstEventsIncluded.Items[i].Text == BALANCE_ADJUSTMENT)
                {
                    isBalanceAdjustment = true;
                    break;
                }
            }

            for (int i = 0; i < lstEventsIncluded.Items.Count; i++)
            {
                if (lstEventsIncluded.Items[i].Text == CHECKIN || lstEventsIncluded.Items[i].Text == CHECKOUT)
                {
                    isHotelCheckInCheckOut = true;
                    break;
                }
            }

            string buckets = string.Empty;
            if (isBalanceAdjustment)
            {
                if (lstBucketsIncluded.Items.Count > 0)
                {
                    List<string> selectedBucketViews = (from ListItem events in lstBucketsIncluded.Items
                                                        select events.Value).ToList();

                    buckets = string.Join(COMMA, selectedBucketViews);
                    tripConfig.buckets = buckets;
                }
            }

            if (ddlTripType.SelectedItem.Text.Equals(LODGER, StringComparison.InvariantCultureIgnoreCase) && !isHotelCheckInCheckOut)
            {
                lblMessageGroup.ForeColor = System.Drawing.Color.Red;
                lblMessageGroup.Text = Localize("CHECKIN_EVENT_NEEDED");
                return;
            }

            if (!ddlTripType.SelectedItem.Text.Equals(LODGER, StringComparison.InvariantCultureIgnoreCase) && isHotelCheckInCheckOut)
            {
                lblMessageGroup.ForeColor = System.Drawing.Color.Red;
                lblMessageGroup.Text = Localize("CHECKIN_EVENT_INVALID");
                return;
            }

            ViewState["TripConfiguration"] = tripConfig;
            if (string.IsNullOrEmpty(tripConfig.EventsIds))
            {
                lblMessageGroup.ForeColor = System.Drawing.Color.Red;
                lblMessageGroup.Text = Localize("SELECT_EVENTS");
            }
            else
            {
                if (isBalanceAdjustment && string.IsNullOrEmpty(tripConfig.buckets))
                {
                    lblMessageGroup.ForeColor = System.Drawing.Color.Red;
                    lblMessageGroup.Text = Localize("SELECT_BUCKETS");
                }
                else
                {
                    InsertUpdateTripDefinition(tripConfig);
                }
            }
        }

        private List<Int32> GetSelectedProperty()
        {
            List<Int32> selectedBuckets = new List<Int32>();
            var bucketsSeleted = ddlProperty.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (bucketsSeleted > 0)
            {
                foreach (ListItem item in ddlProperty.Items)
                {
                    if (item.Selected)
                    {
                        selectedBuckets.Add(Convert.ToInt32(item.Value));
                    }
                }
            }
            return selectedBuckets;
        }

        private void InsertUpdateTripDefinition(TripConfiguration tripConfig)
        {
            long result = -1;
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            if (long.TryParse(querystringMenuId, out var menuIdValue) && menuIdValue != 0)
            {
                tripConfig.MenuId = menuIdValue;
            }
            if (lstTrips.SelectedIndex != -1)
            {
                tripConfig.TripID = Convert.ToInt64(lstTrips.SelectedValue);
                result = objTripConfigMgr.UpdateTrip(tripConfig);
            }
            else
            {
                result = objTripConfigMgr.InsertTrip(tripConfig);
            }
            if (result == -1)
            {
                lblMessageGroup.ForeColor = System.Drawing.Color.Red;
                lblMessageGroup.Text = Localize("ERROR_IN_SAVING");
            }
            else if (result == 90036)
            {
                lblMessageGroup.ForeColor = System.Drawing.Color.Red;
                lblMessageGroup.Text = Localize("DUPLICATE_SORT_ORDER");
            }
            else
            {
                DisableControls();
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
                SearchTrips();
            }
        }

        #endregion

        /// <summary>
        /// Handles the Click event of the btnApplyNotIncludedEventFilter control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnApplyNotIncludedEventFilter_Click(object sender, ImageClickEventArgs e)
        {
            this.ApplyingFilterOnEvents();
        }

        /// <summary>
        /// Applyings the filter on events.
        /// </summary>
        private void ApplyingFilterOnEvents()
        {
            TripConfiguration tripDetails;
            tripDetails = new TripConfiguration();
            tripDetails.TripEvents = includedEvents;
            ApplyEventFilter(tripDetails);
        }

        private void ApplyingFilterOnBuckets()
        {
            TripConfiguration tripDetails;
            tripDetails = new TripConfiguration();
            tripDetails.BucketsBalances = includedBucketViews;
            ApplyBucketEventFilter(tripDetails);
        }

        /// <summary>
        /// Handles the Click event of the btnApplyIncludedEventFilter control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnApplyIncludedEventFilter_Click(object sender, ImageClickEventArgs e)
        {
            this.ApplyingFilterOnEvents();
        }

        #region Private Methods
        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchTrips();
        }

        private void SearchTrips()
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

                ResetControls();
                DisableControls();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "ManageTripDefinition", ex.Message);
            }
            finally
            {
            }
            btnSave.Visible = false;
        }

        private void ResetControls()
        {
            includedEvents = new List<TripEvents>();
            includedBucketViews = new List<AdjustBalanceBuckets>();
            txtTripName.Text = String.Empty;
            txtTripName.Enabled = true;
            txtTripDescription.Text = String.Empty;
            txtTripDescription.Enabled = true;
            txtInactivity.Text = String.Empty;
            txtInactivity.Enabled = true;
            txtMaxDays.Text = String.Empty;
            txtMaxDays.Enabled = true;
            txtSortOrder.Text = String.Empty;
            txtEventIncluded.Text = string.Empty;
            txtEventNotIncluded.Text = string.Empty;
            txtNotIncludedBuckets.Text = string.Empty;
            txtIncludedBuckets.Text = string.Empty;
            txtSortOrder.Enabled = true;
            ddlTripType.Enabled = true;
            ddlProperty.Enabled = true;
            chkActive.Checked = false;
            chkActive.Enabled = true;
            chkGamingDate.Checked = false;
            chkGamingDate.Enabled = true;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            btnAddOne.Enabled = true;
            btnAddAll.Enabled = true;
            btnRemoveAll.Enabled = true;
            btnRemoveOne.Enabled = true;
            lstEventsIncluded.Enabled = true;
            lstEventsNotIncluded.Enabled = true;
            lblMessageGroup.Text = string.Empty;
            btnSave.Visible = true;
            EnableDisableBuckets(false);

            List<TripEvents> tripEvents = new List<TripEvents>();
            tripEvents = objTripConfigMgr.GetEvents();

            lstEventsNotIncluded.DataSource = tripEvents.OrderBy(x => x.Name).ToList();
            lstEventsNotIncluded.DataTextField = "DisplayName";
            lstEventsNotIncluded.DataValueField = "TripEventID";
            lstEventsNotIncluded.DataBind();

            //Remove the Selected Events
            lstEventsIncluded.DataSource = new List<TripEvents>();
            lstEventsIncluded.DataBind();

            List<BucketViewInfo> bucketViewInfos = ValidateBucketViews();

            lstBucketsNotIncluded.DataSource = bucketViewInfos.OrderBy(x => x.DisplayName).ToList();
            lstBucketsNotIncluded.DataTextField = "DisplayName";
            lstBucketsNotIncluded.DataValueField = "Id";
            lstBucketsNotIncluded.DataBind();

            //Remove the Selected Events
            lstBucketsIncluded.DataSource = new List<AdjustBalanceBuckets>();
            lstBucketsIncluded.DataBind();


            //Removing the Properties from DropDown.
            hdnSelectedBucket.Value = string.Empty;
            ddlProperty.DataSource = new DataTable();
            ddlProperty.DataBind();

            chkCloseTrip.Visible = false;
        }

        private void DisableControls()
        {
            includedEvents = new List<TripEvents>();
            includedBucketViews = new List<AdjustBalanceBuckets>();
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
            ddlProperty.Enabled = false;
            chkActive.Checked = false;
            chkActive.Enabled = false;
            chkGamingDate.Checked = false;
            chkGamingDate.Enabled = false;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            btnAddOne.Enabled = false;
            btnAddAll.Enabled = false;
            btnRemoveAll.Enabled = false;
            btnRemoveOne.Enabled = false;
            lstEventsIncluded.Enabled = false;
            lstEventsNotIncluded.Enabled = false;
            btnSave.Visible = false;
            EnableDisableBuckets(false);
            List<TripEvents> tripEvents = new List<TripEvents>();
            tripEvents = objTripConfigMgr.GetEvents();

            lstEventsNotIncluded.DataSource = tripEvents.OrderBy(x => x.Name).ToList();
            lstEventsNotIncluded.DataTextField = "DisplayName";
            lstEventsNotIncluded.DataValueField = "TripEventID";
            lstEventsNotIncluded.DataBind();

            if (lstEventsIncluded.Items.Count > 0)
            {
                for (int i = 0; i < lstEventsIncluded.Items.Count; i++)
                {
                    lstEventsIncluded.Items.Remove(lstEventsIncluded.Items[i]);
                }
            }

            List<BucketViewInfo> bucketInfo = ValidateBucketViews();
            lstBucketsNotIncluded.DataSource = bucketInfo.OrderBy(x => x.DisplayName).ToList();
            lstBucketsNotIncluded.DataTextField = "DisplayName";
            lstBucketsNotIncluded.DataValueField = "Id";
            lstBucketsNotIncluded.DataBind();

            if (lstBucketsIncluded.Items.Count > 0)
            {
                for (int i = 0; i < lstBucketsIncluded.Items.Count; i++)
                {
                    lstBucketsIncluded.Items.Remove(lstBucketsIncluded.Items[i]);
                }
            }
            ddlTripType.DataSource = new DataTable();
            ddlTripType.DataBind();

            txtEventIncluded.Text = string.Empty;
            txtEventNotIncluded.Text = string.Empty;
            txtIncludedBuckets.Text = string.Empty;
            txtNotIncludedBuckets.Text = string.Empty;
        }

        /// <summary>
        /// Populates the property.
        /// </summary>
        private void PopulateProperty()
        {
            var propertyIds = Session["AssignedProperties"];

            var dsProperties = objPlayerManager.GetSyncPropertyByPropertyIdList(Convert.ToString(propertyIds));
            if (dsProperties != null && dsProperties.Tables != null && dsProperties.Tables.Count > 0)
            {
                DataTable table = dsProperties.Tables[0];
                DataRow defaultRow = table.NewRow();
                defaultRow["PropertyName"] = "Select One";
                defaultRow["PropertyID"] = "-1";
                table.Rows.InsertAt(defaultRow, 0);

                ddlProperty.DataSource = table;
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataValueField = "PropertyId";
                ddlProperty.DataBind();
                ddlProperty.Items[0].Enabled = false;
            }
        }

        private void PopulateTripType()
        {
            var ds = objTripConfigMgr.GetTripTypeList();
            if (ds != null && ds.Tables != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                ddlTripType.DataSource = dt;
                ddlTripType.DataTextField = "Name";
                ddlTripType.DataValueField = "ID";
                ddlTripType.DataBind();
            }
        }

        private void ApplyBucketEventFilter(TripConfiguration tripDetails)
        {
            List<AdjustBalanceBuckets> mappedBuckets = new List<AdjustBalanceBuckets>();

            //Get all the Trip Events from Master Table.
            List<BucketViewInfo> bucketViews = ValidateBucketViews();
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

        private void PopulateEventsAndProperties(TripConfiguration tripDetails)
        {
            //Populating the details
            txtTripName.Text = tripDetails.Name;
            txtTripDescription.Text = tripDetails.Description;
            txtSortOrder.Text = tripDetails.SortOrder.ToString();
            txtMaxDays.Text = tripDetails.MaxDays.ToString();
            txtInactivity.Text = tripDetails.InactivityDays.ToString();
            chkActive.Checked = tripDetails.Active;
            chkGamingDate.Checked = tripDetails.UseGamingDate;
            PopulateTripType();

            ddlTripType.SelectedValue = tripDetails.TripTypeID != 0 ? tripDetails.TripTypeID.ToString() : "1";

            if (!String.IsNullOrEmpty(ddlTripType.SelectedValue))
            {
                if (ddlTripType.SelectedItem.Text == LODGER)
                {
                    chkCloseTrip.Visible = true;
                    chkCloseTrip.Checked = true;
                    chkCloseTrip.Checked = tripDetails.CloseAtCheckout;
                }
            }

            this.ApplyEventFilter(tripDetails);
            this.ApplyBucketEventFilter(tripDetails);

            //Setting the Selected Properties
            if (ddlProperty.Items.Count > 0 && tripDetails.Properties != null && tripDetails.Properties.Count > 0)
            {
                foreach (ListItem property in ddlProperty.Items)
                {
                    if (tripDetails.Properties.Where(x => x.PropertyId.ToString() == property.Value).FirstOrDefault() != null)
                    {
                        property.Selected = true;
                    }
                }
            }
        }
        #endregion

        protected void imgAddOne_Click(object sender, EventArgs e)
        {
            lblMessageGroup.Text = string.Empty;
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
            lblMessageGroup.Text = string.Empty;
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

        protected void btnCancelMessage_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HidePopUp();", true);
        }


    }
}