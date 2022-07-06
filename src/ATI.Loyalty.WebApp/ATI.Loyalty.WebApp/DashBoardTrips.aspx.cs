using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using BUSINESS.Enums;
using BUSINESS.ExtendedBucketModels;
using BUSINESS.Utility;
using BUSINESS.Utitlity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.WebApp.Common;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO;
using System.Web.UI.HtmlControls;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardTrips : System.Web.UI.Page
    {
        //TO-DO --- Development is in progress , not removing commented and unused code once done , will remove unused and commented code

        #region Variable Declaration
        List<string> StringLabel = new List<string>();
        List<string> SelectedParameters = null;
        List<Color> colors = new List<Color>();
        long playerID = 0, _lnPropId;
        readonly TripManager objTripManager = new TripManager();

        private List<BucketInfo> BucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();

        private static List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewInfo;

        public int PromoBucketViewId => GetPromoBucketViewID();
        protected string UniPromoBucketViewName
        {
            get => (ViewState["UniPromoBucketViewName"] != null)
                    ? ViewState["UniPromoBucketViewName"].ToString()
                    : null;
            set => ViewState["UniPromoBucketViewName"] = value;
        }
        protected string TierPointBucketViewName
        {
            get => (ViewState["TierPointBucketViewName"] != null)
                   ? ViewState["TierPointBucketViewName"].ToString()
                   : null;
            set => ViewState["TierPointBucketViewName"] = value;
        }

        protected LifeToTripHistory _totalTripDetails
        {
            get => (ViewState["LifeToTripHistory"] != null)
                    ? (LifeToTripHistory)ViewState["LifeToTripHistory"]
                    : null;
            set => ViewState["LifeToTripHistory"] = value;
        }

        protected TripCardDetails _tripCardDetails
        {
            get => (ViewState["TripCardDetails"] != null)
                    ? (TripCardDetails)ViewState["TripCardDetails"]
                    : null;
            set => ViewState["TripCardDetails"] = value;
        }

        protected int _ratingIndex
        {
            get => (Session["RatingIndex"] != null)
                    ? (int)Session["RatingIndex"]
                    : 0;
            set => Session["RatingIndex"] = value;
        }


        protected List<SingleTripHistory> _singleTripDetails
        {
            get => (ViewState["SingleTripHistory"] != null)
                    ? (List<SingleTripHistory>)ViewState["SingleTripHistory"]
                    : null;
            set => ViewState["SingleTripHistory"] = value;
        }

        protected List<BucketViewDetails> _lifeToTripBucketsHistory
        {
            get => (ViewState["BucketViewDetails"] != null)
                    ? (List<BucketViewDetails>)ViewState["BucketViewDetails"]
                    : null;
            set => ViewState["BucketViewDetails"] = value;
        }
        private enum DateFilter
        {
            /// <summary>
            /// Month to date
            /// </summary>
            MTD = 1,
            /// <summary>
            /// The past month
            /// </summary>
            PastMonth = 2,
            /// <summary>
            /// The past two months
            /// </summary>
            PastTwoMonths = 3,

            /// <summary>
            /// The past Three months
            /// </summary>
            PastThreeMonths = 4,
            /// <summary>
            /// The past six months
            /// </summary>
            PastSixMonths = 5,
            /// <summary>
            /// The Year To Date
            /// </summary>
            YTD = 6,
            /// <summary>
            /// The past year
            /// </summary>
            PastYear = 7,
            /// <summary>
            /// The past Two year
            /// </summary>
            PastTwoYear = 8,
            /// <summary>
            /// Life to date
            /// </summary>
            LTD = 9,
            /// <summary>
            /// The custom
            /// </summary>
            Custom = 10
        }

        private const string DATE_FORMAT = "MM/dd/yyyy";
        private const string BTNCSS = "btn bg-olive";
        private const string BTNCSS_ACTIVE = "btn bg-olive active";
        private const string CLASS = "class";
        #endregion

        #region Property Declaration

        private List<long> _RatingIDs
        {
            get
            {
                return (ViewState["RatingIDs"] != null)
                    ? (List<long>)ViewState["RatingIDs"]
                    : null;
            }
            set { ViewState["RatingIDs"] = value; }
        }
        #endregion

        #region Events
        /// <summary>
        ///  Page Load event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {

            Session["PlayerDashBoard"] = null;
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");
            if (Session["GROUPPERMISSIONS"] == null) { Response.Redirect("Login.aspx"); }
            try
            {
                playerID = Convert.ToInt64(Session["PlayerId"]);
                LoadUniversalTierBucketViewName();
                if (!Page.IsPostBack)
                {
                    btnDateTripHistry.AddCssClass("active");
                    //BindDateRange();
                    //BindBucket();
                    //BindAllTripDataWithBuckets();

                    BindAllDataForTripRatings();
                    //New new stuff
                    if (viewGraph2() > 0)
                    {
                        divGraph1.Visible = false;
                        divGraph2.Visible = true;
                    }
                    else
                    {
                        divGraph1.Visible = true;
                        divGraph2.Visible = false;
                    }
                    PopulateLineChart();
                    checkAllParameter();
                }
                DisplayPropertyName();
                if (Session["IsRedirect"] != null && Convert.ToBoolean(Session["IsRedirect"]) == true)
                {
                    tripHistryTab_Click(btnPlyrTrpHstry, null);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void LoadUniversalTierBucketViewName()
        {
            if (string.IsNullOrWhiteSpace(UniPromoBucketViewName))
            {
                UniPromoBucketViewName = GetUniversalPromoBucketViewName();
            }

            if (string.IsNullOrWhiteSpace(TierPointBucketViewName))
            {
                TierPointBucketViewName = GetTierPromoBucketViewName();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnSelect control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSelect_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton btn = (LinkButton)sender;
                string[] para = btn.CommandArgument.Split('|');
                hidTripNumber.Value = para[0];
                hidPropertyID.Value = para[1];

                DataSet ds = objTripManager.USP_UC_PL_TripHistory_TripRatingList(109172, 5, 1, DateTime.Now, new List<Properties>(), new List<RatingIds>());
                //DataSet ds = objTripManager.USP_UC_PL_TripHistory_TripRatingList(playerID, Convert.ToInt64(hidTripNumber.Value), Convert.ToInt64(hidPropertyID.Value));
                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            List<long> ratingIDs = new List<long>();
                            foreach (DataRow dr in ds.Tables[0].Rows)
                            {
                                ratingIDs.Add(Convert.ToInt64(dr["RatingID"]));
                            }
                            _RatingIDs = ratingIDs;
                            _ratingIndex = 0;
                            DisplayRating();
                        }
                        else
                        {
                            _RatingIDs = null;
                            _ratingIndex = 0;
                            DisplayRating();
                        }
                    }
                }
            }
            catch { };
        }
        /// <summary>
        /// Displays the rating.
        /// </summary>
        private void DisplayRating()
        {
            if (_RatingIDs != null)
            {
                int index = 0;
                if (int.TryParse(_ratingIndex.ToString(), out index))
                {
                    try
                    {
                        DataSet ds = objTripManager.USP_UC_PL_TripHistory_TripRating(_RatingIDs[index]);
                        if (ds != null)
                        {
                            if (ds.Tables.Count > 0)
                            {
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    WebAppPageHelper.ModifyRatingDataUsingGroupPermissionRowWise(ds, (GroupPermissionInfo)Session["GROUPPERMISSIONS"]);
                                    grdVwRatingType.DataSource = ds;
                                    grdVwRatingType.DataBind();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("DisplayRating", "DashBoardTrips", ex.ToString());
                    }
                    btnPrevious.Enabled = index > 0;
                    btnNext.Enabled = index < _RatingIDs.Count() - 1;
                }
            }
            else
            {
                grdVwRatingType.DataSource = null;
                grdVwRatingType.DataBind();
                btnPrevious.Enabled = false;
                btnNext.Enabled = false;
            }
            updPnlRtngType.Update();
        }

        private void BindDateRange()
        {
            var dataSource = Enum.GetValues(typeof(DateFilter))
                                                    .Cast<DateFilter>()
                                                    .ToDictionary(i => (int)i, i => string.Concat(i.ToString().Select(x => Char.IsUpper(x) ? " " + x : x.ToString())));
            //ddlLtdTripsDateRange.DataSource = dataSource;
            //ddlLtdTripsDateRange.DataTextField = "Value";
            //ddlLtdTripsDateRange.DataValueField = "Key";
            //ddlLtdTripsDateRange.DataBind();
            //ddlLtdTripsDateRange.SelectedValue = Convert.ToString((int)DateFilter.LTD);


            ddlPreSetView.DataSource = dataSource;
            ddlPreSetView.DataTextField = "Value";
            ddlPreSetView.DataValueField = "Key";
            ddlPreSetView.DataBind();
            ddlPreSetView.SelectedValue = Convert.ToString((int)DateFilter.LTD);

        }

        /// <summary>
        /// Handles the Click event of the btnPrevious control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPrevious_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (int.TryParse(_ratingIndex.ToString(), out index))
            {
                _ratingIndex = (index - 1);
                DisplayRating();
            }
        }
        /// <summary>
        /// Handles the Click event of the btnNext control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnNext_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (int.TryParse(_ratingIndex.ToString(), out index))
            {
                _ratingIndex = (index + 1);
                DisplayRating();
            }
        }
        /// <summary>
        /// Properties the name.
        /// </summary>
        /// <param name="propertyid">The propertyid.</param>
        /// <returns></returns>
        protected string PropertyName(long propertyid)
        {
            try
            {
                DataSet ds = objTripManager.usp_UC_X_Property_GetByKey(propertyid);
                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            return ds.Tables[0].Rows[0]["PropertyName"].ToString();
                        }
                    }
                }
            }
            catch { }
            return "";
        }
        /// <summary>
        /// Handles the SelectedIndexChanged1 event of the ddlPreSetView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        //protected void ddlPreSetView_SelectedIndexChanged1(object sender, EventArgs e)
        //{
        //    //ScriptManager.RegisterStartupScript(Page, this.GetType(), "changeDisplay", "DisplayRefresh();", true);
        //    dvCustomStrtDateChart.Visible = dvCustomEndDateChart.Visible = ddlLtdTripsDateRange.SelectedItem.Text.Trim().Equals(DateFilter.Custom.ToString(), StringComparison.InvariantCultureIgnoreCase);
        //    if (viewGraph2() == 0) getGraph();

        //}
        /// <summary>
        /// Handles the Click event of the btnLineGraph control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnLineGraph_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            checkAllParameter();
            getGraph();
        }
        /// <summary>
        /// Handles the SelectedIndexChanged event of the chkBoxListParameters control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkBoxListParameters_SelectedIndexChanged(object sender, EventArgs e)
        {

            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            //string value = string.Empty;
            //string result = Request.Form["__EVENTTARGET"];
            //string[] checkedBox = result.Split('$'); ;
            //int index = int.Parse(checkedBox[checkedBox.Length - 1]);
            //if (chkBoxListParameters.Items[index].Selected && chkBoxListParameters.Items[index].Value == "All")
            //{
            //    checkAllParameter();
            //}
            //else if (chkBoxListParameters.Items[index].Selected == false && chkBoxListParameters.Items[index].Value == "All")
            //{
            //    unCheckAllParameter();
            //}

            getGraph();
        }

        #endregion

        #region Method Declaration
        /// <summary>
        /// Populates the line chart.
        /// </summary>
        void PopulateLineChart()
        {
            UltraChart1.Visible = false;
            PopulateLabelsForCheckBoxList();
            chkBoxListParameters.DataSource = StringLabel;
            chkBoxListParameters.DataBind();
        }

        /// <summary>
        /// Populates the labels for CheckBox list.
        /// </summary>
        private void PopulateLabelsForCheckBoxList()
        {
            StringLabel.Add("TotalTheo");
            StringLabel.Add("Earned");
            //StringLabel.Add("Issued");
            StringLabel.Add("DaysPlayed");
            StringLabel.Add("TotalActual");
            StringLabel.Add("TierPointsEarned");
            StringLabel.Add("Redeemed");
            StringLabel.Add("TimePlayed");
        }

        /// <summary>
        /// Checks all parameter.
        /// </summary>
        void checkAllParameter()
        {
            for (int i = 0; i < chkBoxListParameters.Items.Count; i++)
            {
                chkBoxListParameters.Items[i].Selected = true;
            }
        }
        /// <summary>
        /// Uns the check all parameter.
        /// </summary>
        void unCheckAllParameter()
        {
            for (int i = 0; i < chkBoxListParameters.Items.Count; i++)
            {
                chkBoxListParameters.Items[i].Selected = false;
            }
        }
        /// <summary>
        /// Gets the graph.
        /// </summary>
        private void getGraph()
        {
            UltraChart1.Visible = false;
            UltraChart1.Series.Clear();
            GetSelectedParameters();
            if (SelectedParameters.Count > 0)
            {
                UltraChart1.Visible = true;
            }
            DataSet dsChart = new DataSet();
            DateTime dtfrom = new DateTime(1900, 1, 1);
            DateTime dtto = DateTime.Now;

            var bucketIds = GetSelectedBucketsForChart();
            var dtBucketViews = new DataTable();
            dtBucketViews.Columns.Add("BucketViewID", typeof(long));

            if (!ddlChartBuckets.SelectedValue.Equals("0")
                && int.TryParse(ddlChartBuckets.SelectedValue, out int bucketId))
            {
                dtBucketViews.Rows.Add(bucketId);
            }
            else
            {
                if (bucketIds != null) { bucketIds.ForEach(bv => { dtBucketViews.Rows.Add(bv.BucketId); }); }
            }
            var tierPointBucketViewID = GetTierPromoBucketViewId();

            TripManager objTripManager = new TripManager();
            _lnPropId = Convert.ToInt64(Session["DefaultProp"]);
            playerID = Convert.ToInt64(Session["PlayerId"]);

            (DateTime? startDate, DateTime? endDate) = GetStartEndDateTime(Convert.ToInt32(ddlPreSetView.SelectedValue), true);
            dsChart = objTripManager.GetTripHistoryDetails(_lnPropId, playerID, startDate.Value, endDate.Value, tierPointBucketViewID, 0, dtBucketViews);

            List<int> LabelValues = new List<int>();
            List<int> LabelValuesSorted = new List<int>();

            Color[] chartColors = colors.ToArray<Color>();
            if (dsChart.Tables.Count > 0 && dsChart.Tables[0].Rows.Count > 0)
            {
                chkBoxListParameters.Visible = true;
                UltraChart1.Visible = true;
                foreach (DataRow r in dsChart.Tables[0].Rows)
                {
                    LabelValues.Add(Convert.ToInt32(r[0]));
                }

                LabelValuesSorted = LabelValues.Distinct().OrderBy(t => t).ToList<int>();
                if (SelectedParameters.Count > 0)
                {
                    foreach (string strParameter in SelectedParameters)
                    {
                        if (strParameter != "All")
                        {
                            if (dsChart.Tables.Count > 0)
                            {
                                Infragistics.UltraChart.Resources.Appearance.NumericSeries gwElevSeries = new Infragistics.UltraChart.Resources.Appearance.NumericSeries();
                                gwElevSeries.Key = strParameter;
                                gwElevSeries.Label = strParameter;
                                List<int> SelectedIds = new List<int>();
                                int rowIndex = GetRowIndex(strParameter);

                                foreach (int Label in LabelValuesSorted)
                                {
                                    dsChart.Tables[0].DefaultView.RowFilter = $"TripNumber=" + Label;
                                    DataView dv = dsChart.Tables[0].DefaultView;
                                    if (dv.Count > 0)
                                    {
                                        var chartValues = !string.IsNullOrEmpty(dv[0].Row[rowIndex].ToString()) ? dv[0].Row[rowIndex] : 0;
                                        if (strParameter.Equals("TierPointsEarned"))
                                        {
                                            var tierPointBucketId = bucketViewInfo?.FirstOrDefault(x => x.Id.Equals(tierPointBucketViewID))?.BucketInfo.FirstOrDefault().Id;
                                            var dataPrecision = BucketInfoCollection.FirstOrDefault(buck => buck.ID.Equals(tierPointBucketId))?.DataPrecision ?? 0;
                                            var tierPointValues = GetFormattedAmount(Convert.ToDecimal(chartValues), dataPrecision);
                                            gwElevSeries.Points.Add(new Infragistics.UltraChart.Resources.Appearance.NumericDataPoint(Convert.ToInt64(tierPointValues), Convert.ToString(dv[0].Row[0]), false));
                                        }
                                        else
                                        {
                                            var points = Convert.ToInt64(Math.Round(Convert.ToDecimal(chartValues), 1));
                                            gwElevSeries.Points.Add(new Infragistics.UltraChart.Resources.Appearance.NumericDataPoint(points, Convert.ToString(dv[0].Row[0]), false));
                                        }
                                    }
                                    else
                                    {
                                        gwElevSeries.Points.Add(new Infragistics.UltraChart.Resources.Appearance.NumericDataPoint(0, Convert.ToString(Label), false));
                                    }
                                }
                                UltraChart1.Series.Add(gwElevSeries);
                            }
                        }

                        UltraChart1.ColorModel.ModelStyle = Infragistics.UltraChart.Shared.Styles.ColorModels.CustomLinear;
                        UltraChart1.ColorModel.CustomPalette = chartColors;
                        UltraChart1.Series.DataBind();
                        UltraChart1.Axis.Y.Extent = 40;
                        UltraChart1.Legend.Visible = true;
                        System.Drawing.Font sf = new System.Drawing.Font("Microsoft Sans Serif", 10);
                        UltraChart1.Legend.Font = sf;
                        UltraChart1.Legend.BackgroundColor = System.Drawing.Color.Transparent;
                        UltraChart1.Border.Color = System.Drawing.Color.Transparent;

                    }
                }
                else
                {
                    UltraChart1.Visible = false;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowLineGraphMessage", "ShowLineGraphMessage();", true);
                }
            }
            else
            {
                chkBoxListParameters.Visible = false;
                UltraChart1.Visible = false;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowLineGraphMessage", "ShowLineGraphMessage();", true);
            }
        }
        /// <summary>
        /// Gets the selected parameters.
        /// </summary>
        void GetSelectedParameters()
        {
            SelectedParameters = new List<string>();
            for (int i = 0; i < chkBoxListParameters.Items.Count; i++)
            {
                if (chkBoxListParameters.Items[i].Selected == true)
                {
                    SelectedParameters.Add(chkBoxListParameters.Items[i].Value.Replace(" ", string.Empty));

                    switch (chkBoxListParameters.Items[i].Value.Replace(" ", string.Empty))
                    {
                        case "TotalTheo":
                            colors.Add(Color.Red);
                            break;
                        case "Earned":
                            colors.Add(Color.Green);
                            break;
                        case "Issued":
                            colors.Add(Color.Orange);
                            break;
                        case "DaysPlayed":
                            colors.Add(Color.Blue);
                            break;
                        case "TotalActual":
                            colors.Add(Color.Violet);
                            break;
                        case "TierPointsEarned":
                            colors.Add(Color.Gray);
                            break;

                        case "Redeemed":
                            colors.Add(Color.Brown);
                            break;
                        case "TimePlayed":
                            colors.Add(Color.Cyan);
                            break;

                    }
                }
            }
        }
        /// <summary>
        /// Displays the name of the property.
        /// </summary>
        private void DisplayPropertyName()
        {
            if (Session["DefaultProp"] != null)
            {
                PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                DataSet DsDefaultProperty = _propertyDetailManager.GetPropertyByPropID(Convert.ToInt64(Session["DefaultProp"]));
                if (DsDefaultProperty.Tables.Count > 0)
                {
                    if (DsDefaultProperty.Tables[0].Rows.Count > 0)
                    {
                        if (Convert.ToString(DsDefaultProperty.Tables[0].Rows[0]["PropertyName"]).Length > 40)
                            lblDefaultProperty.Text = Convert.ToString(DsDefaultProperty.Tables[0].Rows[0]["PropertyName"]).Substring(0, 40);
                        else
                            lblDefaultProperty.Text = Convert.ToString(DsDefaultProperty.Tables[0].Rows[0]["PropertyName"]);
                    }
                }

            }
        }
        /// <summary>
        /// Views the graph2.
        /// </summary>
        /// <returns></returns>
        private int viewGraph2()
        {
            GroupPermissionInfo objGroupPermission;
            int levelView = 0;
            objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            try
            {
                if (objGroupPermission.DATADISPLAYVIEW)
                    levelView = 1;

                if (objGroupPermission.DATADISPLAYCUSTOMVIEW)
                    levelView = 2;
            }
            catch
            { };

            return levelView;
        }
        #endregion

        #region "Life To Date Trip And Chart Functions"

        //private void BindAllTripDataWithBuckets()
        //{
        //    try
        //    {
        //        short defaultPrecision = 2;
        //        long playerID = Convert.ToInt64(Session["PlayerId"]);
        //        (DateTime? startDate, DateTime? endDate) = GetStartEndDateTime(Convert.ToInt32(ddlLtdTripsDateRange.SelectedValue));
        //        (int loginPropertyId, string timeZone) = GetTimeZoneAndLoginPropertyID();
        //        int.TryParse(Session["LoginUserId"]?.ToString(), out var userId);
        //        var propertyDateTime = WebAppPageHelper.GetPropertyDateTime(loginPropertyId);
        //        DataSet dataset = objTripManager.GetAllTripHistoryWithBuckets(playerID, startDate, endDate, GetSelectedBuckets(), userId, propertyDateTime, this.GetAdGroupList());

        //        if (dataset.HasData(0))
        //        {
        //            TripHistory tripHistory = new TripHistory
        //            {
        //                TripDetails = ConversionHelper.ConvertDataTableToList<TripDetails>(dataset.Tables[0]),
        //                BucketViewDetails = ConversionHelper.ConvertDataTableToList<BucketViewDetails>(dataset.Tables[1])
        //            };

        //            _lifeToTripBucketsHistory = new List<BucketViewDetails>();

        //            var tripList = tripHistory.BucketViewDetails.GroupBy(p => p.TripNumber).ToList();

        //            if (tripList != null)
        //            {
        //                foreach (var trip in tripList)
        //                {
        //                    var lifeToTripBucketsHistory = new List<BucketViewDetails>();
        //                    if (trip != null)
        //                    {
        //                        foreach (var bckt in trip)
        //                        {

        //                            if (!lifeToTripBucketsHistory.Any(b => b.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID))
        //                            {
        //                                BucketViewDetails viewDetails = new BucketViewDetails
        //                                {
        //                                    TripNumber = bckt.TripNumber,
        //                                    ConsolidatedOrDefaultBvID = bckt.ConsolidatedOrDefaultBvID,
        //                                    BucketViewDisplayName = bckt.BucketViewDisplayName,
        //                                    BucketViewName = bckt.BucketViewName,
        //                                    DataPrecision = bckt.DataPrecision,
        //                                    CurrencySymbol = tripHistory.BucketViewDetails.FirstOrDefault(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber && !string.IsNullOrEmpty(x.CurrencySymbol))?.CurrencySymbol,
        //                                    PromoAdjusted = GetFormattedAmount(tripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.PromoAdjusted), string.IsNullOrEmpty(bckt.DataPrecision.ToString()) ? defaultPrecision : bckt.DataPrecision),
        //                                    PromoBalanceUsed = GetFormattedAmount(tripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.PromoBalanceUsed), string.IsNullOrEmpty(bckt.DataPrecision.ToString()) ? defaultPrecision : bckt.DataPrecision),
        //                                    Earning = GetFormattedAmount(tripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.Earning), string.IsNullOrEmpty(bckt.DataPrecision.ToString()) ? defaultPrecision : bckt.DataPrecision),
        //                                    Adjusted = GetFormattedAmount(tripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.Adjusted), string.IsNullOrEmpty(bckt.DataPrecision.ToString()) ? defaultPrecision : bckt.DataPrecision),
        //                                    TierPoints = GetFormattedAmount(tripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.TierPoints), string.IsNullOrEmpty(bckt.DataPrecision.ToString()) ? defaultPrecision : bckt.DataPrecision),
        //                                    CompRedeemed = GetFormattedAmount(tripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.CompRedeemed), string.IsNullOrEmpty(bckt.DataPrecision.ToString()) ? defaultPrecision : bckt.DataPrecision),
        //                                    PrizeRedeemed = GetFormattedAmount(tripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.PrizeRedeemed), string.IsNullOrEmpty(bckt.DataPrecision.ToString()) ? defaultPrecision : bckt.DataPrecision),
        //                                    BucketAwardsRedeemed = GetFormattedAmount(tripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.BucketAwardsRedeemed), string.IsNullOrEmpty(bckt.DataPrecision.ToString()) ? defaultPrecision : bckt.DataPrecision),
        //                                    PointEarned = GetFormattedAmount(tripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.Earning) + tripHistory.BucketViewDetails.Where(x => x.ConsolidatedOrDefaultBvID == bckt.ConsolidatedOrDefaultBvID && x.TripNumber == bckt.TripNumber).Sum(xy => xy.Adjusted), string.IsNullOrEmpty(bckt.DataPrecision.ToString()) ? defaultPrecision : bckt.DataPrecision),
        //                                    BucketCategory = string.IsNullOrEmpty(bckt.BucketCategory) ? bckt.BucketCategory : bckt.BucketCategory.Trim()
        //                                };
        //                                lifeToTripBucketsHistory.Add(viewDetails);
        //                            }

        //                        }
        //                    }

        //                    _lifeToTripBucketsHistory.AddRange(lifeToTripBucketsHistory);
        //                }
        //            }

        //            #region //Total trip history calculation

        //            decimal profitability = 0;
        //            short profitabilityAmountPrecision = 0;
        //            string profitabilitySelectedCurrencySymbol = string.Empty;
        //            var firstTrip = tripHistory?.TripDetails?.FirstOrDefault();
        //            if (firstTrip != null)
        //            {
        //                profitability = firstTrip.Profitability;
        //                profitabilityAmountPrecision = firstTrip.ProfitabilityAmountPrecision;
        //                profitabilitySelectedCurrencySymbol = firstTrip.ProfitabilitySelectedCurrencySymbol;
        //            }



        //            var bucketViewGroup = _lifeToTripBucketsHistory.GroupBy(lf => lf.ConsolidatedOrDefaultBvID).ToList();

        //            var bucketViewListMain = new List<BucketViewDetails>();
        //            if (bucketViewGroup != null)
        //            {
        //                foreach (var bckt in bucketViewGroup)
        //                {
        //                    List<BucketViewDetails> result = bckt.ToList<BucketViewDetails>();
        //                    var models = new BucketViewDetails()
        //                    {
        //                        TripNumber = result.FirstOrDefault().TripNumber,
        //                        ConsolidatedOrDefaultBvID = bckt.FirstOrDefault().ConsolidatedOrDefaultBvID,
        //                        BucketViewDisplayName = bckt.FirstOrDefault().BucketViewDisplayName,
        //                        BucketViewName = bckt.FirstOrDefault().BucketViewName,
        //                        DataPrecision = bckt.FirstOrDefault().DataPrecision,
        //                        CurrencySymbol = bckt.FirstOrDefault().CurrencySymbol,
        //                        PromoAdjusted = bckt.Sum(b => b.PromoAdjusted),
        //                        PromoBalanceUsed = bckt.Sum(b => b.PromoBalanceUsed),
        //                        Earning = bckt.Sum(b => b.Earning),
        //                        Adjusted = bckt.Sum(b => b.Adjusted),
        //                        TierPoints = bckt.Sum(b => b.TierPoints),
        //                        CompRedeemed = bckt.Sum(b => b.CompRedeemed),
        //                        PrizeRedeemed = bckt.Sum(b => b.PrizeRedeemed),
        //                        BucketAwardsRedeemed = bckt.Sum(b => b.BucketAwardsRedeemed),
        //                        PointEarned = bckt.Sum(b => b.PointEarned),
        //                        BucketCategory = bckt.FirstOrDefault().BucketCategory,
        //                    };

        //                    bucketViewListMain.Add(models);
        //                }
        //            }


        //            _totalTripDetails = new LifeToTripHistory
        //            {
        //                // Total Trip history details
        //                TotalTrips = tripHistory.TripDetails.Count(),
        //                TotalProperties = tripHistory.TripDetails.GroupBy(x => x.PropertyID).Select(y => y.First()).Count(),
        //                StartDate = tripHistory.TripDetails.Min(x => x.StartDate).ToShortDateString(),
        //                EndDate = tripHistory.TripDetails.Max(x => x.EndDate).ToShortDateString(),
        //                DaysPlayed = tripHistory.TripDetails.Sum(x => x.DaysPlayed),
        //                TheoWin = FormatUtility.GetFormattedAmount(tripHistory.TripDetails.Sum(x => x.TheoWin), profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
        //                ActualWin = FormatUtility.GetFormattedAmount(tripHistory.TripDetails.Sum(x => x.ActualWin), profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
        //                Profitability = FormatUtility.GetFormattedAmount(profitability, profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
        //                ProfitabilityToolTip = FormatUtility.GetFormattedAmount(profitability, profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol),
        //                PromoAdjusted = FormatUtility.GetFormattedAmount(bucketViewListMain.Sum(x => x.PromoAdjusted), Convert.ToInt16(bucketViewListMain.Where(p => p.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision), bucketViewListMain.Where(x => !string.IsNullOrEmpty(x.CurrencySymbol) && x.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol, IstrimExpected: true),
        //                PromoBalanceUsed = FormatUtility.GetFormattedAmount(bucketViewListMain.Sum(x => x.PromoBalanceUsed), Convert.ToInt16(bucketViewListMain.Where(p => p.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision), bucketViewListMain.Where(x => !string.IsNullOrEmpty(x.CurrencySymbol) && x.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol, IstrimExpected: true),
        //                TierPoints = FormatUtility.GetFormattedAmount(bucketViewListMain.Sum(x => x.TierPoints), Convert.ToInt16(bucketViewListMain.Where(t => t.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision), bucketViewListMain.Where(x => !string.IsNullOrEmpty(x.CurrencySymbol) && x.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol, IstrimExpected: true),
        //                TripBucketViewDetails = bucketViewListMain
        //            };

        //            #endregion

        //            #region //Single Trip history data
        //            //For Single Trip history use _singleTripDetails viewstate

        //            _singleTripDetails = new List<SingleTripHistory>();

        //            tripHistory.TripDetails?.ForEach(trip =>
        //            {
        //                SingleTripHistory objsingletrip = new SingleTripHistory
        //                {
        //                    TripNumber = trip.Trip,
        //                    PropertyID = trip.PropertyID,
        //                    Property = trip.Property,
        //                    StartDate = trip.StartDate.ToShortDateString(),
        //                    EndDate = trip.EndDate.ToShortDateString().Equals(DateTime.MinValue.Date.ToShortDateString()) ? string.Empty : trip.EndDate.ToShortDateString(),
        //                    DaysPlayed = trip.DaysPlayed,
        //                    TheoWin = FormatUtility.GetFormattedAmount(trip.TheoWin, profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
        //                    ActualWin = FormatUtility.GetFormattedAmount(trip.ActualWin, profitabilityAmountPrecision, profitabilitySelectedCurrencySymbol, IstrimExpected: true),
        //                    IsOfferRedmdNegtve = trip.OffersRedeemed < 0,
        //                    OffersRedeemed = FormatUtility.GetFormattedAmount(trip.OffersRedeemed, defaultPrecision, trip.NonPromoOfferCurrency, IstrimExpected: true),
        //                    TripStatus = trip.TripStatus,
        //                    TripType = trip.TripType,
        //                    IsPromoAdjustedNegtve = _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.PromoAdjusted < 0,
        //                    PromoAdjusted = FormatUtility.GetFormattedAmount(_lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.PromoAdjusted ?? Convert.ToDecimal(0.00),
        //                                                                     Convert.ToInt16(_lifeToTripBucketsHistory.Where(p => p.TripNumber == trip.Trip && p.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision),
        //                                                                     _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol,
        //                                                                     IstrimExpected: true),

        //                    IsPromoBlncdUsdNegtve = _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.PromoBalanceUsed < 0,
        //                    PromoBalanceUsed = FormatUtility.GetFormattedAmount(_lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.PromoBalanceUsed ?? Convert.ToDecimal(0.00),
        //                                                                     Convert.ToInt16(_lifeToTripBucketsHistory.Where(p => p.TripNumber == trip.Trip && p.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision),
        //                                                                     _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Promo", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol,
        //                                                                     IstrimExpected: true),

        //                    IsTierPntErnNegtve = _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.TierPoints < 0,
        //                    TierPointEarn = FormatUtility.GetFormattedAmount(_lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.TierPoints ?? Convert.ToDecimal(0.00),
        //                                                                     Convert.ToInt16(_lifeToTripBucketsHistory.Where(t => t.TripNumber == trip.Trip && t.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DataPrecision),
        //                                                                     _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip && xc.BucketCategory.Equals("Tier", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.CurrencySymbol,
        //                                                                     IstrimExpected: true),

        //                    BucketAwardsRedeemed = _lifeToTripBucketsHistory.Where(xc => xc.TripNumber == trip.Trip).FirstOrDefault()?.BucketAwardsRedeemed ?? Convert.ToDecimal(0.00),
        //                };
        //                _singleTripDetails.Add(objsingletrip);
        //            });
        //            _singleTripDetails = _singleTripDetails.OrderByDescending(x => x.TripNumber).ToList();

        //            #endregion
        //        }
        //        else
        //        {
        //            _totalTripDetails = null;
        //            _lifeToTripBucketsHistory = null;
        //            _singleTripDetails = null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLoggerDAL.ErrorLog("BindAllTripDataWithBuckets", "DashBoardTrips", ex.ToString());
        //    }
        //}

        private DateTime ValidateDate(string dateValue, out string errorString)
        {
            DateTime date;
            errorString = string.Empty;
            if (!DateTime.TryParseExact(dateValue, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                errorString = "Invalid Date. Please use  MM/DD/YYYY";
            }
            return date;
        }

        #region " Bind/Validate BucketView Status & Permission "
        public void BindBucket()
        {
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> lstValidBucketViews = new List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo>();
            if (bucketViewInfo == null || bucketViewInfo.Count <= 0)
            {


                List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                       )?.ToList();

                if (extendedBucketViewList != null)
                {
                    lstValidBucketViews = bucketViewInfo = ValidateBucketViews(extendedBucketViewList);
                }
            }
            else
            {
                lstValidBucketViews = bucketViewInfo;
            }

            //ddlBuckets.Items.Clear();
            //ddlBuckets.AppendDataBoundItems = true;
            //ddlBuckets.DataSource = lstValidBucketViews.OrderBy(x => x.DisplayName);
            //ddlBuckets.DataTextField = "DisplayName";
            //ddlBuckets.DataValueField = "Id";
            //ddlBuckets.DataBind();


            lstValidBucketViews = lstValidBucketViews.OrderBy(x => x.DisplayName).ToList();
            lstValidBucketViews.Insert(0, new Ati.Buckets.Models.BO.BucketView.BucketViewInfo() { Id = 0, DisplayName = "--Select Bucket--" });
            ddlChartBuckets.DataSource = lstValidBucketViews;
            ddlChartBuckets.DataTextField = "DisplayName";
            ddlChartBuckets.DataValueField = "Id";
            ddlChartBuckets.DataBind();

            //foreach (ListItem bucket in ddlBuckets.Items)
            //{
            //    bucket.Selected = true;
            //}
        }

        private List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = bucketViewsList;

            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>();
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>();
            Dictionary<long, bool> dictFreePlay = new Dictionary<long, bool>();
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            BucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });
            var bucketViewsWithActiveBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();

            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            defaultbucketviews.ForEach(x =>
            {
                int id = x.BucketInfo.FirstOrDefault().Id;
                var info = BucketInfoCollection?.FirstOrDefault(y => y.ID == id);
                if (!dictFreePlay.ContainsKey(x.Id))
                {
                    bool isFreeplay = info != null && info.IsFreeplay;
                    dictFreePlay.Add(x.Id, isFreeplay);
                }
                if (!dictAuthorisation.ContainsKey(x.Id))
                {
                    bool isFunctionAuth = info != null && info.IsFunctionalAuthorization;
                    dictAuthorisation.Add(x.Id, isFunctionAuth);
                }
            });

            Session["FreePlayDict"] = dictFreePlay;
            Session["AuthorisationDict"] = dictAuthorisation;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session["LoginProperties"];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                    if (objSessionInfo.lstActiveDirGrpInfo != null)
                    {
                        adGroupList = objSessionInfo.lstActiveDirGrpInfo;
                    }
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                    if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                            groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                            groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }

            if (adGroupList != null && adGroupList.Any())
            {
                List<string> lstADGroups = objSessionInfo.ADGroups.ToString().Split(',').ToList();
                if (lstADGroups != null && lstADGroups.Any())
                {
                    foreach (var groupName in lstADGroups)
                    {
                        var adGroup = adGroupList.Where(x => x.GroupName == groupName).FirstOrDefault();
                        if (adGroup != null)
                        {
                            groupList.Add(adGroup.GroupId);
                        }
                    }
                }
            }
            return groupList;
        }


        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime, bool IsStarted = false)
        {
            var bucketStatuses = !IsStarted ? new[] { BucketStatus.Active } : new[] { BucketStatus.Started };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        #endregion

        protected void tripHistryTab_Click(object sender, EventArgs e)
        {
            btnDateTripHistry.RemoveCssClass("active");
            btnPlyrTrpHstry.RemoveCssClass("active");

            var linkId = ((LinkButton)sender).ID;

            switch (linkId)
            {
                case "btnDateTripHistry":
                    //Schedules
                    btnDateTripHistry.AddCssClass("active");
                    lifeToTrpHstry.Visible = true;
                    plyrTripHstry.Visible = false;
                    break;
                case "btnActivityCharts":
                    //Schedules
                    btnDateTripHistry.AddCssClass("active");
                    lifeToTrpHstry.Visible = true;
                    plyrTripHstry.Visible = false;
                    break;
                case "btnPlyrTrpHstry":
                    //Agreements
                    btnPlyrTrpHstry.AddCssClass("active");
                    lifeToTrpHstry.Visible = false;
                    plyrTripHstry.Visible = true;
                    if (viewGraph2() == 0) getGraph();
                    break;
            }
        }

        public void ClickLinkTrip(string parameters)
        {
            hdnTrip.Value = parameters;
            lnkTrpNmbr_Click(null, null);
        }

        protected void lnkTrpNmbr_Click(object sender, EventArgs e)
        {
            try
            {
                string[] para = hdnTrip.Value.Split('|');
                hidTripNumber.Value = para[0];
                hidPropertyID.Value = para[1];

                DataSet ds = objTripManager.USP_UC_PL_TripHistory_TripRatingList(109172, 5, 1, DateTime.Now, new List<Properties>(), new List<RatingIds>());

                //DataSet ds = objTripManager.USP_UC_PL_TripHistory_TripRatingList(Convert.ToInt64(Session["PlayerId"]), Convert.ToInt64(hidTripNumber.Value), Convert.ToInt64(hidPropertyID.Value));
                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            List<long> ratingIDs = new List<long>();
                            foreach (DataRow dr in ds.Tables[0].Rows)
                            {
                                ratingIDs.Add(Convert.ToInt64(dr["RatingID"]));
                            }
                            _RatingIDs = ratingIDs;
                            lblRatingsCnt.Text = ratingIDs.Count.ToString();
                            _ratingIndex = 0;
                            DisplayRating();
                        }
                        else
                        {
                            _RatingIDs = null;
                            _ratingIndex = 0;
                            lblRatingsCnt.Text = "0";
                            DisplayRating();
                        }
                    }
                }

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchRatingListPopUp", "LaunchRatingListPopUp();", true);
            }
            catch { };
        }

        //protected void ddlLtdTripsDateRange_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    dvCustomStrtDate.Visible = dvCustomEndDate.Visible = ddlLtdTripsDateRange.SelectedItem.Text.Trim().Equals(DateFilter.Custom.ToString(), StringComparison.InvariantCultureIgnoreCase);
        //    if (!dvCustomStrtDate.Visible)
        //    {
        //        BindAllTripDataWithBuckets();
        //    }
        //}

        private (DateTime?, DateTime?) GetStartEndDateTime(int selectedValue, bool isGraph = false)
        {
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]));
            DateTime? startDate = null, endDate = currentPropertyDateTime;
            startDate = new DateTime(1900, 1, 1);

            switch (selectedValue)
            {
                case (int)DateFilter.PastMonth:
                    startDate = currentPropertyDateTime.AddMonths(-1);
                    break;
                case (int)DateFilter.PastTwoMonths:
                    startDate = currentPropertyDateTime.AddMonths(-2);
                    break;
                case (int)DateFilter.PastThreeMonths:
                    startDate = currentPropertyDateTime.AddMonths(-3);
                    break;
                case (int)DateFilter.PastSixMonths:
                    startDate = currentPropertyDateTime.AddMonths(-6);
                    break;
                case (int)DateFilter.PastYear:
                    startDate = currentPropertyDateTime.AddYears(-1);
                    break;
                case (int)DateFilter.PastTwoYear:
                    startDate = currentPropertyDateTime.AddYears(-2);
                    break;
                case (int)DateFilter.YTD:
                    int year = currentPropertyDateTime.Year;
                    startDate = new DateTime(year, 1, 1);
                    break;
                case (int)DateFilter.Custom: // Need to work on
                    if (!isGraph)
                    {
                        //int year1 = DateTime.Now.Year;
                        //startDate = Convert.ToDateTime(txtStartDate.Text);  //new DateTime(year1, 1, 1);//ValidateDate(txtStartDateFilter.Text, out errorString);
                        //endDate = Convert.ToDateTime(txtEndDate.Text);      //new DateTime(year1, 1, 1);//ValidateDate(txtEndDateFilter.Text, out errorString);
                    }
                    else
                    {
                        startDate = Convert.ToDateTime(txtfrom.Text);
                        endDate = Convert.ToDateTime(txtTo.Text);
                    }
                    break;
                case (int)DateFilter.MTD:
                    startDate = new DateTime(currentPropertyDateTime.Year, currentPropertyDateTime.Month, 1);
                    break;
                default:
                    endDate = currentPropertyDateTime;
                    break;
            }

            return (startDate, endDate);
        }



        private int GetPromoBucketViewID()
        {
            int promoId = BucketApiHandler.ApiAccess.GetAllBucketViews().FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)).Id;
            return promoId;
        }

        private string GetUniversalPromoBucketViewName()
        {
            string universalPromoName = BucketApiHandler.ApiAccess.GetAllBucketViews().FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)).DisplayName;
            return universalPromoName;
        }

        private string GetTierPromoBucketViewName()
        {
            string tierPointName = BucketApiHandler.ApiAccess.GetAllBucketViews().FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture)).DisplayName;
            return tierPointName;
        }

        private int GetTierPromoBucketViewId()
        {
            int tierPointId = BucketApiHandler.ApiAccess.GetAllBucketViews().FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.Id ?? 0;
            return tierPointId;
        }

        private (int, string) GetTimeZoneAndLoginPropertyID()
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);

            string timeZone = ATI.Loyalty.Common.Data.Helper.TimeZoneHelper.GetTimeZoneByPropertyId(propID);

            timeZone = GetShortTimeZoneFormat(timeZone);

            return (Convert.ToInt32(propID), timeZone);
        }

        protected void lnkSearch_Click(object sender, EventArgs e)
        {
            BindAllDataForTripRatings(true);
        }

        private string GetShortTimeZoneFormat(string timeZoneStandardName)
        {
            string[] TimeZoneElements = timeZoneStandardName.Split(' ');
            string shortTimeZone = String.Empty;
            foreach (string element in TimeZoneElements)
            {
                //copies the first element of each word
                shortTimeZone += element[0];
            }
            return shortTimeZone;
        }

        private List<BucketIds> GetSelectedBucketsForChart()
        {
            List<BucketIds> selectedBuckets = new List<BucketIds>();

            var extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                          ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                          !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                          !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                          && x.IsActive
                                          )?.ToList();

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                var lstValidBucketViews = ValidateBucketViews(extendedBucketViewList);

                if (lstValidBucketViews.Any())
                {
                    lstValidBucketViews.ForEach(bv =>
                    {
                        selectedBuckets.Add(new BucketIds() { BucketId = bv.Id });
                    });
                }
            }
            return selectedBuckets;
        }

        private static int GetRowIndex(string strParameter)
        {
            var rowIndex = 0;
            switch (strParameter)
            {
                case "DaysPlayed":
                    rowIndex = 1;
                    break;

                case "TimePlayed":
                    rowIndex = 2;
                    break;

                case "TotalTheo":
                    rowIndex = 3;
                    break;

                case "TotalActual":
                    rowIndex = 4;
                    break;

                case "TierPointsEarned":
                    rowIndex = 5;
                    break;

                //case "Issued":
                //    rowIndex = 6;
                //    break;

                case "Redeemed":
                    rowIndex = 6;
                    break;

                case "Earned":
                    rowIndex = 7;
                    break;

                default:
                    break;
            }

            return rowIndex;
        }

        private static decimal GetFormattedAmount(decimal amount, int tierPointDataPrecision)
        {
            string formattedAmount = string.Empty;
            decimal value = Convert.ToDecimal(amount);
            string decimalFormat = $"F{tierPointDataPrecision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(tierPointDataPrecision));
            value = (Math.Truncate(step * value)) / step;
            formattedAmount = string.Format("{0}", value.ToString(decimalFormat));
            return Convert.ToDecimal(formattedAmount);
        }
        protected decimal GetDecimalFormat(string decimalNo)
        {
            var isNumeric = int.TryParse(decimalNo, out _);

            return isNumeric ? Convert.ToDecimal(decimalNo) : Convert.ToDecimal(decimalNo.Remove(0, 1));
        }

        protected string GetFormatedString(string currency, decimal amount)
        {
            bool isNegative = amount < 0;

            if (isNegative)
            {
                amount = -amount;
            }

            string formattedAmount;
            if (isNegative)
            {
                formattedAmount = $"({currency ?? "$"}{amount})";
            }
            else
            {
                formattedAmount = $"{currency}({Math.Abs(amount)})";
            }

            return formattedAmount;
        }

        #endregion

        #region "Trip Ratings"

        private void BindAllDataForTripRatings(bool isSearch = false)
        {
            ResetTripRatingControls(isSearch);
            BindPropertyGroup();
            BindRatingTypes();
            BindTripDetailCard(isSearch);
            BindTripRatingCards(isSearch);
        }

        private void BindTripDetailCard(bool isSearch)
        {
            try
            {
                if (_tripCardDetails == null || isSearch)
                {
                    long playerId = Convert.ToInt64(Session["PlayerId"]);
                    int? tripNumber = string.IsNullOrEmpty(txtTripNumber.Text) ? 0 : Convert.ToInt32(txtTripNumber.Text);
                    int? ratingId = string.IsNullOrEmpty(txtRatingId.Text) ? 0 : Convert.ToInt32(txtRatingId.Text);
                    DateTime? gamingDate = string.IsNullOrEmpty(txtGamingDate.Text) ? DateTime.Now : Convert.ToDateTime(txtGamingDate.Text);
                    DataSet dataset = objTripManager.USP_UC_PL_TripHistory_TripRatingList(playerId, tripNumber, ratingId, gamingDate, GetAllSelectedPropertyIds(), GetAllSelectedRatingIds());

                    if (dataset.HasData(0))
                    {
                        List<TripCard> tripCardDetails = ConversionHelper.ConvertDataTableToList<TripCard>(dataset.Tables[0]);
                        List<RatingDataPoints> ratingDataPoints = ConversionHelper.ConvertDataTableToList<RatingDataPoints>(dataset.Tables[1]);


                        TripCardDetails cardDetails = new TripCardDetails()
                        {
                            TripCardData = tripCardDetails,
                            TripRatingPoint = ratingDataPoints,
                        };

                        _tripCardDetails = cardDetails;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindTripRatingCards(bool isSearch)
        {
            try
            {
                //For Single Trip history use _singleTripDetails viewstate

                _singleTripDetails = new List<SingleTripHistory>()
                {
                    new SingleTripHistory()
                    {
                        TripNumber = 3,
                        PropertyID = 1,
                        Property = "Samshan",
                        StartDate = DateTime.Now.ToShortDateString(),
                        EndDate = DateTime.Now.ToShortDateString().Equals(DateTime.MinValue.Date.ToShortDateString()) ? string.Empty : DateTime.Now.ToShortDateString(),
                        DaysPlayed = 20,
                        TheoWin = FormatUtility.GetFormattedAmount(1200, 3, "$", IstrimExpected: true),
                        ActualWin = FormatUtility.GetFormattedAmount(130, 3, "$", IstrimExpected: true),
                        IsOfferRedmdNegtve = true,
                        OffersRedeemed = FormatUtility.GetFormattedAmount(145, 2, "$", IstrimExpected: true),
                        TripStatus = "Open",
                        TripType = "Baduta",
                        IsPromoAdjustedNegtve = false,
                        PromoAdjusted = "234",
                        IsPromoBlncdUsdNegtve = true,
                        PromoBalanceUsed = "686",
                        IsTierPntErnNegtve = true,
                        TierPointEarn = "3543",
                        BucketAwardsRedeemed = 123,
                    },
                    new SingleTripHistory()
                    {
                        TripNumber = 4,
                        PropertyID = 1,
                        Property = "Samshan",
                        StartDate = DateTime.Now.ToShortDateString(),
                        EndDate = DateTime.Now.ToShortDateString().Equals(DateTime.MinValue.Date.ToShortDateString()) ? string.Empty : DateTime.Now.ToShortDateString(),
                        DaysPlayed = 20,
                        TheoWin = FormatUtility.GetFormattedAmount(1200, 3, "$", IstrimExpected: true),
                        ActualWin = FormatUtility.GetFormattedAmount(130, 3, "$", IstrimExpected: true),
                        IsOfferRedmdNegtve = true,
                        OffersRedeemed = FormatUtility.GetFormattedAmount(145, 2, "$", IstrimExpected: true),
                        TripStatus = "Open",
                        TripType = "Baduta",
                        IsPromoAdjustedNegtve = false,
                        PromoAdjusted = "234",
                        IsPromoBlncdUsdNegtve = true,
                        PromoBalanceUsed = "686",
                        IsTierPntErnNegtve = true,
                        TierPointEarn = "3543",
                        BucketAwardsRedeemed = 123,
                    },
                    new SingleTripHistory()
                    {
                        TripNumber = 5,
                        PropertyID = 1,
                        Property = "Samshan",
                        StartDate = DateTime.Now.ToShortDateString(),
                        EndDate = DateTime.Now.ToShortDateString().Equals(DateTime.MinValue.Date.ToShortDateString()) ? string.Empty : DateTime.Now.ToShortDateString(),
                        DaysPlayed = 20,
                        TheoWin = FormatUtility.GetFormattedAmount(1200, 3, "$", IstrimExpected: true),
                        ActualWin = FormatUtility.GetFormattedAmount(130, 3, "$", IstrimExpected: true),
                        IsOfferRedmdNegtve = true,
                        OffersRedeemed = FormatUtility.GetFormattedAmount(145, 2, "$", IstrimExpected: true),
                        TripStatus = "Open",
                        TripType = "Baduta",
                        IsPromoAdjustedNegtve = false,
                        PromoAdjusted = "234",
                        IsPromoBlncdUsdNegtve = true,
                        PromoBalanceUsed = "686",
                        IsTierPntErnNegtve = true,
                        TierPointEarn = "3543",
                        BucketAwardsRedeemed = 123,
                    },
                    new SingleTripHistory()
                    {
                        TripNumber = 6,
                        PropertyID = 1,
                        Property = "Samshan",
                        StartDate = DateTime.Now.ToShortDateString(),
                        EndDate = DateTime.Now.ToShortDateString().Equals(DateTime.MinValue.Date.ToShortDateString()) ? string.Empty : DateTime.Now.ToShortDateString(),
                        DaysPlayed = 20,
                        TheoWin = FormatUtility.GetFormattedAmount(1200, 3, "$", IstrimExpected: true),
                        ActualWin = FormatUtility.GetFormattedAmount(130, 3, "$", IstrimExpected: true),
                        IsOfferRedmdNegtve = true,
                        OffersRedeemed = FormatUtility.GetFormattedAmount(145, 2, "$", IstrimExpected: true),
                        TripStatus = "Open",
                        TripType = "Baduta",
                        IsPromoAdjustedNegtve = false,
                        PromoAdjusted = "234",
                        IsPromoBlncdUsdNegtve = true,
                        PromoBalanceUsed = "686",
                        IsTierPntErnNegtve = true,
                        TierPointEarn = "3543",
                        BucketAwardsRedeemed = 123,
                    },
                };

                _singleTripDetails = _singleTripDetails.OrderByDescending(x => x.TripNumber).ToList();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        private void ResetTripRatingControls(bool isSearch)
        {
            if (!isSearch)
            {
                txtTripNumber.Text = String.Empty;
                txtRatingId.Text = String.Empty;
                txtGamingDate.Text = String.Empty;
            }
        }

        private void BindPropertyGroup()
        {
            try
            {
                List<PropertyGroups> propertyGroups = ApiHelper.RestApiAccess.GetAllPropertyGroups(true)?.Where(x => x.Active).ToList();

                ddlPropertyGroup.Items.Clear();
                if (propertyGroups != null && propertyGroups.Count != 0)
                {
                    ddlPropertyGroup.DataSource = propertyGroups.OrderBy(p => p.Name);
                    ddlPropertyGroup.DataTextField = "Name";
                    ddlPropertyGroup.DataValueField = "ID";
                    ddlPropertyGroup.DataBind();

                    foreach (ListItem item in ddlPropertyGroup.Items)
                    {
                        //Select all property default
                        item.Selected = true;

                        if (item.Value != "-1")
                        {
                            List<Ati.Buckets.Models.BO.TripConfiguration.Property> PropertyGroupsProperties = propertyGroups.FirstOrDefault(p => p.ID.Equals(Convert.ToInt32(item.Value)))?.PropertyGroupsProperties;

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

        private List<Properties> GetAllSelectedPropertyIds()
        {
            List<Properties> selectedProperties = new List<Properties>();
            var selected = ddlPropertyGroup.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (selected > 0)
            {
                foreach (ListItem item in ddlPropertyGroup.Items)
                {
                    if (item.Selected)
                    {
                        Properties properties = new Properties { PropertyID = Convert.ToInt32(item.Value) };
                        selectedProperties.Add(properties);
                    }
                }
            }

            return selectedProperties;
        }

        private List<RatingIds> GetAllSelectedRatingIds()
        {
            List<RatingIds> selectedRatings = new List<RatingIds>();
            var selected = ddlRatingType.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (selected > 0)
            {
                foreach (ListItem item in ddlRatingType.Items)
                {
                    if (item.Selected)
                    {
                        RatingIds rating = new RatingIds { RatingId = Convert.ToInt32(item.Value) };
                        selectedRatings.Add(rating);
                    }
                }
            }

            return selectedRatings;
        }

        #region Paging With Ratings
        protected void btnFirstTrp_Click(object sender, EventArgs e)
        {
            RemovePagingCss();
            lblFrstTrp.Attributes.Add(CLASS, BTNCSS_ACTIVE);
            lblPrvsTrp.Attributes.Add(CLASS, BTNCSS);
            lblNxtTrp.Attributes.Add(CLASS, BTNCSS);
            lblLstTrp.Attributes.Add(CLASS, BTNCSS);
        }

        protected void btnPreviousTrp_Click(object sender, EventArgs e)
        {
            RemovePagingCss();
            lblFrstTrp.Attributes.Add(CLASS, BTNCSS);
            lblPrvsTrp.Attributes.Add(CLASS, BTNCSS_ACTIVE);
            lblNxtTrp.Attributes.Add(CLASS, BTNCSS);
            lblLstTrp.Attributes.Add(CLASS, BTNCSS);
        }

        protected void btnNxtTrp_Click(object sender, EventArgs e)
        {
            RemovePagingCss();
            lblFrstTrp.Attributes.Add(CLASS, BTNCSS);
            lblPrvsTrp.Attributes.Add(CLASS, BTNCSS);
            lblNxtTrp.Attributes.Add(CLASS, BTNCSS_ACTIVE);
            lblLstTrp.Attributes.Add(CLASS, BTNCSS);
        }

        protected void btnLstTrp_Click(object sender, EventArgs e)
        {
            RemovePagingCss();
            lblFrstTrp.Attributes.Add(CLASS, BTNCSS);
            lblPrvsTrp.Attributes.Add(CLASS, BTNCSS);
            lblNxtTrp.Attributes.Add(CLASS, BTNCSS);
            lblLstTrp.Attributes.Add(CLASS, BTNCSS_ACTIVE);
        }

        private void RemovePagingCss()
        {
            lblFrstTrp.Attributes.Remove("class");
            lblPrvsTrp.Attributes.Remove("class");
            lblNxtTrp.Attributes.Remove("class");
            lblLstTrp.Attributes.Remove("class");
        }

        private void GetNextRatingsFromPage(int pageNumber)
        {
            int numberOfObjectsPerPage = 4;
            var queryResultPage = _singleTripDetails.Skip(numberOfObjectsPerPage * pageNumber).Take(numberOfObjectsPerPage);
        }

        #endregion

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

                ddlRatingType.Items.Clear();
                if (ratingTypes != null && ratingTypes.Count != 0)
                {
                    ddlRatingType.DataSource = ratingTypes.OrderBy(p => p.RatingTypeName);
                    ddlRatingType.DataTextField = "RatingTypeName";
                    ddlRatingType.DataValueField = "RatingTypeID";
                    ddlRatingType.DataBind();

                    foreach (ListItem rating in ddlRatingType.Items)
                    {
                        rating.Selected = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        #endregion
    }

    //public class Pager
    //{
    //    public Pager(
    //        int totalItems,
    //        int currentPage = 1,
    //        int pageSize = 4,
    //        int maxPages = 10)
    //    {
    //        // calculate total pages
    //        var totalPages = (int)Math.Ceiling((decimal)totalItems / (decimal)pageSize);

    //        // ensure current page isn't out of range
    //        if (currentPage < 1)
    //        {
    //            currentPage = 1;
    //        }
    //        else if (currentPage > totalPages)
    //        {
    //            currentPage = totalPages;
    //        }

    //        int startPage, endPage;
    //        if (totalPages <= maxPages)
    //        {
    //            // total pages less than max so show all pages
    //            startPage = 1;
    //            endPage = totalPages;
    //        }
    //        else
    //        {
    //            // total pages more than max so calculate start and end pages
    //            var maxPagesBeforeCurrentPage = (int)Math.Floor((decimal)maxPages / (decimal)2);
    //            var maxPagesAfterCurrentPage = (int)Math.Ceiling((decimal)maxPages / (decimal)2) - 1;
    //            if (currentPage <= maxPagesBeforeCurrentPage)
    //            {
    //                // current page near the start
    //                startPage = 1;
    //                endPage = maxPages;
    //            }
    //            else if (currentPage + maxPagesAfterCurrentPage >= totalPages)
    //            {
    //                // current page near the end
    //                startPage = totalPages - maxPages + 1;
    //                endPage = totalPages;
    //            }
    //            else
    //            {
    //                // current page somewhere in the middle
    //                startPage = currentPage - maxPagesBeforeCurrentPage;
    //                endPage = currentPage + maxPagesAfterCurrentPage;
    //            }
    //        }

    //        // calculate start and end item indexes
    //        var startIndex = (currentPage - 1) * pageSize;
    //        var endIndex = Math.Min(startIndex + pageSize - 1, totalItems - 1);

    //        // create an array of pages that can be looped over
    //        var pages = Enumerable.Range(startPage, (endPage + 1) - startPage);

    //        // update object instance with all pager properties required by the view
    //        TotalItems = totalItems;
    //        CurrentPage = currentPage;
    //        PageSize = pageSize;
    //        TotalPages = totalPages;
    //        StartPage = startPage;
    //        EndPage = endPage;
    //        StartIndex = startIndex;
    //        EndIndex = endIndex;
    //        Pages = pages;
    //    }

    //    public int TotalItems { get; private set; }
    //    public int CurrentPage { get; private set; }
    //    public int PageSize { get; private set; }
    //    public int TotalPages { get; private set; }
    //    public int StartPage { get; private set; }
    //    public int EndPage { get; private set; }
    //    public int StartIndex { get; private set; }
    //    public int EndIndex { get; private set; }
    //    public IEnumerable<int> Pages { get; private set; }
    //}
}

