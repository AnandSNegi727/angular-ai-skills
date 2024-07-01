using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Earnings;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.SearchOptions;
using BUSINESS.Enums;
using BUSINESS.ExtendedBucketModels;
using BUSINESS.Manager;
using BUSINESS.Utility;
using Entity.Enums;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using DAL = BUSINESS.DAL;

namespace ATI.Loyalty.WebApp
{
    public partial class DashboardPlayerEarnings : BasePage
    {
        #region PrivateConstants

        private const string INSIDE_PARENTHESIS_REGEX = @"\(([^)]+)\)";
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
        private static bool IsTierPointEarn = false;

        #endregion PrivateConstants

        #region PrivateVariables

        private GroupPermissionInfo objGroupPermission;
        private SessionInfo _objSessionInfoPage = null;
        private List<PlayerEarnings> PlayerEarningsStore
        {
            get => (ViewState["PlayerEarningsStore"] != null) ? (List<PlayerEarnings>)ViewState["PlayerEarningsStore"] : new List<PlayerEarnings>();
            set => ViewState["PlayerEarningsStore"] = value;
        }

        private List<PlayerEarningTransactions> PlayerEarningTransactionStore
        {
            get => (ViewState["PlayerEarningTransactionStore"] != null) ? (List<PlayerEarningTransactions>)ViewState["PlayerEarningTransactionStore"] : new List<PlayerEarningTransactions>();
            set => ViewState["PlayerEarningTransactionStore"] = value;
        }

        private List<BucketViewInfo> BucketViewCollection
        {
            get => (ViewState["BucketViewCollection"] != null) ? (List<BucketViewInfo>)ViewState["BucketViewCollection"] : new List<BucketViewInfo>();
            set => ViewState["BucketViewCollection"] = value;
        }

        #endregion PrivateVariables

        #region ProtectedMethods

        protected override void Render(HtmlTextWriter writer)
        {
            // Register controls for event validation
            foreach (GridViewRow row in gvPlayerEarning.Rows)
            {
                var childGrid = (GridView)(row.FindControl("gvPlayerTransactions"));

                foreach (GridViewRow childRow in childGrid.Rows)
                {
                    this.Page.ClientScript.RegisterForEventValidation(childGrid.UniqueID.ToString(), "Select$" + childRow.RowIndex);
                }
            }
            base.Render(writer);
        }

        protected void Page_Load(object sender, EventArgs e)
        {      
            if (Session[GlobalConstants.PLAYERID] == null)
            {
                Response.Redirect("Home.aspx", true);
            }
            if (this.ValidatePageOnInitialization("VIEWPLAYERBUCKETEARNING,VIEWTIERPOINTEARNINGSTAB", "Earnings", ref _objSessionInfoPage, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);

                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    }
                    if (!objGroupPermission.VIEWPLAYERBUCKETEARNING)
                    {
                        Response.Redirect("Home.aspx");
                    }
                    hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];

                    lblTitle.Text = "Earnings";
                    if (Request["TierPointErn"] != null
                        && Request["TierPointErn"].ToString().Equals("true", StringComparison.InvariantCultureIgnoreCase))
                    {
                        lblTitle.Text = Global.DisplayName.DisplayNameTierPoints + " Earnings";
                        TierPointEarningCondition();
                    }
                    else
                    {
                        IsTierPointEarn = false;
                    }
                    CommonMethodsForEarningAndTierPoints();
                }
                else
                {
                    lblErrorMsg.Text = string.Empty;
                }
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        protected void btnGetResult_Click(object sender, EventArgs e)
        {
            if (IsValidFilter())
            {
                PlayerEarningsStore = null;
                PlayerEarningTransactionStore = null;
                BindOuterGrid();
            }
            else
            {
                gvPlayerEarning.DataSource = new List<PlayerEarnings>();
                gvPlayerEarning.DataBind();
            }
        }

        protected void ddlBucketType_SelectedIndexChanged(object sender, EventArgs e)
        {
            PlayerEarningsStore = null;
            PlayerEarningTransactionStore = null;
            ddlProperty.ClearSelection();
            ddlTransactionType.ClearSelection();
            ddlRewardRule.ClearSelection();
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            lblSearchStatus.Text = string.Empty;
            BindOuterGrid();
        }

        protected void gvPlayerEarning_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            if (gvPlayerEarning.PageIndex + 1 == gvPlayerEarning.PageCount)
            {
                skip = gvPlayerEarning.PageSize * gvPlayerEarning.PageCount * ((gvPlayerEarning.PageIndex + 1) / gvPlayerEarning.PageCount);
            }
            BindOuterGrid(skip);
        }

        protected void gvPlayerEarning_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPlayerEarning.PageIndex = e.NewPageIndex;
        }

        protected void gvPlayerEarning_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (Regex.IsMatch((e.Row.FindControl("lblBucketAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[1].ForeColor = Color.Red;
                }
                var gamingDay = Convert.ToDateTime(((GridView)sender).DataKeys[e.Row.RowIndex].Value);
                var childGrid = (GridView)(e.Row.FindControl("gvPlayerTransactions"));
                BindInnerGrid(childGrid, gamingDay);
            }
        }

        protected string AddChildGridRow(object gamingDate)
        {
            string formatedString = string.Empty;
            if (gamingDate != null)
            {
                string id = string.Format("tr{0}", gamingDate.ToString().Split(' ')[0].Replace('/', '-'));
                formatedString = String.Format(@"</td></tr><tr id ='{0}' class='collapsed-row'><td colspan='100' style='padding:0px; margin:0px;'>", id);
            }
            return formatedString;
        }

        protected void gvPlayerTransactions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int index = ((GridView)sender).SelectedIndex;
                var transId = Convert.ToInt64(((GridView)sender).DataKeys[index].Values["TransactionID"]);
                var row = PlayerEarningTransactionStore?.Find(x => x.TransactionID == transId);
                if (string.Equals("Earning", row.TransactionType, StringComparison.InvariantCultureIgnoreCase))
                {
                    gvEarningDetails.DataSource = new List<PlayerEarningTransactions>() { row };
                    gvEarningDetails.DataBind();
                    long ratingId = row.RatingID;
                    string transInitiator = row.TransactionInitiator;
                    litRating.Text = row.RuleName;
                    BindEarningDetails(ratingId, transInitiator);
                }
                else
                {
                    gvAdjustmentDetails.DataSource = new List<PlayerEarningTransactions>() { row };
                    gvAdjustmentDetails.DataBind();
                    BindAdjustmentDetails();
                }
                var gamingDay = Convert.ToDateTime(((GridView)sender).DataKeys[index].Values["GamingDate"]);
                var id = gamingDay.ToString().Split(' ')[0].Replace('/', '-');
                ScriptManager.RegisterStartupScript(Page, GetType(), "ToggleGridPanel", string.Format("ToggleGridPanel('{0}')", id), true);
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void gvPlayerTransactions_PageIndexChanged(object sender, EventArgs e)
        {
            GridView childGrid = (GridView)sender;
            int skip = 0;
            if (childGrid.PageIndex + 1 == childGrid.PageCount)
            {
                skip = childGrid.PageSize * childGrid.PageCount * ((childGrid.PageIndex + 1) / childGrid.PageCount);
            }
            var gamingDay = Convert.ToDateTime(((GridView)sender).DataKeys[0].Values["GamingDate"]);
            BindInnerGrid((GridView)sender, gamingDay, skip);
            var id = gamingDay.ToString().Split(' ')[0].Replace('/', '-');
            ScriptManager.RegisterStartupScript(Page, GetType(), "ToggleGridPanel", string.Format("ToggleGridPanel('{0}')", id), true);
        }

        protected void gvPlayerTransactions_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            ((GridView)sender).PageIndex = e.NewPageIndex;
        }

        protected void gvPlayerTransactions_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && Regex.IsMatch((e.Row.FindControl("lblAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
            {
                e.Row.Cells[7].ForeColor = Color.Red;
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var isRatingFailure = ((HiddenField)e.Row.FindControl("hdnIsRatingFailure")).Value;
                string toolTip = ((Label)e.Row.FindControl("lblAction")).Text.ToString();

                if (!string.IsNullOrEmpty(isRatingFailure) && Convert.ToBoolean(isRatingFailure))
                {
                    e.Row.Cells[6].ForeColor = Color.Red;
                    e.Row.Cells[6].Text = ErrorMsg;
                    e.Row.Cells[6].ToolTip = toolTip;
                }
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink((GridView)sender, "Select$" + e.Row.RowIndex);
            }
        }

        protected string FormatAmount(object amount, object symbol, object precision, object gamingDate = null)
        {
            if (gamingDate != null)
            {
                var parentValue = PlayerEarningsStore.Find(x => x.GamingDate == Convert.ToDateTime(gamingDate));
                symbol = parentValue.CurrencySymbol;
                precision = parentValue.DataPrecision;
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

        protected string FormatGamingDate(object date)
        {
            var newdate = Convert.ToDateTime(date).ToString("d", new CultureInfo(hidDateFormat.Value));
            return newdate;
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

        protected void gvAdjustmentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && Regex.IsMatch((e.Row.FindControl("lblAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
            {
                e.Row.Cells[4].ForeColor = Color.Red;
            }
        }

        protected void gvEarningDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && Regex.IsMatch((e.Row.FindControl("lblAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
            {
                e.Row.Cells[4].ForeColor = Color.Red;
            }
        }

        protected void btnViewDetail_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton linkButton = (LinkButton)sender;
                GridViewRow selectedRow = (GridViewRow)linkButton.NamingContainer;
                if (selectedRow != null)
                {
                    var transId = Convert.ToInt64((selectedRow.FindControl("lblTransID") as Label).Text);
                    var row = PlayerEarningTransactionStore?.Find(x => x.TransactionID == transId);
                    if (string.Equals("Earning", row.TransactionType, StringComparison.InvariantCultureIgnoreCase))
                    {
                        gvEarningDetails.DataSource = new List<PlayerEarningTransactions>() { row };
                        gvEarningDetails.DataBind();
                        long ratingId = row.RatingID;
                        string transInitiator = row.TransactionInitiator;
                        litRating.Text = row.RuleName;
                        BindEarningDetails(ratingId, transInitiator);
                    }
                    else
                    {
                        gvAdjustmentDetails.DataSource = new List<PlayerEarningTransactions>() { row };
                        gvAdjustmentDetails.DataBind();
                        BindAdjustmentDetails();
                    }
                    //lblTransGamingDay
                    var gamingDay = Convert.ToDateTime((selectedRow.FindControl("lblTransGamingDay") as Label).Text);

                    //var gamingDay = Convert.ToDateTime(((GridView)sender).DataKeys[index].Values["GamingDate"]);
                    var id = gamingDay.ToString().Split(' ')[0].Replace('/', '-');
                    ScriptManager.RegisterStartupScript(Page, GetType(), "ToggleGridPanel", string.Format("ToggleGridPanel('{0}')", id), true);
                }
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion ProtectedMethods

        #region PrivateMethods

        private void TierPointEarningCondition()
        {
            IsTierPointEarn = true;
            dvBucket.Visible = false;
        }

        private void CommonMethodsForEarningAndTierPoints()
        {
            BindBucketView();
            BindFilterData();
            PlayerEarningsStore = null;
            PlayerEarningTransactionStore = null;
            BindOuterGrid();
            if (IsTierPointEarn)
            {
                gvPlayerEarning.HeaderRow.Cells[1].Text = "Tier Amount";
                gvPlayerEarning.HeaderRow.Cells[1].Style.Add("padding-left", "1%");
            }
        }

        private bool IsValidFilter()
        {
            lblSearchStatus.Text = string.Empty;
            DateTime? startDate = null;
            DateTime? endDate = null;

            try
            {
                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    startDate = Convert.ToDateTime(txtStartDate.Text);
                }
                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    endDate = Convert.ToDateTime(txtEndDate.Text);
                }
                if (startDate != null && endDate != null)
                {
                    if (startDate > endDate)
                    {
                        lblSearchStatus.Text = Localize("DateRangeErrorMessage");
                        return false;
                    }
                }
                return true;
            }
            catch
            {
                lblSearchStatus.Text = Localize("InvalidDateErrorMessage");
                return false;
            }
        }

        private void BindOuterGrid(int skip = 0, int top = 54)
        {
            List<PlayerEarnings> lstPlayerEarnings = new List<PlayerEarnings>();
            lstPlayerEarnings = PlayerEarningsStore;
            if (skip != 0 || !PlayerEarningsStore.Any())
            {
                var newPlayerEarnings = GetPlayerEarnings(skip, top);
                if (newPlayerEarnings != null && newPlayerEarnings.Any())
                {
                    lstPlayerEarnings.AddRange(new List<PlayerEarnings>(newPlayerEarnings));
                    PlayerEarningsStore = lstPlayerEarnings;
                }
            }
            gvPlayerEarning.DataSource = lstPlayerEarnings;
            gvPlayerEarning.DataBind();
        }

        private List<PlayerEarnings> GetPlayerEarnings(int skip, int top)
        {
            try
            {
                List<PlayerEarnings> lstPlayerEarnings = new List<PlayerEarnings>();
                long playerID = Convert.ToInt64(Session["PlayerId"]);
                int bucketViewID = 0;
                if (!string.IsNullOrEmpty(ddlBucketType.SelectedValue))
                {
                    bucketViewID = Convert.ToInt32(ddlBucketType.SelectedValue);
                }
                long? propertyID = null;
                int? typeID = null;
                long? ruleID = null;
                DateTime? startDate = null;
                DateTime? endDate = null;

                if (ddlProperty?.SelectedValue != null && Convert.ToInt64(ddlProperty.SelectedValue) > 0)
                {
                    propertyID = Convert.ToInt64(ddlProperty.SelectedValue);
                }

                if (ddlTransactionType?.SelectedValue != null && Convert.ToInt32(ddlTransactionType.SelectedValue) > 0)
                {
                    typeID = Convert.ToInt32(ddlTransactionType.SelectedValue);
                }

                if (ddlRewardRule?.SelectedValue != null && Convert.ToInt64(ddlRewardRule.SelectedValue) > 0)
                {
                    ruleID = Convert.ToInt64(ddlRewardRule.SelectedValue);
                }

                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    startDate = Convert.ToDateTime(txtStartDate.Text);
                }

                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    endDate = Convert.ToDateTime(txtEndDate.Text);
                }

                PlayerEarningSearchOption filters = new PlayerEarningSearchOption()
                {
                    BucketViewID = bucketViewID,
                    PropertyID = propertyID,
                    TransactionInitiatorID = typeID,
                    RuleID = ruleID,
                    FromGamingDate = startDate,
                    ToGamingDate = endDate,
                    Top = top,
                    Skip = skip
                };
                lstPlayerEarnings = BucketApiHandler.ApiAccess.GetPlayerEarnings(playerID, filters);
                return lstPlayerEarnings;
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return null;
            }
        }

        private void BindInnerGrid(GridView childGrid, DateTime gamingDate, int skip = 0, int top = 54)
        {
            List<PlayerEarningTransactions> lstPlayerEarningTrans = new List<PlayerEarningTransactions>();
            lstPlayerEarningTrans = PlayerEarningTransactionStore?.FindAll(x => x.GamingDate == gamingDate);
            if (skip != 0 || !lstPlayerEarningTrans.Any())
            {
                var newPlayerEarningTrans = GetPlayerEarningTransactions(gamingDate, skip, top);
                if (newPlayerEarningTrans != null && newPlayerEarningTrans.Any())
                {
                    newPlayerEarningTrans = newPlayerEarningTrans.OrderByDescending(x => x.TransactionDTO).ThenByDescending(x => x.TransactionID).ToList();
                    lstPlayerEarningTrans.AddRange(new List<PlayerEarningTransactions>(newPlayerEarningTrans));
                    lstPlayerEarningTrans = lstPlayerEarningTrans.Select(x => { if (string.IsNullOrWhiteSpace(x.Action)) x.Action = "NA"; return x; }).ToList();
                    var store = PlayerEarningTransactionStore;
                    store.AddRange(new List<PlayerEarningTransactions>(newPlayerEarningTrans));
                    PlayerEarningTransactionStore = store;
                }
            }
            ModifyTransactionType(lstPlayerEarningTrans);

            childGrid.DataSource = lstPlayerEarningTrans;
            childGrid.DataBind();
            childGrid.Columns[4].Visible = BucketViewCollection.Find(x => x.Id == Convert.ToInt32(ddlBucketType.SelectedValue))?.IsConsolidatedBucketView ?? false;
            if (IsTierPointEarn)
            {
                // childGrid.Columns[6].Visible = !IsTierPointEarn;
                childGrid.Columns[7].HeaderText = "Tier Amount";
            }
        }

        private void ModifyTransactionType(List<PlayerEarningTransactions> lstPlayerEarningTrans)
        {
            foreach (var tran in lstPlayerEarningTrans)
            {
                if (tran.TransactionType.HasValue() && tran.TransactionType.Equals(TransactionType.Reward.ToString(), StringComparison.InvariantCultureIgnoreCase))
                {
                    tran.RuleName = tran.InterfaceName;
                    tran.Action = tran.Action.IsIn("Void") ? tran.Action : Localize("NotApplicableText");
                    tran.TransactionInitiator = tran.TransactionType;
                }
                if (tran.InterfaceName.HasValue() && tran.InterfaceName.Equals(InterfacesEnum.MassImport.GetDescription(), StringComparison.InvariantCultureIgnoreCase))
                {
                    bool isAdjustmentTransaction= tran.TransactionType.HasValue() && tran.TransactionType.Equals(TransactionType.Adjustment.ToString(), StringComparison.InvariantCultureIgnoreCase);

                    tran.RuleName = isAdjustmentTransaction ? Localize("NAText") : tran.InterfaceName;
                    tran.Action = isAdjustmentTransaction ? Localize("NAText") : tran.Action;
                }
            }
        }

        private List<PlayerEarningTransactions> GetPlayerEarningTransactions(DateTime gamingDate, int skip, int top)
        {
            try
            {
                List<PlayerEarningTransactions> lstPlayerEarningTrans = new List<PlayerEarningTransactions>();
                long playerID = Convert.ToInt64(Session["PlayerId"]);
                int bucketViewID = 0;
                if (!string.IsNullOrEmpty(ddlBucketType.SelectedValue))
                {
                    bucketViewID = Convert.ToInt32(ddlBucketType.SelectedValue);
                }
                long? propertyID = null;
                int? typeID = null;
                long? ruleID = null;

                if (ddlProperty?.SelectedValue != null && Convert.ToInt64(ddlProperty.SelectedValue) > 0)
                {
                    propertyID = Convert.ToInt64(ddlProperty.SelectedValue);
                }

                if (ddlTransactionType?.SelectedValue != null && Convert.ToInt32(ddlTransactionType.SelectedValue) > 0)
                {
                    typeID = Convert.ToInt32(ddlTransactionType.SelectedValue);
                }

                if (ddlRewardRule?.SelectedValue != null && Convert.ToInt64(ddlRewardRule.SelectedValue) > 0)
                {
                    ruleID = Convert.ToInt64(ddlRewardRule.SelectedValue);
                }

                PlayerEarningDetailSearchOption filters = new PlayerEarningDetailSearchOption()
                {
                    BucketViewID = bucketViewID,
                    GamingDate = gamingDate,
                    PropertyID = propertyID,
                    TransactionInitiatorID = typeID,
                    RuleID = ruleID,
                    Top = top,
                    Skip = skip
                };
                lstPlayerEarningTrans = BucketApiHandler.ApiAccess.GetPlayerEarningTransactionDetails(playerID, filters);
                return lstPlayerEarningTrans;
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return null;
            }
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

        private void BindAdjustmentDetails()
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowAdjustmentDetailsModal();", true);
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

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }
            var bucketStatuses = new[] { BucketStatus.Inactive, BucketStatus.Expired, BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        private List<BucketViewInfo> ValidateBucketViews(List<BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<BucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<Ati.Buckets.Models.BO.BucketStore.BucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });

            var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithValidBuckets.Where(x => x.IsConsolidatedBucketView).ToList();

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

            var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            //exclude Freeplay bucket
            List<int> FreePlaybucketViewList = new List<int>();
            defaultbucketviews.ForEach(x =>
            {
                if (x.BucketInfo != null)
                {
                    int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                    var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                    if (info != null && info.IsFreeplay)
                    {
                        FreePlaybucketViewList.Add(x.Id);
                    }
                }
            });

            foreach (int ID in FreePlaybucketViewList)
            {
                defaultbucketviews = defaultbucketviews.Where(x => x.Id != ID).ToList();
            }
            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private void BindBucketView()
        {
            try
            {
                List<BucketViewInfo> extendedBucketViewList = IsTierPointEarn
                       ? BucketApiHandler.ApiAccess.GetAllBucketViews().Where(x => x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture)).ToList()
                       : BucketApiHandler.ApiAccess.GetAllBucketViews()
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                       )?.ToList();

                if (extendedBucketViewList != null && extendedBucketViewList.Any())
                {
                    if (!IsTierPointEarn)
                    {
                        extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);
                        extendedBucketViewList = ValidateBucketViews(extendedBucketViewList);
                    }

                    ddlBucketType.DataSource = extendedBucketViewList?.OrderBy(l => l.DisplayName);
                    ddlBucketType.DataTextField = "DisplayName";
                    ddlBucketType.DataValueField = "Id";
                    ddlBucketType.DataBind();
                    BucketViewCollection = extendedBucketViewList;
                }
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindFilterData()
        {
            try
            {
                //BindProperty
                PropertyManager propertyManager = new PropertyManager();
                List<ATI.Loyalty.Common.Shared.Property> lstProperty = new List<ATI.Loyalty.Common.Shared.Property>();
                lstProperty = propertyManager.GetAllProperties(true);
                lstProperty.OrderBy(x => x.PropertyName).ToList();
                lstProperty.Insert(0, new ATI.Loyalty.Common.Shared.Property { PropertyID = -1, PropertyName = "--Select Property--" });
                ddlProperty.DataSource = lstProperty;
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataBind();

                // Bind Transaction Type
                List<TransactionTypes> lstTransTypes = new List<TransactionTypes>();
                DAL.TransactionTypeDal dal = new DAL.TransactionTypeDal();
                lstTransTypes = dal.GetTransactionInitiators();
                int expiredTransactionInitiatorId = (lstTransTypes?.Where(x => x.Name.ToUpper() == "BUCKETBALANCEEXPIRATIONJOB").FirstOrDefault().TransactionTypeID).HasValue ? (lstTransTypes?.Where(x => x.Name.ToUpper() == "BUCKETBALANCEEXPIRATIONJOB").FirstOrDefault().TransactionTypeID).Value : 0;
                lstTransTypes = lstTransTypes?.Where(x => x.IsVisible || x.Name.ToUpper().IsIn(GlobalConstants.TYPEADJUSTMENT, GlobalConstants.TYPETIERBONUS, GlobalConstants.TYPEARCHIVE, GlobalConstants.TYPEUNARCHIVE)).ToList();
                lstTransTypes.Add(new TransactionTypes { Description = "Expired", TransactionTypeID = expiredTransactionInitiatorId });
                lstTransTypes = lstTransTypes?.OrderBy(x => x.Description).ToList();
                lstTransTypes.Insert(0, new TransactionTypes { TransactionTypeID = -1, Description = "-- Select Transaction Type --" });
                ddlTransactionType.DataSource = lstTransTypes;
                ddlTransactionType.DataTextField = "Description";
                ddlTransactionType.DataValueField = "TransactionTypeID";
                ddlTransactionType.DataBind();

                //BindRewardRule
                Rewards.DAL.RulesDAL rulesDAL = new Rewards.DAL.RulesDAL();
                List<Rewards.Data.Rules.Rule> rules = rulesDAL.GetRules(null, null, null, Int32.MaxValue, 1);
                rules = rules?.OrderBy(x => x.RuleName).ToList();
                rules.Insert(0, new Rewards.Data.Rules.Rule { RuleID = -1, RuleName = "-- Select Reward Rule --" });
                ddlRewardRule.DataSource = rules;
                ddlRewardRule.DataTextField = "RuleName";
                ddlRewardRule.DataValueField = "RuleID";
                ddlRewardRule.DataBind();

                //GamingDate
                txtStartDate.Text = string.Empty;
                txtEndDate.Text = string.Empty;
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void RemoveColumnFrmDataset(DataSet dsRatings, string columnName)
        {
            dsRatings.Tables[0].Columns.Remove(dsRatings.Tables[0].Columns[columnName]);
        }

        private void FillDetailsView(DataSet dsRatings)
        {
            WebAppPageHelper.ModifyRatingDataUsingGroupPermissionColumnWise(dsRatings, (GroupPermissionInfo)Session["GROUPPERMISSIONS"]);

            dvRatingView.Visible = true;
            dvRatingView.DataSource = dsRatings;
            dvRatingView.DataBind();
        }

        #endregion PrivateMethods
    }
}