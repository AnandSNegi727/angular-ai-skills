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
using System.Web.UI.HtmlControls;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_TripSummaryView : BaseUserControl
    {
        #region Variables, Constants and ViewState

        private const string Total = "Total";        
        private const string Dates = "Dates";
        private const string Days = " days";
        private const string Day = " day";
        private const string NumberOfTripsDisplayName = "Number Of Trips";
        private const string NumberOfTrips = "NumberOfTrips";
        private const string Trip = "Trip";
        private const string Trips = "Trips";
        private const string Month = "Month";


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

        private string CurrencySymbol
        {
            get
            {
                return AppConstants.TRIPS_CURRENCY_SYMBOL;
            }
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

            if (groupPermission != null && groupPermission.VIEWTRIPSUMMARY)
            {
                if (!IsPostBack)
                {
                    Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] = null;
                    lstRatingType.Enabled = false;
                    lstPropertyTrip.Enabled = false;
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
                || x.RatingTypeName == AppConstants.OtherRatingType
                || x.RatingTypeName == AppConstants.Parimutuel);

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

        #region Gridview row bound and cell formatting 
        protected void gvTripList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            Session["IsRedirect"] = true;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {                                
                GridViewCellFormatting(e.Row);
                ExpandableCollapsableTotals(sender, e.Row);
                AlignRatingTypeRows(e.Row);                
            }
        }

        private void AddHyperlinks(GridViewRow gridViewRow)
        {
            try
            {
                string DataPointName = gridViewRow.Cells[0].Text.Replace(" ", string.Empty);
                if (DataPointName == NumberOfTrips)
                {
                    for (int i = 2; i < gvTripList.Columns.Count; i++)
                    {
                        HyperLink hpc = new HyperLink();                        
                        hpc.ForeColor = Color.Blue;

                        if (gridViewRow.Cells[i].Text.Equals("0") || gridViewRow.Cells[i].Text.Equals("&nbsp;"))
                        {
                            hpc.Text = "0 " + Trip;
                        }
                        else
                        {
                            if (gridViewRow.Cells[i].Text.Equals("1"))
                            {
                                hpc.Text = gridViewRow.Cells[i].Text + " " + Trip;
                            }
                            else
                            {
                                hpc.Text = gridViewRow.Cells[i].Text + " " + Trips;
                            }                            
                            var DateRange = GetDateRange(gvTripList.Columns[i].HeaderText, out string Value);
                            hpc.NavigateUrl = "../DashBoardTrips.aspx?UPlayerId=" + Session[CommonShared.GlobalConstants.UniversalPlayerId_Str] + "&PlayerId=" + Session[CommonShared.GlobalConstants.PLAYER_ID] + "&" + AppConstants.IS_TRIP_SUMMARY_NAVIGATION + "=true&" + AppConstants.TRIP_DATE_RANGE + "=" + DateRange + "&" + AppConstants.TRIP_PERIOD_VALUE + "=" + Value;
                        }                                                
                        gridViewRow.Cells[i].Controls.Add(hpc);
                    }
                    Session[AppConstants.TRIP_SUMMARY_SELECTED_PROPERTIES] = GetSelectedProperties();
                    Session[AppConstants.TRIP_SUMMARY_SELECTED_RATING_TYPE] = GetSelectedRatingTypes();
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        private string GetDateRange(string ComparisionPeriod, out string Value)
        {
            Value = string.Empty;
            string DateRange = string.Empty;
            try
            {
                if(ComparisionPeriod.Equals(AppConstants.YTD) || ComparisionPeriod.Equals(AppConstants.MTD) ||
                    ComparisionPeriod.Equals(AppConstants.LTD) || ComparisionPeriod.Equals(AppConstants.CURRENT_TRIP))
                {
                    DateRange = ComparisionPeriod;
                }
                else if(ComparisionPeriod.Contains(Trip) || ComparisionPeriod.Contains(Month) || ComparisionPeriod.Contains(Day))
                {
                    string[] dateRangeArry = ComparisionPeriod.Split(' ');
                    if(dateRangeArry != null && dateRangeArry.Length >= 3)
                    {
                        DateRange = dateRangeArry[0] + " " +dateRangeArry[2];
                        Value = dateRangeArry[1];
                    }
                }                                
            }
            catch(Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
            return DateRange;
        }

        /// <summary>
        /// Add ellipsis code to property codes.
        /// </summary>
        /// <param name="PropertyCodes"></param>
        /// <returns></returns>
        private string AddEllipsisToPropertyRow(string PropertyCodes)
        {
            StringBuilder stringBuilder = new StringBuilder();
            try
            {                
                var PropertyCodesArr = PropertyCodes.Split(',');
                if (PropertyCodesArr != null)
                {
                    for(int i = 0; i < PropertyCodesArr.Length; i++)
                    {
                        if (i == 3)
                        {                            
                            if (stringBuilder.Length > 0)
                            {
                                stringBuilder.Append(" ...");
                            }
                            break;
                        }
                        stringBuilder.Append(", " + PropertyCodesArr[i]);                        
                    }
                    stringBuilder = stringBuilder.Remove(0, 2);
                    stringBuilder.Replace("\n", "").Replace("\r", "");
                }                
            }
            catch(Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
            return stringBuilder.ToString();
        }

        private void AlignRatingTypeRows(GridViewRow gridViewRow)
        {
            try
            {
                if(RatingTypes != null)
                {
                    var matches = RatingTypes.Where(p => p.RatingTypeName.Equals(gridViewRow.Cells[0].Text , StringComparison.CurrentCultureIgnoreCase));
                    if (matches != null && matches.Count() > 0)
                    {
                        for (int i = 0; i < gvTripList.Columns.Count; i++)
                        {                            
                            if (i == 0)
                            {
                                gridViewRow.Cells[i].HorizontalAlign = HorizontalAlign.Center;
                            }  
                            if(i == 1)
                            {
                                gridViewRow.Cells[i].Attributes.Add("class", "hiddencol");
                                continue;
                            }
                            else
                            {
                                gridViewRow.Cells[i].HorizontalAlign = HorizontalAlign.Left;
                            }                              
                            gridViewRow.Cells[i].AddCssClass("ratingrowalign");                                                       
                        }
                        string DataPointName = gridViewRow.Cells[1].Text.Replace("/", "");                        
                        gridViewRow.AddCssClass("tr_" + DataPointName);
                    }
                }                
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        /// <summary>
        /// This method adds Expand and collapse on row containing sub data.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="gridViewRow"></param>
        private void ExpandableCollapsableTotals(object sender, GridViewRow gridViewRow)
        {
            try
            {
                if(gridViewRow != null)
                {                    
                    var DataPointNameArr = gridViewRow.Cells[0].Text.Split(new[] { Total }, StringSplitOptions.None);
                    if(DataPointNameArr != null && DataPointNameArr.Length >= 2)
                    {
                        var DataPointName = DataPointNameArr[1].Replace(" ", string.Empty);                                               
                        var dataSource = ((sender as GridView).DataSource) as DataTable;
                        var newDt = dataSource.Select(string.Format(AppConstants.TYPE + " ='{0}' ", DataPointName));                        
                        if(newDt.Length > 0)
                        {
                            DataPointName = DataPointName.Replace("/", "");
                            gridViewRow.Cells[0].ID = DataPointName;

                            HtmlGenericControl iTag  = new HtmlGenericControl("i");
                            iTag.TagName = "i";
                            iTag.Attributes["class"] = "fa fa-caret-down";
                            gridViewRow.Cells[0].Controls.Add(iTag);

                            HtmlGenericControl spanTag = new HtmlGenericControl("s");
                            spanTag.TagName = "span";
                            spanTag.InnerText = gridViewRow.Cells[0].Text;
                            spanTag.Style.Add("font-weight", "900");                            
                            gridViewRow.Cells[0].Controls.Add(spanTag);

                            string MethodName = "ToggleGridView(" + DataPointName + ");";
                            gridViewRow.Cells[0].Attributes.Add("onclick", MethodName);
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), DataPointName, MethodName, true);
                        }                        
                    }                    
                }                
            }
            catch(Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }        

        /// <summary>
        /// Method to does gridview cell manupulations like setting red color in negative cell value,
        /// adding dot to empty value, setting precision on decimal values,etc.
        /// </summary>
        /// <param name="gridViewRow"></param>
        private void GridViewCellFormatting(GridViewRow gridViewRow)
        {
            try
            {
                if(gridViewRow != null)
                {
                    string DataPointDisplayName = gridViewRow.Cells[0].Text.Replace(" ", string.Empty);
                    switch (DataPointDisplayName)
                    {
                        case Total + TripDataPointsConstants.NUMBER_OF_RATED_DAYS:
                            for (int i = 2; i < gvTripList.Columns.Count; i++)
                            {
                                if (gridViewRow.Cells[i].Text.Equals("&nbsp;"))
                                {
                                    gridViewRow.Cells[i].Text = "0" + Day;
                                }
                                else
                                {
                                    if(gridViewRow.Cells[i].Text.Equals("1"))
                                    {
                                        gridViewRow.Cells[i].Text = gridViewRow.Cells[i].Text + Day;
                                    }
                                    else
                                    {
                                        gridViewRow.Cells[i].Text = gridViewRow.Cells[i].Text + Days;
                                    }                                    
                                }
                            }
                            break;

                        case Trip + AppConstants.PropertySettingKey:
                            for (int i = 2; i < gvTripList.Columns.Count; i++)
                            {
                                if (gridViewRow.Cells[i].Text.Equals("&nbsp;"))
                                {
                                    gridViewRow.Cells[i].Text = "-";
                                }
                                else
                                {
                                    String[] arrOfStr = gridViewRow.Cells[i].Text.Split('-');
                                    if (arrOfStr != null && arrOfStr.Length > 1)
                                    {
                                        gridViewRow.Cells[i].Text = AddEllipsisToPropertyRow(arrOfStr[0]);
                                        gridViewRow.Cells[i].ToolTip = arrOfStr[1];
                                    }
                                }                                
                            }
                            break;

                        case Trip + Dates:
                            for (int i = 2; i < gvTripList.Columns.Count; i++)
                            {
                                if (gridViewRow.Cells[i].Text.Equals("&nbsp;"))
                                {
                                    gridViewRow.Cells[i].Text = "-";
                                }
                            }
                            break;

                        case NumberOfTrips: AddHyperlinks(gridViewRow);
                            break;

                        case Total + TripDataPointsConstants.TIME_PLAYED:
                            for (int i = 2; i < gvTripList.Columns.Count; i++)
                            {
                                if (gridViewRow.Cells[i].Text.Equals("&nbsp;"))
                                {
                                    gridViewRow.Cells[i].Text = "00:00:00";
                                }
                                else
                                {
                                    if (double.TryParse(gridViewRow.Cells[i].Text, out double timeSpends))
                                    {
                                        gridViewRow.Cells[i].Text = GetTimeSpan(timeSpends);
                                    }
                                }
                            }                            
                            break;

                        default:
                            int precision = PrecisionValue;
                            for (int i = 2; i < gvTripList.Columns.Count; i++)
                            {                                
                                bool isNumeric = decimal.TryParse(gridViewRow.Cells[i].Text, out decimal n);
                                if (isNumeric)
                                {
                                    if (n < 0)
                                    {
                                        gridViewRow.Cells[i].Text = "(" + CurrencySymbol + FormatUtility.GetFormattedAmount(string.Empty, Math.Abs(n), precision) + ")";
                                        gridViewRow.Cells[i].ForeColor = Color.Red;
                                    }
                                    else
                                    {
                                        gridViewRow.Cells[i].Text = CurrencySymbol + FormatUtility.GetFormattedAmount(string.Empty, n, precision);
                                    }
                                }
                                else
                                {
                                    gridViewRow.Cells[i].Text = CurrencySymbol + FormatUtility.GetFormattedAmount(string.Empty, n, precision);
                                }
                            }
                            break;
                    }                    
                }                             
            }
            catch(Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        private string GetTimeSpan(double duration)
        {
            TimeSpan t = TimeSpan.FromSeconds(duration);
            return t.ToString("hh\\:mm\\:ss");
        }

        #endregion

        private void ResetGridView()
        {
            gvTripList.Columns.Clear();
            gvTripList.DataSource = null;
            gvTripList.DataBind();
            gvTripList.Visible = true;
        }

        private void PlayerTripSummaryViewGrid()
        {
            DataTable dt = new DataTable();
            try
            {
                ResetGridView();
                dt = GenerateDataSetForGrid();                
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if(!dt.Columns[i].ColumnName.Equals(AppConstants.TYPE))
                    {
                        gvTripList.Columns.Add(new BoundField() { HeaderText = dt.Columns[i].ColumnName, DataField = dt.Columns[i].ColumnName });
                    } 
                    else
                    {
                        BoundField bf = new BoundField() { HeaderText = dt.Columns[i].ColumnName, DataField = dt.Columns[i].ColumnName };
                        bf.HeaderStyle.CssClass = "hiddencol";
                        bf.ItemStyle.CssClass = "hiddencol";                        
                        gvTripList.Columns.Add(bf);                        
                    }
                }                
                gvTripList.DataSource = dt;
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
        private DataTable GenerateDataSetForGrid()
        {
            DataTable playerTripsDT = new DataTable();
            DateTime tripEndDate = DateTime.Now;
            DateTime tripStartDate = DateTime.Now;
            try
            {
                TripSummaryView tripSummaryViewConfiguration = GetTripSummaryViewConfiguration();

                List<TripDataPoints> tripDataPoints = ConfiguredDataPointsName(tripSummaryViewConfiguration.DataPointAttributeValues);
                playerTripsDT = AddingFixedColumns(playerTripsDT);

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
                    playerTripsDT = AddingFixedRows(playerTripsDT);

                    List<PlayerTripDetail> periodicalTripDetail = new List<PlayerTripDetail>();
                    foreach (var periodAttributes in tripSummaryViewConfiguration.PeriodAttributeValues)
                    {
                        TripPeriodAttributes tripPeriodDetail = tripPeriodMappings.Where(x => x.TripPeriodAttributeID == periodAttributes.TripPeriodAttributeID).FirstOrDefault();

                        (DateTime fromDate, DateTime toDate) = GetDateRange(tripPeriodDetail.TripPeriodAttributeDisplayName, periodAttributes.Value1, tripStartDate, tripEndDate);

                        string columnHeader = GetColumnHeader(tripPeriodDetail.TripPeriodAttributeDisplayName, periodAttributes.Value1);

                        List<PlayerTripDetail> distinctTripsForNumberofTrips = new List<PlayerTripDetail>();
                        if (!string.IsNullOrEmpty(periodAttributes.Value1))
                        {
                             distinctTripsForNumberofTrips = PlayerTripSummary
                                    .DistinctBy(x => x.TripNumber)
                                    .Take(Convert.ToInt32(periodAttributes.Value1))
                                    .OrderBy(x => x.TripNumber)
                                    .ToList();
                        }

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
                                SetTotalValue(columnHeader, periodicalTripDetail, dataPoint,
                                     ratingTypeGrouped,playerTripsDT);
                            }

                            (string propCode, string propName) = GetProperty(periodicalTripDetail);
                            DataRow[] propertyRow = playerTripsDT.Select($"[{Localize("TRIP_DATA")}]='Trip {Localize("PROPERTY")}'");
                            propertyRow[0][columnHeader] = $"{propCode}-{propName}";
                            DataRow[] dateRow = playerTripsDT.Select($"[{Localize("TRIP_DATA")}]='Trip {Localize("DATE_COLUMN")}'");
                            dateRow[0][columnHeader] = $"{fromDate.ToShortDateString()}-{toDate.ToShortDateString()}";
                            DataRow[] NumberofTripRow = playerTripsDT.Select($"[{Localize("TRIP_DATA")}]='{NumberOfTripsDisplayName}'");
                            NumberofTripRow[0][columnHeader] = $"{distinctTripsForNumberofTrips.Count}";
                        }                        
                    }
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
            return playerTripsDT;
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

        private DataTable AddingFixedColumns(DataTable dataTable)
        {
            dataTable.Columns.Add(Localize("TRIP_DATA"));
            dataTable.Columns.Add(AppConstants.TYPE);
            return dataTable;
        }

        private DataTable AddingFixedRows(DataTable dataTable)
        {
            DataRow row = dataTable.NewRow();
            row[Localize("TRIP_DATA")] = $"Trip {Localize("PROPERTY")}";
            dataTable.Rows.Add(row);
            row = dataTable.NewRow();
            row[Localize("TRIP_DATA")] = $"Trip {Localize("DATE_COLUMN")}";
            dataTable.Rows.Add(row);
            row = dataTable.NewRow();
            row[Localize("TRIP_DATA")] = $"{NumberOfTripsDisplayName}";
            dataTable.Rows.Add(row);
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
            tripStartDate = currentPropertyDateTime;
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

        private void SetTotalValue(string columnHeader,List<PlayerTripDetail> playerTripSummaryView,
            TripDataPoints dataPoint,List<IGrouping<string, PlayerTripDetail>> ratingWisePlayerDetails,
            DataTable playerTripDT)
        {
            string dataPointName = dataPoint.TripDataPointName.Trim();

            string dataPointsDispName = dataPointName == TripDataPointsConstants.COIN_IN 
                || dataPointName == TripDataPointsConstants.BUY_IN
                ?  TripDataPointsConstants.WAGER
                :  dataPoint.TripDataPointDisplayName.Trim();
            

            string seachExpression = dataPointName == TripDataPointsConstants.NUMBER_OF_RATED_DAYS ? $"Trip {dataPointsDispName}"
                                    : $"Total {dataPointsDispName}";

            DataRow[] foundRow = playerTripDT.Select($"[{Localize("TRIP_DATA")}]='{seachExpression}'");

            if (foundRow == null || foundRow.Length == 0)
            {
                DataRow row = playerTripDT.NewRow();
                row[Localize("TRIP_DATA")] = dataPointName == TripDataPointsConstants.NUMBER_OF_RATED_DAYS 
                    ? $"Trip {dataPointsDispName}" : $"Total {dataPointsDispName}";

                playerTripDT.Rows.Add(row);

                foundRow = playerTripDT.Select($"[{Localize("TRIP_DATA")}]='{seachExpression}'");
            }

            switch (dataPointName)
            {
                case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.ActualWinORLoss);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        if (item.Key != null)
                        {
                            foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.Key}'");
                            if (foundRow != null && foundRow.Length > 0)
                            {
                                foundRow[0][columnHeader] = (item.Select(x => x.ActualWinORLoss).Sum());
                            }
                            else
                            {
                                DataRow dataRow = RatingBasedCalculation(item, playerTripDT, dataPointName);
                                dataRow[columnHeader] = (item.Select(x => x.ActualWinORLoss).Sum());
                                playerTripDT.Rows.Add(dataRow);
                            }
                        }
                    }
                    AddingNoDataRowWithZero(ratingWisePlayerDetails, playerTripDT, dataPointName, columnHeader);
                    break;

                case TripDataPointsConstants.SPEND:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.Spend);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        if (item.Key != null)
                        {
                            foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.Key}'");
                            if (foundRow != null && foundRow.Length > 0)
                            {
                                foundRow[0][columnHeader] = (item.Select(x => x.Spend).Sum());
                            }
                            else
                            {
                                DataRow dataRow = RatingBasedCalculation(item, playerTripDT, dataPointName);
                                dataRow[columnHeader] = (item.Select(x => x.Spend).Sum());
                                playerTripDT.Rows.Add(dataRow);
                            }
                        }
                    }
                    AddingNoDataRowWithZero(ratingWisePlayerDetails, playerTripDT, dataPointName, columnHeader);
                    break;

                case TripDataPointsConstants.ADS:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.AvgDailySpend);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        if (item.Key != null)
                        {
                            foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.Key}'");
                            if (foundRow != null && foundRow.Length > 0)
                            {
                                foundRow[0][columnHeader] = (item.Select(x => x.AvgDailySpend).Sum());
                            }
                            else
                            {
                                DataRow dataRow = RatingBasedCalculation(item, playerTripDT, dataPointName);
                                dataRow[columnHeader] = (item.Select(x => x.AvgDailySpend).Sum());
                                playerTripDT.Rows.Add(dataRow);
                            }
                        }
                    }
                    AddingNoDataRowWithZero(ratingWisePlayerDetails, playerTripDT, dataPointName, columnHeader);
                    break;

                case TripDataPointsConstants.THEO:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.Theo);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        if (item.Key != null)
                        {
                            foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.Key}'");
                            if (foundRow != null && foundRow.Length > 0)
                            {
                                foundRow[0][columnHeader] = (item.Select(x => x.Theo).Sum());
                            }
                            else
                            {
                                DataRow dataRow = RatingBasedCalculation(item, playerTripDT, dataPointName);
                                dataRow[columnHeader] = (item.Select(x => x.Theo).Sum());
                                playerTripDT.Rows.Add(dataRow);
                            }
                        }
                    }
                    AddingNoDataRowWithZero(ratingWisePlayerDetails, playerTripDT, dataPointName, columnHeader);
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_THEO:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.AvgDailyTheo);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        if (item.Key != null)
                        {
                            foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.Key}'");
                            if (foundRow != null && foundRow.Length > 0)
                            {
                                foundRow[0][columnHeader] = (item.Select(x => x.AvgDailyTheo).Sum());
                            }
                            else
                            {
                                DataRow dataRow = RatingBasedCalculation(item, playerTripDT, dataPointName);
                                dataRow[columnHeader] = (item.Select(x => x.AvgDailyTheo).Sum());
                                playerTripDT.Rows.Add(dataRow);
                            }
                        }
                    }
                    AddingNoDataRowWithZero(ratingWisePlayerDetails, playerTripDT, dataPointName, columnHeader);
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_WIN:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.AvgDailyWin);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.Key}'");
                        if (foundRow != null && foundRow.Length > 0)
                        {
                            foundRow[0][columnHeader] = (item.Select(x => x.ActualWinORLoss).Sum());
                        }
                        else
                        {
                            DataRow dataRow = RatingBasedCalculation(item, playerTripDT, dataPointName);
                            dataRow[columnHeader] = (item.Select(x => x.AvgDailyWin).Sum());
                            playerTripDT.Rows.Add(dataRow);
                        }
                    }
                    AddingNoDataRowWithZero(ratingWisePlayerDetails, playerTripDT, dataPointName, columnHeader);
                    break;

                case TripDataPointsConstants.TIME_PLAYED:
                    foundRow[0][columnHeader] = WebAppPageHelper.GetTimeSpan(
                        Convert.ToDouble(playerTripSummaryView.Sum(x => x.TimePlayed)));
                    break;

                case TripDataPointsConstants.COMPS_EARNED:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.CompsEarned);
                    break;

                case TripDataPointsConstants.COIN_IN:
                    if(foundRow[0].Field<string>(columnHeader) != null && Convert.ToDecimal(foundRow[0].Field<string>(columnHeader)) > 0)
                    {
                        break;
                    }
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.CoinIn)
                        + playerTripSummaryView.Sum(x => x.BuyIn);                    
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        if (item.Key != null)
                        {
                            foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{TripDataPointsConstants.WAGER}' AND [{Localize("TRIP_DATA")}]='{item.Key}'");
                            if (foundRow != null && foundRow.Length > 0)
                            {
                                foundRow[0][columnHeader] = item.Select(x => x.CoinIn).Sum()
                                    + item.Select(x => x.BuyIn).Sum();
                            }
                            else
                            {
                                DataRow dataRow = RatingBasedCalculation(item, playerTripDT, TripDataPointsConstants.WAGER);
                                dataRow[columnHeader] = item.Select(x => x.CoinIn).Sum()
                                    + item.Select(x => x.BuyIn).Sum();
                                playerTripDT.Rows.Add(dataRow);
                            }
                        }
                    }
                    AddingNoDataRowWithZero(ratingWisePlayerDetails, playerTripDT, TripDataPointsConstants.WAGER, columnHeader);
                    break;

                case TripDataPointsConstants.BUY_IN:
                    if (foundRow[0].Field<string>(columnHeader) != null && Convert.ToDecimal(foundRow[0].Field<string>(columnHeader)) > 0)
                    {
                        break;
                    }
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.BuyIn)
                        + playerTripSummaryView.Sum(x => x.CoinIn);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        if (item.Key != null)
                        {
                            foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{TripDataPointsConstants.WAGER}' AND [{Localize("TRIP_DATA")}]='{item.Key}'");
                            if (foundRow != null && foundRow.Length > 0)
                            {
                                foundRow[0][columnHeader] = item.Select(x => x.BuyIn).Sum()
                                    + item.Select(x => x.CoinIn).Sum();
                            }
                            else
                            {
                                DataRow dataRow = RatingBasedCalculation(item, playerTripDT, TripDataPointsConstants.WAGER);
                                dataRow[columnHeader] = item.Select(x => x.BuyIn).Sum()
                                    + item.Select(x => x.CoinIn).Sum();
                                playerTripDT.Rows.Add(dataRow);
                            }
                        }
                    }
                    AddingNoDataRowWithZero(ratingWisePlayerDetails, playerTripDT, TripDataPointsConstants.WAGER, columnHeader);
                    break;

                case TripDataPointsConstants.AVERAGE_BET:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.AverageBet);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        if (item.Key != null)
                        {
                            foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.Key}'");
                            if (foundRow != null && foundRow.Length > 0)
                            {
                                foundRow[0][columnHeader] = (item.Select(x => x.AverageBet).Sum());
                            }
                            else
                            {
                                DataRow dataRow = RatingBasedCalculation(item, playerTripDT, dataPointName);
                                dataRow[columnHeader] = (item.Select(x => x.AverageBet).Sum());
                                playerTripDT.Rows.Add(dataRow);
                            }
                        }
                    }
                    break;

                case TripDataPointsConstants.NUMBER_OF_RATED_DAYS:
                    foundRow[0][columnHeader] = playerTripSummaryView.DistinctBy(x => x.TripNumber).Sum(x => x.NumberOfDays);
                    break;

                case TripDataPointsConstants.UNIVERSAL_PROMO_ADJUSTED:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.UniversalPromoAdjusted);                    
                    break;


                case TripDataPointsConstants.TIER_POINTS_ADJUSTMENT:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.TierPointsAdjustment);                    
                    break;

                case TripDataPointsConstants.COMP_DOLLERS_USED:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.CompDollarsUsed);                    
                    break;

                case TripDataPointsConstants.DISCRETIONARY_COMPS:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.DiscretionaryComps);                    
                    break;

                case TripDataPointsConstants.POINTS_REDEEMED:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.PointsRedeemed);                    
                    break;

                case TripDataPointsConstants.UNIVERSAL_PROMO_REDEEMED:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.UniversalPromoRedeemed);                    
                    break;

                case TripDataPointsConstants.OFFER_REDEEMED:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.OfferRedeemed);                    
                    break;

                case TripDataPointsConstants.BUCKET_AWARD_REDEEMED:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.BucketAwardRedeemed);                    
                    break;

                case TripDataPointsConstants.PRIZE_REDEEMED:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.PrizeRedeemed);                    
                    break;

                case TripDataPointsConstants.POINTS_EARNED:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.PointsEarned);                    
                    break;

                case TripDataPointsConstants.EARNED_TIER_POINTS:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.TierPointsEarned);
                    foreach (var item in ratingWisePlayerDetails)
                    {
                        if (item.Key != null)
                        {
                            foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.Key}'");
                            if (foundRow != null && foundRow.Length > 0)
                            {
                                foundRow[0][columnHeader] = (item.Select(x => x.TierPointsEarned).Sum());
                            }
                            else
                            {
                                DataRow dataRow = RatingBasedCalculation(item, playerTripDT, dataPointName);
                                dataRow[columnHeader] = (item.Select(x => x.TierPointsEarned).Sum());
                                playerTripDT.Rows.Add(dataRow);
                            }
                        }
                    }
                    AddingNoDataRowWithZero(ratingWisePlayerDetails, playerTripDT, dataPointName, columnHeader);
                    break;
                case TripDataPointsConstants.POINTS_REDEEMED_AT_EGM:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.PointsRedeemedAtEGM);
                    break;
                default:
                    break;
            }
            
        }

        private List<TripPeriodAttributes> GetAllComparisionPeriod()
        {
            List<TripPeriodAttributes> lstTripPeriodAttributes = ApiHelper.RestApiAccess.GetAllPeriodAttributes(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER);
            return lstTripPeriodAttributes;
        }

        private List<TripDataPoints> ConfiguredDataPointsName(List<TripDataPointUserAttributeMapping> dataPointAttributeValues)
        {
            List<TripDataPoints> dataPointsToDisplay = new List<TripDataPoints>();

            if (DataPoints == null || DataPoints.Count == 0)
            {
                DataPoints = ApiHelper.RestApiAccess.GetAllTripDataPoints(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER);
            }

            if (DataPoints != null && dataPointAttributeValues != null)
            {                
                dataPointAttributeValues = dataPointAttributeValues.OrderBy(dp => dp.SortOrder).ToList();
                foreach (var datapoint in dataPointAttributeValues)
                {
                    if (DataPoints.Any(t => t.TripDataPointID.Equals(datapoint.TripDataPointID)))
                    {
                        var dpoint = DataPoints.Where(d => d.TripDataPointID.Equals(datapoint.TripDataPointID))?.FirstOrDefault();
                        if (dpoint != null
                            && dpoint.TripDataPointID != 0)
                        {
                            dataPointsToDisplay.Add(dpoint);                            
                        }
                    }
                }                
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

        private List<Property> GetSelectedProperties()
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

        private List<RatingType> GetSelectedRatingTypes()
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

        private DataRow RatingBasedCalculation(IGrouping<string, PlayerTripDetail> ratingWisePlayerDetail,
           DataTable playerTripDT,string dataPointsName)
        { 
            
            DataRow dataRow = playerTripDT.NewRow();
            dataRow[Localize("TRIP_DATA")] = ratingWisePlayerDetail.Key;
            dataRow[AppConstants.TYPE] = dataPointsName;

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
        
        private void AddingNoDataRowWithZero(List<IGrouping<string, PlayerTripDetail>> ratingWisePlayerDetails,
            DataTable playerTripDT,string tripDataPointName,string columnHeader)
        {
            var selectedRatings = RatingTypes;
            if(selectedRatings.Count > ratingWisePlayerDetails.Count)
            {
                List<RatingType> intersectedRatingTypes = selectedRatings
                    .Where(p => !ratingWisePlayerDetails
                    .Any(p2 => p2.Key == p.RatingTypeName))
                    .ToList();
                DataRow[] foundRow = null;
                foreach (var item in intersectedRatingTypes)
                {
                    foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{tripDataPointName}' AND [{Localize("TRIP_DATA")}]='{item.RatingTypeName}'");
                    if (foundRow != null && foundRow.Length > 0)
                    {
                        foundRow[0][columnHeader] = 0;
                    }
                    else
                    {
                        DataRow dataRow = playerTripDT.NewRow();
                        dataRow[Localize("TRIP_DATA")] = item.RatingTypeName;
                        dataRow[AppConstants.TYPE] = tripDataPointName;
                        dataRow[columnHeader] = 0;
                        playerTripDT.Rows.Add(dataRow);
                    }
                }
            }            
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
            dt.Rows.Add("Total Bucket Award Redeemed", "$123.30", "$34.5", "$45.4", "$98.90", "$34.5", "$13.24");
            ds.Tables.Add(dt);
            gvTripList.DataSource = dt;
            gvTripList.DataBind();
        }

        #endregion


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

    }

}