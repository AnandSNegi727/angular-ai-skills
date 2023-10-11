using System;
using System.IO;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Reflection;
using Ati.Buckets.Models.BO;
using ATI.Loyalty.WebApp.Utils;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.Common.Shared;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.Models.Enums.Bucket;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using EBBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using GamingStatisticsEntity = ATI.Loyalty.WebApp.Entity.GroupGamingStatistics;


namespace ATI.Loyalty.WebApp
{
    public partial class GroupGamingStatistics : BasePage
    {
        private const int PRECISION_VALUE = 2;
        private const int COUNT = 1;

        private List<RatingType> RatingTypes
        {
            get => (ViewState["RatingTypes"] != null) ? (List<RatingType>)ViewState["RatingTypes"] : null;
            set => ViewState["RatingTypes"] = value;
        }

        private List<EBBucketInfo> _bucketInfoCollection
        {
            get => (ViewState["BucketInfo"] != null)
                    ? (List<EBBucketInfo>)ViewState["BucketInfo"]
                    : null;
            set => ViewState["BucketInfo"] = value;
        }

        #region // Page Events 

        protected int PromoBucketViewId
        {
            get
            {
                return _bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture))?.BucketViewInfos.FirstOrDefault()?.BucketViewId ?? 0;
            }
        }

        protected int TierPointsBucketViewId
        {
            get
            {
                return _bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.BucketViewInfos.FirstOrDefault()?.BucketViewId ?? 0;
            }
        }

        private int GroupMasterId
        {
            get
            {
                int groupMasterId = 0;
                var group = (Group)Session["GroupInfo"];
                if (group != null)
                {
                    groupMasterId = group.GroupMasterID;
                }
                return groupMasterId;
            }
        }

        public bool IsGroupSaved()
        {
            return (Session["GroupMasterId"] != null && Convert.ToInt32(Session["GroupMasterId"]) > 0);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (_bucketInfoCollection.IsNullOrEmpty())
                {
                    _bucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                }

                BindRatingTypes();
                BindGamingStatistics();
            }
            lblMessage.Text = string.Empty;
        }

        protected void grdGamingStatistics_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string dataPointName = e.Row.Cells[1].Text;
                dataPointName = dataPointName.Replace("/", string.Empty);
                e.Row.AddCssClass("tr_" + dataPointName);
                e.Row.Cells[0].Text = string.Empty;
                e.Row.Cells[1].Attributes.Add("class", "displayNone");

                if (dataPointName != "&nbsp;"
                    && !string.IsNullOrEmpty(dataPointName))
                {
                    ExpandableCollapsableTotals(e.Row, dataPointName);
                }
                AlignRatingTypeRows(e.Row, dataPointName);

                //Highlighting for negative values
                if (e.Row.Cells[3].Text.Contains('-'))
                {
                    e.Row.Cells[3].Text = $"({e.Row.Cells[3].Text.Replace("-", "")})";
                    e.Row.Cells[3].ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGamingStatistics();
        }

        protected void lbDownloadStatistics_Click(object sender, EventArgs e)
        {
            if (!IsValidData(out long? playerId, out string message, out DateTime? startDate, out DateTime? endDate))
            {
                ShowMessage(false, message);
                grdGamingStatistics.Visible = false;
                return;
            }
            var gamingStatistics = GetGroupGamingStatistics(playerId,startDate,endDate);

            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", Localize("FILE_NAME")));
            Response.Clear();

            MemoryStream result = null;
            var data = new DataSet();
            var dt = new DataTable();
            dt.Columns.Add(Localize("EXCEL_COLUMN_DATA_POINT"), typeof(string));
            dt.Columns.Add(Localize("EXCEL_COLUMN_RATING"), typeof(string));
            dt.Columns.Add(Localize("EXCEL_COLUMN_VALUES"), typeof(string));

            if (!gamingStatistics.IsNullOrEmpty())
            {
                foreach (var statistics in gamingStatistics)
                {
                    var row = dt.NewRow();
                    if (!statistics.Name.Contains("rating"))
                    {
                        row[0] = statistics.DisplayName;
                        row[1] = string.Empty;
                    }
                    else
                    {
                        row[0] = string.Empty;
                        row[1] = statistics.DisplayName;
                    }
                    row[2] = statistics.Value;
                    dt.Rows.Add(row);
                }

            }
            data.Tables.Add(dt);
            try
            {
                ExcelHandler exclhndlr = new ExcelHandler();
                result = exclhndlr.ExportDataToExcel(data);
                Response.BinaryWrite(result.GetBuffer());
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                if (result != null)
                {
                    result.Dispose();
                }
            }

        }

        #endregion

        #region // Private Methods 
        private void BindRatingTypes()
        {
            try
            {
                if (RatingTypes == null || RatingTypes.Count == 0)
                {
                    List<RatingType> ratingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();
                    ratingTypes.RemoveAll(x => x.RatingTypeName.IsIn(AppConstants.ManSlotRatingType
                   , AppConstants.ManTableRatingType
                   , AppConstants.CardSpendRatingType
                   , AppConstants.VoidTableRatingType
                   , AppConstants.OtherRatingType
                   , AppConstants.Parimutuel
                   , AppConstants.Seeding
                   , AppConstants.Hotel
                   , AppConstants.Retail));

                    RatingTypes = ratingTypes;
                }

                lstRatingType.Items.Clear();
                if (RatingTypes != null && RatingTypes.Count != 0)
                {
                    lstRatingType.DataSource = RatingTypes.OrderBy(p => p.RatingTypeName);
                    lstRatingType.DataTextField = AppConstants.RatingDataField;
                    lstRatingType.DataValueField = AppConstants.RatingValueField;
                    lstRatingType.DataBind();
                }

                // Selecting all rating types by Default
                foreach (var item in lstRatingType.Items)
                {
                    ((ListItem)item).Selected = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<RatingType> GetSelectedRatingTypes()
        {
            List<RatingType> selectedRatingTypes = new List<RatingType>();
            var ratingsSelected = lstRatingType.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (ratingsSelected == 0)
            {
                foreach (ListItem item in lstRatingType.Items)
                {
                    if (long.TryParse(item.Value, out long raingTypeId))
                    {
                        selectedRatingTypes.Add(new RatingType() { RatingTypeID = raingTypeId });
                    }
                }
            }
            else if (ratingsSelected > 0)
            {
                foreach (ListItem item in lstRatingType.Items)
                {
                    if (item.Selected)
                    {
                        RatingType ratingIds = new RatingType { RatingTypeID = Convert.ToInt64(item.Value), RatingTypeName = item.Text };
                        selectedRatingTypes.Add(ratingIds);
                    }
                }
            }
            return selectedRatingTypes;
        }

        private void BindGamingStatistics()
        {
            try
            {
                grdGamingStatistics.Visible = true;
                if (IsValidData(out long? playerId, out string message, out DateTime? startDate, out DateTime? endDate))
                {
                    var results = GetGroupGamingStatistics(playerId,startDate,endDate);
                    grdGamingStatistics.AutoGenerateColumns = true;
                    grdGamingStatistics.DataSource = results;
                    grdGamingStatistics.DataBind();
                    lbDownloadStatistics.Visible = results.Count() > 0 ? true : false;
                }
                else
                {
                    ShowMessage(false, message);
                    grdGamingStatistics.DataSource = null;
                    grdGamingStatistics.DataBind();
                    grdGamingStatistics.Visible = false;
                    lbDownloadStatistics.Visible = false;
                }
                updGamingStatistics.Update();
            }
            catch (Exception ex)
            {
                ShowMessage(false, Globalize("GenericError"));
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private bool IsValidData(out long? playerId, out string message, out DateTime? startDate, out DateTime? endDate)
        {
            playerId = null;
            startDate = null;
            endDate = null;
            message = string.Empty;
            if (!txtPlayerID.Text.IsNullOrEmpty())
            {
                var lstPlayerInfo = PlayerDAL.getPlayerInfo(txtPlayerID.Text.Trim());
                if (lstPlayerInfo.IsNullOrEmpty())
                {
                    message = Localize("MSG_INVALID_PLAYER_ID");
                    return false;
                }
                playerId = lstPlayerInfo.FirstOrDefault().PlayerId;
            }
            if (!txtGroupStartDate.Text.IsNullOrEmpty())
            {
                if (!DateTime.TryParse(txtGroupStartDate.Text, out DateTime groupStartDate))
                {
                    message = "Start Date is invalid";
                    return false;
                }
                else
                {
                    startDate = groupStartDate;
                }

            }
            if (!txtGroupEndDate.Text.IsNullOrEmpty())
            {
                if (!DateTime.TryParse(txtGroupEndDate.Text, out DateTime groupEndDate))
                {
                    message = "End Date is invalid";
                    return false;
                }
                else
                {
                    endDate = groupEndDate;
                }

            }
            if(startDate != null && endDate != null && startDate > endDate)
            {
                message = "Start Date can not be greater than end date.";
                return false;
            }
            return true;
        }

        private IEnumerable<GamingStatisticsEntity> GetGroupGamingStatistics(long? playerId, DateTime? startDate, DateTime? endDate)
        {
            List<GamingStatisticsEntity> gamingStatistics = new List<GamingStatisticsEntity>();
            try
            {
                int? totalPlayerInGroup = 0;
                int? totalActivePlayerInGroup = 0;
                var promoBucketInfo = _bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture));
                var tierPointsInfo = _bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture));
                DateTime currentDefaultPropertyDateTime = GetCurrentDefaultPropertyDateTime();
                DateTime propertyDate = currentDefaultPropertyDateTime;
                try
                {
                    //Fetching the Configured Group Stats Report Time Lag
                    int reportTimeLag = 0;
                    var configDetail = ApiHelper.RestApiAccess.GetConfigDataFromConfigCode(ConfigSectionNames.GroupStatisticsReportTimeLag, null);
                    if (configDetail != null && configDetail.Config != null && !String.IsNullOrEmpty(configDetail.Config.ConfigValue1))
                    {
                        reportTimeLag = Convert.ToInt32(configDetail.Config.ConfigValue1);
                    }
                    propertyDate = currentDefaultPropertyDateTime.AddMinutes(-(reportTimeLag));
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                }

                IEnumerable<GamingStatistics> groupsGamingStatistics = ApiHelper.RestApiAccess.GetGroupGamingStatistics(GroupMasterId, propertyDate, (short)PromoBucketViewId, (short)TierPointsBucketViewId, startDate, endDate, playerId);
                totalPlayerInGroup = groupsGamingStatistics.FirstOrDefault(g => g.TotalPlayerCount != null)?.TotalPlayerCount.Value;
                if (totalPlayerInGroup == 0) { return gamingStatistics; }

                totalActivePlayerInGroup = groupsGamingStatistics.FirstOrDefault(g => g.TotalPlayerWithActivityCount != null)?.TotalPlayerWithActivityCount.Value;
                var promoUsed = groupsGamingStatistics.FirstOrDefault(g => g.PromoUsed != null)?.PromoUsed.Value ?? 0;

                gamingStatistics.Add(new GamingStatisticsEntity() { Name = string.Empty, DisplayName = Localize("TOTAL_PLAYERS_IN_GROUP_DISPLAY"), Value = totalPlayerInGroup.ToString() });
                gamingStatistics.Add(new GamingStatisticsEntity() { Name = string.Empty, DisplayName = Localize("TOTAL_PLAYERS_WITH_GAMING_DISPLAY"), Value = totalActivePlayerInGroup.ToString() });
                gamingStatistics.Add(new GamingStatisticsEntity()
                {
                    Name = string.Empty,
                    DisplayName = Localize("PROMO_USED"),
                    Value = FormatUtility.GetFormattedAmount(promoBucketInfo.CurrencySymbol, promoUsed, promoBucketInfo.DataPrecision)
                });

                List<RatingType> selectedRatings = GetSelectedRatingTypes();
                if (!selectedRatings.IsNullOrEmpty()
                    && !groupsGamingStatistics.IsNullOrEmpty())
                {
                    var ratingIds = selectedRatings.Select(s => s.RatingTypeID).ToArray();
                    groupsGamingStatistics = groupsGamingStatistics.Where(gs => gs.RatingTypeID != null && gs.RatingTypeID.Value.IsIn<long>(ratingIds)).ToList();
                }

                if (!groupsGamingStatistics.IsNullOrEmpty())
                {
                    var dataPoints = WebAppPageHelper.GamingStatisticsDataPointsAndRatingMapping();
                    var ratingWiseGroupGamingStats = groupsGamingStatistics.GroupBy(t => t.RatingTypeID)?.Where(g => g.Key != null)?.ToList();
                    foreach (var dataPoint in dataPoints)
                    {
                        var gameStatistics = new GamingStatisticsEntity();
                        gameStatistics.Name = dataPoint.Key;
                        gameStatistics.DisplayName = GetDataPointDisplayName(dataPoint.Key);
                        gameStatistics.Value = GetGamingStatsValue(ratingWiseGroupGamingStats, dataPoint.Key);
                        gamingStatistics.Add(gameStatistics);

                        if (dataPoint.Value.Count > 0)
                        {
                            foreach (var rating in dataPoint.Value)
                            {
                                if (selectedRatings.Any(r => r.RatingTypeID == rating.RatingTypeID))
                                {
                                    var ratingStatistics = new GamingStatisticsEntity();
                                    ratingStatistics.Name = $"{dataPoint.Key}-{Localize("RATING")}";
                                    ratingStatistics.DisplayName = GetRatingTypeName(rating.RatingTypeID);
                                    ratingStatistics.Value = GetGamingStatsValueRatingSpecific(ratingWiseGroupGamingStats, rating.RatingTypeID, dataPoint.Key);
                                    gamingStatistics.Add(ratingStatistics);
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return gamingStatistics;
        }

        private string GetRatingTypeName(long ratingTypeID)
        {
            return RatingTypes?.FirstOrDefault(r => r.RatingTypeID == ratingTypeID)?.RatingTypeName;
        }

        private string GetGamingStatsValue(List<IGrouping<long?, GamingStatistics>> ratingWiseGroupGamingStats, string dataPointname)
        {
            decimal? returnValue = 0;
            string result = string.Empty;
            if (ratingWiseGroupGamingStats.IsNullOrEmpty()) return returnValue.ToString();

            try
            {
                List<IGrouping<long?, GamingStatistics>> gamingStatistics;

                switch (dataPointname)
                {
                    case TripDataPointsConstants.ACTUAL_WIN_LOSS:

                        gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == (int)RatingTypesEnum.Tables
                                                                    || r.Key == (int)RatingTypesEnum.Slots
                                                                    || r.Key == (int)RatingTypesEnum.Race).ToList();
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.SlotActualwin);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(Localize("CURRENCY"), returnValue.Value, PRECISION_VALUE);
                        break;
                    case TripDataPointsConstants.POINTS_EARNED:

                        gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == (int)RatingTypesEnum.Tables
                                                                    || r.Key == (int)RatingTypesEnum.Slots
                                                                    || r.Key == (int)RatingTypesEnum.Race
                                                                    || r.Key == (int)RatingTypesEnum.Keno
                                                                    || r.Key == (int)RatingTypesEnum.Bingo
                                                                    || r.Key == (int)RatingTypesEnum.Poker).ToList();
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.PointsEarned);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(String.Empty, returnValue.Value, PRECISION_VALUE);
                        break;
                    case TripDataPointsConstants.EARNED_TIER_POINTS:

                        gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == (int)RatingTypesEnum.Tables
                                                                    || r.Key == (int)RatingTypesEnum.Slots
                                                                    || r.Key == (int)RatingTypesEnum.Race
                                                                      || r.Key == (int)RatingTypesEnum.Keno
                                                                    || r.Key == (int)RatingTypesEnum.Bingo
                                                                    || r.Key == (int)RatingTypesEnum.Poker).ToList();
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.TierPointsEarned);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(String.Empty, returnValue.Value, PRECISION_VALUE);
                        break;

                    case TripDataPointsConstants.TIME_PLAYED:
                        gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == (int)RatingTypesEnum.Tables
                                                                    || r.Key == (int)RatingTypesEnum.Slots
                                                                    || r.Key == (int)RatingTypesEnum.Keno
                                                                    || r.Key == (int)RatingTypesEnum.Poker).ToList();
                        double duration = 0;
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                duration += stats.Sum(x => (double)x.TimePlayed);
                            }
                        }
                        result = WebAppPageHelper.GetTimeSpan(duration).ToString();
                        break;

                    case TripDataPointsConstants.THEO:
                        gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == (int)RatingTypesEnum.Tables
                                                                    || r.Key == (int)RatingTypesEnum.Slots
                                                                    || r.Key == (int)RatingTypesEnum.Race).ToList();
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.TheoWin);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(Localize("CURRENCY"), returnValue.Value, PRECISION_VALUE);

                        break;

                    case TripDataPointsConstants.COIN_IN:
                        gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == (int)RatingTypesEnum.Slots).ToList();

                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.CoinIn);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(string.Empty, returnValue.Value, PRECISION_VALUE);

                        break;

                    case TripDataPointsConstants.BUY_IN:
                        gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == (int)RatingTypesEnum.Tables
                                                                    || r.Key == (int)RatingTypesEnum.Bingo
                                                                    || r.Key == (int)RatingTypesEnum.Keno).ToList();

                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.TotalBuyIn);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(Localize("CURRENCY"), returnValue.Value, PRECISION_VALUE);

                        break;


                    case TripDataPointsConstants.JACKPOT:
                        gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == (int)RatingTypesEnum.Tables
                                                                    || r.Key == (int)RatingTypesEnum.Slots).ToList();

                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.Jackpot);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(Localize("CURRENCY"), returnValue.Value, PRECISION_VALUE);
                        break;

                    case TripDataPointsConstants.AVERAGE_BET:
                        gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == (int)RatingTypesEnum.Tables).ToList();
                        int ratingCount = COUNT;
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            ratingCount = gamingStatistics.FirstOrDefault().Select(s => s.AverageBet).Count();
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.AverageBet);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(Localize("CURRENCY"), returnValue.Value / ratingCount, PRECISION_VALUE);

                        break;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }

            return result;
        }

        private string GetGamingStatsValueRatingSpecific(List<IGrouping<long?, GamingStatistics>> ratingWiseGroupGamingStats, long ratingTypeId, string dataPointname)
        {
            string result = string.Empty;
            decimal? returnValue = 0;
            if (ratingWiseGroupGamingStats.IsNullOrEmpty()) return returnValue.ToString();

            try
            {
                List<IGrouping<long?, GamingStatistics>> gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == ratingTypeId).ToList();

                switch (dataPointname)
                {
                    case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.SlotActualwin);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(Localize("CURRENCY"), returnValue.Value, PRECISION_VALUE);
                        break;
                    case TripDataPointsConstants.EARNED_TIER_POINTS:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.TierPointsEarned);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(String.Empty, returnValue.Value, PRECISION_VALUE);
                        break;
                    case TripDataPointsConstants.POINTS_EARNED:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.PointsEarned);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(String.Empty, returnValue.Value, PRECISION_VALUE);
                        break;

                    case TripDataPointsConstants.TIME_PLAYED:
                        double duration = 0;
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                duration += stats.Sum(x => (double)x.TimePlayed);
                            }
                        }
                        result = WebAppPageHelper.GetTimeSpan(duration).ToString();
                        break;

                    case TripDataPointsConstants.THEO:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.TheoWin);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(Localize("CURRENCY"), returnValue.Value, PRECISION_VALUE);
                        break;

                    case TripDataPointsConstants.COIN_IN:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.CoinIn);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(string.Empty, returnValue.Value, PRECISION_VALUE);
                        break;

                    case TripDataPointsConstants.BUY_IN:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.TotalBuyIn);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(Localize("CURRENCY"), returnValue.Value, PRECISION_VALUE);
                        break;

                    case TripDataPointsConstants.JACKPOT:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.Jackpot);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(Localize("CURRENCY"), returnValue.Value, PRECISION_VALUE);
                        break;

                    case TripDataPointsConstants.AVERAGE_BET:
                        int ratingCount = COUNT;
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            ratingCount = gamingStatistics.FirstOrDefault().Select(s => s.AverageBet).Count();
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.AverageBet);
                            }
                        }
                        result = FormatUtility.GetFormattedAmount(Localize("CURRENCY"), returnValue.Value/ratingCount, PRECISION_VALUE);
                        break;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }

            return result == null ? string.Empty : result;
        }

        private string GetDataPointDisplayName(string key)
        {
            var displayName = key;
            switch (key)
            {
                case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                    displayName = $"{Localize("TOTAL")} Actual Win/Loss";
                    break;

                case TripDataPointsConstants.THEO:
                    displayName = $"{Localize("TOTAL")} {key}";
                    break;

                case TripDataPointsConstants.COIN_IN:
                    displayName = $"{Localize("TOTAL")} Coin In";
                    break;

                case TripDataPointsConstants.BUY_IN:
                    displayName = $"{Localize("TOTAL")} Buy In";
                    break;

                case TripDataPointsConstants.TIME_PLAYED:
                    displayName = "Time Played";
                    break;

                case TripDataPointsConstants.JACKPOT:
                    displayName = key;
                    break;

                case TripDataPointsConstants.AVERAGE_BET:
                    displayName = "Average Bet";
                    break;
                case TripDataPointsConstants.EARNED_TIER_POINTS:
                    displayName = "Tier Points Earned";
                    break;
                case TripDataPointsConstants.POINTS_EARNED:
                    displayName = "Points Earned";
                    break;
            }

            return displayName;
        }

        private void ExpandableCollapsableTotals(GridViewRow gridViewRow, string dataPointName)
        {
            try
            {
                if (gridViewRow != null && dataPointName != "&nbsp;")
                {
                    if (!dataPointName.Contains(Localize("RATING")))
                    {
                        gridViewRow.Cells[0].ID = dataPointName;

                        HtmlGenericControl iTag = new HtmlGenericControl("i");
                        iTag.TagName = "i";
                        iTag.Attributes["class"] = "fa fa-chevron-circle-down text-info";
                        gridViewRow.Cells[0].Controls.Add(iTag);
                        gridViewRow.Cells[0].Width = 10;

                        string MethodName = $"ToggleGridView('{dataPointName}-{Localize("RATING")}');";
                        gridViewRow.Cells[0].Attributes.Add("onclick", MethodName);
                        gridViewRow.Cells[0].AddCssClass($"{dataPointName}-{Localize("RATING")}");
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), dataPointName, MethodName, true);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private void AlignRatingTypeRows(GridViewRow gridViewRow, string dataPointName)
        {
            try
            {
                if (dataPointName.Contains(Localize("RATING")))
                {
                    gridViewRow.Cells[2].AddCssClass("ratingrowalign");
                    gridViewRow.Cells[3].AddCssClass("font-italic");
                }
                gridViewRow.Cells[3].HorizontalAlign = HorizontalAlign.Right;
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private void ShowMessage(bool isSuccess, string msg)
        {
            lblMessage.Text = string.Empty;
            lblMessage.Text = msg;
            lblMessage.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private DateTime GetCurrentDefaultPropertyDateTime()
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);
            var currentPropertyDateTime = TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propID);
            return currentPropertyDateTime;
        }
        #endregion
    }
}