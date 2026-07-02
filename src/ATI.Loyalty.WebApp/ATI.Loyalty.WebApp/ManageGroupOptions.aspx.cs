using Api.ResponseModel;
using Ati.Buckets.Gateway.Client;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.Messages;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Helpers;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.Models.Constants;
using ATI.Loyalty.Models.Enums.GroupsAndRewards;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.DAL;
using BUSINESS.Manager;
using Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonSharedRef = ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageGroupOptions : BasePage
    {
        #region CommonConstants
        private const string GroupBenefits = "tx.groupbenefits";
        private const string CONFIGURE = "Configure";
        private const string FIELD_ID = "ID";
        private const string FIELD_NAME = "Name";
        private const string DISPLAY_NAME = "DisplayName";
        private const string MASTER_EVENT_NAME = "MasterEventName";
        private const string EVENT_MASTER_ID = "EventMasterID";
        private const string EVENT_NAME = "EventName";
        private const string EVENT_SCHEDULE_ID = "EventScheduleID";
        private const string EVENT_SCHEDULE_BLOCK_ID = "EventScheduleBlockID";
        private const string BLOCK_NAME = "BlockName";
        private const string BENEFITID = "BenefitID";
        private const string BENEFITNAME = "BenefitName";
        private const string IsConfigured = "IsConfigured";
        private const string FILE_ATTACHMENTS = "FileAttachments";
        private const string ADD_ATTACHMENT = "AddAttachment";
        private const string CATERING_BENEFIT_ID = "1";
        private const string TRANSPORTATION_BENEFIT_ID = "2";
        private const string GRID_SELECTED_ROW_INDEX = "GridSelectedRowIndex";
        private const string WHITESPACE = " ";
        private const string REWARD_RULE_LIST_URL_PATH = "/rewardrulelist?GroupAndReward=MultiplierRules";
        #endregion

        #region Variable Declaration
        private string DATE_FORMAT;
        private string validFromDate;
        private string validToDate;
        private DateTime? validFrom, validTo;
        private decimal TotalCost = (decimal)0.0;
        private decimal CompCost = (decimal)0.0;
        private Group group;
        private int masterGroupId;
        private const int GroupAttachmentFileCountConst = 10;

        private readonly GroupManager _objManager = new GroupManager();
        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo _objGroupPermission;

        private readonly BucketPermissionDal _bucketPermissionDal = new BucketPermissionDal(LoggingManagerSerilog.Log, GlobalConstants.LOYALTYCONNSTRING);
        private EventBlockManager _eventBlockManager = new EventBlockManager();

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

        private IEnumerable<GroupRewardEarningSource> RewardMatrixConfiguration
        {
            get => (IEnumerable<GroupRewardEarningSource>)ViewState["RewardMatrixConfigurationList"];
            set => ViewState["RewardMatrixConfigurationList"] = value;
        }
        private IEnumerable<GroupRewardMatrix> GroupRewardMatrix
        {
            get => (IEnumerable<GroupRewardMatrix>)ViewState["GroupRewardMatrixList"];
            set => ViewState["GroupRewardMatrixList"] = value;
        }
        private List<int> GroupSelectedBenefit
        {
            get => (List<int>)ViewState["groupSelectedBenefit"];
            set => ViewState["groupSelectedBenefit"] = value;
        }

        private string CommandArgumentsId
        {
            get => (string)ViewState["CommandArgumentsId"];
            set => ViewState["CommandArgumentsId"] = value;
        }

        private bool isDeleteCommand
        {
            get => ViewState["IsDeleteCommand"] != null && (bool)ViewState["IsDeleteCommand"];
            set => ViewState["IsDeleteCommand"] = value;
        }

        private long DeletedRewardRuleId
        {
            get => ViewState["DeletedRewardRuleId"] != null ? (long)ViewState["DeletedRewardRuleId"] : 0;
            set => ViewState["DeletedRewardRuleId"] = value;
        }

        private string DeletedRewardRuleStatus
        {
            get => Convert.ToString(ViewState["DeletedRewardRuleStatus"]);
            set => ViewState["DeletedRewardRuleStatus"] = value;
        }

        private bool HasActivePeriodicMultiplier
        {
            get => ViewState["HasActivePeriodicMultiplier"] != null && (bool)ViewState["HasActivePeriodicMultiplier"];
            set => ViewState["HasActivePeriodicMultiplier"] = value;
        }

        private int GridRowIndex
        {
            get => (ViewState[GRID_SELECTED_ROW_INDEX] != null) ? (int)ViewState[GRID_SELECTED_ROW_INDEX] : -1;
            set => ViewState[GRID_SELECTED_ROW_INDEX] = value;
        }

        public List<long> TourIdsToAdd
        {
            get
            {
                return (ViewState["TourIdsToAdd"] != null) ? (List<long>)ViewState["TourIdsToAdd"] : null;
            }
            set
            {
                ViewState["TourIdsToAdd"] = value;
            }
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

        private List<GroupCateringBenefits> GroupCateringBenefits
        {
            get => (List<GroupCateringBenefits>)ViewState["GroupCateringBenefits"];
            set => ViewState["GroupCateringBenefits"] = value;
        }

        private List<GroupOtherBenefits> GroupOtherBenefits
        {
            get => (List<GroupOtherBenefits>)ViewState["GroupOtherBenefits"];
            set => ViewState["GroupOtherBenefits"] = value;
        }

        private List<GroupTransportationBenefits> GroupTransportationBenefits
        {
            get => (List<GroupTransportationBenefits>)ViewState["GroupTransportationBenefits"];
            set => ViewState["GroupTransportationBenefits"] = value;
        }

        private List<EventBlockDetailsEntity> EventBlockDetails
        {
            get => (List<EventBlockDetailsEntity>)ViewState["EventBlockDetails"];
            set => ViewState["EventBlockDetails"] = value;
        }

        private List<TourDetailsEntity> TourDetails
        {
            get => (List<TourDetailsEntity>)ViewState["ScheduledTours"];
            set => ViewState["ScheduledTours"] = value;
        }
        private int GroupCateringIdToUpdate
        {
            get => ViewState["GroupCateringIdToUpdate"] != null ? (int)ViewState["GroupCateringIdToUpdate"] : (int)0;
            set => ViewState["GroupCateringIdToUpdate"] = value;

        }

        private int GroupOtherBenefitIdToUpdate
        {
            get => ViewState["GroupOtherBenefitIdToUpdate"] != null ? (int)ViewState["GroupOtherBenefitIdToUpdate"] : (int)0;
            set => ViewState["GroupOtherBenefitIdToUpdate"] = value;

        }

        private List<GroupMasterConfiguration> GroupMasterConfigurationCollection
        {
            get => (List<GroupMasterConfiguration>)ViewState["GroupMasterConfigurationCollection"];
            set => ViewState["GroupMasterConfigurationCollection"] = value;
        }

        private int GroupTransportationIdToUpdate
        {
            get => ViewState["GroupTransportationIdToUpdate"] != null ? (int)ViewState["GroupTransportationIdToUpdate"] : (int)0;
            set => ViewState["GroupTransportationIdToUpdate"] = value;

        }

        private int GroupBenefitID
        {
            get => ViewState["GroupBenefitID"] != null ? (int)ViewState["GroupBenefitID"] : (int)0;
            set => ViewState["GroupBenefitID"] = value;
        }

        private int RewardMatrixGroupBenefitID
        {
            get => ViewState["RewardMatrixGroupBenefitID"] != null ? (int)ViewState["RewardMatrixGroupBenefitID"] : (int)0;
            set => ViewState["RewardMatrixGroupBenefitID"] = value;
        }

        private DateTime? GroupStartDate
        {
            get => (DateTime?)ViewState["GroupStartDate"];
            set => ViewState["GroupStartDate"] = value;
        }

        private DateTime? GroupEndDate
        {
            get => (DateTime?)ViewState["GroupEndDate"];
            set => ViewState["GroupEndDate"] = value;
        }

        private int SelectedBenefitId
        {
            get => ViewState["SelectedBenefitId"] != null ? (int)ViewState["SelectedBenefitId"] : (int)0;
            set => ViewState["SelectedBenefitId"] = value;
        }
        private List<SearchOffer> SelectedBenefitOffers
        {
            get => (ViewState["SelectedBenefitOffers"] != null) ? (List<SearchOffer>)ViewState["SelectedBenefitOffers"] : new List<SearchOffer>();
            set => ViewState["SelectedBenefitOffers"] = value;
        }
        private List<SearchAward> SelectedBenefitAwards
        {
            get => (ViewState["SelectedBenefitAwards"] != null) ? (List<SearchAward>)ViewState["SelectedBenefitAwards"] : new List<SearchAward>();
            set => ViewState["SelectedBenefitAwards"] = value;
        }

        private List<long> SelectedPrizesInDB
        {
            get => (ViewState["SelectedPrizesInDB"] != null) ? (List<long>)ViewState["SelectedPrizesInDB"] : new List<long>();
            set => ViewState["SelectedPrizesInDB"] = value;
        }
        private List<SearchOffer> SelectedOffersInDB
        {
            get => (ViewState["SelectedOffersInDB"] != null) ? (List<SearchOffer>)ViewState["SelectedOffersInDB"] : new List<SearchOffer>();
            set => ViewState["SelectedOffersInDB"] = value;
        }
        private List<SearchAward> SelectedAwardsInDB
        {
            get => (ViewState["SelectedAwardsInDB"] != null) ? (List<SearchAward>)ViewState["SelectedAwardsInDB"] : new List<SearchAward>();
            set => ViewState["SelectedAwardsInDB"] = value;
        }

        public int GroupAttachmentFileSize
        {
            get
            {
                int groupAttachmentFileSize = 5; //File Size in MB.
                var configDetail = ApiHelper.RestApiAccess.GetConfigDataFromConfigCode("GroupAttachmentSize", null);
                if (configDetail != null && configDetail.Config != null && !String.IsNullOrEmpty(configDetail.Config.ConfigValue1))
                {
                    groupAttachmentFileSize = Convert.ToInt32(configDetail.Config.ConfigValue1);
                }
                return groupAttachmentFileSize;
            }
        }

        private int GroupAttachmentFileCount
        {
            get
            {
                int groupAttachmentFileCount = GroupAttachmentFileCountConst;
                var configDetail = ApiHelper.RestApiAccess.GetConfigDataFromConfigCode("GroupAttachmentCount", null);
                if (configDetail != null && configDetail.Config != null && !String.IsNullOrEmpty(configDetail.Config.ConfigValue1))
                {
                    groupAttachmentFileCount = Convert.ToInt32(configDetail.Config.ConfigValue1);
                }
                return groupAttachmentFileCount;
            }
        }

        enum RowIndex
        {
            No = 0,
            GroupCateringBenefitID = 1,
            GroupBenefitID = 2,
            GroupMasterID = 3,
            CateringTypeID = 4,
            CateringTypeName = 5,
            LocationID = 6,
            LocationName = 7,
            VenueID = 8,
            VenueName = 9,
            CateringDateTime = 10,
            NoOfGuests = 11,
            CompAmount = 12,
            TotalCost = 13,
            IsActive = 14,
            Notes = 15,
            Action = 16
        }
        enum EventBlockRowIndex
        {
            No = 0,
            EventName = 1,
            ScheduleName = 2,
            BlockName = 3,
            BlockID = 4,
            Action = 5
        }
        enum TransportationManagementRowIndex
        {
            No = 0,
            ID = 1,
            StartDate = 2,
            EndDate = 3,
            Confirm = 4,
            Agreement = 5,
            Schedule = 6,
            Manifest = 7,
            Status = 8,
            Active = 9
        }

        enum TransportationRowIndex
        {
            No = 0,
            GroupTransportationBenefitID = 1,
            GroupBenefitID = 2,
            GroupMasterID = 3,
            TransportationTypeID = 4,
            TransportationTypeName = 5,
            VendorID = 6,
            VendorName = 7,
            TransportationDateTime = 8,
            NoOfUnits = 9,
            TotalCost = 10,
            Notes = 11,
            IsActive = 12,
            Action = 13
        }

        enum OtherBenefitsRowIndex
        {
            No = 0,
            GroupOtherConfigurableBenefitID = 1,
            GroupBenefitID = 2,
            GroupMasterID = 3,
            BenefitID = 4,
            EventActivityName = 5,
            LocationID = 6,
            LocationName = 7,
            VenueID = 8,
            VenueName = 9,
            Active = 10,
            BenefitDateTime = 11,
            NumberOfUnits = 12,
            BenefitAmount = 13,
            TotalCost = 14,
            Notes = 15,
            Action = 16
        }

        public bool AddBenefitPermission = true;
        public bool BuildRulesPermission = false;
        public bool IsGroupExpired = false;
        #endregion Properties

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session[GlobalConstants.GROUP_PERMISSION] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
                }
                if (_objGroupPermission != null && (_objGroupPermission.GROUPMANAGEMENT || _objGroupPermission.VIEWGROUPMANAGEMENT))
                {
                    if (Session["GroupInfo"] != null)
                    {
                        group = (Group)Session["GroupInfo"];
                        DATE_FORMAT = DateTimeFormats.MM_dd_yyyy;
                        uc_AdvanceOfferSearch.DisableStartDate = uc_AdvanceOfferSearch.DisableEndDate = uc_AdvanceAwardSearch.DisableStartDate = uc_AdvanceAwardSearch.DisableEndDate = true;
                        uc_AdvanceOfferSearch.StartDate = uc_AdvanceAwardSearch.StartDate = group.StartDate.Value.ToString(DATE_FORMAT);
                        uc_AdvanceOfferSearch.EndDate = uc_AdvanceAwardSearch.EndDate = group.EndDate.Value.ToString(DATE_FORMAT);
                        uc_AdvanceOfferSearch.FilteredProperties = uc_AdvanceAwardSearch.FilteredProperties = group.GroupProperties;
                    }

                    if (!_objGroupPermission.GROUPMANAGEMENT && _objGroupPermission.VIEWGROUPMANAGEMENT)
                    {

                        btnAdd.Enabled = false;
                        btnSave.Enabled = false;
                        btnCancel.Enabled = false;
                        AddBenefitPermission = false;
                    }
                    if (_objGroupPermission.BUILDRULES && _objGroupPermission.VIEWREWARDSRULES)
                    {
                        BuildRulesPermission = true;
                    }

                    DisableNonConfigurableControls();
                    if (!IsPostBack)
                    {
                        masterGroupId = group.GroupMasterID;
                        validFromDate = group.StartDate.Value.ToString(DATE_FORMAT);
                        validToDate = group.EndDate.Value.ToString(DATE_FORMAT);
                        btnSave.Enabled = false;
                        BindBenefits();
                        GroupStartDate = group.StartDate;
                        GroupEndDate = group.EndDate;

                        IEnumerable<GroupBenefit> selectedBenfits = GetGroupOptionBenefits(group.GroupMasterID);
                        populateBenefits(selectedBenfits);
                        if (selectedBenfits.Any(x => x.BenefitID == Benefits?.FirstOrDefault(y => y.BenefitName.Equals(FixedBenefits.Rewards.GetDisplayName(), StringComparison.OrdinalIgnoreCase)).BenefitID))
                            rewardMatrixStatus(selectedBenfits);
                        DisableNonConfigurableControls();
                    }

                }
                else
                {
                    Response.Redirect("Login.aspx");

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }
        public bool IsGroupSaved()
        {
            return (Session["GroupMasterId"] != null && Convert.ToInt32(Session["GroupMasterId"]) > 0);
        }

        private IEnumerable<GroupBenefit> GetGroupOptionBenefits(int groupMasterId)
        {
            IEnumerable<GroupBenefit> groupOptionBenefits = ApiHelper.RestApiAccess.GetGroupOptionBenefits(groupMasterId);

            return groupOptionBenefits == null
                ? Enumerable.Empty<GroupBenefit>()
                : groupOptionBenefits;
        }

        public bool IsGroupOptionsChanged()
        {
            bool isChanged = false;
            try
            {
                var group = (Group)Session["GroupInfo"];
                masterGroupId = group.GroupMasterID;

                IEnumerable<GroupBenefit> selectedBenefits = GetGroupOptionBenefits(masterGroupId);
                IEnumerable<GroupMasterBenefits> benefits = ApiHelper.RestApiAccess.GetMasterBenefits();

                int? doormanBenefitID = benefits?.FirstOrDefault(x => x.BenefitName.Equals("Doorman", StringComparison.InvariantCultureIgnoreCase))?.BenefitID;
                if (doormanBenefitID.HasValue && doormanBenefitID.Value > 0)
                {
                    selectedBenefits = selectedBenefits.Where(x => x.BenefitID != doormanBenefitID).ToList();
                }
                benefits = benefits?.ToList().FindAll(x => x.Active);

                foreach (var selectedBenefit in selectedBenefits)
                {
                    var benefit = benefits.FirstOrDefault(B => B.BenefitID == selectedBenefit.BenefitID);

                    if (benefit != null)
                    {

                        if (benefit.BenefitName.IsIn(FixedBenefits.Rewards.GetDisplayName()))
                        {
                            if (!(selectedBenefit.OtherBenefitTypeID == Convert.ToInt64(ddlRewards.SelectedItem.Value)))
                            {
                                isChanged = true;
                            }
                        }
                    }
                }

                var benefitTypeIds = selectedBenefits.Where(y => y.OtherBenefitTypeID != null).ToList();

                List<long?> selectedDiscounts = (from benefit in benefits
                                                 join benefitTypeId in benefitTypeIds on benefit.BenefitID equals benefitTypeId.BenefitID
                                                 where benefit.BenefitName.IsIn(FixedBenefits.Discounts.GetDisplayName())
                                                 select new { benefitTypeId.OtherBenefitTypeID }).Select(x => x.OtherBenefitTypeID).ToList();

                List<long?> selectedPrizeEvents = (from benefit in benefits
                                                   join benefitTypeId in benefitTypeIds on benefit.BenefitID equals benefitTypeId.BenefitID
                                                   where benefit.BenefitName.IsIn(FixedBenefits.PrizeEvent.GetDisplayName())
                                                   select new { benefitTypeId.OtherBenefitTypeID }).Select(x => x.OtherBenefitTypeID).ToList();

                List<long?> selectedPeriodicMultipliers = (from benefit in benefits
                                                           join benefitTypeId in benefitTypeIds on benefit.BenefitID equals benefitTypeId.BenefitID
                                                           where benefit.BenefitName.IsIn(FixedBenefits.Multiplier.GetDisplayName())
                                                           select new { benefitTypeId.OtherBenefitTypeID }).Select(x => x.OtherBenefitTypeID).ToList();

                List<long?> selectedOffers = (from benefit in benefits
                                              join benefitTypeId in benefitTypeIds on benefit.BenefitID equals benefitTypeId.BenefitID
                                              where benefit.BenefitName.IsIn(FixedBenefits.Offers.GetDisplayName())
                                              select new { benefitTypeId.OtherBenefitTypeID }).Select(x => x.OtherBenefitTypeID).ToList();

                List<long?> selectedAwards = (from benefit in benefits
                                              join benefitTypeId in benefitTypeIds on benefit.BenefitID equals benefitTypeId.BenefitID
                                              where benefit.BenefitName.IsIn(FixedBenefits.Awards.GetDisplayName())
                                              select new { benefitTypeId.OtherBenefitTypeID }).Select(x => x.OtherBenefitTypeID).ToList();

                if (selectedBenefits != null && selectedBenefits.GroupBy(x => x.BenefitID).Select(g => g.FirstOrDefault()).Count() != GetSelectedOptions().Count()
                        || (selectedBenefits != null && !selectedBenefits.Select(x => x.BenefitID).All(GetSelectedOptions().Select(x => x).Contains)
                        || selectedBenefits != null && !GetSelectedOptions().Select(x => x).All(selectedBenefits.Select(y => y.BenefitID).Contains))
                        || IsDiscountsChanged(selectedDiscounts)
                        || IsPrizeEventsChanged(selectedPrizeEvents)
                        || IsPeriodicMultiplierChanged(selectedPeriodicMultipliers)
                        || IsAwardsChanged(selectedAwards)
                        || IsOffersChanged(selectedOffers)
                        )
                {
                    isChanged = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckFormChanges", "ManageGroupOptions", ex.ToString());
            }
            return isChanged;
        }

        private List<int> GetSelectedOptions()
        {
            List<int> benefits = new List<int>();
            foreach (ListItem item in lstBenefits.Items)
            {
                if (item.Selected)
                {
                    benefits.Add(Convert.ToInt32(item.Value));
                }
            }
            return benefits;
        }

        private bool IsAwardsChanged(List<long?> awards)
        {
            List<long> newAwards = uc_AdvanceAwardSearch.SelectedAwards.Select(x => x.AwardId).ToList();
            var isAwardChanged = false;
            if (newAwards.Count != awards.Distinct().ToList().Count) { isAwardChanged = true; return isAwardChanged; }

            var awardIds = awards.Select(p => p);
            if (awardIds != null)
            {
                foreach (var id in newAwards)
                {
                    if (!awardIds.Contains(id))
                    {
                        isAwardChanged = true;
                        break;
                    }
                }
            }
            return isAwardChanged;
        }

        private bool IsOffersChanged(List<long?> offers)
        {
            List<long> newOffers = uc_AdvanceOfferSearch.SelectedOffers.Select(x => x.OfferMasterId).ToList();
            var isOfferChanged = false;
            if (newOffers.Count != offers.Distinct().ToList().Count) { isOfferChanged = true; return isOfferChanged; }

            var offerIds = offers.Select(p => p);
            if (offerIds != null)
            {
                foreach (var id in newOffers)
                {
                    if (!offerIds.Contains(id))
                    {
                        isOfferChanged = true;
                        break;
                    }
                }
            }
            return isOfferChanged;
        }

        private bool IsDiscountsChanged(List<long?> discounts)
        {
            List<int> newDiscounts = GetSelectedDiscounts();
            var isDiscountChanged = false;
            if (newDiscounts.Count != discounts.Distinct().ToList().Count) { isDiscountChanged = true; return isDiscountChanged; }

            var discountIds = discounts.Select(p => p);
            if (discountIds != null)
            {
                foreach (var id in newDiscounts)
                {
                    if (!discountIds.Contains(id))
                    {
                        isDiscountChanged = true;
                        break;
                    }
                }
            }
            return isDiscountChanged;
        }

        private List<int> GetSelectedDiscounts()
        {
            List<int> lstDiscs = new List<int>();

            lstDiscounts.Items.Cast<ListItem>().ToList().ForEach((x) => { if (x.Selected) { lstDiscs.Add(Convert.ToInt32(x.Value)); } });
            return lstDiscs;
        }

        private bool IsPeriodicMultiplierChanged(List<long?> periodicMultipliers)
        {
            List<int> newPeriodicMultipliers = GetPeriodicMultipliers();
            var isPeriodicMultiplierChanged = false;
            if (newPeriodicMultipliers.Count != periodicMultipliers.Distinct().ToList().Count) { isPeriodicMultiplierChanged = true; return isPeriodicMultiplierChanged; }

            var periodicMultiplierIds = periodicMultipliers.Select(p => p);
            if (periodicMultiplierIds != null)
            {
                foreach (var id in newPeriodicMultipliers)
                {
                    if (!periodicMultiplierIds.Contains(id))
                    {
                        isPeriodicMultiplierChanged = true;
                        break;
                    }
                }
            }
            return isPeriodicMultiplierChanged;
        }

        private List<int> GetPeriodicMultipliers()
        {
            List<int> lstPeriodicMultipliers = new List<int>();

            ddlPeriodicMultiplier.Items.Cast<ListItem>().ToList().ForEach((x) => { if (x.Selected) { lstPeriodicMultipliers.Add(Convert.ToInt32(x.Value)); } });
            return lstPeriodicMultipliers;
        }

        private bool IsPrizeEventsChanged(List<long?> prizeEvents)
        {
            List<int> newPrizeEvents = GetSelectedPrizeEvents();
            var isPrizeEventChanged = false;
            if (newPrizeEvents.Count != prizeEvents.Distinct().ToList().Count) { isPrizeEventChanged = true; return isPrizeEventChanged; }

            var prizeEventIds = prizeEvents.Select(p => p);
            if (prizeEventIds != null)
            {
                foreach (var id in newPrizeEvents)
                {
                    if (!prizeEventIds.Contains(id))
                    {
                        isPrizeEventChanged = true;
                        break;
                    }
                }
            }
            return isPrizeEventChanged;
        }

        private List<int> GetSelectedPrizeEvents()
        {
            List<int> lstPrizeEvents = new List<int>();

            lbPrizeEvent.Items.Cast<ListItem>().ToList().ForEach((x) => { if (x.Selected) { lstPrizeEvents.Add(Convert.ToInt32(x.Value)); } });
            return lstPrizeEvents;
        }

        private void populateBenefits(IEnumerable<GroupBenefit> selectedBenfits)
        {
            try
            {
                if (selectedBenfits != null && selectedBenfits.Any())
                {
                    var dtConfigureBenefits = new DataTable();
                    dtConfigureBenefits.Columns.Add(BENEFITID);
                    dtConfigureBenefits.Columns.Add(BENEFITNAME);
                    dtConfigureBenefits.Columns.Add(IsConfigured, typeof(bool));
                    dtConfigureBenefits.DefaultView.Sort = "BenefitName asc";
                    List<int> previousSelectedBenefit = new List<int>();

                    for (int i = 0; i < lstBenefits.Items.Count; i++)
                    {
                        if (selectedBenfits.Any(x => x.BenefitID == Convert.ToInt32(lstBenefits.Items[i].Value)))
                        {
                            lstBenefits.Items[i].Selected = true;
                            var data = Convert.ToInt32(lstBenefits.Items[i].Value);
                            if (data > 0)
                            {
                                previousSelectedBenefit.Add(data);
                            }
                        }
                    }
                    GroupSelectedBenefit = previousSelectedBenefit;
                    btnAdd_Click(null, null);

                    var benefitOffers = new List<SearchOffer>();
                    var benefitAwards = new List<SearchAward>();
                    SelectedPrizesInDB = new List<long>();
                    List<long> pointmultiplierIds = new List<long>();
                    foreach (var selectedBenefit in selectedBenfits)
                    {
                        var benefit = Benefits.FirstOrDefault(B => B.BenefitID == selectedBenefit.BenefitID);
                        if (benefit != null)
                        {
                            if (benefit.BenefitName.IsIn(FixedBenefits.Discounts.GetDisplayName()))
                            {

                                for (int i = 0; i < lstDiscounts.Items.Count; i++)
                                {
                                    if (Convert.ToInt64(lstDiscounts.Items[i].Value) == selectedBenefit.OtherBenefitTypeID)
                                        lstDiscounts.Items[i].Selected = true;
                                }

                            }
                            if (benefit.BenefitName.IsIn(FixedBenefits.Offers.GetDisplayName()))
                            {
                                benefitOffers.Add(new SearchOffer() { OfferMasterId = Convert.ToInt64(selectedBenefit.OtherBenefitTypeID), OfferName = selectedBenefit.OtherBenefitTypeName });
                            }
                            else if (benefit.BenefitName.IsIn(FixedBenefits.Awards.GetDisplayName()))
                            {
                                benefitAwards.Add(new SearchAward() { AwardId = Convert.ToInt64(selectedBenefit.OtherBenefitTypeID), AwardName = selectedBenefit.OtherBenefitTypeName });
                            }
                            else if (benefit.BenefitName.IsIn(FixedBenefits.Multiplier.GetDisplayName()) && selectedBenefit.OtherBenefitTypeID != null)
                            {
                                for (int i = 0; i < ddlPeriodicMultiplier.Items.Count; i++)
                                {
                                    if (Convert.ToInt64(ddlPeriodicMultiplier.Items[i].Value) == selectedBenefit.OtherBenefitTypeID)
                                        ddlPeriodicMultiplier.Items[i].Selected = true;
                                }

                                pointmultiplierIds.Add(selectedBenefit.OtherBenefitTypeID.Value);
                            }
                            else if (benefit.BenefitName.IsIn(FixedBenefits.PrizeEvent.GetDisplayName()))
                            {
                                for (int i = 0; i < lbPrizeEvent.Items.Count; i++)
                                {
                                    if (Convert.ToInt64(lbPrizeEvent.Items[i].Value) == selectedBenefit.OtherBenefitTypeID)
                                    {
                                        lbPrizeEvent.Items[i].Selected = true;
                                        SelectedPrizesInDB.Add(Convert.ToInt64(lbPrizeEvent.Items[i].Value));
                                    }

                                }
                            }
                            else if (benefit.BenefitName.IsIn(FixedBenefits.Rewards.GetDisplayName()))
                            {
                                ddlRewards.SelectedIndex = ddlRewards.Items.IndexOf(ddlRewards.Items.FindByValue(selectedBenefit.OtherBenefitTypeID.Value.ToString()));
                                IEnumerable<GroupBalance> groupBalances = BucketApiHandler.ApiAccess.GetGroupBalance(new Models.BO.Group.GroupBalanceRequest()
                                {
                                    TransactionTypeName = String.Empty,
                                    GroupMasterID = group.GroupMasterID,
                                    UniversalPlayerID = String.Empty
                                });
                                if (groupBalances?.Any() == true)
                                {
                                    ddlRewards.Enabled = false;
                                }
                            }
                            else if (benefit.IsConfigurable)
                            {
                                dtConfigureBenefits.Rows.Add(benefit.BenefitID, benefit.BenefitName, selectedBenefit.IsConfigured);
                            }

                        }
                    }
                    if (benefitOffers != null && benefitOffers.Count > 0)
                    {
                        uc_AdvanceOfferSearch.SelectedOffers = SelectedOffersInDB = SelectedBenefitOffers = benefitOffers.OrderBy(x => x.OfferName).ToList();
                        BindSelectedOffers(ToDataTable(uc_AdvanceOfferSearch.SelectedOffers));
                    }
                    if (benefitAwards != null && benefitAwards.Count > 0)
                    {
                        uc_AdvanceAwardSearch.SelectedAwards = SelectedAwardsInDB = SelectedBenefitAwards = benefitAwards.OrderBy(x => x.AwardName).ToList();
                        BindSelectedAwards(ToDataTable(uc_AdvanceAwardSearch.SelectedAwards));
                    }
                    rptConfigureBenefits.DataSource = dtConfigureBenefits;
                    rptConfigureBenefits.DataBind();

                    if (pointmultiplierIds.Any())
                    {
                        BindPeriodicMultiplierPreview(pointmultiplierIds);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }


        #region Private Methods
        private void BindPeriodicMultiplierPreview(IEnumerable<long> periodicMultiplierIds)
        {
            var selectedMultiplierIds = periodicMultiplierIds?.ToList() ?? new List<long>();
            if (!selectedMultiplierIds.Any())
            {
                HasActivePeriodicMultiplier = false;
                rptPeriodicMultiplier.DataSource = new List<BucketEarningMultiplierExt>();
                rptPeriodicMultiplier.DataBind();
                return;
            }

            var objBucketEarningMultiplierDAL = new BucketEarningMultiplierDAL();
            var lstPeriodicMultipliers = objBucketEarningMultiplierDAL.GetAllMultipliers()?.FindAll(x => x.StatusID != 4).ToList();// all statuses except inactive
            var filteredList = lstPeriodicMultipliers != null
                ? lstPeriodicMultipliers.OrderBy(x => x.Name).Where(x => selectedMultiplierIds.Contains(x.ID)).ToList()
                : new List<BucketEarningMultiplierExt>();
            HasActivePeriodicMultiplier = filteredList.Any(x => string.Equals(x.RewardRuleStatusName, "Active", StringComparison.OrdinalIgnoreCase));

            filteredList.ForEach(x =>
            {
                x.RewardRuleStatusName = GetDisplayRewardRuleStatus(x.RewardRuleStatusName);
            });

            filteredList = filteredList
                .OrderBy(x => x.RewardRuleStatusName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var tiers = objBucketEarningMultiplierDAL.GetActiveTier();

            filteredList.ForEach(x =>
            {
                string TierData = string.Empty;
                string prevText = string.Empty;
                if (x.IsTierFilterEnabled)
                {
                    x.bucketEarningMultiplierTiers.ForEach(q =>
                    {
                        string name = tiers.Where(y => y.TierID == q.TierID).FirstOrDefault().TierName;
                        TierData = TierData + $"{name} <strong>${q.MaxTierEarning}</strong>&nbsp;&nbsp;";
                    });
                }
                if (x.MaxBaseEarning > 0)
                {
                    prevText = $"Player gets <strong>{x.Multiplier}x</strong> multiplier on their " +
                                    $"<strong>{GetTargetBucketViewDisplayName(x.TargetBucketViewID)}</strong> based on earning in " +
                                    $"<strong>{GetTargetBucketViewDisplayName(x.BaseBucketViewID)}</strong>," +
                                    $"with Max Base Earning of " +
                                    $"$<strong>{x.MaxBaseEarning}</strong>.<br/>{TierData.Trim()}";
                }
                else
                {
                    prevText = $"Player gets <strong>{x.Multiplier}x</strong> multiplier on their " +
                                $"<strong>{GetTargetBucketViewDisplayName(x.TargetBucketViewID)}</strong> based on earning in " +
                                $"<strong>{GetTargetBucketViewDisplayName(x.BaseBucketViewID)}</strong>.<br/>{TierData.Trim()}";
                }

                x.MultiplierText = prevText;
            });

            rptPeriodicMultiplier.DataSource = filteredList;
            rptPeriodicMultiplier.DataBind();
        }

        private string GetDisplayRewardRuleStatus(string rewardRuleStatus)
        {
            return string.Equals(rewardRuleStatus, "Draft", StringComparison.OrdinalIgnoreCase) ? "In Draft" : rewardRuleStatus;
        }

        private string GetApiRewardRuleStatus(string rewardRuleStatus)
        {
            return string.Equals(rewardRuleStatus, "In Draft", StringComparison.OrdinalIgnoreCase) ? "Draft" : rewardRuleStatus;
        }

        private string GetTargetBucketViewDisplayName(int targetBucketViewID)
        {
            string targetBucketView = string.Empty;
            List<BucketViewInfo> BucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews()
                 ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0))?.ToList();

            var bucketInfos = BucketViewCollection.Where(x => x.Id == targetBucketViewID).FirstOrDefault();

            if (bucketInfos != null)
            {
                targetBucketView = bucketInfos.DisplayName;
            }

            return targetBucketView;
        }
        private void rewardMatrixStatus(IEnumerable<GroupBenefit> groupBenefits)
        {
            if (ddlRewards.SelectedValue == "-1")
                btnRewardsMatrix.Enabled = false;
            else if (AddBenefitPermission)
                btnRewardsMatrix.Enabled = true;

            var data = groupBenefits.Where(x => x.BenefitID == Benefits.FirstOrDefault(y => y.BenefitName.Equals(FixedBenefits.Rewards.GetDisplayName(), StringComparison.OrdinalIgnoreCase)).BenefitID).Select(x => new { x.GroupBenefitID, x.IsConfigured }).FirstOrDefault();
            this.RewardMatrixGroupBenefitID = data.GroupBenefitID;
            LblRewardMatrixStatus.CssClass = data.IsConfigured == false ? LblRewardMatrixStatus.CssClass.Replace("btn-circle btn-sm bg-green ml-3", "btn-circle btn-sm bg-danger ml-3")
                : LblRewardMatrixStatus.CssClass.Replace("btn-circle btn-sm bg-danger ml-3", "btn-circle btn-sm bg-green ml-3");
            if (this.RewardMatrixConfiguration.IsNullOrEmpty())
            {
                this.RewardMatrixConfiguration = ApiHelper.RestApiAccess.GetRewardMatrixConfiguration();
            }
            if (this.GroupRewardMatrix.IsNullOrEmpty())
            {
                this.GroupRewardMatrix = ApiHelper.RestApiAccess.GetRewardMatrixByGroupBenefitID(RewardMatrixGroupBenefitID);
            }



        }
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
        /// Disable Non Configurable Controls
        /// </summary>        
        private void DisableNonConfigurableControls()
        {
            try
            {
                if (Session["GroupInfo"] != null && (((Group)Session["GroupInfo"]).GroupExpired == true))
                {
                    IsGroupExpired = true;
                    foreach (ListItem listBoxItem in lstBenefits.Items)
                    {
                        if ((bool)!Benefits.First(b => b.BenefitID == Convert.ToInt32(listBoxItem.Value)).IsConfigurable)
                        {
                            listBoxItem.Attributes.Add("class", "disabled");
                        }
                    }

                    foreach (ListItem listBoxItem in lstDiscounts.Items)
                    {
                        listBoxItem.Attributes.Add("class", "disabled");
                    }
                    foreach (ListItem listBoxItem in lbPrizeEvent.Items)
                    {
                        listBoxItem.Attributes.Add("class", "disabled");
                    }
                    foreach (ListItem listBoxItem in ddlPeriodicMultiplier.Items)
                    {
                        listBoxItem.Attributes.Add("class", "disabled");
                    }

                    btnAddAward.Enabled = uc_CustomDataListAward.DeleteVisible = txtGroupMultiplier.Enabled = btnAddOffer.Enabled =
                    TransportationManagementGrid.CheckBoxEnabled = btnTransportationSave.Enabled = btnAddEventBlock.Enabled = EventBlockGrid.ActionVisible =
                    EventBlockGrid.ActionEnabled = uc_CustomDataListOffer.DeleteVisible = ddlRewards.Enabled = btnRewardsMatrix.Enabled = false;
                    divNonConfiguredControls.Disabled = true;

                    lkbConfigMultiplier.Enabled = false;
                    lkbConfigMultiplier.OnClientClick = "return false;";
                    lkbConfigMultiplier.CssClass = "btn btn-sm btn-info config-multiplier-disabled";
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
                lstActiveDiscounts = TerminalDiscountManager.GetAllActiveDiscounts(startDate: validFrom, endDate: validTo)?.Where(x => x.Active).ToList();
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
        /// Bind Prize Events List
        /// </summary>
        private void BindPrizeEvents()
        {
            try
            {
                var _dalEvent = new AwardsEventDAL();
                ValidateFromAndtoDate(out validFrom, out validTo);
                var lstActivePrizeEvents = new List<EventDefinitionEntity>();
                lstActivePrizeEvents = _dalEvent.GetAllEventsWithSchedules(active: true, startDate: validFrom, endDate: validTo).ToList();
                if (lstActivePrizeEvents != null)
                {
                    UIUtility.BindListBox(lbPrizeEvent, lstActivePrizeEvents.OrderBy(x => x.Name), FIELD_NAME, FIELD_ID);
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
                ddlSchedule.Items.Clear();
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
                ddlSchedule.Items.Clear();
                if (masterEventId == Convert.ToInt64(GlobalConstants.NEGONE))
                {
                    ddlSchedule.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                }
                else
                {
                    var _objEventManagementDal = new EventManagementDal();
                    var dsMasterEventDetails = _objEventManagementDal.GetMasterEventDetailsByMasterEventId(masterEventId, 0);
                    if (dsMasterEventDetails.HasData(1))
                    {
                        UIUtility.BindDropDown(ddlSchedule, dsMasterEventDetails.Tables[1].AsEnumerable().OrderBy(row => row.Field<String>(EVENT_NAME)).CopyToDataTable(), EVENT_NAME, EVENT_SCHEDULE_ID);
                    }
                    else
                    {
                        ddlSchedule.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                    }
                }
                BindEventBlocks(Convert.ToInt64(GlobalConstants.NEGONE));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Event's Schedules and Blocks
        /// </summary>
        private void BindEventBlocks(long eventScheduleId)
        {
            try
            {
                ddlBlock.Items.Clear();
                if (eventScheduleId == Convert.ToInt64(GlobalConstants.NEGONE))
                {
                    ddlBlock.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                }
                else
                {
                    var _objEventManagementDal = new EventManagementDal();
                    List<EventScheduleOneTime> lstEventSchedule = new List<EventScheduleOneTime>();
                    lstEventSchedule = _objEventManagementDal.GetoneTimeScheduleBlock(eventScheduleId);
                    if (!lstEventSchedule.IsNullOrEmpty())
                    {
                        UIUtility.BindDropDown(ddlBlock, lstEventSchedule.OrderBy(x => x.BlockName).ToList<EventScheduleOneTime>(), BLOCK_NAME, EVENT_SCHEDULE_BLOCK_ID);
                        return;
                    }
                    ddlBlock.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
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
            DATE_FORMAT = DateTimeFormats.MM_dd_yyyy;
            validFromDate = group.StartDate.Value.ToString(DATE_FORMAT);
            validToDate = group.EndDate.Value.ToString(DATE_FORMAT);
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
                var lstPeriodicMultipliers = objBucketEarningMultiplierDAL.GetAllMultipliers()?.FindAll(x => x.StatusID != 4).ToList();// all statuses except inactive
                if (lstPeriodicMultipliers != null)
                {
                    UIUtility.BindListBox(ddlPeriodicMultiplier, lstPeriodicMultipliers.OrderBy(x => x.Name), FIELD_NAME, FIELD_ID);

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
                    if (ddlRewards.SelectedValue == "-1") { btnRewardsMatrix.Enabled = false; }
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
                    lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                    if (item.BenefitName.IsIn(FixedBenefits.Awards.GetDisplayName()) && (uc_AdvanceAwardSearch.SelectedAwards == null || uc_AdvanceAwardSearch.SelectedAwards.Count == 0))
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_AWARD_SELECTION");
                        return false;
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.Discounts.GetDisplayName()) && lstDiscounts.SelectedItem == null)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_DISCOUNT_SELECTION");
                        return false;
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.Offers.GetDisplayName()) && (uc_AdvanceOfferSearch.SelectedOffers == null || uc_AdvanceOfferSearch.SelectedOffers.Count == 0))
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_OFFER_SELECTION");
                        return false;
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.PrizeEvent.GetDisplayName()) && lbPrizeEvent.SelectedItem == null)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_PRIZEEVENT_SELECTION");
                        return false;
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.Multiplier.GetDisplayName())
                        && !isDeleteCommand
                        && (rptPeriodicMultiplier == null
                            || rptPeriodicMultiplier.Items == null
                            || rptPeriodicMultiplier.Items.Count == 0))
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
                lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                lblErrorMessage.Text = string.Empty;
                return true;
            }
            else if (GroupSelectedBenefit?.Count > 0)
            {
                lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                lblErrorMessage.Text = string.Empty;
                return true;
            }

            lblErrorMessage.Text = Localize("VALIDATION_BENEFIT_SELECTION");
            return false;
        }
        #endregion

        #region Control Events

        protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindEventSchedules(Convert.ToInt64(ddlEvent.SelectedValue));
            BindEventBlockGrid(ToDataTable(EventBlockDetails, false));
        }

        protected void ddlEBSchedule_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindEventBlocks(Convert.ToInt64(ddlSchedule.SelectedValue));
            BindEventBlockGrid(ToDataTable(EventBlockDetails, false));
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

        protected void rptPeriodicMultiplier_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            try
            {
                isDeleteCommand = e.CommandName == "Delete";

                if (e.CommandName == "Edit")
                {
                    var args = e.CommandArgument.ToString().Split(',');
                    long ruleId = Convert.ToInt64(args[0]);                    
                    string ruleStatus = args.Length > 1 ? GetApiRewardRuleStatus(args[1]) : string.Empty;
                    int groupId = 0;
                    var groupInfo = (Group)Session["GroupInfo"];
                    if (groupInfo != null)
                    {
                        groupId = groupInfo.GroupMasterID;
                    }
                    string angularAppUrl = BuildRewardRuleListUrl("&groupid=" + groupId + "&ruleid=" + ruleId + "&rulestatus=" + HttpUtility.UrlEncode(ruleStatus));//TODO
                    //string angularAppUrl = BuildRewardRuleListUrl("&ruleid=" + ruleId + "&rulestatus=" + HttpUtility.UrlEncode(ruleStatus));
                    OpenLoyaltyUiTab(angularAppUrl);
                }
                else if (isDeleteCommand)
                {
                    var args = e.CommandArgument.ToString().Split(',');
                    long id = Convert.ToInt64(args[0]);
                    DeletedRewardRuleId = Convert.ToInt64(args[1]);
                    DeletedRewardRuleStatus = args.Length > 2 ? GetApiRewardRuleStatus(args[2]) : string.Empty;
                    var itemToRemove = ddlPeriodicMultiplier.Items.FindByValue(id.ToString());
                    if (itemToRemove != null)
                    {
                        ddlPeriodicMultiplier.Items.Remove(itemToRemove);
                    }

                    var remainingIds = ddlPeriodicMultiplier.Items.Cast<ListItem>()
                        .Where(x => x.Selected)
                        .Select(x => Convert.ToInt64(x.Value))
                        .ToList();

                    if (!remainingIds.Any() && IsMultiplierSelectedBenefit())
                    {
                        RemoveMultiplierFromSelectedBenefits();
                    }

                    BindPeriodicMultiplierPreview(remainingIds);
                    btnSave_Click(btnSave, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private bool IsMultiplierSelectedBenefit()
        {
            string multiplierBenefitName = FixedBenefits.Multiplier.GetDisplayName();

            return SelectedBenefits != null
                && SelectedBenefits.Any(x => x.BenefitName.Equals(multiplierBenefitName, StringComparison.OrdinalIgnoreCase));
        }

        private void RemoveMultiplierFromSelectedBenefits()
        {
            string multiplierBenefitName = FixedBenefits.Multiplier.GetDisplayName();

            if (SelectedBenefits != null)
            {
                SelectedBenefits = SelectedBenefits
                    .Where(x => !x.BenefitName.Equals(multiplierBenefitName, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            foreach (ListItem benefit in lstBenefits.Items)
            {
                if (benefit.Text.Equals(multiplierBenefitName, StringComparison.OrdinalIgnoreCase))
                {
                    benefit.Selected = false;
                    break;
                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                bool giveWarningMessage = false;
                var dtConfigureBenefits = new DataTable();
                dtConfigureBenefits.Columns.Add(BENEFITID);
                dtConfigureBenefits.Columns.Add(BENEFITNAME);
                dtConfigureBenefits.Columns.Add(IsConfigured, typeof(bool));
                int selectedCount = 0;
                IEnumerable<GroupBenefit> selectedBenfits = GetGroupOptionBenefits(group.GroupMasterID);
                SelectedBenefits = new List<GroupMasterBenefits>();
                foreach (ListItem item in lstBenefits.Items)
                {
                    if (item.Selected)
                    {
                        selectedCount++;
                        SelectedBenefits.Add(new GroupMasterBenefits() { BenefitID = Convert.ToByte(item.Value), BenefitName = item.Text });
                        if (Benefits != null && Benefits.Any(x => x.BenefitID == Convert.ToInt32(item.Value) && x.IsConfigurable))
                        {
                            bool? isConfigured = false;
                            isConfigured = selectedBenfits?.FirstOrDefault(x => x.BenefitID == Convert.ToInt32(item.Value))?.IsConfigured;
                            dtConfigureBenefits.Rows.Add(item.Value, item.Text, isConfigured.HasValue ? isConfigured : false);
                        }
                        else if (item.Text.IsIn(FixedBenefits.Awards.GetDisplayName()))
                        {
                            divAwards.Visible = true;
                        }
                        else if (item.Text.IsIn(FixedBenefits.Discounts.GetDisplayName()) && lstDiscounts.SelectedItem == null)
                        {
                            divDiscounts.Visible = true;
                            BindDiscounts();
                        }
                        else if (item.Text.IsIn(FixedBenefits.EventBlock.GetDisplayName()))
                        {
                            divEventBlocks.Visible = true;
                            if (EventBlockDetails == null)
                            {
                                var selectedEvents = selectedBenfits?.Where(x => x.BenefitID == Convert.ToInt32(item.Value));
                                if (selectedEvents?.Any() == true && selectedEvents?.Any(x => x.OtherBenefitTypeID.HasValue == true) == true)
                                {
                                    List<long> scheduleBlockIds = selectedEvents.Select(x => x.OtherBenefitTypeID.Value).ToList();
                                    EventBlockDetails = _eventBlockManager.GetEventBlockDetailsByBlockIds(scheduleBlockIds);
                                }
                            }
                            ToggleStatusForEventBlock();
                        }
                        else if (item.Text.IsIn(FixedBenefits.TransportationManagement.GetDisplayName()))
                        {
                            divTransportationManagement.Visible = true;
                            if (TourIdsToAdd == null)
                            {
                                var selectedEvents = selectedBenfits?.Where(x => x.BenefitID == Convert.ToInt32(item.Value));
                                if (selectedEvents?.Any() == true && selectedEvents?.Any(x => x.OtherBenefitTypeID.HasValue == true) == true)
                                {
                                    TourIdsToAdd = selectedEvents.Select(x => x.OtherBenefitTypeID.Value).ToList();
                                }
                            }
                            ToggleStatusForTransportationManagement();
                        }
                        else if (item.Text.IsIn(FixedBenefits.Offers.GetDisplayName()))
                        {
                            divOffers.Visible = true;
                        }
                        else if (item.Text.IsIn(FixedBenefits.Multiplier.GetDisplayName()) && (ddlPeriodicMultiplier.SelectedValue.IsNullOrEmpty() || ddlPeriodicMultiplier.SelectedValue == GlobalConstants.NEGONE))
                        {
                            divPeriodicMultiplier.Visible = true;
                            BindPeriodicMultiplier();

                            if (!selectedBenfits.Any(x => x.BenefitID == Convert.ToInt32(item.Value)))
                            {
                                HasActivePeriodicMultiplier = false;
                                rptPeriodicMultiplier.DataSource = null;
                                rptPeriodicMultiplier.DataBind();
                            }

                        }
                        else if (item.Text.IsIn(FixedBenefits.PrizeEvent.GetDisplayName()) && lbPrizeEvent.SelectedItem == null)
                        {
                            divPrizeEvent.Visible = true;
                            BindPrizeEvents();
                        }
                        else if (item.Text.IsIn(FixedBenefits.Rewards.GetDisplayName()) && (ddlRewards.SelectedValue.IsNullOrEmpty() || ddlRewards.SelectedValue == GlobalConstants.NEGONE))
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
                            lstDiscounts.ClearSelection();
                            divDiscounts.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.EventBlock.GetDisplayName()))
                        {
                            divEventBlocks.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.TransportationManagement.GetDisplayName()))
                        {
                            divTransportationManagement.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.Offers.GetDisplayName()))
                        {
                            divOffers.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.Multiplier.GetDisplayName()))
                        {
                            if (HasActivePeriodicMultiplier)
                            {
                                item.Selected = true;
                                divPeriodicMultiplier.Visible = true;
                                SelectedBenefits.Add(new GroupMasterBenefits() { BenefitID = Convert.ToByte(item.Value), BenefitName = item.Text });
                                giveWarningMessage = true;
                                lblErrorMessage.Text = Localize("VALIDATION_ACTIVE_MULTIPLIER_ASSOCIATED");
                                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                            }
                            else if (rptPeriodicMultiplier?.Items?.Count > 0)
                            {
                                giveWarningMessage = true;
                                ShowValidationMessage("Do you want to Remove Multiplier benefit(s) from this group?");
                            }
                            else
                            {
                                ddlPeriodicMultiplier.ClearSelection();
                                HasActivePeriodicMultiplier = false;
                                divPeriodicMultiplier.Visible = false;
                            }
                        }
                        else if (item.Text.IsIn(FixedBenefits.PrizeEvent.GetDisplayName()))
                        {
                            lbPrizeEvent.ClearSelection();
                            divPrizeEvent.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.Rewards.GetDisplayName()))
                        {
                            IEnumerable<GroupBalance> groupBalances = BucketApiHandler.ApiAccess.GetGroupBalance(new Models.BO.Group.GroupBalanceRequest()
                            {
                                TransactionTypeName = String.Empty,
                                GroupMasterID = group.GroupMasterID,
                                UniversalPlayerID = String.Empty
                            });
                            if (groupBalances?.Any() == true)
                            {
                                item.Selected = true;
                                divRewards.Visible = true;
                                SelectedBenefits.Add(new GroupMasterBenefits() { BenefitID = Convert.ToByte(item.Value), BenefitName = item.Text });
                                giveWarningMessage = true;
                                lblErrorMessage.Text = "Rewards benefit cannot be removed as there are transaction(s) associated.";
                                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                            }
                            else
                            {
                                ddlRewards.ClearSelection();
                                divRewards.Visible = false;
                            }

                        }
                    }
                    if (selectedCount == 0)
                    {
                        btnSave.Enabled = true;
                    }
                    else
                    {
                        if (!giveWarningMessage)
                        {
                            lblErrorMessage.Text = string.Empty;
                        }
                        if (AddBenefitPermission)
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

        private void ShowValidationMessage(string message)
        {
            lblValidationMessage.Text = message;
            upValidationModal.Update();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowValidationModal", "ShowValidationModal();", true);
        }

        private void ToggleStatusForEventBlock()
        {
            lblEventBlockStatus.CssClass = String.Empty;
            if (EventBlockDetails?.Any() == true)
            {
                lblEventBlockStatus.AddCssClass("btn-circle btn-sm bg-green ml-3");
            }
            else
            {
                lblEventBlockStatus.AddCssClass("btn-circle btn-sm bg-danger ml-3");

            }
        }

        private void ToggleStatusForTransportationManagement()
        {
            lblTransportationStatus.CssClass = String.Empty;
            if (TourIdsToAdd?.Any() == true)
            {
                lblTransportationStatus.AddCssClass("btn-circle btn-sm bg-green ml-3");
            }
            else
            {
                lblTransportationStatus.AddCssClass("btn-circle btn-sm bg-danger ml-3");
            }
        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            HideValidationModal();
            btnSave_Click(sender, e);
        }

        private void HideValidationModal()
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "HideValidationModal", "HideValidationModal();", true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtAddBenefits = new DataTable();
                dtAddBenefits.Columns.Add("BenefitID", typeof(int));
                dtAddBenefits.Columns.Add("OtherBenefitTypeID", typeof(long));
                dtAddBenefits.Columns.Add("GroupMultiplier", typeof(decimal));
                DataTable dtRemoveBenefits = new DataTable();
                dtRemoveBenefits.Columns.Add("BenefitID", typeof(int));
                dtRemoveBenefits.Columns.Add("OtherBenefitTypeID", typeof(long));
                dtRemoveBenefits.Columns.Add("GroupMultiplier", typeof(decimal));
                List<long> toBeSavedPrizeEvents = new List<long>();
                List<int> previousBenfits = this.GroupSelectedBenefit;
                DateTime currentDefaultPropertyDateTime = GetCurrentDefaultPropertyDateTime();
                bool isRemovedMultiplierRulesUpdated = false;
                if (ValidateControls())
                {
                    GroupOptionBenefitRequest groupOptionBenefitRequestRemove = new GroupOptionBenefitRequest();
                    GroupOptionBenefitRequest groupOptionBenefitRequestRemoveMultiplier = new GroupOptionBenefitRequest
                    {
                        GroupBenefits = new List<GroupBenefit>()
                    };
                    IEnumerable<GroupMasterBenefits> benefits = ApiHelper.RestApiAccess.GetMasterBenefits()?.FindAll(x => x.Active);
                    IEnumerable<GroupBenefit> allSelectedBenfits = GetGroupOptionBenefits(group.GroupMasterID);
                    if (SelectedBenefits.Count > 0)
                    {
                        GroupOptionBenefitRequest groupOptionBenefitRequest = new GroupOptionBenefitRequest();

                        groupOptionBenefitRequest.BenefitDateTime = DateTime.Now;
                        groupOptionBenefitRequest.GroupBenefits = new List<GroupBenefit>();
                        if (uc_AdvanceOfferSearch.SelectedOffers != null && uc_AdvanceOfferSearch.SelectedOffers.Count > 0)
                        {
                            SelectedBenefitOffers = uc_AdvanceOfferSearch.SelectedOffers;
                        }
                        if (uc_AdvanceAwardSearch.SelectedAwards != null && uc_AdvanceAwardSearch.SelectedAwards.Count > 0)
                        {
                            SelectedBenefitAwards = uc_AdvanceAwardSearch.SelectedAwards;
                        }
                        foreach (GroupMasterBenefits item in SelectedBenefits)
                        {
                            //Add awards to request object
                            if (item.BenefitName.IsIn(FixedBenefits.Awards.GetDisplayName()) && SelectedBenefitAwards.Count > 0)
                            {
                                foreach (SearchAward award in SelectedBenefitAwards)
                                {
                                    groupOptionBenefitRequest.GroupBenefits.Add(new GroupBenefit { BenefitID = item.BenefitID, OtherBenefitTypeID = Convert.ToInt64(award.AwardId) });
                                }
                                if (GroupStartDate != null && GroupStartDate.HasValue && GroupStartDate.Value.Date <= currentDefaultPropertyDateTime.Date)
                                {
                                    var removedAwards = SelectedAwardsInDB?.Where(p => !SelectedBenefitAwards.Any(c => c.AwardId == p.AwardId)).ToList();
                                    if (removedAwards?.Count > 0)
                                    {

                                        dtRemoveBenefits = BuildDataTableForRemovalAndAssignment(dtRemoveBenefits, removedAwards.Select(x => x.AwardId).ToList(), item.BenefitID);
                                    }
                                    var addedAwards = SelectedBenefitAwards?.Where(p => !SelectedAwardsInDB.Any(c => c.AwardId == p.AwardId)).ToList();
                                    if (addedAwards?.Count > 0)
                                    {
                                        dtAddBenefits = BuildDataTableForRemovalAndAssignment(dtAddBenefits, addedAwards.Select(x => x.AwardId).ToList(), item.BenefitID);
                                    }
                                }
                            }
                            //Add Discount
                            else if (item.BenefitName.IsIn(FixedBenefits.Discounts.GetDisplayName()) && lstDiscounts.SelectedItem != null)
                            {
                                foreach (ListItem discount in lstDiscounts.Items)
                                {
                                    if (discount.Selected)
                                    {
                                        groupOptionBenefitRequest.GroupBenefits.Add(new GroupBenefit { BenefitID = item.BenefitID, OtherBenefitTypeID = Convert.ToInt64(discount.Value) });
                                    }
                                }

                            }
                            //Add Offers
                            else if (item.BenefitName.IsIn(FixedBenefits.Offers.GetDisplayName()) && SelectedBenefitOffers.Count > 0)
                            {
                                foreach (SearchOffer offer in SelectedBenefitOffers)
                                {
                                    groupOptionBenefitRequest.GroupBenefits.Add(new GroupBenefit { BenefitID = item.BenefitID, OtherBenefitTypeID = Convert.ToInt64(offer.OfferMasterId) });
                                }
                                if (GroupStartDate != null && GroupStartDate.HasValue && GroupStartDate.Value.Date <= currentDefaultPropertyDateTime.Date)
                                {
                                    var removedOffers = SelectedOffersInDB?.Where(p => !SelectedBenefitOffers.Any(c => c.OfferMasterId == p.OfferMasterId)).ToList();
                                    if (removedOffers?.Count > 0)
                                    {
                                        dtRemoveBenefits = BuildDataTableForRemovalAndAssignment(dtRemoveBenefits, removedOffers.Select(x => x.OfferMasterId).ToList(), item.BenefitID);
                                    }
                                    var addedOffers = SelectedBenefitOffers?.Where(p => !SelectedOffersInDB.Any(c => c.OfferMasterId == p.OfferMasterId)).ToList();
                                    if (addedOffers?.Count > 0)
                                    {
                                        dtAddBenefits = BuildDataTableForRemovalAndAssignment(dtAddBenefits, addedOffers.Select(x => x.OfferMasterId).ToList(), item.BenefitID);
                                    }
                                }
                            }
                            //Add Evnt block
                            else if (item.BenefitName.IsIn(FixedBenefits.EventBlock.GetDisplayName()))
                            {

                                if (EventBlockDetails == null || EventBlockDetails?.Count() == 0)
                                {
                                    groupOptionBenefitRequest.GroupBenefits.Add(new GroupBenefit { BenefitID = item.BenefitID, OtherBenefitTypeID = null });
                                }
                                else
                                {
                                    foreach (var eventBlockDetail in EventBlockDetails)
                                    {
                                        groupOptionBenefitRequest.GroupBenefits.Add(new GroupBenefit { BenefitID = item.BenefitID, OtherBenefitTypeID = eventBlockDetail.EventScheduleBlockID });
                                    }
                                }
                            }
                            //Add
                            else if (item.BenefitName.IsIn(FixedBenefits.TransportationManagement.GetDisplayName()))
                            {
                                if (TourIdsToAdd == null || TourIdsToAdd?.Count() == 0)
                                {
                                    groupOptionBenefitRequest.GroupBenefits.Add(new GroupBenefit { BenefitID = item.BenefitID, OtherBenefitTypeID = null });
                                }
                                else
                                {
                                    foreach (var tourId in TourIdsToAdd)
                                    {
                                        groupOptionBenefitRequest.GroupBenefits.Add(new GroupBenefit { BenefitID = item.BenefitID, OtherBenefitTypeID = tourId });
                                    }
                                }
                            }
                            //Add Multiplier
                            else if (item.BenefitName.IsIn(FixedBenefits.Multiplier.GetDisplayName()) && ddlPeriodicMultiplier.SelectedValue != GlobalConstants.NEGONE)
                            {

                                foreach (ListItem periodicMultiplier in ddlPeriodicMultiplier.Items)
                                {
                                    if (periodicMultiplier.Selected)
                                        groupOptionBenefitRequest.GroupBenefits.Add(new GroupBenefit { BenefitID = item.BenefitID, OtherBenefitTypeID = Convert.ToInt64(periodicMultiplier.Value) });
                                }

                            }
                            //Add Prize Event
                            else if (item.BenefitName.IsIn(FixedBenefits.PrizeEvent.GetDisplayName()) && lbPrizeEvent.SelectedItem != null)
                            {
                                foreach (ListItem prizeEvent in lbPrizeEvent.Items)
                                {
                                    if (prizeEvent.Selected)
                                    {
                                        groupOptionBenefitRequest.GroupBenefits.Add(new GroupBenefit { BenefitID = item.BenefitID, OtherBenefitTypeID = Convert.ToInt64(prizeEvent.Value) });
                                        toBeSavedPrizeEvents.Add(Convert.ToInt64(prizeEvent.Value));
                                    }
                                }
                                if (GroupStartDate != null && GroupStartDate.HasValue && GroupStartDate.Value.Date <= currentDefaultPropertyDateTime.Date)
                                {
                                    var removedPrizes = SelectedPrizesInDB?.Where(p => !toBeSavedPrizeEvents.Any(c => c == p)).ToList();
                                    if (removedPrizes?.Count > 0)
                                    {
                                        dtRemoveBenefits = BuildDataTableForRemovalAndAssignment(dtRemoveBenefits, removedPrizes.Select(x => x).ToList(), item.BenefitID);
                                    }
                                    var addedPrizes = toBeSavedPrizeEvents?.Where(p => !SelectedPrizesInDB.Any(c => c == p)).ToList();
                                    if (addedPrizes?.Count > 0)
                                    {
                                        dtAddBenefits = BuildDataTableForRemovalAndAssignment(dtAddBenefits, addedPrizes.Select(x => x).ToList(), item.BenefitID);
                                    }
                                }
                            }
                            //Add Rewards
                            else if (item.BenefitName.IsIn(FixedBenefits.Rewards.GetDisplayName()) && ddlRewards.SelectedValue != GlobalConstants.NEGONE)
                            {
                                groupOptionBenefitRequest.GroupBenefits.Add(new GroupBenefit { BenefitID = item.BenefitID, OtherBenefitTypeID = Convert.ToInt64(ddlRewards.SelectedValue) });

                            }

                            else if (benefits.Any(b => b.BenefitID == item.BenefitID) && benefits.FirstOrDefault(b => b.BenefitID == item.BenefitID).IsConfigurable)
                            {
                                groupOptionBenefitRequest.GroupBenefits.Add(new GroupBenefit { BenefitID = item.BenefitID });

                            }
                        }                        

                        groupOptionBenefitRequest.GroupMasterIDs = new List<int>() { group.GroupMasterID };
                        groupOptionBenefitRequest.IsMultiGroupAllowed = false;
                        var res = ApiHelper.RestApiAccess.AddGroupOptionBenefits(groupOptionBenefitRequest);

                        if (dtAddBenefits != null && dtAddBenefits.Rows.Count > 0)
                        {
                            GroupBenefitsAssignRemove(currentDefaultPropertyDateTime, group.GroupMasterID, dtAddBenefits);
                        }
                        if (dtRemoveBenefits != null && dtRemoveBenefits.Rows.Count > 0)
                        {
                            GroupBenefitsAssignRemove(currentDefaultPropertyDateTime, group.GroupMasterID, dtRemoveBenefits, true);
                        }
                        SelectedAwardsInDB = SelectedBenefitAwards;
                        SelectedOffersInDB = SelectedBenefitOffers;
                        SelectedPrizesInDB = toBeSavedPrizeEvents;
                        lblErrorMessage.Text = Localize("SAVE_MESSAGE");
                        lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                        //This will be used to Show/Hide GroupBalanceRundown tab 
                        bool enableBalanceRunDownTab = (ddlRewards.SelectedValue != GlobalConstants.NEGONE && ddlRewards.Items.Count > 0) ? true : false;
                        LinkButton balanceRunDownButton = uc_ManageGroupTabs.FindControl("btnGroupBalanceRundown") as LinkButton;
                        if (enableBalanceRunDownTab)
                        {
                            Session["GroupRewardBenefitId"] = Convert.ToInt64(ddlRewards.SelectedValue);
                            balanceRunDownButton.Visible = true;
                        }
                        else
                        {
                            Session["GroupRewardBenefitId"] = null;
                            balanceRunDownButton.Visible = false;
                        }

                    }
                    if (GroupSelectedBenefit != null && GroupSelectedBenefit.Count > 0)
                    {
                        if (previousBenfits != null && previousBenfits.Count > 0)
                        {
                            groupOptionBenefitRequestRemove.GroupBenefits = new List<GroupBenefit>();
                            groupOptionBenefitRequestRemoveMultiplier.GroupBenefits = new List<GroupBenefit>();

                            foreach (var item in previousBenfits.Distinct())
                            {
                                var previousSelected = SelectedBenefits.Where(x => x.BenefitID == item).FirstOrDefault();
                                if (previousSelected == null)
                                {
                                    var groupBenefits = allSelectedBenfits.Where(x => x.BenefitID == item).ToList();
                                    var isMultiplierBenefit = Benefits?.Any(x => x.BenefitID == item
                                        && x.BenefitName.Equals(FixedBenefits.Multiplier.GetDisplayName(), StringComparison.OrdinalIgnoreCase)) == true;
                                    if (isMultiplierBenefit && !isDeleteCommand)
                                    {
                                        foreach (var item1 in groupBenefits)
                                        {
                                            if (item1.OtherBenefitTypeID.HasValue)
                                            {
                                                groupOptionBenefitRequestRemoveMultiplier.GroupBenefits.Add(item1);
                                            }
                                        }

                                        groupOptionBenefitRequestRemoveMultiplier.GroupMasterIDs = new List<int>() { group.GroupMasterID };

                                        groupOptionBenefitRequestRemove.GroupBenefits.Add(groupBenefits.FirstOrDefault());
                                    }
                                    else
                                    {
                                        GroupBenefit groupBenefit = groupBenefits.FirstOrDefault();
                                        if (groupBenefit != null)
                                        {
                                            groupOptionBenefitRequestRemove.GroupBenefits.Add(groupBenefit);
                                        }
                                    }
                                }
                            }
                        }

                        if (groupOptionBenefitRequestRemove != null && groupOptionBenefitRequestRemove.GroupBenefits != null && groupOptionBenefitRequestRemove.GroupBenefits.Count > 0)
                        {

                            bool isRemoved = ApiHelper.RestApiAccess.RemoveGroupOptionBenefits(group.GroupMasterID, String.Join(",", groupOptionBenefitRequestRemove.GroupBenefits.Select(x => x.BenefitID).ToList()), out string errorMessage);
                            if (isRemoved)
                            {
                                if (GroupStartDate != null && GroupStartDate.HasValue && GroupStartDate.Value.Date <= currentDefaultPropertyDateTime.Date)
                                {
                                    DataTable dt = new DataTable();
                                    dt.Columns.Add("BenefitID", typeof(int));
                                    dt.Columns.Add("OtherBenefitTypeID", typeof(long));
                                    dt.Columns.Add("GroupMultiplier", typeof(decimal));
                                    foreach (var benefitId in groupOptionBenefitRequestRemove?.GroupBenefits?.Select(x => x.BenefitID).ToList())
                                    {
                                        dt.Rows.Add(benefitId, null, null);
                                    }
                                    if (dt.Rows.Count > 0)
                                    {
                                        GroupBenefitsAssignRemove(currentDefaultPropertyDateTime, group.GroupMasterID, dt, true);
                                    }
                                }

                                if (groupOptionBenefitRequestRemoveMultiplier != null
                                    && groupOptionBenefitRequestRemoveMultiplier.GroupBenefits.Any()
                                    && !isRemovedMultiplierRulesUpdated)
                                {
                                    UpdateRewardRulesForRemovedMultipliers(
                                        groupOptionBenefitRequestRemoveMultiplier.GroupBenefits,
                                        group.GroupMasterID);
                                    isRemovedMultiplierRulesUpdated = true;


                                    rptPeriodicMultiplier.DataSource = null;
                                    rptPeriodicMultiplier.DataBind();
                                    btnAdd_Click(btnAdd, EventArgs.Empty);
                                }


                                lblErrorMessage.Text = Localize("SAVE_MESSAGE");
                                lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                            }
                            else
                            {
                                lblErrorMessage.Text = Localize("VALIDATION_BENEFIT_SELECTION");
                                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                                ErrorLoggerDAL.ErrorLog("Remove Group Option", "Remove Group", errorMessage);
                            }
                        }
                    }
                    if (isDeleteCommand && !isRemovedMultiplierRulesUpdated)
                    {
                        try
                        {
                            var connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                            var logger = LoggingManagerSerilog.Log;
                            var clientConfiguration = new ApiClientConfiguration(logger, connectionString).GetClientConfiguration();
                            var baseApi = new BaseApiClient(clientConfiguration, logger);
                            string token = baseApi.GetOAuthToken();
                            var objSessionInfo = (SessionInfo)Session[GlobalConstants.USER_SESSION_DATA];

                            WebAppPageHelper.UpdateRewardRuleOnDeleteCommand(
                                DeletedRewardRuleId,
                                group.GroupMasterID,
                                token,
                                objSessionInfo?.LoginName,
                                objSessionInfo?.ADGroupName,
                                DeletedRewardRuleStatus);
                            btnAdd_Click(btnAdd, EventArgs.Empty);
                        }
                        finally
                        {
                            isDeleteCommand = false;
                            DeletedRewardRuleId = 0;
                            DeletedRewardRuleStatus = string.Empty;
                        }

                        lblErrorMessage.Text = Localize("SAVE_MESSAGE");
                        lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                    }
                    IEnumerable<GroupBenefit> selectedBenfits = GetGroupOptionBenefits(group.GroupMasterID);
                    GroupSelectedBenefit = selectedBenfits?.Select(x => x.BenefitID).ToList();
                    TourIdsToAdd = null;
                    EventBlockDetails = null;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void UpdateRewardRulesForRemovedMultipliers(IEnumerable<GroupBenefit> removedMultiplierBenefits, int groupMasterId)
        {
            var removedMultiplierIds = removedMultiplierBenefits
                .Where(x => x.OtherBenefitTypeID.HasValue)
                .Select(x => x.OtherBenefitTypeID.Value)
                .Distinct()
                .ToList();

            if (!removedMultiplierIds.Any())
            {
                return;
            }

            var objBucketEarningMultiplierDAL = new BucketEarningMultiplierDAL();
            var lstPeriodicMultipliers = objBucketEarningMultiplierDAL.GetAllMultipliers()?.FindAll(x => x.StatusID != 4).ToList()
                ?? new List<BucketEarningMultiplierExt>();

            var multiplierRulesToUpdate = lstPeriodicMultipliers
                .Where(x => removedMultiplierIds.Contains(x.ID) && x.RuleID > 0)
                .Select(x => new
                {
                    GroupID = groupMasterId,
                    x.RuleID,
                    RuleUpdateStatus = GetApiRewardRuleStatus(x.RewardRuleStatusName)
                })
                .Distinct()
                .ToList();

            if (!multiplierRulesToUpdate.Any())
            {
                return;
            }

            var connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            var logger = LoggingManagerSerilog.Log;
            var clientConfiguration = new ApiClientConfiguration(logger, connectionString).GetClientConfiguration();
            var baseApi = new BaseApiClient(clientConfiguration, logger);
            string token = baseApi.GetOAuthToken();
            var objSessionInfo = (SessionInfo)Session[GlobalConstants.USER_SESSION_DATA];

            foreach (var multiplierRule in multiplierRulesToUpdate)
            {
                WebAppPageHelper.UpdateRewardRuleOnDeleteCommand(
                    multiplierRule.RuleID,
                    multiplierRule.GroupID,
                    token,
                    objSessionInfo?.LoginName,
                    objSessionInfo?.ADGroupName,
                    multiplierRule.RuleUpdateStatus);
            }
        }

        private void GroupBenefitsAssignRemove(DateTime currentDate, int groupMasterId, DataTable dt, bool isRemove = false)
        {
            LoggingManager.WriteInfo($"Starting process for for sending request for assign/remove");
            GroupBenefitsAssignmentRemovalRequest benefitsAssignmentRequest = new GroupBenefitsAssignmentRemovalRequest();
            benefitsAssignmentRequest.PropertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
            benefitsAssignmentRequest.CurrentDate = currentDate;
            benefitsAssignmentRequest.UserID = (int)ApiHelper.SessionUserId;
            benefitsAssignmentRequest.GroupMasterID = groupMasterId;
            benefitsAssignmentRequest.RemoveGroupBenefits = isRemove;
            benefitsAssignmentRequest.BenefitsEntity = dt;
            ApiHelper.RestApiAccess.PostPublisherMessage(benefitsAssignmentRequest, GroupBenefits, MessageType.GroupBenefits);
            LoggingManager.WriteInfo("Finished process for for sending request for assigning group offers");

        }

        private DataTable BuildDataTableForRemovalAndAssignment(DataTable dt, List<long> entityIds, int benefitId)
        {
            foreach (var entityId in entityIds)
            {
                dt.Rows.Add(benefitId, entityId, null);
            }
            return dt;
        }
        private DateTime GetCurrentDefaultPropertyDateTime()
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);
            var currentPropertyDateTime = TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propID);
            return currentPropertyDateTime;
        }
        protected void btnConfigureBenefits_Click(object sender, EventArgs e)
        {
        }

        protected void btnRewardsMatrix_Click(object sender, EventArgs e)
        {
            IEnumerable<GroupBenefit> selectedBenfits = GetGroupOptionBenefits(group.GroupMasterID);
            var data = selectedBenfits.Where(x => x.BenefitID == Benefits.FirstOrDefault(y => y.BenefitName.Equals(FixedBenefits.Rewards.GetDisplayName(), StringComparison.OrdinalIgnoreCase)).BenefitID).Select(x => new { x.GroupBenefitID }).FirstOrDefault();

            if (this.RewardMatrixConfiguration.IsNullOrEmpty())
            {
                this.RewardMatrixConfiguration = ApiHelper.RestApiAccess.GetRewardMatrixConfiguration();  //ddlWillBeBindFromThereByRatingType
            }
            if (this.GroupRewardMatrix.IsNullOrEmpty())
            {
                this.GroupRewardMatrix = ApiHelper.RestApiAccess.GetRewardMatrixByGroupBenefitID(data == null ? 0 : data.GroupBenefitID);
                this.RewardMatrixGroupBenefitID = data == null ? 0 : data.GroupBenefitID;
            }

            var dtRewardMatrixConfig = new DataTable();
            dtRewardMatrixConfig = this.RewardMatrixConfiguration.GroupBy(x => x.RatingType).ToList().ToDataTable();

            rptRewardMatrix.DataSource = dtRewardMatrixConfig;
            rptRewardMatrix.DataBind();
            updModel.Update();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "RewardMatrix", "ShowRewardMatrixModal('" + Localize("REWARD_MATRIX") + "');", true);
        }

        public DataTable GetOptions(dynamic ratingType)
        {
            DataTable dataTable = new DataTable();
            var list = RewardMatrixConfiguration.Where(x => x.RatingType == ratingType).Select(x => new { x.RatingSource, x.GroupRewardEarningSourceID }).ToList();
            DataRow toInsert = dataTable.NewRow();

            dataTable.Columns.Add("SourceName");
            dataTable.Columns.Add("SourceId");
            for (int i = 0; i < list.Count(); i++)
            {
                dataTable.Rows.Add(list[i].RatingSource, list[i].GroupRewardEarningSourceID);
            }
            return dataTable;
        }

        public string GetOptions(dynamic ratingType, string controlType)
        {
            string data = string.Empty;
            var dtRewardMatrixWithList = (from Grm1 in RewardMatrixConfiguration
                                          join Grm2 in GroupRewardMatrix on
                                          new { Grm1.RatingType, Grm1.GroupRewardEarningSourceID } equals new { Grm2.RatingType, Grm2.GroupRewardEarningSourceID }
                                          select new { Grm2.RatingType, Grm2.RatingSource, Grm2.GroupRewardEarningSourceID, Grm2.Multiplier, Grm2.Active, Grm2.GroupRewardMatrixID }).ToList();


            if (controlType == "txtMultiPlier")
            {
                data = dtRewardMatrixWithList.Count > 0 ? dtRewardMatrixWithList.Where(x => x.RatingType == ratingType).Select(x => x.Multiplier).FirstOrDefault().ToString() : null;
            }
            else if (controlType == "chkIsActive")
            {
                data = dtRewardMatrixWithList.Any(x => x.RatingType == ratingType) ?
                     dtRewardMatrixWithList.Where(x => x.RatingType == ratingType).Select(x => x.Active).FirstOrDefault().ToString()
                     : "True";
            }
            else if (controlType == "GRMatrixId")
            {
                data = dtRewardMatrixWithList.Count > 0 ? dtRewardMatrixWithList.Where(x => x.RatingType == ratingType).Select(x => x.GroupRewardMatrixID).FirstOrDefault().ToString() : null;
            }
            return data;
        }

        #region Transportation Type
        private void BindTransportationGrid(DataTable dt)
        {
            uc_TransportationTypesGrid.ActionText = Localize("DELETE");
            uc_TransportationTypesGrid.DataSource = null;
            uc_TransportationTypesGrid.DataSource = dt;
            uc_TransportationTypesGrid.DataKeyNames = new string[] { "GroupTransportationBenefitID" };
            uc_TransportationTypesGrid.DataBind();
        }

        protected void uc_TransportationTypesGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)TransportationRowIndex.GroupBenefitID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.GroupMasterID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.VendorID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.TransportationTypeID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.IsActive].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.GroupTransportationBenefitID].Visible = false;
                if (DateTime.Now > GroupStartDate)
                {
                    e.Row.Cells[(int)TransportationRowIndex.Action].Visible = false;
                }
                e.Row.Cells[(int)TransportationRowIndex.TransportationTypeName].Text = Localize("TRANSPORTATIONTYPE");
                e.Row.Cells[(int)TransportationRowIndex.VendorName].Text = Localize("VENDOR");
                e.Row.Cells[(int)TransportationRowIndex.NoOfUnits].Text = Localize("UNITS");
                e.Row.Cells[(int)TransportationRowIndex.TotalCost].Text = Localize("TOTALCOST");
                e.Row.Cells[(int)TransportationRowIndex.TransportationDateTime].Text = Localize("DATE_TIME");
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[(int)TransportationRowIndex.GroupBenefitID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.GroupMasterID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.VendorID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.TransportationTypeID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.IsActive].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.GroupTransportationBenefitID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.NoOfUnits].Text = Localize("TOTAL");
                e.Row.Cells[(int)TransportationRowIndex.NoOfUnits].Font.Bold = true;
                e.Row.Cells[(int)TransportationRowIndex.TotalCost].Text = "$" + TotalCost.ToString();
                e.Row.Cells[(int)TransportationRowIndex.TotalCost].Font.Bold = true;
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[(int)TransportationRowIndex.GroupBenefitID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.GroupMasterID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.VendorID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.TransportationTypeID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.IsActive].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.GroupTransportationBenefitID].Visible = false;
                e.Row.Cells[(int)TransportationRowIndex.TransportationTypeName].ToolTip = e.Row.Cells[(int)TransportationRowIndex.TransportationTypeName].Text;
                e.Row.Cells[(int)TransportationRowIndex.VendorName].Text = e.Row.Cells[(int)TransportationRowIndex.VendorName].Text.Length > 20 ? e.Row.Cells[(int)TransportationRowIndex.VendorName].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)TransportationRowIndex.VendorName].Text;
                e.Row.Cells[(int)TransportationRowIndex.Notes].ToolTip = e.Row.Cells[(int)TransportationRowIndex.Notes].Text;
                e.Row.Cells[(int)TransportationRowIndex.Notes].Text = e.Row.Cells[(int)TransportationRowIndex.Notes].Text.Length > 20 ? e.Row.Cells[(int)TransportationRowIndex.Notes].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)TransportationRowIndex.Notes].Text;
                TotalCost += Convert.ToDecimal(e.Row.Cells[(int)TransportationRowIndex.TotalCost].Text);
            }

        }

        protected void uc_TransportationTypesGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            var gridView = (GridView)sender;
            var row = gridView.SelectedRow;
            var rowIndex = gridView.SelectedIndex;
            hdnRowIndex.Value = rowIndex.ToString();
            if (GridRowIndex != rowIndex)
            {
                Session[FILE_ATTACHMENTS] = null;
            }
            GridRowIndex = rowIndex;
            ddlTransportationType.SelectedValue = GroupTransportationBenefits != null && GroupTransportationBenefits.Any() ? GroupTransportationBenefits.Where(x => x.TransportationTypeID.ToString() == row.Cells[(int)TransportationRowIndex.TransportationTypeID].Text)?.FirstOrDefault().TransportationTypeID.ToString() : "1";
            ddlVendor.SelectedValue = GroupTransportationBenefits != null && GroupTransportationBenefits.Any() ? GroupTransportationBenefits.Where(x => x.VendorID.ToString() == row.Cells[(int)TransportationRowIndex.VendorID].Text)?.FirstOrDefault().VendorID.ToString() : "1";
            txtNoOfUnits.Text = row.Cells[(int)TransportationRowIndex.NoOfUnits].Text == "&nbsp;" ? String.Empty : row.Cells[(int)TransportationRowIndex.NoOfUnits].Text;
            txtTotalCostTransportation.Text = row.Cells[(int)TransportationRowIndex.TotalCost].Text == "&nbsp;" ? String.Empty : row.Cells[(int)TransportationRowIndex.TotalCost].Text;
            txtTransportationStartDate.Text = row.Cells[(int)TransportationRowIndex.TransportationDateTime].Text == "&nbsp;" ? String.Empty : Convert.ToDateTime(row.Cells[(int)TransportationRowIndex.TransportationDateTime].Text).Date.ToShortDateString();
            txtTransportationStartTime.Text = row.Cells[(int)TransportationRowIndex.TransportationDateTime].Text == "&nbsp;" ? String.Empty : Convert.ToDateTime(row.Cells[(int)TransportationRowIndex.TransportationDateTime].Text).TimeOfDay.ToString();
            txtNotesTransportation.Text = row.Cells[(int)TransportationRowIndex.Notes].Text == "&nbsp;" ? String.Empty : row.Cells[(int)TransportationRowIndex.Notes].ToolTip;
            GroupTransportationIdToUpdate = Convert.ToInt32(row.Cells[(int)TransportationRowIndex.GroupTransportationBenefitID].Text);
            GroupBenefitID = Convert.ToInt16(row.Cells[(int)TransportationRowIndex.GroupBenefitID].Text);
            var groupTransportationBenefits = (GroupTransportationBenefits)GroupTransportationBenefits.Where(x => x.GroupTransportationBenefitID == GroupTransportationIdToUpdate).FirstOrDefault();
            if (groupTransportationBenefits != null && groupTransportationBenefits.FileAttachments != null && !groupTransportationBenefits.FileAttachments.Any(x => x.FileID == null))
            {
                Session[FILE_ATTACHMENTS] = groupTransportationBenefits.FileAttachments;
            }
            else
            {
                Session[FILE_ATTACHMENTS] = GetGroupFileAttachments(GroupBenefitID, GroupTransportationIdToUpdate);
            }
            SetAttachmentButtonText();
            BindTransportationGrid(ToDataTable(GroupTransportationBenefits));
        }

        protected void uc_TransportationTypesGrid_Deleting(object sender, EventArgs e)
        {
            DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
            HiddenField hdnRowIndex = (HiddenField)data.FindControl("hdnRowIndex");
            int.TryParse(hdnRowIndex.Value, out int rowIndex);
            if (GroupTransportationBenefits?.Any() == true)
            {
                var deletedGroupTransportationBenefit = GroupTransportationBenefits[rowIndex - 1];
                GroupTransportationBenefits.RemoveAt(rowIndex - 1);

                //Put the data
                deletedGroupTransportationBenefit.IsActive = false;
                long result = ApiHelper.RestApiAccess.UpdateGroupTransportationBenefit(deletedGroupTransportationBenefit, deletedGroupTransportationBenefit.GroupTransportationBenefitID);
                if (result > 0)
                {
                    lblTransportationErrorMessage.Text = Localize("REMOVE_SUCCESS");
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Green;
                    BindTransportationGrid(ToDataTable(GroupTransportationBenefits));
                }
            }
        }
        #endregion

        private DataTable ToDataTable<T>(List<T> items, bool isFileAttachment = true)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                if (!prop.Name.Equals(FILE_ATTACHMENTS, StringComparison.InvariantCultureIgnoreCase))
                {
                    dataTable.Columns.Add(prop.Name);
                }
            }
            if (items != null && items.Count > 0)
            {
                foreach (T item in items)
                {
                    var values = isFileAttachment ? new object[Props.Length - 1] : new object[Props.Length];
                    int propLength = isFileAttachment ? Props.Length - 1 : Props.Length;
                    for (int i = 0; i < propLength; i++)
                    {
                        if (!Props[i].Name.Equals(FILE_ATTACHMENTS, StringComparison.InvariantCultureIgnoreCase))
                        {
                            values[i] = Props[i].GetValue(item, null);
                        }
                    }
                    dataTable.Rows.Add(values);
                }
            }
            return dataTable;
        }

        protected void btnConfigureBenefits_Command(object sender, CommandEventArgs e)
        {
            int masterGroupId = 0;

            var group = (Group)Session["GroupInfo"];
            if (group != null)
            {
                masterGroupId = group.GroupMasterID;
            }
            try
            {
                if (e != null)
                {
                    if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
                    {
                        int benefitId = Convert.ToInt32(e.CommandArgument);
                        GroupBenefitID = 0;
                        IEnumerable<GroupBenefit> selectedBenfits = GetGroupOptionBenefits(masterGroupId);
                        if (selectedBenfits != null && selectedBenfits.Any(x => x.BenefitID == benefitId))
                            GroupBenefitID = selectedBenfits.FirstOrDefault(x => x.BenefitID == benefitId).GroupBenefitID;
                    }
                    CommandArgumentsId = e.CommandArgument.ToString();
                    switch (e.CommandArgument.ToString())
                    {
                        case CATERING_BENEFIT_ID:
                            ResetCateringControls(false);
                            BindCateringControls(masterGroupId);
                            GetPopUpAfterpostBack(e.CommandArgument.ToString());
                            upCateringBenefit.Update();
                            break;
                        case TRANSPORTATION_BENEFIT_ID:
                            ResetTransportationControls(false);
                            BindTransportationControls(masterGroupId);
                            GetPopUpAfterpostBack(e.CommandArgument.ToString());
                            upTransportation.Update();
                            break;
                        default:
                            if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
                            {
                                int benefitId = Convert.ToInt32(e.CommandArgument);
                                ResetOtherNShowsControls(false);
                                BindOtherNShowControls(masterGroupId, benefitId);
                                GetPopUpAfterpostBack(e.CommandArgument.ToString());
                                upOthernShows.Update();
                                break;
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void GetPopUpAfterpostBack(string commandArgument)
        {
            string header;
            switch (commandArgument)
            {
                case CATERING_BENEFIT_ID:
                    header = Localize("CONFIGURE_CATERING_TYPE");
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ConfigureCateringType", "ShowCateringModal('" + header + "');", true);
                    break;
                case TRANSPORTATION_BENEFIT_ID:
                    header = Localize("CONFIGURE_TRANSPORTATION_TYPE");
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ConfigureTransportationType", "ShowTransportationModal('" + header + "');", true);
                    break;
                default:
                    if (!string.IsNullOrEmpty(commandArgument.ToString()))
                    {
                        int benefitId = Convert.ToInt32(commandArgument);
                        SelectedBenefitId = benefitId;
                        string headerName = Localize("CONFIGURE") + " " + Benefits.FirstOrDefault(x => x.BenefitID == benefitId).BenefitName;
                        header = headerName;
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ConfigureOtherShowType", "ShowOthersNShowsModal('" + header + "');", true);
                        break;
                    }
                    break;
            }
        }

        #region Catering Events
        private void BindCateringGrid(DataTable dt)
        {
            CateringTypesGrid.ActionText = Localize("DELETE");
            CateringTypesGrid.DataSource = null;
            CateringTypesGrid.DataSource = dt;
            CateringTypesGrid.DataKeyNames = new string[] { "GroupCateringBenefitID" };
            CateringTypesGrid.DataBind();
        }

        private void BindEventBlockGrid(DataTable dt)
        {
            EventBlockGrid.ActionText = Localize("DELETE");
            EventBlockGrid.DataSource = null;
            EventBlockGrid.DataSource = dt;
            EventBlockGrid.DataKeyNames = new string[] { "EventScheduleBlockID" };
            EventBlockGrid.DataBind();
        }
        private void BindTransportationManagementGrid(DataTable dt)
        {
            TransportationManagementGrid.DataSource = null;
            TransportationManagementGrid.DataSource = dt;
            TransportationManagementGrid.DataKeyNames = new string[] { "ID" };
            TransportationManagementGrid.DataBind();
        }
        protected void CateringTypes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)RowIndex.GroupBenefitID].Visible = false;
                e.Row.Cells[(int)RowIndex.GroupMasterID].Visible = false;
                e.Row.Cells[(int)RowIndex.VenueID].Visible = false;
                e.Row.Cells[(int)RowIndex.CateringTypeID].Visible = false;
                e.Row.Cells[(int)RowIndex.LocationID].Visible = false;
                e.Row.Cells[(int)RowIndex.IsActive].Visible = false;
                e.Row.Cells[(int)RowIndex.GroupCateringBenefitID].Visible = false;
                if (DateTime.Now > GroupStartDate)
                {
                    e.Row.Cells[(int)RowIndex.Action].Visible = false;
                }
                e.Row.Cells[(int)RowIndex.CateringTypeName].Text = Localize("CATERINGTYPE");
                e.Row.Cells[(int)RowIndex.LocationName].Text = Localize("LOCATION");
                e.Row.Cells[(int)RowIndex.VenueName].Text = Localize("VENUE");
                e.Row.Cells[(int)RowIndex.NoOfGuests].Text = Localize("GUESTS");
                e.Row.Cells[(int)RowIndex.CompAmount].Text = Localize("COMPAMOUNT");
                e.Row.Cells[(int)RowIndex.TotalCost].Text = Localize("TOTALCOST");
                e.Row.Cells[(int)RowIndex.CateringDateTime].Text = Localize("DATE_TIME");
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[(int)RowIndex.GroupBenefitID].Visible = false;
                e.Row.Cells[(int)RowIndex.GroupMasterID].Visible = false;
                e.Row.Cells[(int)RowIndex.VenueID].Visible = false;
                e.Row.Cells[(int)RowIndex.CateringTypeID].Visible = false;
                e.Row.Cells[(int)RowIndex.LocationID].Visible = false;
                e.Row.Cells[(int)RowIndex.IsActive].Visible = false;
                e.Row.Cells[(int)RowIndex.GroupCateringBenefitID].Visible = false;
                e.Row.Cells[(int)RowIndex.NoOfGuests].Text = Localize("TOTAL");
                e.Row.Cells[(int)RowIndex.NoOfGuests].Font.Bold = true;
                e.Row.Cells[(int)RowIndex.TotalCost].Text = "$" + TotalCost.ToString();
                e.Row.Cells[(int)RowIndex.TotalCost].Font.Bold = true;
                e.Row.Cells[(int)RowIndex.CompAmount].Text = "$" + CompCost.ToString();
                e.Row.Cells[(int)RowIndex.CompAmount].Font.Bold = true;
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[(int)RowIndex.GroupBenefitID].Visible = false;
                e.Row.Cells[(int)RowIndex.GroupMasterID].Visible = false;
                e.Row.Cells[(int)RowIndex.VenueID].Visible = false;
                e.Row.Cells[(int)RowIndex.CateringTypeID].Visible = false;
                e.Row.Cells[(int)RowIndex.LocationID].Visible = false;
                e.Row.Cells[(int)RowIndex.IsActive].Visible = false;
                e.Row.Cells[(int)RowIndex.GroupCateringBenefitID].Visible = false;
                e.Row.Cells[(int)RowIndex.CateringTypeName].ToolTip = e.Row.Cells[(int)RowIndex.CateringTypeName].Text;
                e.Row.Cells[(int)RowIndex.LocationName].Text = e.Row.Cells[(int)RowIndex.LocationName].Text.Length > 20 ? e.Row.Cells[(int)RowIndex.LocationName].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)RowIndex.LocationName].Text;
                e.Row.Cells[(int)RowIndex.VenueName].ToolTip = e.Row.Cells[(int)RowIndex.VenueName].Text;
                e.Row.Cells[(int)RowIndex.Notes].ToolTip = e.Row.Cells[(int)RowIndex.Notes].Text;
                e.Row.Cells[(int)RowIndex.Notes].Text = e.Row.Cells[(int)RowIndex.Notes].Text.Length > 20 ? e.Row.Cells[(int)RowIndex.Notes].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)RowIndex.Notes].Text;
                TotalCost += Convert.ToDecimal(e.Row.Cells[(int)RowIndex.TotalCost].Text);
                CompCost += Convert.ToDecimal(e.Row.Cells[(int)RowIndex.CompAmount].Text);
            }
        }
        protected void CateringTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            var gridView = (GridView)sender;
            var row = gridView.SelectedRow;
            var rowIndex = gridView.SelectedIndex;
            hdnRowIndex.Value = rowIndex.ToString();
            if (GridRowIndex != rowIndex)
            {
                Session[FILE_ATTACHMENTS] = null;
            }
            GridRowIndex = rowIndex;
            ddlCateringType.SelectedValue = GroupCateringBenefits != null && GroupCateringBenefits.Any() ? GroupCateringBenefits.Where(x => x.CateringTypeID.ToString() == row.Cells[(int)RowIndex.CateringTypeID].Text)?.FirstOrDefault().CateringTypeID.ToString() : "1";
            ddlLocation.SelectedValue = GroupCateringBenefits != null && GroupCateringBenefits.Any() ? GroupCateringBenefits.Where(x => x.LocationID.ToString() == row.Cells[(int)RowIndex.LocationID].Text)?.FirstOrDefault().LocationID.ToString() : "1";
            ddlVenue.SelectedValue = GroupCateringBenefits != null && GroupCateringBenefits.Any() ? GroupCateringBenefits.Where(x => x.VenueID.ToString() == row.Cells[(int)RowIndex.VenueID].Text)?.FirstOrDefault().VenueID.ToString() : "1";
            txtNoOfGuests.Text = row.Cells[(int)RowIndex.NoOfGuests].Text == "&nbsp;" ? String.Empty : row.Cells[(int)RowIndex.NoOfGuests].Text;
            txtCompAmount.Text = row.Cells[(int)RowIndex.CompAmount].Text == "&nbsp;" ? String.Empty : row.Cells[(int)RowIndex.CompAmount].Text;
            txtTotalCost.Text = row.Cells[(int)RowIndex.TotalCost].Text == "&nbsp;" ? String.Empty : row.Cells[(int)RowIndex.TotalCost].Text;
            txtStartDate.Text = row.Cells[(int)RowIndex.CateringDateTime].Text == "&nbsp;" ? String.Empty : Convert.ToDateTime(row.Cells[(int)RowIndex.CateringDateTime].Text).Date.ToShortDateString();
            txtStartTime.Text = row.Cells[(int)RowIndex.CateringDateTime].Text == "&nbsp;" ? String.Empty : Convert.ToDateTime(row.Cells[(int)RowIndex.CateringDateTime].Text).TimeOfDay.ToString();
            txtNotes.Text = row.Cells[(int)RowIndex.Notes].Text == "&nbsp;" ? String.Empty : row.Cells[(int)RowIndex.Notes].ToolTip;
            btnAttachment.Visible = true;
            GroupCateringIdToUpdate = Convert.ToInt32(row.Cells[(int)RowIndex.GroupCateringBenefitID].Text);
            GroupBenefitID = Convert.ToInt16(row.Cells[(int)RowIndex.GroupBenefitID].Text);
            var groupCateringBenefits = (GroupCateringBenefits)GroupCateringBenefits.Where(x => x.GroupCateringBenefitID == GroupCateringIdToUpdate).FirstOrDefault();
            if (groupCateringBenefits != null && groupCateringBenefits.FileAttachments != null && !groupCateringBenefits.FileAttachments.Any(x => x.FileID == null))
            {
                Session[FILE_ATTACHMENTS] = groupCateringBenefits.FileAttachments;
            }
            else
            {
                Session[FILE_ATTACHMENTS] = GetGroupFileAttachments(GroupBenefitID, GroupCateringIdToUpdate);
            }
            SetAttachmentButtonText();
            BindCateringGrid(ToDataTable(GroupCateringBenefits));
            btnAttachment.Visible = true;
        }
        protected void CateringTypes_Deleting(object sender, EventArgs e)
        {
            DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
            HiddenField hdnRowIndex = (HiddenField)data.FindControl("hdnRowIndex");
            int.TryParse(hdnRowIndex.Value, out int rowIndex);
            if (GroupCateringBenefits?.Any() == true)
            {
                var deletedGroupCateringBenefit = GroupCateringBenefits[rowIndex - 1];
                GroupCateringBenefits.RemoveAt(rowIndex - 1);

                //Put the data
                deletedGroupCateringBenefit.IsActive = false;
                long result = ApiHelper.RestApiAccess.UpdateGroupCateringBenefit(deletedGroupCateringBenefit, deletedGroupCateringBenefit.GroupCateringBenefitID);
                if (result > 0)
                {
                    lblCateringErrorMessage.Text = Localize("REMOVE_SUCCESS");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Green;
                    BindCateringGrid(ToDataTable(GroupCateringBenefits));
                }
            }
        }
        private void BindCateringControls(int masterGroupId)
        {
            List<GroupMasterConfigurationDetail> cateringTypes = null;
            List<GroupMasterConfigurationDetail> locations = null;
            List<GroupMasterConfigurationDetail> venues = null;
            if (GroupMasterConfigurationCollection == null || GroupMasterConfigurationCollection.Count == 0)
            {
                List<GroupMasterConfiguration> groupMasterConfigurations = ApiHelper.RestApiAccess.GetGroupMasterConfigurationOptions();
                GroupMasterConfigurationCollection = groupMasterConfigurations;
            }
            var cateringTypeOption = GroupMasterConfigurationCollection.FirstOrDefault(x => x.ConfigName.Equals("CateringType", StringComparison.InvariantCultureIgnoreCase));
            if (cateringTypeOption != null)
            {
                cateringTypes = ApiHelper.RestApiAccess.GetMasterConfigurationOptionDetailsbyOptionId(cateringTypeOption.MasterConfigID);
                cateringTypes = cateringTypes?.Where(x => x.Active == true).ToList();
                UIUtility.BindDropDown(ddlCateringType, cateringTypes, "OptionName", "MasterConfigDetailID");
            }

            var venueOptions = GroupMasterConfigurationCollection.FirstOrDefault(x => x.ConfigName.Equals("Venue", StringComparison.InvariantCultureIgnoreCase));
            if (venueOptions != null)
            {
                venues = ApiHelper.RestApiAccess.GetMasterConfigurationOptionDetailsbyOptionId(venueOptions.MasterConfigID);
                venues = venues?.Where(x => x.Active == true).ToList();
                UIUtility.BindDropDown(ddlVenue, venues, "OptionName", "MasterConfigDetailID");
            }

            var locationOptions = GroupMasterConfigurationCollection.FirstOrDefault(x => x.ConfigName.Equals("Location", StringComparison.InvariantCultureIgnoreCase));
            if (locationOptions != null)
            {
                locations = ApiHelper.RestApiAccess.GetMasterConfigurationOptionDetailsbyOptionId(locationOptions.MasterConfigID);
                locations = locations?.Where(x => x.Active == true).ToList();
                UIUtility.BindDropDown(ddlLocation, locations, "OptionName", "MasterConfigDetailID");
            }

            GroupCateringBenefits = ApiHelper.RestApiAccess.GetGroupCateringBenefits(masterGroupId);
            if (GroupCateringBenefits != null && GroupCateringBenefits.Any())
                GroupBenefitID = GroupCateringBenefits.FirstOrDefault().GroupBenefitID;
            foreach (var group in GroupCateringBenefits)
            {
                group.GroupMasterID = masterGroupId;
                group.CateringTypeName = cateringTypes?.FirstOrDefault(x => x.MasterConfigDetailID == group.CateringTypeID)?.OptionName;
                group.VenueName = venues?.FirstOrDefault(x => x.MasterConfigDetailID == group.VenueID)?.OptionName;
                group.LocationName = locations?.FirstOrDefault(x => x.MasterConfigDetailID == group.LocationID)?.OptionName;
            }
            BindCateringGrid(ToDataTable(GroupCateringBenefits != null && GroupCateringBenefits.Any() ? GroupCateringBenefits : new List<GroupCateringBenefits>()));
        }
        protected void CateringTypesGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BindCateringGrid(ToDataTable(GroupCateringBenefits));
        }
        protected void btnCancelSave_Click(object sender, EventArgs e)
        {
            ResetCateringControls();
            BindCateringGrid(ToDataTable(GroupCateringBenefits));
        }
        private void ResetCateringControls(bool resetDropDownControls = true)
        {
            lblCateringErrorMessage.Text = String.Empty;
            if (resetDropDownControls)
            {
                ddlCateringType.SelectedValue = "-1";
                ddlLocation.SelectedValue = "-1";
                ddlVenue.SelectedValue = "-1";
            }
            txtStartDate.Text = string.Empty;
            txtStartTime.Text = string.Empty;
            txtNotes.Text = string.Empty;
            txtNoOfGuests.Text = string.Empty;
            txtCompAmount.Text = string.Empty;
            txtTotalCost.Text = string.Empty;
            GroupCateringIdToUpdate = 0;
            ResetFileAttachmentViewState();
            SetAttachmentButtonText();
        }
        private bool ValidateCateringControls()
        {
            bool result = true;
            try
            {
                if (ddlCateringType.SelectedValue == "-1")
                {
                    lblCateringErrorMessage.Text = Localize("CATERING_TYPE_ERROR");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (ddlLocation.SelectedValue == "-1")
                {
                    lblCateringErrorMessage.Text = Localize("LOCATION_ERROR");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (ddlVenue.SelectedValue == "-1")
                {
                    lblCateringErrorMessage.Text = Localize("VENUE_ERROR");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (string.IsNullOrEmpty(txtNoOfGuests.Text))
                {
                    lblCateringErrorMessage.Text = Localize("GUESTS_ERROR");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }

                if (Convert.ToInt32(txtNoOfGuests.Text) == 0)
                {
                    lblCateringErrorMessage.Text = Localize("GUESTS_NO_ZERO");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (string.IsNullOrEmpty(txtStartDate.Text))
                {
                    lblCateringErrorMessage.Text = Localize("DATE_ERROR");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }

                if (string.IsNullOrEmpty(txtStartTime.Text))
                {
                    lblCateringErrorMessage.Text = Localize("TIME_ERROR");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                DateTime? startDate = null;
                var group = (Group)Session["GroupInfo"];
                if (group != null)
                {
                    startDate = group.StartDate;
                }
                if (startDate != null && startDate > DateTime.Now)
                {
                    if (Convert.ToDateTime(txtStartDate.Text) + DateTime.Parse(txtStartTime.Text).TimeOfDay < DateTime.Now)
                    {
                        lblCateringErrorMessage.Text = Localize("INVALID_DATETIME");
                        lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                        return false;

                    }
                }

                if (startDate != null && DateTime.Parse(txtStartDate.Text).Date < startDate)
                {
                    lblCateringErrorMessage.Text = Localize("INVALID_GROUPDATETIME");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (string.IsNullOrEmpty(txtCompAmount.Text))
                {
                    lblCateringErrorMessage.Text = Localize("COST_ERROR");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }

                if (string.IsNullOrEmpty(txtTotalCost.Text))
                {
                    lblCateringErrorMessage.Text = Localize("TOTAL_COST_ERROR");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
            }
            catch (Exception ex)
            {
                CommonSharedRef.LoggingManager.WriteError(ex.Message);
                lblCateringErrorMessage.Text = Localize("ERROR");
                lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return result;
        }
        protected void btnAddUpdate_Click(object sender, EventArgs e)
        {
            int result = -1;
            int masterGroupId = 0;
            var group = (Group)Session["GroupInfo"];
            if (group != null)
            {
                masterGroupId = group.GroupMasterID;
            }
            bool isValidated = ValidateCateringControls();

            try
            {
                if (isValidated)
                {
                    if (GroupBenefitID == 0)
                    {
                        var cateringBenefits = ApiHelper.RestApiAccess.GetGroupCateringBenefits(masterGroupId);
                        if (cateringBenefits != null && cateringBenefits.Any() == true)
                        {
                            GroupBenefitID = cateringBenefits.FirstOrDefault().GroupBenefitID;
                        }
                    }
                    GroupCateringBenefits groupCateringBenefits = new GroupCateringBenefits();
                    groupCateringBenefits.CateringTypeID = Convert.ToInt16(ddlCateringType.SelectedValue);
                    groupCateringBenefits.VenueID = Convert.ToInt16(ddlVenue.SelectedValue);
                    groupCateringBenefits.NoOfGuests = txtNoOfGuests.Text != String.Empty ? Convert.ToInt32(txtNoOfGuests.Text) : 0;
                    groupCateringBenefits.Notes = txtNotes.Text;
                    groupCateringBenefits.CateringDateTime = Convert.ToDateTime(txtStartDate.Text) + DateTime.Parse(txtStartTime.Text).TimeOfDay;
                    groupCateringBenefits.CompAmount = string.IsNullOrEmpty(txtCompAmount.Text) ? 0 : Convert.ToDecimal(txtCompAmount.Text);
                    groupCateringBenefits.TotalCost = string.IsNullOrEmpty(txtTotalCost.Text) ? 0 : Convert.ToDecimal(txtTotalCost.Text);
                    groupCateringBenefits.LocationID = Convert.ToInt16(ddlLocation.SelectedValue);
                    groupCateringBenefits.LocationName = ddlLocation.SelectedItem.Text;
                    groupCateringBenefits.CateringTypeName = ddlCateringType.SelectedItem.Text;
                    groupCateringBenefits.IsActive = true;
                    groupCateringBenefits.VenueName = ddlVenue.SelectedItem.Text;
                    groupCateringBenefits.GroupMasterID = masterGroupId;
                    groupCateringBenefits.FileAttachments = Session[FILE_ATTACHMENTS] != null ? (List<GroupFileAttachment>)Session[FILE_ATTACHMENTS] : new List<GroupFileAttachment>();
                    groupCateringBenefits.GroupBenefitID = GroupBenefitID;
                    if (GroupCateringIdToUpdate > 0)
                    {
                        groupCateringBenefits.GroupCateringBenefitID = GroupCateringIdToUpdate;
                        result = (int)ApiHelper.RestApiAccess.UpdateGroupCateringBenefit(groupCateringBenefits, groupCateringBenefits.GroupCateringBenefitID);
                    }
                    else
                    {
                        result = (int)ApiHelper.RestApiAccess.CreateGroupCateringBenefit(groupCateringBenefits);
                        groupCateringBenefits.GroupCateringBenefitID = result;
                    }

                    if (GroupCateringIdToUpdate > 0)
                    {
                        GroupCateringBenefits.Remove(GroupCateringBenefits.Where(x => x.GroupCateringBenefitID == GroupCateringIdToUpdate).FirstOrDefault());
                    }
                    GroupCateringBenefits.Insert(0, groupCateringBenefits);
                    ResetCateringControls();
                    lblCateringErrorMessage.Text = GroupCateringIdToUpdate > 0 ? Localize("CATERING_UPDATE_SUCCESS") : Localize("CATERING_SAVE_SUCCESS");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Green;
                }
                BindCateringGrid(ToDataTable(GroupCateringBenefits));
            }
            catch (Exception ex)
            {
                ErrorModel errorModel = null;
                bool IsSucess = TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                if (IsSucess && errorModel != null)
                {
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblCateringErrorMessage.Text = errorModel.Detail;
                }
                else
                {
                    lblCateringErrorMessage.Text = Localize("ERROR");
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    CommonSharedRef.LoggingManager.WriteError(ex.Message);
                }
                BindCateringGrid(ToDataTable(GroupCateringBenefits));
            }
        }
        #endregion

        #region Transportation

        protected void uc_TransportationTypesGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BindTransportationGrid(ToDataTable(GroupTransportationBenefits));
        }

        private void BindTransportationControls(int masterGroupId)
        {
            List<GroupMasterConfigurationDetail> transportationTypes = null;
            List<GroupMasterConfigurationDetail> vendors = null;
            if (GroupMasterConfigurationCollection == null || GroupMasterConfigurationCollection.Count == 0)
            {
                List<GroupMasterConfiguration> groupMasterConfigurations = ApiHelper.RestApiAccess.GetGroupMasterConfigurationOptions();
                GroupMasterConfigurationCollection = groupMasterConfigurations;
            }
            var transportationTypeOption = GroupMasterConfigurationCollection.FirstOrDefault(x => x.ConfigName.Equals("TransportationType", StringComparison.InvariantCultureIgnoreCase));
            if (transportationTypeOption != null)
            {
                transportationTypes = ApiHelper.RestApiAccess.GetMasterConfigurationOptionDetailsbyOptionId(transportationTypeOption.MasterConfigID);
                transportationTypes = transportationTypes?.Where(x => x.Active == true).ToList();
                UIUtility.BindDropDown(ddlTransportationType, transportationTypes, "OptionName", "MasterConfigDetailID");
            }

            var vendorOptions = GroupMasterConfigurationCollection.FirstOrDefault(x => x.ConfigName.Equals("Vendor", StringComparison.InvariantCultureIgnoreCase));
            if (vendorOptions != null)
            {
                vendors = ApiHelper.RestApiAccess.GetMasterConfigurationOptionDetailsbyOptionId(vendorOptions.MasterConfigID);
                vendors = vendors?.Where(x => x.Active == true).ToList();
                UIUtility.BindDropDown(ddlVendor, vendors, "OptionName", "MasterConfigDetailID");
            }
            GroupTransportationBenefits = ApiHelper.RestApiAccess.GetGroupTransportationBenefits(masterGroupId);
            foreach (var group in GroupTransportationBenefits)
            {
                group.GroupMasterID = masterGroupId;
                group.TransportationTypeName = transportationTypes?.FirstOrDefault(x => x.MasterConfigDetailID == group.TransportationTypeID)?.OptionName;
                group.VendorName = vendors?.FirstOrDefault(x => x.MasterConfigDetailID == group.VendorID)?.OptionName;
            }
            BindTransportationGrid(ToDataTable(GroupTransportationBenefits != null && GroupTransportationBenefits.Any() ? GroupTransportationBenefits : new List<GroupTransportationBenefits>()));

        }
        private void ResetTransportationControls(bool resetDropDownValues = true)
        {
            lblTransportationErrorMessage.Text = string.Empty;
            if (resetDropDownValues)
            {
                ddlTransportationType.SelectedValue = "-1";
                ddlVendor.SelectedValue = "-1";
            }
            txtTransportationStartDate.Text = string.Empty;
            txtTransportationStartTime.Text = string.Empty;
            txtNotesTransportation.Text = string.Empty;
            txtNoOfUnits.Text = string.Empty;
            txtTotalCostTransportation.Text = string.Empty;
            GroupTransportationIdToUpdate = 0;
            ResetFileAttachmentViewState();
            SetAttachmentButtonText();
        }
        private bool ValidateTransportationControls()
        {
            bool result = true;
            try
            {
                if (ddlTransportationType.SelectedValue == "-1")
                {
                    lblTransportationErrorMessage.Text = Localize("TRANSPORTATION_TYPE_ERROR");
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (ddlVendor.SelectedValue == "-1")
                {
                    lblTransportationErrorMessage.Text = Localize("VENDOR_ERROR");
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (string.IsNullOrEmpty(txtNoOfUnits.Text))
                {
                    lblTransportationErrorMessage.Text = Localize("UNITS_ERROR");
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }

                if (Convert.ToInt32(txtNoOfUnits.Text) == 0)
                {
                    lblTransportationErrorMessage.Text = Localize("UNITS_NO_ZERO");
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (string.IsNullOrEmpty(txtTransportationStartDate.Text))
                {
                    lblTransportationErrorMessage.Text = Localize("DATE_ERROR");
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }

                if (string.IsNullOrEmpty(txtTransportationStartTime.Text))
                {
                    lblTransportationErrorMessage.Text = Localize("TIME_ERROR");
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }

                DateTime? startDate = null;
                var group = (Group)Session["GroupInfo"];
                if (group != null)
                {
                    startDate = group.StartDate;
                }
                if (startDate != null && startDate > DateTime.Now)
                {
                    if (Convert.ToDateTime(txtTransportationStartDate.Text) + DateTime.Parse(txtTransportationStartTime.Text).TimeOfDay < DateTime.Now)
                    {
                        lblTransportationErrorMessage.Text = Localize("INVALID_DATETIME");
                        lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                        return false;

                    }
                }

                if (startDate != null && DateTime.Parse(txtTransportationStartDate.Text).Date < startDate)
                {
                    lblTransportationErrorMessage.Text = Localize("INVALID_GROUPDATETIME");
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }

                if (string.IsNullOrEmpty(txtTotalCostTransportation.Text))
                {
                    lblTransportationErrorMessage.Text = Localize("TOTAL_COST_ERROR");
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
            }
            catch (Exception ex)
            {
                CommonSharedRef.LoggingManager.WriteError(ex.Message);
                lblTransportationErrorMessage.Text = Localize("ERROR");
                lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return result;
        }
        protected void btnCancelTransportation_Click(object sender, EventArgs e)
        {
            ResetTransportationControls();
            BindTransportationGrid(ToDataTable(GroupTransportationBenefits));
        }
        protected void btnSaveTransportation_Click(object sender, EventArgs e)
        {

            int result = -1;
            int masterGroupId = 0;
            var group = (Group)Session["GroupInfo"];
            if (group != null)
            {
                masterGroupId = group.GroupMasterID;
            }
            bool isValidated = ValidateTransportationControls();

            try
            {
                if (isValidated)
                {
                    if (GroupBenefitID == 0)
                    {
                        var transportationBenefits = ApiHelper.RestApiAccess.GetGroupTransportationBenefits(masterGroupId);
                        if (transportationBenefits != null && transportationBenefits.Any() == true)
                        {
                            GroupBenefitID = transportationBenefits.FirstOrDefault().GroupBenefitID;
                        }
                    }
                    GroupTransportationBenefits groupTransportationBenefits = new GroupTransportationBenefits();
                    groupTransportationBenefits.TransportationTypeID = Convert.ToInt16(ddlTransportationType.SelectedValue);
                    groupTransportationBenefits.VendorID = Convert.ToInt16(ddlVendor.SelectedValue);
                    groupTransportationBenefits.NoOfUnits = txtNoOfUnits.Text != String.Empty ? Convert.ToInt32(txtNoOfUnits.Text) : 0;
                    groupTransportationBenefits.Notes = txtNotesTransportation.Text;
                    groupTransportationBenefits.TransportationDateTime = Convert.ToDateTime(txtTransportationStartDate.Text) + DateTime.Parse(txtTransportationStartTime.Text).TimeOfDay;
                    groupTransportationBenefits.TotalCost = string.IsNullOrEmpty(txtTotalCostTransportation.Text) ? 0 : Convert.ToDecimal(txtTotalCostTransportation.Text);
                    groupTransportationBenefits.GroupMasterID = masterGroupId;
                    groupTransportationBenefits.FileAttachments = Session["FileAttachments"] != null ? (List<GroupFileAttachment>)Session["FileAttachments"] : new List<GroupFileAttachment>();
                    groupTransportationBenefits.GroupBenefitID = GroupBenefitID;
                    groupTransportationBenefits.IsActive = true;
                    groupTransportationBenefits.TransportationTypeName = ddlTransportationType.SelectedItem.Text;
                    groupTransportationBenefits.VendorName = ddlVendor.SelectedItem.Text;

                    if (GroupTransportationIdToUpdate > 0)
                    {
                        groupTransportationBenefits.GroupTransportationBenefitID = GroupTransportationIdToUpdate;
                        result = (int)ApiHelper.RestApiAccess.UpdateGroupTransportationBenefit(groupTransportationBenefits, groupTransportationBenefits.GroupTransportationBenefitID);
                    }
                    else
                    {
                        result = (int)ApiHelper.RestApiAccess.CreateGroupTransportationBenefit(groupTransportationBenefits);
                        groupTransportationBenefits.GroupTransportationBenefitID = result;
                    }

                    if (GroupTransportationIdToUpdate > 0)
                    {
                        GroupTransportationBenefits.Remove(GroupTransportationBenefits.Where(x => x.GroupTransportationBenefitID == GroupTransportationIdToUpdate).FirstOrDefault());
                    }
                    GroupTransportationBenefits.Insert(0, groupTransportationBenefits);
                    ResetTransportationControls();
                    lblTransportationErrorMessage.Text = GroupTransportationIdToUpdate > 0 ? Localize("TRANSPORTATION_UPDATE_SUCCESS") : Localize("TRANSPORTATION_SAVE_SUCCESS");
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Green;
                }
                BindTransportationGrid(ToDataTable(GroupTransportationBenefits));
            }
            catch (Exception ex)
            {
                ErrorModel errorModel = null;
                bool IsSucess = TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                if (IsSucess && errorModel != null)
                {
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblTransportationErrorMessage.Text = errorModel.Detail;
                }
                else
                {
                    lblTransportationErrorMessage.Text = Localize("ERROR");
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                    CommonSharedRef.LoggingManager.WriteError(ex.Message);
                }
                BindTransportationGrid(ToDataTable(GroupTransportationBenefits));
            }
        }

        #endregion

        #region Others N Shows
        private bool ValidateOtherNShowsControls()
        {
            bool result = true;
            try
            {
                if (ddlOtheLocation.SelectedValue == "-1")
                {
                    lblOthersNShowErrorMessage.Text = Localize("LOCATION_ERROR");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (ddlOtherVenue.SelectedValue == "-1")
                {
                    lblOthersNShowErrorMessage.Text = Localize("VENUE_ERROR");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (string.IsNullOrEmpty(txtEventActivities.Text))
                {
                    lblOthersNShowErrorMessage.Text = Localize("EVENT_ERROR");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }

                if (!string.IsNullOrEmpty(txtEventActivities.Text)
                    && txtEventActivities.Text.ContainsSpecificSpecialCharacters())
                {
                    lblOthersNShowErrorMessage.Text = Localize("EVENT_SPECIAL_CHARACTER_ERROR");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }


                if (string.IsNullOrEmpty(txtOtherNoOfGuests.Text))
                {
                    lblOthersNShowErrorMessage.Text = Localize("GUESTS_ERROR");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (Convert.ToInt32(txtOtherNoOfGuests.Text) == 0)
                {
                    lblOthersNShowErrorMessage.Text = Localize("GUESTS_NO_ZERO");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (string.IsNullOrEmpty(txtOtherStartDate.Text))
                {
                    lblOthersNShowErrorMessage.Text = Localize("DATE_ERROR");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }

                if (string.IsNullOrEmpty(txtOtherStartTime.Text))
                {
                    lblOthersNShowErrorMessage.Text = Localize("TIME_ERROR");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                DateTime? startDate = null;
                var group = (Group)Session["GroupInfo"];
                if (group != null)
                {
                    startDate = group.StartDate;
                }
                if (startDate != null && startDate > DateTime.Now)
                {
                    if (Convert.ToDateTime(txtOtherStartDate.Text) + DateTime.Parse(txtOtherStartTime.Text).TimeOfDay < DateTime.Now)
                    {
                        lblOthersNShowErrorMessage.Text = Localize("INVALID_DATETIME");
                        lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                        return false;
                    }
                }

                if (startDate != null && DateTime.Parse(txtOtherStartDate.Text).Date < startDate)
                {
                    lblOthersNShowErrorMessage.Text = Localize("INVALID_GROUPDATETIME");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }

                if (string.IsNullOrEmpty(txtOtherCompAmount.Text))
                {
                    lblOthersNShowErrorMessage.Text = Localize("COST_ERROR");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }

                if (string.IsNullOrEmpty(txtIOtherTotalCost.Text))
                {
                    lblOthersNShowErrorMessage.Text = Localize("TOTAL_COST_ERROR");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
            }
            catch (Exception ex)
            {
                lblOthersNShowErrorMessage.Text = Localize("ERROR");
                lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                CommonSharedRef.LoggingManager.WriteError(ex.Message);
            }
            return result;
        }
        private void ResetOtherNShowsControls(bool resetDropDownValues = true)
        {
            lblOthersNShowErrorMessage.Text = String.Empty;
            if (resetDropDownValues)
            {
                ddlOtheLocation.SelectedValue = "-1";
                ddlOtherVenue.SelectedValue = "-1";
            }
            txtOtherStartDate.Text = string.Empty;
            txtOtherStartTime.Text = string.Empty;
            txtOtherNotes.Text = string.Empty;
            txtOtherNoOfGuests.Text = string.Empty;
            txtOtherCompAmount.Text = string.Empty;
            txtIOtherTotalCost.Text = string.Empty;
            txtEventActivities.Text = string.Empty;
            GroupOtherBenefitIdToUpdate = 0;
            ResetFileAttachmentViewState();
            SetAttachmentButtonText();
        }
        private void BindOtherNShowControls(int masterGroupId, int benefitId)
        {
            List<GroupMasterConfigurationDetail> locations = null;
            List<GroupMasterConfigurationDetail> venues = null;
            if (GroupMasterConfigurationCollection == null || GroupMasterConfigurationCollection.Count == 0)
            {
                List<GroupMasterConfiguration> groupMasterConfigurations = ApiHelper.RestApiAccess.GetGroupMasterConfigurationOptions();
                GroupMasterConfigurationCollection = groupMasterConfigurations;
            }

            var venueOptions = GroupMasterConfigurationCollection.FirstOrDefault(x => x.ConfigName.Equals("Venue", StringComparison.InvariantCultureIgnoreCase));
            if (venueOptions != null)
            {
                venues = ApiHelper.RestApiAccess.GetMasterConfigurationOptionDetailsbyOptionId(venueOptions.MasterConfigID);
                venues = venues?.Where(x => x.Active == true).ToList();
                UIUtility.BindDropDown(ddlOtherVenue, venues, "OptionName", "MasterConfigDetailID");
            }

            var locationOptions = GroupMasterConfigurationCollection.FirstOrDefault(x => x.ConfigName.Equals("Location", StringComparison.InvariantCultureIgnoreCase));
            if (locationOptions != null)
            {
                locations = ApiHelper.RestApiAccess.GetMasterConfigurationOptionDetailsbyOptionId(locationOptions.MasterConfigID);
                locations = locations?.Where(x => x.Active == true).ToList();
                UIUtility.BindDropDown(ddlOtheLocation, locations, "OptionName", "MasterConfigDetailID");
            }
            GroupOtherBenefits = ApiHelper.RestApiAccess.GetGroupOtherBenefits(masterGroupId, benefitId);
            foreach (var group in GroupOtherBenefits)
            {
                group.GroupMasterID = masterGroupId;
                group.BenefitID = SelectedBenefitId;
                group.VenueName = venues?.FirstOrDefault(x => x.MasterConfigDetailID == group.VenueID)?.OptionName;
                group.LocationName = locations?.FirstOrDefault(x => x.MasterConfigDetailID == group.LocationID)?.OptionName;
            }
            BindOtherNShowsGrid(ToDataTable(GroupOtherBenefits != null && GroupOtherBenefits.Any() ? GroupOtherBenefits : new List<GroupOtherBenefits>()));

        }
        private void BindOtherNShowsGrid(DataTable dt)
        {
            OtherNShowsGrid.ActionText = Localize("DELETE");
            OtherNShowsGrid.DataSource = null;
            OtherNShowsGrid.DataSource = dt;
            OtherNShowsGrid.DataKeyNames = new string[] { "GroupOtherConfigurableBenefitID" };
            OtherNShowsGrid.DataBind();
        }
        protected void btnCancelOther_Click(object sender, EventArgs e)
        {
            ResetOtherNShowsControls();
            BindOtherNShowsGrid(ToDataTable(GroupOtherBenefits));
        }
        protected void btnSaveOther_Click(object sender, EventArgs e)
        {
            int result = -1;
            int masterGroupId = 0;
            var group = (Group)Session["GroupInfo"];
            if (group != null)
            {
                masterGroupId = group.GroupMasterID;
            }
            bool isValidated = ValidateOtherNShowsControls();

            try
            {
                if (isValidated)
                {
                    if (GroupBenefitID == 0)
                    {
                        var otherBenefits = ApiHelper.RestApiAccess.GetGroupOtherBenefits(masterGroupId, SelectedBenefitId);
                        if (otherBenefits != null && otherBenefits.Any() == true)
                        {
                            GroupBenefitID = otherBenefits.FirstOrDefault().GroupBenefitID;
                        }
                    }
                    GroupOtherBenefits groupOtherBenefits = new GroupOtherBenefits();
                    groupOtherBenefits.EventActivityName = txtEventActivities.Text;
                    groupOtherBenefits.BenefitID = SelectedBenefitId;
                    groupOtherBenefits.VenueID = Convert.ToInt16(ddlOtherVenue.SelectedValue);
                    groupOtherBenefits.NumberOfUnits = txtOtherNoOfGuests.Text != String.Empty ? Convert.ToInt32(txtOtherNoOfGuests.Text) : 0;
                    groupOtherBenefits.Notes = txtOtherNotes.Text;
                    groupOtherBenefits.BenefitDateTime = Convert.ToDateTime(txtOtherStartDate.Text) + DateTime.Parse(txtOtherStartTime.Text).TimeOfDay;
                    groupOtherBenefits.BenefitAmount = string.IsNullOrEmpty(txtOtherCompAmount.Text) ? 0 : Convert.ToDecimal(txtOtherCompAmount.Text);
                    groupOtherBenefits.TotalCost = string.IsNullOrEmpty(txtIOtherTotalCost.Text) ? 0 : Convert.ToDecimal(txtIOtherTotalCost.Text);
                    groupOtherBenefits.LocationID = Convert.ToInt16(ddlOtheLocation.SelectedValue);
                    groupOtherBenefits.LocationName = ddlOtheLocation.SelectedItem.Text;
                    groupOtherBenefits.Active = true;
                    groupOtherBenefits.VenueName = ddlOtherVenue.SelectedItem.Text;
                    groupOtherBenefits.GroupMasterID = masterGroupId;
                    groupOtherBenefits.FileAttachments = Session["FileAttachments"] != null ? (List<GroupFileAttachment>)Session["FileAttachments"] : new List<GroupFileAttachment>();
                    groupOtherBenefits.GroupBenefitID = GroupBenefitID;
                    if (GroupOtherBenefitIdToUpdate > 0)
                    {
                        groupOtherBenefits.GroupOtherConfigurableBenefitID = GroupOtherBenefitIdToUpdate;
                        result = (int)ApiHelper.RestApiAccess.UpdateGroupOtherBenefit(groupOtherBenefits, groupOtherBenefits.GroupOtherConfigurableBenefitID);
                    }
                    else
                    {
                        result = (int)ApiHelper.RestApiAccess.CreateGroupOtherBenefit(groupOtherBenefits);
                        groupOtherBenefits.GroupOtherConfigurableBenefitID = result;
                    }

                    if (GroupOtherBenefitIdToUpdate > 0)
                    {
                        GroupOtherBenefits.Remove(GroupOtherBenefits.Where(x => x.GroupOtherConfigurableBenefitID == GroupOtherBenefitIdToUpdate).FirstOrDefault());
                    }
                    GroupOtherBenefits.Insert(0, groupOtherBenefits);
                    ResetOtherNShowsControls();
                    lblOthersNShowErrorMessage.Text = GroupOtherBenefitIdToUpdate > 0 ? Localize("BENEFITS_UPDATE_SUCCESS") : Localize("BENEFITS_SAVE_SUCCESS");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Green;
                }
                BindOtherNShowsGrid(ToDataTable(GroupOtherBenefits));
            }
            catch (Exception ex)
            {
                ErrorModel errorModel = null;
                bool IsSucess = TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                if (IsSucess && errorModel != null)
                {
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblOthersNShowErrorMessage.Text = errorModel.Detail;
                }
                else
                {
                    lblOthersNShowErrorMessage.Text = Localize("ERROR");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    CommonSharedRef.LoggingManager.WriteError(ex.Message);
                }
                BindOtherNShowsGrid(ToDataTable(GroupOtherBenefits));
            }
        }
        protected void OtherNShowsGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BindOtherNShowsGrid(ToDataTable(GroupOtherBenefits));
        }
        protected void OtherNShowsGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)OtherBenefitsRowIndex.GroupBenefitID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.GroupMasterID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.VenueID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.Active].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.LocationID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.BenefitID].Visible = false;

                e.Row.Cells[(int)OtherBenefitsRowIndex.GroupOtherConfigurableBenefitID].Visible = false;
                if (DateTime.Now > GroupStartDate)
                {
                    e.Row.Cells[(int)OtherBenefitsRowIndex.Action].Visible = false;
                }
                e.Row.Cells[(int)OtherBenefitsRowIndex.EventActivityName].Text = Localize("EVENTACTIVITY");
                e.Row.Cells[(int)OtherBenefitsRowIndex.LocationName].Text = Localize("LOCATION");
                e.Row.Cells[(int)OtherBenefitsRowIndex.VenueName].Text = Localize("VENUE");
                e.Row.Cells[(int)OtherBenefitsRowIndex.NumberOfUnits].Text = Localize("GUESTS");
                e.Row.Cells[(int)OtherBenefitsRowIndex.BenefitAmount].Text = Localize("COMPAMOUNT");
                e.Row.Cells[(int)OtherBenefitsRowIndex.TotalCost].Text = Localize("TOTALCOST");
                e.Row.Cells[(int)OtherBenefitsRowIndex.BenefitDateTime].Text = Localize("DATE_TIME");
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[(int)OtherBenefitsRowIndex.GroupBenefitID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.GroupMasterID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.VenueID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.BenefitID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.LocationID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.Active].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.GroupOtherConfigurableBenefitID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.NumberOfUnits].Text = Localize("TOTAL");
                e.Row.Cells[(int)OtherBenefitsRowIndex.NumberOfUnits].Font.Bold = true;
                e.Row.Cells[(int)OtherBenefitsRowIndex.TotalCost].Text = "$" + TotalCost.ToString();
                e.Row.Cells[(int)OtherBenefitsRowIndex.TotalCost].Font.Bold = true;
                e.Row.Cells[(int)OtherBenefitsRowIndex.BenefitAmount].Text = "$" + CompCost.ToString();
                e.Row.Cells[(int)OtherBenefitsRowIndex.BenefitAmount].Font.Bold = true;
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[(int)OtherBenefitsRowIndex.GroupBenefitID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.GroupMasterID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.VenueID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.BenefitID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.LocationID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.Active].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.GroupOtherConfigurableBenefitID].Visible = false;
                e.Row.Cells[(int)OtherBenefitsRowIndex.EventActivityName].ToolTip = e.Row.Cells[(int)OtherBenefitsRowIndex.EventActivityName].Text;
                e.Row.Cells[(int)OtherBenefitsRowIndex.EventActivityName].Text = e.Row.Cells[(int)OtherBenefitsRowIndex.EventActivityName].Text.Length > 20 ? e.Row.Cells[(int)OtherBenefitsRowIndex.EventActivityName].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)OtherBenefitsRowIndex.EventActivityName].Text;
                e.Row.Cells[(int)OtherBenefitsRowIndex.LocationName].Text = e.Row.Cells[(int)OtherBenefitsRowIndex.LocationName].Text.Length > 20 ? e.Row.Cells[(int)OtherBenefitsRowIndex.LocationName].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)OtherBenefitsRowIndex.LocationName].Text;
                e.Row.Cells[(int)OtherBenefitsRowIndex.VenueName].ToolTip = e.Row.Cells[(int)OtherBenefitsRowIndex.VenueName].Text;
                e.Row.Cells[(int)OtherBenefitsRowIndex.Notes].ToolTip = e.Row.Cells[(int)RowIndex.Notes].Text;
                e.Row.Cells[(int)OtherBenefitsRowIndex.Notes].Text = e.Row.Cells[(int)RowIndex.Notes].Text.Length > 20 ? e.Row.Cells[(int)OtherBenefitsRowIndex.Notes].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)OtherBenefitsRowIndex.Notes].Text;
                TotalCost += Convert.ToDecimal(e.Row.Cells[(int)OtherBenefitsRowIndex.TotalCost].Text);
                CompCost += Convert.ToDecimal(e.Row.Cells[(int)OtherBenefitsRowIndex.BenefitAmount].Text);
            }
        }
        protected void OtherNShowsGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            var gridView = (GridView)sender;
            var row = gridView.SelectedRow;
            var rowIndex = gridView.SelectedIndex;
            hdnRowIndex.Value = rowIndex.ToString();
            if (GridRowIndex != rowIndex)
            {
                Session[FILE_ATTACHMENTS] = null;
            }
            GridRowIndex = rowIndex;
            ddlOtheLocation.SelectedValue = GroupOtherBenefits != null && GroupOtherBenefits.Any() ? GroupOtherBenefits.Where(x => x.LocationID.ToString() == row.Cells[(int)OtherBenefitsRowIndex.LocationID].Text)?.FirstOrDefault().LocationID.ToString() : "1";
            ddlOtherVenue.SelectedValue = GroupOtherBenefits != null && GroupOtherBenefits.Any() ? GroupOtherBenefits.Where(x => x.VenueID.ToString() == row.Cells[(int)OtherBenefitsRowIndex.VenueID].Text)?.FirstOrDefault().VenueID.ToString() : "1";
            txtOtherNoOfGuests.Text = row.Cells[(int)OtherBenefitsRowIndex.NumberOfUnits].Text == "&nbsp;" ? String.Empty : row.Cells[(int)OtherBenefitsRowIndex.NumberOfUnits].Text;
            txtIOtherTotalCost.Text = row.Cells[(int)OtherBenefitsRowIndex.TotalCost].Text == "&nbsp;" ? String.Empty : row.Cells[(int)OtherBenefitsRowIndex.TotalCost].Text;
            txtOtherStartDate.Text = row.Cells[(int)OtherBenefitsRowIndex.BenefitDateTime].Text == "&nbsp;" ? String.Empty : Convert.ToDateTime(row.Cells[(int)OtherBenefitsRowIndex.BenefitDateTime].Text).Date.ToShortDateString();
            txtOtherStartTime.Text = row.Cells[(int)OtherBenefitsRowIndex.BenefitDateTime].Text == "&nbsp;" ? String.Empty : Convert.ToDateTime(row.Cells[(int)OtherBenefitsRowIndex.BenefitDateTime].Text).TimeOfDay.ToString();
            txtOtherNotes.Text = row.Cells[(int)OtherBenefitsRowIndex.Notes].Text == "&nbsp;" ? String.Empty : row.Cells[(int)OtherBenefitsRowIndex.Notes].ToolTip;
            txtEventActivities.Text = row.Cells[(int)OtherBenefitsRowIndex.EventActivityName].ToolTip == "&nbsp;" ? String.Empty : row.Cells[(int)OtherBenefitsRowIndex.EventActivityName].ToolTip;
            txtOtherCompAmount.Text = row.Cells[(int)OtherBenefitsRowIndex.BenefitAmount].Text == "&nbsp;" ? String.Empty : row.Cells[(int)OtherBenefitsRowIndex.BenefitAmount].Text;
            GroupOtherBenefitIdToUpdate = Convert.ToInt32(row.Cells[(int)OtherBenefitsRowIndex.GroupOtherConfigurableBenefitID].Text);
            GroupBenefitID = Convert.ToInt16(row.Cells[(int)OtherBenefitsRowIndex.GroupBenefitID].Text);
            var groupOtherBenefits = (GroupOtherBenefits)GroupOtherBenefits.Where(x => x.GroupOtherConfigurableBenefitID == GroupOtherBenefitIdToUpdate).FirstOrDefault();
            if (groupOtherBenefits != null && groupOtherBenefits.FileAttachments != null && !groupOtherBenefits.FileAttachments.Any(x => x.FileID == null))
            {
                Session[FILE_ATTACHMENTS] = groupOtherBenefits.FileAttachments;
            }
            else
            {
                Session[FILE_ATTACHMENTS] = GetGroupFileAttachments(GroupBenefitID, GroupOtherBenefitIdToUpdate);
            }
            SetAttachmentButtonText();
            BindOtherNShowsGrid(ToDataTable(GroupOtherBenefits));

        }
        protected void OtherNShowsGrid_Deleting(object sender, EventArgs e)
        {
            DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
            HiddenField hdnRowIndex = (HiddenField)data.FindControl("hdnRowIndex");
            int.TryParse(hdnRowIndex.Value, out int rowIndex);
            if (GroupOtherBenefits?.Any() == true)
            {
                var deletedGroupOtherBenefit = GroupOtherBenefits[rowIndex - 1];
                GroupOtherBenefits.RemoveAt(rowIndex - 1);

                //Put the data
                deletedGroupOtherBenefit.Active = false;
                long result = ApiHelper.RestApiAccess.UpdateGroupOtherBenefit(deletedGroupOtherBenefit, deletedGroupOtherBenefit.GroupOtherConfigurableBenefitID);
                if (result > 0)
                {
                    lblOthersNShowErrorMessage.Text = Localize("REMOVE_SUCCESS");
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Green;
                    BindOtherNShowsGrid(ToDataTable(GroupOtherBenefits));
                }
            }
        }

        #endregion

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
                            if (errorModelInstance != null && (Convert.ToInt32(errorModelInstance.ErrorCode) == (int)ErrorMessageEnum.POCAlreadyExist
                                || Convert.ToInt32(errorModelInstance.ErrorCode) == (int)ErrorMessageEnum.GroupAttachmentMaxCount))
                            {
                                errorModel = errorModelInstance;
                                ParseSucess = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonSharedRef.LoggingManager.WriteError(ex);
            }
            return ParseSucess;
        }

        protected void ddlRewards_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlRewards.SelectedValue == "-1")
                btnRewardsMatrix.Enabled = false;
            else if (AddBenefitPermission)
                btnRewardsMatrix.Enabled = true;
        }

        protected void btnSaveRewardMatrix_Click(object sender, EventArgs e)
        {

            GroupRewardMatrixMerge groupRewardMatrixMerge = new GroupRewardMatrixMerge();
            groupRewardMatrixMerge.GroupMasterID = group.GroupMasterID;
            groupRewardMatrixMerge.BenefitID = Benefits.FirstOrDefault(x => x.BenefitName.Equals(FixedBenefits.Rewards.GetDisplayName(), StringComparison.OrdinalIgnoreCase)).BenefitID;
            groupRewardMatrixMerge.GroupBenefitID = RewardMatrixGroupBenefitID == 0 ? (int?)null : RewardMatrixGroupBenefitID;
            groupRewardMatrixMerge.BenefitDateTime = DateTimeOffset.Now;

            List<GroupRewardMatrix> groupRewardMatrix = new List<GroupRewardMatrix>();

            foreach (RepeaterItem ri in rptRewardMatrix.Items)
            {
                TextBox MultiPlierData = (TextBox)ri.FindControl("txtMultiPlier");
                DropDownList EarningSourceList = (DropDownList)ri.FindControl("ddlEarningSourceList");
                CheckBox IsActive = (CheckBox)ri.FindControl("chkIsActive");
                HiddenField GRMatrixId = (HiddenField)ri.FindControl("hdnGRMatrixId");

                int selectedEarningSourceCombo = -1;

                if (!string.IsNullOrEmpty(EarningSourceList.SelectedValue))
                    selectedEarningSourceCombo = Convert.ToInt32(EarningSourceList.SelectedValue);

                groupRewardMatrix.Add(new GroupRewardMatrix
                {
                    GroupRewardEarningSourceID = selectedEarningSourceCombo,
                    Multiplier = string.IsNullOrEmpty(MultiPlierData.Text) ? (decimal?)null : Convert.ToDecimal(MultiPlierData.Text),
                    Active = Convert.ToBoolean(IsActive.Checked),
                    GroupRewardMatrixID = string.IsNullOrEmpty(GRMatrixId.Value) ? (int?)null : Convert.ToInt32(GRMatrixId.Value)

                });
            }
            groupRewardMatrixMerge.RewardMatrix = groupRewardMatrix;
            var result = (int)ApiHelper.RestApiAccess.CreateRewardMatrixByGroupBenefitID(groupRewardMatrixMerge);
            ViewState["RewardMatrixConfigurationList"] = ViewState["GroupRewardMatrixList"] = null;
            LblRewardMatrixStatus.CssClass = LblRewardMatrixStatus.CssClass.Replace("btn-circle btn-sm bg-danger ml-3", "btn-circle btn-sm bg-green ml-3");
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp(); RemoveMatrixModelPopupDiv();", true);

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

        #region Bucket Awards Add/Remove
        public void btnAddAward_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["GroupInfo"] != null)
                {
                    group = (Group)Session["GroupInfo"];
                    DATE_FORMAT = DateTimeFormats.MM_dd_yyyy;

                    uc_AdvanceAwardSearch.DisableStartDate = uc_AdvanceAwardSearch.DisableEndDate = true;
                    uc_AdvanceAwardSearch.StartDate = group.StartDate.Value.ToString(DATE_FORMAT);
                    uc_AdvanceAwardSearch.EndDate = group.EndDate.Value.ToString(DATE_FORMAT);
                    uc_AdvanceAwardSearch.FilteredProperties = group.GroupProperties;
                    uc_AdvanceAwardSearch.btnAwardSearchResult_Click(null, null);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "AwardSearchPopUp", "AwardSearchPopUp('" + Localize("AWARD_SEARCH") + "');", true);
                    updPnlAwardSearch.Update();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void uc_CustomDataListAward_Deleting(object sender, EventArgs e)
        {
            try
            {
                DataListItem data = (DataListItem)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnDataKeyValue = (HiddenField)data.FindControl("hdnDataKeyValue");
                long.TryParse(hdnDataKeyValue.Value, out long awardId);
                var selectedAwards = uc_AdvanceAwardSearch.SelectedAwards;
                if (selectedAwards?.Any() == true)
                {
                    selectedAwards.Remove(selectedAwards.Find(x => x.AwardId == awardId));
                }
                BindSelectedAwards(ToDataTable(selectedAwards?.OrderBy(x => x.AwardName).ToList()));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnSelectAwardSearch_Click(object sender, EventArgs e)
        {
            if (uc_AdvanceAwardSearch.SelectedAwards != null)
            {
                SelectedBenefitAwards = uc_AdvanceAwardSearch.SelectedAwards;
                BindSelectedAwards(ToDataTable(uc_AdvanceAwardSearch.SelectedAwards?.OrderBy(x => x.AwardName).ToList()));
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAdvanceAwardSearchPopup');", true);
        }

        protected void btnCancelAwardSearch_Click(object sender, EventArgs e)
        {
            if (uc_AdvanceAwardSearch.SelectedAwards != null)
            {
                uc_AdvanceAwardSearch.SelectedAwards = SelectedBenefitAwards;
                BindSelectedAwards(ToDataTable(uc_AdvanceAwardSearch.SelectedAwards?.OrderBy(x => x.AwardName).ToList()));
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAdvanceAwardSearchPopup');", true);
        }

        private void BindSelectedAwards(DataTable data)
        {
            uc_CustomDataListAward.DataSource = data;
            uc_CustomDataListAward.DataKeyName = "AwardId";
            uc_CustomDataListAward.DisplayFieldName = "AwardName";
            uc_CustomDataListAward.DataBind();
        }
        #endregion

        #region Bucket Offers Add/Remove
        public void btnAddOffer_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["GroupInfo"] != null)
                {
                    group = (Group)Session["GroupInfo"];
                    DATE_FORMAT = DateTimeFormats.MM_dd_yyyy;

                    uc_AdvanceOfferSearch.DisableStartDate = uc_AdvanceOfferSearch.DisableEndDate = true;
                    uc_AdvanceOfferSearch.StartDate = group.StartDate.Value.ToString(DATE_FORMAT);
                    uc_AdvanceOfferSearch.EndDate = group.EndDate.Value.ToString(DATE_FORMAT);
                    uc_AdvanceOfferSearch.FilteredProperties = group.GroupProperties;
                    if (uc_AdvanceOfferSearch.SelectedOffers != null && uc_AdvanceOfferSearch.SelectedOffers.Count > 0)
                    {
                        uc_AdvanceOfferSearch.SelectedOfferIds = string.Join(",", uc_AdvanceOfferSearch.SelectedOffers.Select(x => x.OfferMasterId));
                    }
                    uc_AdvanceOfferSearch.btnSearchResult_Click(null, null);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "OfferSearchPopUp", "OfferSearchPopUp('" + Localize("OFFER_SEARCH") + "');", true);
                    updPnlOfferSearch.Update();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void uc_CustomDataListOffer_Deleting(object sender, EventArgs e)
        {
            try
            {
                DataListItem data = (DataListItem)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnDataKeyValue = (HiddenField)data.FindControl("hdnDataKeyValue");
                long.TryParse(hdnDataKeyValue.Value, out long offerId);
                var selectedOffers = uc_AdvanceOfferSearch.SelectedOffers;
                if (selectedOffers?.Any() == true)
                {
                    selectedOffers.Remove(selectedOffers.Find(x => x.OfferMasterId == offerId));
                }
                BindSelectedOffers(ToDataTable(selectedOffers?.OrderBy(x => x.OfferName).ToList()));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }


        protected void btnSelectOfferSearch_Click(object sender, EventArgs e)
        {
            if (uc_AdvanceOfferSearch.SelectedOffers != null)
            {
                SelectedBenefitOffers = uc_AdvanceOfferSearch.SelectedOffers;
                BindSelectedOffers(ToDataTable(uc_AdvanceOfferSearch.SelectedOffers?.OrderBy(x => x.OfferName).ToList()));
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAdvanceOfferSearchPopup');", true);
        }

        protected void btnCancelOfferSearch_Click(object sender, EventArgs e)
        {
            if (uc_AdvanceOfferSearch.SelectedOffers != null)
            {
                uc_AdvanceOfferSearch.SelectedOffers = SelectedBenefitOffers;
                BindSelectedOffers(ToDataTable(uc_AdvanceOfferSearch.SelectedOffers?.OrderBy(x => x.OfferName).ToList()));
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAdvanceOfferSearchPopup');", true);
        }

        private void BindSelectedOffers(DataTable data)
        {
            uc_CustomDataListOffer.DataSource = data;
            uc_CustomDataListOffer.DataKeyName = "OfferMasterId";
            uc_CustomDataListOffer.DisplayFieldName = "OfferName";
            uc_CustomDataListOffer.DataBind();
        }
        #endregion

        #region Group Attachment

        protected void btnAttachmentCatering_Click(object sender, EventArgs e)
        {
            if (ValidateCateringControls())
            {
                ResetGroupAttachmentControl();
                List<GroupFileAttachment> groupFileAttachments = new List<GroupFileAttachment>();
                if (Session[FILE_ATTACHMENTS] != null && ((List<GroupFileAttachment>)Session[FILE_ATTACHMENTS]).Count > 0)
                {
                    groupFileAttachments = (List<GroupFileAttachment>)Session[FILE_ATTACHMENTS];
                }
                else
                {
                    groupFileAttachments = GetGroupFileAttachments(GroupBenefitID, GroupCateringIdToUpdate);
                }
                Session[FILE_ATTACHMENTS] = groupFileAttachments;
                GroupAttachmentGridviewBinding(groupFileAttachments);
                upAttachement.Update();
                GetPopUpAfterpostBack(CommandArgumentsId);
                if (GridRowIndex != -1)
                {
                    CateringTypesGrid.SetSelectedIndex(GridRowIndex);
                    BindCateringGrid(ToDataTable(GroupCateringBenefits));
                }
                else
                {
                    BindCateringGrid(ToDataTable(GroupCateringBenefits));
                }
                ShowAttachmentPopup(ADD_ATTACHMENT);
            }
            else
            {
                BindCateringGrid(ToDataTable(GroupCateringBenefits));
            }
        }

        protected void btnAttachmentTransportation_Click(object sender, EventArgs e)
        {
            if (ValidateTransportationControls())
            {
                ResetGroupAttachmentControl();
                List<GroupFileAttachment> groupFileAttachmentsTrans = new List<GroupFileAttachment>();
                if (Session[FILE_ATTACHMENTS] != null && ((List<GroupFileAttachment>)Session[FILE_ATTACHMENTS]).Count > 0)
                {
                    groupFileAttachmentsTrans = (List<GroupFileAttachment>)Session[FILE_ATTACHMENTS];
                }
                else
                {
                    groupFileAttachmentsTrans = GetGroupFileAttachments(GroupBenefitID, GroupTransportationIdToUpdate);
                }
                Session[FILE_ATTACHMENTS] = groupFileAttachmentsTrans;
                GroupAttachmentGridviewBinding(groupFileAttachmentsTrans);
                upAttachement.Update();
                GetPopUpAfterpostBack(CommandArgumentsId);
                if (GridRowIndex != -1)
                {
                    uc_TransportationTypesGrid.SetSelectedIndex(GridRowIndex);
                    BindTransportationGrid(ToDataTable(GroupTransportationBenefits));
                }
                else
                {
                    BindTransportationGrid(ToDataTable(GroupTransportationBenefits));
                }
                ShowAttachmentPopup(ADD_ATTACHMENT);
            }
            else
            {
                BindTransportationGrid(ToDataTable(GroupTransportationBenefits));
            }
        }

        protected void btnAttachmentOther_Click(object sender, EventArgs e)
        {
            if (ValidateOtherNShowsControls())
            {
                ResetGroupAttachmentControl();
                List<GroupFileAttachment> groupFileAttachmentsOther = new List<GroupFileAttachment>();
                if (Session[FILE_ATTACHMENTS] != null && ((List<GroupFileAttachment>)Session[FILE_ATTACHMENTS]).Count > 0)
                {
                    groupFileAttachmentsOther = (List<GroupFileAttachment>)Session[FILE_ATTACHMENTS];
                }
                else
                {
                    groupFileAttachmentsOther = GetGroupFileAttachments(GroupBenefitID, GroupOtherBenefitIdToUpdate);
                }
                Session[FILE_ATTACHMENTS] = groupFileAttachmentsOther;
                GroupAttachmentGridviewBinding(groupFileAttachmentsOther);
                upAttachement.Update();
                GetPopUpAfterpostBack(CommandArgumentsId);
                if (GridRowIndex != -1)
                {
                    OtherNShowsGrid.SetSelectedIndex(GridRowIndex);
                    BindOtherNShowsGrid(ToDataTable(GroupOtherBenefits));
                }
                else
                {
                    BindOtherNShowsGrid(ToDataTable(GroupOtherBenefits));
                }
                ShowAttachmentPopup(ADD_ATTACHMENT);
            }
            else
            {
                BindOtherNShowsGrid(ToDataTable(GroupOtherBenefits));
            }
        }

        protected void btnAddAttachment_Click(object sender, EventArgs e)
        {
            bool SucessUpload = false;
            try
            {
                if (ValidateFileExtension())
                {
                    List<GroupFileAttachment> groupFileAttachments = new List<GroupFileAttachment>();
                    if (Session[FILE_ATTACHMENTS] != null && ((List<GroupFileAttachment>)Session[FILE_ATTACHMENTS]).Any())
                    {
                        groupFileAttachments.AddRange((List<GroupFileAttachment>)Session[FILE_ATTACHMENTS]);
                    }
                    if (flUpload.HasFiles)
                    {
                        foreach (HttpPostedFile uploadedFile in flUpload.PostedFiles)
                        {
                            GroupFileAttachment groupFileAttachment = new GroupFileAttachment();
                            groupFileAttachment.FileName = uploadedFile.FileName;
                            groupFileAttachment.FileDescription = txtComment.Text.Trim();
                            groupFileAttachment.FileBinary = GetFileByteData(uploadedFile);
                            string objImageExt = System.IO.Path.GetExtension(uploadedFile.FileName).ToUpper();
                            groupFileAttachment.FileExtension = objImageExt.Replace(".", "");
                            groupFileAttachments.Add(groupFileAttachment);
                        }
                    }

                    txtComment.Text = string.Empty;
                    Session[FILE_ATTACHMENTS] = groupFileAttachments;
                    GroupAttachmentGridviewBinding(groupFileAttachments);
                    SucessUpload = true;
                }
            }
            catch (Exception ex)
            {
                ShowMessage(false, Globalize("GenericError"));
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                GetPopUpAfterpostBack(CommandArgumentsId);
                SetUnsavedChangesMessage();
                gvGroupAttachement_SelectedIndexChanged(null, null);
                if (GridRowIndex != -1)
                {
                    if (CommandArgumentsId == CATERING_BENEFIT_ID)
                    {
                        CateringTypesGrid.SetSelectedIndex(GridRowIndex);
                        BindCateringGrid(ToDataTable(GroupCateringBenefits));
                    }
                    else if (CommandArgumentsId == TRANSPORTATION_BENEFIT_ID)
                    {
                        uc_TransportationTypesGrid.SetSelectedIndex(GridRowIndex);
                        BindTransportationGrid(ToDataTable(GroupTransportationBenefits));
                    }
                    else
                    {
                        OtherNShowsGrid.SetSelectedIndex(GridRowIndex);
                        BindOtherNShowsGrid(ToDataTable(GroupOtherBenefits));
                    }
                }
                else
                {
                    if (CommandArgumentsId == CATERING_BENEFIT_ID)
                    {
                        BindCateringGrid(ToDataTable(GroupCateringBenefits));
                    }
                    else if (CommandArgumentsId == TRANSPORTATION_BENEFIT_ID)
                    {
                        BindTransportationGrid(ToDataTable(GroupTransportationBenefits));
                    }
                    else
                    {
                        BindOtherNShowsGrid(ToDataTable(GroupOtherBenefits));
                    }
                }
                if (!SucessUpload)
                {
                    ShowAttachmentPopup(ADD_ATTACHMENT);
                }
                else
                {
                    SetAttachmentButtonText();
                }
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvGroupAttachement, "Select$" + e.Row.RowIndex);

                e.Row.Cells[1].ToolTip = e.Row.Cells[1].Text;
                e.Row.Cells[1].Text = e.Row.Cells[1].Text.Length > 40 ? e.Row.Cells[1].Text.Substring(0, 40) + "..." : e.Row.Cells[1].Text;

                e.Row.Cells[2].Text = e.Row.Cells[2].Text == "&nbsp;" ? String.Empty : e.Row.Cells[2].Text;
                e.Row.Cells[2].ToolTip = e.Row.Cells[2].Text;
                e.Row.Cells[2].Text = e.Row.Cells[2].Text.Length > 20 ? e.Row.Cells[2].Text.Substring(0, 20) + "..." : e.Row.Cells[2].Text;

                LinkButton btDownload = (LinkButton)e.Row.FindControl("btnDownload");
                btDownload.Visible = true;
                if (btDownload != null && btDownload.Visible)
                    ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(btDownload);

                if (e.Row.RowIndex == -1)
                {
                    return;
                }
            }
        }

        protected void btnDeleteAttachment_Click(object sender, EventArgs e)
        {
            try
            {
                DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnRowIndex = (HiddenField)data.FindControl("hdnRowIndexdel");
                int.TryParse(hdnRowIndex.Value, out int rowIndex);

                var groupFileAttachments = (List<GroupFileAttachment>)Session[FILE_ATTACHMENTS];
                var selectedAttachmentToDelete = groupFileAttachments[rowIndex - 1];
                bool result = false;
                if (selectedAttachmentToDelete.FileID > 0)
                {
                    result = ApiHelper.RestApiAccess.DeleteFileByFileId((int)selectedAttachmentToDelete.FileID);
                }

                if (result || selectedAttachmentToDelete.FileID == null)
                {
                    if (groupFileAttachments != null && groupFileAttachments.Any())
                    {
                        groupFileAttachments.RemoveAt(rowIndex - 1);
                    }
                    ShowMessage(true, Localize("FILE_DELETE_SUCCESSFULLY"));
                    Session[FILE_ATTACHMENTS] = groupFileAttachments;
                    GroupAttachmentGridviewBinding(groupFileAttachments);
                }
                else
                {
                    ShowMessage(false, Localize("ERROR_IN_FILE_DELETE"));
                }
            }
            catch (Exception ex)
            {
                ShowMessage(false, Globalize("GenericError"));
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                SetAttachmentButtonText();
                GetPopUpAfterpostBack(CommandArgumentsId);
                ShowAttachmentPopup(ADD_ATTACHMENT);
            }
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                var groupFileAttachments = (List<GroupFileAttachment>)Session[FILE_ATTACHMENTS];
                DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnRowIndex = (HiddenField)data.FindControl("hdnRowIndexDownload");
                int.TryParse(hdnRowIndex.Value, out int rowIndex);
                var selectedAttachmentToDownload = groupFileAttachments[rowIndex - 1];

                List<GroupFileAttachment> _groupAttachmentToDownload = new List<GroupFileAttachment>();
                if (selectedAttachmentToDownload.FileID > 0)
                {
                    int entityId = 0;
                    if (CommandArgumentsId == CATERING_BENEFIT_ID)
                    {
                        entityId = GroupCateringIdToUpdate;
                    }
                    else if (CommandArgumentsId == TRANSPORTATION_BENEFIT_ID)
                    {
                        entityId = GroupTransportationIdToUpdate;
                    }
                    else
                    {
                        entityId = GroupOtherBenefitIdToUpdate;
                    }
                    _groupAttachmentToDownload = GetGroupFileAttachments(GroupBenefitID, entityId, selectedAttachmentToDownload.FileID);

                    if (_groupAttachmentToDownload != null && _groupAttachmentToDownload.Count > 0)
                    {
                        selectedAttachmentToDownload = _groupAttachmentToDownload.FirstOrDefault();
                    }
                }

                byte[] bytes = selectedAttachmentToDownload.FileBinary;
                var fileName = selectedAttachmentToDownload.FileName;
                var contentType = MimeMapping.GetMimeMapping(fileName);

                Response.ContentType = contentType;
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);
                Response.Clear();
                Response.BinaryWrite(bytes);
            }
            catch (Exception ex)
            {
                ShowMessage(false, Globalize("GenericError"));
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                GetPopUpAfterpostBack(CommandArgumentsId);
                ShowAttachmentPopup(ADD_ATTACHMENT);
            }
        }

        private bool ValidateFileExtension()
        {
            bool isValidFile = true;
            lblErrorMessageAttachment.Text = string.Empty;

            if (!flUpload.HasFiles)
            {
                isValidFile = false;
                ShowMessage(false, Localize("PLEASE_CHOOSE_FILE"));
            }

            int TotalFileCount = gvGroupAttachement.Rows.Count + flUpload.PostedFiles.Count;
            var GroupAttachmentFileCount = this.GroupAttachmentFileCount;
            if (TotalFileCount > GroupAttachmentFileCount)
            {
                isValidFile = false;
                string msg = Localize("NUMBER_OF_FILE_ALLOWED") + GroupAttachmentFileCount.ToString();
                ShowMessage(false, msg);
            }

            if (flUpload.HasFiles)
            {
                foreach (HttpPostedFile uploadedFile in flUpload.PostedFiles)
                {
                    if (uploadedFile.ContentLength > GroupAttachmentFileSize * 1024 * 1024)
                    {
                        isValidFile = false;
                        string msg = "File size must be less than " + GroupAttachmentFileSize.ToString() + " MB";
                        ShowMessage(false, msg);
                        break;
                    }
                }
            }

            if (txtComment.Text.ContainsSpecificSpecialCharacters())
            {
                isValidFile = false;
                ShowMessage(false, Localize("COMMENT_CANNOT_CONTAIN_SPECIAL_CHARACTERS"));
            }

            return isValidFile;
        }

        private void SetUnsavedChangesMessage()
        {
            var groupFileAttachments = Session[FILE_ATTACHMENTS] != null ? ((List<GroupFileAttachment>)Session[FILE_ATTACHMENTS]) : new List<GroupFileAttachment>();
            var isAnyFileIDNull = groupFileAttachments.Any(x => x.FileID == null);
            if (isAnyFileIDNull)
            {
                if (CommandArgumentsId == CATERING_BENEFIT_ID)
                {
                    lblCateringErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblCateringErrorMessage.Text = Localize("UNSAVED_CHANGES_SAVE");
                }
                else if (CommandArgumentsId == TRANSPORTATION_BENEFIT_ID)
                {
                    lblTransportationErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblTransportationErrorMessage.Text = Localize("UNSAVED_CHANGES_SAVE");
                }
                else
                {
                    lblOthersNShowErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblOthersNShowErrorMessage.Text = Localize("UNSAVED_CHANGES_SAVE");
                }
            }
        }

        private void ShowAttachmentPopup(string key)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), key, "ShowAttachmentModal('ADD Attachment');", true);
        }

        private List<GroupFileAttachment> GetGroupFileAttachments(int groupBenefitId, int entityId, long? fileId = null)
        {
            List<GroupFileAttachment> groupAttachments = new List<GroupFileAttachment>();
            try
            {
                if (groupBenefitId > 0 && entityId > 0)
                {
                    var groupAttachmentslist = ApiHelper.RestApiAccess.GetGroupFileAttachments(groupBenefitId, entityId, fileId);
                    if (groupAttachmentslist != null && groupAttachmentslist.Any())
                    {
                        groupAttachments = groupAttachmentslist.ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return groupAttachments;
        }

        private void GroupAttachmentGridviewBinding(List<GroupFileAttachment> groupFileAttachments)
        {
            gvGroupAttachement.DataSource = groupFileAttachments;
            gvGroupAttachement.DataBind();
        }

        private void ResetGroupAttachmentControl()
        {
            lblErrorMessageAttachment.Text = string.Empty;
            txtComment.Text = string.Empty;
        }

        private void ShowMessage(bool isSuccess, string msg)
        {
            lblErrorMessageAttachment.Text = string.Empty;
            lblErrorMessageAttachment.Text = msg;
            lblErrorMessageAttachment.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private byte[] GetFileByteData(HttpPostedFile inputFile)
        {
            byte[] fileData = null;
            using (var binaryReader = new BinaryReader(inputFile.InputStream))
            {
                fileData = binaryReader.ReadBytes(inputFile.ContentLength);
            }
            return fileData;
        }

        protected void gvGroupAttachement_SelectedIndexChanged(object sender, EventArgs e)
        {
            GroupAttachmentGridviewBinding((List<GroupFileAttachment>)Session[FILE_ATTACHMENTS]);
        }

        private void ResetFileAttachmentViewState()
        {
            Session[FILE_ATTACHMENTS] = null;
            ViewState[GRID_SELECTED_ROW_INDEX] = null;
        }

        private void SetAttachmentButtonText()
        {
            var attachmentCount = Session[FILE_ATTACHMENTS] != null ? ((List<GroupFileAttachment>)Session[FILE_ATTACHMENTS]).Count : 0;
            string ButtonText = string.Empty;
            if (attachmentCount == 0)
            {
                ButtonText = Localize("ATTACHMENT");
            }
            else
            {
                ButtonText = Localize("ATTACHMENT") + WHITESPACE + "(" + attachmentCount.ToString() + ")";
            }

            switch (CommandArgumentsId)
            {
                case CATERING_BENEFIT_ID:
                    btnAttachment.Text = ButtonText;
                    upAttachmentCatering.UpdateMode = UpdatePanelUpdateMode.Conditional;
                    upAttachmentCatering.Update();
                    break;
                case TRANSPORTATION_BENEFIT_ID:
                    btnAttachmentTransportation.Text = ButtonText;
                    upAttachmentTransportation.UpdateMode = UpdatePanelUpdateMode.Conditional;
                    upAttachmentTransportation.Update();
                    break;
                default:
                    if (!string.IsNullOrEmpty(CommandArgumentsId))
                    {
                        btnAttachmentOther.Text = ButtonText;
                        upOtherAttachment.UpdateMode = UpdatePanelUpdateMode.Conditional;
                        upOtherAttachment.Update();
                        break;
                    }
                    break;
            }
        }

        protected void gvGroupAttachement_PageIndexChanging1(object sender, GridViewPageEventArgs e)
        {
            gvGroupAttachement.PageIndex = e.NewPageIndex;
            GroupAttachmentGridviewBinding((List<GroupFileAttachment>)Session[FILE_ATTACHMENTS]);
        }

        #endregion                

        private bool ValidateEventBlockControls()
        {
            if (ddlEvent.SelectedValue == "-1")
            {
                lblEventBlockError.Text = "Kindly select Master Event";
                lblEventBlockError.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (ddlSchedule.SelectedValue == "-1")
            {
                lblEventBlockError.Text = "Kindly select Schedule";
                lblEventBlockError.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (ddlBlock.SelectedValue == "-1")
            {
                lblEventBlockError.Text = "Kindly select Block";
                lblEventBlockError.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (EventBlockDetails?.Where(x => x.ScheduleEventName == ddlSchedule.SelectedItem.Text && x.MasterEventName == ddlEvent.SelectedItem.Text && x.ScheduleBlockName == ddlBlock.SelectedItem.Text).Count() >= 1)
            {
                lblEventBlockError.Text = "Block with similar details already exists.";
                lblEventBlockError.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return true;
        }
        protected void btnAddEventBlock_Click(object sender, EventArgs e)
        {
            if (ValidateEventBlockControls())
            {
                List<EventBlockDetailsEntity> blockDetails = new List<EventBlockDetailsEntity>();
                if (EventBlockDetails == null)
                {
                    EventBlockDetails = new List<EventBlockDetailsEntity>();
                }
                EventBlockDetails.Add(new EventBlockDetailsEntity
                {
                    EventScheduleBlockID = Convert.ToInt64(ddlBlock.SelectedValue),
                    MasterEventName = ddlEvent.SelectedItem.Text,
                    ScheduleBlockName = ddlBlock.SelectedItem.Text,
                    ScheduleEventName = ddlSchedule.SelectedItem.Text
                });
                ResetEventBlockControls();
                ToggleStatusForEventBlock();
            }
            BindEventBlockGrid(ToDataTable(EventBlockDetails, false));
        }


        private void ResetEventBlockControls()
        {
            ddlEvent.SelectedIndex = 0;
            ddlBlock.SelectedIndex = 0;
            ddlSchedule.SelectedIndex = 0;
        }
        protected void btnCancelEventBlock_Click(object sender, EventArgs e)
        {
            ResetEventBlockControls();
            BindEventBlockGrid(ToDataTable(EventBlockDetails, false));
        }

        protected void EventBlockGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BindEventBlockGrid(ToDataTable(EventBlockDetails, false));
        }

        protected void EventBlockGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)EventBlockRowIndex.BlockID].Visible = false;
                if (DateTime.Now > GroupStartDate)
                {
                    e.Row.Cells[(int)EventBlockRowIndex.Action].Visible = false;
                }
                e.Row.Cells[(int)EventBlockRowIndex.EventName].Text = "Event Name";
                e.Row.Cells[(int)EventBlockRowIndex.ScheduleName].Text = "Schedule";
                e.Row.Cells[(int)EventBlockRowIndex.BlockName].Text = "Block Name";
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[(int)EventBlockRowIndex.BlockID].Visible = false;
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[(int)EventBlockRowIndex.BlockID].Visible = false;
                e.Row.Cells[(int)EventBlockRowIndex.EventName].ToolTip = e.Row.Cells[(int)EventBlockRowIndex.EventName].Text;
                e.Row.Cells[(int)EventBlockRowIndex.EventName].Text = e.Row.Cells[(int)EventBlockRowIndex.EventName].Text.Length > 20 ? e.Row.Cells[(int)EventBlockRowIndex.EventName].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)EventBlockRowIndex.EventName].Text;
                e.Row.Cells[(int)EventBlockRowIndex.ScheduleName].ToolTip = e.Row.Cells[(int)EventBlockRowIndex.ScheduleName].Text;
                e.Row.Cells[(int)EventBlockRowIndex.ScheduleName].Text = e.Row.Cells[(int)EventBlockRowIndex.ScheduleName].Text.Length > 20 ? e.Row.Cells[(int)EventBlockRowIndex.ScheduleName].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)EventBlockRowIndex.ScheduleName].Text;
                e.Row.Cells[(int)EventBlockRowIndex.BlockName].ToolTip = e.Row.Cells[(int)EventBlockRowIndex.BlockName].Text;
                e.Row.Cells[(int)EventBlockRowIndex.BlockName].Text = e.Row.Cells[(int)EventBlockRowIndex.BlockName].Text.Length > 20 ? e.Row.Cells[(int)EventBlockRowIndex.BlockName].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)EventBlockRowIndex.BlockName].Text;
            }
        }

        protected void EventBlockGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindEventBlockGrid(ToDataTable(EventBlockDetails, false));
        }

        protected void EventBlockGrid_Deleting(object sender, EventArgs e)
        {
            DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
            HiddenField hdnRowIndex = (HiddenField)data.FindControl("hdnRowIndex");
            int.TryParse(hdnRowIndex.Value, out int rowIndex);
            if (EventBlockDetails?.Any() == true)
            {
                var deletedEventBlockDetail = EventBlockDetails[rowIndex - 1];
                EventBlockDetails.RemoveAt(rowIndex - 1);

                //Put the data
                ResetEventBlockControls();
                ToggleStatusForEventBlock();
                BindEventBlockGrid(ToDataTable(EventBlockDetails));
            }

        }

        protected void btnEventConfigureBenefits_Click(object sender, EventArgs e)
        {
            try
            {
                string header = "CONFIGURE EVENT BLOCK";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ConfigureEventBlock", "ShowEventBlockModal('" + header + "');", true);
                BindEvents();
                lblEventBlockError.Text = String.Empty;
                IEnumerable<GroupBenefit> selectedBenfits = GetGroupOptionBenefits(group.GroupMasterID);
                selectedBenfits = selectedBenfits?.Where(x => x.BenefitID == Benefits.FirstOrDefault(y => y.BenefitName.Equals(FixedBenefits.EventBlock.GetDisplayName(), StringComparison.OrdinalIgnoreCase)).BenefitID).ToList();
                List<EventBlockDetailsEntity> detailsEntity = new List<EventBlockDetailsEntity>();
                if (selectedBenfits?.Any() == true && selectedBenfits?.Any(x => x.OtherBenefitTypeID.HasValue == true) == true)
                {
                    List<long> scheduleBlockIds = selectedBenfits.Select(x => x.OtherBenefitTypeID.Value).ToList();
                    detailsEntity = _eventBlockManager.GetEventBlockDetailsByBlockIds(scheduleBlockIds);
                }
                BindEventBlockGrid(ToDataTable(detailsEntity, false));
                EventBlockDetails = detailsEntity;
                updEventBlock.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnEventConfigureBenefits_Click", "ManageGroupOptions", ex.ToString());
            }

        }

        protected void btnTransportationManagementConfigure_Click(object sender, EventArgs e)
        {
            try
            {
                string header = "CONFIGURE TRANSPORTATION MANAGEMENT";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ConfigureTransportationManagement", "ShowTransportationManagement('" + header + "');", true);
                lblTransportationErrorMessage.Text = String.Empty;
                TransportationManagementGrid.ResetPageIndex();
                IEnumerable<GroupBenefit> selectedBenfits = GetGroupOptionBenefits(group.GroupMasterID);
                selectedBenfits = selectedBenfits?.Where(x => x.BenefitID == Benefits?.FirstOrDefault(y => y.BenefitName.Equals(FixedBenefits.TransportationManagement.GetDisplayName())).BenefitID).ToList();
                List<TourDetailsEntity> scheduledTours = new List<TourDetailsEntity>();
                DataTable dt = new ScheduledTourDAL().GetScheduledTourSummaryForGroups(new TourSearchCriteria
                {
                    StartDate = GroupStartDate.Value.Date.AddHours(0).AddMinutes(0).AddSeconds(0),
                    EndDate = GroupEndDate.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59)
                });
                if (dt != null && dt.Rows.Count > 0)
                {
                    scheduledTours = (from DataRow dr in dt.Rows
                                      select new TourDetailsEntity()
                                      {
                                          ID = Convert.ToInt64(dr["ID"]),
                                          StartDateTime = Convert.ToDateTime(dr["StartDate"]).ToString(),
                                          EndDateTime = Convert.ToDateTime(dr["EndDate"]).ToString(),
                                          Confirm = Convert.ToInt64(dr["CONFIRM"]),
                                          Agreement = Convert.ToString(dr["AgreementName"]),
                                          Schedule = Convert.ToString(dr["ScheduleName"]),
                                          Manifest = dr["Manifest"] != DBNull.Value ? Convert.ToString(dr["Manifest"]) : String.Empty,
                                          Status = Convert.ToString(dr["Status"])
                                      }).ToList();
                }
                if (selectedBenfits?.Any() == true)
                {
                    if (TourIdsToAdd == null)
                    {
                        TourIdsToAdd = new List<long>();
                    }
                    foreach (var benefit in selectedBenfits)
                    {
                        if (benefit.OtherBenefitTypeID != null && benefit.OtherBenefitTypeID.HasValue)
                            TourIdsToAdd.Add(benefit.OtherBenefitTypeID.Value);
                    }
                    TourIdsToAdd = TourIdsToAdd.Distinct().ToList();
                }
                var sortedTours = new List<TourDetailsEntity>();

                if (TourIdsToAdd?.Any() == true)
                {
                    foreach (var plan in TourIdsToAdd)
                    {
                        var selectedDetails = scheduledTours.Where(x => x.ID == plan).ToList();

                        if (selectedDetails.Any())
                        {
                            sortedTours.AddRange(selectedDetails);
                            scheduledTours.RemoveAll(x => x.ID == plan);

                        }
                    }
                    sortedTours.AddRange(scheduledTours);

                }
                else
                {
                    sortedTours = scheduledTours;
                }
                BindTransportationManagementGrid(ToDataTable(sortedTours, false));
                TourDetails = sortedTours;
                updTransportationManagement.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnEventConfigureBenefits_Click", "ManageGroupOptions", ex.ToString());
            }
        }


        protected void btnTransportationSave_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "TransportationManagement", "HideModal('TRANSPORTATIONMANAGEMENT');", true);
                ToggleStatusForTransportationManagement();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"{ex.ToString()}");
            }
        }

        protected void TransportationManagementGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BindTransportationManagementGrid(ToDataTable(TourDetails, false));
        }

        protected void TransportationManagementGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)TransportationManagementRowIndex.ID].Visible = false;
                e.Row.Cells[(int)TransportationManagementRowIndex.StartDate].Text = "Start DateTime";
                e.Row.Cells[(int)TransportationManagementRowIndex.EndDate].Text = "End DateTime";
                e.Row.Cells[(int)TransportationManagementRowIndex.Confirm].Text = "Confirm #";
                e.Row.Cells[(int)TransportationManagementRowIndex.Manifest].Text = "Manifest";
                e.Row.Cells[(int)TransportationManagementRowIndex.Agreement].Text = "Agreement";
                e.Row.Cells[(int)TransportationManagementRowIndex.Schedule].Text = "Schedule";
                e.Row.Cells[(int)TransportationManagementRowIndex.Status].Text = "Status";
                e.Row.Cells[(int)TransportationManagementRowIndex.Active].Visible = false;
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[(int)TransportationManagementRowIndex.ID].Visible = false;
                e.Row.Cells[(int)TransportationManagementRowIndex.Active].Visible = false;
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[(int)TransportationManagementRowIndex.ID].Visible = false;
                e.Row.Cells[(int)TransportationManagementRowIndex.Active].Visible = false;
                CheckBox chkActive = (CheckBox)e.Row.FindControl("chkActive");
                chkActive.Checked = TourIdsToAdd != null && TourIdsToAdd.Contains(Convert.ToInt32(e.Row.Cells[(int)TransportationManagementRowIndex.ID].Text));
            }
        }

        protected void TransportationManagementGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            var gridView = (GridView)sender;
            var row = gridView.SelectedRow;
            var rowIndex = gridView.SelectedIndex;
            hdnRowIndex.Value = rowIndex.ToString();
            BindTransportationManagementGrid(ToDataTable(TourDetails, false));
        }

        protected void TransportationManagementGrid_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnRowIndex = (HiddenField)data.FindControl("hdnRowIndex");
                int.TryParse(hdnRowIndex.Value, out int rowIndex);
                if (TourIdsToAdd == null)
                {
                    TourIdsToAdd = new List<long>();
                }
                if (rowIndex > 0)
                {
                    long? idToRemoveOrAdd = TourDetails[rowIndex - 1]?.ID;
                    if (idToRemoveOrAdd != null && idToRemoveOrAdd.HasValue)
                    {
                        if (TourIdsToAdd.Contains(idToRemoveOrAdd.Value))
                        {
                            TourIdsToAdd.Remove(idToRemoveOrAdd.Value);
                        }
                        else
                        {
                            TourIdsToAdd.Add(idToRemoveOrAdd.Value);
                        }
                    }

                }
                BindTransportationManagementGrid(ToDataTable(TourDetails, false));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnTransportationCancel_Click(object sender, EventArgs e)
        {
            TourIdsToAdd = new List<long>();
            IEnumerable<GroupBenefit> selectedBenfits = GetGroupOptionBenefits(group.GroupMasterID);
            selectedBenfits = selectedBenfits?.Where(x => x.BenefitID == Benefits?.FirstOrDefault(y => y.BenefitName.Equals(FixedBenefits.TransportationManagement.GetDisplayName())).BenefitID).ToList();
            if (selectedBenfits?.Any() == true)
            {
                if (TourIdsToAdd == null)
                {
                    TourIdsToAdd = new List<long>();
                }
                foreach (var benefit in selectedBenfits)
                {
                    if (benefit.OtherBenefitTypeID != null && benefit.OtherBenefitTypeID.HasValue)
                        TourIdsToAdd.Add(benefit.OtherBenefitTypeID.Value);
                }
                TourIdsToAdd = TourIdsToAdd.Distinct().ToList();
            }
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "TransportationManagement", "HideModal('TRANSPORTATIONMANAGEMENT');", true);
            ToggleStatusForTransportationManagement();
        }

        protected void lkbConfigMultiplier_Click(object sender, EventArgs e)
        {
            int groupId = 0;
            var groupInfo = (Group)Session["GroupInfo"];
            if (groupInfo != null)
            {
                groupId = groupInfo.GroupMasterID;
            }

            string angularAppUrl = BuildRewardRuleListUrl("&groupid=" + groupId);
            //string angularAppUrl = BuildRewardRuleListUrl(string.Empty);
            OpenLoyaltyUiTab(angularAppUrl);
        }

        protected void lkbRuleName_Click(object sender, EventArgs e)
        {
            try
            {
                int groupId = 0;
                var groupInfo = (Group)Session["GroupInfo"];
                if (groupInfo != null)
                {
                    groupId = groupInfo.GroupMasterID;
                }

                long ruleId = 0;
                string ruleStatus = string.Empty;
                var lkbRule = sender as LinkButton;
                if (lkbRule != null && !string.IsNullOrEmpty(lkbRule.CommandArgument))
                {
                    var args = lkbRule.CommandArgument.Split(',');
                    long.TryParse(args[0], out ruleId);
                    ruleStatus = args.Length > 1 ? GetApiRewardRuleStatus(args[1]) : string.Empty;
                }
                string angularAppUrl = BuildRewardRuleListUrl("&groupid=" + groupId + "&ruleid=" + ruleId + "&rulestatus=" + ruleStatus + "&opensummary=true");
                //string angularAppUrl = BuildRewardRuleListUrl("&ruleid=" + ruleId + "&rulestatus=" + ruleStatus + "&opensummary=true");
                OpenLoyaltyUiTab(angularAppUrl);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private string BuildRewardRuleListUrl(string queryStringSuffix)
        {
            return WebAppPageHelper.BuildLoyaltyUiUrl(REWARD_RULE_LIST_URL_PATH + queryStringSuffix);
        }

        private void OpenLoyaltyUiTab(string loyaltyUiUrl)
        {
            string encodedUrl = HttpUtility.JavaScriptStringEncode(loyaltyUiUrl ?? string.Empty);
            ScriptManager.RegisterStartupScript(
                this.Page,
                GetType(),
                "OpenAngularApp",
                $"window.open('{encodedUrl}', '_blank');",
                true);
        }

        protected void rptRewardMatrix_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label RatingTypeID = (Label)e.Item.FindControl("RatingTypeID");
                DropDownList dropDownListValue = (DropDownList)e.Item.FindControl("ddlEarningSourceList");
                if (this.GroupRewardMatrix.Any(x => x.RatingType == RatingTypeID.Text))
                    dropDownListValue.SelectedValue = this.GroupRewardMatrix.Where(x => x.RatingType == RatingTypeID.Text).Select(x => x.GroupRewardEarningSourceID).FirstOrDefault().ToString();
            }
        }
        #endregion


    }
}
