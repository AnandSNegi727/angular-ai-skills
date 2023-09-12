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
        private const string NUMERIC_BUCKET_CONVERION_RATE = "NumericBucketCoversionRate";
        private const string NUMERIC_BUCKET_CURRENCY_SYMBOL = "numericBucketCurrencySymbol";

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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
            }
        }

        #region Redemption popup 

        public void BindCompModal(PlayerCompTransactionDetail detail, short dataPrecision, string currencySymbol, string interfaceName, string initiatorStatus, bool isNumericBucket, decimal numericBucketCoversionRate, string numericBucketCurrencySymbol)
        {
            DataPrecision = dataPrecision;
            CurrencySymbol = currencySymbol;
            NumericBucketCoversionRate = numericBucketCoversionRate;
            NumericBucketCurrencySymbol = numericBucketCurrencySymbol;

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
            txtStatus.Text = detail.TransactionStatus;
            txtCompItem.Text = detail.CompItem;
            txtCompNumber.Text = detail.CompNumber;
            txtExternalIssuedBy.Text = string.IsNullOrEmpty(detail.ExternalIssuedBy) ? string.Empty : detail.ExternalIssuedBy;
            txtExternalRedeemedBy.Text = string.IsNullOrEmpty(detail.ExternalRedeemedBy) ? string.Empty : detail.ExternalRedeemedBy;
            txtExternalVoidedBy.Text = string.IsNullOrEmpty(detail.ExternalVoidedBy) ? string.Empty : detail.ExternalVoidedBy;
            txtIssuedDate.Text = detail.IssuedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.IssuedDate.Value.UtcDateTime), localZone).ToShortDateString() : string.Empty;
            txtRedeemedDate.Text = detail.RedeemedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.RedeemedDate.Value.UtcDateTime), localZone).ToShortDateString() : string.Empty;            
            bool isValidInterface = interfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(),
                                                  InterfacesEnum.LoyaltyLite.GetDescription(),
                                                  InterfacesEnum.MassImport.GetDescription());
            if (isNumericBucket && isValidInterface)
            {
                lblActualIssuedAmount.Visible = lblActualRedeemedAmount.Visible = lblActualCompRemaining.Visible = lblActualCostToPlayer.Visible = true;
                lblActualIssuedAmount.Text = lblActualRedeemedAmount.Text = lblActualCompRemaining.Text = lblActualCostToPlayer.Text = string.Empty;
                string formattedIssuedAmount = string.Empty; // (viewRow.FindControl("lblActualCompValue") as Label)?.ToolTip;
                if (formattedIssuedAmount == Localize("NotApplicableText"))
                {
                    lblActualIssuedAmount.Visible = false;
                }
                else
                {
                    lblActualIssuedAmount.Text = GetFormattedAmount(NumericBucketCurrencySymbol, Math.Abs(detail.IssuedAmount * (isValidInterface ? NumericBucketCoversionRate : 1)), dataPrecision);
                }

                if (detail.RedeemedAmount != null)
                {
                    lblActualRedeemedAmount.Text = GetFormattedAmount(NumericBucketCurrencySymbol, Math.Abs(detail.RedeemedAmount.Value * (isValidInterface ? NumericBucketCoversionRate : 1)), dataPrecision);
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
                string actualCostToPlayer = GetCostToPlayerAmount(detail, NumericBucketCurrencySymbol, dataPrecision, isValidInterface);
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

            GetFormatedBalance(detail.CompValue ?? 0, out string compAmount, out string formatedCompAmount);
            txtIssuedAmount.Text = initiatorStatus.IsIn(TransactionType.Adjustment.ToString(), TransactionInitiatorsEnum.TierBonus.GetDescription())
                ? compAmount
                : GetFormattedAmount(currencySymbol, Math.Abs(detail.IssuedAmount), dataPrecision);
            txtRedeemedAmount.Text = detail.RedeemedAmount != null ? GetFormattedAmount(currencySymbol, Math.Abs(detail.RedeemedAmount.Value), dataPrecision) : string.Empty;
            txtCompRemaining.Text = GetRemainingComp(detail.TransactionStatus, txtIssuedAmount.Text);
            txtCostToPlayer.Text = GetCostToPlayerAmount(detail, currencySymbol, dataPrecision);

            txtCompValue.Text = detail.CompValue != null ? GetFormattedAmount(isNumericBucket && isValidInterface ? NumericBucketCurrencySymbol : currencySymbol, Math.Abs(detail.CompValue.Value * detail.CompCount), dataPrecision) : string.Empty;

            txtIssuedBy.Text = detail.IssuedBy;
            txtRedeemedBy.Text = detail.RedeemedBy;
            txtProperty_Comp.Text = detail.Property;
            txtOutletName_Comp.Text = detail.Outlet;
            txtExpirationDate.Text = detail.TransactionStatus.Equals("EXPIRED", StringComparison.InvariantCultureIgnoreCase) ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.ExpirationDate.Value.UtcDateTime), localZone).ToString() : string.Empty;
            txtExpirationDate.Text = detail.ExpirationDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.ExpirationDate.Value.UtcDateTime), localZone).ToString() : string.Empty;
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

        private void GetFormatedBalance(decimal balance, out string tooltip, out string formatedBalance)
        {
            string formattedValue = FormatUtility.GetFormattedAmount(balance, DataPrecision, CurrencySymbol, IstrimExpected: false);
            tooltip = formattedValue;
            formatedBalance = formattedValue.Length > 10 ? formattedValue.Substring(0, 10) + "..." : formattedValue;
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
