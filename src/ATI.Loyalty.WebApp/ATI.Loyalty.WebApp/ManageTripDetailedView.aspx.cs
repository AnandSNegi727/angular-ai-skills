using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Common;
using TripsModelsRef = Ati.Buckets.Models.BO.TripConfiguration;
using System.Data;
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using BUSINESS.ExtendedBucketModels;
using System.Reflection;
using Ati.Buckets.Models.BO.TripConfiguration;
using ATI.Loyalty.WebApp.App_Constants;
using Ati.Buckets.Models.BO.TripConfiguration.TripDetailedView;
using CommonShared = ATI.Loyalty.Common.Shared;


namespace ATI.Loyalty.WebApp
{
    public partial class ManageTripDetailedView : BasePage
    {
        #region " Variable, Properties and View State "

        private const char TripPrdAttributeType = 'D';
        private const char TripDataPntType = 'D';
        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }

        #endregion

        #region " Page Events "

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetTripDetailByType();
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            GetTripDetailByType();
        }

        protected void ddlDateRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtDateRngInput.Text = string.Empty;
            dvDteRnge.Visible = false;
            ClearSearchBoxAndMsg();
            SetDateRangeInputFieldAttributes(ddlDateRange.SelectedItem.Text);
        }
        #endregion

        #region " Page level functions "

        public bool IsTripDetailedChanged()
        {
            bool isChanged = false;
            try
            {
                _ = new TripDetailedView();
                TripDetailedView tripDetailedView = ApiHelper.RestApiAccess.GetTripDetailByType(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER, true, true, true);
                if (tripDetailedView != null)
                {
                    List<PropertyIds> lstOfProperty = new List<PropertyIds>();
                    List<RatingIds> lstOfRatng = new List<RatingIds>();
                    (lstOfProperty, lstOfRatng) = GetPropertyAndRatingList(tripDetailedView.TripConfigurationSettings);

                    if (IsDataPointChanged(tripDetailedView.DataPointAttributeValues.OrderBy(x => x.SortOrder).ToList())
                        || ComparePropertyList(GetSelectedPropertyGroups(), lstOfProperty)
                        || CompareRatingList(GetSelectedRatingTypes(), lstOfRatng)
                        || !tripDetailedView.PeriodAttributeValues.Any(x => x.TripPeriodAttributeID.ToString().Equals(ddlDateRange.SelectedValue))
                        || !tripDetailedView.PeriodAttributeValues.Any(v => v.Value1.Equals(GetDateRangeInputValue(ddlDateRange.SelectedItem.Text)))
                        )
                    {
                        isChanged = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

            }
            return isChanged;
        }
        private bool ComparePropertyList(List<PropertyIds> existingList, List<PropertyIds> newList)
        {
            var isPrprtyChanged = false;
            if (existingList.Count != newList.Count) { isPrprtyChanged = true; return isPrprtyChanged; }

            if (existingList.Count > 0 && newList.Count > 0)
            {
                foreach (PropertyIds item in newList)
                {
                    if (!existingList.Any(x => x.PropertyId.Equals(item.PropertyId)))
                    {
                        isPrprtyChanged = true;
                        break;
                    }
                }
            }
            return isPrprtyChanged;
        }

        private bool CompareRatingList(List<RatingIds> existingList, List<RatingIds> newList)
        {
            var isRtngLstChanged = false;
            if (existingList.Count != newList.Count) { isRtngLstChanged = true; return isRtngLstChanged; }

            if (existingList.Count > 0 && newList.Count > 0)
            {
                foreach (RatingIds item in newList)
                {
                    if (!existingList.Any(x => x.RatingId.Equals(item.RatingId)))
                    {
                        isRtngLstChanged = true;
                        break;
                    }
                }
            }
            return isRtngLstChanged;
        }

        private bool IsDataPointChanged(List<TripDataPointUserAttributeMapping> tripDataPoints)
        {
            var isDtaPntsChanged = false;
            if (lstDtPntIncluded.Items.Count != tripDataPoints.Count) { isDtaPntsChanged = true; return isDtaPntsChanged; }

            var tripEventsIds = tripDataPoints.Select(p => Convert.ToInt64(p.TripDataPointID));
            if (tripEventsIds != null)
            {
                foreach (ListItem item in lstDtPntIncluded.Items)
                {
                    long.TryParse(item.Value, out long id);
                    if (!tripEventsIds.Contains(id))
                    {
                        isDtaPntsChanged = true;
                        break;
                    }
                }

                for (int i = 0; i < tripDataPoints.Count; i++)
                {
                    if (!tripDataPoints[i].TripDataPointID.Equals(Convert.ToByte(lstDtPntIncluded.Items[i].Value)))
                    {
                        isDtaPntsChanged = true;
                        break;

                    }
                }
            }
            return isDtaPntsChanged;
        }

        private (List<PropertyIds>, List<RatingIds>) GetPropertyAndRatingList(List<TripConfigurationSetting> tripConfigurations)
        {
            List<PropertyIds> lstOfProperty = new List<PropertyIds>();
            List<RatingIds> lstOfRatng = new List<RatingIds>();

            if (tripConfigurations != null && tripConfigurations.Count > 0)
            {
                List<TripConfigurationSetting> configurationSettings = tripConfigurations.Where(x => x.SettingKey.Equals(AppConstants.SummaryViewPropertySettingKey)).ToList();
                foreach (TripConfigurationSetting property in configurationSettings)
                {
                    PropertyIds propertyIds = new PropertyIds { PropertyId = Convert.ToInt32(property.SettingValue) };
                    lstOfProperty.Add(propertyIds);
                }

                List<TripConfigurationSetting> ratingConfig = tripConfigurations.Where(x => x.SettingKey.Equals(AppConstants.SummaryViewRatingSettingKey)).ToList();
                foreach (TripConfigurationSetting rating in ratingConfig)
                {
                    RatingIds ratingIds = new RatingIds { RatingId = Convert.ToInt32(rating.SettingValue) };
                    lstOfRatng.Add(ratingIds);
                }
            }
            return (lstOfProperty, lstOfRatng);
        }

        private void ClearSearchBoxAndMsg()
        {
            txtDtaPntNotIncluded.Text = String.Empty;
            txtDtaPntIncluded.Text = String.Empty;
            lblErrorMsg.Text = String.Empty;
        }
        private void SetDateRangeInputFieldAttributes(string ddlSelectedItemText)
        {
            //Last trips(Range 1 - 999), Last days(Range 1 - 550), Last months(Range 1 - 18), MTD, YTD, LTD(18months)
            if (ddlSelectedItemText.Equals(AppConstants.LastDaysPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                dvDteRnge.Visible = true;
                txtDateRngInput.Attributes.Add("placeholder", "Range 1-550");
            }
            else if (ddlSelectedItemText.Equals(AppConstants.LastMonthPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                dvDteRnge.Visible = true;
                txtDateRngInput.Attributes.Add("placeholder", "Range 1-18");
            }
            else if (ddlSelectedItemText.Equals(AppConstants.LastTripPeriodAttribute, StringComparison.InvariantCultureIgnoreCase))
            {
                dvDteRnge.Visible = true;
                txtDateRngInput.Attributes.Add("placeholder", "Range 1-999");
            }
        }
        private void BindAndResetPageControls(TripDetailedView tripDetailedView = null)
        {
            ResetAllControls();
            BindPropertyGroup(tripDetailedView.TripConfigurationSettings);
            BindRatingTypes(tripDetailedView.TripConfigurationSettings);
            BindPeriodAttributes(tripDetailedView.PeriodAttributeValues);
            BindTripDataPoints(tripDetailedView.DataPointAttributeValues);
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
            txtDateRngInput.Text = string.Empty;
            dvDteRnge.Visible = false;
            lblErrorMsg.Text = String.Empty;
        }

        private void BindPropertyGroup(List<TripConfigurationSetting> tripConfigurations = null)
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

                    if (tripConfigurations != null && tripConfigurations.Count > 0 && tripConfigurations.Any(x => x.SettingKey.Equals(AppConstants.SummaryViewPropertySettingKey)))
                    {
                        foreach (ListItem property in ddlPropertyGroup.Items)
                        {
                            bool IsPropertySelected = false;
                            IsPropertySelected = tripConfigurations.Any(x => x.SettingKey.Equals(AppConstants.SummaryViewPropertySettingKey) && x.SettingValue.Equals(property.Value));
                            property.Selected = IsPropertySelected;
                        }
                    }
                    else
                    {
                        foreach (ListItem property in ddlPropertyGroup.Items)
                        {
                            property.Selected = true;
                        }
                    }

                    foreach (ListItem item in ddlPropertyGroup.Items)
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
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindRatingTypes(List<TripConfigurationSetting> tripConfigurations = null)
        {
            try
            {
                List<RatingType> ratingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();
                ratingTypes.RemoveAll(x => x.RatingTypeName == AppConstants.ManSlotRatingType
                || x.RatingTypeName == AppConstants.ManTableRatingType
                || x.RatingTypeName == AppConstants.CardSpendRatingType
                || x.RatingTypeName == AppConstants.VoidTableRatingType
                || x.RatingTypeName == AppConstants.Parimutuel
                || x.RatingTypeName == AppConstants.OtherRatingType);

                ddlRatingType.Items.Clear();
                if (ratingTypes != null && ratingTypes.Count != 0)
                {
                    ddlRatingType.DataSource = ratingTypes.OrderBy(p => p.RatingTypeName);
                    ddlRatingType.DataTextField = "RatingTypeName";
                    ddlRatingType.DataValueField = "RatingTypeID";
                    ddlRatingType.DataBind();

                    if (tripConfigurations != null && tripConfigurations.Count > 0 && tripConfigurations.Any(x => x.SettingKey.Equals(AppConstants.SummaryViewRatingSettingKey)))
                    {
                        foreach (ListItem rating in ddlRatingType.Items)
                        {
                            bool IsPropertySelected = false;
                            IsPropertySelected = tripConfigurations.Any(x => x.SettingKey.Equals(AppConstants.SummaryViewRatingSettingKey) && x.SettingValue.Equals(rating.Value));
                            rating.Selected = IsPropertySelected;
                        }
                    }
                    else
                    {
                        foreach (ListItem rating in ddlRatingType.Items)
                        {
                            rating.Selected = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindPeriodAttributes(List<TripPeriodMappingAttributeValues> tripPeriodMappings = null)
        {
            try
            {
                List<TripPeriodAttributes> periodAttributes = ApiHelper.RestApiAccess.GetAllPeriodAttributes(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER);

                ddlDateRange.Items.Clear();
                if (periodAttributes != null && periodAttributes.Count != 0)
                {
                    ddlDateRange.DataSource = periodAttributes.OrderBy(p => p.TripPeriodAttributeDisplayName);
                    ddlDateRange.DataTextField = "TripPeriodAttributeDisplayName";
                    ddlDateRange.DataValueField = "TripPeriodAttributeID";
                    ddlDateRange.DataBind();
                }

                if (tripPeriodMappings != null && tripPeriodMappings.Count > 0)
                {
                    string dateRangeValue = string.Empty;
                    string dateRangeInputValue = string.Empty;
                    foreach (ListItem item in ddlDateRange.Items)
                    {
                        dateRangeInputValue = tripPeriodMappings.FirstOrDefault(x => x.TripPeriodAttributeID == Convert.ToByte(item.Value))?.Value1;
                        if (!string.IsNullOrEmpty(dateRangeInputValue) && !dateRangeInputValue.Equals(0))
                        {
                            dateRangeValue = item.Value;
                            break;
                        }
                    }
                    ddlDateRange.SelectedValue = dateRangeValue;
                    SetDateRangeInputFieldAttributes(ddlDateRange.SelectedItem.Text);
                    txtDateRngInput.Text = dateRangeInputValue;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindTripDataPoints(List<TripDataPointUserAttributeMapping> tripDataPointsLst = null)
        {
            try
            {
                List<TripDataPoints> tripDataPoints = ApiHelper.RestApiAccess.GetAllTripDataPoints(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER);

                lstDtaPntNotIncluded.Items.Clear();
                if (tripDataPoints != null && tripDataPoints.Count != 0)
                {
                    lstDtaPntNotIncluded.DataSource = tripDataPoints.OrderBy(p => p.TripDataPointDisplayName);
                    lstDtaPntNotIncluded.DataTextField = "TripDataPointDisplayName";
                    lstDtaPntNotIncluded.DataValueField = "TripDataPointID";
                    lstDtaPntNotIncluded.DataBind();
                }

                if (tripDataPointsLst != null && tripDataPointsLst.Count > 0)
                {
                    List<TripDataPointUserAttributeMapping> dataPointsDisplay = tripDataPointsLst.OrderBy(t => t.SortOrder).ToList();
                    List<TripDataPoints> selectedDataPoints = new List<TripDataPoints>();
                    foreach (TripDataPointUserAttributeMapping dataPoint in dataPointsDisplay)
                    {
                        selectedDataPoints.Add(tripDataPoints.Where(x => x.TripDataPointID == dataPoint.TripDataPointID).FirstOrDefault());
                    }

                    lstDtPntIncluded.DataSource = selectedDataPoints;
                    lstDtPntIncluded.DataTextField = "TripDataPointDisplayName";
                    lstDtPntIncluded.DataValueField = "TripDataPointID";
                    lstDtPntIncluded.DataBind();

                    List<TripDataPoints> dataPointsDoNotDisplay = tripDataPoints.Except(selectedDataPoints).ToList();
                    lstDtaPntNotIncluded.Items.Clear();
                    if (dataPointsDoNotDisplay != null && dataPointsDoNotDisplay.Count > 0)
                    {
                        lstDtaPntNotIncluded.DataSource = dataPointsDoNotDisplay.OrderBy(t => t.TripDataPointDisplayName);
                        lstDtaPntNotIncluded.DataTextField = "TripDataPointDisplayName";
                        lstDtaPntNotIncluded.DataValueField = "TripDataPointID";
                        lstDtaPntNotIncluded.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void MoveUp()
        {
            ClearSearchBoxAndMsg();
            if (lstDtPntIncluded.Items.Count == 1)
            {
                return;
            }

            if (lstDtPntIncluded.SelectedIndex != -1)
            {
                lblErrorMsg.Text = string.Empty;
                int selectedItemIndex = lstDtPntIncluded.SelectedIndex;
                List<ListItem> selectedItems = new List<ListItem>();
                int repositionIndex = 0;

                foreach (ListItem item in lstDtPntIncluded.Items)
                {
                    if (item.Selected)
                    {
                        selectedItems.Add(item);
                    }
                }

                repositionIndex = selectedItemIndex - 1;
                foreach (ListItem item in selectedItems)
                {
                    lstDtPntIncluded.Items.Remove(item);
                    if (selectedItemIndex != 0)
                        lstDtPntIncluded.Items.Insert(repositionIndex, item);
                    repositionIndex++;
                }

                if (selectedItemIndex == 0)
                {
                    repositionIndex = lstDtPntIncluded.Items.Count;
                    foreach (ListItem item in selectedItems)
                    {
                        lstDtPntIncluded.Items.Insert(repositionIndex, item);
                        repositionIndex++;
                    }
                }
            }
        }

        private void MoveDown()
        {
            ClearSearchBoxAndMsg();
            if (lstDtPntIncluded.Items.Count == 1)
            {
                return;
            }

            if (lstDtPntIncluded.SelectedIndex != -1)
            {
                lblErrorMsg.Text = string.Empty;
                int selectedItemIndex = lstDtPntIncluded.SelectedIndex;
                List<ListItem> selectedItems = new List<ListItem>();
                int repositionIndex = 0;
                bool isContainLastElement = false;
                foreach (ListItem item in lstDtPntIncluded.Items)
                {
                    if (item.Selected)
                    {
                        if (lstDtPntIncluded.Items.IndexOf(item) == lstDtPntIncluded.Items.Count - 1)
                        {
                            isContainLastElement = true;
                        }

                        selectedItems.Add(item);
                    }
                }

                repositionIndex = selectedItemIndex + 1;
                foreach (ListItem item in selectedItems)
                {
                    lstDtPntIncluded.Items.Remove(item);
                }

                repositionIndex = isContainLastElement ? 0 : repositionIndex;
                foreach (ListItem item in selectedItems)
                {
                    lstDtPntIncluded.Items.Insert(repositionIndex, item);
                    repositionIndex++;
                }
            }
        }

        private void MoveDataPointItems(bool isAdd)
        {
            try
            {
                ClearSearchBoxAndMsg();
                if (isAdd)// means if you add items to the right box
                {
                    if ((lstDtaPntNotIncluded.GetSelectedIndices().Count() + lstDtPntIncluded.Items.Count) > AppConstants.DetailViewMaxDataPointAllowed)
                    {
                        lblErrorMsg.Text = Localize("DataPoint_ValidationMsg");
                        lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                        lstDtaPntNotIncluded.ClearSelection();
                        return;
                    }
                    for (int i = lstDtaPntNotIncluded.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstDtaPntNotIncluded.Items[i].Selected)
                        {
                            if (lstDtPntIncluded.Items.Count >= AppConstants.DetailViewMaxDataPointAllowed)
                            {
                                lblErrorMsg.Text = Localize("DataPoint_ValidationMsg");
                                lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                                lstDtaPntNotIncluded.ClearSelection();
                                return;
                            }
                            else
                            {
                                lstDtPntIncluded.Items.Add(lstDtaPntNotIncluded.Items[i]);
                                lstDtPntIncluded.ClearSelection();
                                lstDtaPntNotIncluded.Items.Remove(lstDtaPntNotIncluded.Items[i]);
                            }
                        }
                    }
                }
                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = lstDtPntIncluded.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstDtPntIncluded.Items[i].Selected)
                        {
                            lstDtaPntNotIncluded.Items.Add(lstDtPntIncluded.Items[i]);
                            lstDtaPntNotIncluded.ClearSelection();
                            lstDtPntIncluded.Items.Remove(lstDtPntIncluded.Items[i]);
                        }
                    }
                    SortListItem();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void MoveAllDataPointItems(bool isAddAll)
        {
            try
            {
                ClearSearchBoxAndMsg();
                if (isAddAll)// means if you add ALL items to the right box
                {
                    if (lstDtaPntNotIncluded.Items.Count > AppConstants.DetailViewMaxDataPointAllowed
                        || lstDtPntIncluded.Items.Count == AppConstants.DetailViewMaxDataPointAllowed
                        || (lstDtaPntNotIncluded.Items.Count + lstDtPntIncluded.Items.Count) > AppConstants.DetailViewMaxDataPointAllowed)
                    {
                        lblErrorMsg.Text = Localize("DataPoint_ValidationMsg");
                        lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                    for (int i = lstDtaPntNotIncluded.Items.Count - 1; i >= 0; i--)
                    {
                        lstDtPntIncluded.Items.Add(lstDtaPntNotIncluded.Items[i]);
                        lstDtPntIncluded.ClearSelection();
                        lstDtaPntNotIncluded.Items.Remove(lstDtaPntNotIncluded.Items[i]);
                    }
                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = lstDtPntIncluded.Items.Count - 1; i >= 0; i--)
                    {
                        lstDtaPntNotIncluded.Items.Add(lstDtPntIncluded.Items[i]);
                        lstDtaPntNotIncluded.ClearSelection();
                        lstDtPntIncluded.Items.Remove(lstDtPntIncluded.Items[i]);
                    }
                    SortListItem();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void SortListItem()
        {
            List<ListItem> list = new List<ListItem>();

            foreach (ListItem li in lstDtaPntNotIncluded.Items)
            {
                list.Add(li);
            }

            List<ListItem> sorted = list.OrderBy(x => x.Text).ToList();

            lstDtaPntNotIncluded.Items.Clear();
            foreach (ListItem li in sorted)
            {
                lstDtaPntNotIncluded.Items.Add(li);
            }
        }

        #endregion

        #region " List Box Events "

        #region Event List Box
        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            MoveDataPointItems(true);
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            MoveAllDataPointItems(true);
        }

        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            MoveDataPointItems(false);
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            MoveAllDataPointItems(false);
        }

        protected void btnUp_Click(object sender, EventArgs e)
        {
            try
            {
                MoveUp();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnDown_Click(object sender, EventArgs e)
        {
            try
            {
                MoveDown();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        #endregion

        #endregion

        #region " CRUD Operation Events "
        private List<TripDataPointUserAttributeMapping> GetTripDataPointAttributes()
        {
            List<TripDataPointUserAttributeMapping> lstTripDataPoints = new List<TripDataPointUserAttributeMapping>();
            if (lstDtPntIncluded != null && lstDtPntIncluded.Items.Count > 0)
            {
                for (byte i = 0; i < lstDtPntIncluded.Items.Count; i++)
                {
                    lstTripDataPoints.Add(new TripDataPointUserAttributeMapping
                    {
                        IsVisibleOnUI = true,
                        SortOrder = (byte)(i + 1),
                        TripDataPointID = Convert.ToByte(lstDtPntIncluded.Items[i].Value),
                        TripDataPointType = CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER.ToString()
                    });
                }
            }
            return lstTripDataPoints;
        }

        private List<TripPeriodMappingAttributeValues> GetTripPeriodAttributes()
        {
            List<TripPeriodMappingAttributeValues> lstTripDataPoints = new List<TripPeriodMappingAttributeValues>();
            if (ddlDateRange.Items.Count > 0)
            {
                string value1 = GetDateRangeInputValue(ddlDateRange.SelectedItem.Text);
                lstTripDataPoints.Add(new TripPeriodMappingAttributeValues
                {
                    TripPeriodAttributeID = Convert.ToByte(ddlDateRange.SelectedValue),
                    Value1 = value1.Equals("0") ? String.Empty : value1,
                    Value2 = string.Empty,
                    SortOrder = 0,
                    SettingJSON = String.Empty
                });
            }
            return lstTripDataPoints;
        }

        private string GetDateRangeInputValue(string dateRangeSelectedValue)
        {
            string dateRange = string.Empty;

            if (dateRangeSelectedValue.IsIn(AppConstants.LastDaysPeriodAttribute, AppConstants.LastMonthPeriodAttribute, AppConstants.LastTripPeriodAttribute))
            {
                dateRange = txtDateRngInput.Text;
            }
            else
            {
                dateRange = "0";
            }

            return dateRange;
        }

        public List<PropertyIds> GetSelectedPropertyGroups()
        {
            List<PropertyIds> selectedPropertyGroups = new List<PropertyIds>();
            var propertiesSelected = ddlPropertyGroup.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (propertiesSelected > 0)
            {
                foreach (ListItem item in ddlPropertyGroup.Items)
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

        private List<TripConfigurationSetting> GetTripConfigurationSetting(List<PropertyIds> propertyIds, List<RatingIds> ratingIds)
        {
            List<TripConfigurationSetting> tripConfigurationSettings = new List<TripConfigurationSetting>();
            if (propertyIds.Count > 0)
            {
                foreach (var propertyId in propertyIds)
                {
                    tripConfigurationSettings.Add(

                        new TripConfigurationSetting
                        {
                            SettingKey = AppConstants.SummaryViewPropertySettingKey,
                            SettingValue = propertyId.PropertyId.ToString(),
                            TripConfigurationType = CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER
                        });
                }
            }

            if (ratingIds.Count > 0)
            {
                foreach (var ratingId in ratingIds)
                {
                    tripConfigurationSettings.Add(

                        new TripConfigurationSetting
                        {
                            SettingKey = AppConstants.SummaryViewRatingSettingKey,
                            SettingValue = ratingId.RatingId.ToString(),
                            TripConfigurationType = CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER
                        });
                }
            }
            return tripConfigurationSettings;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string errorMsg = string.Empty;
                if (!ValidateTripDetailData(out errorMsg))
                {
                    lblErrorMsg.Text = errorMsg;
                    lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                else
                {
                    if (!IsTripDetailedChanged())
                    {
                        lblErrorMsg.Text = Localize("NoChangeTo_Save");
                        lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                    InsertUpdateTripDetailData(CreateTripDetailData());
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        private bool ValidateTripDetailData(out string errorMsg)
        {
            bool isValidated = true;
            errorMsg = string.Empty;
            if (GetSelectedPropertyGroups().Count == 0)
            {
                isValidated = false;
                errorMsg = Localize("Property_ValidationMsg");
                return isValidated;
            }
            if (GetSelectedRatingTypes().Count == 0)
            {
                isValidated = false;
                errorMsg = Localize("Rating_ValidationMsg");
                return isValidated;
            }
            string dateRangeVlue = GetDateRangeInputValue(ddlDateRange.SelectedItem.Text);
            if (string.IsNullOrEmpty(dateRangeVlue) && !dateRangeVlue.Equals("0"))
            {
                isValidated = false;
                errorMsg = Localize("DateRange_ValidationMsg");
                return isValidated;
            }
            if (!string.IsNullOrEmpty(dateRangeVlue))
            {
                int dateRangeVal = Convert.ToInt16(dateRangeVlue);
                //Last trips(Range 1 - 999), Last days(Range 1 - 550), Last months(Range 1 - 18)
                if (ddlDateRange.SelectedItem.Text.Equals(AppConstants.LastDaysPeriodAttribute)
                    && dateRangeVal > AppConstants.DetailViewMaxLastDaysAllowed)
                {
                    isValidated = false;
                    errorMsg = Localize("DayRange_IsValidMsg");
                    return isValidated;
                }
                if (ddlDateRange.SelectedItem.Text.Equals(AppConstants.LastMonthPeriodAttribute)
                    && dateRangeVal > AppConstants.DetailViewMaxLastMonthAllowed)
                {
                    isValidated = false;
                    errorMsg = Localize("MonthRange_IsValidMsg");
                    return isValidated;
                }
                if (dateRangeVal.Equals(0) &&
                    (ddlDateRange.SelectedItem.Text.Equals(AppConstants.LastMonthPeriodAttribute) ||
                    ddlDateRange.SelectedItem.Text.Equals(AppConstants.LastDaysPeriodAttribute) ||
                    ddlDateRange.SelectedItem.Text.Equals(AppConstants.LastTripPeriodAttribute)
                    ))
                {
                    isValidated = false;
                    errorMsg = Localize("DateRange_NotAllowZero");
                    return isValidated;
                }
            }
            if (lstDtPntIncluded.Items.Count == 0)
            {
                isValidated = false;
                errorMsg = Localize("DataPoint_IsValidMsg");
                return isValidated;
            }
            return isValidated;
        }

        private TripDetailedView CreateTripDetailData()
        {
            TripDetailedView tripDetailedView = new TripDetailedView();
            try
            {
                tripDetailedView.UserID = null;
                tripDetailedView.TripConfigurationSettings = GetTripConfigurationSetting(GetSelectedPropertyGroups(), GetSelectedRatingTypes());
                tripDetailedView.PeriodAttributeValues = GetTripPeriodAttributes();
                tripDetailedView.DataPointAttributeValues = GetTripDataPointAttributes();
                tripDetailedView.CreatedBy = SessionUserId;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return tripDetailedView;
        }

        #endregion

        #region " API Functions "

        private void GetTripDetailByType()
        {
            try
            {
                TripDetailedView tripDetailedView = ApiHelper.RestApiAccess.GetTripDetailByType(CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER, true, true, true);
                BindAndResetPageControls(tripDetailedView);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void InsertUpdateTripDetailData(TripDetailedView tripDetailedView)
        {
            try
            {
                long result = ApiHelper.RestApiAccess.CreateUpdateTripDetail(tripDetailedView);
                if (result == -1)
                {
                    lblErrorMsg.Text = Localize("TripSaved");
                    lblErrorMsg.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                    lblErrorMsg.Text = Localize("Error_InSaving");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        #endregion

    }
}