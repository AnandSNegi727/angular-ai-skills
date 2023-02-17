using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using System.ComponentModel;
using ATI.Loyalty.Lite.Printing;
using System.Data;
using ATI.Loyalty.Lite.Client.BusinessLogics;
using Ati.Buckets.Models.BO;
using ATI.Loyalty.Lite.Entity.Enums;
using System.Linq;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    public partial class uctlCompViewDetail : UserControl
    {
        ClientManager clientManager = new ClientManager();
        CommonBusiness _common = new CommonBusiness();
        public uctlCompViewDetail()
        {
            InitializeComponent();
        }

        private void btnCompViewClose_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlCompViewDetail btnCompViewClose_Click. " + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlCompViewDetail.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlCompViewDetail UserControl_Unloaded -->" + ex.Message);
            }
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            long transactionId = 0;
            long compDetailId = 0;
            string type = string.Empty;
            string currencySymbol = string.Empty;
            int DataPercision = 0;
            string selectedCompAmt = string.Empty;

            if (ClientManager.IsCompViewDetails)
            {
                compDetailId = ClientManager.Comps.CompDetailId;
                type = ClientManager.Comps.Type;
            }
            else
            {
                transactionId = ClientManager.playerEBTransaction.TransactionID;
                DataPercision = ClientManager.playerEBTransaction.DataPrecision;
                currencySymbol = ClientManager.playerEBTransaction.CurrencySymbol;
                selectedCompAmt = ClientManager.playerEBTransaction.CompAmount.ToString();
                type = ClientManager.Dcomps.Type;
            }

            if (DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }

            if (this.Visibility != Visibility.Visible)
                return;

            txtCompVIewTitle.Text = ClientManager.AccountDetails.PlayerName + '-' + ClientManager.AccountDetails.UniversalId;
            if (type != null && type.Equals("DComp", StringComparison.InvariantCultureIgnoreCase))
            {
                PlayerCompTransactionDetail transaction = ClientManager.PlayerTransactionDetail(transactionId).FirstOrDefault();
                var dcompTrnsactionDetail = ClientManager.CurrentSelectedCompTransaction;

                var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName.Equals(dcompTrnsactionDetail.Bucket, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();

                bool _isNumericBucket = false;
                decimal _numericBucketCoversionRate = 0;
                string _numericBucketCurrencySymbol = String.Empty;
                if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
                {
                    _isNumericBucket = true;
                    var primaryBucketId = (from bucket in bucketViewInfo.BucketInfo
                                           where bucket.IsPrimaryBucket
                                           select bucket.Id)?.FirstOrDefault();
                    var bucketInfo = ClientManager.BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                    if (bucketInfo != null)
                    {
                        _numericBucketCoversionRate = bucketInfo.ConversionRate ?? 1;
                        _numericBucketCurrencySymbol = bucketInfo.ConversionCurrencySymbol;
                    }
                }

                if (transaction != null)
                {
                    txtOutletType.Text = transaction.OutletType;
                    txtCompItem.Text = transaction.CompItem;
                    txtIssuedDate.Text = transaction.IssuedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(transaction.IssuedDate.Value.UtcDateTime), TimeZoneInfo.Local).ToString() : string.Empty;
                    txtIssuedAmount.Text = (transaction.TransactionStatus.Equals(TransactionType.Adjustment.ToString(), StringComparison.InvariantCultureIgnoreCase))
                    ? selectedCompAmt
                    : GetFormattedAmount(currencySymbol, Math.Abs(transaction.IssuedAmount), DataPercision);
                    txtIssuedBy.Text = transaction.IssuedBy;
                    txtProperty.Text = transaction.Property;
                    txtOutletName.Text = transaction.Outlet;
                    txtStatus.Text = transaction.TransactionStatus;
                    txtCompNumber.Text = transaction.CompNumber;
                    txtRedeemedDate.Text = transaction.RedeemedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(transaction.RedeemedDate.Value.UtcDateTime), TimeZoneInfo.Local).ToString() : string.Empty;
                    txtRedeemedAmount.Text = transaction.RedeemedAmount != null ?
                    GetFormattedAmount(currencySymbol, Math.Abs(transaction.RedeemedAmount.Value), DataPercision) : string.Empty;
                    txtRedeemedBy.Text = transaction.RedeemedBy;
                    txtCompRemaining.Text = GetRemainingComp(transaction.TransactionStatus, txtIssuedAmount.Text);
                    txtExpirationDate.Text = transaction.TransactionStatus.Equals("EXPIRED", StringComparison.InvariantCultureIgnoreCase) ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(transaction.ExpirationDate.Value.UtcDateTime), TimeZoneInfo.Local).ToString() : string.Empty; ;
                    txtVoidedBy.Text = transaction.VoidedBy;
                    txtVoidedDate.Text = transaction.VoidedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(transaction.VoidedDate.Value.UtcDateTime), TimeZoneInfo.Local).ToString() : string.Empty;
                    txtCompValue.Text = transaction.CompValue != null ? GetFormattedAmount(_isNumericBucket && dcompTrnsactionDetail.FormattedCompValue != "N/A" ? _numericBucketCurrencySymbol : currencySymbol, Math.Abs(transaction.CompValue.Value * transaction.CompCount), DataPercision) : string.Empty;
                    txtCostToPlayer.Text = GetCostToPlayerAmount(transaction, currencySymbol, DataPercision);
                    txtReason.Text = transaction.Reason;
                    txtComments.Text = transaction.Comment;

                    if (dcompTrnsactionDetail.FormattedCompValue == "N/A")
                    {
                        txtActualAmount.Text = txtActualRedeemAmount.Text = txtActualCostToPlayerAmount.Text = txtActualCompRemaining.Text = string.Empty;
                    }
                    else
                    {
                        txtActualAmount.Text = GetActualIssuedAmount(dcompTrnsactionDetail, transaction.IssuedAmount);
                        txtActualRedeemAmount.Text = GetActualRedeemAmount(dcompTrnsactionDetail, transaction.RedeemedAmount);
                        txtActualCostToPlayerAmount.Text = transaction.RedeemedAmount.HasValue ? GetActualRedeemAmount(dcompTrnsactionDetail, transaction.RedeemedAmount) : GetActualIssuedAmount(dcompTrnsactionDetail, transaction.IssuedAmount);
                        txtActualCompRemaining.Text = GetActualIssuedAmount(dcompTrnsactionDetail, transaction.IssuedAmount);
                    }


                    if (!string.IsNullOrEmpty(txtActualAmount.Text))
                    {
                        txtActualAmount.Visibility = Visibility.Visible;
                        //txtActualAmount.Text = cd.ActualIssuedAmount;
                        txtActualAmount.Width = 50;
                        txtActualAmount.Margin = new Thickness(140, 0, 0, 0);
                        txtIssuedAmount.Width = 140;
                        //txtIssuedAmount.Margin = new Thickness(140, 0, 0, 0);

                        txtCompValue.TextAlignment = TextAlignment.Left;
                    }
                    else
                    {
                        txtActualAmount.Visibility = Visibility.Collapsed;
                        txtIssuedAmount.Width = 190;
                        txtIssuedAmount.Margin = new Thickness(0);

                        txtCompValue.TextAlignment = TextAlignment.Right;
                    }
                    if (!string.IsNullOrEmpty(txtActualRedeemAmount.Text))
                    {
                        txtActualRedeemAmount.Visibility = Visibility.Visible;
                        //txtActualRedeemAmount.Text = cd.ActualRedeemedAmount;
                        txtActualRedeemAmount.Width = 50;
                        txtActualRedeemAmount.Margin = new Thickness(140, 0, 0, 0);
                        txtRedeemedAmount.Width = 140;
                        txtRedeemedAmount.Margin = new Thickness(0);
                    }
                    else
                    {
                        txtActualRedeemAmount.Visibility = Visibility.Collapsed;
                        txtRedeemedAmount.Width = 190;
                        txtRedeemedAmount.Margin = new Thickness(0);
                    }

                    if (!string.IsNullOrEmpty(txtActualCostToPlayerAmount.Text))
                    {
                        txtActualCostToPlayerAmount.Visibility = Visibility.Visible;
                        //txtActualCostToPlayerAmount.Text = cd.ActualCostToPlayer;
                        txtActualCostToPlayerAmount.Width = 50;
                        txtActualCostToPlayerAmount.Margin = new Thickness(140, 0, 0, 0);
                        txtCostToPlayer.Width = 140;
                    }
                    else
                    {
                        txtActualCostToPlayerAmount.Visibility = Visibility.Collapsed;
                        txtCostToPlayer.Width = 190;
                        txtCostToPlayer.Margin = new Thickness(0);
                    }


                    if (!string.IsNullOrEmpty(txtActualCompRemaining.Text) && !string.IsNullOrWhiteSpace(txtCompRemaining.Text))
                    {
                        txtActualCompRemaining.Visibility = Visibility.Visible;
                        //txtActualCompRemaining.Text = cd.ActualCompRemaining;
                        txtActualCompRemaining.Width = 50;
                        txtActualCompRemaining.Margin = new Thickness(140, 0, 0, 0);
                        txtCompRemaining.Width = 140;
                    }
                    else
                    {
                        txtActualCompRemaining.Visibility = Visibility.Collapsed;
                        txtCompRemaining.Width = 190;
                        txtCompRemaining.Margin = new Thickness(0);
                    }


                }
                else
                {
                    lblError.Text = "Unable to find Comp Item. ";
                    string errorString = string.Format("Error in  uctlCompViewDetail UserControl_IsVisibleChanged. compID:{0}, type:{1}", transactionId.ToString(), type);
                    ClientManager.logEvent(LogLevel.ERROR, errorString);
                }

            }
            else
            {
                CompDetail cd = ClientManager.playerCompTransaction;
                txtOutletType.Text = cd.OutletType;
                txtCompItem.Text = cd.CompItem;
                txtIssuedDate.Text = cd.IssuedDate;
                txtIssuedAmount.Text = cd.IssuedAmount;
                txtIssuedBy.Text = cd.IssuedBy;
                txtProperty.Text = cd.Property;
                txtOutletName.Text = cd.OutletName;
                txtStatus.Text = cd.Status;
                txtCompNumber.Text = cd.CompNumber;
                txtRedeemedDate.Text = cd.RedeemedDate;
                txtRedeemedAmount.Text = cd.RedeemedAmount;
                txtRedeemedBy.Text = cd.RedeemedBy;
                txtCompRemaining.Text = cd.CompRemaining;
                txtExpirationDate.Text = cd.ExpirationDate;
                txtVoidedBy.Text = cd.VoidedBy;
                txtVoidedDate.Text = cd.VoidedDate;
                txtCompValue.Text = cd.CompValue;
                txtCostToPlayer.Text = cd.CostToPlayer;
                txtReason.Text = cd.Reason;
                txtComments.Text = cd.Comments;

                if (cd.IsNumericBucket && !string.IsNullOrEmpty(cd.ActualIssuedAmount))
                {
                    txtCompValue.TextAlignment = TextAlignment.Left;
                }
                else
                {
                    txtCompValue.TextAlignment = TextAlignment.Right;
                }

                if (!string.IsNullOrEmpty(cd.ActualIssuedAmount))
                {
                    txtActualAmount.Visibility = Visibility.Visible;
                    txtActualAmount.Text = cd.ActualIssuedAmount;
                    txtActualAmount.Width = 50;
                    txtActualAmount.Margin = new Thickness(140, 0, 0, 0);
                    txtIssuedAmount.Width = 140;
                    //txtIssuedAmount.Margin = new Thickness(140, 0, 0, 0);
                }
                else
                {
                    txtActualAmount.Visibility = Visibility.Collapsed;
                    txtIssuedAmount.Width = 190;
                    txtIssuedAmount.Margin = new Thickness(0);
                }
                if (!string.IsNullOrEmpty(cd.ActualRedeemedAmount))
                {
                    txtActualRedeemAmount.Visibility = Visibility.Visible;
                    txtActualRedeemAmount.Text = cd.ActualRedeemedAmount;
                    txtActualRedeemAmount.Width = 50;
                    txtActualRedeemAmount.Margin = new Thickness(140, 0, 0, 0);
                    txtRedeemedAmount.Width = 140;
                    txtRedeemedAmount.Margin = new Thickness(0);
                }
                else
                {
                    txtActualRedeemAmount.Visibility = Visibility.Collapsed;
                    txtRedeemedAmount.Width = 190;
                    txtRedeemedAmount.Margin = new Thickness(0);
                }

                if (!string.IsNullOrEmpty(cd.ActualCostToPlayer))
                {
                    txtActualCostToPlayerAmount.Visibility = Visibility.Visible;
                    txtActualCostToPlayerAmount.Text = cd.ActualCostToPlayer;
                    txtActualCostToPlayerAmount.Width = 50;
                    txtActualCostToPlayerAmount.Margin = new Thickness(140, 0, 0, 0);
                    txtCostToPlayer.Width = 140;
                }
                else
                {
                    txtActualCostToPlayerAmount.Visibility = Visibility.Collapsed;
                    txtCostToPlayer.Width = 190;
                    txtCostToPlayer.Margin = new Thickness(0);
                }


                if (!string.IsNullOrEmpty(cd.ActualCompRemaining) && !string.IsNullOrWhiteSpace(txtCompRemaining.Text))
                {
                    txtActualCompRemaining.Visibility = Visibility.Visible;
                    txtActualCompRemaining.Text = cd.ActualCompRemaining;
                    txtActualCompRemaining.Width = 50;
                    txtActualCompRemaining.Margin = new Thickness(140, 0, 0, 0);
                    txtCompRemaining.Width = 140;
                }
                else
                {
                    txtActualCompRemaining.Visibility = Visibility.Collapsed;
                    txtCompRemaining.Width = 190;
                    txtCompRemaining.Margin = new Thickness(0);
                }

            }


        }

        private string FormatAmountWithCurrency(decimal amount)
        {
            return amount != 0 ? ((amount < 0) ? "(" + _common.CurrencySymbol() + (amount * (-1)).ToString(System.Globalization.CultureInfo.GetCultureInfo("en-us")) + ")" : _common.CurrencySymbol() + amount.ToString(System.Globalization.CultureInfo.GetCultureInfo("en-us"))) : _common.CurrencySymbol() + amount;
        }

        private string GetActualRedeemAmount(PlayerCompTransaction selectedRow, decimal? redeemedAmount)
        {
            string res = string.Empty;

            var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName.Equals(selectedRow.Bucket, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();

            bool _isNumericBucket = false;
            decimal _numericBucketCoversionRate = 0;
            string _numericBucketCurrencySymbol = String.Empty;
            if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
            {
                _isNumericBucket = true;
                var primaryBucketId = (from bucket in bucketViewInfo.BucketInfo
                                       where bucket.IsPrimaryBucket
                                       select bucket.Id)?.FirstOrDefault();
                var bucketInfo = ClientManager.BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                if (bucketInfo != null)
                {
                    _numericBucketCoversionRate = bucketInfo.ConversionRate ?? 1;
                    _numericBucketCurrencySymbol = bucketInfo.ConversionCurrencySymbol;
                }

                if (selectedRow.TransactionInitiator.Equals(TransactionInitiatorsEnum.CompItem.GetDescription(), StringComparison.InvariantCultureIgnoreCase)
               && selectedRow.InterfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(), InterfacesEnum.LoyaltyLite.GetDescription(),
                  InterfacesEnum.MassImport.GetDescription()) &&
                   _isNumericBucket && redeemedAmount.HasValue)
                {
                    decimal amt = redeemedAmount.Value;
                    if (redeemedAmount.Value < 0)
                        amt = redeemedAmount.Value * -1;
                    res = GetFormattedAmount(_numericBucketCurrencySymbol, amt * _numericBucketCoversionRate, selectedRow.DataPrecision);
                }
                else if (redeemedAmount.HasValue)
                {
                    decimal amt = redeemedAmount.Value;
                    if (redeemedAmount.Value < 0)
                        amt = redeemedAmount.Value * -1;
                    res = GetFormattedAmount(_numericBucketCurrencySymbol, amt, selectedRow.DataPrecision);
                }
            }



            return res;
        }

        private string GetActualIssuedAmount(PlayerCompTransaction selectedRow, decimal amt)
        {
            string res = string.Empty;

            var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName.Equals(selectedRow.Bucket, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();

            bool _isNumericBucket = false;
            decimal _numericBucketCoversionRate = 0;
            string _numericBucketCurrencySymbol = String.Empty;
            if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
            {
                _isNumericBucket = true;
                var primaryBucketId = (from bucket in bucketViewInfo.BucketInfo
                                       where bucket.IsPrimaryBucket
                                       select bucket.Id)?.FirstOrDefault();
                var bucketInfo = ClientManager.BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                if (bucketInfo != null)
                {
                    _numericBucketCoversionRate = bucketInfo.ConversionRate ?? 1;
                    _numericBucketCurrencySymbol = bucketInfo.ConversionCurrencySymbol;
                }

                if (selectedRow.TransactionInitiator.Equals(TransactionInitiatorsEnum.CompItem.GetDescription(), StringComparison.InvariantCultureIgnoreCase)
              && selectedRow.InterfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(), InterfacesEnum.LoyaltyLite.GetDescription(),
                 InterfacesEnum.MassImport.GetDescription()) &&
              _isNumericBucket)
                {
                    if (amt < 0)
                        amt = amt * -1;
                    res = GetFormattedAmount(_numericBucketCurrencySymbol, amt * _numericBucketCoversionRate, selectedRow.DataPrecision);
                }
                else
                {
                    if (amt < 0)
                        amt = amt * -1;
                    res = GetFormattedAmount(_numericBucketCurrencySymbol, amt, selectedRow.DataPrecision);
                }
            }



            return res;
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
            catch (Exception)
            {

            }
            return remainingComp;
        }

        private string GetCostToPlayerAmount(PlayerCompTransactionDetail detail, string currencySymbol, int dataPrecisionValue)
        {
            if (detail.TransactionStatus.ToLower() == TransactionType.Issue.ToString().ToLower())
            {
                return GetFormattedAmount(currencySymbol, Math.Abs(detail.IssuedAmount), dataPrecisionValue);
            }
            else if (detail.TransactionStatus.ToLower() == TransactionType.Redeem.ToString().ToLower())
            {
                return GetFormattedAmount(currencySymbol, Math.Abs(detail.RedeemedAmount.Value), dataPrecisionValue);
            }
            else if (detail.TransactionStatus.ToLower() == TransactionType.Void.ToString().ToLower())
            {
                var amount = detail.RedeemedAmount == null ? detail.IssuedAmount : detail.RedeemedAmount.Value;
                return GetFormattedAmount(currencySymbol, Math.Abs(amount), dataPrecisionValue);
            }
            else
            {
                return string.Empty;
            }
        }


    }
}
