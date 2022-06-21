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
                GenerateTripNewGrid();
            }           
        }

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
                    lstPropertyTrip.DataTextField = "Name";
                    lstPropertyTrip.DataValueField = "ID";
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
                        tripSummaryView = ApiHelper.RestApiAccess.GetTripViews(AppConstants.SummaryViewIdentifier, true, true, true);
                        Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] = new CacheTripSummaryView() { CachedTime = DateTime.Now, TripSummaryView = tripSummaryView };
                    }
                }
                else
                {                    
                    tripSummaryView = ApiHelper.RestApiAccess.GetTripViews(AppConstants.SummaryViewIdentifier, true, true, true);
                    Session[AppConstants.TRIP_SUMMARY_VIEW_CACHE_CONFIG] = new CacheTripSummaryView() { CachedTime = DateTime.Now, TripSummaryView = tripSummaryView };
                }

                if(tripSummaryView != null)
                {
                    List<TripConfigurationSetting> properties = (tripSummaryView.TripConfigurationSettings?.Where(x => x.SettingKey == AppConstants.SummaryViewPropertySettingKey)).ToList();
                    List<TripConfigurationSetting> ratings = (tripSummaryView.TripConfigurationSettings?.Where(x => x.SettingKey == AppConstants.SummaryViewRatingSettingKey)).ToList();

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
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private void BuildTripSummaryViewGrid()
        {
            try
            {
                ResetGridView();
            }
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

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

    }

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