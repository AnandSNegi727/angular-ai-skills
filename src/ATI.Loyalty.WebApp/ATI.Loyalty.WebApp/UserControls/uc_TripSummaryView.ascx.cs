using ATI.Loyalty.WebApp;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.UserControls;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;
using System.Text;
using System.Data;
using System.Drawing;
using ATI.Loyalty.Common.Shared;
using PopertyGroup = Ati.Buckets.Models.BO.TripConfiguration;
using System.Collections.Generic;
using ATI.Loyalty.WebApp.Common;
using Ati.Buckets.Models.BO;
using ATI.Loyalty.WebApp.App_Constants;
using System.Linq;
using Ati.Buckets.Models.BO.TripConfiguration.TripSummaryView;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using ATI.Loyalty.Models.BO.Config.TripConfiguration;
using ATI.Loyalty.Models.BO.Config.TripConfiguration.SearchOption;
using CommonShared = ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_TripSummaryView : BaseUserControl
    {
        #region Variables, Constants and ViewState
        private long PlayerId = 0;
        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }

        #endregion

        #region UserControl Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                string PlayerId = "0";
                if ((this.Parent.FindControl("hdnPlayerID") as HiddenField) != null)
                {
                    PlayerId = (this.Parent.FindControl("hdnPlayerID") as HiddenField).Value;
                }
                this.PlayerId = Convert.ToInt64(PlayerId);                
                BindRatingTypes();
                BindPropertyGroup();
                SetSelectedPropertyAndRatingType();
                GenerateTripNewGrid();  //TODO : This function fills dummy data, to be removed.
                //BuildTripSummaryViewGrid(); // TODO: Use this function for further trip summary data work.               
            }           
        }

        #endregion

        private void BindPropertyGroup()
        {
            try
            {
                List<PopertyGroup.PropertyGroups> properties = new List<PopertyGroup.PropertyGroups>();
                List<PopertyGroup.PropertyGroups> propertyGroups = ApiHelper.RestApiAccess.GetAllPropertyGroups(true)?.Where(x => x.Active).ToList();
                properties.AddRange(propertyGroups);

                lstPropertyTrip.Items.Clear();
                if (properties != null && properties.Count != 0)
                {
                    lstPropertyTrip.DataSource = properties.OrderBy(p => p.Name);
                    lstPropertyTrip.DataTextField = GlobalConstants.NAME;
                    lstPropertyTrip.DataValueField = GlobalConstants.ID;
                    lstPropertyTrip.DataBind();
                }

                foreach (ListItem item in lstPropertyTrip.Items)
                {
                    if (item.Value != "-1")
                    {
                        List<PopertyGroup.Property> PropertyGroupsProperties = propertyGroups.FirstOrDefault(p => p.ID.Equals(Convert.ToInt32(item.Value)))?.PropertyGroupsProperties;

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
                LoggingManager.WriteError(ex.ToString());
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
                || x.RatingTypeName == AppConstants.OtherRatingType);

                lstRatingType.Items.Clear();
                if (ratingTypes != null && ratingTypes.Count != 0)
                {
                    lstRatingType.DataSource = ratingTypes;
                    lstRatingType.DataTextField = "RatingTypeName";
                    lstRatingType.DataValueField = "RatingTypeID";
                    lstRatingType.DataBind();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());               
            }
        }

        private void SetSelectedPropertyAndRatingType()
        {
            try
            {
                TripSummaryView tripSummaryView = null;
                if (Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] != null)
                {
                    var CacheTripSumaryView = (CacheTripSummaryView)Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG];
                    if (CacheTripSumaryView != null)
                    {
                        tripSummaryView = CacheTripSumaryView.TripSummaryView;
                    }
                    else
                    {
                        tripSummaryView = ApiHelper.RestApiAccess.GetTripViews(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER, true, true, true);
                        Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] = new CacheTripSummaryView() { CachedTime = DateTime.Now, TripSummaryView = tripSummaryView };
                    }
                }
                else
                {
                    tripSummaryView = ApiHelper.RestApiAccess.GetTripViews(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER, true, true, true);
                    Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] = new CacheTripSummaryView() { CachedTime = DateTime.Now, TripSummaryView = tripSummaryView };
                }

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
                LoggingManager.WriteError(ex.ToString());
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

            Session["TripPrdAttributeType"] = "S";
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
                        hpc.NavigateUrl = "../DashBoardTrips.aspx?UPlayerId=" + Session[GlobalConstants.UniversalPlayerId_Str] + "&PlayerId=" + Session[GlobalConstants.PLAYER_ID] + "&";
                        e.Row.Cells[i].Controls.Add(hpc);
                    }
                }
                if (e.Row.Cells[0].Text == "Total Actual Win/Loss")
                {
                    e.Row.Cells[0].ID = "trActualWin";
                    e.Row.Cells[0].AddCssClass("fa fa-caret-down");
                    e.Row.Cells[0].Attributes.Add("onclick", "ToggleGridView(trActualWin);");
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

        private void ResetGridView()
        {
            gvTripList.Columns.Clear();
            gvTripList.DataSource = null;
            gvTripList.DataBind();
            gvTripList.Visible = true;
        }
        

        private void BuildTripSummaryViewGrid()
        {
            DataSet ds = new DataSet();
            try
            {
                ResetGridView();
                DataTable dt = GenerateDataSetForGrid();
                ds.Tables.Add(dt);

                //TODO: Have to remove these hard coded Header Text and data field with dataset header text.
                gvTripList.Columns.Add(new BoundField() { HeaderText = "Trip Data", DataField = "Trip Data" });
                gvTripList.Columns.Add(new BoundField() { HeaderText = "Last 12 Trip", DataField = "Last 12 Trip" });
                gvTripList.Columns.Add(new BoundField() { HeaderText = "Last 10 Day", DataField = "Last 10 Day" });
                gvTripList.Columns.Add(new BoundField() { HeaderText = "Last 5 Month", DataField = "Last 5 Month" });
                gvTripList.DataSource = dt;
                gvTripList.DataBind();
            }
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }        

        /// <summary>
        /// Method to generate gridview data.
        /// </summary>
        /// <returns></returns>
        private DataTable GenerateDataSetForGrid()
        {
            DataSet dataSet = new DataSet();
            DataTable dataTable = new DataTable();
            try
            {                
                dataTable.Columns.Add("Trip Data");
                
                var datapoints = new List<string>() { "NumDaysPlayed", "TripNumber", "Theo", "Actual", "AvgDailyTheo", "AvgDailyWorth", "CoinIn", "TimePlayed", "PointEarned", "CompEarned", "TierPointsEarned" };
                
                //Adding Data Points to Dataset
                foreach (var points in datapoints)
                {
                    string dataPointsDisplayName = GetDataPointDisplayName(points);

                    if (!string.IsNullOrEmpty(dataPointsDisplayName))
                    {
                        DataRow row = dataTable.NewRow();
                        row["Trip Data"] = dataPointsDisplayName;
                        dataTable.Rows.Add(row);
                    }
                }

                //TODO : Have to check this for better usage.
                TripSummaryView tripSummaryView = null;
                if (Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] != null)
                {
                    var CacheTripSumaryView = (CacheTripSummaryView)Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG];
                    if (CacheTripSumaryView != null)
                    {
                        tripSummaryView = CacheTripSumaryView.TripSummaryView;
                    }
                    else
                    {
                        tripSummaryView = ApiHelper.RestApiAccess.GetTripViews(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER, true, true, true);
                        Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] = new CacheTripSummaryView() { CachedTime = DateTime.Now, TripSummaryView = tripSummaryView };
                    }
                }
                else
                {
                    tripSummaryView = ApiHelper.RestApiAccess.GetTripViews(CommonShared.GlobalConstants.TRIPSUMMARYVIEWIDENTIFIER, true, true, true);
                    Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] = new CacheTripSummaryView() { CachedTime = DateTime.Now, TripSummaryView = tripSummaryView };
                }

                List<TripPeriodMappingAttributeValues> tripPeriodMappingAttributeValues = GetEnterpriseComparisionPeriods();//tripSummaryView.PeriodAttributeValues;
                //Creating a dummy list of period attributes for data display once we will get trip attribute id from db it will not be required
                List<TripPeriodAttributes> tripPeriodMappings = GetAllComparisionPeriod(); // GetTripPeriodAttributes();
                //List<string> tripPeriodAttributes = new() { "LastTrip", "LastMonth", "LastDays" };

                //TODO : Pass appropriate input params to FetchPlayerTripSummaryRawData
                TripDataSearchOption tripDataSearchOption = new TripDataSearchOption();
                tripDataSearchOption.PlayerID = PlayerId;
                
                List<PlayerTripDetail> response = GetPlayerTripSummary(tripDataSearchOption);
                if (response != null)
                {
                    //TODO: Check for comparision period.
                    var comparisionPeriodGroupedData = response; //response.GroupBy(x => x.).Select(group => group.ToList()).ToList();

                    //Fetching values on comparision periods
                    List<string> properties = new List<string>();

                    foreach (var periodAttributes in tripPeriodMappingAttributeValues)
                    {
                        TripPeriodAttributes tripPeriodDetail = tripPeriodMappings.Where(x => x.TripPeriodAttributeID == periodAttributes.TripPeriodAttributeID).FirstOrDefault();
                        string periodAttributeName = ReplaceWhitespace(tripPeriodDetail.TripPeriodAttributeDisplayName, string.Empty);

                        //TODO: Check for comparision period.
                        var comparisonPeriodData = response; //response.Where(x => x.ComparionPeriodId == periodAttributeName).Take(Convert.ToInt32(periodAttributes.Value1)).ToList();
                        //Adding Column

                        string columnHeader = GetColumnHeader(periodAttributeName, periodAttributes.Value1);
                        dataTable.Columns.Add(columnHeader);
                        foreach (var dataPoint in datapoints)
                        {
                            string dataPointSeachExpression = GetDataPointDisplayName(dataPoint);
                            DataRow[] foundRow = dataTable.Select($"[Trip Data]='{dataPointSeachExpression}'");
                            if (foundRow.Length > 0)
                            {
                                //TODO: Check for comparision period data in below commented line.
                                //foundRow[0][columnHeader] = GetTotalValue(comparisonPeriodData, dataPoint);
                            }
                        }
                    }

                    foreach (var comparisionPeriodData in comparisionPeriodGroupedData)
                    {
                        //TODO: Please check for comparison period data as new model dont have comparison period Id.
                        //foreach (var data in comparisionPeriodData)
                        //{
                        //    properties.Add(data.PropertyName);

                        //}
                        properties = properties.Distinct().ToList();
                        string.Join(",", properties);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
            return dataTable;
        }

        private List<TripPeriodAttributes> GetTripPeriodAttributes()
        {
            List<TripPeriodAttributes> tripPeriodAttributes = new List<TripPeriodAttributes>();
            try
            {
                tripPeriodAttributes.Add(new TripPeriodAttributes { TripPeriodAttributeID = 0, TripPeriodAttributeDisplayName = "--Select--" });
                List<TripPeriodAttributes> lstTripPeriodAttributes = ApiHelper.RestApiAccess.GetAllPeriodAttributes('S');
                if (lstTripPeriodAttributes != null && lstTripPeriodAttributes.Count > 0)
                {
                    tripPeriodAttributes.AddRange(lstTripPeriodAttributes);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
            return tripPeriodAttributes;
        }

        #region TODO: These functions to be removed, Please check further.

        private string GetDataPointDisplayName(string dataPointsName)
        {
            //TODO : To Remove this list with DB value.
            string DisplayName = string.Empty;
            switch(dataPointsName)
            {
                case "PropertyName": 
                    DisplayName = "Property";
                    break;

                case "TripStartDate":
                    DisplayName = "Dates";
                    break;

                case "NumDaysPlayed":
                    DisplayName = "Rated Days";
                    break;

                case "TripNumber":
                    DisplayName = "Number Of Trips";
                    break;

                case "Theo":
                    DisplayName = "Total Theo";
                    break;

                case "TimePlayed":
                    DisplayName = "Time Played";
                    break;

                case "AvgDailyTheo":
                    DisplayName = "ADT";
                    break;

                case "AvgDailyWorth":
                    DisplayName = "ADW";
                    break;

                case "CoinIn":
                    DisplayName = "Coin In";
                    break;
            }            
            return DisplayName;

        }  

        private static readonly Regex sWhitespace = new Regex(@"\s+");
        public static string ReplaceWhitespace(string input, string replacement)
        {
            return sWhitespace.Replace(input, replacement);
        }

        private string GetColumnHeader(string columnName, string dynamicValue)
        {
            //TODO : To Remove this with DB value.
            string columnHeader = string.Empty;
            switch (columnName)
            {
                case "LastTrip":
                    columnHeader = $"Last {dynamicValue} Trip";
                    break;
                case "LastMonth":
                    columnHeader = $"Last {dynamicValue} Month";
                    break;
                case "LastDays":
                    columnHeader = $"Last {dynamicValue} Day";
                    break;
                default:
                    columnHeader = columnName;
                    break;
            }
            return columnHeader;
        }

        private decimal GetTotalValue(List<PlayerTripDetail> playerTripSummaryView, string dataPoint)
        {
            decimal result = 0;
            //TODO: Please check new model have missing variables;
            //switch (dataPoint)
            //{
            //    case "NumDaysPlayed":
            //        result = playerTripSummaryView.Sum(x => x.NumberOfDays);
            //        break;
            //    case "TripNumber":
            //        result = playerTripSummaryView.Count;
            //        break;
            //    case "Theo":
            //        result = playerTripSummaryView.Sum(x => x.Theo);
            //        break;
            //    case "Actual":
            //        result = playerTripSummaryView.Sum(x => x.Actual);
            //        break;
            //    case "AvgDailyTheo":
            //        result = playerTripSummaryView.Sum(x => x.AvgDailyTheo);
            //        break;
            //    case "AvgDailyWorth":
            //        result = playerTripSummaryView.Sum(x => x.AvgDailyWorth);
            //        break;
            //    case "CoinIn":
            //        result = playerTripSummaryView.Sum(x => x.CoinIn);
            //        break;
            //    case "TimePlayed":
            //        result = playerTripSummaryView.Sum(x => x.TimePlayed);
            //        break;
            //    case "PointEarned":
            //        result = playerTripSummaryView.Sum(x => x.PointEarned);
            //        break;
            //    case "CompEarned":
            //        result = playerTripSummaryView.Sum(x => x.CompEarned);
            //        break;
            //    case "TierPointsEarned":
            //        result = playerTripSummaryView.Sum(x => x.TierPointsEarned);
            //        break;
            //    default:
            //        break;
            //}
            return result;
        }

        private List<TripPeriodMappingAttributeValues> GetEnterpriseComparisionPeriods()
        {
            //TODO : Remove this with DB value.
            return new List<TripPeriodMappingAttributeValues>() {
                new TripPeriodMappingAttributeValues {
                    Value1 = "12",
                    TripPeriodAttributeID = 106,
                },
                new TripPeriodMappingAttributeValues {
                    Value1 = "10",
                    TripPeriodAttributeID = 107,
                },
                new TripPeriodMappingAttributeValues {
                    Value1 = "5",
                    TripPeriodAttributeID = 108,
                }
            };
        }

        private List<TripPeriodAttributes> GetAllComparisionPeriod()
        {
            //TODO : To remove this with DB saved value.
            string json = @"[
    {
                'TripPeriodAttributeID': 105,
      'TripPeriodAttributeDisplayName': 'Current Trip'
    },
    {
                'TripPeriodAttributeID': 106,
      'TripPeriodAttributeDisplayName': 'Last Trip'
    },
    {
                'TripPeriodAttributeID': 107,
      'TripPeriodAttributeDisplayName': 'Last Days'
    },
    {
                'TripPeriodAttributeID': 108,
      'TripPeriodAttributeDisplayName': 'Last Month'
    },
    {
                'TripPeriodAttributeID': 109,
      'TripPeriodAttributeDisplayName': 'MTD'
    },
    {
                'TripPeriodAttributeID': 110,
      'TripPeriodAttributeDisplayName': 'YTD'
    },
    {
                'TripPeriodAttributeID': 111,
      'TripPeriodAttributeDisplayName': 'LTD'
    }
  ]";


            List<TripPeriodAttributes> tripPeriodAttributes = new List<TripPeriodAttributes>();
            tripPeriodAttributes = JsonConvert.DeserializeObject<List<TripPeriodAttributes>>(json);
            return tripPeriodAttributes;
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

        #endregion

        #region Backend API calls.

        private List<PlayerTripDetail> GetPlayerTripSummary(TripDataSearchOption tripDataSearchOption)
        {
            List<PlayerTripDetail> tripSummaryViewInfo = new List<PlayerTripDetail>();
            try
            {
                tripSummaryViewInfo = ApiHelper.RestApiAccess.GetPlayerTripSummary(tripDataSearchOption).ToList();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
            return tripSummaryViewInfo;
        }

        #endregion

        #endregion

    }

    //TODO : Cache can be used like this. Can discuss for that? 
    public class CacheTripSummaryView
    {
        public DateTime CachedTime { get; set; }
        public TripSummaryView TripSummaryView { get; set; }
    }

    public class CachePlayerTripSummary
    {
        public DateTime DateTime { get; set; }
        
        //TODO : Fetched Raw data from backend API for player specific trip summary view
        //public TripSummaryViewInfo TripSummaryViewInfo { get; set; }
    }

}