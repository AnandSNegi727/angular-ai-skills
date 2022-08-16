using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonShared = ATI.Loyalty.Common.Shared;


namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_PlayerLTDTripSummary : BaseUserControl
    {
        private IEnumerable<PropertyGroups> PropertyGroups
        {
            get => (ViewState["PropertyGroups"] != null) ? (IEnumerable<PropertyGroups>)ViewState["PropertyGroups"] : null;
            set => ViewState["PropertyGroups"] = value;
        }

        public List<TripPeriodAttributes> TripPeriodAttributes
        {
            get => (ViewState["TripPeriodAttributes"] != null) ? (List<TripPeriodAttributes>)ViewState["TripPeriodAttributes"] : null;
            set => ViewState["TripPeriodAttributes"] = value;
        }

        private List<RatingType> RatingTypes
        {
            get => (ViewState["RatingTypes"] != null) ? (List<RatingType>)ViewState["RatingTypes"] : null;
            set => ViewState["RatingTypes"] = value;
        }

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

        #endregion
    }
}