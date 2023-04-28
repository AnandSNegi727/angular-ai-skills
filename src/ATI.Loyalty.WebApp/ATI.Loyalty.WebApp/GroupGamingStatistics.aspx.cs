using Ati.Buckets.Models.BO;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.Enums.Bucket;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using EBBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;


namespace ATI.Loyalty.WebApp
{
    // TODO : Work in progress 
    public partial class GroupGamingStatistics : BasePage
    {
        private const string TOTAL_PLAYERS_IN_GROUP_DISPLAY = "Total Players In Group";
        private const string TOTAL_PLAYERS_WITH_GAMING_DISPLAY = "Total Players With Gaming";
        private const string TOTAL = "Total";
        private const string PROMO_USED = "Promo Used";
        private const string RATING = "rating";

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
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGamingStatistics();
        }

        #endregion

        #region // Privae Methods 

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

        private List<RatingType> GetTripDetailRatingTypes(bool includeAllRatingTypes = false)
        {
            List<RatingType> ratingTypes = new List<RatingType>();
            foreach (ListItem item in lstRatingType.Items)
            {
                if ((item.Selected || includeAllRatingTypes) && long.TryParse(item.Value, out long raingTypeId))
                {
                    ratingTypes.Add(new RatingType() { RatingTypeID = raingTypeId });
                }
            }
            return ratingTypes;
        }

        private void BindGamingStatistics()
        {
            List<GamingStatistics> gamingStatistics = new List<GamingStatistics>();

            try
            {
                long? playerId = null;
                int? totalPlayerInGroup = 0;
                int? totalActivePlayerInGroup = 0;

                if (!txtPlayerID.Text.IsNullOrEmpty())
                {
                    var lstPlayerInfo = PlayerDAL.getPlayerInfo(txtPlayerID.Text.Trim());
                    if (lstPlayerInfo.IsNullOrEmpty())
                    {
                        ShowMessage(false, Localize("MSG_INVALID_PLAYER_ID"));
                        return;
                    }
                    playerId = lstPlayerInfo.FirstOrDefault().PlayerId;
                }

                IEnumerable<Models.BO.Group.GamingStatistics> groupsGamingStatistics = ApiHelper.RestApiAccess.GetGroupGamingStatistics(GroupMasterId, DateTime.Now, (short)PromoBucketViewId, playerId);

                totalPlayerInGroup = groupsGamingStatistics.FirstOrDefault(g => g.TotalPlayerCount != null)?.TotalPlayerCount.Value;
                totalActivePlayerInGroup = groupsGamingStatistics.FirstOrDefault(g => g.TotalPlayerWithActivityCount != null)?.TotalPlayerWithActivityCount.Value;
                var promoUsed = groupsGamingStatistics.FirstOrDefault(g => g.PromoUsed != null)?.PromoUsed.Value ?? 0;

                gamingStatistics.Add(new GamingStatistics() { Id = 1, Name = string.Empty, DisplayName = TOTAL_PLAYERS_IN_GROUP_DISPLAY, Value = totalPlayerInGroup.ToString() });
                gamingStatistics.Add(new GamingStatistics() { Id = 2, Name = string.Empty, DisplayName = TOTAL_PLAYERS_WITH_GAMING_DISPLAY, Value = totalActivePlayerInGroup.ToString() });
                gamingStatistics.Add(new GamingStatistics() { Id = 3, Name = string.Empty, DisplayName = PROMO_USED, Value = promoUsed.ToString() });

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
                        var gameStatistics = new GamingStatistics();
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
                                    var ratingStatistics = new GamingStatistics();
                                    ratingStatistics.Name = $"{dataPoint.Key}-{RATING}";
                                    ratingStatistics.DisplayName = rating.RatingTypeName;
                                    ratingStatistics.Value = GetGamingStatsValueRatingSpecific(ratingWiseGroupGamingStats, rating.RatingTypeID, dataPoint.Key);
                                    gamingStatistics.Add(ratingStatistics);
                                }
                            }
                        }
                    }
                }

                grdGamingStatistics.AutoGenerateColumns = true;
                grdGamingStatistics.DataSource = gamingStatistics;
                grdGamingStatistics.DataBind();
                updGamingStatistics.Update();
            }
            catch (Exception ex)
            {
                ShowMessage(false, Globalize("GenericError"));
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private string GetGamingStatsValue(List<IGrouping<long?, Models.BO.Group.GamingStatistics>> ratingWiseGroupGamingStats, string dataPointname)
        {
            decimal? returnValue = 0;
            if (ratingWiseGroupGamingStats.IsNullOrEmpty()) return returnValue.ToString();

            try
            {
                List<IGrouping<long?, Models.BO.Group.GamingStatistics>> gamingStatistics;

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
                        break;

                    case TripDataPointsConstants.TIME_PLAYED:
                        gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == (int)RatingTypesEnum.Tables
                                                                    || r.Key == (int)RatingTypesEnum.Slots
                                                                    || r.Key == (int)RatingTypesEnum.Keno
                                                                    || r.Key == (int)RatingTypesEnum.Poker).ToList();

                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.TimePlayed);
                            }
                        }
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

                        break;

                    case TripDataPointsConstants.COIN_IN:
                        gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == (int)RatingTypesEnum.Slots).ToList();

                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.SlotActualwin);
                            }
                        }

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
                        break;

                    case TripDataPointsConstants.AVERAGE_BET:
                        gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == (int)RatingTypesEnum.Tables).ToList();

                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                // returnValue += stats.Sum(x => x.a); // TODO : need to include average bet || DB proc Change is required 
                            }
                        }

                        break;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }

            return returnValue.ToString();
        }

        private string GetGamingStatsValueRatingSpecific(List<IGrouping<long?, Models.BO.Group.GamingStatistics>> ratingWiseGroupGamingStats, long ratingTypeId, string dataPointname)
        {
            decimal? returnValue = 0;
            if (ratingWiseGroupGamingStats.IsNullOrEmpty()) return returnValue.ToString();

            try
            {
                List<IGrouping<long?, Models.BO.Group.GamingStatistics>> gamingStatistics = ratingWiseGroupGamingStats.Where(r => r.Key == ratingTypeId).ToList();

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
                        break;

                    case TripDataPointsConstants.TIME_PLAYED:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.TimePlayed);
                            }
                        }
                        break;

                    case TripDataPointsConstants.THEO:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.TheoWin);
                            }
                        }

                        break;

                    case TripDataPointsConstants.COIN_IN:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.SlotActualwin);
                            }
                        }

                        break;

                    case TripDataPointsConstants.BUY_IN:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.TotalBuyIn);
                            }
                        }

                        break;


                    case TripDataPointsConstants.JACKPOT:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                returnValue += stats.Sum(x => x.Jackpot);
                            }
                        }
                        break;

                    case TripDataPointsConstants.AVERAGE_BET:
                        if (!gamingStatistics.IsNullOrEmpty())
                        {
                            foreach (var stats in gamingStatistics)
                            {
                                // returnValue += stats.Sum(x => x.a); // TODO : need to include average bet || DB proc Change is required 
                            }
                        }

                        break;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }

            return returnValue == null ? string.Empty : returnValue.ToString();
        }

        private string GetDataPointDisplayName(string key)
        {
            var displayName = key;
            switch (key)
            {
                case TripDataPointsConstants.ACTUAL_WIN_LOSS:
                case TripDataPointsConstants.THEO:
                case TripDataPointsConstants.COIN_IN:
                case TripDataPointsConstants.BUY_IN:
                    displayName = $"{TOTAL} {key}";
                    break;

                case TripDataPointsConstants.TIME_PLAYED:
                    displayName = key;
                    break;

                case TripDataPointsConstants.JACKPOT:
                    displayName = key;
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
                    if (!dataPointName.Contains(RATING))
                    {
                        gridViewRow.Cells[0].ID = dataPointName;

                        HtmlGenericControl iTag = new HtmlGenericControl("i");
                        iTag.TagName = "i";
                        iTag.Attributes["class"] = "fa fa-chevron-circle-down text-info";
                        gridViewRow.Cells[0].Controls.Add(iTag);
                        gridViewRow.Cells[0].Width = 10;

                        string MethodName = $"ToggleGridView('{dataPointName}-{RATING}');";
                        gridViewRow.Cells[0].Attributes.Add("onclick", MethodName);
                        gridViewRow.Cells[0].AddCssClass($"{dataPointName}-{RATING}");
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
                if (dataPointName.Contains(RATING))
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
        #endregion


    }


    public class GamingStatistics
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Value { get; set; }
    }
}