using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Drawing;
using BUSINESS.Utitlity;
using Ati.Buckets.Models.BO;
using ATI.Loyalty.Models.Enums;
using ATI.Loyalty.WebApp.Utils;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.Entity;
using System.Collections.Generic;
using ATI.Loyalty.WebApp.CommonHelper;
using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.Common.Shared.Utilities;
using Ati.Buckets.Models.BO.TripConfiguration;
using CommonShared = ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Models.BO.Config.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using Ati.Buckets.Models.BO.TripConfiguration.TripSummaryView;
using ATI.Loyalty.Models.BO.Config.TripConfiguration.SearchOption;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_TripSummaryView : BaseUserControl
    {
        #region Variables, Constants and ViewState

        private GroupPermissionInfo groupPermission = null;
        private long PlayerID => Convert.ToInt64(Session["PlayerId"]);
        private List<BucketViewInfo> _bucketViewCollection => BucketApiHandler.ApiAccess.GetAllBucketViews();
        private int UniversalPromoBucketViewId => _bucketViewCollection.FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture))?.Id ?? 0;

        private List<TripDataPoints> DataPoints
        {
            get => (ViewState["TripDataPoints"] != null) ? (List<TripDataPoints>)ViewState["TripDataPoints"] : null;
            set => ViewState["TripDataPoints"] = value;
        }

        private List<RatingType> RatingTypes
        {
            get => (ViewState["RatingTypes"] != null) ? (List<RatingType>)ViewState["RatingTypes"] : null;
            set => ViewState["RatingTypes"] = value;
        }

        private List<PropertyGroups> PropertyGroups
        {
            get => (ViewState["PropertyGroups"] != null) ? (List<PropertyGroups>)ViewState["PropertyGroups"] : null;
            set => ViewState["PropertyGroups"] = value;
        }

        private List<PlayerTripDetail> PlayerTripSummary
        {
            get => (ViewState["PlayerTripSummary"] != null) ? (List<PlayerTripDetail>)ViewState["PlayerTripSummary"] : null;
            set => ViewState["PlayerTripSummary"] = value;
        }
        
        private int PrecisionValue
        {
            get
            {
                int precisionValue = 4;
                if (Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] != null)
                {
                    var cacheTripSumaryView = (CacheTripSummaryViewConfig)Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG];
                    if (cacheTripSumaryView != null
                      && cacheTripSumaryView.TripSummaryView != null
                      && cacheTripSumaryView.TripSummaryView.TripConfigurationSettings != null)
                    {
                        var settingValue = cacheTripSumaryView.TripSummaryView.TripConfigurationSettings.FirstOrDefault(t => t.SettingKey.Equals(AppConstants.PrecisionSettingKey))?.SettingValue;
                        if (int.TryParse(settingValue, out int precision))
                        {
                            precisionValue = precision;
                        }
                    }
                }
                return precisionValue;
            }
        }



        #endregion

        #region UserControl Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (groupPermission != null) //TODO : To add VIEWTRIPSUMMARY Permission.
            {
                if (!IsPostBack)
                {
                    BindRatingTypes();
                    BindPropertyGroup();
                    SetSelectedPropertyAndRatingType();
                    //GenerateTripNewGrid();  //TODO : This function fills dummy data, to be removed.
                    PlayerTripSummaryViewGrid(); 
                }
            }                        
        }

        #endregion

        private void BindPropertyGroup()
        {
            try
            {
                List<PropertyGroups> properties = new List<PropertyGroups>();
                if (PropertyGroups == null || PropertyGroups.Count == 0)
                {
                    PropertyGroups = ApiHelper.RestApiAccess.GetAllPropertyGroups(true)?.Where(x => x.Active).ToList();
                }
                properties.AddRange(PropertyGroups);

                lstPropertyTrip.Items.Clear();
                if (properties != null && properties.Count != 0)
                {
                    lstPropertyTrip.DataSource = properties.OrderBy(p => p.Name);
                    lstPropertyTrip.DataTextField = CommonShared.GlobalConstants.NAME;
                    lstPropertyTrip.DataValueField = CommonShared.GlobalConstants.ID;
                    lstPropertyTrip.DataBind();
                }

                foreach (ListItem item in lstPropertyTrip.Items)
                {
                    if (item.Value != "-1")
                    {
                        List<Property> PropertyGroupsProperties = PropertyGroups.FirstOrDefault(p => p.ID.Equals(Convert.ToInt32(item.Value)))?.PropertyGroupsProperties;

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
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        private void BindRatingTypes()
        {
            try
            {
                if (RatingTypes == null || RatingTypes.Count == 0)
                {
                    RatingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();
                }
                RatingTypes.RemoveAll(x => x.RatingTypeName == AppConstants.ManSlotRatingType
                || x.RatingTypeName == AppConstants.ManTableRatingType
                || x.RatingTypeName == AppConstants.CardSpendRatingType
                || x.RatingTypeName == AppConstants.VoidTableRatingType
                || x.RatingTypeName == AppConstants.OtherRatingType);

                lstRatingType.Items.Clear();
                if (RatingTypes != null && RatingTypes.Count != 0)
                {
                    lstRatingType.DataSource = RatingTypes;
                    lstRatingType.DataTextField = AppConstants.RatingDataField;
                    lstRatingType.DataValueField = AppConstants.RatingValueField;
                    lstRatingType.DataBind();
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        private void SetSelectedPropertyAndRatingType()
        {
            try
            {
                TripSummaryView tripSummaryView = GetTripSummaryViewConfiguration();

                if (tripSummaryView != null)
                {
                    List<TripConfigurationSetting> properties = (tripSummaryView.TripConfigurationSettings?.Where(x => x.SettingKey == AppConstants.PropertySettingKey)).ToList();
                    List<TripConfigurationSetting> ratings = (tripSummaryView.TripConfigurationSettings?.Where(x => x.SettingKey == AppConstants.RatingSettingKey)).ToList();

                    foreach (var property in properties)
                    {
                        foreach (ListItem propertylistItem in lstPropertyTrip.Items)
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
                        foreach (ListItem ratingType in lstRatingType.Items)
                        {
                            if (rating.SettingValue == ratingType.Value)
                            {
                                ratingType.Selected = true;
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        protected void btnTripData_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "Trip Data";
            string pageName = "TripData";
            string popupHeight = "400px";

            Session["TripDataPointType"] = "S";
            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','lg','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnComparisionPeriod_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "Comparison Period";
            string pageName = "ComparisionPeriods";
            string popupHeight = "400px";

            Session["TripPrdAttributeType"] = CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER;
            Session["ShowPopertyRatingPanel"] = false;
            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','lg','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        #region DataSet generate and grid view binding.               

        protected void gvTripList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            Session["IsRedirect"] = true;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {                
                SetRedColorForNegativeValuesInCell(e.Row);
                if (e.Row.Cells[0].Text == "Property")
                {
                    for (int i = 1; i < gvTripList.Columns.Count; i++)
                    {
                        String[] arrOfStr = e.Row.Cells[i].Text.Split('-');
                        if (arrOfStr != null && arrOfStr.Length > 1)
                        {
                            e.Row.Cells[i].Text = arrOfStr[0];
                            e.Row.Cells[i].ToolTip = arrOfStr[1];                          
                        }
                    }
                }
                if (e.Row.Cells[0].Text == "Number Of Trips")
                {
                    for (int i = 1; i < gvTripList.Columns.Count; i++)
                    {
                        HyperLink hpc = new HyperLink();
                        hpc.Text = e.Row.Cells[i].Text;
                        hpc.ForeColor = Color.Blue;
                        hpc.NavigateUrl = "../DashBoardTrips.aspx?UPlayerId=" + Session[CommonShared.GlobalConstants.UniversalPlayerId_Str] + "&PlayerId=" + Session[CommonShared.GlobalConstants.PLAYER_ID] + "&";
                        e.Row.Cells[i].Controls.Add(hpc);
                    }
                }
                if (e.Row.Cells[0].Text == "Total Actual Win/Loss")
                {                    
                    e.Row.Cells[0].ID = "trActualWin";
                    e.Row.Cells[0].AddCssClass("fa fa-caret-down");
                    string NumberofRows = "2";
                    e.Row.Cells[0].Attributes.Add("onclick", "ToggleGridView(trActualWin, " + NumberofRows + ");");
                }
                if (e.Row.Cells[0].Text == "Slots" || e.Row.Cells[0].Text == "Table Games" || e.Row.Cells[0].Text == "Race &amp; SportsBook")
                {
                    for (int i = 0; i < gvTripList.Columns.Count; i++)
                    {
                        if (i == 0)
                        {
                            e.Row.Cells[i].HorizontalAlign = HorizontalAlign.Center;
                        }
                        else
                        {
                            e.Row.Cells[i].HorizontalAlign = HorizontalAlign.Left;
                        }
                        e.Row.Cells[i].Font.Italic = true;
                        e.Row.Cells[i].BorderStyle = BorderStyle.None;
                        e.Row.Cells[i].BorderWidth = 0;
                        e.Row.Cells[i].Style.Add("padding-left", "40px;");

                    }
                }
            }
        }

        /// <summary>
        /// Method to show red color in negative cell value.
        /// </summary>
        /// <param name="gridViewRow"></param>
        private void SetRedColorForNegativeValuesInCell(GridViewRow gridViewRow)
        {
            try
            {
                if(gridViewRow != null)
                {
                    for (int i = 1; i < gvTripList.Columns.Count; i++)
                    {
                        decimal n;
                        bool isNumeric = decimal.TryParse(gridViewRow.Cells[i].Text, out n);
                        if (isNumeric)
                        {
                            if (n < 0)
                            {
                                gridViewRow.Cells[i].ForeColor = Color.Red;
                            }
                        }
                    }
                }                             
            }
            catch(Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        private void ResetGridView()
        {
            gvTripList.Columns.Clear();
            gvTripList.DataSource = null;
            gvTripList.DataBind();
            gvTripList.Visible = true;
        }

        private void PlayerTripSummaryViewGrid()
        {
            DataSet ds = new DataSet();
            try
            {
                ResetGridView();
                ds = GenerateDataSetForGrid();

                DataTable mainDataset = ds.Tables[0];
                for (int i = 0; i < mainDataset.Columns.Count; i++)
                {                    
                    gvTripList.Columns.Add(new BoundField() { HeaderText = mainDataset.Columns[i].ColumnName, DataField = mainDataset.Columns[i].ColumnName });                    
                }                
                gvTripList.DataSource = mainDataset;
                gvTripList.DataBind();
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }        

        /// <summary>
        /// Method to generate gridview data.
        /// </summary>
        /// <returns></returns>
        private DataSet GenerateDataSetForGrid()
        {
            DataSet dsPlayersTripsDetails = new DataSet();
            DataTable playerTripsDT = new DataTable();
            DataTable ratingsDT = new DataTable();
            DateTime tripEndDate = DateTime.Now;
            DateTime tripStartDate = DateTime.Now;
            try
            {
                TripSummaryView tripSummaryViewConfiguration = GetTripSummaryViewConfiguration();

                List<TripDataPoints> tripDataPoints = null;
                playerTripsDT = AddingRows(tripSummaryViewConfiguration, playerTripsDT, out tripDataPoints);

                List<TripPeriodAttributes> tripPeriodMappings = GetAllComparisionPeriod();
                foreach (var periodAttributes in tripSummaryViewConfiguration.PeriodAttributeValues)
                {
                    TripPeriodAttributes tripPeriodDetail = tripPeriodMappings
                        .Where(x => x.TripPeriodAttributeID == periodAttributes.TripPeriodAttributeID).FirstOrDefault();

                    string columnHeader = GetColumnHeader(tripPeriodDetail.TripPeriodAttributeDisplayName, periodAttributes.Value1);
                    if (!string.IsNullOrEmpty(columnHeader))
                    {
                        playerTripsDT.Columns.Add(columnHeader);
                    }

                    (DateTime fromDate, DateTime toDate) = GetDateRange(tripPeriodDetail.TripPeriodAttributeDisplayName, periodAttributes.Value1, tripStartDate, tripEndDate);

                    if (fromDate < tripStartDate)
                    {
                        tripStartDate = fromDate;
                    }
                    tripEndDate = toDate;
                }

                GetPlayerTripSummary(tripStartDate, tripEndDate);

                if (PlayerTripSummary != null && PlayerTripSummary.Count > 0)
                {
                    int precision = PrecisionValue;
                    List<PlayerTripDetail> periodicalTripDetail = new List<PlayerTripDetail>();
                    foreach (var periodAttributes in tripSummaryViewConfiguration.PeriodAttributeValues)
                    {
                        TripPeriodAttributes tripPeriodDetail = tripPeriodMappings.Where(x => x.TripPeriodAttributeID == periodAttributes.TripPeriodAttributeID).FirstOrDefault();

                        (DateTime fromDate, DateTime toDate) = GetDateRange(tripPeriodDetail.TripPeriodAttributeDisplayName, periodAttributes.Value1, tripStartDate, tripEndDate);

                        string columnHeader = GetColumnHeader(tripPeriodDetail.TripPeriodAttributeDisplayName, periodAttributes.Value1);

                        if (tripPeriodDetail.TripPeriodAttributeDisplayName == AppConstants.LastTripPeriodAttribute)
                        {
                            List<PlayerTripDetail> distinctTrips = PlayerTripSummary
                                .DistinctBy(x => x.TripNumber)
                                .Take(Convert.ToInt32(periodAttributes.Value1))
                                .OrderBy(x => x.TripNumber)
                                .ToList();


                            if (!distinctTrips.IsNullOrEmpty())
                            {
                                periodicalTripDetail = PlayerTripSummary
                                    .Where(x =>
                                    (x.TripStartDTO >= distinctTrips.First().TripStartDTO &&
                                     x.TripEndDTO <= distinctTrips.Last().TripEndDTO))
                                    .ToList();
                            }
                        }
                        else
                        {
                            periodicalTripDetail = PlayerTripSummary
                                .Where(x => (x.TripStartDTO >= fromDate && x.TripEndDTO <= toDate))
                                .ToList();

                            if(tripPeriodDetail.TripPeriodAttributeDisplayName == AppConstants.CURRENT_TRIP)
                            {
                                periodicalTripDetail = periodicalTripDetail.Where(x => x.TripStatusID == (int)TripStatus.Open).ToList();
                            }
                        }

                        if (!periodicalTripDetail.IsNullOrEmpty())
                        {                        
                            var ratingTypeGrouped = periodicalTripDetail.GroupBy(x => x.RatingTypeName).ToList();
                            foreach (var dataPoint in tripDataPoints)
                            {
                                string seachExpression = dataPoint.TripDataPointName.Trim() == TripDataPointsConstants.NUMBER_OF_RATED_DAYS ? dataPoint.TripDataPointDisplayName
                                    : $"Total {dataPoint.TripDataPointDisplayName}";

                                DataRow[] foundRow = playerTripsDT.Select($"[{Localize("TRIP_DATA")}]='{seachExpression}'");
                                if (foundRow != null && foundRow.Length > 0)
                                {
                                    foundRow[0][columnHeader] = CurrencyHelper.GetFormattedAmount(string.Empty,GetTotalValue(periodicalTripDetail, dataPoint.TripDataPointName, columnHeader, ratingTypeGrouped, ratingsDT),precision);
                                }
                            }

                            (string propCode, string propName) = GetProperty(periodicalTripDetail);
                            DataRow[] propertyRow = playerTripsDT.Select($"[{Localize("TRIP_DATA")}]='{Localize("PROPERTY")}'");
                            propertyRow[0][columnHeader] = propCode;
                            DataRow[] dateRow = playerTripsDT.Select($"[{Localize("TRIP_DATA")}]='{Localize("DATE_COLUMN")}'");
                            dateRow[0][columnHeader] = $"{fromDate.ToShortDateString()}-{toDate.ToShortDateString()}";
                        }                        
                    }
                }
                dsPlayersTripsDetails.Tables.Add(playerTripsDT);
                dsPlayersTripsDetails.Tables.Add(ratingsDT);

            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
            return dsPlayersTripsDetails;
        }

        private TripSummaryView GetTripSummaryViewConfiguration()
        {
            TripSummaryView tripSummaryViewConfiguration;
            if (Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] != null)
            {
                var cacheTripSumaryView = (CacheTripSummaryViewConfig)Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG];
                if (cacheTripSumaryView != null)
                {
                    tripSummaryViewConfiguration = cacheTripSumaryView.TripSummaryView;
                }
                else
                {
                    tripSummaryViewConfiguration = ApiHelper.RestApiAccess.GetTripViews(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER, true, true, true);
                    Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] = new CacheTripSummaryViewConfig() { CachedTime = DateTime.Now, TripSummaryView = tripSummaryViewConfiguration };
                }
            }
            else
            {
                tripSummaryViewConfiguration = ApiHelper.RestApiAccess.GetTripViews(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER, true, true, true);
                Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] = new CacheTripSummaryViewConfig() { CachedTime = DateTime.Now, TripSummaryView = tripSummaryViewConfiguration };
            }

            return tripSummaryViewConfiguration;
        }

        private DataTable AddingRows(TripSummaryView tripSummaryViewConfiguration, DataTable dataTable, out List<TripDataPoints> tripDataPoints)
        {
            tripDataPoints = new List<TripDataPoints>();
            dataTable.Columns.Add(Localize("TRIP_DATA"));
            DataRow row = dataTable.NewRow();
            row[Localize("TRIP_DATA")] = Localize("PROPERTY");
            dataTable.Rows.Add(row);
            row = dataTable.NewRow();
            row[Localize("TRIP_DATA")] = Localize("DATE_COLUMN");
            dataTable.Rows.Add(row);
            tripDataPoints = ConfiguredDataPointsName(tripSummaryViewConfiguration.DataPointAttributeValues);
            foreach (var points in tripDataPoints)
            {
                row = dataTable.NewRow();
                row[Localize("TRIP_DATA")] = points.TripDataPointName.Trim() == TripDataPointsConstants.NUMBER_OF_RATED_DAYS? points.TripDataPointDisplayName : $"Total {points.TripDataPointDisplayName}";
                dataTable.Rows.Add(row);
            }

            return dataTable;
        }

        private string GetColumnHeader(string columnName, string dynamicValue)
        {
            string columnHeader;
            switch (columnName)
            {
                case AppConstants.LastTripPeriodAttribute:
                    columnHeader = $"Last {dynamicValue} Trip";
                    break;
                case AppConstants.LastMonthPeriodAttribute:
                    columnHeader = $"Last {dynamicValue} Month";
                    break;
                case AppConstants.LastDaysPeriodAttribute:
                    columnHeader = $"Last {dynamicValue} Day";
                    break;
                case AppConstants.MTD:
                    columnHeader = columnName;
                    break;
                case AppConstants.YTD:
                    columnHeader = columnName;
                    break;
                case AppConstants.LTD:
                    columnHeader = columnName;
                    break;
                case AppConstants.CURRENT_TRIP:
                    columnHeader = columnName;
                    break;
                default:
                    columnHeader = string.Empty;
                    break;
            }
            return columnHeader;
        }

        private (DateTime, DateTime) GetDateRange(string periodAttribute, string dynamicValue, DateTime tripStartDate, DateTime tripEndDate)
        {
            DateTime currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[CommonShared.GlobalConstants.DEFAULTPROP]));
            tripEndDate = currentPropertyDateTime;
            DateTime startDate = currentPropertyDateTime;
            switch (periodAttribute)
            {
                case AppConstants.LTD:
                case AppConstants.CURRENT_TRIP:
                case AppConstants.LastTripPeriodAttribute:
                    startDate = currentPropertyDateTime.AddMonths(-AppConstants.MaxMonthAllowed);
                    break;
                case AppConstants.LastMonthPeriodAttribute:
                    startDate = currentPropertyDateTime.AddMonths(-Convert.ToInt32(dynamicValue));
                    break;
                case AppConstants.LastDaysPeriodAttribute:
                    startDate = currentPropertyDateTime.AddDays(-Convert.ToInt32(dynamicValue));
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

        private decimal GetTotalValue(List<PlayerTripDetail> playerTripSummaryView, string dataPoint,string periodAttribute,
            List<IGrouping<string, PlayerTripDetail>> ratingWisePlayerDetails, DataTable ratingsDataTable)
        {
            decimal? result = 0;

            switch (dataPoint.Trim())
            {
                case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                    result = playerTripSummaryView.Sum(x => x.ActualWinORLoss);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.ACTUAL_WIN_LOSS, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.ActualWinORLoss).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.SPEND:
                    result = playerTripSummaryView.Sum(x => x.Spend);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.SPEND, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.Spend).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.ADS:
                    result = playerTripSummaryView.Sum(x => x.AvgDailySpend);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.ADS, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.AvgDailySpend).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.THEO:
                    result = playerTripSummaryView.Sum(x => x.Theo);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow =RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.THEO, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.Theo).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_THEO:
                    result = playerTripSummaryView.Sum(x => x.AvgDailyTheo);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.AVERAGE_DAILY_THEO, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.AvgDailyTheo).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_WIN:
                    result = playerTripSummaryView.Sum(x => x.AvgDailyWin);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.AVERAGE_DAILY_WIN, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.AvgDailyWin).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.TIME_PLAYED:
                    result = playerTripSummaryView.Sum(x => x.TimePlayed);
                    break;

                case TripDataPointsConstants.COIN_IN:
                    result = playerTripSummaryView.Sum(x => x.CoinIn);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.COIN_IN, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.CoinIn).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.BUY_IN:
                    result = playerTripSummaryView.Sum(x => x.BuyIn);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.BUY_IN, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.BuyIn).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.AVERAGE_BET:
                    result = playerTripSummaryView.Sum(x => x.AverageBet);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.AVERAGE_BET, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.AverageBet).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.NUMBER_OF_RATED_DAYS:
                    result = playerTripSummaryView.DistinctBy(x => x.TripNumber).Sum(x => x.NumberOfDays);
                    break;

                case TripDataPointsConstants.UNIVERSAL_PROMO_ADJUSTED:
                    result = playerTripSummaryView.Sum(x => x.UniversalPromoAdjusted);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.UNIVERSAL_PROMO_ADJUSTED, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.UniversalPromoAdjusted).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;


                case TripDataPointsConstants.TIER_POINTS_ADJUSTMENT:
                    result = playerTripSummaryView.Sum(x => x.TierPointsAdjustment);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.TIER_POINTS_ADJUSTMENT, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.TierPointsAdjustment).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.COMP_DOLLERS_USED:
                    result = playerTripSummaryView.Sum(x => x.CompDollarsUsed);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.COMP_DOLLERS_USED, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.CompDollarsUsed).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.DISCRETIONARY_COMPS:
                    result = playerTripSummaryView.Sum(x => x.DiscretionaryComps);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.DISCRETIONARY_COMPS, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.DiscretionaryComps).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.POINTS_REDEEMED:
                    result = playerTripSummaryView.Sum(x => x.PointsRedeemed);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.POINTS_REDEEMED, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.PointsRedeemed).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.UNIVERSAL_PROMO_REDEEMED:
                    result = playerTripSummaryView.Sum(x => x.UniversalPromoRedeemed);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.UNIVERSAL_PROMO_REDEEMED, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.UniversalPromoRedeemed).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.OFFER_REDEEMED:
                    result = playerTripSummaryView.Sum(x => x.OfferRedeemed);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.OFFER_REDEEMED, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.OfferRedeemed).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.BUCKET_AWARD_REDEEMED:
                    result = playerTripSummaryView.Sum(x => x.BucketAwardRedeemed);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.BUCKET_AWARD_REDEEMED, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.BucketAwardRedeemed).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;

                case TripDataPointsConstants.PRIZE_REDEEMED:
                    result = playerTripSummaryView.Sum(x => x.PrizeRedeemed);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.PRIZE_REDEEMED, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.PrizeRedeemed).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;
                case TripDataPointsConstants.POINTS_EARNED:
                    result = playerTripSummaryView.Sum(x => x.PointsEarned);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.POINTS_EARNED, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.PointsEarned).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;
                case TripDataPointsConstants.EARNED_TIER_POINTS:
                    result = playerTripSummaryView.Sum(x => x.TierPointsEarned);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        DataRow dataRow = RatingBasedCalculation(item, ratingsDataTable, TripDataPointsConstants.EARNED_TIER_POINTS, periodAttribute);
                        dataRow[AppConstants.TotalValue] = (item.Select(x => x.TierPointsEarned).Sum());
                        ratingsDataTable.Rows.Add(dataRow);
                    }
                    break;
                default:
                    break;
            }
            return Convert.ToDecimal(result);
        }

        private List<TripPeriodAttributes> GetAllComparisionPeriod()
        {
            List<TripPeriodAttributes> lstTripPeriodAttributes = ApiHelper.RestApiAccess.GetAllPeriodAttributes(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER);
            return lstTripPeriodAttributes;
        }

        private List<TripDataPoints> ConfiguredDataPointsName(List<TripDataPointUserAttributeMapping> dataPointAttributeValues)
        {
            List<TripDataPoints> dataPointsToDisplay = null;

            if (DataPoints == null || DataPoints.Count == 0)
            {
                DataPoints = ApiHelper.RestApiAccess.GetAllTripDataPoints(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER);
            }

            if (DataPoints != null)
            {
                dataPointsToDisplay = DataPoints
                       .Where(x => dataPointAttributeValues.Any(y => y.TripDataPointID == x.TripDataPointID)).ToList();
            }

            return dataPointsToDisplay;
        }

        private TripDataSearchOption GetTripSearchOption(DateTime fromDate, DateTime toDate)
        {           
            return new TripDataSearchOption()
            {
                PlayerID = PlayerID,
                PromoBucketViewID = (short)UniversalPromoBucketViewId,
                FromDate = fromDate,
                ToDate = toDate,
                UseGamingDate = StaticGlobalInfo.objConfigInfo.UseGamingDateForTrips,
                Properties = GetSelectedProperties(),
                TripDataPoints = GetSelectedDataPoints(),
                RatingTypes = GetSelectedRatingTypes()
            };
        }

        public List<Property> GetSelectedProperties()
        {
            List<Property> selectedProperties = new List<Property>();
            foreach (ListItem item in lstPropertyTrip.Items)
            {
                if (item.Selected && long.TryParse(item.Value, out long pgroupId))
                {
                    var propertyGroup = PropertyGroups.FirstOrDefault(p => p.ID.Equals(pgroupId));
                    selectedProperties.Add(new Property()
                    {
                        PropertyGroupId = propertyGroup.TransactionPropertyGroupID,
                        PropertyId = propertyGroup.PropertyGroupsProperties.FirstOrDefault().PropertyId,
                    });
                }
            }
            return selectedProperties;
        }

        public List<RatingType> GetSelectedRatingTypes()
        {
            List<RatingType> selectedRatingTypes = new List<RatingType>();
            var ratingsSelected = lstRatingType.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (ratingsSelected > 0)
            {
                foreach (ListItem item in lstRatingType.Items)
                {
                    if (item.Selected)
                    {
                        RatingType ratingIds = new RatingType { RatingTypeID = Convert.ToInt32(item.Value) };
                        selectedRatingTypes.Add(ratingIds);
                    }
                }
            }
            return selectedRatingTypes;
        }

        private List<TripDataPointUserAttributeMapping> GetSelectedDataPoints()
        {
            var dataPoints = new List<TripDataPointUserAttributeMapping>();
            TripSummaryView tripSummaryView = GetTripSummaryViewConfiguration();
            if (tripSummaryView != null
               && tripSummaryView.DataPointAttributeValues != null && tripSummaryView.DataPointAttributeValues.Count > 0)
            {
                dataPoints = tripSummaryView.DataPointAttributeValues;
            }
            return dataPoints;
        }

        private DataRow RatingBasedCalculation(IGrouping<string, PlayerTripDetail> ratingWisePlayerDetail,DataTable ratingsDataTable,string dataPointName,string periodAttribute)
        {
            if (!ratingsDataTable.Columns.Contains(AppConstants.DataPoint))
            {
                ratingsDataTable.Columns.Add(AppConstants.DataPoint);
                ratingsDataTable.Columns.Add(AppConstants.RatingSettingKey);
                ratingsDataTable.Columns.Add(AppConstants.TotalValue);
                ratingsDataTable.Columns.Add(AppConstants.PeriodAttribute);
            }
            
            DataRow dataRow = ratingsDataTable.NewRow();
            dataRow[AppConstants.DataPoint] = dataPointName.Trim() == TripDataPointsConstants.NUMBER_OF_RATED_DAYS ? dataPointName.Trim() : $"Total {dataPointName.Trim()}";
            dataRow[AppConstants.RatingSettingKey] = ratingWisePlayerDetail.Key;
            dataRow[AppConstants.PeriodAttribute] = periodAttribute;

            return dataRow;
        }

        private (string, string) GetProperty(List<PlayerTripDetail> tripDetails)
        {
            if (tripDetails == null || tripDetails.Count == 0) return (String.Empty, String.Empty);
            List<long> tripPropertyIds = tripDetails.GroupBy(t => t.PropertyID)?.Select(t => t.Key).ToList();
            IEnumerable<Property> porpertyCollection = PropertyGroups.SelectMany(b => b.PropertyGroupsProperties).Distinct();
            List<Property> properties = new List<Property>();

            if (tripPropertyIds == null || tripPropertyIds.Count == 0) return (string.Empty, string.Empty);
            for (int i = 0; i < tripPropertyIds.Count; i++)
            {
                Property property = porpertyCollection.FirstOrDefault(p => p.PropertyId == tripPropertyIds[i]);
                if (property != null
                    && !properties.Any(p => p.PropertyId == property.PropertyId))
                {
                    properties.Add(property);
                }
            }
            string propCode = string.Join(",", properties.Select(p => p.CorpProp));
            string propName = string.Join(",", properties.Select(p => p.PropertyName));
            return (propCode, propName);
        }        

        //TODO : Remove this method as it is not needed, as it fills dummy data to gridview, but can be used for dev testing purpose.
        private void GenerateTripNewGrid()
        {
            gvTripList.Columns.Clear();
            gvTripList.DataSource = null;
            gvTripList.DataBind();

            gvTripList.Visible = true;
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Trip Data", DataField = "TripData" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Last Trip", DataField = "LastTrip" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Last 6 Trip", DataField = "Last6Trip" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Last 1 Month", DataField = "Last1Month" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Last 2 Months", DataField = "Last2Month" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Last 3 Months", DataField = "Last3Month" });
            gvTripList.Columns.Add(new BoundField() { HeaderText = "Last 12 Months", DataField = "Last12Month" });
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("TripData");
            dt.Columns.Add("LastTrip");
            dt.Columns.Add("Last6Trip");
            dt.Columns.Add("Last1Month");
            dt.Columns.Add("Last2Month");
            dt.Columns.Add("Last3Month");
            dt.Columns.Add("Last12Month");
            dt.Rows.Add("Property", "MDL,PHL,XXL-Maryland Live Hotel and Casino,Philly Live Hotel and Casino, Xtra Live Hotel and Casino", "", "MDL- Maryland Live Hotel and Casino ",
                "MDL,PHL,XXL- Maryland Live Hotel and Casino,Philly Live Hotel and Casino,Xtra Live Hotel and Casino", "MDL,PHL,XXL- Maryland Live Hotel and Casino,Philly Live Hotel and Casino," +
                "Xtra Live Hotel and Casino", "MDL,PHL- Maryland Live Hotel and Casino,Philly Live Hotel and Casino");
            dt.Rows.Add("Dates", "01/23/2021-02/23/2021", "01/23/2021-02/23/2021", "01/23/2021-02/23/2021", "01/23/2021-02/23/2021", "01/23/2021-02/23/2021", "01/23/2021-02/23/2021");
            dt.Rows.Add("Rated Days", "3 days", "27 days", "5 days", "4 days", "6 days", "8 days");
            dt.Rows.Add("Number Of Trips", "1 trips", "6 trips", "4 trips", "3 trips", "2 trips", "5 Trips");
            dt.Rows.Add("Time Played", "10.43", "60.23", "14.34", "12.98", "15.84", "17.98");
            dt.Rows.Add("Total Actual Win/Loss", "$123.23", "$12.78", "$4.5", "$98.80", "$356", "$453");
            dt.Rows.Add("Slots", "$250", "$350", "$450", "$150", "$125", "$340");
            dt.Rows.Add("Table Games", "$252", "$353", "$455", "$157", "$128", "$347");
            dt.Rows.Add("Race & SportsBook", "$254", "$354", "$456", "$157", "$129", "$349");
            dt.Rows.Add("Total Theo", "$123.30", "$34.5", "$45.4", "$98.90", "$34.5", "$42.3");
            dt.Rows.Add("ADT", "$123.30", "$34.5", "$45.4", "$98.90", "$34.5", "$36.78");
            dt.Rows.Add("ADW", "$123.30", "$34.5", "$45.4", "$98.90", "$34.5", "$42.34");
            dt.Rows.Add("Comps Used", "$123.30", "$34.5", "$45.4", "$98.90", "$34.5", "$12.34");
            dt.Rows.Add("Discretionary Comps", "$123.30", "$34.5", "$45.4", "$98.90", "$34.5", "$13.24");
            ds.Tables.Add(dt);
            gvTripList.DataSource = dt;
            gvTripList.DataBind();
        }
        
        #region Backend API calls.

        private void GetPlayerTripSummary(DateTime fromDate, DateTime toDate)
        {
            try
            {
                if (PlayerTripSummary == null || PlayerTripSummary.Count == 0)
                {
                    TripDataSearchOption tripDataSearchOption = GetTripSearchOption(fromDate, toDate);
                    PlayerTripSummary = ApiHelper.RestApiAccess.GetPlayerTripSummary(tripDataSearchOption).ToList();
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        #endregion

        #endregion
    }

}