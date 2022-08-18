using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Config.TripConfiguration.SearchOption;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonShared = ATI.Loyalty.Common.Shared;
using CommonDataHelper = ATI.Loyalty.Common.Data.Helper;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_PlayerLTDTripSummary : BaseUserControl
    {

        private readonly IExpenseRevenueDAL _expenseRevenueDAL = null;

        public uc_PlayerLTDTripSummary()
        {
            _expenseRevenueDAL = new ExpenseRevenueDAL(CommonShared.GlobalConstants.PennDB);
        }

        private List<BucketViewInfo> _bucketViewCollection => BucketApiHandler.ApiAccess.GetAllBucketViews();

        private IEnumerable<PropertyGroups> PropertyGroups
        {
            get => (ViewState["PropertyGroups"] != null) ? (IEnumerable<PropertyGroups>)ViewState["PropertyGroups"] : null;
            set => ViewState["PropertyGroups"] = value;
        }

        private List<TripPeriodAttributes> TripPeriodAttributes
        {
            get => (ViewState["TripPeriodAttributes"] != null) ? (List<TripPeriodAttributes>)ViewState["TripPeriodAttributes"] : null;
            set => ViewState["TripPeriodAttributes"] = value;
        }

        private List<RatingType> RatingTypes
        {
            get => (ViewState["RatingTypes"] != null) ? (List<RatingType>)ViewState["RatingTypes"] : null;
            set => ViewState["RatingTypes"] = value;
        }

        private int UniversalPromoBucketViewId => _bucketViewCollection.FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture))?.Id ?? 0;

        private long PlayerID => Convert.ToInt64(Session["PlayerId"]);


        #region // Page Events 


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BindDateRange();
                BindPropertyGroup();
                BindRatingTypes();
            }

        }

        protected void BtnTripHistorySearch_Click(object sender, EventArgs e)
        {

        }

        protected void DdldbTripsDateRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowHidePeriodValueControl();
            SetDateRangeValuePlaceHolderText(ddldbTripsDateRange.SelectedItem.Text);
            txtTripPeriodValue.Text = String.Empty;
            lblMessage.Text = String.Empty;
            updTripSummary.Update();
        }

        #endregion

        #region // Public Methods

        public void LoadLTDGrid()
        {

            var data = ApiHelper.RestApiAccess.GetLTDTripHistory(GetLtdSearchOption());
        }


        #endregion

        #region // Private Methods

        private void BindDateRange()
        {
            if (TripPeriodAttributes.IsNullOrEmpty())
            {
                TripPeriodAttributes = ApiHelper.RestApiAccess.GetAllPeriodAttributes(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER);
            }

            if (!TripPeriodAttributes.IsNullOrEmpty())
            {
                ddldbTripsDateRange.DataTextField = "TripPeriodAttributeDisplayName";
                ddldbTripsDateRange.DataValueField = "TripPeriodAttributeID";
                ddldbTripsDateRange.DataSource = TripPeriodAttributes;
                ddldbTripsDateRange.DataBind();
            }
            var li = new ListItem { Text = "Select", Value = "-1" };
            ddldbTripsDateRange.Items.Insert(0, li);
        }

        private void BindRatingTypes()
        {
            try
            {
                if (RatingTypes.IsNullOrEmpty())
                {
                    List<RatingType> ratingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();
                    ratingTypes.RemoveAll(x => x.RatingTypeName == AppConstants.ManSlotRatingType
                    || x.RatingTypeName == AppConstants.ManTableRatingType
                    || x.RatingTypeName == AppConstants.CardSpendRatingType
                    || x.RatingTypeName == AppConstants.VoidTableRatingType
                    || x.RatingTypeName == AppConstants.OtherRatingType);

                    RatingTypes = ratingTypes;
                }

                ddlTripRatingType.Items.Clear();
                if (!RatingTypes.IsNullOrEmpty())
                {
                    ddlTripRatingType.DataSource = RatingTypes.OrderBy(p => p.RatingTypeName);
                    ddlTripRatingType.DataTextField = "RatingTypeName";
                    ddlTripRatingType.DataValueField = "RatingTypeID";
                    ddlTripRatingType.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<RatingType> GetSelectedRatingTypes()
        {
            List<RatingType> selectedRatingTypes = new List<RatingType>();
            var ratingsSelected = ddlTripRatingType.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (ratingsSelected > 0)
            {
                foreach (ListItem item in ddlTripRatingType.Items)
                {
                    if (item.Selected)
                    {
                        RatingType ratingIds = new RatingType { RatingTypeID = Convert.ToInt32(item.Value), RatingTypeName = item.Text };
                        selectedRatingTypes.Add(ratingIds);
                    }
                }
            }
            return selectedRatingTypes;
        }

        private void BindPropertyGroup()
        {
            try
            {
                ddlProperty.Items.Clear();

                if (PropertyGroups.IsNullOrEmpty())
                {
                    PropertyGroups = ApiHelper.RestApiAccess.GetAllPropertyGroups(true);
                }
                List<PropertyGroups> propertyGroups = PropertyGroups?.Where(p => p.Active).ToList();

                if (!propertyGroups.IsNullOrEmpty())
                {
                    ddlProperty.DataSource = propertyGroups.OrderBy(p => p.Name);
                    ddlProperty.DataTextField = "Name";
                    ddlProperty.DataValueField = "ID";
                    ddlProperty.DataBind();

                    foreach (ListItem item in ddlProperty.Items)
                    {
                        if (item.Value != "-1")
                        {
                            List<Property> propertyGroupsProperties = propertyGroups.FirstOrDefault(p => p.ID.Equals(Convert.ToInt64(item.Value)))?.PropertyGroupsProperties;
                            if (!propertyGroupsProperties.IsNullOrEmpty())
                            {
                                var str = String.Join(", ", propertyGroupsProperties.Select(p => p.PropertyName));
                                item.Attributes.Add("title", str);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<Property> GetSelectedProperties()
        {
            List<Property> selectedProperties = new List<Property>();
            foreach (ListItem item in ddlProperty.Items)
            {
                if (item.Selected && long.TryParse(item.Value, out long pgroupId))
                {
                    var propertyGroup = PropertyGroups.FirstOrDefault(p => p.ID.Equals(pgroupId));
                    if (!selectedProperties.Any(p => p.PropertyGroupId == propertyGroup.TransactionPropertyGroupID))
                    {
                        selectedProperties.Add(new Property()
                        {
                            PropertyGroupId = propertyGroup.TransactionPropertyGroupID,
                            PropertyId = propertyGroup.PropertyGroupsProperties.FirstOrDefault().PropertyId,
                        });
                    }
                }
            }
            return selectedProperties;
        }

        private void SetDateRangeValuePlaceHolderText(string ddlSelectedItemText)
        {
            txtTripPeriodValue.MaxLength = 3;
            //Last trips(Range 1 - 999), Last days(Range 1 - 1825), Last months(Range 1 - 60), MTD, YTD, LTD(60 months)
            if (ddlSelectedItemText.Equals(AppConstants.LastDaysPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                txtTripPeriodValue.MaxLength = 4;
                txtTripPeriodValue.Attributes.Add("placeholder", "Range 1-1825");
            }
            else if (ddlSelectedItemText.Equals(AppConstants.LastMonthPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                txtTripPeriodValue.Attributes.Add("placeholder", "Range 1-60");
            }
            else if (ddlSelectedItemText.Equals(AppConstants.LastTripPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                txtTripPeriodValue.Attributes.Add("placeholder", "Range 1-999");
            }
        }

        private void ShowHidePeriodValueControl()
        {
            dvTripPeriod.Attributes.CssStyle.Add("display", "none");
            if (ddldbTripsDateRange.SelectedIndex == 0) return;
            var slectedValue = ddldbTripsDateRange.SelectedItem.Text;
            if (slectedValue != null)
            {
                switch (slectedValue)
                {
                    case AppConstants.LastDaysPeriodAttribute:
                    case AppConstants.LastMonthPeriodAttribute:
                    case AppConstants.LastTripPeriodAttribute:
                        dvTripPeriod.Attributes.CssStyle.Add("display", "block");
                        break;

                    default:
                        break;
                }
            }
        }

        private TripDataSearchOption GetLtdSearchOption()
        {
            int.TryParse(txtTripPeriodValue.Text, out int value);
            (DateTime fromDate, DateTime toDate) = GetDateRange(ddldbTripsDateRange.SelectedItem.Text, value);

            var searchOption = new TripDataSearchOption()
            {
                FromDate = fromDate,
                ToDate = toDate,
                NonPromoOfferCurrency = "",
                PlayerID = PlayerID,
                ProfitabilityBucketViewIds = GetProfitabilityBucketViewIds(),
                PromoBucketViewID = (short)UniversalPromoBucketViewId,
                Properties = GetSelectedProperties(),
                RatingTypes = GetSelectedRatingTypes(),
                UseGamingDate = StaticGlobalInfo.objConfigInfo.UseGamingDateForTrips,
            };

            return searchOption;
        }

        private (DateTime, DateTime) GetDateRange(string periodAttribute, int value)
        {
            DateTime currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[CommonShared.GlobalConstants.DEFAULTPROP]));
            DateTime tripEndDate = currentPropertyDateTime;
            DateTime startDate = DateTime.Now;
            switch (periodAttribute)
            {
                case AppConstants.LastTripPeriodAttribute:
                case AppConstants.CURRENT_TRIP:
                case AppConstants.LTD:
                    startDate = currentPropertyDateTime.AddMonths(-AppConstants.MaxMonthAllowed);
                    break;
                case AppConstants.LastMonthPeriodAttribute:
                    startDate = currentPropertyDateTime.AddMonths(-value);
                    break;
                case AppConstants.LastDaysPeriodAttribute:
                    startDate = currentPropertyDateTime.AddDays(-value);
                    break;
                case AppConstants.MTD:
                    startDate = new DateTime(currentPropertyDateTime.Year, currentPropertyDateTime.Month, 1);
                    break;
                case AppConstants.YTD:
                    startDate = new DateTime(currentPropertyDateTime.Year, 1, 1);
                    break;
                default:
                    startDate = currentPropertyDateTime;
                    break;
            }
            return (startDate, tripEndDate);
        }

        private List<short> GetProfitabilityBucketViewIds()
        {
            var bucketViewIds = new List<short>();
            try
            {
                (int loginPropertyId, string timeZone) = GetTimeZoneAndLoginPropertyID();
                int.TryParse(Session["LoginUserId"]?.ToString(), out var userId);
                var propertyDateTime = WebAppPageHelper.GetPropertyDateTime(loginPropertyId);
                var bucketViews = _expenseRevenueDAL.GetAllValidBucketViewsForProfitability(userId, GetAdGroupList(), propertyDateTime);
                bucketViewIds = bucketViews.IsNullOrEmpty() ? new List<short>() : bucketViews.Select(x => (short)x.Id).ToList();
                return bucketViewIds;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return bucketViewIds;
        }

        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session["LoginProperties"];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                    if (objSessionInfo.lstActiveDirGrpInfo != null)
                    {
                        adGroupList = objSessionInfo.lstActiveDirGrpInfo;
                    }
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                    if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                            groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                            groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }

            if (adGroupList != null && adGroupList.Any())
            {
                List<string> lstADGroups = objSessionInfo.ADGroups.ToString().Split(',').ToList();
                if (lstADGroups != null && lstADGroups.Any())
                {
                    foreach (var groupName in lstADGroups)
                    {
                        var adGroup = adGroupList.Where(x => x.GroupName == groupName).FirstOrDefault();
                        if (adGroup != null)
                        {
                            groupList.Add(adGroup.GroupId);
                        }
                    }
                }
            }
            return groupList;
        }

        private (int, string) GetTimeZoneAndLoginPropertyID()
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);

            string timeZone = CommonDataHelper.TimeZoneHelper.GetTimeZoneByPropertyId(propID);

            timeZone = GetShortTimeZoneFormat(timeZone);

            return (Convert.ToInt32(propID), timeZone);
        }

        private string GetShortTimeZoneFormat(string timeZoneStandardName)
        {
            string[] TimeZoneElements = timeZoneStandardName.Split(' ');
            string shortTimeZone = String.Empty;
            foreach (string element in TimeZoneElements)
            {
                //copies the first element of each word
                shortTimeZone += element[0];
            }
            return shortTimeZone;
        }


        #endregion
    }
}