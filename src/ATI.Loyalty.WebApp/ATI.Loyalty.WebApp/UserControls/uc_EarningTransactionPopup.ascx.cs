using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using Ati.Buckets.Models.BO.Earnings;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Web;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_EarningTransactionPopup : BaseUserControl
    {
        #region Constants

        private const string TypeSlots = "SLOTS";
        private const string TypeTables = "TABLES";
        private const string TypeRetail = "RETAIL";
        private const string TypeHotel = "HOTEL";
        private const string TypeManualSlot = "MAN.SLOT";
        private const string TypeManualTable = "MAN.TABLE";
        private const string TypeParimutual = "PARIMUTUAL";
        private const string TypeBingo = "BINGO";
        private const string TypePoker = "POKER";
        private const string TypeRace = "RACE AND SPORTS";
        private const string TypeKeno = "KENO";
        private const string TypeOther = "OTHER";
        private const string ErrorMsg = "Error";
        private const string INSIDE_PARENTHESIS_REGEX = @"\(([^)]+)\)";
        private const string DATAPRECISION = "DataPrecision";
        private const string CURRENCYSYMBOL = "CurrencySymbol";

        #endregion

        private short DataPrecision
        {
            get => (ViewState[DATAPRECISION] != null) ? (short)ViewState[DATAPRECISION] : (short)0;
            set => ViewState[DATAPRECISION] = value;
        }
        private string CurrencySymbol
        {
            get => (ViewState[CURRENCYSYMBOL] != null) ? (string)ViewState[CURRENCYSYMBOL] : string.Empty;
            set => ViewState[CURRENCYSYMBOL] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];
            }
        }               

        protected void gvEarningDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && Regex.IsMatch((e.Row.FindControl("lblAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
            {
                e.Row.Cells[4].ForeColor = Color.Red;
            }
        }

        #region Adjustment and Earning popup 

        public void BindEarningsAndShowPopup(List<PlayerEarningTransactions> playerEarningTransactions, short dataPrecision, string currencySymbol)
        {
            DataPrecision = dataPrecision;
            CurrencySymbol = currencySymbol;
            gvEarningDetails.DataSource = playerEarningTransactions;
            gvEarningDetails.DataBind();
            var playerEarningTransaction = playerEarningTransactions.FirstOrDefault();
            litRating.Text = string.IsNullOrWhiteSpace(playerEarningTransaction.RuleName) ? string.Empty : playerEarningTransaction.RuleName;
            BindEarningDetails(playerEarningTransaction.RatingID, playerEarningTransaction.TransactionInitiator);
        }

        protected string FormatDateTime(object dto)
        {
            TimeZoneInfo localZone = null;
            if (base.Session["TimeZone"] != null)
            {
                localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
            }
            if (localZone != null)
            {
                var newdateTime = TimeZoneInfo.ConvertTimeFromUtc((DateTimeOffset.Parse(dto.ToString())).UtcDateTime, localZone);
                return newdateTime.ToString(new CultureInfo(hidDateFormat.Value));
            }
            else
            {
                return Convert.ToDateTime(dto).ToString(new CultureInfo(hidDateFormat.Value));
            }
        }

        protected string FormatAmount(object amount, object symbol, object precision, object gamingDate = null)
        {
            if (gamingDate != null)
            {                
                symbol = CurrencySymbol;
                precision = DataPrecision;
            }
            string formattedAmount = string.Empty;
            decimal value = Convert.ToDecimal(amount);
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;

            if (value >= 0)
            {
                formattedAmount = string.Format("{0}{1}", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            }
            else
            {
                value = -value;
                formattedAmount = string.Format("({0}{1})", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            }
            return formattedAmount;
        }        

        private void BindEarningDetails(long ratingId, string transInitiator)
        {
            DataSet dsRatings = null;
            if (transInitiator != null)
            {
                DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();
                switch (transInitiator.ToUpper())
                {
                    case TypeSlots:
                    case TypeManualSlot:
                        dsRatings = objDashBoardTPEarningsManager.GetDashBoardTierPointRatingSlotGamesGetById(ratingId);
                        break;

                    case TypeTables:
                    case TypeManualTable:
                    case TypeBingo:
                    case TypePoker:
                    case TypeRace:
                    case TypeKeno:
                        dsRatings = objDashBoardTPEarningsManager.GetDashBoardTierPointRatingsTablesGamesGetById(ratingId);
                        break;

                    case TypeRetail:
                        dsRatings = objDashBoardTPEarningsManager.GetDashBoardRatingRetailGetById(ratingId);
                        break;

                    case TypeHotel:
                        dsRatings = objDashBoardTPEarningsManager.GetDashBoardRatingHotelGetById(ratingId);
                        break;

                    case TypeParimutual:
                        dsRatings = objDashBoardTPEarningsManager.GetDashBoardRatingParimutuelGetById(ratingId);
                        break;

                    case TypeOther:
                        dsRatings = objDashBoardTPEarningsManager.GetDashBoardRatingOtherGetById(ratingId);
                        break;
                }
            }
            BindRatingsGrid(dsRatings);
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowEarningDetailsModal();", true);
        }

        private void BindRatingsGrid(DataSet dsRatings)
        {
            string slotSubGameThemeIdcolName = "SlotSubGameThemeID";
            string mgMDColumnName = "MGMDEnabled";

            if (dsRatings == null || dsRatings.Tables[0].Rows.Count <= 0)
            {
                dvRatingView.Visible = false;
            }
            else if (dsRatings.Tables[0].Columns.Contains(mgMDColumnName) && dsRatings.Tables[0].Columns.Contains(slotSubGameThemeIdcolName))
            {
                string mGMDEnabled = Convert.ToString(dsRatings.Tables[0].Rows[0][mgMDColumnName]);
                if ((!string.IsNullOrWhiteSpace(mGMDEnabled) && !mGMDEnabled.Equals("Y", StringComparison.InvariantCultureIgnoreCase)) ||
                    Convert.IsDBNull(dsRatings.Tables[0].Rows[0][slotSubGameThemeIdcolName]))
                {
                    RemoveColumnFrmDataset(dsRatings, slotSubGameThemeIdcolName);
                }

                FillDetailsView(dsRatings);
            }
            else
            {
                FillDetailsView(dsRatings);
            }
        }

        private void FillDetailsView(DataSet dsRatings)
        {
            WebAppPageHelper.ModifyRatingDataUsingGroupPermissionColumnWise(dsRatings, (GroupPermissionInfo)Session["GROUPPERMISSIONS"]);

            dvRatingView.Visible = true;
            dvRatingView.DataSource = dsRatings;
            dvRatingView.DataBind();
        }

        private void RemoveColumnFrmDataset(DataSet dsRatings, string columnName)
        {
            dsRatings.Tables[0].Columns.Remove(dsRatings.Tables[0].Columns[columnName]);
        }

        protected string CheckLength(object val)
        {
            if (val != null && !string.IsNullOrEmpty(val.ToString()))
            {
                if (val.ToString().Length > 15)
                {
                    return string.Format("{0}...", val.ToString().Substring(0, 15));
                }
                return val.ToString();
            }
            return "NA";
        }

        #endregion

    }

}
