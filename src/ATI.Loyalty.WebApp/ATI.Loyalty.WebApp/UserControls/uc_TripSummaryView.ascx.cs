using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Drawing;
using Ati.Buckets.Models.BO;
using ATI.Loyalty.Models.Enums;
using ATI.Loyalty.WebApp.Utils;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.Entity;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;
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
using ATI.Loyalty.Models.Enums.Bucket;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_TripSummaryView : BaseUserControl
    {
        #region Variables, Constants and ViewState

        private const string Dates = "Dates";
        private const string NumberOfTrips = "Number Of Trips";
        private const string Trip = "Trip";
        private const string Month = "Month";
        private const string EmptyGridCellConstant = "&nbsp;";
        private const string Hyphen = "-";
        private const string ZERO_TIME_SPAN = "00:00:00";
        private const int PROPERTY_CODE_COUNT_TO_SHOW = 4;
        private const string EliminateString = "s";
        private const int Fixed_Rows_Count = 3;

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

        private DataTable PlayerTripSummaryDataTable
        {
            get => (ViewState["PlayerTripSummaryDataTable"] != null) ? (DataTable)ViewState["PlayerTripSummaryDataTable"] : new DataTable();
            set => ViewState["PlayerTripSummaryDataTable"] = value;
        }

        private TripSummaryView PlayerTripSummaryViewConfig
        {
            get => (ViewState[AppConstants.PLAYER_TRIP_SUMMARY_VIEW_CONFIG] != null) ? (TripSummaryView)ViewState[AppConstants.PLAYER_TRIP_SUMMARY_VIEW_CONFIG] : null;
            set => ViewState[AppConstants.PLAYER_TRIP_SUMMARY_VIEW_CONFIG] = value;
        }

        private string CurrencySymbol
        {
            get
            {
                return AppConstants.TRIPS_CURRENCY_SYMBOL;
            }
        }

        private string DateFormat
        {
            get
            {
                HiddenField hdnDateFormat = (HiddenField)(this.Parent.Page.Master as PUMA).FindControl("hdnDateFormat");
                if (hdnDateFormat == null) return string.Empty;
                return hdnDateFormat.Value.Replace('D', 'd');
            }
        }

        private int PrecisionValue
        {
            get
            {
                int precisionValue = 4;
                var cacheTripSumaryView = GetTripSummaryViewConfiguration();
                if (cacheTripSumaryView != null && cacheTripSumaryView.TripConfigurationSettings != null)
                {
                    var settingValue = cacheTripSumaryView.TripConfigurationSettings.FirstOrDefault(t => t.SettingKey.Equals(AppConstants.PrecisionSettingKey))?.SettingValue;
                    if (int.TryParse(settingValue, out int precision))
                    {
                        precisionValue = precision;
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
                    BindRatingTypes();
                    BindPropertyGroup();
                    SetSelectedPropertyAndRatingType();
                    PlayerTripSummaryViewGrid();
                }

                lstPropertyTrip.SetDropdownTitle(PropertyGroups);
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
                RatingTypes.RemoveAll(x => x.RatingTypeName.IsIn(AppConstants.ManSlotRatingType,
                AppConstants.ManTableRatingType,
                AppConstants.CardSpendRatingType,
                AppConstants.VoidTableRatingType,
                AppConstants.OtherRatingType,
                AppConstants.Parimutuel));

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

                if (tripSummaryView != null &&
                    !tripSummaryView.TripConfigurationSettings.IsNullOrEmpty())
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
                else
                {
                    CommonShared.LoggingManager.WriteError("No properties selected at enterprise level configuration");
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

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}&tripDataPointType=S','','','lg','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        protected void btnComparisionPeriod_Click(object sender, EventArgs e)
        {
            string popupHeaderTitle = "Comparison Period";
            string pageName = "ComparisionPeriods";
            string popupHeight = "400px";

            Session["ShowPopertyRatingPanel"] = false;
            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}&tripPrdAttributeType=S','','','lg','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
        }

        #region DataSet generate and grid view binding.               

        #region Gridview row bound and cell formatting.

        protected void gvTripList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            Session["IsRedirect"] = true;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var dataSource = ((sender as GridView).DataSource) as DataTable;
                string dataPointName = e.Row.Cells[1].Text;
                GridViewCellFormatting(e.Row, dataPointName, dataSource);
                ExpandableCollapsableTotals(dataSource, e.Row, dataPointName);
                AlignRatingTypeRows(e.Row, dataPointName);
            }
            else if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    e.Row.Cells[i].Attributes.Add("style", "text-align: right;");
                    e.Row.Cells[i].HorizontalAlign = HorizontalAlign.Center;
                    if (i == 2)
                    {
                        e.Row.Cells[i].Attributes.Add("style", "text-align: left;");
                        e.Row.Cells[i].Attributes.Add("style", "width:15%;");
                    }
                }
            }
        }

        /// <summary>
        /// This method adds the hyper links to the Number of trip data point row.
        /// </summary>
        /// <param name="gridViewRow"></param>
        /// <param name="dataPointName"></param>
        private void AddHyperlinks(GridViewRow gridViewRow, string dataPointName)
        {
            try
            {
                if (gridViewRow != null && dataPointName.Equals(NumberOfTrips, StringComparison.InvariantCultureIgnoreCase))
                {
                    for (int i = 4; i < gvTripList.Columns.Count; i++) //Stating index from 4 index as initial 3 rows data are fixed.
                    {
                        if (gridViewRow.Cells[i].Text.Equals(CommonShared.GlobalConstants.ZERO) || gridViewRow.Cells[i].Text.Equals(EmptyGridCellConstant))
                        {
                            gridViewRow.Cells[i].Text = CommonShared.GlobalConstants.ZERO + CommonShared.GlobalConstants.SPACE + Localize("TRIP");
                        }
                        else
                        {
                            HyperLink hpc = new HyperLink();
                            if (gridViewRow.Cells[i].Text.Equals("1"))
                            {
                                hpc.Text = gridViewRow.Cells[i].Text + CommonShared.GlobalConstants.SPACE + Localize("TRIP");
                            }
                            else
                            {
                                hpc.Text = gridViewRow.Cells[i].Text + CommonShared.GlobalConstants.SPACE + Localize("TRIPS");
                            }
                            var dateRange = GetDateRange(gvTripList.Columns[i].HeaderText, out string Value);
                            hpc.NavigateUrl = "../DashBoardTrips.aspx?UPlayerId=" + Session[CommonShared.GlobalConstants.UniversalPlayerId_Str] + "&PlayerId=" + Session[CommonShared.GlobalConstants.PLAYER_ID] + "&" + AppConstants.IS_TRIP_SUMMARY_NAVIGATION + "=true&" + AppConstants.TRIP_DATE_RANGE + "=" + dateRange + "&" + AppConstants.TRIP_PERIOD_VALUE + "=" + Value;
                            gridViewRow.Cells[i].Controls.Add(hpc);
                        }
                    }

                    var selectedPropertyGroupIds = GetSelectedPropertyGroupIds();
                    var selectedRatingTypes = GetSelectedRatingTypes();
                    Session[AppConstants.TRIP_SELECTED_PROPERTIES] = selectedPropertyGroupIds;
                    Session[AppConstants.TRIP_SELECTED_RATING_TYPE] = selectedRatingTypes;
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        private List<long> GetSelectedPropertyGroupIds(bool includeAllPropertyGroupIds = false)
        {
            List<long> propertyGroupIds = new List<long>();
            foreach (ListItem item in lstPropertyTrip.Items)
            {
                if ((item.Selected || includeAllPropertyGroupIds) && long.TryParse(item.Value, out long pgroupId))
                {
                    propertyGroupIds.Add(pgroupId);
                }
            }
            return propertyGroupIds;
        }

        private string GetDateRange(string ComparisionPeriod, out string Value)
        {
            Value = string.Empty;
            string dateRange = string.Empty;
            try
            {

                if (ComparisionPeriod.Equals(AppConstants.YTD) || ComparisionPeriod.Equals(AppConstants.MTD) ||
                    ComparisionPeriod.Equals(AppConstants.LTD) || ComparisionPeriod.Equals(AppConstants.CURRENT_TRIP))
                {
                    dateRange = ComparisionPeriod;
                }
                else if (ComparisionPeriod.Contains(Trip) || ComparisionPeriod.Contains(Month) || ComparisionPeriod.Contains(Localize("DAY_FIRST_LETTER_CAPITAL")))
                {
                    string[] dateRangeArry = ComparisionPeriod.Split(' ');
                    if (dateRangeArry != null && dateRangeArry.Length >= 3)
                    {
                        dateRange = dateRangeArry[0] + CommonShared.GlobalConstants.SPACE + dateRangeArry[2];
                        dateRange = !dateRange.Equals(AppConstants.LastDaysPeriodAttribute, StringComparison.InvariantCultureIgnoreCase) 
                                        && dateRange.Substring(dateRange.Length - 1).Equals(EliminateString)
                            ? dateRange.Remove(dateRange.Length - 1)
                            : dateRange;
                        Value = dateRangeArry[1];
                    }
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
            return dateRange;
        }

        /// <summary>
        /// This method applies rating rows of trip summary view center allignment for showing break down of data in total type data points.
        /// </summary>
        /// <param name="gridViewRow"></param>
        private void AlignRatingTypeRows(GridViewRow gridViewRow, string dataPointName)
        {
            try
            {
                if (gridViewRow != null && RatingTypes != null)
                {
                    var matches = RatingTypes.Where(p => p.RatingTypeName.Equals(dataPointName, StringComparison.CurrentCultureIgnoreCase));
                    if (matches != null && matches.Count() > 0)
                    {
                        for (int i = 0; i < gvTripList.Columns.Count; i++)
                        {
                            if (i == 0)
                            {
                                gridViewRow.Cells[i].HorizontalAlign = HorizontalAlign.Center;
                            }
                            if (i == 2 || i == 3)
                            {
                                gridViewRow.Cells[i].Attributes.Add("class", "hiddencol");
                                continue;
                            }
                            else
                            {
                                gridViewRow.Cells[i].HorizontalAlign = HorizontalAlign.Right;
                            }
                            gridViewRow.Cells[i].AddCssClass("ratingrowalign");
                        }
                        string DataPointName = gridViewRow.Cells[3].Text.Replace("/", string.Empty);
                        gridViewRow.AddCssClass("tr_" + DataPointName);
                    }
                }

                for (int i = 0; i < gridViewRow.Cells.Count; i++)
                {
                    if (i != 2)
                    {
                        gridViewRow.Cells[i].HorizontalAlign = HorizontalAlign.Right;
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
        private void ExpandableCollapsableTotals(DataTable dataSource, GridViewRow gridViewRow, string dataPointName)
        {
            try
            {
                if (gridViewRow != null)
                {
                    var newDt = dataSource.Select(string.Format(AppConstants.TYPE + " ='{0}' ", dataPointName));
                    if (newDt.Length > 0)
                    {
                        dataPointName = dataPointName.Replace("/", string.Empty);
                        gridViewRow.Cells[0].ID = dataPointName;

                        HtmlGenericControl iTag = new HtmlGenericControl("i");
                        iTag.TagName = "i";
                        iTag.Attributes["class"] = "fa fa-chevron-circle-down text-info";
                        gridViewRow.Cells[0].Controls.Add(iTag);


                        string MethodName = "ToggleGridView(" + dataPointName + ");";
                        gridViewRow.Cells[0].Attributes.Add("onclick", MethodName);
                        gridViewRow.Cells[0].AddCssClass("firstcolwidth");
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), dataPointName, MethodName, true);
                    }
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        /// <summary>
        /// Method to does gridview cell manupulations like setting red color in negative cell value,
        /// adding dot to empty value, setting precision on decimal values,etc.
        /// </summary>
        /// <param name="gridViewRow"></param>
        private void GridViewCellFormatting(GridViewRow gridViewRow, string dataPointName, DataTable dataSource)
        {
            try
            {
                if (gridViewRow != null)
                {
                    switch (dataPointName)
                    {
                        case TripDataPointsConstants.NUMBER_OF_RATED_DAYS:
                            RatedDaysRowFormatting(gridViewRow);
                            break;

                        case AppConstants.PropertySettingKey:
                            PropertyRowFormatting(gridViewRow);
                            break;

                        case Dates:
                            for (int i = 4; i < gvTripList.Columns.Count; i++)
                            {
                                if (gridViewRow.Cells[i].Text.Equals(EmptyGridCellConstant))
                                {
                                    gridViewRow.Cells[i].Text = Hyphen;
                                }
                            }
                            break;

                        case NumberOfTrips:
                            AddHyperlinks(gridViewRow, dataPointName);
                            break;

                        case TripDataPointsConstants.TIME_PLAYED:
                            TimePlayerRowFomatting(gridViewRow);
                            break;
                        case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                        case TripDataPointsConstants.SPEND:
                        case TripDataPointsConstants.ADS:
                        case TripDataPointsConstants.THEO:
                        case TripDataPointsConstants.AVERAGE_DAILY_THEO:
                        case TripDataPointsConstants.AVERAGE_DAILY_WIN:
                        case TripDataPointsConstants.WAGER:
                        case TripDataPointsConstants.AVERAGE_BET:
                        case TripDataPointsConstants.EARNED_TIER_POINTS:
                            var newDt = dataSource.Select(string.Format(AppConstants.TYPE + " ='{0}' ", dataPointName));
                            if (newDt.Length > 0)
                                //Set default formatting like showing values in decimal zeros and brakets for negative and red color.
                                DefaultFormattingOnRows(gridViewRow);
                            else
                                //If datapoint doesnot have any child node then set hypen in gridViewRow cells.
                                SetHyphenGridviewRow(gridViewRow);
                            break;
                        default:
                            DefaultFormattingOnRows(gridViewRow);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        /// <summary>
        /// Apply formatting on property row.
        /// </summary>
        /// <param name="gridViewRow"></param>
        private void PropertyRowFormatting(GridViewRow gridViewRow)
        {
            try
            {
                for (int i = 4; i < gvTripList.Columns.Count; i++)  //Stating index from 4 index as initial 3 rows data are fixed.
                {
                    if (gridViewRow.Cells[i].Text.Equals(EmptyGridCellConstant))
                    {
                        gridViewRow.Cells[i].Text = Hyphen;
                    }
                    else
                    {
                        String[] arrOfStr = gridViewRow.Cells[i].Text.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                        if (arrOfStr != null && arrOfStr.Length > 1)
                        {
                            gridViewRow.Cells[i].Text = AddEllipsisToPropertyRow(arrOfStr[0]);
                            gridViewRow.Cells[i].ToolTip = arrOfStr[1];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        /// <summary>
        /// Add ellipsis code to property codes.
        /// </summary>
        /// <param name="PropertyCodes"></param>
        /// <returns></returns>
        /// 
        private string AddEllipsisToPropertyRow(string PropertyCodes)
        {
            StringBuilder stringBuilder = new StringBuilder();
            try
            {
                var PropertyCodesArr = PropertyCodes.Split(',');
                if (PropertyCodesArr != null)
                {
                    for (int i = 0; i < PropertyCodesArr.Length; i++)
                    {
                        if (i == PROPERTY_CODE_COUNT_TO_SHOW)
                        {
                            if (stringBuilder.Length > 0)
                            {
                                stringBuilder.Append(CommonShared.GlobalConstants.SPACE + CommonShared.GlobalConstants.READ_MORE_DOT);
                            }
                            break;
                        }
                        stringBuilder.Append(CommonShared.GlobalConstants.COMMA + PropertyCodesArr[i]);
                    }
                    stringBuilder = stringBuilder.Remove(0, 2);
                    stringBuilder.Replace(CommonShared.GlobalConstants.NEW_LINE, string.Empty).Replace(CommonShared.GlobalConstants.CARRIAGE_RETURN, string.Empty);
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
            return stringBuilder.ToString();
        }

        /// <summary>
        /// Apply formatting on Rated days data point row.
        /// </summary>
        /// <param name="gridViewRow"></param>
        private void RatedDaysRowFormatting(GridViewRow gridViewRow)
        {
            try
            {
                for (int i = 4; i < gvTripList.Columns.Count; i++) //Stating index from 4 index as initial 3 rows data are fixed.
                {
                    if (gridViewRow.Cells[i].Text.Equals(EmptyGridCellConstant))
                    {
                        gridViewRow.Cells[i].Text = CommonShared.GlobalConstants.ZERO + CommonShared.GlobalConstants.SPACE + Localize("DAY");
                    }
                    else
                    {
                        if (gridViewRow.Cells[i].Text.Equals("1") || gridViewRow.Cells[i].Text.Equals(CommonShared.GlobalConstants.ZERO))
                        {
                            gridViewRow.Cells[i].Text = gridViewRow.Cells[i].Text + CommonShared.GlobalConstants.SPACE + Localize("DAY");
                        }
                        else
                        {
                            gridViewRow.Cells[i].Text = gridViewRow.Cells[i].Text + CommonShared.GlobalConstants.SPACE + Localize("DAYS");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        /// <summary>
        /// Apply default formating like showing negative number in read and applying presion on rows cell.
        /// </summary>
        /// <param name="gridViewRow"></param>
        private void DefaultFormattingOnRows(GridViewRow gridViewRow)
        {
            try
            {
                int precision = PrecisionValue;
                for (int i = 4; i < gvTripList.Columns.Count; i++) //Stating index from 4 index as initial 3 rows data are fixed.
                {
                    var currencySymbol = gridViewRow.Cells[1].Text.IsIn(TripDataPointsConstants.POINTS_EARNED,
                        TripDataPointsConstants.POINTS_BUCKET_AWARD_REDEEMED,
                        TripDataPointsConstants.POINTS_REDEEMED,
                        TripDataPointsConstants.POINTS_REDEEMED_AT_EGM,
                        TripDataPointsConstants.POINTS_TO_PROMO,
                        TripDataPointsConstants.EARNED_TIER_POINTS,
                        TripDataPointsConstants.TIER_POINTS_ADJUSTMENT)
                        ? string.Empty
                        : CurrencySymbol;

                    var isTierPoints = gridViewRow.Cells[AppConstants.NumericOne].Text.Equals(TripDataPointsConstants.TIER_POINTS_ADJUSTMENT, StringComparison.InvariantCultureIgnoreCase) ? true : false;
                    bool isNumeric = decimal.TryParse(gridViewRow.Cells[i].Text, out decimal n);
                    if (isNumeric)
                    {
                        if (n < 0)
                        {
                            var amount = isTierPoints ? Math.Ceiling(n).ToString() : currencySymbol + FormatUtility.GetFormattedAmount(string.Empty, Math.Abs(n), precision);
                            gridViewRow.Cells[i].Text = "(" + amount + ")";
                            gridViewRow.Cells[i].ForeColor = Color.Red;
                        }
                        else
                        {
                            gridViewRow.Cells[i].Text = isTierPoints ? Math.Ceiling(n).ToString() : currencySymbol + FormatUtility.GetFormattedAmount(string.Empty, n, precision);
                        }
                    }
                    else if (gridViewRow.Cells[i].Text.Equals(EmptyGridCellConstant))
                    {
                        gridViewRow.Cells[i].Text = isTierPoints ? Math.Ceiling(n).ToString() : currencySymbol + FormatUtility.GetFormattedAmount(string.Empty, n, precision);
                    }

                    gridViewRow.Cells[i].HorizontalAlign = HorizontalAlign.Right;
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        /// <summary>
        /// Apply formatting on TimePlayed data Row.
        /// </summary>
        /// <param name="gridViewRow"></param>
        private void TimePlayerRowFomatting(GridViewRow gridViewRow)
        {
            try
            {
                for (int i = 4; i < gvTripList.Columns.Count; i++) //Stating index from 4 index as initial 3 rows data are fixed.
                {
                    if (gridViewRow.Cells[i].Text.Equals(EmptyGridCellConstant))
                    {
                        gridViewRow.Cells[i].Text = ZERO_TIME_SPAN;
                    }
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
        }

        private void SetHyphenGridviewRow(GridViewRow gridViewRow)
        {
            for (int i = 4; i < gvTripList.Columns.Count; i++) //Stating index from 4 index as initial 3 rows data are fixed.
            {
                gridViewRow.Cells[i].Text = Hyphen;
            }
        }

        #endregion

        private void ResetGridView()
        {
            gvTripList.Columns.Clear();
            gvTripList.DataSource = null;
            gvTripList.DataBind();
            gvTripList.Visible = true;
        }

        private void PlayerTripSummaryViewGrid(bool isCustomSearch = false)
        {
            CommonShared.LoggingManager.WriteInfo("Rendering player trip summary data");
            DataTable dt = new DataTable();
            try
            {
                ResetGridView();
                dt = GenerateDataSetForGrid(isCustomSearch);
                BoundField boundField = new BoundField() { HeaderText = string.Empty };
                gvTripList.Columns.Add(boundField);
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    bool hideColumn = dt.Columns[i].ColumnName.Equals(AppConstants.TYPE, StringComparison.CurrentCultureIgnoreCase) || dt.Columns[i].ColumnName.Equals(AppConstants.DataPointName, StringComparison.CurrentCultureIgnoreCase) ? true : false;
                    if (!hideColumn)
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
                PlayerTripSummaryDataTable = dt;
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }

            CommonShared.LoggingManager.WriteInfo("Player trip summary data rendered successfully");
        }

        /// <summary>
        /// Method to generate gridview data.
        /// </summary>
        /// <returns></returns>
        private DataTable GenerateDataSetForGrid(bool isCustomSearch)
        {
            DataTable playerTripsDT = new DataTable();
            DateTime tripEndDate = DateTime.Now;
            DateTime tripStartDate = DateTime.Now;
            try
            {
                TripSummaryView tripSummaryViewConfiguration = GetTripSummaryViewConfiguration();

                if (tripSummaryViewConfiguration != null &&
                   !tripSummaryViewConfiguration.DataPointAttributeValues.IsNullOrEmpty() &&
                   !tripSummaryViewConfiguration.PeriodAttributeValues.IsNullOrEmpty() &&
                   !tripSummaryViewConfiguration.TripConfigurationSettings.IsNullOrEmpty())
                {
                    List<TripDataPoints> tripDataPoints = ConfiguredDataPointsName(tripSummaryViewConfiguration.DataPointAttributeValues);

                    playerTripsDT = AddingFixedColumns(playerTripsDT);

                    List<TripPeriodAttributes> tripPeriodMappings = GetAllComparisionPeriod();
                    //Sorted PeriodAttributeValues with sort order. 
                    var SortedPeriodAttributeValues = tripSummaryViewConfiguration.PeriodAttributeValues.OrderBy(dp => dp.SortOrder);
                    foreach (var periodAttributes in SortedPeriodAttributeValues)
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

                    GetPlayerTripSummary(tripStartDate, tripEndDate, isCustomSearch);
                    if (PlayerTripSummary != null && PlayerTripSummary.Count > 0)
                    {
                        List<PlayerTripDetail> closedTrips = PlayerTripSummary.Where(x => x.TripStatusID == (int)TripStatus.Closed).ToList();                        
                        playerTripsDT = AddingFixedRows(playerTripsDT);
                        int currentTripCount = 0;
                        List<PlayerTripDetail> periodicalTripDetail = new List<PlayerTripDetail>();
                        TripStatus tripStatus = TripStatus.Closed;
                        foreach (var periodAttributes in tripSummaryViewConfiguration.PeriodAttributeValues)
                        {
                            TripPeriodAttributes tripPeriodDetail = tripPeriodMappings.Where(x => x.TripPeriodAttributeID == periodAttributes.TripPeriodAttributeID).FirstOrDefault();

                            (DateTime fromDate, DateTime toDate) = GetDateRange(tripPeriodDetail.TripPeriodAttributeDisplayName, periodAttributes.Value1, tripStartDate, tripEndDate);

                            string columnHeader = GetColumnHeader(tripPeriodDetail.TripPeriodAttributeDisplayName, periodAttributes.Value1);
                            
                            List<PlayerTripDetail> distinctCurrentTrips = null;
                            List<PlayerTripDetail> distinctTrips = closedTrips?
                                .DistinctBy(x => x.TripNumber)
                                .OrderByDescending(x => x.TripNumber)
                                .ToList();

                            switch (tripPeriodDetail.TripPeriodAttributeDisplayName)
                            {
                                case AppConstants.CURRENT_TRIP:
                                    tripStatus = TripStatus.Open;
                                    periodicalTripDetail = new List<PlayerTripDetail>();
                                    var openedTrips = PlayerTripSummary.Where(x => x.TripStatusID == (int)TripStatus.Open)
                                        .OrderByDescending(x => x.TripNumber)
                                        .ToList();
                                    if (!openedTrips.IsNullOrEmpty())
                                    {
                                        distinctCurrentTrips = openedTrips.DistinctBy(x => x.TripNumber).ToList();
                                        currentTripCount = distinctCurrentTrips.Count;

                                        foreach (var item in distinctCurrentTrips)
                                        {
                                            periodicalTripDetail.AddRange(PlayerTripSummary.Where(x =>
                                            x.TripNumber.Equals(item.TripNumber))
                                            .ToList());
                                        }
                                    }
                                    else
                                    {
                                        currentTripCount = 0;
                                        periodicalTripDetail = null;
                                    }
                                    break;
                                case AppConstants.LastTripPeriodAttribute:
                                    tripStatus = TripStatus.Closed;
                                    periodicalTripDetail = new List<PlayerTripDetail>();
                                    if (distinctTrips.IsNullOrEmpty())
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        distinctTrips = distinctTrips.Take(Convert.ToInt32(periodAttributes.Value1)).ToList();

                                        if (!distinctTrips.IsNullOrEmpty())
                                        {
                                            foreach (var item in distinctTrips)
                                            {
                                                periodicalTripDetail.AddRange(PlayerTripSummary.Where(x =>
                                                x.TripNumber.Equals(item.TripNumber))
                                                .ToList());
                                            }
                                        }

                                    }
                                    break;
                                default:
                                    tripStatus = TripStatus.Closed;
                                    periodicalTripDetail = new List<PlayerTripDetail>();
                                    if (closedTrips.IsNullOrEmpty())
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        periodicalTripDetail = closedTrips
                                            .Where(x => (x.TripStartDTO.ToUniversalTime().Date >= fromDate.Date && x.TripStartDTO.ToUniversalTime().Date <= toDate.Date)
                                            || (x.TripEndDTO.ToUniversalTime().Date >= fromDate.Date && x.TripEndDTO.ToUniversalTime().Date <= toDate.Date))
                                            .OrderByDescending(x => x.TripNumber)
                                            .ToList();
                                        distinctTrips = periodicalTripDetail.DistinctBy(x => x.TripNumber).ToList();
                                    }
                                    break;
                            }

                            if ((!periodicalTripDetail.IsNullOrEmpty() && !distinctTrips.IsNullOrEmpty())
                                || (!periodicalTripDetail.IsNullOrEmpty() && !distinctCurrentTrips.IsNullOrEmpty() && tripPeriodDetail.TripPeriodAttributeDisplayName.Equals(AppConstants.CURRENT_TRIP, StringComparison.InvariantCultureIgnoreCase)))
                            {
                                var ratingTypeGrouped = periodicalTripDetail.GroupBy(x => x.RatingTypeName).OrderBy(x => x.Key).ToList();
                                foreach (var dataPoint in tripDataPoints)
                                {
                                    SetTotalValue(columnHeader, periodicalTripDetail, dataPoint,
                                         ratingTypeGrouped, playerTripsDT, tripStatus);
                                }

                                (string propCode, string propName) = GetProperty(periodicalTripDetail);
                                DataRow[] propertyRow = playerTripsDT.Select($"[{Localize("TRIP_DATA")}]='Trip {Localize("PROPERTY")}'");
                                propertyRow[0][columnHeader] = $"{propCode}" + Environment.NewLine + $"{propName}";

                                DataRow[] dateRow = playerTripsDT.Select($"[{Localize("TRIP_DATA")}]='Trip {Localize("DATE_COLUMN")}'");

                                switch (tripPeriodDetail.TripPeriodAttributeDisplayName)
                                {
                                    case AppConstants.LastTripPeriodAttribute:
                                        dateRow[0][columnHeader] = $"{GetFormatedDateTime(distinctTrips.Min(trip => trip.TripStartDTO))} " +
                                            $"- {GetFormatedDateTime(distinctTrips.Max(trip => trip.TripEndDTO))}";
                                        break;
                                        case AppConstants.CURRENT_TRIP:
                                        dateRow[0][columnHeader] = $"{GetFormatedDateTime(distinctCurrentTrips.Min(trip => trip.TripStartDTO))}" +
                                            $" - {GetFormatedDateTime(distinctCurrentTrips.Max(trip => trip.TripEndDTO))}";
                                        break;
                                    default:
                                        DateTime maxTripEndDate = Convert.ToDateTime(GetFormatedDateTime(distinctTrips.Max(trip => trip.TripEndDTO))).Date;

                                        if (!toDate.Date.Equals(maxTripEndDate))
                                        {
                                            toDate = toDate.AddDays(-1);
                                        }
                                        dateRow[0][columnHeader] = $"{GetFormatedPropertyDateTime(fromDate)}" +
                                            $" - {GetFormatedPropertyDateTime(toDate)}";
                                        break;
                                }

                                DataRow[] NumberofTripRow = playerTripsDT.Select($"[{Localize("TRIP_DATA")}]='{NumberOfTrips}'");
                                NumberofTripRow[0][columnHeader] = tripPeriodDetail.TripPeriodAttributeDisplayName == AppConstants.CURRENT_TRIP ?
                                    $"{currentTripCount}" :
                                    $"{distinctTrips.Count}";
                            }
                        }
                    }
                    if(playerTripsDT.Rows.Count <= Fixed_Rows_Count)
                    {
                        // If there is only fixed rows
                        // we will show the error message
                        playerTripsDT = new DataTable();
                    }
                }
                else
                {
                    CommonShared.LoggingManager.WriteError(Localize("CONFIGURATION_ERROR"));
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
            if (PlayerTripSummaryViewConfig != null)
            {
                tripSummaryViewConfiguration = PlayerTripSummaryViewConfig;
            }
            else
            {
                tripSummaryViewConfiguration = ApiHelper.RestApiAccess.GetTripViews(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER, true, true, true);
                PlayerTripSummaryViewConfig = tripSummaryViewConfiguration;
            }
            return tripSummaryViewConfiguration;
        }

        private DataTable AddingFixedColumns(DataTable dataTable)
        {
            dataTable.Columns.Add(AppConstants.DataPointName);
            dataTable.Columns.Add(Localize("TRIP_DATA"));
            dataTable.Columns.Add(AppConstants.TYPE);
            return dataTable;
        }

        private DataTable AddingFixedRows(DataTable dataTable)
        {
            DataRow row = dataTable.NewRow();
            row[Localize("TRIP_DATA")] = $"{Localize("TRIP")} {Localize("PROPERTY")}";
            row[AppConstants.DataPointName] = $"{Localize("PROPERTY")}";
            dataTable.Rows.Add(row);
            row = dataTable.NewRow();
            row[Localize("TRIP_DATA")] = $"{Localize("TRIP")} {Localize("DATE_COLUMN")}";
            row[AppConstants.DataPointName] = $"{Localize("DATE_COLUMN")}";
            dataTable.Rows.Add(row);
            row = dataTable.NewRow();
            row[Localize("TRIP_DATA")] = $"{Localize("NUMBER_OF_TRIPS")}";
            row[AppConstants.DataPointName] = NumberOfTrips;
            dataTable.Rows.Add(row);
            return dataTable;
        }

        private string GetFormatedDateTime(DateTimeOffset? dateTime)
        {
            return dateTime != null && dateTime.HasValue ? dateTime.Value.ToUniversalTime().ToString(DateFormat) : string.Empty;
        }

        private string GetFormatedPropertyDateTime(DateTimeOffset? dateTime)
        {
            return dateTime != null && dateTime.HasValue ? dateTime.Value.ToString(DateFormat) : string.Empty;
        }

        private string GetColumnHeader(string columnName, string dynamicValue)
        {
            string columnHeader = columnName;
            int value;
            switch (columnName)
            {
                case AppConstants.LastTripPeriodAttribute:
                    if (int.TryParse(dynamicValue, out value))
                    {
                        columnHeader = value == 1 ? $"Last {dynamicValue} Trip" : $"Last {dynamicValue} Trips";
                    }
                    break;
                case AppConstants.LastMonthPeriodAttribute:
                    if (int.TryParse(dynamicValue, out value))
                    {
                        columnHeader = value == 1 ? $"Last {dynamicValue} Month" : $"Last {dynamicValue} Months";
                    }
                    break;
                case AppConstants.LastDaysPeriodAttribute:
                    if (int.TryParse(dynamicValue, out value))
                    {
                        columnHeader = value == 1 ? $"Last {dynamicValue} Day" : $"Last {dynamicValue} Days";
                    }
                    break;
                case AppConstants.MTD:
                case AppConstants.YTD:
                case AppConstants.LTD:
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
                    startDate = currentPropertyDateTime.AddMonths(-Convert.ToInt32(dynamicValue)).AddDays(AppConstants.NumericOne - startDate.Day);
                    tripEndDate = startDate.AddMonths(Convert.ToInt32(dynamicValue)).AddDays(-AppConstants.NumericOne);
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

        private void SetTotalValue(string columnHeader, List<PlayerTripDetail> playerTripSummaryView,
            TripDataPoints dataPoint, List<IGrouping<string, PlayerTripDetail>> ratingWisePlayerDetails,
            DataTable playerTripDT, TripStatus tripStatus)
        {
            string dataPointName = dataPoint.TripDataPointName.Trim();
            bool ratingFound = false;
            List<RatingType> filteredRatingsToDisp = GetRatingsToDisplay(dataPointName);

            TripSummaryView tripSummaryViewConfiguration = GetTripSummaryViewConfiguration();

            string seachExpression = CustomDataPointDisplayName(dataPointName, dataPoint.TripDataPointDisplayName.Trim());

            DataRow[] foundRow = playerTripDT.Select($"[{Localize("TRIP_DATA")}]='{seachExpression}'");

            var distinctTripNumbers = !playerTripSummaryView.IsNullOrEmpty() ? playerTripSummaryView.DistinctBy(t => t.TripNumber).Select(t => t.TripNumber).ToList() : new List<long>();

            int countOfTrips = distinctTripNumbers.Count();

            if (foundRow == null || foundRow.Length == 0)
            {
                DataRow row = playerTripDT.NewRow();
                row[Localize("TRIP_DATA")] = seachExpression;

                row[AppConstants.DataPointName] = dataPointName.IsIn(TripDataPointsConstants.COIN_IN, TripDataPointsConstants.BUY_IN)
                ? TripDataPointsConstants.WAGER : dataPointName;

                playerTripDT.Rows.Add(row);

                foundRow = playerTripDT.Select($"[{Localize("TRIP_DATA")}]='{seachExpression}'");
            }

            switch (dataPointName)
            {
                case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.ActualWinORLoss);
                    foreach (var item in filteredRatingsToDisp)
                    {
                        ratingFound = false;
                        foreach (var playerRatingData in ratingWisePlayerDetails)
                        {
                            if (!playerRatingData.Key.IsNullOrEmpty())
                            {
                                if (playerRatingData.Key.Equals(item.RatingTypeName, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.RatingTypeName}'");
                                    if (foundRow != null && foundRow.Length > 0)
                                    {
                                        foundRow[0][columnHeader] = (playerRatingData.Select(x => x.ActualWinORLoss).Sum());
                                    }
                                    else
                                    {
                                        DataRow dataRow = RatingBasedCalculation(playerRatingData, playerTripDT, dataPointName);
                                        dataRow[columnHeader] = (playerRatingData.Select(x => x.ActualWinORLoss).Sum());
                                        playerTripDT.Rows.Add(dataRow);
                                    }
                                    ratingFound = true;
                                    break;
                                }
                            }
                        }
                        if (!ratingFound)
                        {
                            AddingNoDataRowWithZero(playerTripDT, dataPointName, columnHeader, item.RatingTypeName);
                        }
                    }
                    break;

                case TripDataPointsConstants.SPEND:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.Spend);
                    foreach (var item in filteredRatingsToDisp)
                    {
                        ratingFound = false;
                        foreach (var playerRatingData in ratingWisePlayerDetails)
                        {
                            if (!playerRatingData.Key.IsNullOrEmpty())
                            {
                                if (playerRatingData.Key.Equals(item.RatingTypeName, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.RatingTypeName}'");
                                    if (foundRow != null && foundRow.Length > 0)
                                    {
                                        foundRow[0][columnHeader] = (playerRatingData.Select(x => x.Spend).Sum());
                                    }
                                    else
                                    {
                                        DataRow dataRow = RatingBasedCalculation(playerRatingData, playerTripDT, dataPointName);
                                        dataRow[columnHeader] = (playerRatingData.Select(x => x.Spend).Sum());
                                        playerTripDT.Rows.Add(dataRow);
                                    }
                                    ratingFound = true;
                                    break;
                                }
                            }
                        }
                        if (!ratingFound)
                        {
                            AddingNoDataRowWithZero(playerTripDT, dataPointName, columnHeader, item.RatingTypeName);
                        }
                    }
                    break;

                case TripDataPointsConstants.ADS:
                    foundRow[0][columnHeader] = countOfTrips > 1
                        ? (playerTripSummaryView.Sum(x => x.AvgDailySpend)) / countOfTrips
                        : playerTripSummaryView.Sum(x => x.AvgDailySpend);

                    foreach (var item in filteredRatingsToDisp)
                    {
                        ratingFound = false;
                        foreach (var playerRatingData in ratingWisePlayerDetails)
                        {
                            if (!playerRatingData.Key.IsNullOrEmpty())
                            {
                                if (playerRatingData.Key.Equals(item.RatingTypeName, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.RatingTypeName}'");
                                    if (foundRow != null && foundRow.Length > 0)
                                    {
                                        foundRow[0][columnHeader] = (playerRatingData.Select(x => x.AvgDailySpend).Sum());
                                    }
                                    else
                                    {
                                        DataRow dataRow = RatingBasedCalculation(playerRatingData, playerTripDT, dataPointName);
                                        dataRow[columnHeader] = (playerRatingData.Select(x => x.AvgDailySpend).Sum());
                                        playerTripDT.Rows.Add(dataRow);
                                    }
                                    ratingFound = true;
                                    break;
                                }
                            }
                        }
                        if (!ratingFound)
                        {
                            AddingNoDataRowWithZero(playerTripDT, dataPointName, columnHeader, item.RatingTypeName);
                        }
                    }
                    break;

                case TripDataPointsConstants.THEO:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.Theo);
                    foreach (var item in filteredRatingsToDisp)
                    {
                        ratingFound = false;
                        foreach (var playerRatingData in ratingWisePlayerDetails)
                        {
                            if (!playerRatingData.Key.IsNullOrEmpty())
                            {
                                if (playerRatingData.Key.Equals(item.RatingTypeName, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.RatingTypeName}'");
                                    if (foundRow != null && foundRow.Length > 0)
                                    {
                                        foundRow[0][columnHeader] = (playerRatingData.Select(x => x.Theo).Sum());
                                    }
                                    else
                                    {
                                        DataRow dataRow = RatingBasedCalculation(playerRatingData, playerTripDT, dataPointName);
                                        dataRow[columnHeader] = (playerRatingData.Select(x => x.Theo).Sum());
                                        playerTripDT.Rows.Add(dataRow);
                                    }
                                    ratingFound = true;
                                    break;
                                }
                            }
                        }
                        if (!ratingFound)
                        {
                            AddingNoDataRowWithZero(playerTripDT, dataPointName, columnHeader, item.RatingTypeName);
                        }
                    }
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_THEO:
                    foundRow[0][columnHeader] = countOfTrips > 1
                        ? (playerTripSummaryView.Sum(x => x.AvgDailyTheo)) / countOfTrips
                        : playerTripSummaryView.Sum(x => x.AvgDailyTheo);

                    foreach (var item in filteredRatingsToDisp)
                    {
                        ratingFound = false;
                        foreach (var playerRatingData in ratingWisePlayerDetails)
                        {
                            if (!playerRatingData.Key.IsNullOrEmpty())
                            {
                                if (playerRatingData.Key.Equals(item.RatingTypeName, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.RatingTypeName}'");
                                    if (foundRow != null && foundRow.Length > 0)
                                    {
                                        foundRow[0][columnHeader] = (playerRatingData.Select(x => x.AvgDailyTheo).Sum());
                                    }
                                    else
                                    {
                                        DataRow dataRow = RatingBasedCalculation(playerRatingData, playerTripDT, dataPointName);
                                        dataRow[columnHeader] = (playerRatingData.Select(x => x.AvgDailyTheo).Sum());
                                        playerTripDT.Rows.Add(dataRow);
                                    }
                                    ratingFound = true;
                                    break;
                                }
                            }
                        }
                        if (!ratingFound)
                        {
                            AddingNoDataRowWithZero(playerTripDT, dataPointName, columnHeader, item.RatingTypeName);
                        }
                    }
                    break;

                case TripDataPointsConstants.AVERAGE_DAILY_WIN:
                    foundRow[0][columnHeader] = countOfTrips > 1
                        ? (playerTripSummaryView.Sum(x => x.AvgDailyWin)) / countOfTrips
                        : playerTripSummaryView.Sum(x => x.AvgDailyWin);

                    foreach (var item in filteredRatingsToDisp)
                    {
                        ratingFound = false;
                        foreach (var playerRatingData in ratingWisePlayerDetails)
                        {
                            if (!playerRatingData.Key.IsNullOrEmpty())
                            {
                                if (playerRatingData.Key.Equals(item.RatingTypeName, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.RatingTypeName}'");
                                    if (foundRow != null && foundRow.Length > 0)
                                    {
                                        foundRow[0][columnHeader] = (playerRatingData.Select(x => x.AvgDailyWin).Sum());
                                    }
                                    else
                                    {
                                        DataRow dataRow = RatingBasedCalculation(playerRatingData, playerTripDT, dataPointName);
                                        dataRow[columnHeader] = (playerRatingData.Select(x => x.AvgDailyWin).Sum());
                                        playerTripDT.Rows.Add(dataRow);
                                    }
                                    ratingFound = true;
                                    break;
                                }
                            }
                        }
                        if (!ratingFound)
                        {
                            AddingNoDataRowWithZero(playerTripDT, dataPointName, columnHeader, item.RatingTypeName);
                        }
                    }
                    break;

                case TripDataPointsConstants.TIME_PLAYED:
                    double totalTimePlayed = Convert.ToDouble(playerTripSummaryView.Sum(x => x.TimePlayed));
                    foundRow[0][columnHeader] = WebAppPageHelper.GetTimeSpan(totalTimePlayed);
                    break;

                case TripDataPointsConstants.COMPS_EARNED:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.CompsEarned);
                    break;

                case TripDataPointsConstants.COIN_IN:
                    if (foundRow[0].Field<string>(columnHeader) != null && Convert.ToDecimal(foundRow[0].Field<string>(columnHeader)) > 0)
                    {
                        break;
                    }
                    decimal? totalBuyIn = 0;
                    if (tripSummaryViewConfiguration.DataPointAttributeValues.IsDataPointInExist(DataPoints, TripDataPointsConstants.BUY_IN))
                    {
                        totalBuyIn = playerTripSummaryView.Sum(x => x.BuyIn);
                        filteredRatingsToDisp.AddRange(GetRatingsToDisplay(TripDataPointsConstants.BUY_IN));
                        filteredRatingsToDisp = filteredRatingsToDisp.OrderBy(x => x.RatingTypeName).ToList();
                    }
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.CoinIn) + totalBuyIn;

                    foreach (var item in filteredRatingsToDisp)
                    {
                        ratingFound = false;
                        foreach (var playerRatingData in ratingWisePlayerDetails)
                        {
                            if (!playerRatingData.Key.IsNullOrEmpty())
                            {
                                if (playerRatingData.Key.Equals(item.RatingTypeName, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{TripDataPointsConstants.WAGER}' AND [{Localize("TRIP_DATA")}]='{item.RatingTypeName}'");
                                    decimal? ratedBuyIn = tripSummaryViewConfiguration.DataPointAttributeValues.IsDataPointInExist(DataPoints, TripDataPointsConstants.BUY_IN) ? playerRatingData.Select(x => x.BuyIn).Sum() : 0;
                                    if (foundRow != null && foundRow.Length > 0)
                                    {
                                        foundRow[0][columnHeader] = playerRatingData.Select(x => x.CoinIn).Sum()
                                            + ratedBuyIn;
                                    }
                                    else
                                    {
                                        DataRow dataRow = RatingBasedCalculation(playerRatingData, playerTripDT, TripDataPointsConstants.WAGER);
                                        dataRow[columnHeader] = playerRatingData.Select(x => x.CoinIn).Sum()
                                            + ratedBuyIn;
                                        playerTripDT.Rows.Add(dataRow);
                                    }
                                    ratingFound = true;
                                    break;
                                }
                            }
                        }
                        if (!ratingFound)
                        {
                            AddingNoDataRowWithZero(playerTripDT, TripDataPointsConstants.WAGER, columnHeader, item.RatingTypeName);
                        }
                    }
                    break;

                case TripDataPointsConstants.BUY_IN:
                    if (foundRow[0].Field<string>(columnHeader) != null && Convert.ToDecimal(foundRow[0].Field<string>(columnHeader)) > 0)
                    {
                        break;
                    }
                    decimal? totalCoinIn = 0;

                    if (tripSummaryViewConfiguration.DataPointAttributeValues.IsDataPointInExist(DataPoints, TripDataPointsConstants.COIN_IN))
                    {
                        totalCoinIn = playerTripSummaryView.Sum(x => x.CoinIn);
                        filteredRatingsToDisp.AddRange(GetRatingsToDisplay(TripDataPointsConstants.COIN_IN));
                        filteredRatingsToDisp = filteredRatingsToDisp.OrderBy(x => x.RatingTypeName).ToList();
                    }
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.BuyIn) + totalCoinIn;

                    foreach (var item in filteredRatingsToDisp)
                    {
                        ratingFound = false;
                        foreach (var playerRatingData in ratingWisePlayerDetails)
                        {
                            if (!playerRatingData.Key.IsNullOrEmpty())
                            {
                                if (playerRatingData.Key.Equals(item.RatingTypeName, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{TripDataPointsConstants.WAGER}' AND [{Localize("TRIP_DATA")}]='{item.RatingTypeName}'");
                                    decimal? ratedCoinIn = tripSummaryViewConfiguration.DataPointAttributeValues.IsDataPointInExist(DataPoints, TripDataPointsConstants.COIN_IN) ? playerRatingData.Select(x => x.CoinIn).Sum() : 0;
                                    if (foundRow != null && foundRow.Length > 0)
                                    {
                                        foundRow[0][columnHeader] = playerRatingData.Select(x => x.BuyIn).Sum()
                                            + ratedCoinIn;
                                    }
                                    else
                                    {
                                        DataRow dataRow = RatingBasedCalculation(playerRatingData, playerTripDT, TripDataPointsConstants.WAGER);
                                        dataRow[columnHeader] = playerRatingData.Select(x => x.BuyIn).Sum()
                                            + ratedCoinIn;
                                        playerTripDT.Rows.Add(dataRow);
                                    }
                                    ratingFound = true;
                                    break;
                                }
                            }
                        }
                        if (!ratingFound)
                        {
                            AddingNoDataRowWithZero(playerTripDT, TripDataPointsConstants.WAGER, columnHeader, item.RatingTypeName);
                        }
                    }
                    break;

                case TripDataPointsConstants.AVERAGE_BET:
                    int tripRatingCounter = 0;
                    decimal tableAmounts = 0;
                    decimal raceAmounts = 0;
                    decimal totalAmounts = 0;

                    foreach (var tripNumber in distinctTripNumbers)
                    {
                        tripRatingCounter = 0;
                        decimal tripTableAmounts = 0;
                        decimal tripRaceAmounts = 0;
                        var tripDetails = playerTripSummaryView.Where(x => x.TripNumber.Equals(tripNumber)).ToList();
                        foreach (var item in filteredRatingsToDisp)
                        {
                            var ratingData = tripDetails.Where(td => td.RatingTypeName != null && td.RatingTypeName.Equals(item.RatingTypeName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                            if (ratingData != null)
                            {
                                if (ratingData.RatingTypeName.Equals(RatingTypesEnum.Tables.ToString(), StringComparison.InvariantCultureIgnoreCase))
                                {
                                    tripTableAmounts = ratingData.AverageBet == null ? 0 : countOfTrips > 1 ? (ratingData.AverageBet.Value / countOfTrips) : ratingData.AverageBet.Value;
                                    tableAmounts += tripTableAmounts;
                                    tripRatingCounter++;
                                    AssignAverageBetValue(playerTripDT, dataPointName, item.RatingTypeName, columnHeader, tableAmounts);
                                    ratingFound = true;
                                }
                                else if (ratingData.RatingTypeName.Equals(AppConstants.RaceAndSports.ToString(), StringComparison.InvariantCultureIgnoreCase))
                                {
                                    tripRaceAmounts = ratingData.AverageBet == null ? 0 : countOfTrips > 1 ? (ratingData.AverageBet.Value / countOfTrips) : ratingData.AverageBet.Value;
                                    raceAmounts += tripRaceAmounts;
                                    tripRatingCounter++;
                                    AssignAverageBetValue(playerTripDT, dataPointName, item.RatingTypeName, columnHeader, raceAmounts);
                                    ratingFound = true;
                                }
                            }
                            if (!ratingFound)
                            {
                                AddingNoDataRowWithZero(playerTripDT, dataPointName, columnHeader, item.RatingTypeName);
                            }
                        }
                        totalAmounts += tripRatingCounter > 1 ? (tripTableAmounts + tripRaceAmounts) / tripRatingCounter : tripTableAmounts + tripRaceAmounts;
                    }
                    foundRow = playerTripDT.Select($"[{Localize("TRIP_DATA")}]='{seachExpression}'");
                    foundRow[0][columnHeader] = totalAmounts;
                    break;

                case TripDataPointsConstants.NUMBER_OF_RATED_DAYS:
                    foundRow[0][columnHeader] = playerTripSummaryView.Where(x => x.TripStatusID.Equals((int)tripStatus)
                    && x.NumberOfDays != null).DistinctBy(x => x.TripNumber).Sum(x => x.NumberOfDays);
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

                case TripDataPointsConstants.POINTS_EARNED:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.PointsEarned);
                    break;

                case TripDataPointsConstants.EARNED_TIER_POINTS:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.TierPointsEarned);
                    foreach (var item in filteredRatingsToDisp)
                    {
                        ratingFound = false;
                        foreach (var playerRatingData in ratingWisePlayerDetails)
                        {
                            if (!playerRatingData.Key.IsNullOrEmpty())
                            {
                                if (playerRatingData.Key.Equals(item.RatingTypeName, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{item.RatingTypeName}'");
                                    if (foundRow != null && foundRow.Length > 0)
                                    {
                                        foundRow[0][columnHeader] = (playerRatingData.Select(x => x.TierPointsEarned).Sum());
                                    }
                                    else
                                    {
                                        DataRow dataRow = RatingBasedCalculation(playerRatingData, playerTripDT, dataPointName);
                                        dataRow[columnHeader] = (playerRatingData.Select(x => x.TierPointsEarned).Sum());
                                        playerTripDT.Rows.Add(dataRow);
                                    }
                                    ratingFound = true;
                                    break;
                                }
                            }
                        }
                        if (!ratingFound)
                        {
                            AddingNoDataRowWithZero(playerTripDT, dataPointName, columnHeader, item.RatingTypeName);
                        }
                    }
                    break;
                case TripDataPointsConstants.POINTS_REDEEMED_AT_EGM:
                    foundRow[0][columnHeader] = playerTripSummaryView.Sum(x => x.PointsRedeemedAtEGM);
                    break;
                default:
                    break;
            }

        }

        private void AssignAverageBetValue(DataTable playerTripDT, string dataPointName, string ratingTypeName, string columnHeader, decimal amount)
        {
            DataRow[] foundRow = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{ratingTypeName}'");
            if (foundRow != null && foundRow.Length > 0)
            {
                foundRow[0][columnHeader] = amount;
            }
            else
            {
                DataRow dataRow = AvgBetCalculation(ratingTypeName, playerTripDT, dataPointName);
                dataRow[columnHeader] = amount;
                playerTripDT.Rows.Add(dataRow);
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

            if (!DataPoints.IsNullOrEmpty() && !dataPointAttributeValues.IsNullOrEmpty())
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
            var selectedProperties = GetSelectedProperties();
            if (selectedProperties.Count == 0)
                selectedProperties = GetSelectedProperties(includeAllProperties: true);

            var selectedRatingTypes = GetSelectedRatingTypes();
            if (selectedRatingTypes.Count == 0)
                selectedRatingTypes = GetSelectedRatingTypes(includeAllRatingTypes: true);

            return new TripDataSearchOption()
            {
                PlayerID = PlayerID,
                PromoBucketViewID = (short)UniversalPromoBucketViewId,
                FromDate = fromDate,
                ToDate = toDate.AddDays(1),
                UseGamingDate = StaticGlobalInfo.objConfigInfo.UseGamingDateForTrips,
                Properties = selectedProperties,
                TripDataPoints = GetSelectedDataPoints(),
                RatingTypes = selectedRatingTypes
            };
        }

        private List<Property> GetSelectedProperties(bool includeAllProperties = false)
        {
            List<Property> selectedProperties = new List<Property>();
            foreach (ListItem item in lstPropertyTrip.Items)
            {
                if ((item.Selected || includeAllProperties) && long.TryParse(item.Value, out long pgroupId))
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

        private List<RatingType> GetSelectedRatingTypes(bool includeAllRatingTypes = false)
        {
            List<RatingType> selectedRatingTypes = new List<RatingType>();
            var ratingsSelected = lstRatingType.Items.Cast<ListItem>().Where(item => item.Selected || includeAllRatingTypes).Count();

            if (ratingsSelected > 0)
            {
                foreach (ListItem item in lstRatingType.Items)
                {
                    if (item.Selected || includeAllRatingTypes)
                    {
                        RatingType ratingIds = new RatingType { RatingTypeID = Convert.ToInt32(item.Value), RatingTypeName = item.Text };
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
           DataTable playerTripDT, string dataPointsName)
        {

            DataRow dataRow = playerTripDT.NewRow();
            dataRow[Localize("TRIP_DATA")] = ratingWisePlayerDetail.Key;
            dataRow[AppConstants.TYPE] = dataPointsName;
            dataRow[AppConstants.DataPointName] = ratingWisePlayerDetail.Key;
            return dataRow;
        }

        private DataRow AvgBetCalculation(string ratingName,
           DataTable playerTripDT, string dataPointsName)
        {

            DataRow dataRow = playerTripDT.NewRow();
            dataRow[Localize("TRIP_DATA")] = ratingName;
            dataRow[AppConstants.TYPE] = dataPointsName;
            dataRow[AppConstants.DataPointName] = ratingName;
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

            //Remove universal property from property to display.
            properties.RemoveAll(p => p.PropertyId == AppConstants.UniversalPropertyId);

            string propCode = string.Join(", ", properties.Select(p => p.CorpProp));
            string propName = string.Join(", ", properties.Select(p => $"{p.PropertyName}-({p.CorpProp})"));
            return (propCode, propName);
        }

        private void AddingNoDataRowWithZero(DataTable playerTripDT, string dataPointName, string columnHeader, string ratingTypeName)
        {
            DataRow[] foundRows = playerTripDT.Select($"[{AppConstants.TYPE}]='{dataPointName}' AND [{Localize("TRIP_DATA")}]='{ratingTypeName}'");
            if (foundRows != null && foundRows.Length > 0)
            {
                foundRows[0][columnHeader] = AppConstants.Zero;
            }
            else
            {
                DataRow dataRow = playerTripDT.NewRow();
                dataRow[Localize("TRIP_DATA")] = ratingTypeName;
                dataRow[AppConstants.TYPE] = dataPointName;
                dataRow[AppConstants.DataPointName] = ratingTypeName;
                dataRow[columnHeader] = AppConstants.Zero;
                playerTripDT.Rows.Add(dataRow);
            }
        }

        private string CustomDataPointDisplayName(string dataPointName, string dataPointsDispName)
        {
            string datapointDisplayName;
            switch (dataPointName)
            {
                case TripDataPointsConstants.NUMBER_OF_RATED_DAYS:
                    datapointDisplayName = $"{AppConstants.TRIP} {dataPointsDispName}";
                    break;

                case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                case TripDataPointsConstants.SPEND:
                case TripDataPointsConstants.ADS:
                case TripDataPointsConstants.THEO:
                case TripDataPointsConstants.AVERAGE_DAILY_THEO:
                case TripDataPointsConstants.AVERAGE_DAILY_WIN:
                case TripDataPointsConstants.EARNED_TIER_POINTS:
                case TripDataPointsConstants.AVERAGE_BET:
                    datapointDisplayName = $"{AppConstants.TOTAL} {dataPointsDispName}";
                    break;

                case TripDataPointsConstants.COIN_IN:
                case TripDataPointsConstants.BUY_IN:
                    datapointDisplayName = $"{AppConstants.TOTAL} {TripDataPointsConstants.WAGER}";
                    break;

                default:
                    datapointDisplayName = dataPointsDispName;
                    break;
            }
            return datapointDisplayName;
        }

        private List<RatingType> GetRatingsToDisplay(string dataPointName)
        {
            List<RatingType> selectedRatings = GetSelectedRatingTypes();
            if (selectedRatings.IsNullOrEmpty())
            {
                selectedRatings = GetSelectedRatingTypes(true);
            }
            List<RatingType> validRatingsToDisplay = new List<RatingType>();
            Dictionary<string, List<RatingType>> mappedRatings = WebAppPageHelper.DataPointsAndRatingMapping();
            if (mappedRatings.ContainsKey(dataPointName))
            {
                validRatingsToDisplay = mappedRatings[dataPointName];
            }
            List<RatingType> filteredRatings = new List<RatingType>();

            foreach (var rating in selectedRatings)
            {
                if (validRatingsToDisplay.Exists(x => x.RatingTypeID.Equals(rating.RatingTypeID)))
                {
                    filteredRatings.Add(rating);
                }
            }

            return filteredRatings?.OrderBy(x => x.RatingTypeName).ToList();
        }
        #endregion

        #region Search Trip summary and validate search method.

        protected void btnTripSummarySearch_Click(object sender, EventArgs e)
        {
            PlayerTripSummaryViewGrid(isCustomSearch: true);
            updPlayerTripSummary.UpdateMode = UpdatePanelUpdateMode.Conditional;
            updPlayerTripSummary.Update();
        }

        #endregion

        #region Backend API calls.

        private void GetPlayerTripSummary(DateTime fromDate, DateTime toDate, bool isCustomSearch)
        {
            CommonShared.LoggingManager.WriteInfo("Fetching player trip summary data from API");
            try
            {
                if (PlayerTripSummary.IsNullOrEmpty() || isCustomSearch)
                {
                    TripDataSearchOption tripDataSearchOption = GetTripSearchOption(fromDate, toDate);
                    PlayerTripSummary = ApiHelper.RestApiAccess.GetPlayerTripSummary(tripDataSearchOption).ToList();
                }
            }
            catch (Exception ex)
            {
                CommonShared.LoggingManager.WriteError(ex.ToString());
            }
            CommonShared.LoggingManager.WriteInfo("Player trip summary data fetched successfully from API");
        }

        #endregion

    }
}