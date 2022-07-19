using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripSummaryView;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.ExtendedBucketModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonShared = ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.Utilities;


namespace ATI.Loyalty.WebApp
{
    public partial class TripViewsConfiguration : BasePage
    {
        #region Properties

        private GroupPermissionInfo groupPermission = null;

        private ICacheUtil _cacheUtil;

        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }

        #endregion

        

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (groupPermission != null && groupPermission.MANAGETRIPDEFINITION)
            {
                if (_cacheUtil == null)
                {
                    _cacheUtil = CacheUtil.GetInstance(ApiHelper.CacheExpirationInSecond());
                }
            }
            else
            {
                Response.Redirect("Error.aspx");
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsValidTripSummaryView())
                {
                    TripSummaryView tripSummaryView = CreateSummaryView();

                    if (IsTripConfigurationChanged(tripSummaryView))
                    {
                        ApiHelper.RestApiAccess.CreateTripViews(tripSummaryView, GetMenuId());
                        _cacheUtil.InsertObjectToCache<TripSummaryView>(AppConstants.TRIP_SUMMARY_VIEW_CACHE_KEY, tripSummaryView);
                        ShowMessage(true, Localize("TripSummaryView_SuccessMessage"));
                    }
                    else
                    {
                        ShowMessage(false, Localize("TripSummaryView_DuplicateData"));
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                ShowMessage(false, Localize("TripSummaryView_UnkonwnError"));
            }
        }

        public TripSummaryView CreateSummaryView()
        {
            TripSummaryView tripSummaryView = new TripSummaryView();

            List<TripPeriodMappingAttributeValues> lstTripPeriodMappingAttributeValues = new List<TripPeriodMappingAttributeValues>();

            for (byte i = 1; i <= AppConstants.ComparisionPeriodCount; i++)
            {
                TripPeriodMappingAttributeValues tripPeriodMappingAttributeValues =
                    GetTripPeriodMappingAttributes($"ddlPeriod{i}", $"txtPeriod{i}", i);

                if (tripPeriodMappingAttributeValues != null)
                {
                    lstTripPeriodMappingAttributeValues.Add(tripPeriodMappingAttributeValues);
                }
            }

            tripSummaryView.PeriodAttributeValues = new List<TripPeriodMappingAttributeValues>();
            tripSummaryView.PeriodAttributeValues.AddRange(lstTripPeriodMappingAttributeValues);
            tripSummaryView.DataPointAttributeValues = new List<TripDataPointUserAttributeMapping>();
            tripSummaryView.DataPointAttributeValues.AddRange(GetTripDataPointAttributes("lstDisplay"));

            List<PropertyIds> propertyIds = ucComparisonPeriods.GetSelectedPropertyGroups();
            List<RatingIds> ratingIds = ucComparisonPeriods.GetSelectedRatingTypes();

            tripSummaryView.TripConfigurationSettings = new List<Ati.Buckets.Models.BO.TripConfiguration.TripConfigurationSetting>();

            foreach (var propertyId in propertyIds)
            {
                tripSummaryView.TripConfigurationSettings.Add(

                    new TripConfigurationSetting
                    {
                        SettingKey = AppConstants.PropertySettingKey,
                        SettingValue = propertyId.PropertyId.ToString(),
                        TripConfigurationType = CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER
                    });
            }
            foreach (var ratingId in ratingIds)
            {
                tripSummaryView.TripConfigurationSettings.Add(

                    new TripConfigurationSetting
                    {
                        SettingKey = AppConstants.RatingSettingKey,
                        SettingValue = ratingId.RatingId.ToString(),
                        TripConfigurationType = CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER
                    });
            }

            string precission = FindTextBoxValue("txtPrecision");
            tripSummaryView.TripConfigurationSettings.Add(

                    new TripConfigurationSetting
                    {
                        SettingKey = AppConstants.PrecisionSettingKey,
                        SettingValue = precission,
                        TripConfigurationType = CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER
                    });

            tripSummaryView.CreatedBy = SessionUserId;

            return tripSummaryView;
        }

        private DropDownList FindDropDownControl(string ddlId)
        {
            DropDownList ddl = ucComparisonPeriods.FindControl(ddlId) as DropDownList;

            return ddl;
        }

        private ListBox FindListBoxItems(UserControl userControl, string lstBoxId)
        {
            ListBox lstBox = userControl.FindControl(lstBoxId) as ListBox;

            return lstBox;
        }

        private string FindTextBoxValue(string textBoxId)
        {
            TextBox textBox = ucComparisonPeriods.FindControl(textBoxId) as TextBox;

            return textBox.Text;
        }

        private TripPeriodMappingAttributeValues GetTripPeriodMappingAttributes(string ddlId, string textBoxId, byte sortOrder)
        {
            TripPeriodMappingAttributeValues tripPeriodMappingAttributeValues = null;
            DropDownList ddlPeriod = FindDropDownControl(ddlId);
            byte ddl1SelectedValue = Convert.ToByte(ddlPeriod.SelectedValue);
            if (ddl1SelectedValue > 0)
            {
                tripPeriodMappingAttributeValues = new TripPeriodMappingAttributeValues();
                tripPeriodMappingAttributeValues.TripPeriodAttributeID = ddl1SelectedValue;
                tripPeriodMappingAttributeValues.SortOrder = sortOrder;
                if (ddlPeriod.SelectedItem.Text.ToString() == AppConstants.LastDaysPeriodAttribute
                    || ddlPeriod.SelectedItem.Text.ToString() == AppConstants.LastMonthPeriodAttribute
                    || ddlPeriod.SelectedItem.Text.ToString() == AppConstants.LastTripPeriodAttribute)
                {
                    tripPeriodMappingAttributeValues.Value1 = FindTextBoxValue(textBoxId);
                }
                else
                {
                    TextBox textBox = ucComparisonPeriods.FindControl(textBoxId) as TextBox;
                    textBox.Text = string.Empty;
                }
            }
            return tripPeriodMappingAttributeValues;
        }
        private List<TripDataPointUserAttributeMapping> GetTripDataPointAttributes(string lstDisplay)
        {
            List<TripDataPointUserAttributeMapping> lstTripDataPoints = new List<TripDataPointUserAttributeMapping>();
            ListBox lstBoxDataPoint = FindListBoxItems(ucTripDataPoints, lstDisplay);
            if (lstBoxDataPoint != null && lstBoxDataPoint.Items.Count > 0)
            {
                for (byte i = 0; i < lstBoxDataPoint.Items.Count; i++)
                {
                    lstTripDataPoints.Add(new TripDataPointUserAttributeMapping
                    {
                        IsVisibleOnUI = true,
                        SortOrder = (byte)(i + 1),
                        TripDataPointID = Convert.ToByte(lstBoxDataPoint.Items[i].Value),
                        TripDataPointType = CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER.ToString()
                    });
                }
            }

            if(lstTripDataPoints.Count > 0)
            {
                lstTripDataPoints = lstTripDataPoints.OrderBy(x => x.SortOrder).ToList();
            }
            return lstTripDataPoints;
        }

        private long GetMenuId()
        {
            long menuId = 0;
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            if (long.TryParse(querystringMenuId, out var menuIdValue) && menuIdValue != 0)
            {
                menuId = menuIdValue;
            }

            return menuId;
        }

        private bool IsValidTripSummaryView()
        {
            lblMessage.Text = string.Empty;
            List<PropertyIds> propertyIds = ucComparisonPeriods.GetSelectedPropertyGroups();
            List<RatingIds> ratingIds = ucComparisonPeriods.GetSelectedRatingTypes();
            string precission = FindTextBoxValue("txtPrecision");

            if (propertyIds == null || propertyIds.Count == 0)
            {
                ShowMessage(false, Localize("TripSummaryView_PropertyNotSelected"));
                return false;
            }

            if (ratingIds == null || ratingIds.Count == 0)
            {
                ShowMessage(false, Localize("TripSummaryView_RatingTypeNotSelected"));
                return false;
            }
            if (string.IsNullOrEmpty(precission))
            {
                ShowMessage(false, Localize("TripSummaryView_PrecissionEmpty"));
                return false;
            }

            List<string> selectedPeriods = new List<string>();
            string rangeValue = "";

            List<KeyValuePair> selectedPeriodList = new List<KeyValuePair>();

            for (int i = 1; i <= AppConstants.ComparisionPeriodCount; i++)
            {
                var ddlPeriod = FindDropDownControl($"ddlPeriod{i}");
                if (ddlPeriod.SelectedIndex > 0)
                {
                    rangeValue = FindTextBoxValue($"txtPeriod{i}");

                    selectedPeriods.Add(ddlPeriod.SelectedValue);

                    selectedPeriodList.Add(new KeyValuePair { Key = ddlPeriod.SelectedItem.Text, Value = rangeValue });

                    switch (ddlPeriod.SelectedItem.Text)
                    {
                        case AppConstants.LastDaysPeriodAttribute:
                            if (string.IsNullOrEmpty(rangeValue) || Convert.ToInt32(rangeValue) < 1 || Convert.ToInt32(rangeValue) > AppConstants.MaxDaysAllowed)
                            {
                                ShowMessage(false, string.Format(Localize("TripSummaryView_MaxDaysAllowed"), AppConstants.MaxDaysAllowed));
                                return false;
                            }
                            break;

                        case AppConstants.LastMonthPeriodAttribute:
                            if (string.IsNullOrEmpty(rangeValue) || Convert.ToInt32(rangeValue) < 1 || Convert.ToInt32(rangeValue) > AppConstants.MaxMonthAllowed)
                            {
                                ShowMessage(false, string.Format(Localize("TripSummaryView_MaxMonthsAllowed"), AppConstants.MaxMonthAllowed));
                                return false;
                            }
                            break;
                        case AppConstants.LastTripPeriodAttribute:
                            if (string.IsNullOrEmpty(rangeValue) || Convert.ToInt32(rangeValue) < 1 || Convert.ToInt32(rangeValue) > AppConstants.MaxTripCountAllowed)
                            {
                                ShowMessage(false, string.Format(Localize("TripSummaryView_MaxCountAllowed"), AppConstants.MaxTripCountAllowed));
                                return false;
                            }
                            break;
                    }
                }
            }

            if (selectedPeriods.Count == 0)
            {
                ShowMessage(false, Localize("TripSummaryView_ComparisionPeriod"));
                return false;
            }

            if (selectedPeriodList != null && selectedPeriodList.Count > 0)
            {
                var groupedPeriodList = selectedPeriodList
                    .GroupBy(u => new { u.Key, u.Value })
                    .Select(grp => grp.ToList())
                    .ToList();

                foreach (var item in groupedPeriodList)
                {
                    if (item.Count > 1)
                    {
                        ShowMessage(false, string.Format(Localize("TripSummaryView_DuplicatePeriodAttributes"), item[0].Key));
                        return false;
                    }
                }
            }

            var dataPoints = GetTripDataPointAttributes("lstDisplay");
            if (dataPoints == null || dataPoints.Count == 0)
            {
                ShowMessage(false, Localize("TripSummaryView_DataPoints"));
                return false;
            }
            else if (dataPoints.Count > AppConstants.MaxDataPointsCount)
            {
                ShowMessage(false, string.Format(Localize("TripSummaryView_DataPointsAllowed"), AppConstants.MaxDataPointsCount));
                return false;
            }

            return true;
        }

        private void ShowMessage(bool isSuccess, string message)
        {
            lblMessage.RemoveCssClass("error");
            lblMessage.RemoveCssClass("success");
            lblMessage.Text = message;

            if (isSuccess)
            {
                lblMessage.AddCssClass("success");
            }
            else
            {
                lblMessage.AddCssClass("error");
            }
        }

        public bool IsTripConfigurationChanged(TripSummaryView tripSummaryView)
        {
            bool IsTripDetailChanged = ucComparisonPeriods.IsTripConfigurationChanged(tripSummaryView);

            return IsTripDetailChanged;
        }
    }
}