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
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Earnings;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.Messages.Request;
using Ati.Buckets.Models.SearchOptions;
using ATI.Loyalty.Common.Shared.Enum;
using BUSINESS.Enums;
using BUSINESS.Utility;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardRunningBalance : BasePage
    {
        #region PrivateConstants

        public const string INSIDE_PARENTHESIS_REGEX = @"\(([^)]+)\)";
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

        #endregion PrivateConstants

        #region PrivateVariables

        private GroupPermissionInfo objGroupPermission;
        private SessionInfo _objSessionInfoPage = null;
        private List<RunningBalance> NetRunningBalanceStore
        {
            get => (ViewState["NetRunningBalanceStore"] != null) ? (List<RunningBalance>)ViewState["NetRunningBalanceStore"] : new List<RunningBalance>();
            set => ViewState["NetRunningBalanceStore"] = value;
        }

        private List<RunningBalanceDetail> RunningBalanceDetailStore
        {
            get => (ViewState["RunningBalanceDetailStore"] != null) ? (List<RunningBalanceDetail>)ViewState["RunningBalanceDetailStore"] : new List<RunningBalanceDetail>();
            set => ViewState["RunningBalanceDetailStore"] = value;
        }

        private List<BucketViewInfo> BucketViewCollection
        {
            get => (ViewState["BucketViewCollection"] != null) ? (List<BucketViewInfo>)ViewState["BucketViewCollection"] : new List<BucketViewInfo>();
            set => ViewState["BucketViewCollection"] = value;
        }

        private int SelectedBucketViewId
        {
            get => (ViewState["SelectedBucketViewId"] != null && (int)ViewState["SelectedBucketViewId"] > 0) ? (int)ViewState["SelectedBucketViewId"] : 0;
            set => ViewState["SelectedBucketViewId"] = value;
        }

        private List<PlayerEarningTransactions> PlayerEarningTransactionStore
        {
            get => (ViewState["PlayerEarningTransactionStore"] != null) ? (List<PlayerEarningTransactions>)ViewState["PlayerEarningTransactionStore"] : new List<PlayerEarningTransactions>();
            set => ViewState["PlayerEarningTransactionStore"] = value;
        }
        private BucketInfo TierPointBucket
        {
            get => (ViewState["TierPointBucket"] != null) ? (BucketInfo)ViewState["TierPointBucket"] : null;
            set => ViewState["TierPointBucket"] = value;
        }
        private short SelectedBucketPrecision
        {
            get => (ViewState["SelectedBucketPrecision"] != null) ? (short)ViewState["SelectedBucketPrecision"] : (Int16)0;
            set => ViewState["SelectedBucketPrecision"] = value;
        }
        private short TierPointsBucketPrecision
        {
            get => (ViewState["TierPointsBucketPrecision"] != null) ? (short)ViewState["TierPointsBucketPrecision"] : (Int16)0;
            set => ViewState["TierPointsBucketPrecision"] = value;
        }

        #endregion PrivateVariables


        #region Control Related Events       

        protected override void Render(HtmlTextWriter writer)
        {
            // Register controls for event validation
            foreach (GridViewRow row in gvNetRunningBalance.Rows)
            {
                var childGrid = (GridView)(row.FindControl("gvRunningBalance"));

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
            if (this.ValidatePageOnInitialization("VIEWRUNNINGBALANCESTAB", "RUNNING BALANCES", ref _objSessionInfoPage, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    ScriptManager.RegisterStartupScript(Page, GetType(), "StopParent", "StopParent();", true);

                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    }
                    if (!objGroupPermission.VIEWRUNNINGBALANCESTAB)
                    {
                        Response.Redirect("Home.aspx");
                    }
                    hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];

                    CommonMethodsForRunningBalance();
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
                NetRunningBalanceStore = null;
                RunningBalanceDetailStore = null;
                PlayerEarningTransactionStore = null;
                RunningBalanceGrid.Visible = true;
                BindOuterGrid();
            }
            else
            {
                gvNetRunningBalance.DataSource = new List<RunningBalance>();
                gvNetRunningBalance.DataBind();
                RunningBalanceGrid.Visible = false;
            }
        }

        protected void ddlBucketType_SelectedIndexChanged(object sender, EventArgs e)
        {
            NetRunningBalanceStore = null;
            RunningBalanceDetailStore = null;
            PlayerEarningTransactionStore = null;
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            lblSearchStatus.Text = string.Empty;
            BindOuterGrid();
        }

        protected void gvNetRunningBalance_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            if (gvNetRunningBalance.PageIndex + 1 == gvNetRunningBalance.PageCount)
            {
                skip = gvNetRunningBalance.PageSize * gvNetRunningBalance.PageCount * ((gvNetRunningBalance.PageIndex + 1) / gvNetRunningBalance.PageCount);
            }
            BindOuterGrid(skip);
        }

        protected void gvNetRunningBalance_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvNetRunningBalance.PageIndex = e.NewPageIndex;
        }

        protected void gvNetRunningBalance_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            List<BucketViewInfo> _bucketInfoCollection = BucketApiHandler.ApiAccess.GetAllBucketViews();
            string bucketViewName = BucketViewCollection.FirstOrDefault(x => x.Id == SelectedBucketViewId).DisplayName;
            string tierPointsDisplayName = BucketViewHelper.TierPointsBucketViews(_bucketInfoCollection).FirstOrDefault().DisplayName;

            if (e.Row.RowType == DataControlRowType.Header)
            {
                Label lblPointsNetCngehd = (Label)e.Row.FindControl("lblPointsNetCngehd");
                lblPointsNetCngehd.Text = bucketViewName + " " + Localize("NET_CHANGE");

                Label lblPntBlncehd = (Label)e.Row.FindControl("lblPntBlncehd");
                lblPntBlncehd.Text = bucketViewName + " " + Localize("BALANCE");

                Label lblTierPointsNetCngehd = (Label)e.Row.FindControl("lblTierPointsNetCngehd");
                lblTierPointsNetCngehd.Text = tierPointsDisplayName + " " + Localize("NET_CHANGE");

                Label lblTierPntBlncehd = (Label)e.Row.FindControl("lblTierPointsBalance");
                lblTierPntBlncehd.Text = tierPointsDisplayName + " " + Localize("BALANCE");
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Tier Points Net Change
                var hdnTierPointNetChange = e.Row.FindControl("hdnTierPointNetChange") as HiddenField;

                string hdnTierPointNetChangeVal = hdnTierPointNetChange.Value;
                string composedTierPointChange = GetGridLabelValueWithPrecision(string.Empty, hdnTierPointNetChangeVal, TierPointsBucketPrecision);
                string composedTierPointChangeTooltip = GetGridLabelValueWithPrecision(string.Empty, hdnTierPointNetChangeVal, TierPointsBucketPrecision, true);

                Label lblTierPointNtChnge = e.Row.FindControl("lblTierPointNtChnge") as Label;
                lblTierPointNtChnge.Text = composedTierPointChange;
                lblTierPointNtChnge.ToolTip = composedTierPointChangeTooltip;


                // Tier Points Balance
                var hdnTierPointBln = e.Row.FindControl("hdnTierPointBln") as HiddenField;

                string hdnTierPointBlnVal = hdnTierPointBln.Value;
                string composedTierPointBln = GetGridLabelValueWithPrecision(string.Empty, hdnTierPointBlnVal, TierPointsBucketPrecision);
                string composedTierPointBlnTooltip = GetGridLabelValueWithPrecision(string.Empty, hdnTierPointBlnVal, TierPointsBucketPrecision, true);

                Label lblTierPointBlnce = e.Row.FindControl("lblTierPointBlnce") as Label;
                lblTierPointBlnce.Text = composedTierPointBln;
                lblTierPointBlnce.ToolTip = composedTierPointBlnTooltip;

                // Bucket Net Change
                var hdnCurrencyBucketChg = e.Row.FindControl("hdnCurrencyBucketChg") as HiddenField;
                var hdnBucketNetChange = e.Row.FindControl("hdnBucketNetChange") as HiddenField;

                string hdnCurrencyBucketChgVal = hdnCurrencyBucketChg.Value;
                string hdnBucketNetChangeVal = hdnBucketNetChange.Value;
                string composedBucketNetChange = GetGridLabelValueWithPrecision(hdnCurrencyBucketChgVal, hdnBucketNetChangeVal, SelectedBucketPrecision);
                string composedBucketNetChangeTooltip = GetGridLabelValueWithPrecision(hdnCurrencyBucketChgVal, hdnBucketNetChangeVal, SelectedBucketPrecision, true);

                Label lblPointsNetCnge = e.Row.FindControl("lblPointsNetCnge") as Label;
                lblPointsNetCnge.Text = composedBucketNetChange;
                lblPointsNetCnge.ToolTip = composedBucketNetChangeTooltip;


                // Bucket Balance
                var hdnCurrencyBucketBln = e.Row.FindControl("hdnCurrencyBucketBln") as HiddenField;
                var hdnBucketBln = e.Row.FindControl("hdnBucketBln") as HiddenField;

                string hdnCurrencyBucketBlnVal = hdnCurrencyBucketBln.Value;
                string hdnBucketBlnVal = hdnBucketBln.Value;
                string composedBucketBln = GetGridLabelValueWithPrecision(hdnCurrencyBucketBlnVal, hdnBucketBlnVal, SelectedBucketPrecision);
                string composedBucketBlnTooltip = GetGridLabelValueWithPrecision(hdnCurrencyBucketBlnVal, hdnBucketBlnVal, SelectedBucketPrecision, true);

                Label lblPntBlnce = e.Row.FindControl("lblPntBlnce") as Label;
                lblPntBlnce.Text = composedBucketBln;
                lblPntBlnce.ToolTip = composedBucketBlnTooltip;



                //============================================================================
                if (Regex.IsMatch(lblPointsNetCnge.ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[3].ForeColor = Color.Red;
                }

                if (Regex.IsMatch((e.Row.FindControl("lblPntBlnce") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[4].ForeColor = Color.Red;
                }

                if (Regex.IsMatch((e.Row.FindControl("lblTierPointNtChnge") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[1].ForeColor = Color.Red;
                }

                if (Regex.IsMatch((e.Row.FindControl("lblTierPointBlnce") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[2].ForeColor = Color.Red;
                }

                var gamingDay = Convert.ToDateTime(((GridView)sender).DataKeys[e.Row.RowIndex].Value);
                var childGrid = (GridView)(e.Row.FindControl("gvRunningBalance"));
                BindInnerGrid(childGrid, gamingDay);
            }
        }

        private string GetGridLabelValue(string currency, string amount)
        {
            string result;
            if (Convert.ToDecimal(amount) >= 0)
            {
                string currencyBucket = GetCurrencyBucket(currency);
                string formattedDecimalVal = GetCommaFormattedValue(amount);
                string totalVal = GetSubstringValue(formattedDecimalVal);
                result = currencyBucket + totalVal;
            }
            else
            {
                decimal negAmount = Convert.ToDecimal(amount) * -1;
                amount = Convert.ToString(negAmount);
                string currencyBucket = GetCurrencyBucket(currency);
                string formattedDecimalVal = GetCommaFormattedValue(amount);
                string totalVal = GetSubstringValue(formattedDecimalVal);
                result = "(" + currencyBucket + totalVal + ")";
            }
            return result;
        }
        private string GetGridLabelValueWithPrecision(string currency, string amount, short precision, bool isTooTip = false)
        {
            string result;
            bool isNegativeAmount = Convert.ToDecimal(amount) < 0;
            amount = isNegativeAmount ? Convert.ToString(Convert.ToDecimal(amount) * -1) : amount;

            result = GetFormattedAmount(currency, amount, precision);
            if (!isTooTip)
            {
                result = GetSubstringValue(result);
            }

            result = isNegativeAmount ? "(" + result + ")" : result;

            return result;
        }

        private string GetFormattedAmount(string symbol, string amount, short precision)
        {
            string formattedAmount = string.Empty;
            decimal value = Convert.ToDecimal(amount);
            string decimalFormat = $"N{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;
            formattedAmount = string.Format("{0}{1}", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            return formattedAmount;
        }
        private string GetGridLabelValueForInnerGrid(string currency, string amount)
        {
            string result;
            if (Convert.ToDecimal(amount) >= 0)
            {
                string currencyBucket = GetCurrencyBucket(currency);
                string formattedDecimalVal = GetCommaFormattedValue(amount);
                string totalVal = GetSubstringValue(formattedDecimalVal);
                result = currencyBucket + totalVal;
            }
            else
            {
                decimal negAmount = Convert.ToDecimal(amount) * -1;
                amount = Convert.ToString(negAmount);
                string currencyBucket = GetCurrencyBucket(currency);
                string formattedDecimalVal = GetCommaFormattedValue(amount);
                string totalVal = GetSubstringValue(formattedDecimalVal);
                result = "(" + currencyBucket + totalVal + ")";
            }

            return result;
        }

        private string GetGridLabelValueForInnerGridToolTip(string currency, string amount)
        {
            string result;
            if (Convert.ToDecimal(amount) >= 0)
            {
                string currencyBucket = GetCurrencyBucket(currency);
                string formattedDecimalVal = GetCommaFormattedValue(amount);
                string totalVal = formattedDecimalVal;
                result = currencyBucket + totalVal;
            }
            else
            {
                decimal negAmount = Convert.ToDecimal(amount) * -1;
                amount = Convert.ToString(negAmount);
                string currencyBucket = GetCurrencyBucket(currency);
                string formattedDecimalVal = GetCommaFormattedValue(amount);
                string totalVal = formattedDecimalVal;
                result = "(" + currencyBucket + totalVal + ")";
            }

            return result;
        }

        private string GetGridLabelValueForTooltip(string currency, string amount)
        {
            string result;
            if (Convert.ToDecimal(amount) >= 0)
            {
                string currencyBucket = GetCurrencyBucket(currency);
                string formattedDecimalVal = GetCommaFormattedValue(amount);
                string totalVal = formattedDecimalVal;
                result = currencyBucket + totalVal;
            }
            else
            {
                decimal negAmount = Convert.ToDecimal(amount) * -1;
                amount = Convert.ToString(negAmount);
                string currencyBucket = GetCurrencyBucket(currency);
                string formattedDecimalVal = GetCommaFormattedValue(amount);
                string totalVal = formattedDecimalVal;
                result = "(" + currencyBucket + totalVal + ")";
            }
            return result;
        }


        protected void gvRunningBalance_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string bucketViewName = BucketViewCollection.FirstOrDefault(x => x.Id == SelectedBucketViewId).DisplayName;

            if (e.Row.RowType == DataControlRowType.Header)
            {
                Label lblbuckethd = (Label)e.Row.FindControl("lblbuckethd");
                lblbuckethd.Text = bucketViewName;
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Tier Point Amount
                var hdnTierPointAmount = e.Row.FindControl("hdnTierPointAmount") as HiddenField;

                string hdnTierPointAmountVal = hdnTierPointAmount.Value;
                string composedTierPointAmount = GetGridLabelValueWithPrecision(string.Empty, hdnTierPointAmountVal, TierPointsBucketPrecision);
                string composedTierPointAmountTooltip = GetGridLabelValueWithPrecision(string.Empty, hdnTierPointAmountVal, TierPointsBucketPrecision, true);

                Label lblTierPoint = e.Row.FindControl("lblTierPoint") as Label;
                lblTierPoint.Text = composedTierPointAmount;
                lblTierPoint.ToolTip = composedTierPointAmount;


                // Tier Points Balance
                var hdnTierPointRunningTotal = e.Row.FindControl("hdnTierPointRunningTotal") as HiddenField;

                string hdnTierPointRunningTotalVal = hdnTierPointRunningTotal.Value;
                string composedTierPointRunningTotal = GetGridLabelValueWithPrecision(string.Empty, hdnTierPointRunningTotalVal, TierPointsBucketPrecision);
                string composedTierPointRunningTotalTooltip = GetGridLabelValueWithPrecision(string.Empty, hdnTierPointRunningTotalVal, TierPointsBucketPrecision, true);

                Label lblTierPointBlce = e.Row.FindControl("lblTierPointBlce") as Label;
                lblTierPointBlce.Text = composedTierPointRunningTotal;
                lblTierPointBlce.ToolTip = composedTierPointRunningTotal;


                // Bucket Amount
                var hdnCurrBucketAmount = e.Row.FindControl("hdnCurrBucketAmount") as HiddenField;
                var hdnBucketAmount = e.Row.FindControl("hdnBucketAmount") as HiddenField;

                string hdnCurrBucketAmountVal = hdnCurrBucketAmount.Value;
                string hdnBucketAmountVal = hdnBucketAmount.Value;
                string composedBucketAmount = GetGridLabelValueWithPrecision(hdnCurrBucketAmountVal, hdnBucketAmountVal, SelectedBucketPrecision);
                string composedBucketAmountTooltip = GetGridLabelValueWithPrecision(hdnCurrBucketAmountVal, hdnBucketAmountVal, SelectedBucketPrecision, true);

                Label lblPoint = e.Row.FindControl("lblPoint") as Label;
                lblPoint.Text = composedBucketAmount;
                lblPoint.ToolTip = composedBucketAmount;


                // Bucket Balance
                var hdnCurrBucketRunningTotal = e.Row.FindControl("hdnCurrBucketRunningTotal") as HiddenField;
                var hdnBucketRunningTotal = e.Row.FindControl("hdnBucketRunningTotal") as HiddenField;

                string hdnCurrBucketRunningTotalVal = hdnCurrBucketRunningTotal.Value;
                string hdnBucketRunningTotalVal = hdnBucketRunningTotal.Value;
                string composedBucketBalance = GetGridLabelValueWithPrecision(hdnCurrBucketRunningTotalVal, hdnBucketRunningTotalVal, SelectedBucketPrecision);
                string composedBucketBalanceTooltip = GetGridLabelValueWithPrecision(hdnCurrBucketRunningTotalVal, hdnBucketRunningTotalVal, SelectedBucketPrecision, true);

                Label lblBalance = e.Row.FindControl("lblBalance") as Label;
                lblBalance.Text = composedBucketBalance;
                lblBalance.ToolTip = composedBucketBalanceTooltip;


                Label lblTransDateTime = (Label)e.Row.FindControl("lblTransDateTime");
                LinkButton lnkTransactionDateTime = (LinkButton)e.Row.FindControl("lnkTransactionDateTime");

                var gvRunningBalance = (GridView)sender;
                string transactionType = Convert.ToString(gvRunningBalance.DataKeys[e.Row.RowIndex].Values["TransactionType"]);

                var runningBalanceDetail = (RunningBalanceDetail)e.Row.DataItem;
                if (transactionType.IsIn(TransactionTypesEnum.Earning.GetDisplayName(), TransactionTypesEnum.Adjustment.GetDisplayName(), TransactionTypesEnum.Reward.GetDisplayName())
                    || runningBalanceDetail.TransactionInitiator == TransactionInitiatorsEnum.TierBonus.GetDescription())
                {
                    lnkTransactionDateTime.Visible = true;
                    lblTransDateTime.Visible = false;
                }
                else
                {
                    lblTransDateTime.Visible = true;
                    lnkTransactionDateTime.Visible = false;
                }

                string text = string.Empty;
                string tooltip = string.Empty;
                GetActionLabelData(transactionType, runningBalanceDetail, out text, out tooltip);

                Label lblAction = e.Row.FindControl("lblAction") as Label;
                lblAction.Text = text;
                lblAction.ToolTip = tooltip;

                text = tooltip = string.Empty;
                GetTransactionLabelData(runningBalanceDetail, out text, out tooltip);

                Label lblType = e.Row.FindControl("lblType") as Label;
                lblType.Text = text;
                lblType.ToolTip = tooltip;

                string originatorText = string.Empty;
                string originatorTooltip = string.Empty;
                GetOriginatorLabelData(runningBalanceDetail, out originatorText, out originatorTooltip);

                Label lblOriginator = e.Row.FindControl("lblOriginator") as Label;
                lblOriginator.Text = originatorText;
                lblOriginator.ToolTip = originatorTooltip;


                if (Regex.IsMatch((e.Row.FindControl("lblPoint") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[7].ForeColor = Color.Red;
                }

                if (Regex.IsMatch((e.Row.FindControl("lblBalance") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[8].ForeColor = Color.Red;
                }
                if (Regex.IsMatch((e.Row.FindControl("lblTierPoint") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[4].ForeColor = Color.Red;
                }

                if (Regex.IsMatch((e.Row.FindControl("lblTierPointBlce") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[5].ForeColor = Color.Red;
                }
            }
        }

        private void GetTransactionLabelData(RunningBalanceDetail runningBalanceDetail, out string text, out string tooltip)
        {
            //For TransactionType=Reward, show Reward on Transaction Type Column in plance of Adjustment
            if (runningBalanceDetail.TransactionType.HasValue() && runningBalanceDetail.TransactionType.Equals(TransactionTypesEnum.Reward.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase))
            {
                tooltip = runningBalanceDetail.TransactionType;
            }
            //For Initiator=Slot and Interface = EGM, show Transaction Type as Download
            else if (runningBalanceDetail.TransactionInitiator.HasValue() && runningBalanceDetail.TransactionInitiator.Equals(TransactionInitiatorsEnum.Slots.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase)
                && runningBalanceDetail.Originator.HasValue() && runningBalanceDetail.Originator.Equals(InterfacesEnum.EGM.GetDescription(), StringComparison.InvariantCultureIgnoreCase))
            {
                tooltip = TransactionType.CEPIn.GetDisplayName();
            }
            else
            {
                //Existing logic for Transaction Type
                tooltip = runningBalanceDetail.TransactionInitiator;
            }

            text = GetSubstringValue(tooltip);
        }

        private void GetActionLabelData(string transactionType, RunningBalanceDetail runningBalanceDetail, out string text, out string tooltip)
        {
            //For Transaction Type Earning and Reward, Show Action as NA. Also If Transaction Type = Initiator, Show Action NA.          
            if ((transactionType.HasValue() && transactionType.IsIn(TransactionTypesEnum.Earning.GetDisplayName(), TransactionTypesEnum.Reward.GetDisplayName()))
                || (runningBalanceDetail.TransactionInitiator.HasValue() && runningBalanceDetail.TransactionInitiator.Equals(transactionType, StringComparison.InvariantCultureIgnoreCase)))
            {
                tooltip = Localize("NotApplicableText");
            }
            //Although below else if is setting same value as above but still keeping in two parts as merging them together will be less readable
            //For Transaction Type = Redeem and Interface= EGM and Initiator as Slot, Show Action as Download in place of Slot
            else if (runningBalanceDetail.TransactionInitiator.HasValue() && runningBalanceDetail.TransactionInitiator.Equals(TransactionInitiatorsEnum.Slots.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase)
                && runningBalanceDetail.Originator.HasValue() && runningBalanceDetail.Originator.Equals(InterfacesEnum.EGM.GetDescription(), StringComparison.InvariantCultureIgnoreCase)
                && runningBalanceDetail.TransactionType.HasValue() && runningBalanceDetail.TransactionType.Equals(TransactionType.Redeem.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase))
            {
                tooltip = Localize("NotApplicableText");
            }
            else
            {
                //Existing logic for Action
                tooltip = transactionType;
            }

            text = GetSubstringValue(tooltip);
        }

        private void GetOriginatorLabelData(RunningBalanceDetail runningBalanceDetail, out string text, out string tooltip)
        {
            tooltip = runningBalanceDetail.Originator ?? Localize("NotApplicableText");

            text = GetSubstringValue(tooltip);
        }
        private void GetOriginatorLabelAdjustmentData(PlayerEarningTransactions runningBalanceDetail, out string text, out string tooltip)
        {
            tooltip = runningBalanceDetail.InterfaceName ?? Localize("NotApplicableText");

            text = GetSubstringValue(tooltip);
        }

        private void GetAdjustmentDetailsTransactionLabelData(PlayerEarningTransactions playerEarningTransactions, out string text, out string tooltip)
        {
            //Sync the Details with master row once user clicks hyperlink
            if (playerEarningTransactions.TransactionType.HasValue() && playerEarningTransactions.TransactionType.Equals(TransactionTypesEnum.Reward.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase))
            {
                tooltip = playerEarningTransactions.TransactionType;
            }
            else
            {
                //Existing logic
                tooltip = !playerEarningTransactions.TransactionInitiator.HasValue() ? playerEarningTransactions.TransactionType : playerEarningTransactions.TransactionInitiator;
            }

            text = GetSubstringValue(tooltip);
        }

        protected string AddChildGridRow(object gamingDate)
        {
            string formatedString = string.Empty;
            if (gamingDate != null)
            {
                string id = string.Format("tr{0}", gamingDate.ToString().Split(' ')[0].Replace('/', '-'));
                formatedString = string.Format(@"</td></tr><tr id ='{0}' class='collapsed-row'><td colspan='100' style='padding:0px; margin:0px;'>", id);
            }
            return formatedString;
        }

        protected void gvRunningBalance_PageIndexChanged(object sender, EventArgs e)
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

        protected void gvRunningBalance_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            ((GridView)sender).PageIndex = e.NewPageIndex;
        }

        protected string FormatAmount(object amount, object symbol, object precision, object gamingDate = null)
        {
            if (gamingDate != null)
            {
                var parentValue = PlayerEarningTransactionStore.Find(x => x.GamingDate == Convert.ToDateTime(gamingDate));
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
                //formattedAmount = string.Format("{0}{1}", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
                formattedAmount = GetGridLabelValueForInnerGrid(symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            }
            else
            {
                value = -value;
                formattedAmount = GetGridLabelValueForInnerGrid(symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            }
            return formattedAmount;
        }

        protected string FormatAmountForTooltip(object amount, object symbol, object precision, object gamingDate = null)
        {
            if (gamingDate != null)
            {
                var parentValue = PlayerEarningTransactionStore.Find(x => x.GamingDate == Convert.ToDateTime(gamingDate));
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
                //formattedAmount = string.Format("{0}{1}", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
                formattedAmount = GetGridLabelValueForInnerGridToolTip(symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            }
            else
            {
                value = -value;
                formattedAmount = GetGridLabelValueForInnerGridToolTip(symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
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
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var playerEarningTransactions = (PlayerEarningTransactions)e.Row.DataItem;

                string text = string.Empty;
                string tooltip = string.Empty;

                GetAdjustmentDetailsTransactionLabelData(playerEarningTransactions, out text, out tooltip);

                Label lblType = e.Row.FindControl("lblType") as Label;
                lblType.Text = text;
                lblType.ToolTip = tooltip;

                text = tooltip = string.Empty;
                GetOriginatorLabelAdjustmentData(playerEarningTransactions, out text, out tooltip);
                Label lblOriginator = e.Row.FindControl("lblOriginator") as Label;
                lblOriginator.Text = text;
                lblOriginator.ToolTip = tooltip;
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
                GridView gvRunningBalance = (GridView)selectedRow.Parent.Parent;
                if (selectedRow != null)
                {
                    var transId = Convert.ToInt64((selectedRow.FindControl("lblTransID") as Label).Text);
                    var gamingDate = Convert.ToDateTime(gvRunningBalance.DataKeys[selectedRow.RowIndex].Values["GamingDate"]);

                    int bucketViewId = 0;
                    if (!string.IsNullOrEmpty(ddlBucketType.SelectedValue))
                    {
                        bucketViewId = Convert.ToInt32(ddlBucketType.SelectedValue);
                    }
                    //If selected record's bucket is Tier Points, then set bucketViewId with TierPoints's BucketViewId
                    string bucketName = (selectedRow.FindControl("lblBucketName") as Label)?.Text;
                    if (TierPointBucket.Name.Equals(bucketName, StringComparison.InvariantCultureIgnoreCase))
                    {
                        bucketViewId = TierPointBucket.BucketViewInfos[0].BucketViewId;
                    }

                    List<PlayerEarningTransactions> playerTransactions = GetPlayerEarningTransactions(bucketViewId, gamingDate);
                    var row = playerTransactions.Find(x => x.TransactionID == transId);
                    if (row != null)
                    {
                        if (row.TransactionType.Equals(TransactionTypesEnum.Earning.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            gvEarningDetails.DataSource = new List<PlayerEarningTransactions>() { row };
                            gvEarningDetails.DataBind();
                            long ratingId = row.RatingID;
                            string transInitiator = row.TransactionInitiator;
                            litRating.Text = row.RuleName;
                            BindEarningDetails(ratingId, transInitiator);
                            var id = gamingDate.ToString().Split(' ')[0].Replace('/', '-');
                            ScriptManager.RegisterStartupScript(Page, GetType(), "ToggleGridPanel", string.Format("ToggleGridPanel('{0}')", id), true);
                        }
                        else if (row.TransactionType.IsIn(TransactionTypesEnum.Adjustment.GetDisplayName(), TransactionTypesEnum.Reward.GetDisplayName())
                                 || row.TransactionInitiator == TransactionInitiatorsEnum.TierBonus.GetDescription())
                        {
                            row.InterfaceName = (selectedRow.FindControl("lblOriginator") as Label).ToolTip;
                            gvAdjustmentDetails.DataSource = new List<PlayerEarningTransactions>() { row };
                            gvAdjustmentDetails.DataBind();
                            BindAdjustmentDetails();
                            var id = gamingDate.ToString().Split(' ')[0].Replace('/', '-');
                            ScriptManager.RegisterStartupScript(Page, GetType(), "ToggleGridPanel", string.Format("ToggleGridPanel('{0}')", id), true);
                        }
                    }
                    else
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, "Could not find Transaction record");
                    }

                }
                else
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, "Could not find Selected recordset");
                }
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void gvRunningBalance_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int index = ((GridView)sender).SelectedIndex;
                var transId = Convert.ToInt64(((GridView)sender).DataKeys[index].Values["TransactionId"]);
                var gamingDate = Convert.ToDateTime(((GridView)sender).DataKeys[index].Values["GamingDate"]);
                var row = PlayerEarningTransactionStore?.Find(x => x.TransactionID == transId);
                if (row != null)
                {
                    if (row.TransactionType.Equals(TransactionTypesEnum.Earning.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        gvEarningDetails.DataSource = new List<PlayerEarningTransactions>() { row };
                        gvEarningDetails.DataBind();
                        long ratingId = row.RatingID;
                        string transInitiator = row.TransactionInitiator;
                        litRating.Text = row.RuleName;
                        BindEarningDetails(ratingId, transInitiator);
                        var id = gamingDate.ToString().Split(' ')[0].Replace('/', '-');
                        ScriptManager.RegisterStartupScript(Page, GetType(), "ToggleGridPanel", string.Format("ToggleGridPanel('{0}')", id), true);
                    }
                    else if (row.TransactionType.IsIn(TransactionTypesEnum.Adjustment.GetDisplayName(), TransactionTypesEnum.Reward.GetDisplayName())
                             || row.TransactionInitiator == TransactionInitiatorsEnum.TierBonus.GetDescription())
                    {
                        gvAdjustmentDetails.DataSource = new List<PlayerEarningTransactions>() { row };
                        gvAdjustmentDetails.DataBind();
                        BindAdjustmentDetails();
                        var id = gamingDate.ToString().Split(' ')[0].Replace('/', '-');
                        ScriptManager.RegisterStartupScript(Page, GetType(), "ToggleGridPanel", string.Format("ToggleGridPanel('{0}')", id), true);
                    }
                }
                else
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, "Could not find Transaction record");
                }
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }


        #endregion

        #region User Defined Function      

        private void BindInnerGrid(GridView childGrid, DateTime gamingDate, int skip = 0, int top = 54)
        {
            List<RunningBalanceDetail> lstRunningBalanceDetail = new List<RunningBalanceDetail>();
            lstRunningBalanceDetail = RunningBalanceDetailStore?.FindAll(x => x.GamingDate == gamingDate);

            if (skip != 0 || !lstRunningBalanceDetail.Any())
            {
                var newRunningBalanceDetail = GetRunningBalanceDetail(gamingDate, skip, top);
                if (newRunningBalanceDetail != null && newRunningBalanceDetail.Any())
                {
                    newRunningBalanceDetail = newRunningBalanceDetail.OrderByDescending(x => x.TransactionDTO).ThenByDescending(x => x.TransactionId).ToList();
                    lstRunningBalanceDetail.AddRange(new List<RunningBalanceDetail>(newRunningBalanceDetail));
                    var store = RunningBalanceDetailStore;
                    store.AddRange(new List<RunningBalanceDetail>(newRunningBalanceDetail));
                    RunningBalanceDetailStore = store;
                }
            }

            ModifyTransaction(lstRunningBalanceDetail);

            childGrid.DataSource = lstRunningBalanceDetail;
            childGrid.DataBind();
        }

        //Right now this is handling here,
        //will do in DB if required
        private void ModifyTransaction(List<RunningBalanceDetail> lstRunningBalanceDetail)
        {
            List<decimal> amoutList = new List<decimal>();
            foreach (var item in lstRunningBalanceDetail.Where(x => x.TransactionType.Equals(TransactionType.Reward.ToString())
                && x.Originator.Equals(InterfacesEnum.Mobility.ToString())))
            {
                amoutList.Add(item.BucketAmount);
            }

            foreach (var item in lstRunningBalanceDetail.Where(x => x.TransactionType.Equals(TransactionType.Void.ToString()) && x.Originator.Equals(InterfacesEnum.Mobility.ToString())))
            {
                ModifyTransactionInitiator(item, amoutList);
            }
        }

        private void ModifyTransactionInitiator(RunningBalanceDetail item, List<decimal> amoutList)
        {
            if (amoutList.Any(x => x == item.BucketAmount * -1))
            {
                item.TransactionInitiator = TransactionType.Reward.ToString();
            }
        }

        private List<RunningBalanceDetail> GetRunningBalanceDetail(DateTime gamingDate, int skip, int top)
        {
            try
            {
                List<RunningBalanceDetail> lstRunningBalanceDetail = new List<RunningBalanceDetail>();

                long playerID = Convert.ToInt64(Session["PlayerId"]);
                int bucketViewID = 0;
                if (!string.IsNullOrEmpty(ddlBucketType.SelectedValue))
                {
                    bucketViewID = Convert.ToInt32(ddlBucketType.SelectedValue);
                }

                DateTime? startDate = null;
                DateTime? endDate = null;

                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    startDate = Convert.ToDateTime(txtStartDate.Text);
                }

                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    endDate = Convert.ToDateTime(txtEndDate.Text);
                }

                RunningBalanceDetailRequest filters = new RunningBalanceDetailRequest()
                {
                    PlayerId = playerID,
                    BucketViewId = (short)bucketViewID,
                    GamingDate = gamingDate,
                    Top = top,
                    Skip = skip,
                    FromDTO = startDate,
                    ToDTO = endDate
                };

                lstRunningBalanceDetail = BucketApiHandler.ApiAccess.GetRunningBalanceDetails(filters);

                TimeZoneInfo localZone = null;
                if (base.Session["TimeZone"] != null)
                {
                    localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
                }

                foreach (var balDetail in lstRunningBalanceDetail)
                {
                    if (localZone != null)
                    {
                        balDetail.TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(balDetail.TransactionDTO.UtcDateTime), localZone);
                    }
                    balDetail.GamingDate = gamingDate;
                }
                return lstRunningBalanceDetail;

            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, GetType().Name, ex.Message);
                return null;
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

        private void CommonMethodsForRunningBalance()
        {
            BindBucketView();
            BindFilterData();
            NetRunningBalanceStore = null;
            RunningBalanceDetailStore = null;
            BindOuterGrid();
        }

        private List<PlayerEarningTransactions> GetPlayerEarningTransactions(int bucketViewId, DateTime gamingDate, int top = 54)
        {
            try
            {
                List<PlayerEarningTransactions> lstPlayerEarningTrans = new List<PlayerEarningTransactions>();
                long playerID = Convert.ToInt64(Session["PlayerId"]);

                PlayerEarningDetailSearchOption filters = new PlayerEarningDetailSearchOption()
                {
                    BucketViewID = bucketViewId,
                    GamingDate = gamingDate,
                    Top = top
                };
                var newPlayerEarningTrans = BucketApiHandler.ApiAccess.GetPlayerEarningTransactionDetails(playerID, filters);

                if (newPlayerEarningTrans != null && newPlayerEarningTrans.Any())
                {
                    newPlayerEarningTrans = newPlayerEarningTrans.OrderByDescending(a => a.TransactionID).ToList();
                    lstPlayerEarningTrans.AddRange(new List<PlayerEarningTransactions>(newPlayerEarningTrans));
                    lstPlayerEarningTrans = lstPlayerEarningTrans.Select(x => { if (string.IsNullOrWhiteSpace(x.Action)) x.Action = "NA"; return x; }).ToList();
                    var store = PlayerEarningTransactionStore;
                    store.AddRange(new List<PlayerEarningTransactions>(newPlayerEarningTrans));
                    PlayerEarningTransactionStore = store;
                }

                return lstPlayerEarningTrans;
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, GetType().Name, ex.Message);
                return null;
            }
        }

        private void BindOuterGrid(int skip = 0, bool skipDataCall = false, int top = 54)
        {
            List<RunningBalance> lstNetRunningBalance = new List<RunningBalance>();
            lstNetRunningBalance = NetRunningBalanceStore;
            if (skip != 0 || !NetRunningBalanceStore.Any())
            {
                var newRunningBalances = GetNetRunningBalance(skip, top);
                if (newRunningBalances != null && newRunningBalances.Any())
                {
                    lstNetRunningBalance.AddRange(new List<RunningBalance>(newRunningBalances));
                    NetRunningBalanceStore = lstNetRunningBalance;
                }
            }
            SetPrecision();
            gvNetRunningBalance.DataSource = lstNetRunningBalance;
            gvNetRunningBalance.DataBind();
        }

        private void SetPrecision()
        {
            var runningBalance = NetRunningBalanceStore != null && NetRunningBalanceStore.Any() ? NetRunningBalanceStore.FirstOrDefault() : null;

            SelectedBucketPrecision = runningBalance != null ? runningBalance.DataPrecision : (Int16)0;
            TierPointsBucketPrecision = TierPointBucket?.DataPrecision ?? 0;
        }

        private List<RunningBalance> GetNetRunningBalance(int skip, int top)
        {
            try
            {
                List<RunningBalance> lstNetRunningBalance = new List<RunningBalance>();
                long playerID = Convert.ToInt64(Session["PlayerId"]);
                int bucketViewID = 0;
                if (!string.IsNullOrEmpty(ddlBucketType.SelectedValue))
                {
                    bucketViewID = Convert.ToInt32(ddlBucketType.SelectedValue);
                    SelectedBucketViewId = bucketViewID;
                }

                DateTime? startDate = null;
                DateTime? endDate = null;

                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    startDate = Convert.ToDateTime(txtStartDate.Text);
                }

                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    endDate = Convert.ToDateTime(txtEndDate.Text);
                }

                RunningBalanceRequest filters = new RunningBalanceRequest()
                {
                    BucketViewId = (short)bucketViewID,
                    PlayerId = playerID,
                    FromDTO = startDate,
                    ToDTO = endDate,
                    Skip = skip,
                    Top = top
                };
                lstNetRunningBalance = BucketApiHandler.ApiAccess.GetNetRunningBalance(filters);
                return lstNetRunningBalance;
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return null;
            }
        }

        private void BindFilterData()
        {
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
        }

        private void BindBucketView()
        {
            try
            {
                var allBucketViews = BucketApiHandler.ApiAccess.GetAllBucketViews();
                if (TierPointBucket == null)
                {
                    var tierPointBucketViewInfo = allBucketViews?.Where(x => x.XmlName == AppConstants.SeededBucket_TierPoints).FirstOrDefault();
                    int bucketId = tierPointBucketViewInfo?.BucketInfo?.Where(x => x.IsPrimaryBucket).FirstOrDefault()?.Id ?? 0;
                    var bucketCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                    TierPointBucket = bucketCollection?.FirstOrDefault(x => x.ID == bucketId);
                }

                List<BucketViewInfo> extendedBucketViewList = allBucketViews
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.ToList();

                if (extendedBucketViewList != null && extendedBucketViewList.Any())
                {
                    extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);
                    extendedBucketViewList = ValidateBucketViews(extendedBucketViewList);

                    ddlBucketType.DataSource = extendedBucketViewList?.OrderBy(l => l.DisplayName);
                    ddlBucketType.DataTextField = "DisplayName";
                    ddlBucketType.DataValueField = "Id";
                    ddlBucketType.DataBind();
                    BucketViewCollection = extendedBucketViewList;
                }

                if (Request.QueryString["bvId"] != null
                  && int.TryParse(Request.QueryString["bvId"], out int bucketViewId)
                  && extendedBucketViewList.Any(ex => ex.Id.Equals(bucketViewId)))
                {
                    if (extendedBucketViewList.Any(ex => ex.Id.Equals(bucketViewId)))
                    {
                        ddlBucketType.SelectedValue = bucketViewId.ToString();
                    }
                }

            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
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
            if (dsRatings == null || dsRatings.Tables[0].Rows.Count <= 0)
            {
                dvRatingView.Visible = false;
            }
            else
            {
                WebAppPageHelper.ModifyRatingDataUsingGroupPermissionColumnWise(dsRatings, (GroupPermissionInfo)Session["GROUPPERMISSIONS"]);

                dvRatingView.Visible = true;
                dvRatingView.DataSource = dsRatings;
                dvRatingView.DataBind();
            }
        }

        private void BindAdjustmentDetails()
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowAdjustmentDetailsModal();", true);
        }

        private TimeSpan GetUtcOffSet()
        {
            return (Session["TimeOffset"] != null) ? TimeSpan.Parse(Session["TimeOffset"].ToString()) : new TimeSpan();
        }

        private string GetCommaFormattedValue(string value)
        {
            decimal decimalValue = Convert.ToDecimal(value);
            string formattedDecimalValue = string.Format("{0:#,##0.##}", decimalValue);
            return formattedDecimalValue;
        }

        private string GetSubstringValue(string formattedDecimalValueStr)
        {
            string bucketNetChange = formattedDecimalValueStr.Length > 18 ? formattedDecimalValueStr.Substring(0, 15) + "..." : formattedDecimalValueStr;
            return bucketNetChange;
        }

        private string GetCurrencyBucket(string hiddenCurrencyValue)
        {
            string currencyBucket = !string.IsNullOrEmpty(hiddenCurrencyValue) ? hiddenCurrencyValue : string.Empty;
            return currencyBucket;
        }

        #endregion

    }
}
