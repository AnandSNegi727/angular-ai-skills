using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripSummaryView;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.UserControls;
using BUSINESS.ExtendedBucketModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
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
                GetSummaryView();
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

           
            TripSummaryView tripSummaryView = CreateSummaryView();
            string req = JsonConvert.SerializeObject(tripSummaryView);
            ApiHelper.RestApiAccess.CreateTripViews(tripSummaryView, GetMenuId());
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        protected void btnOKSypder_Click(object sender, EventArgs e)
        {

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
                        SettingKey = AppConstants.SummaryViewProertySettingKey,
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

        private DropDownList FindDropDownSelectedValue(string ddlId)
        {
            DropDownList ddl = ucComparisonPeriods.FindControl(ddlId) as DropDownList;

            return ddl;
        }

        private ListBox FindListBoxItems(string lstBoxId)
        {
            ListBox lstBox = ucTripDataPoints.FindControl(lstBoxId) as ListBox;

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
            DropDownList ddlPeriod = FindDropDownSelectedValue(ddlId);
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
            ListBox lstBoxDataPoint = FindListBoxItems(lstDisplay);
            if (lstBoxDataPoint != null && lstBoxDataPoint.Items.Count > 0)
            {
                for(byte i = 0; i< lstBoxDataPoint.Items.Count;i++)
                {
                    lstTripDataPoints.Add(new TripDataPointUserAttributeMapping
                    {
                        IsVisibleOnUI = true,
                        SortOrder = (byte)(i+1),
                        TripDataPointID = Convert.ToByte(lstBoxDataPoint.Items[i].Value),
                        TripDataPointType = "S"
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

        private void GetSummaryView()
        {
            // To Do : Working on it will remove once completed
            //TripSummaryView tripSummaryView = ApiHelper.RestApiAccess.GetTripViews(AppConstants.SummaryViewIdentifier, true, true, true);
        }
    }
}