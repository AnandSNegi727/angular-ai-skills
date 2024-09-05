using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Outlet;
using Ati.Buckets.Models.SearchOptions;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Utility;
using BUSINESS.Utitlity;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using EBBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using TransactionType = Entity.Enums.TransactionType;
using OutletStatusEnum = ATI.Loyalty.Common.Shared.BucketApiEnums.OutletStatus;
using ATI.Loyalty.WebApp.Common;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Shared.Utilities;
using System.Web.Services;
using System.Web;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageCompAccounting : BasePage
    {
        #region Constant member

        private const string DCOMP = "(Dcomp)";
        private const string COMP = "(Comp)";

        #endregion

        /// <summary>
        /// The override type
        /// </summary>
        private Rewards.Data.UC_X_OverrideType _overrideType
        {
            get => (Rewards.Data.UC_X_OverrideType)ViewState["overrideType"];
            set => ViewState["overrideType"] = value;
        }

        private long SessionUserId => Convert.ToInt64(Session["LoginUserId"]);

        private List<Outlet> Outlets
        {
            get => (ViewState["outlets"] != null) ? (List<Outlet>)ViewState["outlets"] : null;
            set => ViewState["outlets"] = value;
        }

        private List<CompItem> CompItems
        {
            get => (ViewState["compItems"] != null) ? (List<CompItem>)ViewState["compItems"] : null;
            set => ViewState["compItems"] = value;
        }

        private List<EBBucketViewInfo> BucketViewCollection
        {
            get => (ViewState["BucketsViews"] != null)
                    ? (List<EBBucketViewInfo>)ViewState["BucketsViews"]
                    : null;
            set => ViewState["BucketsViews"] = value;
        }

        private List<BucketInfo> BucketInfoCollection
        {
            get => (List<BucketInfo>)ViewState["BucketInfo"];
            set => ViewState["BucketInfo"] = value;
        }
        private bool _isNumericBucket
        {
            get
            {
                return (ViewState["isNumericBucket"] != null) ? (bool)ViewState["isNumericBucket"] : false;
            }
            set
            {
                ViewState["isNumericBucket"] = value;
            }
        }
        private decimal _numericBucketCoversionRate
        {
            get
            {
                return (ViewState["numericBucketCoversionRate"] != null) ? (decimal)ViewState["numericBucketCoversionRate"] : 1;
            }
            set
            {
                ViewState["numericBucketCoversionRate"] = value;
            }
        }
        private string _numericBucketCurrencySymbol
        {
            get
            {
                return (ViewState["numericBucketCurrencySymbol"] != null) ? (string)ViewState["numericBucketCurrencySymbol"] : string.Empty;
            }
            set
            {
                ViewState["numericBucketCurrencySymbol"] = value;
            }
        }

        private GroupPermissionInfo _objGroupPermission;

        private long PropertyId => Convert.ToInt64(Session["DefaultProp"]);

        private bool IsDiscCompBucket;

        IExclusionManager _exclusionManager;
        SessionInfo objSessionInfo;

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
  
            if (this.ValidatePageOnInitialization("MANAGECOMPACCTG", "Manage Comp Accounting", ref objSessionInfo, ref _objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    BindProperties();
                    BindOutlet();
                    BindComps();
                    BindStatus();
                    //BindVoidReason();

                    if (BucketInfoCollection == null)
                    {
                        BucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                    }
                    BindBucket();
                    Session["CompTransactions"] = null;
                    BindGrid();
                }
                lblSearchError.Text = "";
                IsDiscCompBucket = IsDCompBucket();
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        protected void TxtPlayerId_OnTextChanged(object seder, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPlayerId.Text))
            {
                string uvPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtPlayerId.Text.Trim(), out string externalPlayerID);
                txtPlayerId.Text = Utitlity.StringModifier.DisplayPlayerID(uvPlayerID, externalPlayerID);
            }
        }

        /// <summary>
        /// Handles the OnClick event of the btnSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSearch_OnClick(object sender, EventArgs e)
        {
            SearchCompTransactions();
        }

        protected void CompTransactionsGrid_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            compTransactionsGrid.SelectedIndex = -1;
            if (compTransactionsGrid.PageIndex + 1 == compTransactionsGrid.PageCount)
            {
                skip = compTransactionsGrid.PageSize * compTransactionsGrid.PageCount * ((compTransactionsGrid.PageIndex + 1) / compTransactionsGrid.PageCount);
            }
            if (skip == 0)
            {
                BindGrid(false, skip, true);
            }
            else
            {
                BindGrid(false, skip, false);
            }
        }

        protected void CompTransactionsGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            compTransactionsGrid.PageIndex = e.NewPageIndex;
            btnVoidComp.Enabled = false;
            btnRedeemComp.Enabled = false;
        }

        protected void OnSelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in compTransactionsGrid.Rows)
            {
                if (row.RowIndex == compTransactionsGrid.SelectedIndex)
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                    row.ToolTip = string.Empty;
                }
                else if (row.RowIndex % 2 != 0)
                {
                    row.BackColor = ColorTranslator.FromHtml("#D3D3D3");
                }
                else if (row.RowIndex % 2 == 0)
                {
                    row.BackColor = ColorTranslator.FromHtml("#ffffff");
                }
            }
        }

        protected void CompTransactionsGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(compTransactionsGrid, "Select$" + e.Row.RowIndex);
                EnableReedmAndVoidComp(e.Row);
                SetGridCompValueColumn(e);

            }
        }

        protected void DdlBucket_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            Session["CompTransactions"] = null;
            BindGrid(false);
        }

        /// <summary>
        /// Handles the OnClick event of the btnClear control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClear_OnClick(object sender, EventArgs e)
        {
            ResetAllFilters();
        }

        /// <summary>
        /// Handles the OnClick event of the btnRedeemComp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRedeemComp_OnClick(object sender, EventArgs e)
        {
            LinkButton linkButton = (LinkButton)sender;
            GridViewRow viewRow = (GridViewRow)linkButton.NamingContainer;
            lblRedeemError.Text = string.Empty;
            if (viewRow != null)
            {
                Session["RedeemedAmount"] = null;
                string currencySymbol = (viewRow.FindControl("gvHdnCurrencySymbol") as HiddenField).Value;
                string compItem = ((viewRow.FindControl("gvHdnCompItem") as HiddenField).Value).ToString();
                string universalPlayerId = ((viewRow.FindControl("gvHdnUniversalPlayerId") as HiddenField).Value).ToString();
                int dataPrecision = Convert.ToInt32((viewRow.FindControl("gvHdnDataPrecision") as HiddenField).Value);
                decimal issuedAmount = Math.Abs(Convert.ToDecimal((viewRow.FindControl("gvHdnIssuedAmount") as HiddenField).Value));

                string compValue = (viewRow.FindControl("gvLblCompValue") as Label).Text;
                var interfaceName = (viewRow.FindControl("gvHdnInterfaceName") as HiddenField).Value;

                hdnTransactionID.Value = (viewRow.FindControl("gvHdnTransactionID") as HiddenField).Value;
                hdnRedeemCompItem.Value = compItem;
                lblRedeemCompItem.Text = string.Format(Localize("MSG_REDEEM_DESCRIPTION"), compItem, universalPlayerId);
                txtrCompValue.Text = CurrencyHelper.GetFormattedAmount(currencySymbol, issuedAmount, dataPrecision);
                txtAmounttoRedeem.Text = CurrencyHelper.GetFormattedAmount(currencySymbol, issuedAmount, dataPrecision);
                hdnCurSymbol.Value = currencySymbol;
                hdnRedeemDataPrecision.Value = dataPrecision.ToString();
                hdnCompValue.Value = issuedAmount.ToString();
                hdnRedeemPlayerId.Value = (viewRow.FindControl("gvHdnPlayerID") as HiddenField).Value;
                hdnRedeemTransactionId.Value = (viewRow.FindControl("gvHdnTransactionID") as HiddenField).Value;
                hdnRedeemUnvPlayerId.Value = universalPlayerId;
                hdnInterfaceName.Value = interfaceName;
                if (_isNumericBucket && !string.IsNullOrWhiteSpace(compValue) && compValue != Localize("NotApplicableText"))
                {
                    hdnRedeemNumericCurrency.Value = _numericBucketCurrencySymbol;
                    hdnRedeemCoversionRate.Value = Convert.ToString(_numericBucketCoversionRate);
                    lblActualIssueCompValue.Visible = lblActualAmountToRedeem.Visible = true;
                    lblActualIssueCompValue.Text = lblActualAmountToRedeem.Text = compValue;
                }
                else
                {
                    lblActualIssueCompValue.Visible = lblActualAmountToRedeem.Visible = false;
                    lblActualIssueCompValue.Text = lblActualAmountToRedeem.Text = string.Empty;
                }

                //Player Status Check                
                if (ValidatePlayerStatus(Convert.ToInt64(hdnRedeemPlayerId.Value), universalPlayerId, IsDiscCompBucket ? Restrictions.RedeemDiscretionaryComp : Restrictions.RedeemComp))
                    return;

                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowCompModalPopup('redeem', '" + (IsDiscCompBucket ? Localize("REDEEM_DCOMP_HEADER") : Localize("REDEEM_COMP_HEADER")) + "');", true);
                pnlManageCompRedeemModalPopup.Update();
            }
        }

        /// <summary>
        /// Handles the OnClick event of the btnVoidComp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnVoidComp_OnClick(object sender, EventArgs e)
        {
            lblVoidError.Text = string.Empty;
            LinkButton linkButton = (LinkButton)sender;
            GridViewRow viewRow = (GridViewRow)linkButton.NamingContainer;
            if (viewRow != null)
            {
                EnableFunctionAuthControls(OverRideType.VoidBucketBalance);
                string compItem = ((viewRow.FindControl("gvHdnCompItem") as HiddenField).Value).ToString();
                string transactionStatus = (viewRow.FindControl("gvLblCompStatus") as Label).Text;
                string universalPlayerId = ((viewRow.FindControl("gvHdnUniversalPlayerId") as HiddenField).Value).ToString();
                string interfaceName = (viewRow.FindControl("gvHdnInterfaceName") as HiddenField).Value;
                int dataPrecision = Convert.ToInt32((viewRow.FindControl("gvHdnDataPrecision") as HiddenField).Value);
                string compValue = (transactionStatus.Equals("Issue")) ? viewRow.Cells[11].Text : viewRow.Cells[12].Text;
                if (_isNumericBucket && interfaceName != null && interfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(),
                                                InterfacesEnum.LoyaltyLite.GetDescription(),
                                                InterfacesEnum.MassImport.GetDescription()))
                {
                    decimal actualCompValue = Convert.ToDecimal(compValue) * _numericBucketCoversionRate;
                    compValue = CurrencyHelper.GetFormattedAmount(_numericBucketCurrencySymbol, actualCompValue, dataPrecision);
                }

                string voidDescription = string.Format(Localize("MSG_VOID_DESCRIPTION"), compItem, compValue, viewRow.Cells[7].Text, viewRow.Cells[6].Text);
                lblCompDesc.Text = voidDescription;
                hdnVoidCompStatus.Value = transactionStatus;
                hdnVoidPlayerID.Value = (viewRow.FindControl("gvHdnPlayerID") as HiddenField).Value;
                hdnVoidTransactionId.Value = (viewRow.FindControl("gvHdnTransactionID") as HiddenField).Value;
                hdnVoidIssuedAmount.Value = (viewRow.FindControl("gvHdnIssuedAmount") as HiddenField).Value;
                hdnVoidRedeemAmount.Value = (viewRow.FindControl("gvHdnRedeemAmount") as HiddenField).Value;
                //Player Status Check
                if (ValidatePlayerStatus(Convert.ToInt64(hdnVoidPlayerID.Value), universalPlayerId, Restrictions.VoidBucketTransaction))
                    return;

                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowCompModalPopup('void', '" + (IsDiscCompBucket ? Localize("VOID_DCOMP_HEADER") : Localize("VOID_COMP_HEADER")) + "');", true);
                pnlVoidCompModalPopup.Update();
            }
        }

        protected void btnRedeemOK_Click(object sender, EventArgs e)
        {
            try
            {
                long.TryParse(hdnRedeemPlayerId.Value, out long playerId);
                long.TryParse(hdnRedeemTransactionId.Value, out long transactionId);
                List<int> bucketViewId = new List<int>();
                bucketViewId.Add(Convert.ToInt32(ddlBucket.SelectedValue));

                if (IsValidRedeemComp(playerId))
                {                    
                    decimal.TryParse(hdnCompValue.Value, out decimal totalCompValue);
                    decimal amountToRedeem = 0;
                    if (!string.IsNullOrEmpty(hdnCurSymbol.Value)
                        && txtAmounttoRedeem.Text.Contains(hdnCurSymbol.Value))
                    {
                        decimal.TryParse(txtAmounttoRedeem.Text.Replace(hdnCurSymbol.Value, string.Empty), out amountToRedeem);
                    }
                    else
                    {
                        decimal.TryParse(txtAmounttoRedeem.Text, out amountToRedeem);
                    }
                    var remainingCompValue = (totalCompValue - amountToRedeem);

                    var redeem = new CompIssueReversal()
                    {
                        Amount = remainingCompValue,
                        BucketViewId = bucketViewId.FirstOrDefault(),
                        DefaultPropertyId = PropertyId,
                        InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                        OverrideTypeId = null,
                        ParentTransactionId = transactionId,
                        PlayerId = playerId,
                        UserId = SessionUserId,
                        TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem
                    };

                    (bool isSuccess, string apiMessage) = BucketApiHandler.ApiAccess.RedeemComp(redeem);
                    if (isSuccess)
                    {
                        string redeemAmount = Session["RedeemedAmount"] != null ? Convert.ToString(Session["RedeemedAmount"]) : lblActualAmountToRedeem.Text;
                        string message = string.Format(IsDiscCompBucket ? Localize("DCOMP_REDEEM_MSG") : Localize("COMP_REDEEM_MSG"), hdnRedeemCompItem.Value, (_isNumericBucket && !string.IsNullOrEmpty(lblActualIssueCompValue.Text) ? redeemAmount : txtAmounttoRedeem.Text), hdnRedeemUnvPlayerId.Value);
                        ShowAlert(message, isSuccess);
                    }
                    else
                    {
                        lblRedeemError.Text = apiMessage;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                lblRedeemError.Text = Localize("MSG_REDEEM_ERROR");
            }
        }

        /// <summary>
        /// Handles the OnClick event of the btnVoidOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnVoidOK_OnClick(object sender, EventArgs e)
        {
            try
            {
                lblVoidError.Text = string.Empty;
                long.TryParse(hdnVoidPlayerID.Value, out long playerId);
                long.TryParse(hdnVoidTransactionId.Value, out long transactionId);
                decimal.TryParse(hdnVoidIssuedAmount.Value, out decimal issuedAmount);
                decimal.TryParse(hdnVoidRedeemAmount.Value, out decimal redeemAmount);
                int.TryParse(ddlBucket.SelectedValue, out int bucketViewId);
                decimal compValue = (hdnVoidCompStatus.Value.Equals("Issue")) ? issuedAmount : redeemAmount;
                long.TryParse(ddlReason.SelectedValue, out long reasonId);

                if (IsValidVoidComp(out bool isFunctionAuthEnabled))
                {                    
                    var voidcomp = new CompIssueReversal()
                    {
                        Amount = (Math.Abs(compValue) > 0) ? (int?)null : 0,
                        BucketViewId = bucketViewId,
                        DefaultPropertyId = PropertyId,
                        InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                        OverrideTypeId = (long)OverRideType.VoidBucketBalance,
                        ParentTransactionId = transactionId,
                        PlayerId = playerId,
                        UserId = SessionUserId,
                        ReasonId = reasonId == 0 ? (long?)null : reasonId,
                        Comments = TxtAuthComment.Text.Trim(),
                        TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem
                    };
                    List<CompIssueReversal> voidRequest = new List<CompIssueReversal>();
                    voidRequest.Add(voidcomp);
                    (bool isSuccess, string message, long transacId) = BucketApiHandler.ApiAccess.VoidComp(playerId, voidRequest);
                    if (isSuccess)
                    {
                        ShowAlert(IsDiscCompBucket ? Localize("MSG_DCOMP_VOID_SUCCESS") : Localize("MSG_COMP_VOID_SUCCESS"), isSuccess, true);
                    }
                    else
                    {
                        lblVoidError.Text = message;
                        btnVoidOK.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnVoidOK_Click", this.GetType().Name, ex.Message);
                lblVoidError.Text = Localize("MSG_VOID_ERROR");
                btnVoidOK.Enabled = true;
            }
        }

        protected void btnStatusOk_OnClick(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "$('#alertModalPopup').modal('hide');", true);
            SearchCompTransactions();
            updTransactions.Update();
        }

        #region Private methods

        /// <summary>
        /// Binds the void reason.
        /// </summary>
        public void BindVoidReason()
        {
            CompManager objCompManager = new CompManager();

            ddlReason.DataSource = objCompManager.GetVoidReason();
            ddlReason.DataTextField = "VoidReason";
            ddlReason.DataValueField = "ID";
            ddlReason.DataBind();
        }

        /// <summary>
        /// Binds the grid.
        /// </summary>
        /// <param name="manageCompAccountingEntity">The manage comp accounting entity.</param>
        private void BindGrid(bool isPageLoad = false, int skip = 0, bool skipDataCall = false)
        {
            try
            {
                List<CompAccountingTransaction> accountingTransactions = new List<CompAccountingTransaction>();
                if (!isPageLoad)
                {
                    if (!skipDataCall)
                    {
                        accountingTransactions = GetCompTransactions(skip);
                    }
                }
                TimeZoneInfo localZone = null;
                if (base.Session["TimeZone"] != null)
                {
                    localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
                }

                List<ManageCompAccountingModel> compTransactions = accountingTransactions.Select(r => new ManageCompAccountingModel()
                {
                    CurrencySymbol = r.CurrencySymbol,
                    DataPrecision = r.DataPrecision,
                    IssuedAmount = Math.Abs(r.IssuedAmount),
                    FormatedIssuedAmount = CurrencyHelper.GetFormattedAmountWOScaling(r.CurrencySymbol, Math.Abs(r.IssuedAmount), r.DataPrecision),
                    IssuedBy = r.IssuedBy,
                    IssuedDate = r.IssuedDate,
                    OutletName = r.OutletName,
                    PlayerFullName = $"{r.FirstName} {r.LastName}",
                    PlayerId = r.PlayerId,
                    RedeemAmount = Math.Abs(r.RedeemAmount),
                    FormatedRedeemAmount = CurrencyHelper.GetFormattedAmountWOScaling(r.CurrencySymbol, Math.Abs(r.RedeemAmount), r.DataPrecision),
                    PropertyName = r.PropertyName,
                    RedeemDate = r.RedeemDate,
                    Status = r.Status,
                    TransactionDate = r.TransactionDate,
                    TransactionId = r.TransactionId,
                    UniversalPlayerId = r.UniversalPlayerId,
                    CompName = r.CompName,
                    TransactionLocalDate = GetDate(localZone, r.TransactionDate),
                    IssuedLocalDate = GetDate(localZone, r.IssuedDate),
                    RedeemLocalDate = r.RedeemDate.HasValue ? GetDate(localZone, r.RedeemDate.Value) : null,
                    Bucket = ddlBucket.SelectedItem.Text.Replace(DCOMP, string.Empty).Replace(COMP, string.Empty),
                    InterfaceName = r.InterfaceName
                }).ToList();

                if (Session["CompTransactions"] != null)
                {
                    compTransactions.AddRange((List<ManageCompAccountingModel>)Session["CompTransactions"]);
                }

                Session["CompTransactions"] = compTransactions;
                compTransactionsGrid.DataSource = compTransactions;
                compTransactionsGrid.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGrid", "ManageCompAccounting", ex.Message);
            }
        }

        private string GetDate(TimeZoneInfo localZone, DateTimeOffset dateTime)
        {
            DateTime date;
            if (localZone != null && dateTime != null)
            {
                date = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(dateTime.UtcDateTime), localZone);
            }
            else
            {
                date = dateTime.UtcDateTime.ToLocalTime();
            }
            return date.ToShortDateString();
        }

        /// <summary>
        /// Binds the status.
        /// </summary>
        private void BindStatus()
        {
            lstStatus.Items.Clear();
            try
            {
                List<Status> lstStatusCollection = new List<Status>();
                lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Redeem.ToString(), StatusValue = "1" });
                lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Issue.ToString(), StatusValue = "2" });
                lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Void.ToString(), StatusValue = "3" });
                lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Expired.ToString(), StatusValue = "4" });

                lstStatusCollection.OrderBy(x => x.StatusDescription).ToList();

                lstStatus.DataSource = lstStatusCollection;
                lstStatus.DataTextField = "StatusDescription";
                lstStatus.DataValueField = "StatusValue";
                lstStatus.DataBind();

                foreach (ListItem item in lstStatus.Items)
                {
                    item.Selected = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindStatus", "ManageCompAccounting", ex.Message);
            }
        }

        /// <summary>
        /// Binds the Bucket.
        /// </summary>
        private void BindBucket()
        {
            ddlBucket.Items.Clear();
            try
            {
                if (BucketViewCollection == null)
                {
                    var bucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                      ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                      !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                      !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture))?.ToList();

                    if (bucketViewCollection != null)
                    {
                        bucketViewCollection = ValidateBucketViews(bucketViewCollection);

                        BucketViewCollection = bucketViewCollection;                      
                    }
                }

                List<LookupInfo> list = new List<LookupInfo>();
                if (BucketViewCollection != null)
                {
                    BucketViewCollection.ForEach(item =>
                    {
                        int selectedBucketViewId = Convert.ToInt32(item.Id);
                        bool isDCompBucket = BucketInfoCollection.Any(x => x.IsPointInTime && x.BucketViewInfos?.Any(y => y.BucketViewId == selectedBucketViewId) == true);
                        LookupInfo bucket = new LookupInfo
                        {
                            Active = item.IsActive,
                            DisplayName = item.DisplayName,
                            Name = isDCompBucket ? $"{item.DisplayName} {DCOMP}" : $"{item.DisplayName} {COMP}",
                            ID = item.Id
                        };
                        list.Add(bucket);
                    });

                    if (list != null)
                    {
                        ddlBucket.DataSource = list.OrderBy(l => l.Name);
                        ddlBucket.DataTextField = "Name";
                        ddlBucket.DataValueField = "ID";
                        ddlBucket.DataBind();
                        ddlBucket.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindStatus", "ManageCompAccounting", ex.Message);
            }
        }

        private List<EBBucketViewInfo> ValidateBucketViews(List<EBBucketViewInfo> bucketViewsList)
        {
            // Get all consolidatedbucketviews
            // Get all Defaultbucketviews who not part of any consolidated bucket view
            List<EBBucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<BucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus

            Dictionary<int, bool> dictBucketViewIsCompMapping = new Dictionary<int, bool>();

            Dictionary<int, bool> bucketRedeemAtEGM = new Dictionary<int, bool>();

            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
                if (!dictBucketViewIsCompMapping.ContainsKey(bkt.ID) && !bkt.IsCompBucket)
                {
                    dictBucketViewIsCompMapping.Add(bkt.ID, false);
                }
                if (!bucketRedeemAtEGM.ContainsKey(bkt.ID) && bkt.IsRedeemableAtEGM)
                {
                    bucketRedeemAtEGM.Add(bkt.ID, true);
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

            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            defaultbucketviews = defaultbucketviews.Where(x => x.IsActive && x.BucketInfo.Any(bkt => !dictBucketViewIsCompMapping.ContainsKey(bkt.Id) && !bucketRedeemAtEGM.ContainsKey(bkt.Id))).ToList();

            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsBucketValid(BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            var bucketStatuses = new[] { BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        /// <summary>
        /// Binds the comps.
        /// </summary>
        private void BindComps()
        {
            ddlComp.Items.Clear();
            try
            {
                if (CompItems == null)
                {
                    CompItems = ApiHelper.RestApiAccess.GetCompItems()?.Where(c => c.Active).ToList();
                }
                if (CompItems != null)
                {
                    ddlComp.DataSource = CompItems.OrderBy(comp => comp.Name);
                    ddlComp.DataTextField = "Name";
                    ddlComp.DataValueField = "ID";
                    ddlComp.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindComps", "ManageCompAccounting", ex.Message);
            }
            ddlComp.Items.Insert(0, new ListItem { Text = "All Comps", Value = "0" });
        }

        /// <summary>
        /// Binds the outlet.
        /// </summary>
        private void BindOutlet()
        {
            ddlOutlet.Items.Clear();
            try
            {
                if (Outlets == null)
                {
                    Outlets = BucketApiHandler.ApiAccess.GetOutletsByFilter(new Ati.Buckets.Models.Messages.Request.GetOutletByFiltersRequestMessage() { Status = (char?)OutletStatusEnum.Active });                    
                }
                if (Outlets != null)
                {
                    ddlOutlet.DataSource = Outlets.OrderBy(o => o.Name);
                    ddlOutlet.DataTextField = "Name";
                    ddlOutlet.DataValueField = "ID";
                    ddlOutlet.DataBind();
                }
                ddlOutlet.Items.Insert(0, (new ListItem { Text = "All Outlets", Value = "0" }));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindOutlet", "ManageCompAccounting", ex.Message);
            }
        }

        /// <summary>
        /// Binds the properties.
        /// </summary>
        private void BindProperties()
        {
            lstProperty.Items.Clear();
            try
            {
                ConfigurationPropertyManager objConfigurationPropertyManager = new ConfigurationPropertyManager();
                StringBuilder sbPropertyList = (StringBuilder)Session["LoginProperties"];
                DataSet dsProperty = new DataSet();
                dsProperty = objConfigurationPropertyManager.getConfigurationProperty(sbPropertyList.ToString(), false);
                if (dsProperty.Tables[0].Rows.Count > 0)
                {
                    DataView dv = dsProperty.Tables[0].DefaultView;
                    dv.Sort = "PropertyDesc";
                    foreach (DataRowView row in dv)
                    {
                        ListItem lsitem = new ListItem
                        {
                            Text = row["PropertyName"].ToString(),
                            Value = row["PropertyID"].ToString()
                        };
                        lstProperty.Items.Add(lsitem);
                        dv.Sort = "PropertyName";
                    }

                    foreach (ListItem item in lstProperty.Items)
                    {
                        item.Selected = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindProperties", "ManageCompAccounting", ex.Message);
            }
        }

        /// <summary>
        /// Validations this instance.
        /// </summary>
        /// <returns></returns>
        public bool Validation()
        {
            if (ddlBucket.SelectedIndex == -1)
            {
                lblSearchError.Text = "Please select bucket";
                return false;
            }

            if (!string.IsNullOrEmpty(txtPlayerId.Text)
                && (txtPlayerId.Text.Length > 12 || txtPlayerId.Text.Length < 11))
            {
                lblSearchError.Text = Localize("MSG_INVALID_PLAYER");
                return false;
            }

            if (!string.IsNullOrEmpty(txtFirstName.Text) && txtFirstName.Text.Length > 50)
            {
                lblSearchError.Text = Localize("MSG_INVALID_FIRST_NAME");
                return false;
            }

            if (!string.IsNullOrEmpty(txtLastName.Text) && txtLastName.Text.Length > 50)
            {
                lblSearchError.Text = Localize("MSG_INVALID_LAST_NAME");
                return false;
            }

            if (!string.IsNullOrEmpty(txtIssuedBy.Text) && txtIssuedBy.Text.Length > 50)
            {
                lblSearchError.Text = Localize("MSG_INVALID_ISSUED_BY");
                return false;
            }

            if (!string.IsNullOrEmpty(txtIssuedAmount.Text)
                && IsValidDecimal(txtIssuedAmount.Text, "Issued Amount"))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(txtRedeemAmount.Text)
               && IsValidDecimal(txtRedeemAmount.Text, "Redeemed Amount"))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(txtIssuedDate.Text)
                && IsValidDateTime(txtIssuedDate, "Issued Date"))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(txtRedeemedDate.Text)
                && IsValidDateTime(txtRedeemedDate, "Redeemed Date"))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(txtTransactionDate.Text)
                && IsValidDateTime(txtTransactionDate, "Transaction Date"))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Determines whether [is valid decimal] [the specified text box].
        /// </summary>
        /// <param name="textBox">The text box.</param>
        /// <param name="msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is valid decimal] [the specified text box]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidDecimal(string textBox, string msg)
        {
            if (!Decimal.TryParse(textBox.Trim(), out decimal value))
            {
                lblSearchError.Text = "Value in " + msg + " is Invalid";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Determines whether [is valid date time] [the specified text box].
        /// </summary>
        /// <param name="textBox">The text box.</param>
        /// <param name="msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is valid date time] [the specified text box]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidDateTime(TextBox textBox, string msg)
        {
            if (!DateTime.TryParse(textBox.Text.Trim(), out DateTime value))
            {
                lblSearchError.Text = "Value in " + msg + " is Invalid";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Resets all filters.
        /// </summary>
        public void ResetAllFilters()
        {
            txtIssuedBy.Text = string.Empty;
            txtPlayerId.Text = string.Empty;
            txtIssuedDate.Text = string.Empty;
            txtFirstName.Text = string.Empty;
            txtIssuedAmount.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtRedeemedDate.Text = string.Empty;
            txtRedeemAmount.Text = string.Empty;
            txtTransactionDate.Text = string.Empty;
            ddlOutlet.SelectedIndex = 0;
            ddlComp.SelectedIndex = 0;
            ddlBucket.SelectedIndex = 0;
            BindProperties();
            BindStatus();
        }

        private void SearchCompTransactions()
        {
            btnVoidComp.Visible = false;
            btnRedeemComp.Visible = false;
            if (Validation())
            {
                Session["CompTransactions"] = null;
                BindGrid();
            }
        }

        /// <summary>
        /// Enables the reedm COM.
        /// </summary>
        private void EnableReedmAndVoidComp(GridViewRow row)
        {
            try
            {
                string transType = (row.FindControl("gvLblCompStatus") as Label).Text;
                LinkButton linkRedeem = (row.FindControl("lnkRedeem") as LinkButton);
                LinkButton linkVoid = (row.FindControl("lnkVoid") as LinkButton);
                linkRedeem.Visible = false;
                linkVoid.Visible = false;
                linkRedeem.AddCssClass("disabled");
                linkVoid.AddCssClass("disabled");

                int.TryParse(ddlBucket.SelectedValue, out int bucketViewId);
                bool isValidIssuedDate = DateTimeOffset.TryParse((row.FindControl("gvHdnIssuedDate") as HiddenField).Value, out DateTimeOffset compIssuedDate);
                if (_objGroupPermission != null)
                {
                    if (transType.Trim().Equals("Issue"))
                    {
                        if (_objGroupPermission.REDEEMCOMP && IsValidRedeemption(bucketViewId)
                            && isValidIssuedDate && DateTimeOffset.Now > compIssuedDate)
                        {
                            linkRedeem.Visible = true;
                            linkRedeem.RemoveCssClass("disabled");
                        }
                        EnableDisableVoidLink(linkVoid);
                    }
                    else if (transType.Trim().Equals("Redeem"))
                    {
                        EnableDisableVoidLink(linkVoid);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("EnableReedmAndVoidCom", this.GetType().Name, ex.Message);
            }
        }

        private void SetGridCompValueColumn(GridViewRowEventArgs e)
        {
            Label lblCompValue = e.Row.FindControl("gvLblCompValue") as Label;
            var item = (ManageCompAccountingModel)e.Row.DataItem;
            if (lblCompValue != null && item != null)
            {
                decimal compValue;
                string formattedValue;
                bool isConversionRequired = item.InterfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(),
                                                   InterfacesEnum.LoyaltyLite.GetDescription(),
                                                   InterfacesEnum.MassImport.GetDescription());
                if (_isNumericBucket && isConversionRequired)
                {
                    compValue = Convert.ToDecimal(((item.Status.Equals("Issue", StringComparison.InvariantCultureIgnoreCase) || item.RedeemAmount == 0) ? item.IssuedAmount : item.RedeemAmount) * _numericBucketCoversionRate);
                    formattedValue = CurrencyHelper.GetFormattedAmount(_numericBucketCurrencySymbol ?? string.Empty, compValue, item.DataPrecision);
                }
                else if (_isNumericBucket)
                {
                    formattedValue = Localize("NotApplicableText");
                }
                else  //Money Bucket
                {
                    compValue = (item.Status.Equals("Issue", StringComparison.InvariantCultureIgnoreCase) || item.RedeemAmount == 0) ? item.IssuedAmount : item.RedeemAmount;
                    formattedValue = CurrencyHelper.GetFormattedAmount(item.CurrencySymbol ?? string.Empty, compValue, item.DataPrecision);
                }
                lblCompValue.Text = lblCompValue.ToolTip = formattedValue;
            }
        }

        /// <summary>
        /// Gets the type of the comp.
        /// </summary>
        public void GetCompType()
        {
            long type = 0;

            string compType = Convert.ToString(Session["CompType"]);
            if ((compType == "D") || (compType == "C"))
            {
                type = (long)OverRideType.VoidBucketBalance;
            }

            List<UC_X_OverrideType> overrideTypeList = (new OverrideDAL()).GetUC_X_OverrideTypeList(type);
            _overrideType = overrideTypeList != null && overrideTypeList.Count > 0 ?
                                overrideTypeList[0] :
                                new UC_X_OverrideType()
                                {
                                    ShowComment = true,
                                    ShowPassword = true,
                                    ShowReason = true,
                                    RequireComment = true,
                                    RequirePassword = true,
                                    RequireReason = true
                                };
        }

        private List<CompAccountingTransaction> GetCompTransactions(int skip = 0, int top = 54)
        {
            long? selectedOutletId = null, selectedCompItemId = null;
            string issuedBy = null, playerFirstName = null, playerLastName = null, universalPlayerId = null;
            DateTimeOffset? issuedDate = null, redeemedDate = null, transactionDate = null;
            decimal? issuedAmount = null, redeemedAmount = null;

            List<int> bucketViewID = new List<int>();
            List<long> propertyIds = new List<long>();
            List<string> statusList = new List<string>();
            bucketViewID.Add(Convert.ToInt32(ddlBucket.SelectedValue));
            var countPropertyNoneSelected = lstProperty.Items.Cast<ListItem>().Where(item => item.Selected).Count();
            var countStatusNoneSelected = lstStatus.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (!string.IsNullOrEmpty(txtIssuedDate.Text))
            {
                issuedDate = new DateTimeOffset(Convert.ToDateTime(txtIssuedDate.Text), GetUtcOffSet());
            }

            if (!string.IsNullOrEmpty(txtRedeemedDate.Text))
            {
                redeemedDate = new DateTimeOffset(Convert.ToDateTime(txtRedeemedDate.Text), GetUtcOffSet());
            }

            if (!string.IsNullOrEmpty(txtTransactionDate.Text))
            {
                transactionDate = new DateTimeOffset(Convert.ToDateTime(txtTransactionDate.Text), GetUtcOffSet());
            }

            if (!string.IsNullOrEmpty(txtIssuedBy.Text.Trim()))
            {
                issuedBy = txtIssuedBy.Text.Trim();
            }

            if (!string.IsNullOrEmpty(txtPlayerId.Text.Trim()))
            {
                universalPlayerId = txtPlayerId.Text.Trim();
            }

            if (!string.IsNullOrEmpty(txtFirstName.Text.Trim()))
            {
                playerFirstName = txtFirstName.Text.Trim();
            }

            if (!string.IsNullOrEmpty(txtLastName.Text.Trim()))
            {
                playerLastName = txtLastName.Text.Trim();
            }

            if (ddlOutlet.SelectedIndex != 0)
            {
                selectedOutletId = Convert.ToInt64(ddlOutlet.SelectedValue);
            }
            if (ddlComp.SelectedIndex != 0)
            {
                selectedCompItemId = Convert.ToInt64(ddlComp.SelectedValue);
            }

            if (!string.IsNullOrEmpty(txtIssuedAmount.Text.Trim()))
            {
                decimal.TryParse(txtIssuedAmount.Text.Trim(), out decimal issuedAmt);
                issuedAmount = issuedAmt;
            }

            if (!string.IsNullOrEmpty(txtRedeemAmount.Text.Trim())
                && decimal.TryParse(txtRedeemAmount.Text.Trim(), out decimal redeemedAmt))
            {
                redeemedAmount = redeemedAmt;
            }

            if (countPropertyNoneSelected > 0)
            {
                foreach (ListItem item in lstProperty.Items)
                {
                    if (item.Selected)
                        propertyIds.Add(Convert.ToInt64(item.Value));
                }
            }
            else
            {
                foreach (ListItem item in lstProperty.Items)
                {
                    propertyIds.Add(Convert.ToInt64(item.Value));
                }
            }

            if (countStatusNoneSelected > 0)
            {
                foreach (ListItem item in lstStatus.Items)
                {
                    if (item.Selected)
                        statusList.Add(item.Text);
                }
            }
            else
            {
                foreach (ListItem item in lstStatus.Items)
                {
                    statusList.Add(item.Text);
                }

            }
            int bucketViewId = Convert.ToInt32(ddlBucket.SelectedValue);
            if (bucketViewId > 0)
            {
                var bucketViewInfo = BucketViewCollection.Where(x => x.Id == bucketViewId).FirstOrDefault();
                ViewState["isNumericBucket"] = ViewState["numericBucketCoversionRate"] = ViewState["numericBucketCurrencySymbol"] = null;
                if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
                {
                    _isNumericBucket = true;
                    var primaryBucketId = (from bucket in bucketViewInfo.BucketInfo
                                           where bucket.IsPrimaryBucket
                                           select bucket.Id)?.FirstOrDefault();
                    var bucketInfo = BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                    if (bucketInfo != null)
                    {
                        _numericBucketCoversionRate = bucketInfo.ConversionRate ?? 1;
                        _numericBucketCurrencySymbol = bucketInfo.ConversionCurrencySymbol;
                    }
                }
                else
                {
                    _isNumericBucket = false;
                    _numericBucketCoversionRate = 1;
                    _numericBucketCurrencySymbol = string.Empty;
                }
            }

            PlayerTransactionSearchOption playerTransactionSearch = new PlayerTransactionSearchOption()
            {
                BucketViewIds = bucketViewID,
                CompItemId = selectedCompItemId,
                IssuedAmount = issuedAmount,
                RedeemedAmount = redeemedAmount,
                IssuedBy = issuedBy,
                IssuedDate = issuedDate,
                RedeemedDate = redeemedDate,
                TransactionDate = transactionDate,
                PlayerFirstName = playerFirstName,
                PlayerLastName = playerLastName,
                UniversalPlayerId = universalPlayerId,
                Status = statusList,
                OutletId = selectedOutletId,
                PropertyIds = propertyIds,
                Skip = skip,
                Top = top
            };
            return BucketApiHandler.ApiAccess.GetCompTransactions(playerTransactionSearch);
        }

        private void ShowAlert(string message, bool isSuccess, bool isVoid = false)
        {
            string header = isVoid ? (IsDiscCompBucket ? Localize("VOID_DCOMP_HEADER") : Localize("VOID_COMP_HEADER")) : (IsDiscCompBucket ? Localize("REDEEM_DCOMP_HEADER") : Localize("REDEEM_COMP_HEADER"));
            lblAlertMessage.Text = message;
            lblAlertMessage.ForeColor = isSuccess ? Color.Black : Color.Red;
            ScriptManager.RegisterStartupScript
                (this.Page, GetType(), "ExclusionPopup", "ShowCompModalPopup('alert', '" + header + "');", true);

            UpdateAlertModelPopup.Update();
        }

        private bool IsValidRedeemption(int bucketViewId)
        {
            bool isValidRedeemption = false;
            try
            {
                var bucketRedeemStartDates = new List<DateTime>();
                var bucketRedeemEndDates = new List<DateTime>();
                if (BucketViewCollection != null && BucketInfoCollection != null)
                {
                    var bucketViewInfos = BucketViewCollection.FirstOrDefault(bv => bv.Id.Equals(bucketViewId))?.BucketInfo;
                    if (bucketViewInfos != null)
                    {
                        bucketViewInfos.ToList().ForEach(bi =>
                        {
                            var bucket = BucketInfoCollection.FirstOrDefault(b => b.ID.Equals(bi.Id));

                            DateTime bucketRedeemStartDate = bucket.RedeemBeginDateTime;
                            if (!bucketRedeemStartDates.Any(a => a.Equals(bucketRedeemStartDate)))
                            {
                                bucketRedeemStartDates.Add(bucketRedeemStartDate);
                            }

                            DateTime bucketRedeemEndDate = bucket.RedeemEndDateTime != null ? bucket.RedeemEndDateTime.Value : new DateTime();
                            if (!bucketRedeemEndDates.Any(a => a.Equals(bucketRedeemEndDate)))
                            {
                                bucketRedeemEndDates.Add(bucketRedeemEndDate);
                            }
                        });
                    }
                }
                var maxRedeemDate = bucketRedeemEndDates.Max(x => x);
                bool isValidStartDate = (bucketRedeemStartDates != null && bucketRedeemStartDates.Any(sd => DateTime.Now >= sd)) ? true : false;
                bool isValidEndDate = (bucketRedeemEndDates.Any(brd => brd.Equals(DateTime.MinValue)) || (DateTime.Now <= maxRedeemDate)) ? true : false;
                isValidRedeemption = (isValidStartDate && isValidEndDate) ? true : false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsValidRedeemption", this.GetType().Name, ex.Message);
            }
            return isValidRedeemption;
        }

        private bool IsValidRedeemComp(long playerId)
        {
            bool isValid;
            string errorMessage = string.Empty;
            try
            {
                //if (_Dap || _Deceased || Merge)
                //{
                //    ShowAlert(Localize("MSG_FUNCTION_ACCOUNT_STATUS"), false);
                //    isValid = false;
                //}
                //else
                if (playerId.Equals(0))
                {
                    ShowAlert(Localize("MSG_PLAYER_NOT_VALID"), false);
                    isValid = false;
                }
                else if ((new PlayerManager()).IsTempPlayer(playerId))
                {
                    ShowAlert(Localize("MSG_TEMP_PLAYER_NOT_REDEEM"), false);
                    isValid = false;
                }
                else if (!IsValidRedeemAmount(ref errorMessage))
                {
                    lblRedeemError.Text = errorMessage;
                    isValid = false;
                }
                else
                {
                    isValid = true;
                }
            }
            catch (Exception ex)
            {
                isValid = false;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return isValid;
        }

        private bool IsValidRedeemAmount(ref string errorMessage)
        {
            bool isError = false;
            try
            {
                var curSymbol = hdnCurSymbol.Value;
                int.TryParse(hdnRedeemDataPrecision.Value, out int dataPrecision);
                NumberFormatInfo setPrecision = new NumberFormatInfo() { NumberDecimalDigits = dataPrecision };
                string lblcompvalueMin = $"{curSymbol}{ Convert.ToDecimal(0.ToString("N", setPrecision)) }";
                string lblMax = $"{curSymbol}{Convert.ToDecimal(hdnCompValue.Value).ToString("N", setPrecision)}";
                string errorMsg1 = "Must be a value between " + lblcompvalueMin + " and " + lblMax;

                var amtToRedeem = txtAmounttoRedeem.Text;
                var decimalValues = string.Empty;
                if (!string.IsNullOrEmpty(curSymbol)
                    && txtAmounttoRedeem.Text.Contains(curSymbol))
                {
                    amtToRedeem = txtAmounttoRedeem.Text.Replace(curSymbol, string.Empty);
                }

                if (amtToRedeem.Contains('.'))
                {
                    var startIndex = (amtToRedeem.IndexOf('.') + 1);
                    var length = amtToRedeem.Length - startIndex;
                    decimalValues = amtToRedeem.Substring(startIndex, length);
                }

                if (string.IsNullOrEmpty(amtToRedeem))
                {
                    isError = true;
                }
                else if (!decimal.TryParse(amtToRedeem, out decimal amtToRedeemValue))
                {
                    isError = true;
                }
                else if (amtToRedeemValue < 0)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(hdnCompValue.Value) < amtToRedeemValue)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(hdnCompValue.Value) == 0 && amtToRedeemValue != 0)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(hdnCompValue.Value) > 0 && amtToRedeemValue <= 0)
                {
                    isError = true;
                }
                else if (decimalValues.Length > dataPrecision)
                {
                    isError = true;
                }

                if (isError)
                {
                    errorMessage = errorMsg1;
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsValidRedeemAmount", this.GetType().Name, ex.Message);
                return false;
            }
        }

        private void EnableFunctionAuthControls(OverRideType overRideType)
        {
            try
            {
                bool isFunctionEnabled = false;
                TxtAuthComment.Text = string.Empty;
                TxtAuthorisationPwd.Text = string.Empty;
                ddlReason.Items.Clear();
                if (overRideType == OverRideType.VoidBucketBalance)
                {
                    _overrideType = CheckFunctionAuthorization(overRideType);
                    isFunctionEnabled = (_overrideType.ShowPassword || _overrideType.ShowReason || _overrideType.ShowComment) ? true : false;

                    if (isFunctionEnabled && IsBucketFunctionEnabled())
                    {
                        pnlPopupValidation.Visible = true;
                        trPassword.Visible = _overrideType.ShowPassword;
                        PasswordRequired.Visible = _overrideType.RequirePassword;

                        trReason.Visible = _overrideType.ShowReason;
                        ReasonRequired.Visible = _overrideType.RequireReason;

                        ddlReason.Items.Clear();
                        if (_overrideType.ShowReason)
                        {
                            PlayerManager objPlayerManager = new PlayerManager();
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.VoidBucketBalance);
                            ddlReason.DataTextField = "OverrideReason";
                            ddlReason.DataValueField = "ID";
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem() { Value = "0", Text = "--Select Reason--" });
                        }

                        trComment.Visible = _overrideType.ShowComment;
                        CommentRequired.Visible = _overrideType.RequireComment;
                    }
                    else
                    {
                        pnlPopupValidation.Visible = false;
                        _overrideType = new Rewards.Data.UC_X_OverrideType();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("EnableFunctionAuthControls", this.GetType().Name, ex.Message);
            }
        }

        private Rewards.Data.UC_X_OverrideType CheckFunctionAuthorization(OverRideType overRideType)
        {
            var overrideType = new Rewards.Data.UC_X_OverrideType();
            try
            {
                var overrideTypeList = (new OverrideDAL()).GetUC_X_OverrideTypeList((long)overRideType);
                overrideType = overrideTypeList != null && overrideTypeList.Count > 0
                    ? overrideTypeList[0]
                    : new Rewards.Data.UC_X_OverrideType()
                    {
                        ShowComment = true,
                        ShowPassword = true,
                        ShowReason = true,
                        RequireComment = true,
                        RequirePassword = true,
                        RequireReason = true
                    };
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsFunctionAuthorizationEnabled", this.GetType().Name, ex.Message);
            }
            return overrideType;
        }

        private bool IsBucketFunctionEnabled()
        {
            var isFunctionAuthEnabled = false;
            try
            {
                int.TryParse(ddlBucket.SelectedValue, out int bucketViewId);
                Dictionary<int, bool> dictFunctionAuthEnabledBuckets = new Dictionary<int, bool>();
                var bucketViewBuckets = BucketViewCollection?.FirstOrDefault(b => b.Id.Equals(bucketViewId))?.BucketInfo;

                if (bucketViewBuckets != null && BucketInfoCollection != null)
                {
                    bucketViewBuckets.ToList().ForEach(bb =>
                    {
                        var bucket = BucketInfoCollection?.FirstOrDefault(b => b.ID == bb.Id);
                        var isFuncEnabled = bucket != null && bucket.IsFunctionalAuthorization;
                        dictFunctionAuthEnabledBuckets.Add(bb.Id, isFuncEnabled);
                    });

                    if (dictFunctionAuthEnabledBuckets.ContainsValue(true))
                    {
                        isFunctionAuthEnabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                isFunctionAuthEnabled = false;
                ErrorLoggerDAL.ErrorLog("IsBucketFunctionEnabled", this.GetType().Name, ex.Message);
            }
            return isFunctionAuthEnabled;
        }

        private bool IsValidVoidComp(out bool isFunctionAuthEnabled)
        {
            bool isValid = true;
            isFunctionAuthEnabled = false;
            try
            {
                if (_overrideType.RequirePassword && string.IsNullOrEmpty(TxtAuthorisationPwd.Text))
                {
                    lblVoidError.Text = Localize("MSG_FUNCTION_PASSWORD");
                    isValid = false;
                }
                else if (_overrideType.RequireReason && ddlReason.SelectedIndex == 0)
                {
                    lblVoidError.Text = Localize("MSG_FUNCTION_REASON");
                    isValid = false;
                }
                else if (_overrideType.RequireComment && string.IsNullOrEmpty(TxtAuthComment.Text))
                {
                    lblVoidError.Text = Localize("MSG_FUNCTION_COMMENT");
                    isValid = false;
                }
                else
                {
                    if (!string.IsNullOrEmpty(TxtAuthorisationPwd.Text))
                    {
                        isValid = DoAuthorization();
                        isFunctionAuthEnabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                isValid = false;
                ErrorLoggerDAL.ErrorLog("IsValidVoidComp", this.GetType().Name, ex.Message);
            }
            return isValid;
        }

        private TimeSpan GetUtcOffSet()
        {
            return (Session["TimeOffset"] != null) ? TimeSpan.Parse(Session["TimeOffset"].ToString()) : new TimeSpan();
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

        [WebMethod]
        public static string GetFormattedAmount(string currency, string amount, string precision)
        {
            string redeemedAmount = CurrencyHelper.GetFormattedAmount(currency, Convert.ToDecimal(amount), Convert.ToInt32(precision));
            HttpContext.Current.Session["RedeemedAmount"] = redeemedAmount;
            return redeemedAmount;
        }

        #region Overridelogin

        private bool DoAuthorization()
        {
            if (string.IsNullOrEmpty(TxtAuthorisationPwd.Text.Trim())) return false;
            bool result = true;
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            //Getting Session values
            SessionInfo objSessionInfoNew = new SessionInfo();
            try
            {
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                UserSessionManager objUserSessionManager = new UserSessionManager();
                UserSessionInfo objUserSessionInfo = new UserSessionInfo();
                objUserSessionInfo.Userid = objSessionInfoNew.LoginName;
                objUserSessionInfo.UpdatedDate = DateTime.Now;
                objUserSessionInfo.UpdatedBy = objSessionInfoNew.LoginName;
                objUserSessionInfo.LoginDateTime = DateTime.Now;
                objUserSessionInfo.LastActivitydatetime = DateTime.Now;
                objUserSessionInfo.IPAddress = lstrDeviceIP;
                objUserSessionInfo.UserGroups = objSessionInfoNew.ADGroups;
                objUserSessionInfo.ADGroupName = objSessionInfoNew.ADGroupName;

                if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "1")
                {
                    //SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                    Response.Redirect("Home.aspx");
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "2")
                {
                    ViewState["PasswordValidity1"] = "0";
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "3")
                {
                    ViewState["PasswordValidity1"] = "0";
                }
                else
                {
                    result = GetActiveDirectoryUsers(objUserSessionInfo);
                }
            }
            catch (Exception ex)
            {
                result = false;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the active directory users.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        private bool GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {
            bool result = true;
            string adsgroup = null;
            bool loginSuccess = false;

            UserSessionManager objUserSessionManager = new UserSessionManager();
            try
            {
                LoginManager objLoginManager = new LoginManager();

                #region GET ActiveDirectoryGroups

                ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(objUserSessionInfo.ADGroupName);
                List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = new List<ActiveDirectoryGroupInfo>();
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, objUserSessionInfo.Userid, TxtAuthorisationPwd.Text.Trim()); //GETTING ACTIVE DIRECTORY GROUP INFO

                #endregion GET ActiveDirectoryGroups

                if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                {
                    for (int i = 0; i < lstActiveDirGrpInfo.Count; i++)
                    {
                        adsgroup += lstActiveDirGrpInfo[i].GroupName;
                        adsgroup += ",";
                    }

                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    string adGroupSites = objAccessControlManager.getSitesforAdGroupAsCSV(string.Empty, adsgroup);
                    Session["ADGroupList"] = adsgroup;
                    string loginName = objUserSessionInfo.Userid;

                    ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;

                    #region Check Password Expiration

                    try
                    {
                        if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                        {
                            ViewState["PasswordValidity1"] = "3";
                            Session["PasswordChgMsg"] = "You are required to change your password at first logon";
                            string Message = "You are required to change your password at first log on"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
                        }
                        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge)
                            || (lstActiveDirGrpInfo[0].PWDExpInDays) > objConfigInfo.PwdExpNotifyPeriod)
                        {
                            loginSuccess = true;
                        }
                        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0)
                            && (lstActiveDirGrpInfo[0].PWDExpInDays) <= objConfigInfo.PwdExpNotifyPeriod)
                        {
                            ViewState["PasswordValidity1"] = "1";

                            objUserSessionInfo.UserGroups = adsgroup;
                            objUserSessionManager.LogUserSession(objUserSessionInfo);
                            loginName = objUserSessionInfo.Userid;
                        }
                        else
                        {
                            ViewState["PasswordValidity1"] = "2";

                            string Message = "Your password has expired. Do you wish to change?"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                        }
                    }
                    catch (Exception ex)
                    {
                        result = false;
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "ManageCompAccounting", ex.Message);
                    }

                    #endregion Check Password Expiration
                }
                else
                {
                    result = false;
                    lblVoidError.Text = "Invalid Password";
                    lblVoidError.ForeColor = Color.Red;
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "ManageCompAccounting", "Invalid Password");
                }
            }
            catch (Exception ex)
            {
                result = false;
                lblVoidError.Text = "Invalid Password";
                lblVoidError.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Override Invalid Password", ex.Message);
            }
            if (!loginSuccess)
            {
                result = false;
                lblVoidError.Text = "Invalid Password";
                lblVoidError.ForeColor = Color.Red;
                ViewState["password1"] = string.Empty;
            }
            return result;
        }

        #endregion Overridelogin

        #endregion Private methods

        #region InActive Player Validation

        private bool ValidatePlayerStatus(long playerId, string universalPlayerId, Restrictions restriction)
        {
            bool isInActive = false;
            PlayerRestriction playerRestriction = PlayerRestriction(playerId, PropertyId, restriction);
            bool isDeceased = IsPlayerDeceased(playerId);
            bool isMergeVictim = IsPlayerMergeVictim(universalPlayerId);
            bool isArchived = IsPlayerArchived(playerId);
            if (playerRestriction.IsRestricted || isDeceased || isMergeVictim || isArchived)
            {
                isInActive = true;
                string message = playerRestriction.IsRestricted ? string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty) : GlobalConstants.FUNCTIONNOTALLOWED;
                message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);
            }
            return isInActive;
        }

        private bool IsPlayerDeceased(long playerId)
        {
            var objPlayerManager = new PlayerManager();
            return objPlayerManager.PlayerDeceased(playerId);
        }

        private bool IsPlayerMergeVictim(string universalPlayerId)
        {
            bool isMergeVictim = false;
            var lstPlayerInfo = PlayerDAL.getPlayerInfo(universalPlayerId.Trim());
            if (lstPlayerInfo != null && lstPlayerInfo.Count > 0 && lstPlayerInfo[0] != null && lstPlayerInfo[0].IsPlayerMerged)
            {
                isMergeVictim = true;
            }
            return isMergeVictim;
        }

        private bool IsPlayerArchived(long playerId)
        {
            bool isArchived = false;
            var playerArchivalStatus = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
            DataTable dtPlayerArchivalStatus = playerArchivalStatus.FetchPlayerArchivalStatus(playerId);
            if ((dtPlayerArchivalStatus?.Rows?.Count ?? 0) > 0)
            {
                isArchived = string.IsNullOrEmpty(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString()) ? false : Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString());
            }
            return isArchived;
        }

        /// <summary>
        /// Players the restriction.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="overrideRestriction">if set to <c>true</c> [override restriction].</param>
        /// <returns></returns>
        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(PropertyId, playerId, restriction, DateTime.Now, _objGroupPermission.DAPOVERRIDE);
            return playerRestricted;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bkt"></param>
        /// <returns></returns>
        private bool IsBktWithAllowCompItem(BucketInfo bkt)
        {
            return bkt.IsCompBucket;
        }

        private bool IsDCompBucket()
        {
            int selectedBucketViewId = Convert.ToInt32(ddlBucket.SelectedValue);
            bool isDCompBucket = false;
            if (BucketViewCollection != null && selectedBucketViewId > 0)
            {
                isDCompBucket = BucketInfoCollection.Any(x => x.IsPointInTime && x.BucketViewInfos?.Any(y => y.BucketViewId == selectedBucketViewId) == true);
            }

            return isDCompBucket;
        }
        private void EnableDisableVoidLink(LinkButton linkVoid)
        {
            if ((IsDiscCompBucket && _objGroupPermission.VOIDDISCRETIONARYCOMP) || (!IsDiscCompBucket && _objGroupPermission.VOIDCOMP))
            {
                linkVoid.Visible = true;
                linkVoid.RemoveCssClass("disabled");
            }
        }

        #endregion InActive Player Validation

    }
}