using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripSummaryView;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.ExtendedBucketModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class TripViewsConfiguration : System.Web.UI.Page
    {
        #region Properties

        private GroupPermissionInfo groupPermission = null;
        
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
            }
            else
            {
                Response.Redirect("Error.aspx");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
           
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsValidTripSummaryView())
                {
                    TripSummaryView tripSummaryView = CreateSummaryView();
                    ApiHelper.RestApiAccess.CreateTripViews(tripSummaryView, GetMenuId());
                    ShowMessage(true, "Configuration saved successfully");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private TripSummaryView CreateSummaryView()
        {
            TripSummaryView tripSummaryView = new TripSummaryView();

            List<TripPeriodMappingAttributeValues> lstTripPeriodMappingAttributeValues = new List<TripPeriodMappingAttributeValues>();

            for(byte i = 1; i <= AppConstants.ComparisionPeriodCount; i++)
            {
                TripPeriodMappingAttributeValues tripPeriodMappingAttributeValues = 
                    GetTripPeriodMappingAttributes($"ddlPeriod{i}", $"txtPeriod{i}",i);
                
                if(tripPeriodMappingAttributeValues != null)
                {
                    lstTripPeriodMappingAttributeValues.Add(tripPeriodMappingAttributeValues);
                }
            }

            tripSummaryView.PeriodAttributeValues = new List<TripPeriodMappingAttributeValues>();
            tripSummaryView.PeriodAttributeValues.AddRange(lstTripPeriodMappingAttributeValues);
            tripSummaryView.DataPointAttributeValues = new List<TripDataPointUserAttributeMapping>();
            tripSummaryView.DataPointAttributeValues.AddRange(GetTripDataPointAttributes("lstDisplay"));

            List<PropertyIds> propertyIds  = ucComparisonPeriods.GetSelectedPropertyGroups();
            List<RatingIds> ratingIds = ucComparisonPeriods.GetSelectedRatingTypes();

            tripSummaryView.TripConfigurationSettings = new List<Ati.Buckets.Models.BO.TripConfiguration.TripConfigurationSetting>();

            foreach(var propertyId in propertyIds)
            {
                tripSummaryView.TripConfigurationSettings.Add (

                    new TripConfigurationSetting
                    {
                        SettingKey = AppConstants.SummaryViewPropertySettingKey,
                        SettingValue = propertyId.PropertyId.ToString(),
                        TripConfigurationType= AppConstants.SummaryViewIdentifier
                    });
            }
            foreach (var ratingId in ratingIds)
            {
                tripSummaryView.TripConfigurationSettings.Add(

                    new TripConfigurationSetting
                    {
                        SettingKey = AppConstants.SummaryViewRatingSettingKey,
                        SettingValue = ratingId.RatingId.ToString(),
                        TripConfigurationType = AppConstants.SummaryViewIdentifier
                    });
            }

            string precission = FindTextBoxValue("txtPrecision");
            tripSummaryView.TripConfigurationSettings.Add(

                    new TripConfigurationSetting
                    {
                        SettingKey = AppConstants.SummaryViewPrecisionSettingKey,
                        SettingValue = precission,
                        TripConfigurationType = AppConstants.SummaryViewIdentifier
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

        private TripPeriodMappingAttributeValues GetTripPeriodMappingAttributes(string ddlId, string textBoxId,byte sortOrder)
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
            }
            return tripPeriodMappingAttributeValues;
        }
        private List<TripDataPointUserAttributeMapping> GetTripDataPointAttributes(string lstDisplay)
        {
            List<TripDataPointUserAttributeMapping> lstTripDataPoints  = new List<TripDataPointUserAttributeMapping>();
            ListBox lstBoxDataPoint = FindListBoxItems(ucTripDataPoints,lstDisplay);
            if (lstBoxDataPoint != null && lstBoxDataPoint.Items.Count > 0)
            {
                for(byte i = 0; i< lstBoxDataPoint.Items.Count;i++)
                {
                    lstTripDataPoints.Add(new TripDataPointUserAttributeMapping
                    {
                        IsVisibleOnUI = true,
                        SortOrder = (byte)(i+1),
                        TripDataPointID = Convert.ToByte(lstBoxDataPoint.Items[i].Value),
                        TripDataPointType = AppConstants.SummaryViewIdentifier.ToString()
                    });
                }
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
                ShowMessage(false, "Please select Property.");
                return false;
            }

            if (ratingIds == null || ratingIds.Count == 0)
            {
                ShowMessage(false, "Please select Rating Type.");
                return false;
            }
            if (string.IsNullOrEmpty(precission))
            {
                ShowMessage(false, "Precission should be in range 1-4.");
                return false;
            }

            List<string> selectedPeriods = new List<string>();
            string rangeValue = "";
            for (int i = 1; i <= AppConstants.ComparisionPeriodCount; i++)
            {
                var ddlPeriod = FindDropDownControl($"ddlPeriod{i}");
                if (ddlPeriod.SelectedIndex > 0)
                {
                    selectedPeriods.Add(ddlPeriod.SelectedValue);

                    switch (ddlPeriod.SelectedItem.Text)
                    {
                        case AppConstants.LastDaysPeriodAttribute:
                            rangeValue = FindTextBoxValue($"txtPeriod{i}");
                            if(Convert.ToInt32(rangeValue) > AppConstants.MaxDaysAllowed)
                            {
                                ShowMessage(false, $"Maximum {AppConstants.MaxDaysAllowed} days allowed");
                                return false;
                            }
                            break;

                        case AppConstants.LastMonthPeriodAttribute:
                            rangeValue = FindTextBoxValue($"txtPeriod{i}");
                            if (Convert.ToInt32(rangeValue) > AppConstants.MaxMonthAllowed)
                            {
                                ShowMessage(false, $"Maximum {AppConstants.MaxMonthAllowed} months allowed");
                                return false;
                            }
                            break;
                        case AppConstants.LastTripPeriodAttribute:
                            rangeValue = FindTextBoxValue($"txtPeriod{i}");
                            if (Convert.ToInt32(rangeValue) > AppConstants.MaxTripCountAllowed)
                            {
                                ShowMessage(false, $"Maximum {AppConstants.MaxTripCountAllowed} trips allowed");
                                return false;
                            }
                            break;
                    }
                }
            }

            if (selectedPeriods.Count == 0)
            {
                ShowMessage(false, "At least one comparison period should be selected");
                return false;
            }

            var dataPoints = GetTripDataPointAttributes("lstDisplay");
            if (dataPoints == null || dataPoints.Count == 0)
            {
                ShowMessage(false, "At least one data point should be selected");
                return false;
            }
            else if(dataPoints.Count > AppConstants.MaxDataPointsCount)
            {
                ShowMessage(false, "Maximum 12 datapoints allowed");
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
    }
}