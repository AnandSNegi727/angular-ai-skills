using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.Enums.GroupsAndRewards;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.DAL;
using BUSINESS.Manager;
using BUSINESS.Utility;
using Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageGroupOptions : BasePage
    {
        #region CommonConstants
        private const string CONFIGURE = "Configure";
        private const string FIELD_ID = "ID";
        private const string FIELD_NAME = "Name";
        private const string DISPLAY_NAME = "DisplayName";
        private const string MASTER_EVENT_NAME = "MasterEventName";
        private const string EVENT_MASTER_ID = "EventMasterID";
        private const string EVENT_NAME = "EventName";
        private const string EVENT_ID = "EventID";
        private const string EVENT_BLOCK_ID = "EventBlockID";
        private const string BLOCK_NAME = "BlockName";
        private const string BENEFITID = "BenefitID";
        private const string BENEFITNAME = "BenefitName";
        private const string STARTDATE = "EndDate";
        private const string ENDDATE = "EndDate";
        #endregion

        #region Variable Declaration
        //private GroupPermissionInfo _groupPermission;
        //private SessionInfo _sessionInfo;
        private string DATE_FORMAT;
        private string validFromDate;
        private string validToDate;
        private DateTime? validFrom, validTo;

        private readonly GroupManager _objManager = new GroupManager();
        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo _objGroupPermission;

        private readonly BucketPermissionDal _bucketPermissionDal = new BucketPermissionDal(LoggingManagerSerilog.Log, GlobalConstants.LOYALTYCONNSTRING);
        #endregion


        #region Properties

        /// <summary>
        /// Gets or sets the Benefit list.
        /// </summary>
        /// <value>
        /// The GroupMasterBenefits list.
        /// </value>
        private IEnumerable<GroupMasterBenefits> Benefits
        {
            get => (IEnumerable<GroupMasterBenefits>)ViewState["BenefitList"];
            set => ViewState["BenefitList"] = value;
        }

        /// <summary>
        /// Gets or sets the Benefit list.
        /// </summary>
        ///  /// <value>
        /// The string list.
        /// </value>
        private List<GroupMasterBenefits> SelectedBenefits
        {
            get => (List<GroupMasterBenefits>)ViewState["SelectedBenefits"];
            set => ViewState["SelectedBenefits"] = value;
        }

        private List<BucketInfo> BucketInfoCollection
        {
            get => (List<BucketInfo>)ViewState["BucketInfo"];
            set => ViewState["BucketInfo"] = value;
        }

        private List<BucketViewInfo> BucketViewCollection
        {
            get { return (List<BucketViewInfo>)ViewState["BucketViewMasterList"]; }
            set { ViewState["BucketViewMasterList"] = value; }
        }

        #endregion Properties

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session[GlobalConstants.GROUP_PERMISSION] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
                }
                if (!IsPostBack)
                {
                    DATE_FORMAT = Globalize("OFFER_DATE_FORMAT_CS");
                    validFromDate = Request.QueryString["startDate"];
                    validToDate = Request.QueryString["endDate"];
                    btnSave.Enabled = false;
                    BindBenefits();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }


        #region Private Methods

        /// <summary>
        /// Binds master benefits.
        /// </summary>
        private void BindBenefits()
        {
            try
            {
                IEnumerable<GroupMasterBenefits> benefits = ApiHelper.RestApiAccess.GetMasterBenefits()?.FindAll(x => x.Active);
                if (benefits != null && benefits.Count() > 0)
                {
                    UIUtility.BindListBox(lstBenefits, benefits.OrderByDescending(x => x.IsConfigurable).ThenBy(y => y.BenefitName), BENEFITNAME, BENEFITID);
                    Benefits = benefits;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Awards List
        /// </summary>
        private void BindBucketAwards()
        {
            try
            {
                DashBoardBucketAwardManager bucketAwardManager = new DashBoardBucketAwardManager();
                string validFromDate = Request.QueryString["startDate"];
                string validToDate = Request.QueryString["endDate"];
                var DATE_FORMAT = Globalize("OFFER_DATE_FORMAT_CS");
                DateTime? validFrom = null, validTo = null;
                if (!string.IsNullOrEmpty(validFromDate) && !string.IsNullOrEmpty(validToDate))
                {
                    DateTime.TryParseExact(validFromDate, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate);
                    DateTime.TryParseExact(validToDate, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDate);
                    validFrom = startDate;
                    validTo = endDate;
                }
                bool? isPrivate = null;
                if (!_objGroupPermission.VIEWASSIGNPRIVATEAWARD)
                {
                    isPrivate = false;
                }
                var bucketAwardsList = bucketAwardManager.GetNotAssignedBucketAward(PlayerID: 0, status: "A", recordSkip: 0, recordCount: int.MaxValue, isPrivate: isPrivate, startDate: validFrom, endDate: validTo);
                if (bucketAwardsList != null)
                {
                    UIUtility.BindListBox(lstAwards, bucketAwardsList.FindAll(x => x.IsKiosk != "Y")?.OrderBy(y => y.Name), FIELD_NAME, FIELD_ID);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Discounts List
        /// </summary>
        private void BindDiscounts()
        {
            try
            {
                var bucketAwardManager = new DashBoardBucketAwardManager();
                ValidateFromAndtoDate(out validFrom, out validTo);
                var lstActiveDiscounts = new List<LookupInfo>();
                lstActiveDiscounts = TerminalDiscountManager.GetAllActiveDiscounts(startDate: validFrom, endDate: validTo);
                if (lstActiveDiscounts != null)
                {
                    UIUtility.BindListBox(lstDiscounts, lstActiveDiscounts.OrderBy(x => x.Name), FIELD_NAME, FIELD_ID);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Events List
        /// </summary>
        private void BindEvents()
        {
            try
            {
                ddlEBSchedule.Items.Clear();
                ValidateFromAndtoDate(out validFrom, out validTo);
                DataTable dtEventDetails = new EventManagementDal().GetMasterEventDetails(value: "2"); // Active Events
                if (dtEventDetails != null)
                {
                    var lstMasterEvent = new List<NewMasterEvent>();
                    lstMasterEvent = ConversionHelper.ConvertDataTableToList<NewMasterEvent>(dtEventDetails);
                    if (lstMasterEvent != null && lstMasterEvent.Count > 0)
                    {
                        lstMasterEvent = lstMasterEvent.Where(x => x.StartDate != null && x.EndDate != null && (validFrom <= x.StartDate || (validFrom >= x.StartDate && validFrom <= x.EndDate)) &&
                                                                         (validTo >= x.EndDate || (validTo >= x.StartDate && validTo <= x.EndDate))).ToList();
                        if (lstMasterEvent != null)
                        {
                            UIUtility.BindDropDown(ddlEvent, lstMasterEvent.OrderBy(x => x.MasterEventName), MASTER_EVENT_NAME, EVENT_MASTER_ID);
                        }
                    }
                    else
                    {
                        ddlEvent.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                    }
                }
                else
                {
                    ddlEvent.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });

                }
                BindEventSchedules(Convert.ToInt64(GlobalConstants.NEGONE));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Event's Schedules
        /// </summary>
        private void BindEventSchedules(long masterEventId)
        {
            try
            {
                ddlEBSchedule.Items.Clear();
                if (masterEventId == Convert.ToInt64(GlobalConstants.NEGONE))
                {
                    ddlEBSchedule.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                }
                else
                {
                    var _objEventManagementDal = new EventManagementDal();
                    var dsMasterEventDetails = _objEventManagementDal.GetMasterEventDetailsByMasterEventId(masterEventId, 0);
                    if (dsMasterEventDetails != null && dsMasterEventDetails.Tables.Count > 1 && dsMasterEventDetails.Tables[1] != null && dsMasterEventDetails.Tables[1].Rows.Count > 0)
                    {
                        UIUtility.BindDropDown(ddlEBSchedule, dsMasterEventDetails.Tables[1].AsEnumerable().OrderBy(row => row.Field<String>(EVENT_NAME)).CopyToDataTable(), EVENT_NAME, EVENT_ID);
                    }
                    else
                    {
                        ddlEBSchedule.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                    }
                }
                BindEventBlocks(masterEventId, Convert.ToInt64(GlobalConstants.NEGONE));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Event's Schedules and Blocks
        /// </summary>
        private void BindEventBlocks(long masterEventId, long eventId)
        {
            try
            {
                ddlBlock.Items.Clear();
                if (masterEventId == Convert.ToInt64(GlobalConstants.NEGONE) || eventId == Convert.ToInt64(GlobalConstants.NEGONE))
                {
                    ddlBlock.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                }
                else
                {
                    var _objEventManagementDal = new EventManagementDal();
                    var dsMasterEventDetails = _objEventManagementDal.GetMasterEventDetailsByMasterEventId(masterEventId, 0);
                    if (dsMasterEventDetails != null && dsMasterEventDetails.Tables.Count > 2 && dsMasterEventDetails.Tables[2] != null
                         && dsMasterEventDetails.Tables[2].AsEnumerable().Where(row => row.Field<long>(EVENT_ID) == eventId).Count() > 0)
                    {
                        DataTable dtFiltered = dsMasterEventDetails.Tables[2].AsEnumerable().Where(row => row.Field<long>(EVENT_ID) == eventId).OrderBy(row => row.Field<String>(BLOCK_NAME))?.CopyToDataTable();
                        if (dtFiltered != null)
                        {
                            UIUtility.BindDropDown(ddlBlock, dtFiltered, BLOCK_NAME, EVENT_BLOCK_ID);
                            return;
                        }
                    }
                    ddlBlock.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Periodic Awards
        /// </summary>
        private void BindPeriodicAwards()
        {
            try
            {
                ddlPeriodicAward.Items.Clear();
                ValidateFromAndtoDate(out validFrom, out validTo);
                var _objPeriodicAwardsManager = new PeriodicAwardsManager();
                var lstPeriodicAwards = _objPeriodicAwardsManager.GetPeriodicGroups();
                if (lstPeriodicAwards != null && lstPeriodicAwards.Count > 0)
                {
                    lstPeriodicAwards = lstPeriodicAwards.Where(x => x.StartDate != null && x.EndDate != null && (validFrom <= x.StartDate || (validFrom >= x.StartDate && validFrom <= x.EndDate)) &&
                                                                     (validTo >= x.EndDate || (validTo >= x.StartDate && validTo <= x.EndDate))).ToList();
                    if (lstPeriodicAwards != null)
                    {
                        UIUtility.BindDropDown(ddlPeriodicAward, lstPeriodicAwards.OrderBy(x => x.Name), FIELD_NAME, FIELD_ID);
                    }
                }
                else
                {
                    ddlPeriodicAward.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void ValidateFromAndtoDate(out DateTime? validFrom, out DateTime? validTo)
        {
            validFrom = null;
            validTo = null;
            DATE_FORMAT = Globalize("OFFER_DATE_FORMAT_CS");
            validFromDate = Request.QueryString["startDate"];
            validToDate = Request.QueryString["endDate"];
            if (!string.IsNullOrEmpty(validFromDate) && !string.IsNullOrEmpty(validToDate))
            {
                DateTime.TryParseExact(validFromDate, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate);
                DateTime.TryParseExact(validToDate, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDate);
                validFrom = startDate;
                validTo = endDate;
            }
        }

        /// <summary>
        /// Bind Periodic Multiplier
        /// </summary>
        private void BindPeriodicMultiplier()
        {
            try
            {
                ddlPeriodicMultiplier.Items.Clear();
                var objBucketEarningMultiplierDAL = new BucketEarningMultiplierDAL();
                var lstPeriodicMultipliers = objBucketEarningMultiplierDAL.GetAllMultipliers()?.FindAll(x => x.StatusID == 1).ToList();
                if (lstPeriodicMultipliers != null)
                {
                    UIUtility.BindDropDown(ddlPeriodicMultiplier, lstPeriodicMultipliers.OrderBy(x => x.Name), FIELD_NAME, FIELD_ID);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Rewards
        /// </summary>
        private void BindRewards()
        {
            try
            {
                ddlRewards.Items.Clear();
                if (this.BucketInfoCollection.IsNullOrEmpty())
                {
                    this.BucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                }

                if (this.BucketViewCollection.IsNullOrEmpty())
                {
                    List<BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
                    if (extendedBucketViewList != null)
                    {
                        extendedBucketViewList = extendedBucketViewList.Where(x =>
                            x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
                        List<long> adGroupIds = this.GetAdGroupIds();
                        var bucketViewAdGroups = _bucketPermissionDal.GetAllBucketViewAdGroup(adGroupIds);
                        ValidateBucketViewRequest request = new ValidateBucketViewRequest()
                        {
                            BucketViewsToValidate = extendedBucketViewList,
                            Buckets = this.BucketInfoCollection,
                            BucketViewAdGroups = bucketViewAdGroups,
                            BucketStatuses = new[] { BucketStatus.Active },
                            CurrentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP])),
                            ExcludeDComp = true,
                            ExcludeFreePlayBuckets = true,
                            ExcludeTierPoint = true,
                            ExcludePromo = true
                        };

                        var response = BucketViewsHelper.Instance().ValidateBucketViews(request);
                        this.BucketViewCollection = response.ValidBucketViews;
                    }
                }
                if (this.BucketViewCollection != null)
                {
                    UIUtility.BindDropDown(ddlRewards, this.BucketViewCollection.OrderBy(x => x.DisplayName), DISPLAY_NAME, FIELD_ID);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<long> GetAdGroupIds()
        {
            List<long> adGroupIds = null;
            try
            {
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session[GlobalConstants.USER_SESSION_DATA];
                if (objSessionInfo != null)
                {
                    AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                    adGroupIds = objaccesscontrolmanager.GetAdGroupList(objSessionInfo.lstActiveDirGrpInfo, objSessionInfo.ADGroups.ToString().Split(',').ToList(), objSessionInfo.GlobalPrivilege);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return adGroupIds;
        }

        private bool ValidateControls()
        {
            if (SelectedBenefits.Count > 0)
            {
                foreach (GroupMasterBenefits item in SelectedBenefits)
                {
                    if (item.BenefitName.IsIn(FixedBenefits.Awards.GetDisplayName()) && lstAwards.SelectedItem == null)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_AWARD_SELECTION");
                        return false;
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.Discounts.GetDisplayName()) && lstDiscounts.SelectedItem == null)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_DISCOUNT_SELECTION");
                        return false;
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.EventBlock.GetDisplayName()))
                    {
                        if (ddlEvent.SelectedValue == GlobalConstants.NEGONE)
                        {
                            lblErrorMessage.Text = Localize("VALIDATION_EVENT_SELECTION");
                            return false;
                        }
                        else if (ddlEBSchedule.SelectedValue == GlobalConstants.NEGONE)
                        {
                            lblErrorMessage.Text = Localize("VALIDATION_EVENT_SCHEDULE_SELECTION");
                            return false;
                        }
                        else if (ddlBlock.SelectedValue == GlobalConstants.NEGONE)
                        {
                            lblErrorMessage.Text = Localize("VALIDATION_EVENT_BLOCK_SELECTION");
                            return false;
                        }
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.GroupMultiplier.GetDisplayName()) && string.IsNullOrWhiteSpace(txtGroupMultiplier.Text))
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_GROUP_MULTIPLIER");
                        return false;
                    }
                    //else if (BenefitName.Text.IsIn(FixedBenefits.Offers.GetDisplayName()) && lstOffers.SelectedItem == null)
                    //{
                    //    lblErrorMessage.Text = Localize("VALIDATION_OFFER_SELECTION");
                    //    return;
                    //}
                    else if (item.BenefitName.IsIn(FixedBenefits.PeriodicAward.GetDisplayName()) && ddlPeriodicAward.SelectedValue == GlobalConstants.NEGONE)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_PERIODIC_AWARD_SELECTION");
                        return false;
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.PeriodicMultiplier.GetDisplayName()) && ddlPeriodicMultiplier.SelectedValue == GlobalConstants.NEGONE)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_PERIODIC_MULTIPLIER_SELECTION");
                        return false;
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.Rewards.GetDisplayName()) && ddlRewards.SelectedValue == GlobalConstants.NEGONE)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_REWARDS_SELECTION");
                        return false;
                    }
                }
                lblErrorMessage.Text = string.Empty;
                return true;
            }
            return false;
        }
        #endregion

        #region Control Events

        protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindEventSchedules(Convert.ToInt64(ddlEvent.SelectedValue));
        }

        protected void ddlEBSchedule_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindEventBlocks(Convert.ToInt64(ddlEvent.SelectedValue),Convert.ToInt64(ddlEBSchedule.SelectedValue));
        }

        /// <summary>
        /// Handle rptConfigureBenefits_ItemCommand for configuring Benefits
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        protected void rptConfigureBenefits_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandArgument.ToString() != string.Empty && e.CommandName == CONFIGURE)
            {
                string DiscountCiteriaID = e.CommandArgument.ToString();

            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var dtConfigureBenefits = new DataTable();
                dtConfigureBenefits.Columns.Add(BENEFITID);
                dtConfigureBenefits.Columns.Add(BENEFITNAME);
                int selectedCount = 0;
                SelectedBenefits = new List<GroupMasterBenefits>();
                foreach (ListItem item in lstBenefits.Items)
                {
                    if (item.Selected)
                    {
                        selectedCount++;
                        SelectedBenefits.Add(new GroupMasterBenefits() {BenefitID = Convert.ToByte(item.Value), BenefitName = item.Text});
                        if (Benefits != null && Benefits.Any(x => x.BenefitID == Convert.ToInt32(item.Value) && x.IsConfigurable))
                        {
                            dtConfigureBenefits.Rows.Add(item.Value, item.Text);
                        }
                        else if (item.Text.IsIn(FixedBenefits.Awards.GetDisplayName()))
                        {
                            divAwards.Visible = true;
                            BindBucketAwards();
                        }
                        else if (item.Text.IsIn(FixedBenefits.Discounts.GetDisplayName()))
                        {
                            divDiscounts.Visible = true;
                            BindDiscounts();
                        }
                        else if (item.Text.IsIn(FixedBenefits.EventBlock.GetDisplayName()))
                        {
                            divEventBlocks.Visible = true;
                            BindEvents();
                        }
                        else if (item.Text.IsIn(FixedBenefits.GroupMultiplier.GetDisplayName()))
                        {
                            divGroupMultiplier.Visible = true;
                            txtGroupMultiplier.Text = "1.0";
                        }
                        //else if (item.Text.IsIn(FixedBenefits.Offers.GetDisplayName()))
                        //{
                        //    divOffers.Visible = true;
                        //}
                        else if (item.Text.IsIn(FixedBenefits.PeriodicAward.GetDisplayName()))
                        {
                            divPeriodicAward.Visible = true;
                            BindPeriodicAwards();
                        }
                        else if (item.Text.IsIn(FixedBenefits.PeriodicMultiplier.GetDisplayName()))
                        {
                            divPeriodicMultiplier.Visible = true;
                            BindPeriodicMultiplier();
                        }
                        else if (item.Text.IsIn(FixedBenefits.Rewards.GetDisplayName()))
                        {
                            divRewards.Visible = true;
                            BindRewards();
                        }
                    }
                    else
                    {
                        if (item.Text.IsIn(FixedBenefits.Awards.GetDisplayName()))
                        {
                            divAwards.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.Discounts.GetDisplayName()))
                        {
                            divDiscounts.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.EventBlock.GetDisplayName()))
                        {
                            divEventBlocks.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.GroupMultiplier.GetDisplayName()))
                        {
                            divGroupMultiplier.Visible = false;
                        }
                        //else if (item.Text.IsIn(FixedBenefits.Offers.GetDisplayName()))
                        //{
                        //    divOffers.Visible = false;
                        //}
                        else if (item.Text.IsIn(FixedBenefits.PeriodicAward.GetDisplayName()))
                        {
                            divPeriodicAward.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.PeriodicMultiplier.GetDisplayName()))
                        {
                            divPeriodicMultiplier.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.Rewards.GetDisplayName()))
                        {
                            divRewards.Visible = false;
                        }
                    }
                    if (selectedCount == 0)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_BENEFIT_SELECTION");
                        btnSave.Enabled = false;
                    }
                    else
                    {
                        lblErrorMessage.Text = string.Empty;
                        btnSave.Enabled = true;
                    }
                }
                rptConfigureBenefits.DataSource = dtConfigureBenefits;
                rptConfigureBenefits.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            ValidateControls();
        }

        protected void CateringTypes_RowDataBound()
        {

        }

        protected void CateringTypes_SelectedIndexChanged()
        {

        }

        protected void CateringTypes_Deleting()
        {

        }

        protected void btnConfigureBenefits_Click(object sender, EventArgs e)
        {
            string header = "Configure Catering Type";
            try
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ConfigureCateringType", "ShowModal('" + header + "');", true);
                BindDropDowns();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindDropDowns()
        {

        }


        /// <summary>
        /// Handles the Cancel event of the ucMessage control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ucMessage_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
        }

        #endregion
    }
}