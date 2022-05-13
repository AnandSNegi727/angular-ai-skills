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
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.CommonBase;
using HA.HALo.WebApp.CommonHelper;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Utils;
using TripsModelsRef = Ati.Buckets.Models.BO.TripConfiguration;
using CommonSharedRef = ATI.Loyalty.Common.Shared;
using Api.ResponseModel;
using Ati.Buckets.Models.Enums;
using System.Text.RegularExpressions;
using HA.Flex.DAL;
using BUSINESS.DAL;
using ATI.Loyalty.Common.Shared.Utilities;

namespace HA.HALo.WebApp
{
    public partial class ManageTripDefinition : BasePage
    {
        #region Private Constants
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string COMMA = ",";
        private const string BtnTrip = "btnTrip";
        private const string BtnTripType = "btnTripType";
        private const string BtnTripCriteria = "btnTripCriteria";
        private const string BtnTripStart = "btnTripStart";
        private const string BtnTripPropertyGroup = "btnTripPropertyGroup";
        private const string BtnTripViews = "btnTripViews";
        private const string BtnTripsDetailView = "btnTripsDetailView";
        private const string DDLPERIOD1 = "ddlPeriod1";
        private const string DDLPERIOD2 = "ddlPeriod2";
        private const string DDLPERIOD3 = "ddlPeriod3";
        private const string DDLPERIOD4 = "ddlPeriod4";
        private const string DDLPERIOD5 = "ddlPeriod5";
        private const string DDLPERIOD6 = "ddlPeriod6";

        #endregion

        #region Private Variables
        private GroupPermissionInfo groupPermission = null;
        private const string BALANCE_ADJUSTMENT = "Balance Adjustment";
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
            lstTripTypeSearch.SelectedIndex = -1;
            lstPropertyGroupSearch.SelectedIndex = -1;
            if (pnlTrip.Visible)
            {
                txtTripName.Enabled = true;
                txtTripDescription.Enabled = true;
                txtInactivity.Enabled = true;
                chkActive.Enabled = true;
                chkGamingDate.Enabled = true;
                txtSortOrder.Enabled = true;
                txtMaxDays.Enabled = true;
                ddlTripType.Enabled = true;
                lstTripPropertiesIncluded.Enabled = true;
                txtIncludedTripProperties.Enabled = true;
                lstTripPropertiesNotIncluded.Enabled = true;
                txtNotIncludedTripProperties.Enabled = true;
                lstTripPropertiesIncluded.DataSource = null;
                lstTripPropertiesIncluded.DataBind();
                BindTripType();
                BindPropertyGroups();
            }
            if (pnlTripType.Visible)
            {
                txtTripTypeMain.Enabled = true;
                txtTripTypeDescriptionMain.Enabled = true;                
            }
            ResetControls();
        }

        private void BindTripType()
        {
            try
            {
                List<TripsModelsRef.TripType> list = ApiHelper.RestApiAccess.GetAllTripTypes();
                if (list != null)
                {
                    ddlTripType.DataSource = list.OrderBy(p => p.Name);
                    ddlTripType.DataTextField = CommonSharedRef.GlobalConstants.NAME;
                    ddlTripType.DataValueField = CommonSharedRef.GlobalConstants.ID;
                    ddlTripType.DataBind();

                    //Tooltip for all items of listbox
                    foreach (ListItem lst in lstTripTypeSearch.Items)
                    {
                        lst.Attributes.Add("title", lst.Text);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTripType", "ManageTripDefinition", ex.Message);
            }
        }

        private void BindPropertyGroups()
        {
            DataSet ds = new DataSet();
            if (ds != null && ds.Tables.Count > 0)
            {
                lstPropertyGroupsExclude.DataSource = ds;
                lstPropertyGroupsExclude.DataTextField = "Name";
                lstPropertyGroupsExclude.DataValueField = "ID";
                lstPropertyGroupsExclude.DataBind();
            }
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
            TripConfiguration tripDetails = objTripConfigMgr.GetTripDetailsById(selectedTripID);
            if (tripDetails != null)
            {
                if (pnlTrip.Visible)
                {
                    txtTripName.Text = tripDetails.Name;
                    txtTripDescription.Text = tripDetails.Description;
                    txtInactivity.Text = tripDetails.InactivityDays.ToString();
                    txtMaxDays.Text = tripDetails.MaxDays.ToString();
                    chkActive.Checked = tripDetails.Active;
                    txtSortOrder.Text = tripDetails.SortOrder.ToString();
                    chkGamingDate.Checked = tripDetails.UseGamingDate;
                    ddlTripType.SelectedValue = tripDetails.TripTypeID != 0 ? tripDetails.TripTypeID.ToString() : "1";
                    chkCloseTrip.Checked = tripDetails.CloseAtCheckout;
                    //need to add included excluded properties
                }
                if (pnlTripCriteria.Visible)
                {
                    txtTripCriteriaTripName.Text = tripDetails.Name;
                    txtTripCriteriaTripType.Text = tripDetails.TripTypeName;
                    txtTripCriteriaTripDescription.Text = tripDetails.Description;
                }
                if (pnlTripStart.Visible)
                {
                    txtTripStartTripName.Text = tripDetails.Name;
                    txtTripStartTripType.Text = tripDetails.TripTypeName;
                    txtTripStartTripDescription.Text = tripDetails.Description;

                    includedEvents = tripDetails.TripEvents;
                    includedBucketViews = tripDetails.BucketsBalances;
                    this.ApplyEventFilter(tripDetails);
                    this.ApplyBucketEventFilter(tripDetails);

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
            DisableControls();
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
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
                    TripConfiguration tripConfig = new TripConfiguration();
                    tripConfig.Name = txtTripName.Text;
                    tripConfig.Description = txtTripDescription.Text;
                    tripConfig.Active = chkActive.Checked;
                    tripConfig.InactivityDays = Convert.ToInt64(txtInactivity.Text);
                    tripConfig.MaxDays = Convert.ToInt64(txtMaxDays.Text);
                    tripConfig.SortOrder = Convert.ToInt64(txtSortOrder.Text);
                    tripConfig.UseGamingDate = chkGamingDate.Checked;
                    tripConfig.TripTypeID = Convert.ToInt64(ddlTripType.SelectedValue);
                    tripConfig.Properties = new List<Property>();
                    tripConfig.CloseAtCheckout = chkCloseTrip.Checked;

                    if (Session[USER_SESSION_DATA] != null)
                    {
                        sessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                        tripConfig.CreatedBy = sessionInfo.LoginName;
                    }

                    InsertUpdateTripDefinition(tripConfig);
                    #endregion
                }
                if (pnlTripStart.Visible)
                {
                    TripConfiguration tripConfig = new TripConfiguration();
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

                    bool isBalanceAdjustment = false;
                    for (int i = 0; i < lstEventsIncluded.Items.Count; i++)
                    {
                        if (lstEventsIncluded.Items[i].Text == BALANCE_ADJUSTMENT)
                        {
                            isBalanceAdjustment = true;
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
                            InsertUpdateTripDefinition(tripConfig, true);
                        }
                    }
                }
                if (pnlTripType.Visible)
                {
                    TripsModelsRef.TripType tripTypeEntity = new TripsModelsRef.TripType();
                    tripTypeEntity.Name = txtTripTypeMain.Text.Trim();
                    tripTypeEntity.Description = txtTripTypeDescriptionMain.Text.Trim();
                    InsertUpdateTripType(tripTypeEntity);                   
                }
                if (pnlTripPropertyGroup.Visible)
                {
                    TripsModelsRef.PropertyGroups tripPropertyGroup = new TripsModelsRef.PropertyGroups();
                    tripPropertyGroup.Active = chkPropertyGroupActive.Checked;
                    tripPropertyGroup.Description = txtPropertyGroupDescription.Text.Trim();
                    tripPropertyGroup.Name = txtPropertyGroupName.Text.Trim();
                    List<TripsModelsRef.Property> lstProperties = new List<TripsModelsRef.Property>();

                    for (int i = 0; i < lstPropertyGroupsInclude.Items.Count; i++)
                    {
                        lstProperties.Add(new TripsModelsRef.Property { PropertyId = Convert.ToInt64(lstPropertyGroupsInclude.Items[i].Value) });
                    }

                    tripPropertyGroup.PropertyGroupsProperties = lstProperties;
                    InsertUpdatePropertyGroup(tripPropertyGroup,sessionInfo.LoginName);
                }
                if (pnlTripCriteria.Visible)
                {

                }
                if (pnlTripViews.Visible)
                {

                }
                if (pnlTripDetailsView.Visible)
                {

                }
            }           
        }

        private void InsertUpdatePropertyGroup(TripsModelsRef.PropertyGroups propertyGroups, string createdBy)
        {
            try
            {
                long result = -1;
                if (lstPropertyGroupSearch.SelectedIndex != -1)
                {
                    propertyGroups.UpdatedBy = createdBy;
                    propertyGroups.ID = Convert.ToInt64(lstPropertyGroupSearch.SelectedValue);
                    result = ApiHelper.RestApiAccess.UpdatePropertyGroup(propertyGroups.ID, propertyGroups);
                }
                else
                {
                    propertyGroups.CreatedBy = createdBy;
                    result = ApiHelper.RestApiAccess.AddPropertyGroup(propertyGroups);
                }

                if (result > 0)
                {
                    DisableControls();
                    SearchTripPropertyGroup();
                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Green;
                    lblTripPropertyGroupErrorMessage.Text = Localize("PROPERTY_GROUP_SAVE_SUCCESS");
                }
                else
                {
                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblTripPropertyGroupErrorMessage.Text = Localize("PROPERTY_GROUP_SAVE_ERROR");
                }
            }
            catch (Exception ex)
            {
                ErrorModel errorModel = null;
                bool IsSucess = TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                if (IsSucess && errorModel != null)
                {
                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblTripPropertyGroupErrorMessage.Text = errorModel.Detail;
                }
                else
                {
                    lblTripPropertyGroupErrorMessage.Text = Localize("ERROR_SEE_LOG_FOR_MORE_DETAILS");
                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                    ErrorLoggerDAL.ErrorLog("InsertUpdatePropertyGroup", "ManageTripDefinition", ex.Message);
                }
            }
        }


        #region Trip Type Save/Update

        private void InsertUpdateTripType(TripsModelsRef.TripType tripTypeEntity, bool isUpdateOnly = false)
        {
            try
            {
                long result = -1;
                if (lstTripTypeSearch.SelectedIndex != -1)
                {
                    tripTypeEntity.ID = Convert.ToInt64(lstTripTypeSearch.SelectedValue);
                    result = ApiHelper.RestApiAccess.UpdateTripType(tripTypeEntity.ID, tripTypeEntity);
                }
                else
                {
                    result = ApiHelper.RestApiAccess.CreateTripType(tripTypeEntity);
                }

                if (result > 0)
                {
                    DisableControls();
                    SearchTripType();
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Green;
                    lblTripTypeErrorMessage.Text = Localize("TRIP_TYPE_SAVED_SUCCESSFULLY");
                }
                else
                {
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblTripTypeErrorMessage.Text = Localize("ERROR_IN_SAVING_TRIP_TYPE");
                }
            }
            catch (Exception ex)
            {
                ErrorModel errorModel = null;
                bool IsSucess = TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                if (IsSucess && errorModel != null)
                {
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblTripTypeErrorMessage.Text = errorModel.Detail;
                }
                else
                {
                    lblTripTypeErrorMessage.Text = Localize("ERROR_SEE_LOG_FOR_MORE_DETAILS");
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                    ErrorLoggerDAL.ErrorLog("InsertUpdateTripType", "ManageTripDefinition", ex.Message);
                }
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
                            ErrorModel errorModelInstance = apiResponseModelInstance.Errors[0];
                            if (errorModelInstance != null && (Convert.ToInt32(errorModelInstance.ErrorCode) == 90058 || Convert.ToInt32(errorModelInstance.ErrorCode) == 90059 || Convert.ToInt32(errorModelInstance.ErrorCode) == 90060))
                            {
                                errorModel = errorModelInstance;
                                ParseSucess = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            { }
            return ParseSucess;
        }

        #endregion

        private void InsertUpdateTripDefinition(TripConfiguration tripConfig, bool isUpdateOnly = false)
        {
            long result = -1;
            if (lstTrips.SelectedIndex != -1)
            {
                tripConfig.TripID = Convert.ToInt64(lstTrips.SelectedValue);
                result = objTripConfigMgr.UpdateTrip(tripConfig);
            }
            else
            {
                if (isUpdateOnly)
                {
                    lblMessageGroup.ForeColor = System.Drawing.Color.Red;
                    lblMessageGroup.Text = "Please select a trip definition before saving.";
                    return;
                }
                else
                {
                    result = objTripConfigMgr.InsertTrip(tripConfig);
                }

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

        #region Validation

        private bool ValidateForm()
        {
            if (pnlTripType.Visible)
            {                
                if (string.IsNullOrWhiteSpace(txtTripTypeMain.Text))
                {
                    lblTripTypeErrorMessage.Text = Localize("TRIP_TYPE_NAME_CANNOT_BE_LEFT_BLANK");
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }                                
                if(CheckStringForSpecialCharacters(txtTripTypeMain.Text.Trim()))
                {
                    lblTripTypeErrorMessage.Text = Localize("TRIP_TYPE_NAME_CANNOT_CONTAIN_SPECIAL_CHARACTERS");
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (txtTripTypeMain.Text.Length > 50)
                {
                    lblTripTypeErrorMessage.Text = Localize("TRIP_TYPE_NAME_CHARACTERS_MAXIMUM_LENGTH");
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (txtTripTypeDescriptionMain.Text.Length > 50)
                {
                    lblTripTypeErrorMessage.Text = Localize("TRIP_TYPE_DESC_CHARACTERS_MAXIMUM_LENGTH");
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (CheckStringForSpecialCharacters(txtTripTypeDescriptionMain.Text.Trim()))
                {
                    lblTripTypeErrorMessage.Text = Localize("TRIP_TYPE_DESC_CANNOT_CONTAIN_SPECIAL_CHARACTERS");
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (IsTripTypesUnChanged())
                {
                    lblTripTypeErrorMessage.Text = Localize("NO_CHANGES_TO_SAVE");
                    lblTripTypeErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }                      
            }
            if (pnlTripPropertyGroup.Visible)
            {
                if (IsPropertyGroupUnChanged())
                {
                    lblTripPropertyGroupErrorMessage.Text = Localize("NO_CHANGES_TO_SAVE");
                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (string.IsNullOrWhiteSpace(txtPropertyGroupName.Text))
                {
                    lblTripPropertyGroupErrorMessage.Text = Localize("EMPTY_PROPERTY_GROUP_NAME");
                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (CheckStringForSpecialCharacters(txtPropertyGroupName.Text.Trim()))
                {
                    lblTripPropertyGroupErrorMessage.Text = Localize("GROUP_NAME_SPECIAL_CHARACTERS");
                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (CheckStringForSpecialCharacters(txtPropertyGroupDescription.Text.Trim()))
                {
                    lblTripPropertyGroupErrorMessage.Text = Localize("GROUP_DESCRIPTION_SPECIAL_CHARACTERS");
                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (lstPropertyGroupsInclude.Items.Count == 0)
                {
                    lblTripPropertyGroupErrorMessage.Text = Localize("EMPTY_PROPERTY_GROUP");
                    lblTripPropertyGroupErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }                
            }
            if (pnlTripViews.Visible)
            {
                string errorMessage = string.Empty;
                if (ddlPeriod1.SelectedIndex == 0 && ddlPeriod2.SelectedIndex == 0
                    && ddlPeriod3.SelectedIndex == 0 && ddlPeriod4.SelectedIndex == 0
                    && ddlPeriod5.SelectedIndex == 0 && ddlPeriod6.SelectedIndex == 0)
                {
                    lblTripViewsError.Text = "Please select at least one Comparison Period";
                    lblTripViewsError.ForeColor = System.Drawing.Color.Red;
                }
                errorMessage =  ValidateDropDownsForComparisonPeriod(ddlPeriod1);
                errorMessage += ValidateDropDownsForComparisonPeriod(ddlPeriod2);
                errorMessage += ValidateDropDownsForComparisonPeriod(ddlPeriod3);
                errorMessage += ValidateDropDownsForComparisonPeriod(ddlPeriod4);
                errorMessage += ValidateDropDownsForComparisonPeriod(ddlPeriod5);
                errorMessage += ValidateDropDownsForComparisonPeriod(ddlPeriod6);

                if (!string.IsNullOrEmpty(errorMessage))
                {
                    errorMessage = errorMessage.Substring(1);
                    lblTripViewsError.Text = "Please provide values for: " + errorMessage ;
                    lblTripViewsError.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if(lstDisplay.Items.Count == 0)
                {
                    lblTripViewsError.Text = "Please select at least one Trip Data Point to display.";
                    lblTripViewsError.ForeColor = System.Drawing.Color.Red;
                }
                
            }
            return true;
        }       

        private string ValidateDropDownsForComparisonPeriod(DropDownList dropDownList)
        {
            string message  = string.Empty;
            if(dropDownList.SelectedIndex != 0)
            {
                bool isDatePicker = dropDownList.SelectedItem.Text.Equals("Custom Date", StringComparison.InvariantCultureIgnoreCase);
                message = ControlsToValidate(dropDownList.ID.ToString(), isDatePicker);
            }
            return message;
        }
        private string ControlsToValidate(string control, bool isDatePicker)
        {
            string message = string.Empty;
            switch (control)
            {
                case DDLPERIOD1:
                    if(isDatePicker)
                    {
                        if(string.IsNullOrEmpty(txtStartDate1.Text))
                        {
                            message = ",Start Date for Period 1";
                        }
                        if(string.IsNullOrEmpty(txtEndDate1.Text))
                        {
                            message += ",End Date for Period 1";
                        }
                    }
                    else
                    {
                        if(string.IsNullOrEmpty(txtPeriod1.Text.Trim()))
                        {
                            message = ",Period 1";
                        }
                    }
                    break;
                case DDLPERIOD2:
                    if (isDatePicker)
                    {
                        if (string.IsNullOrEmpty(txtStartDate2.Text))
                        {
                            message = ",Start Date for Period 2";
                        }
                        if (string.IsNullOrEmpty(txtEndDate2.Text))
                        {
                            message += ",End Date for Period 2";
                        }
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(txtPeriod2.Text.Trim()))
                        {
                            message = ",Period 2";
                        }
                    }
                    break;
                case DDLPERIOD3:
                    if (isDatePicker)
                    {
                        if (string.IsNullOrEmpty(txtStartDate3.Text))
                        {
                            message = ",Start Date for Period 3";
                        }
                        if (string.IsNullOrEmpty(txtEndDate3.Text))
                        {
                            message += ",End Date for Period 3";
                        }
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(txtPeriod3.Text.Trim()))
                        {
                            message = ",Period 3";
                        }
                    }
                    break;
                case DDLPERIOD4:
                    if (isDatePicker)
                    {
                        if (string.IsNullOrEmpty(txtStartDate4.Text))
                        {
                            message = ",Start Date for Period 4";
                        }
                        if (string.IsNullOrEmpty(txtEndDate4.Text))
                        {
                            message += ",End Date for Period 4";
                        }
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(txtPeriod4.Text.Trim()))
                        {
                            message = ",Period 4";
                        }
                    }
                    break;
                case DDLPERIOD5:
                    if (isDatePicker)
                    {
                        if (string.IsNullOrEmpty(txtStartDate5.Text))
                        {
                            message = ",Start Date for Period 5";
                        }
                        if (string.IsNullOrEmpty(txtEndDate5.Text))
                        {
                            message += ",End Date for Period 5";
                        }
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(txtPeriod5.Text.Trim()))
                        {
                            message = ",Period 5";
                        }
                    }
                    break;
                case DDLPERIOD6:
                    if (isDatePicker)
                    {
                        if (string.IsNullOrEmpty(txtStartDate6.Text))
                        {
                            message = ",Start Date for Period 6";
                        }
                        if (string.IsNullOrEmpty(txtEndDate6.Text))
                        {
                            message += ",End Date for Period 6";
                        }
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(txtPeriod6.Text.Trim()))
                        {
                            message = ",Period 6";
                        }
                    }

                    break;
                default:

                    break;
            }
            return message;
        }
        private bool CheckStringForSpecialCharacters(string InputString)
        {
            bool HasSpecialCharacters = false;  
            if(!string.IsNullOrEmpty(InputString))
            {
                if (InputString.All(x => char.IsLetterOrDigit(x) || char.IsWhiteSpace(x) || x == 95 || x == 45))
                {
                    HasSpecialCharacters = false;
                }   
                else
                {
                    HasSpecialCharacters = true;
                }
            }            
            return HasSpecialCharacters;
        }

        private bool IsTripTypesUnChanged()
        {
            bool isChanged = false;
            try
            {
                if (lstTripTypeSearch.SelectedIndex >= 0)
                {
                    TripsModelsRef.TripType tripTypeEntity = ApiHelper.RestApiAccess.GetTripTypeById(Convert.ToInt64(lstTripTypeSearch.SelectedValue));
                    if (tripTypeEntity != null)
                    {
                        if (string.Equals(tripTypeEntity.Name, txtTripTypeMain.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            && string.Equals(tripTypeEntity.Description, txtTripTypeDescriptionMain.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            isChanged = true;
                        }
                    }
                }
                else
                {
                    isChanged = txtTripTypeMain.Text.Trim() == string.Empty && txtTripTypeDescriptionMain.Text.Trim() == string.Empty;                    
                }
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckFormChanges", "ManageTripDefinition", ex.Message);
            }            
            return isChanged;
        }

        private bool IsPropertyGroupUnChanged()
        {
            bool isUnchanged = false;
            try
            {
                if (lstPropertyGroupSearch.SelectedIndex >= 0)
                {
                    TripsModelsRef.PropertyGroups propertyGroups = ApiHelper.RestApiAccess.GetPropertyGroupById(Convert.ToInt64(lstPropertyGroupSearch.SelectedValue));
                    if (propertyGroups != null)
                    {
                        if (string.Equals(propertyGroups.Name, txtPropertyGroupName.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            && string.Equals(propertyGroups.Description, txtPropertyGroupDescription.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                            && propertyGroups.Active == chkPropertyGroupActive.Checked
                            && !HasPropertiesInPropertyGroupChanged(propertyGroups.PropertyGroupsProperties))
                        {
                            isUnchanged = true;
                        }
                    }
                }
                else
                {
                    isUnchanged = txtPropertyGroupName.Text.Trim() == string.Empty 
                                && txtPropertyGroupDescription.Text.Trim() == string.Empty 
                                && chkPropertyGroupActive.Checked == true
                                && lstPropertyGroupsInclude.Items.Count == 0;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckFormChanges", "ManageTripDefinition", ex.Message);
            }
            return isUnchanged;
        }

        private bool HasPropertiesInPropertyGroupChanged(List<TripsModelsRef.Property> properties)
        {
            bool isChanged = false;
            var lstProperties = new List<TripsModelsRef.Property>();
            for (int i = 0; i < lstPropertyGroupsInclude.Items.Count; i++)
            {
                lstProperties.Add(new TripsModelsRef.Property { PropertyId = Convert.ToInt64(lstPropertyGroupsInclude.Items[i].Value), PropertyName = lstPropertyGroupsInclude.Items[i].Text.Trim() });
            }
            foreach(var property in properties)
            {
                if(!lstProperties.Where(x => x.PropertyId == property.PropertyId).Any())
                {
                    isChanged = true;
                    break;
                }
            }

            foreach (var property in lstProperties)
            {
                if (!properties.Where(x => x.PropertyId == property.PropertyId).Any())
                {
                    isChanged = true;
                    break;
                }
            }
            return isChanged;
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

        private void SearchTripType()
        {
            try
            {
                List<TripsModelsRef.TripType> list = ApiHelper.RestApiAccess.GetAllTripTypes();
                if (txtTripTypeSearch.Text != "") list = list.FindAll(x => x.Name.ToLower().Contains(txtTripTypeSearch.Text.ToLower()));
                lstTripTypeSearch.DataSource = list.OrderBy(p => p.Name);
                lstTripTypeSearch.DataTextField = CommonSharedRef.GlobalConstants.NAME;
                lstTripTypeSearch.DataValueField = CommonSharedRef.GlobalConstants.ID;
                lstTripTypeSearch.DataBind();

                //Tooltip for all items of listbox
                foreach (ListItem lst in lstTripTypeSearch.Items)
                {
                    lst.Attributes.Add("title", lst.Text);
                }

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

        private void SearchTripPropertyGroup()
        {
            try
            {
                List<TripsModelsRef.PropertyGroups> list = ApiHelper.RestApiAccess.GetAllPropertyGroups();
                if (txtPropertyGroupSearch.Text != "") list = list.FindAll(x => x.Name.ToLower().Contains(txtPropertyGroupSearch.Text.ToLower()));
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlPropertyGroupSearch.SelectedItem.Text.ToString()))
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

                lstPropertyGroupSearch.DataSource = list.OrderBy(p => p.Name);
                lstPropertyGroupSearch.DataTextField = "Name";
                lstPropertyGroupSearch.DataValueField = "ID";
                lstPropertyGroupSearch.DataBind();

                //Tooltip for all items of listbox
                foreach (ListItem lst in lstPropertyGroupSearch.Items)
                {
                    lst.Attributes.Add("title", lst.Text);
                }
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
            if (pnlTripStart.Visible)
            {
                includedEvents = new List<TripEvents>();
                includedBucketViews = new List<AdjustBalanceBuckets>();
                txtEventIncluded.Text = string.Empty;
                txtEventNotIncluded.Text = string.Empty;
                txtNotIncludedBuckets.Text = string.Empty;
                txtIncludedBuckets.Text = string.Empty;
                txtEventIncluded.Text = string.Empty;
                txtEventIncluded.Enabled = true;
                txtEventNotIncluded.Text = string.Empty;
                txtEventNotIncluded.Enabled = true;
                lstEventsIncluded.Enabled = true;
                lstEventsNotIncluded.Enabled = true;
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
                btnAddOne.Enabled = true;
                btnAddAll.Enabled = true;
                btnRemoveAll.Enabled = true;
                btnRemoveOne.Enabled = true;
                lstEventsIncluded.Enabled = true;
                lstEventsNotIncluded.Enabled = true;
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
            }
            if (pnlTripCriteria.Visible)
            {
                txtCountryIncluded.Text = string.Empty;
                txtCountryNotIncluded.Text = string.Empty;
                txtCountyIncluded.Text = string.Empty;
                txtCountyNotIncluded.Text = string.Empty;
                txtStateIncluded.Text = string.Empty;
                txtStateNotIncluded.Text = string.Empty;
                txtZipCodeIncluded.Text = string.Empty;
                txtZipCodeNotIncluded.Text = string.Empty;
                lstCountryIncluded.Enabled = true;
                lstCountryNotIncuded.Enabled = true;
                lstStateIncluded.Enabled = true;
                lstStateNotIncluded.Enabled = true;
                lstCountyIncluded.Enabled = true;
                lstCountyNotIncluded.Enabled = true;
                lstZipCodeIncluded.Enabled = true;
                lstZipCodeNotIncluded.Enabled = true;
                txtCountryIncluded.Enabled = true;
                txtCountryNotIncluded.Enabled = true;
                txtCountyIncluded.Enabled = true;
                txtCountyNotIncluded.Enabled = true;
                txtStateIncluded.Enabled = true;
                txtStateNotIncluded.Enabled = true;
                txtZipCodeIncluded.Enabled = true;
                txtZipCodeNotIncluded.Enabled = true;
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
            }
            if (pnlTripType.Visible)
            {
                txtTripTypeMain.Text = string.Empty;
                txtTripTypeDescriptionMain.Text = string.Empty;
                txtTripTypeMain.ToolTip = string.Empty;
                txtTripTypeDescriptionMain.ToolTip = string.Empty;
                txtTripTypeDescriptionMain.Enabled = true;
                txtTripTypeMain.Enabled = true;
                btnSave.Visible = true;
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
                lblTripTypeErrorMessage.Text = string.Empty;                
            }
            if (pnlTripPropertyGroup.Visible)
            {
                txtPropertyGroupName.Text = string.Empty;
                txtPropertyGroupName.Enabled = true;
                txtPropertyGroupDescription.Text = string.Empty;
                txtPropertyGroupDescription.Enabled = true;
                chkPropertyGroupActive.Checked = true;
                chkPropertyGroupActive.Enabled = true;
                lstPropertyGroupsExclude.Enabled = true;
                lstPropertyGroupsInclude.Enabled = true;
                txtPropertyGroupsExclude.Enabled = true;
                txtPropertyGroupsExclude.Text = string.Empty;
                txtPropertyGroupsInclude.Enabled = true;
                txtPropertyGroupsInclude.Text = string.Empty;
                lblTripPropertyGroupErrorMessage.Text = string.Empty;
                lstPropertyGroupsInclude.Items.Clear();
                lstPropertyGroupsInclude.DataSource = null;
                lstPropertyGroupsInclude.DataBind();
                PopulateProperty(lstPropertyGroupsExclude);
            }
            if (pnlTrip.Visible)
            {
                txtTripName.Text = String.Empty;
                txtTripName.Enabled = true;
                txtTripDescription.Text = String.Empty;
                txtTripDescription.Enabled = true;
                txtInactivity.Text = String.Empty;
                txtInactivity.Enabled = true;
                txtMaxDays.Text = String.Empty;
                txtMaxDays.Enabled = true;
                txtSortOrder.Text = String.Empty;
                chkActive.Checked = false;
                chkActive.Enabled = true;
                chkGamingDate.Checked = false;
                chkGamingDate.Enabled = true;
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
                txtSortOrder.Enabled = true;
                ddlTripType.Enabled = true;
                lstTripPropertiesIncluded.Enabled = true;
                lstTripPropertiesNotIncluded.Enabled = true;
                txtIncludedTripProperties.Text = string.Empty;
                txtIncludedTripProperties.Enabled = true;
                txtNotIncludedTripProperties.Text = string.Empty;
                txtNotIncludedTripProperties.Enabled = true;
                chkCloseTrip.Enabled = true;
                chkCloseTrip.Checked = false;
            }
            if (pnlTripViews.Visible)
            {
                divPeriod1.Visible = false;
                divPeriod11.Visible = false;
                divPeriod12.Visible = false;
                divPeriod2.Visible = false;
                divPeriod21.Visible = false;
                divPeriod22.Visible = false;
                divPeriod3.Visible = false;
                divPeriod31.Visible = false;
                divPeriod32.Visible = false;
                divPeriod4.Visible = false;
                divPeriod41.Visible = false;
                divPeriod41.Visible = false;
                divPeriod42.Visible = false;
                divPeriod5.Visible = false;
                divPeriod51.Visible = false;
                divPeriod52.Visible = false;
                divPeriod6.Visible = false;
                divPeriod61.Visible = false;
                divPeriod62.Visible = false;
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
                chkActive.Checked = false;
                chkActive.Enabled = false;
                chkGamingDate.Checked = false;
                chkGamingDate.Enabled = false;
                btnSave.Enabled = false;
                btnCancel.Enabled = false;
                lstTripPropertiesNotIncluded.Enabled = false;
                lstTripPropertiesIncluded.Enabled = false;
                txtIncludedTripProperties.Text = string.Empty;
                txtIncludedTripProperties.Enabled = false;
                txtNotIncludedTripProperties.Text = string.Empty;
                txtNotIncludedTripProperties.Enabled = false;
                chkCloseTrip.Enabled = false;
                chkCloseTrip.Checked = false;
            }
            if (pnlTripType.Visible)
            {
                txtTripTypeMain.Text = string.Empty;
                txtTripTypeMain.Enabled = false;
                txtTripTypeDescriptionMain.Text = string.Empty;
                txtTripTypeDescriptionMain.Enabled = false;
                lblTripTypeErrorMessage.Text = string.Empty;
            }
            if (pnlTripStart.Visible)
            {
                includedEvents = new List<TripEvents>();
                includedBucketViews = new List<AdjustBalanceBuckets>();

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
            if (pnlTripCriteria.Visible)
            {
                txtTripCriteriaTripType.Text = string.Empty;
                txtTripCriteriaTripType.Enabled = false;
                txtTripCriteriaTripName.Text = string.Empty;
                txtTripCriteriaTripName.Enabled = false;
                txtTripCriteriaTripDescription.Text = string.Empty;
                txtTripCriteriaTripDescription.Enabled = false;
                txtCountryIncluded.Text = string.Empty;
                txtCountryNotIncluded.Text = string.Empty;
                txtStateIncluded.Text = string.Empty;
                txtStateNotIncluded.Text = string.Empty;
                txtCountyIncluded.Text = string.Empty;
                txtCountyNotIncluded.Text = string.Empty;
                txtZipCodeIncluded.Text = string.Empty;
                txtZipCodeNotIncluded.Text = string.Empty;
                txtCountryIncluded.Enabled = false;
                txtCountryNotIncluded.Enabled = false;
                txtStateIncluded.Enabled = false;
                txtStateNotIncluded.Enabled = false;
                txtCountyIncluded.Enabled = false;
                txtCountyNotIncluded.Enabled = false;
                txtZipCodeIncluded.Enabled = false;
                txtZipCodeNotIncluded.Enabled = false;
                lstCountryIncluded.Enabled = false;
                lstCountryNotIncuded.Enabled = false;
                lstStateIncluded.Enabled = false;
                lstStateNotIncluded.Enabled = false;
                lstCountyIncluded.Enabled = false;
                lstCountyNotIncluded.Enabled = false;
                lstZipCodeIncluded.Enabled = false;
                lstZipCodeNotIncluded.Enabled = false;
            }
            if (pnlTripPropertyGroup.Visible)
            {
                lstPropertyGroupSearch.SelectedIndex = -1;
                chkPropertyGroupActive.Checked = false;
                chkPropertyGroupActive.Enabled = false;
                txtPropertyGroupName.Text = string.Empty;
                txtPropertyGroupName.Enabled = false;
                txtPropertyGroupDescription.Text = string.Empty;
                txtPropertyGroupDescription.Enabled = false;
                lstPropertyGroupsExclude.Enabled = false;
                lstPropertyGroupsInclude.Enabled = false;
                txtPropertyGroupsInclude.Text = string.Empty;
                txtPropertyGroupsInclude.Enabled = false;
                txtPropertyGroupsExclude.Text = string.Empty;
                txtPropertyGroupsExclude.Enabled = false;
                lstPropertyGroupsExclude.Enabled = false;
                lstPropertyGroupsInclude.Enabled = false;
                lstPropertyGroupsInclude.Items.Clear();
                lstPropertyGroupsInclude.DataSource = null;
                lstPropertyGroupsInclude.DataBind();
                PopulateProperty(lstPropertyGroupsExclude);
            }

        }

        /// <summary>
        /// Populates the property.
        /// </summary>
        private void PopulateProperty(ListBox lstBox, bool isMultiselect = false)
        {
            var propertyIds = Session["AssignedProperties"];

            var dsProperties = objPlayerManager.GetSyncPropertyByPropertyIdList(Convert.ToString(propertyIds));
            if (dsProperties != null && dsProperties.Tables != null && dsProperties.Tables.Count > 0)
            {
                lstBox.DataSource = dsProperties.SortDataSetByColumn("PropertyName");
                lstBox.DataTextField = "PropertyName";
                lstBox.DataValueField = "PropertyID";
                lstBox.DataBind();
                if(isMultiselect)
                {
                    foreach (ListItem property in lstBox.Items)
                    {
                        property.Selected = true;
                    }
                }
                
            }
        }

        private void PopulateRatingType()
        {
            ManageBaseReinvestmentDal manageDal = new ManageBaseReinvestmentDal();
            List<LookupInfo> stList = manageDal.GetRatingTypeList();
            // Rating type drop down
            ddlRatingType.DataSource = stList;
            ddlRatingType.DataTextField = "Name";
            ddlRatingType.DataValueField = "ID";
            ddlRatingType.DataBind();

            foreach (ListItem ratingType in ddlRatingType.Items)
            {
                ratingType.Selected = true;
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

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(pnlTrip.Visible)
            {
                SearchTrips();
            }
            if(pnlTripPropertyGroup.Visible)
            {
                SearchTripPropertyGroup();
            }
        }

        protected void btnTrip_Click(object sender, EventArgs e)
        {   
            if(e != null)
            {
                var imgBtnSelected = (LinkButton)sender;
                bool IsWarningPopupOpen = ShowWarningPopupOnTabChange(imgBtnSelected.ID);
                if(!IsWarningPopupOpen)
                {
                    ChangeTab(sender);
                }
            }
            else
            {
                ChangeTab(sender);
            }                        
        }

        private void ChangeTab(object sender)
        {
            ResetControls();
            var imgBtnSelected = (LinkButton)sender;
            btnTrip.CssClass = Localize("cssLinkInActive");
            btnTripCriteria.CssClass = Localize("cssLinkInActive");
            btnTripPropertyGroup.CssClass = Localize("cssLinkInActive");
            btnTripStart.CssClass = Localize("cssLinkInActive");
            btnTripType.CssClass = Localize("cssLinkInActive");
            btnTripViews.CssClass = Localize("cssLinkInActive");
            btnTripsDetailView.CssClass = Localize("cssLinkInActive");            
            switch (imgBtnSelected.ID)
            {
                case BtnTrip:
                    pnlTripCriteria.Visible = false;
                    pnlTripPropertyGroup.Visible = false;
                    pnlTripStart.Visible = false;
                    pnlTripType.Visible = false;
                    pnlTripViews.Visible = false;
                    pnlTrip.Visible = true;
                    btnTrip.AddCssClass("nav-link active");
                    divTripsSearch.Visible = true;
                    divTripTypeSearch.Visible = false;
                    divPropertyGroupSearch.Visible = false;
                    btnAddTripDefinition.Visible = true;
                    pnlTripDetailsView.Visible = false;
                    SearchTrips();
                    break;

                case BtnTripType:
                    pnlTripCriteria.Visible = false;
                    pnlTripPropertyGroup.Visible = false;
                    pnlTripStart.Visible = false;
                    pnlTripViews.Visible = false;
                    pnlTrip.Visible = false;
                    pnlTripType.Visible = true;
                    btnTripType.AddCssClass("nav-link active");
                    divTripsSearch.Visible = false;
                    divTripTypeSearch.Visible = true;
                    divPropertyGroupSearch.Visible = false;
                    btnAddTripDefinition.Visible = true;
                    pnlTripDetailsView.Visible = false;
                    SearchTripType();
                    break;

                case BtnTripCriteria:
                    pnlTripPropertyGroup.Visible = false;
                    pnlTripDetailsView.Visible = false;
                    pnlTripStart.Visible = false;
                    pnlTripType.Visible = false;
                    pnlTripViews.Visible = false;
                    pnlTrip.Visible = false;
                    pnlTripCriteria.Visible = true;
                    btnTripCriteria.AddCssClass("nav-link active");
                    divTripsSearch.Visible = true;
                    divTripTypeSearch.Visible = false;
                    divPropertyGroupSearch.Visible = false;
                    btnAddTripDefinition.Visible = false;
                    SearchTrips();
                    break;
                case BtnTripViews:
                    pnlTripCriteria.Visible = false;
                    pnlTripDetailsView.Visible = false;
                    pnlTripPropertyGroup.Visible = false;
                    pnlTripStart.Visible = false;
                    pnlTripType.Visible = false;
                    pnlTrip.Visible = false;
                    pnlTripViews.Visible = true;
                    btnTripViews.AddCssClass("nav-link active");
                    divTripsSearch.Visible = false;
                    divTripTypeSearch.Visible = false;
                    divPropertyGroupSearch.Visible = false;
                    btnAddTripDefinition.Visible = false;
                    ResetControls();
                    GetTripViewForEnterpriseLevel();
                    break;
                case BtnTripStart:
                    pnlTripCriteria.Visible = false;
                    pnlTripDetailsView.Visible = false;
                    pnlTripPropertyGroup.Visible = false;
                    pnlTripType.Visible = false;
                    pnlTripViews.Visible = false;
                    pnlTrip.Visible = false;
                    pnlTripStart.Visible = true;
                    btnTripStart.AddCssClass("nav-link active");
                    divTripsSearch.Visible = true;
                    divTripTypeSearch.Visible = false;
                    divPropertyGroupSearch.Visible = false;
                    btnAddTripDefinition.Visible = false;
                    btnAddTripDefinition.Visible = false;
                    SearchTrips();
                    break;
                case BtnTripPropertyGroup:
                    pnlTripCriteria.Visible = false;
                    pnlTripDetailsView.Visible = false;
                    pnlTripStart.Visible = false;
                    pnlTripType.Visible = false;
                    pnlTripViews.Visible = false;
                    pnlTrip.Visible = false;
                    pnlTripPropertyGroup.Visible = true;
                    btnTripPropertyGroup.AddCssClass("nav-link active");
                    divTripsSearch.Visible = false;
                    divTripTypeSearch.Visible = false;
                    divPropertyGroupSearch.Visible = true;
                    btnAddTripDefinition.Visible = true;
                    SearchTripPropertyGroup();
                    break;
                case BtnTripsDetailView:
                    pnlTripCriteria.Visible = false;
                    pnlTripPropertyGroup.Visible = false;
                    pnlTripStart.Visible = false;
                    pnlTripType.Visible = false;
                    pnlTrip.Visible = false;
                    pnlTripViews.Visible = false;
                    divTripsSearch.Visible = false;
                    divTripTypeSearch.Visible = false;
                    divPropertyGroupSearch.Visible = false;
                    pnlTripDetailsView.Visible = true;
                    btnAddTripDefinition.Visible = false;
                    btnTripsDetailView.AddCssClass("nav-link active");
                    PopulateMasterTripDetailViewData();
                    break;
            }
        }

        private bool ShowWarningPopupOnTabChange(string trip_Action)
        {
            bool IsWarningPopupOpen = false;
            if(pnlTrip.Visible)
            {

            }
            if(pnlTripType.Visible)
            {
                if (!IsTripTypesUnChanged())
                {
                    Trip_Action = trip_Action;
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
                    IsWarningPopupOpen = true;
                }
            }
            if(pnlTripPropertyGroup.Visible)
            {
                if(!IsPropertyGroupUnChanged())
                {
                    Trip_Action = trip_Action;
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
                    IsWarningPopupOpen = true;
                }
            }
            if(pnlTripCriteria.Visible)
            {

            }
            if(pnlTripViews.Visible)
            {

            }
            if(pnlTripStart.Visible)
            {

            }
            if(pnlTripDetailsView.Visible)
            {

            }
            return IsWarningPopupOpen;
        }

        protected void lstTripTypeSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                long selectedTripTypeId = Convert.ToInt64(lstTripTypeSearch.SelectedValue);
                if (selectedTripTypeId > 0)
                {
                    TripsModelsRef.TripType tripTypeEntity = ApiHelper.RestApiAccess.GetTripTypeById(selectedTripTypeId);
                    if (tripTypeEntity != null)
                    {
                        ResetControls();
                        PopulateTripType(tripTypeEntity);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstTripTypeSearch_SelectedIndexChanged", "ManageTripDefinition", ex.Message);
            }
        }

        protected void lstPropertyGroupSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            long selectedPropertyGroupId = Convert.ToInt64(lstPropertyGroupSearch.SelectedValue);
            if (selectedPropertyGroupId > 0)
            {
                TripsModelsRef.PropertyGroups tripPropertyGroupEntity = ApiHelper.RestApiAccess.GetPropertyGroupById(selectedPropertyGroupId);
                ResetControls();
                PopulateTripPropertyGroup(tripPropertyGroupEntity);
            }
        }

        private void PopulateTripType(TripsModelsRef.TripType tripType)
        {
            txtTripTypeMain.Text = tripType.Name;
            txtTripTypeMain.ToolTip = txtTripTypeMain.Text;
            txtTripTypeDescriptionMain.Text = tripType.Description;
            txtTripTypeDescriptionMain.ToolTip = txtTripTypeDescriptionMain.Text;
        }

        private void PopulateTripPropertyGroup(TripsModelsRef.PropertyGroups tripPropertyGroup)
        {
            txtPropertyGroupName.Text = tripPropertyGroup.Name;
            txtPropertyGroupDescription.Text = tripPropertyGroup.Description;
            chkPropertyGroupActive.Checked = tripPropertyGroup.Active;

            List<TripsModelsRef.Property> allProperties = new List<TripsModelsRef.Property>();
            var propertyIds = Session["AssignedProperties"];
            var dsProperties = objPlayerManager.GetSyncPropertyByPropertyIdList(Convert.ToString(propertyIds));
            if (dsProperties != null && dsProperties.Tables.Count > 0)
            {
                allProperties = dsProperties.Tables[0].AsEnumerable().Select(dataRow => new TripsModelsRef.Property
                {
                    PropertyName = dataRow.Field<string>("PropertyName"),
                    PropertyId = dataRow.Field<long>("PropertyID")
                }).ToList();
            }
            var excludedProperties = allProperties.Where(y => !tripPropertyGroup.PropertyGroupsProperties.Any(z => z.PropertyId == y.PropertyId)).ToList();

            lstPropertyGroupsExclude.DataSource = excludedProperties;
            lstPropertyGroupsExclude.DataTextField = "PropertyName";
            lstPropertyGroupsExclude.DataValueField = "PropertyId";
            lstPropertyGroupsExclude.DataBind();

            lstPropertyGroupsInclude.DataSource = tripPropertyGroup.PropertyGroupsProperties;
            lstPropertyGroupsInclude.DataTextField = "PropertyName";
            lstPropertyGroupsInclude.DataValueField = "PropertyId";
            lstPropertyGroupsInclude.DataBind();
        }

        private List<ListBox> GetListBox(string paramterName)
        {
            List<ListBox> lstBox = new List<ListBox>();
            if (paramterName == "PropertyGroups")
            {
                lstBox.Insert(0, lstPropertyGroupsExclude);
                lstBox.Insert(1, lstPropertyGroupsInclude);
            }
            if (paramterName == "TripViews")
            {
                lstBox.Insert(0, lstDoNotDisplay);
                lstBox.Insert(1, lstDisplay);
            }
            if (paramterName == "TripProperty")
            {
                lstBox.Insert(0, lstTripPropertiesNotIncluded);
                lstBox.Insert(1, lstTripPropertiesIncluded);
            }
            if (paramterName == "Country")
            {
                lstBox.Insert(0, lstCountryNotIncuded);
                lstBox.Insert(1, lstCountryIncluded);
            }
            if (paramterName == "State")
            {
                lstBox.Insert(0, lstStateNotIncluded);
                lstBox.Insert(1, lstStateIncluded);
            }
            if (paramterName == "County")
            {
                lstBox.Insert(0, lstCountyNotIncluded);
                lstBox.Insert(1, lstCountyIncluded);
            }
            if (paramterName == "ZipCode")
            {
                lstBox.Insert(0, lstZipCodeNotIncluded);
                lstBox.Insert(1, lstZipCodeIncluded);
            }
            if (paramterName == "DetailsView")
            {
                lstBox.Insert(0, lstTripsDetailsViewExclude);
                lstBox.Insert(1, lstTripsDetailsViewInclude);
            }
            return lstBox;
        }

        protected void imgAddOne_Command(object sender, CommandEventArgs e)
        {
            string parameter = e.CommandArgument.ToString();
            ListBox listBox1;
            ListBox listBox2;
            List<ListBox> lstBox = GetListBox(parameter);
            if (lstBox != null && lstBox.Any())
            {
                listBox1 = lstBox[0];
                listBox2 = lstBox[1];
                for (int i = listBox1.Items.Count - 1; i >= 0; i--)
                {
                    if (listBox1.Items[i].Selected)
                    {
                        listBox2.Items.Add(listBox1.Items[i]);
                        listBox2.ClearSelection();
                        listBox1.Items.Remove(listBox1.Items[i]);
                    }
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
                listBox1 = lstBox[0];
                listBox2 = lstBox[1];
                while (listBox1.Items.Count != 0)
                {
                    for (int i = 0; i < listBox1.Items.Count; i++)
                    {
                        listBox2.Items.Add(listBox1.Items[i]);
                        listBox1.Items.Remove(listBox1.Items[i]);
                    }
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
                listBox1 = lstBox[0];
                listBox2 = lstBox[1];
                for (int i = listBox2.Items.Count - 1; i >= 0; i--)
                {
                    if (listBox2.Items[i].Selected)
                    {
                        ListItem item = listBox2.Items[i];
                        listBox1.Items.Add(item);
                        listBox1.ClearSelection();
                        listBox2.Items.Remove(item);
                    }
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
                listBox1 = lstBox[0];
                listBox2 = lstBox[1];
                while (listBox2.Items.Count != 0)
                {
                    for (int i = 0; i < listBox2.Items.Count; i++)
                    {
                        listBox1.Items.Add(listBox2.Items[i]);
                        listBox2.Items.Remove(listBox2.Items[i]);
                    }
                }
            }
        }

        private void PopulateMasterTripDetailViewData()
        {
            List<TripViewsEntities> lstDonotDisplayEntities = new List<TripViewsEntities>();
            lstDonotDisplayEntities.Add(new TripViewsEntities { ID = 1, Name = "Number of Days Played" });
            lstDonotDisplayEntities.Add(new TripViewsEntities { ID = 2, Name = "Total Actual" });
            lstDonotDisplayEntities.Add(new TripViewsEntities { ID = 3, Name = "Average Daily Theo" });

            List<TripViewsEntities> lstDisplayEntities = new List<TripViewsEntities>();
            lstDisplayEntities.Add(new TripViewsEntities { ID = 4, Name = "Average Pit Daily Theo" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 5, Name = "Non Gaming Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 6, Name = "Others Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 7, Name = "Adjusted" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 8, Name = "Total Theo" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 9, Name = "Universal Promo Adjusted" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 10, Name = "Total Slot Theo" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 11, Name = "Non Gaming Spend" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 12, Name = "Slot Earned" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 13, Name = "Award Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 9, Name = "Universal Promo Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 10, Name = "Average Slot Daily Theo" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 11, Name = "Offer Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 12, Name = "Slot Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 13, Name = "Tier Points" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 12, Name = "Prize Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 13, Name = "Non Gaming Earned" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 12, Name = "Other Earned" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 13, Name = "Total Coin In" });

            lstTripsDetailsViewExclude.DataSource = lstDonotDisplayEntities;
            lstTripsDetailsViewExclude.DataTextField = "Name";
            lstTripsDetailsViewExclude.DataValueField = "ID";
            lstTripsDetailsViewExclude.DataBind();

            lstTripsDetailsViewInclude.DataSource = lstDisplayEntities;
            lstTripsDetailsViewInclude.DataTextField = "Name";
            lstTripsDetailsViewInclude.DataValueField = "ID";
            lstTripsDetailsViewInclude.DataBind();
        }

        private void PopulateDropDownsForPeriodAttributes(DropDownList dropDown, List<TripsModelsRef.TripViews.TripPeriodAttributes> tripPeriodAttributes)
        {
            //dropDown.DataSource = tripPeriodAttributes;
            //dropDown.DataTextField = "TripPeriodAttributeDisplayName";
            //dropDown.DataValueField = "TripPeriodAttributeID";
            //dropDown.DataBind();
            dropDown.Items.Insert(0, "-Select-");
            dropDown.Items.Insert(1, "Current Trip");
            dropDown.Items.Insert(2, "Last Trip");
            dropDown.Items.Insert(3, "Last Days");
            dropDown.Items.Insert(4, "Last Month");
            dropDown.Items.Insert(5, "Custom Date");

            dropDown.SelectedIndex = 0;
        }

        private void GetRatingTypes()
        {

        }
        private void GetTripViewForEnterpriseLevel()
        {
            PopulateProperty(ddlProperty,true);
            PopulateRatingType();
            //Get the period Attributes
            List<TripsModelsRef.TripViews.TripPeriodAttributes> tripPeriodAttributes = new List<TripsModelsRef.TripViews.TripPeriodAttributes>();
            //if (tripPeriodAttributes != null && tripPeriodAttributes.Count > 0)
            //{
            PopulateDropDownsForPeriodAttributes(ddlPeriod1, tripPeriodAttributes);
            PopulateDropDownsForPeriodAttributes(ddlPeriod2, tripPeriodAttributes);
            PopulateDropDownsForPeriodAttributes(ddlPeriod3, tripPeriodAttributes);
            PopulateDropDownsForPeriodAttributes(ddlPeriod4, tripPeriodAttributes);
            PopulateDropDownsForPeriodAttributes(ddlPeriod5, tripPeriodAttributes);
            PopulateDropDownsForPeriodAttributes(ddlPeriod6, tripPeriodAttributes);
            //}

            //Setting the period attribute values
            TripsModelsRef.TripViews.TripPeriodAttributesMapping tripMappingAttributes = new TripsModelsRef.TripViews.TripPeriodAttributesMapping();
            tripMappingAttributes.AttributeValues = new List<TripsModelsRef.TripViews.TripMappingAttributeValues>();
            ddlPeriod1.SelectedValue = (tripMappingAttributes.AttributeValues.Where(x => x.SortOrder == 1)).FirstOrDefault()?.TripPeriodAttributeID.ToString();
            ddlPeriod2.SelectedValue = (tripMappingAttributes.AttributeValues.Where(x => x.SortOrder == 2)).FirstOrDefault()?.TripPeriodAttributeID.ToString();
            ddlPeriod3.SelectedValue = (tripMappingAttributes.AttributeValues.Where(x => x.SortOrder == 3)).FirstOrDefault()?.TripPeriodAttributeID.ToString();
            ddlPeriod4.SelectedValue = (tripMappingAttributes.AttributeValues.Where(x => x.SortOrder == 4)).FirstOrDefault()?.TripPeriodAttributeID.ToString();
            ddlPeriod5.SelectedValue = (tripMappingAttributes.AttributeValues.Where(x => x.SortOrder == 5)).FirstOrDefault()?.TripPeriodAttributeID.ToString();
            ddlPeriod6.SelectedValue = (tripMappingAttributes.AttributeValues.Where(x => x.SortOrder == 6)).FirstOrDefault()?.TripPeriodAttributeID.ToString();

            //Populating the trip data points
            List<TripsModelsRef.TripViews.TripDataPointUser> tripDataPoints = new List<TripsModelsRef.TripViews.TripDataPointUser>();

            lstDoNotDisplay.DataSource = tripDataPoints.Where(x => x.IsVisibleOnUI == false).ToList();
            lstDoNotDisplay.DataTextField = "TripDataPointName";
            lstDoNotDisplay.DataValueField = "TripDataPointID";
            lstDoNotDisplay.DataBind();

            lstDisplay.DataSource = tripDataPoints.Where(x => x.IsVisibleOnUI == true).ToList(); ;
            lstDisplay.DataTextField = "TripDataPointName";
            lstDisplay.DataValueField = "TripDataPointID";
            lstDisplay.DataBind();
        }

        protected void btnExtUp_Click(object sender, EventArgs e)
        {
            try
            {
                ListBox listBox = new ListBox();
                if (pnlTripViews.Visible)
                {
                    listBox = lstDisplay;
                }
                else
                {
                    listBox = lstTripsDetailsViewInclude;
                }
                MoveUp(listBox);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void MoveUp(ListBox listBox)
        {
            if (listBox.Items.Count == 1)
            {
                return;
            }

            if (listBox.SelectedIndex != -1)
            {
                int selectedItemIndex = listBox.SelectedIndex;
                List<ListItem> selectedItems = new List<ListItem>();
                int repositionIndex = 0;

                foreach (ListItem item in listBox.Items)
                {
                    if (item.Selected)
                    {
                        selectedItems.Add(item);
                    }
                }

                repositionIndex = selectedItemIndex - 1;
                foreach (ListItem item in selectedItems)
                {
                    listBox.Items.Remove(item);
                    if (selectedItemIndex != 0)
                        listBox.Items.Insert(repositionIndex, item);
                    repositionIndex++;
                }

                if (selectedItemIndex == 0)
                {
                    repositionIndex = listBox.Items.Count;
                    foreach (ListItem item in selectedItems)
                    {
                        listBox.Items.Insert(repositionIndex, item);
                        repositionIndex++;
                    }
                }
            }
        }

        protected void btnExtDown_Click(object sender, EventArgs e)
        {
            try
            {
                ListBox listBox = new ListBox();
                if (pnlTripViews.Visible)
                {
                    listBox = lstDisplay;
                }
                else
                {
                    listBox = lstTripsDetailsViewInclude;
                }
                MoveDown(listBox);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void MoveDown(ListBox listBox)
        {
            if (listBox.Items.Count == 1)
            {
                return;
            }

            if (listBox.SelectedIndex != -1)
            {
                int selectedItemIndex = listBox.SelectedIndex;
                List<ListItem> selectedItems = new List<ListItem>();
                int repositionIndex = 0;
                bool isContainLastElement = false;
                foreach (ListItem item in listBox.Items)
                {
                    if (item.Selected)
                    {
                        if (listBox.Items.IndexOf(item) == listBox.Items.Count - 1)
                        {
                            isContainLastElement = true;
                        }

                        selectedItems.Add(item);
                    }
                }

                repositionIndex = selectedItemIndex + 1;
                foreach (ListItem item in selectedItems)
                {
                    listBox.Items.Remove(item);
                }

                repositionIndex = isContainLastElement ? 0 : repositionIndex;
                foreach (ListItem item in selectedItems)
                {
                    listBox.Items.Insert(repositionIndex, item);
                    repositionIndex++;
                }
            }
        }

        private void EnableTextBox(TextBox textBox, bool enable)
        {
            textBox.Visible = enable;
        }
        private void EnableDatePickers(HtmlGenericControl div1, HtmlGenericControl div2, bool enable)
        {
            div1.Visible = enable;
            div2.Visible = enable;
        }
        private void ControlsToEnableDisable(string control, bool isDatePicker = false, bool isReset = false)
        {
            switch (control)
            {
                case DDLPERIOD1:
                    if (isReset)
                    {
                        divPeriod1.Visible = false;
                        divPeriod11.Visible = false;
                        divPeriod12.Visible = false;
                    }
                    else
                    {
                        divPeriod1.Visible = !isDatePicker;
                        divPeriod11.Visible = isDatePicker;
                        divPeriod12.Visible = isDatePicker;
                    }

                    break;
                case DDLPERIOD2:
                    if (isReset)
                    {
                        divPeriod2.Visible = false;
                        divPeriod21.Visible = false;
                        divPeriod22.Visible = false;

                    }
                    else
                    {
                        divPeriod2.Visible = !isDatePicker;
                        divPeriod21.Visible = isDatePicker;
                        divPeriod22.Visible = isDatePicker;
                    }
                    break;
                case DDLPERIOD3:
                    if (isReset)
                    {
                        divPeriod3.Visible = false;
                        divPeriod31.Visible = false;
                        divPeriod32.Visible = false;

                    }
                    else
                    {
                        divPeriod3.Visible = !isDatePicker;
                        divPeriod31.Visible = isDatePicker;
                        divPeriod32.Visible = isDatePicker;
                    }
                    break;
                case DDLPERIOD4:
                    if (isReset)
                    {
                        divPeriod4.Visible = false;
                        divPeriod41.Visible = false;
                        divPeriod42.Visible = false;

                    }
                    else
                    {
                        divPeriod4.Visible = !isDatePicker;
                        divPeriod41.Visible = isDatePicker;
                        divPeriod42.Visible = isDatePicker;
                    }
                    break;
                case DDLPERIOD5:
                    if (isReset)
                    {
                        divPeriod5.Visible = false;
                        divPeriod51.Visible = false;
                        divPeriod52.Visible = false;

                    }
                    else
                    {
                        divPeriod5.Visible = !isDatePicker;
                        divPeriod51.Visible = isDatePicker;
                        divPeriod52.Visible = isDatePicker;
                    }
                    break;
                case DDLPERIOD6:
                    if (isReset)
                    {
                        divPeriod6.Visible = false;
                        divPeriod61.Visible = false;
                        divPeriod62.Visible = false;
                    }
                    else
                    {
                        divPeriod6.Visible = !isDatePicker;
                        divPeriod61.Visible = isDatePicker;
                        divPeriod62.Visible = isDatePicker;
                    }

                    break;
                default:

                    break;
            }
        }

        protected void ddlPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender != null)
            {
                DropDownList selectedControl = (sender as DropDownList);
                string control = selectedControl.ID;
                bool isReset = selectedControl.SelectedValue.Equals("-Select-", StringComparison.OrdinalIgnoreCase);
                bool isDatePicker = selectedControl.SelectedItem.Text.Equals("Custom Date", StringComparison.OrdinalIgnoreCase);
                ControlsToEnableDisable(control, isDatePicker, isReset);
            }
        }

            protected void txtTripTypeMain_TextChanged(object sender, EventArgs e)
            {
                txtTripTypeMain.ToolTip = txtTripTypeMain.Text;
            }

            protected void txtTripTypeDescriptionMain_TextChanged(object sender, EventArgs e)
            {
                txtTripTypeDescriptionMain.ToolTip = txtTripTypeDescriptionMain.Text;
            }            

        protected void btnDialogCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }

        protected void btnDialogOK_Click(object sender, EventArgs e)
        {
            LinkButton linkButton = new LinkButton();
            linkButton.ID = Trip_Action;
            btnTrip_Click(linkButton, null);
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }

    }
}
#endregion