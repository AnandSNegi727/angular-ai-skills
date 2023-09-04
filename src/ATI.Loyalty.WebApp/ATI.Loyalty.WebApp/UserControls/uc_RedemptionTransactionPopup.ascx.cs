using System;
using System.Web.UI;
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_RedemptionTransactionPopup : BaseUserControl
    {
        private const string NotAvailable = "N/A";
        private const string DATAPRECISION = "DataPrecision";
        private const string CURRENCYSYMBOL = "CurrencySymbol";
        private const string NUMERIC_BUCKET_CONVERION_RATE = "numericBucketCoversionRate";
        private const string NUMERIC_BUCKET_CURRENCY_SYMBOL = "numericBucketCurrencySymbol";

        private string DataPrecision
        {
            get => (ViewState[DATAPRECISION] != null) ? (string)ViewState[DATAPRECISION] : string.Empty;
            set => ViewState[DATAPRECISION] = value;
        }
        private string CurrencySymbol
        {
            get => (ViewState[CURRENCYSYMBOL] != null) ? (string)ViewState[CURRENCYSYMBOL] : string.Empty;
            set => ViewState[CURRENCYSYMBOL] = value;
        }

        private decimal NumericBucketCoversionRate
        {
            get => (ViewState[NUMERIC_BUCKET_CONVERION_RATE] != null) ? (decimal)ViewState[NUMERIC_BUCKET_CONVERION_RATE] : 1;            
            set => ViewState[NUMERIC_BUCKET_CONVERION_RATE] = value;
        }

        private string NumericBucketCurrencySymbol
        {
            get => (ViewState[NUMERIC_BUCKET_CURRENCY_SYMBOL] != null) ? (string)ViewState[NUMERIC_BUCKET_CURRENCY_SYMBOL] : string.Empty;            
            set => ViewState[NUMERIC_BUCKET_CURRENCY_SYMBOL] = value;            
        }

        private bool IsNumericBucket
        {
            get => (ViewState["isNumericBucket"] != null) ? (bool)ViewState["isNumericBucket"] : false;
            set => ViewState["isNumericBucket"] = value;           
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
            }
        }

        #region Redemption popup 

        public void BindCompModal(PlayerCompTransactionDetail detail, string dataPrecision, string currencySymbol)
        {
            DataPrecision = dataPrecision;
            CurrencySymbol = currencySymbol;            
            int.TryParse(dataPrecision, out int dataPrecisionValue);

            TimeZoneInfo localZone = null;
            if (base.Session["TimeZone"] != null)
            {
                localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
            }
            if (string.IsNullOrEmpty(detail.OutletType))
            {
                detail.OutletType = Localize("NOT_APPLICABLE");
            }
            if (string.IsNullOrEmpty(detail.Outlet))
            {
                detail.Outlet = Localize("NOT_APPLICABLE");
            }
            if (!string.IsNullOrEmpty(detail.OutletType))
            {
                txtOutletType_Comp.Text = detail.OutletType != null && detail.OutletType.Length > 18 ? detail.OutletType.Substring(0, 18) + "..." : detail.OutletType;
            }
            else
            {
                txtOutletType_Comp.Text = Localize("NotApplicableText");
            }

            txtOutletType_Comp.ToolTip = detail.OutletType;
            //txtStatus.Text = (viewRow.FindControl("lblTransType") as Label)?.ToolTip ?? detail.TransactionStatus;
            //txtCompItem.Text = string.IsNullOrEmpty(detail.CompItem) ? (viewRow.FindControl("lblTransType") as Label).ToolTip : detail.CompItem;
            txtCompNumber.Text = detail.CompNumber;
            txtExternalIssuedBy.Text = string.IsNullOrEmpty(detail.ExternalIssuedBy) ? string.Empty : detail.ExternalIssuedBy;
            txtExternalRedeemedBy.Text = string.IsNullOrEmpty(detail.ExternalRedeemedBy) ? string.Empty : detail.ExternalRedeemedBy;
            txtExternalVoidedBy.Text = string.IsNullOrEmpty(detail.ExternalVoidedBy) ? string.Empty : detail.ExternalVoidedBy;
            txtIssuedDate.Text = detail.IssuedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.IssuedDate.Value.UtcDateTime), localZone).ToShortDateString() : string.Empty;
            txtRedeemedDate.Text = detail.RedeemedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.RedeemedDate.Value.UtcDateTime), localZone).ToShortDateString() : string.Empty;
            //string interfaceName = (viewRow.FindControl("hdnInterfaceName") as HiddenField)?.Value ?? string.Empty;
            bool isValidInterface = false; //interfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(),
                                                  //InterfacesEnum.LoyaltyLite.GetDescription(),
                                                  //InterfacesEnum.MassImport.GetDescription());
            if (IsNumericBucket && isValidInterface)
            {
                lblActualIssuedAmount.Visible = lblActualRedeemedAmount.Visible = lblActualCompRemaining.Visible = lblActualCostToPlayer.Visible = true;
                lblActualIssuedAmount.Text = lblActualRedeemedAmount.Text = lblActualCompRemaining.Text = lblActualCostToPlayer.Text = string.Empty;
                //string formattedIssuedAmount = (viewRow.FindControl("lblActualCompValue") as Label)?.ToolTip;
                //if (formattedIssuedAmount == Localize("NotApplicableText"))
                //{
                //    lblActualIssuedAmount.Visible = false;
                //}
                //else
                //{
                //    lblActualIssuedAmount.Text = GetFormattedAmount(NumericBucketCurrencySymbol, Math.Abs(detail.IssuedAmount * (isValidInterface ? NumericBucketCoversionRate : 1)), dataPrecisionValue);
                //}

                if (detail.RedeemedAmount != null)
                {
                    lblActualRedeemedAmount.Text = GetFormattedAmount(NumericBucketCurrencySymbol, Math.Abs(detail.RedeemedAmount.Value * (isValidInterface ? NumericBucketCoversionRate : 1)), dataPrecisionValue);
                }
                else
                {
                    lblActualRedeemedAmount.Visible = false;
                }
                string actualCompRemaining = GetRemainingComp(detail.TransactionStatus, lblActualIssuedAmount.Text);
                if (!string.IsNullOrWhiteSpace(actualCompRemaining))
                {
                    lblActualCompRemaining.Text = actualCompRemaining;
                }
                else
                {
                    lblActualCompRemaining.Visible = false;
                }
                string actualCostToPlayer = GetCostToPlayerAmount(detail, NumericBucketCurrencySymbol, dataPrecisionValue, isValidInterface);
                if (!string.IsNullOrWhiteSpace(actualCostToPlayer))
                {
                    lblActualCostToPlayer.Text = actualCostToPlayer;
                }
                else
                {
                    lblActualCostToPlayer.Visible = false;
                }
                txtCompValue.RemoveCssClass("text-align-right");
            }
            else
            {
                txtCompValue.AddCssClass("text-align-right");
                lblActualIssuedAmount.Visible = lblActualRedeemedAmount.Visible = lblActualCompRemaining.Visible = lblActualCostToPlayer.Visible = false;
            }
            //txtIssuedAmount.Text = (viewRow.FindControl("lblInitiatorStatus") as Label).ToolTip.IsIn(TransactionType.Adjustment.ToString(), TransactionInitiatorsEnum.TierBonus.GetDescription())
            //    ? (viewRow.FindControl("lblCompValue") as Label)?.ToolTip
            //    : GetFormattedAmount(currencySymbol, Math.Abs(detail.IssuedAmount), dataPrecisionValue);
            txtRedeemedAmount.Text = detail.RedeemedAmount != null ? GetFormattedAmount(currencySymbol, Math.Abs(detail.RedeemedAmount.Value), dataPrecisionValue) : string.Empty;
            txtCompRemaining.Text = GetRemainingComp(detail.TransactionStatus, txtIssuedAmount.Text);
            txtCostToPlayer.Text = GetCostToPlayerAmount(detail, currencySymbol, dataPrecisionValue);

            txtCompValue.Text = detail.CompValue != null ? GetFormattedAmount(IsNumericBucket && isValidInterface ? NumericBucketCurrencySymbol : currencySymbol, Math.Abs(detail.CompValue.Value * detail.CompCount), dataPrecisionValue) : string.Empty;

            txtIssuedBy.Text = detail.IssuedBy;
            txtRedeemedBy.Text = detail.RedeemedBy;
            txtProperty_Comp.Text = detail.Property;
            //txtOutletName_Comp.Text = (viewRow.FindControl("lblOutlet") as Label)?.ToolTip;
            txtExpirationDate.Text = detail.TransactionStatus.Equals("EXPIRED", StringComparison.InvariantCultureIgnoreCase) ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.ExpirationDate.Value.UtcDateTime), localZone).ToString() : string.Empty;
            //txtExpirationDate.Text = detail.ExpirationDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.ExpirationDate.Value.UtcDateTime), localZone).ToString() : string.Empty;
            txtVoidedBy.Text = detail.VoidedBy;
            txtVoidedDate.Text = detail.VoidedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.VoidedDate.Value.UtcDateTime), localZone).ToString() : string.Empty;

            txtReason_Comp.Text = detail.Reason;
            txtComments_Comp.Text = detail.Comment;
            //txtComment.ToolTip = detail.Comment;

            string header = Localize("VIEW_DETAIL_HEADER");
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowCompModal('" + header + "');", true);
            upCompModal.Update();
        }

        private string GetFormattedAmount(string symbol, decimal amount, int precision)
        {
            string formattedAmount = string.Empty;
            decimal value = Convert.ToDecimal(amount);
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;
            formattedAmount = string.Format("{0}{1}", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            return formattedAmount;
        }

        private string GetRemainingComp(string transactionStatus, string issuedAmount)
        {
            string remainingComp = string.Empty;
            try
            {
                if (transactionStatus.Equals(TransactionType.Adjustment.ToString(), StringComparison.InvariantCultureIgnoreCase))
                {
                    remainingComp = string.Empty;
                }
                else if (transactionStatus.Equals(TransactionType.Issue.ToString(), StringComparison.InvariantCultureIgnoreCase))
                {
                    remainingComp = issuedAmount;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRemainingComp", this.GetType().Name, ex.Message);
            }
            return remainingComp;
        }

        private string GetCostToPlayerAmount(PlayerCompTransactionDetail detail, string currencySymbol, int dataPrecisionValue, bool isConversionRequired = false)
        {
            if (detail.TransactionStatus.ToLower() == TransactionType.Issue.ToString().ToLower()
                || detail.TransactionStatus.ToLower() == TransactionType.Expired.ToString().ToLower())
            {
                return GetFormattedAmount(currencySymbol, Math.Abs(detail.IssuedAmount * (isConversionRequired ? NumericBucketCoversionRate : 1)), dataPrecisionValue);
            }
            else if (detail.TransactionStatus.ToLower() == TransactionType.Redeem.ToString().ToLower())
            {
                return GetFormattedAmount(currencySymbol, Math.Abs(detail.RedeemedAmount.Value * (isConversionRequired ? NumericBucketCoversionRate : 1)), dataPrecisionValue);
            }
            else if (detail.TransactionStatus.ToLower() == TransactionType.Void.ToString().ToLower())
            {
                var amount = detail.RedeemedAmount == null ? detail.IssuedAmount : detail.RedeemedAmount.Value;
                return GetFormattedAmount(currencySymbol, Math.Abs(amount * (isConversionRequired ? NumericBucketCoversionRate : 1)), dataPrecisionValue);
            }
            else
            {
                return string.Empty;
            }
        }

        #endregion

    }

}
