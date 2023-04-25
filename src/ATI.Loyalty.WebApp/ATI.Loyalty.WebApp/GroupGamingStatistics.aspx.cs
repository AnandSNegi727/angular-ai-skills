using Ati.Buckets.Models.BO;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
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

        private void BindGamingStatistics()
        {
            // TODO : have to remove dummy values, during api integration  
            var dataPoints = WebAppPageHelper.GamingStatisticsDataPointsAndRatingMapping();
            List<GamingStatistics> gamingStatistics = new List<GamingStatistics>();
            gamingStatistics.Add(new GamingStatistics() { Id = 1, Name = String.Empty, DisplayName = TOTAL_PLAYERS_IN_GROUP_DISPLAY, Value = "100" });
            gamingStatistics.Add(new GamingStatistics() { Id = 2, Name = String.Empty, DisplayName = TOTAL_PLAYERS_WITH_GAMING_DISPLAY, Value = "40" });
            gamingStatistics.Add(new GamingStatistics() { Id = 3, Name = String.Empty, DisplayName = PROMO_USED, Value = "10" });

            foreach (var dataPoint in dataPoints)
            {
                var gameStatistics = new GamingStatistics();
                gameStatistics.Name = dataPoint.Key;
                gameStatistics.DisplayName = GetDataPointDisplayName(dataPoint.Key);
                gameStatistics.Value = "100";
                gamingStatistics.Add(gameStatistics);

                if (dataPoint.Value.Count > 0)
                {
                    foreach (var rating in dataPoint.Value)
                    {
                        var ratingStatistics = new GamingStatistics();
                        ratingStatistics.Name = $"{dataPoint.Key}-{RATING}";
                        ratingStatistics.DisplayName = rating.RatingTypeName;
                        ratingStatistics.Value = (100/ dataPoint.Value.Count()).ToString();
                        gamingStatistics.Add(ratingStatistics);
                    }
                }
            }

            grdGamingStatistics.AutoGenerateColumns = true;
            grdGamingStatistics.DataSource = gamingStatistics;
            grdGamingStatistics.DataBind();

            updGamingStatistics.Update();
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
    }


    public class GamingStatistics
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Value { get; set; }
    }
}