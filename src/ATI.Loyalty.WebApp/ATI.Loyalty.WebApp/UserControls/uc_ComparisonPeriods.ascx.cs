using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using Ati.Buckets.Models.BO;
using ATI.Loyalty.WebApp.App_Constants;
using BUSINESS.ExtendedBucketModels;
using Ati.Buckets.Models.BO.TripConfiguration.TripSummaryView;
using System.Web.UI;
using CommonShared = ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using ATI.Loyalty.Common.Business.Utilities;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_ComparisonPeriods : System.Web.UI.UserControl
    {
        public char TripPrdAttributeType { get; set; }
        public bool ShowPropertyRatingPanel { get; set; } = true;

        private readonly ICacheUtil _cacheUtil;
        private double? _cacheExpirationInSecond;
        public double CacheExpirationInSecond
        {
            get
            {
                if (!_cacheExpirationInSecond.HasValue)
                {
                    double expiration;
                    var value = ApiHelper.RestApiAccess.GetConfigValueFromConfigCode(ConfigSectionNames.CACHE_EXPIRATION_IN_SECS);
                    if (value != null && double.TryParse(value, out expiration))
                    {
                        _cacheExpirationInSecond = expiration;
                    }
                    else
                    {
                        _cacheExpirationInSecond = 900; // By default 15 min.
                    }
                }

                return _cacheExpirationInSecond.GetValueOrDefault();
            }
            set
            {
                _cacheExpirationInSecond = value;
            }
        }

        public uc_ComparisonPeriods()
        {
            _cacheUtil = CacheUtil.GetInstance(this.CacheExpirationInSecond);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                ResetControls();
                GetTripViewForEnterpriseLevel();
                if(!ShowPropertyRatingPanel)
                {
                    pnlRatingProperty.Visible = false;
                }
            }
        }
        private void GetTripViewForEnterpriseLevel()
        {
            if(pnlRatingProperty.Visible)
            {
                BindPropertyGroup();
                BindRatingTypes();
            }            
            //Get the period Attributes
            List<TripPeriodAttributes> tripPeriodAttributes = GetTripPeriodAttributes();

            if (tripPeriodAttributes != null && tripPeriodAttributes.Count > 0)
            {
                PopulateDropDownsForPeriodAttributes(ddlPeriod1, tripPeriodAttributes);
                PopulateDropDownsForPeriodAttributes(ddlPeriod2, tripPeriodAttributes);
                PopulateDropDownsForPeriodAttributes(ddlPeriod3, tripPeriodAttributes);
                PopulateDropDownsForPeriodAttributes(ddlPeriod4, tripPeriodAttributes);
                PopulateDropDownsForPeriodAttributes(ddlPeriod5, tripPeriodAttributes);
                PopulateDropDownsForPeriodAttributes(ddlPeriod6, tripPeriodAttributes);
            }

            //Setting the period attribute values
            TripSummaryView tripViewAttributes = new TripSummaryView();
            if (tripViewAttributes != null && tripViewAttributes.PeriodAttributeValues != null && tripViewAttributes.PeriodAttributeValues.Count > 0)
            {
                ddlPeriod1.SelectedValue = (tripViewAttributes.PeriodAttributeValues.Where(x => x.SortOrder == 1)).FirstOrDefault()?.TripPeriodAttributeID.ToString();
                ddlPeriod2.SelectedValue = (tripViewAttributes.PeriodAttributeValues.Where(x => x.SortOrder == 2)).FirstOrDefault()?.TripPeriodAttributeID.ToString();
                ddlPeriod3.SelectedValue = (tripViewAttributes.PeriodAttributeValues.Where(x => x.SortOrder == 3)).FirstOrDefault()?.TripPeriodAttributeID.ToString();
                ddlPeriod4.SelectedValue = (tripViewAttributes.PeriodAttributeValues.Where(x => x.SortOrder == 4)).FirstOrDefault()?.TripPeriodAttributeID.ToString();
                ddlPeriod5.SelectedValue = (tripViewAttributes.PeriodAttributeValues.Where(x => x.SortOrder == 5)).FirstOrDefault()?.TripPeriodAttributeID.ToString();
                ddlPeriod6.SelectedValue = (tripViewAttributes.PeriodAttributeValues.Where(x => x.SortOrder == 6)).FirstOrDefault()?.TripPeriodAttributeID.ToString();
            }
            BindGetTripView();
        }

        private void PopulateDropDownsForPeriodAttributes(DropDownList dropDown, List<TripPeriodAttributes> tripPeriodAttributes)
        {            
            dropDown.DataSource = tripPeriodAttributes;
            dropDown.DataTextField = "TripPeriodAttributeDisplayName";
            dropDown.DataValueField = "TripPeriodAttributeID";
            dropDown.DataBind();

            dropDown.SelectedIndex = 0;
        }

        protected void ddlPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender != null)
            {
                DropDownList selectedControl = (sender as DropDownList);
                bool isReset = ! ( selectedControl.SelectedItem.Text.Equals(AppConstants.LastTripPeriodAttribute, StringComparison.OrdinalIgnoreCase)
                    || selectedControl.SelectedItem.Text.Equals(AppConstants.LastDaysPeriodAttribute, StringComparison.OrdinalIgnoreCase)
                    || selectedControl.SelectedItem.Text.Equals(AppConstants.LastMonthPeriodAttribute, StringComparison.OrdinalIgnoreCase));
                
                bool isDatePicker = selectedControl.SelectedItem.Text.Equals("Custom Date", StringComparison.OrdinalIgnoreCase);
                
                ControlsToEnableDisable(selectedControl, isDatePicker, isReset);
            }
        }

        private void ControlsToEnableDisable(DropDownList selectedControl, bool isDatePicker = false, bool isReset = false)
        {
            string control = selectedControl.ID;
            switch (control)
            {
                case "ddlPeriod1":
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
                        if(!isDatePicker)
                        {
                            SetPlaceHolderString(txtPeriod1, selectedControl.SelectedItem.Text);
                        }
                    }
                    txtPeriod1.Text = string.Empty;
                    break;
                case "ddlPeriod2":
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
                        if (!isDatePicker)
                        {
                            SetPlaceHolderString(txtPeriod2, selectedControl.SelectedItem.Text);
                        }
                    }
                    txtPeriod2.Text = string.Empty;
                    break;
                case "ddlPeriod3":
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
                        if (!isDatePicker)
                        {
                            SetPlaceHolderString(txtPeriod3, selectedControl.SelectedItem.Text);
                        }
                    }
                    txtPeriod3.Text = string.Empty;
                    break;
                case "ddlPeriod4":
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
                        if (!isDatePicker)
                        {
                            SetPlaceHolderString(txtPeriod4, selectedControl.SelectedItem.Text);
                        }
                    }
                    txtPeriod4.Text = string.Empty;
                    break;
                case "ddlPeriod5":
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
                        if (!isDatePicker)
                        {
                            SetPlaceHolderString(txtPeriod5, selectedControl.SelectedItem.Text);
                        }
                    }
                    txtPeriod5.Text = string.Empty;
                    break;
                case "ddlPeriod6":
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
                        if (!isDatePicker)
                        {
                            SetPlaceHolderString(txtPeriod6, selectedControl.SelectedItem.Text);
                        }
                    }
                    txtPeriod6.Text = string.Empty;
                    break;
                default:

                    break;
            }
        }

        private void ResetControls()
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
            txtPeriod1.Text = string.Empty;
            txtPeriod2.Text = string.Empty;
            txtPeriod3.Text = string.Empty;
            txtPeriod4.Text = string.Empty;
            txtPeriod5.Text = string.Empty;
            txtPeriod6.Text = string.Empty;
        }        

        protected void btnSave_Click(object sender, EventArgs e)
        {

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }

        private List<TripPeriodAttributes> GetTripPeriodAttributes()
        {
            List<TripPeriodAttributes> tripPeriodAttributes = new List<TripPeriodAttributes>();
            try
            {
                tripPeriodAttributes.Add(new TripPeriodAttributes { TripPeriodAttributeID = 0, TripPeriodAttributeDisplayName = "--Select--" });
                List<TripPeriodAttributes> lstTripPeriodAttributes = ApiHelper.RestApiAccess.GetAllPeriodAttributes(TripPrdAttributeType);
                if(lstTripPeriodAttributes != null && lstTripPeriodAttributes.Count > 0)
                {
                    tripPeriodAttributes.AddRange(lstTripPeriodAttributes);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return tripPeriodAttributes;
        }
        private void BindPropertyGroup()
        {
            try
            {
                List<PropertyGroups> properties = new List<PropertyGroups>();
                List<PropertyGroups> propertyGroups = ApiHelper.RestApiAccess.GetAllPropertyGroups(true)?.Where(x => x.Active).ToList();
                properties.AddRange(propertyGroups);

                ddlProperty.Items.Clear();
                if (properties != null && properties.Count != 0)
                {
                    ddlProperty.DataSource = properties.OrderBy(p => p.Name);
                    ddlProperty.DataTextField = "Name";
                    ddlProperty.DataValueField = "ID";
                    ddlProperty.DataBind();
                }

                foreach (ListItem item in ddlProperty.Items)
                {
                    if (item.Value != "-1")
                    {
                        List<Property> PropertyGroupsProperties = propertyGroups.FirstOrDefault(p => p.ID.Equals(Convert.ToInt32(item.Value)))?.PropertyGroupsProperties;

                        if (PropertyGroupsProperties != null && PropertyGroupsProperties.Count > 0)
                        {
                            var str = String.Join(",", PropertyGroupsProperties.Select(p => p.PropertyName));
                            item.Attributes.Add("title", str);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindRatingTypes()
        {
            try
            {
                List<RatingType> ratingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();
                ratingTypes.RemoveAll(x => x.RatingTypeName == AppConstants.ManSlotRatingType 
                || x.RatingTypeName == AppConstants.ManTableRatingType
                || x.RatingTypeName == AppConstants.CardSpendRatingType
                || x.RatingTypeName == AppConstants.VoidTableRatingType
                || x.RatingTypeName == AppConstants.OtherRatingType
                || x.RatingTypeName == AppConstants.Parimutuel);

                ddlRatingType.Items.Clear();
                if (ratingTypes != null && ratingTypes.Count != 0)
                {
                    ddlRatingType.DataSource = ratingTypes;
                    ddlRatingType.DataTextField = "RatingTypeName";
                    ddlRatingType.DataValueField = "RatingTypeID";
                    ddlRatingType.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void SetPlaceHolderString(TextBox textBox, string periodAttribute)
        {
            string placeHolderText = "";
            if(periodAttribute.Equals(AppConstants.LastDaysPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                placeHolderText = "Range 1-550";
            }
            if (periodAttribute.Equals(AppConstants.LastTripPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                placeHolderText = "Range 1-999";
            }
            if (periodAttribute.Equals(AppConstants.LastMonthPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                placeHolderText = "Range 1-18";
            }
            textBox.Attributes.Add("placeholder", placeHolderText);
        }

        public List<PropertyIds> GetSelectedPropertyGroups()
        {
            List<PropertyIds> selectedPropertyGroups = new List<PropertyIds>();
            var propertiesSelected = ddlProperty.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (propertiesSelected > 0)
            {
                foreach (ListItem item in ddlProperty.Items)
                {
                    if (item.Selected)
                    {
                        PropertyIds propertyIds = new PropertyIds { PropertyId = Convert.ToInt32(item.Value) };
                        selectedPropertyGroups.Add(propertyIds);
                    }
                }
            }
            return selectedPropertyGroups;
        }

        public List<RatingIds> GetSelectedRatingTypes()
        {
            List<RatingIds> selectedRatingIds = new List<RatingIds>();
            var ratingsSelected = ddlRatingType.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (ratingsSelected > 0)
            {
                foreach (ListItem item in ddlRatingType.Items)
                {
                    if (item.Selected)
                    {
                        RatingIds ratingIds = new RatingIds { RatingId = Convert.ToInt32(item.Value) };
                        selectedRatingIds.Add(ratingIds);
                    }
                }
            }
            return selectedRatingIds;
        }

        public void BindGetTripView()
        {
            try
            {
                TripSummaryView tripSummaryView = GetTripView();

                if (tripSummaryView != null && tripSummaryView.PeriodAttributeValues.Count > 0)
                {
                    _cacheUtil.InsertObjectToCache<TripSummaryView>(AppConstants.TRIP_SUMMARY_VIEW_CACHE_KEY, tripSummaryView);
                    List<TripConfigurationSetting> properties = (tripSummaryView.TripConfigurationSettings?.Where(x => x.SettingKey == AppConstants.PropertySettingKey)).ToList();
                    List<TripConfigurationSetting> ratings = (tripSummaryView.TripConfigurationSettings?.Where(x => x.SettingKey == AppConstants.RatingSettingKey)).ToList();
                    List<TripPeriodMappingAttributeValues> periodAttributes = tripSummaryView.PeriodAttributeValues.OrderBy(x => x.SortOrder).ToList();
                    TripConfigurationSetting precission = (tripSummaryView.TripConfigurationSettings?.Where(x => x.SettingKey == AppConstants.PrecisionSettingKey)).FirstOrDefault();

                    foreach (var property in properties)
                    {
                        foreach (ListItem propertylistItem in ddlProperty.Items)
                        {
                            if (property.SettingValue == propertylistItem.Value)
                            {
                                propertylistItem.Selected = true;
                                break;
                            }
                        }
                    }

                    foreach (var rating in ratings)
                    {
                        foreach (ListItem ratingType in ddlRatingType.Items)
                        {
                            if (rating.SettingValue == ratingType.Value)
                            {
                                ratingType.Selected = true;
                                break;
                            }
                        }
                    }

                    if (precission != null)
                        txtPrecision.Text = precission.SettingValue;

                    for (int i = 0; i < periodAttributes.Count; i++)
                    {
                        SelectPeriodAttributes(i, periodAttributes[i].TripPeriodAttributeID.ToString(), periodAttributes[i].Value1.ToString());
                    }

                }
                else
                {
                    CheckedAllListItems(ddlProperty);
                    CheckedAllListItems(ddlRatingType);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void CheckedAllListItems(ListBox listBoxItems)
        {
            foreach (ListItem item in listBoxItems.Items)
            {
                item.Selected = true;
            }
        }

        private void SelectPeriodAttributes(int index,string selectedValue,string textboxValue)
        {
            int controlOrderName = index + 1;
            DropDownList ddl = this.FindControl($"ddlPeriod{controlOrderName}") as DropDownList;
            ddl.SelectedValue = selectedValue;
            switch (ddl.SelectedItem.Text)
            {
                case AppConstants.LastDaysPeriodAttribute:
                case AppConstants.LastMonthPeriodAttribute:
                case AppConstants.LastTripPeriodAttribute:
                    TextBox textBox =this.FindControl($"txtPeriod{controlOrderName}") as TextBox;
                    textBox.Text = textboxValue;
                    Control divControl = this.FindControl($"divPeriod{controlOrderName}");
                    divControl.Visible = true;
                    break;
            }
        }

        private TripSummaryView GetTripView()
        {
            TripSummaryView tripSummaryView = null;
            try
            {
                tripSummaryView = ApiHelper.RestApiAccess.GetTripViews(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER, true, true, true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return tripSummaryView;
        }

        public bool IsTripConfigurationChanged(TripSummaryView createSummaryView)
        {
            bool isChanged = false;

            List<TripConfigurationSetting> properties = (createSummaryView.TripConfigurationSettings?.Where(x => x.SettingKey == AppConstants.PropertySettingKey)).ToList();
            List<TripConfigurationSetting> ratings = (createSummaryView.TripConfigurationSettings?.Where(x => x.SettingKey == AppConstants.RatingSettingKey)).ToList();
            List<TripPeriodMappingAttributeValues> periodAttributes = createSummaryView.PeriodAttributeValues.OrderBy(x => x.SortOrder).ToList();

            TripSummaryView tripSummaryView = GetTripView();
            if (tripSummaryView != null && tripSummaryView.PeriodAttributeValues.Count > 0)
            {
                List<TripConfigurationSetting> existingProperties = (tripSummaryView.TripConfigurationSettings?.Where(x => x.SettingKey == AppConstants.PropertySettingKey)).ToList();
                List<TripConfigurationSetting> existingRatings = (tripSummaryView.TripConfigurationSettings?.Where(x => x.SettingKey == AppConstants.RatingSettingKey)).ToList();
                List<TripPeriodMappingAttributeValues> existingPeriodAttributes = tripSummaryView.PeriodAttributeValues.OrderBy(x => x.SortOrder).ToList();
                TripConfigurationSetting existingPrecission  = (tripSummaryView.TripConfigurationSettings?.Where(x => x.SettingKey == AppConstants.PrecisionSettingKey)).FirstOrDefault();

                if (!existingPrecission.SettingValue.Equals(txtPrecision.Text))
                {
                    isChanged = true;
                }
                else if (!properties.Count.Equals(existingProperties.Count))
                {
                    isChanged = true;
                }
                else if (!ratings.Count.Equals(existingRatings.Count))
                {
                    isChanged = true;
                }
                else if (!periodAttributes.Count.Equals(existingPeriodAttributes.Count))
                {
                    isChanged = true;
                }
                else if(!tripSummaryView.DataPointAttributeValues.Count.Equals(createSummaryView.DataPointAttributeValues.Count))
                {
                    isChanged = true;
                }
                else if (!isChanged)
                {
                    for (int i = 0; i < properties.Count; i++)
                    {
                        if (!properties[i].SettingValue.Equals(existingProperties[i].SettingValue))
                        {
                            isChanged = true;
                            break;
                        }
                    }
                }
                if (!isChanged)
                {
                    for (int i = 0; i < ratings.Count; i++)
                    {
                        if (!ratings[i].SettingValue.Equals(existingRatings[i].SettingValue))
                        {
                            isChanged = true;
                            break;
                        }
                    }
                }
                if (!isChanged)
                {
                    for (int i = 0; i < existingPeriodAttributes.Count; i++)
                    {
                        if (!periodAttributes[i].TripPeriodAttributeID.Equals(existingPeriodAttributes[i].TripPeriodAttributeID)
                            || !periodAttributes[i].SortOrder.Equals(existingPeriodAttributes[i].SortOrder))
                        {
                            isChanged = true;
                            break;
                        }
                        else if (!isChanged)
                        {
                            isChanged = PeriodAttributesValueCheck(isChanged, i, existingPeriodAttributes[i]);
                            
                            if(isChanged)
                            {
                                break;
                            }
                        }
                    }
                }
                if(!isChanged)
                {
                    tripSummaryView.DataPointAttributeValues = tripSummaryView.DataPointAttributeValues.OrderBy(x => x.SortOrder).ToList();
                    createSummaryView.DataPointAttributeValues = createSummaryView.DataPointAttributeValues.OrderBy(x => x.SortOrder).ToList();
                    for (int i = 0; i< tripSummaryView.DataPointAttributeValues.Count;i++)
                    {
                        if(!tripSummaryView.DataPointAttributeValues[i].TripDataPointID.Equals(createSummaryView.DataPointAttributeValues[i].TripDataPointID)
                        ||!tripSummaryView.DataPointAttributeValues[i].SortOrder.Equals(createSummaryView.DataPointAttributeValues[i].SortOrder))
                        {
                            isChanged = true;
                            break;

                        }
                    }
                }
            }
            else
            {
                isChanged = true;
            }
            return isChanged;
        }

        private bool PeriodAttributesValueCheck(bool isChanged, int index, TripPeriodMappingAttributeValues savedTripPeriodMappingValue)
        {
            string rangeValue = "";
            int controlOrderName = index + 1;
            DropDownList ddl = this.FindControl($"ddlPeriod{controlOrderName}") as DropDownList;
            switch (ddl.SelectedItem.Text)
            {
                case AppConstants.LastDaysPeriodAttribute:
                case AppConstants.LastMonthPeriodAttribute:
                case AppConstants.LastTripPeriodAttribute:
                    TextBox textBox = this.FindControl($"txtPeriod{controlOrderName}") as TextBox;
                    rangeValue = textBox.Text;
                    if (!savedTripPeriodMappingValue.Value1.Equals(rangeValue))
                    {
                        isChanged = true;
                    }
                    break;
            }

            return isChanged;
        }
    }
}