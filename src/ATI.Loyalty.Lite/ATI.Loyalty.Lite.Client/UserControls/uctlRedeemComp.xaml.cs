using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlRedeemComp.xaml
    /// </summary>
    public partial class uctlRedeemComp : UserControl
    {
        ClientManager clientManager = new ClientManager();
        private decimal compValue;
        string compItem;
        public uctlRedeemComp()
        {
            InitializeComponent();
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
                //UIHelper.LoadComponent(this.Parent, UIHelper.HACompTransaction);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemComp CloseButton_Click -->" + ex.Message);
            }
        }

        private void lbRedeemOffer_MouseLeftButtonUp(object sender, RoutedEventArgs e)
        {
            try
            {
                var errorMessage = string.Empty;

                if (!IsValidRedeemAmount(ref errorMessage))
                {
                    RedeemValueTextBox.Background = Brushes.Blue;
                    RedeemValueTextBox.Foreground = Brushes.White;
                    RedeemPanel.Visibility = Visibility.Hidden;
                    OverrideConfirmTextLabelforHeader.Text = errorMessage; //string.Format("Amount to Redeem needs to meet the following criteria:");
                    OverrideConfirmPanel.Visibility = Visibility.Visible;
                    return;
                }

                var totalCompValue = ClientManager.CurrentSelectedCompTransaction.CompAmount; //curent comp amount
                var curSymbol = ClientManager.CurrentSelectedCompTransaction.CurrencySymbol;
                (long groupTransactioniId, decimal amount) = ClientManager.GetTransactionToVoid(null, ClientManager.CurrentSelectedCompTransaction.TransactionID);
                amount = Math.Abs(amount);
                if (groupTransactioniId >= 0)
                    totalCompValue += amount;
                decimal amountToRedeem = 0; //value to be redeemed
                if (!string.IsNullOrEmpty(curSymbol)
                    && RedeemValueTextBox.Text.Contains(curSymbol))
                {
                    decimal.TryParse(RedeemValueTextBox.Text.Replace(curSymbol, string.Empty), out amountToRedeem);
                }
                else
                {
                    decimal.TryParse(RedeemValueTextBox.Text, out amountToRedeem);
                }


                decimal groupReversalAmount = amount - amountToRedeem > 0 ? amount - amountToRedeem : 0;
                decimal bucketReversalAmount = 0;
                if (groupReversalAmount > 0)
                {
                    bucketReversalAmount = totalCompValue - amount;
                }
                else
                {
                    bucketReversalAmount = totalCompValue - amountToRedeem;
                }


                var redeemComp = new CompIssueReversal()
                {
                    Amount = bucketReversalAmount,
                    BucketViewId = ClientManager.CurrentSelectedBucketViewId,
                    DefaultPropertyId = ClientManager.PropertyID,
                    InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.LoyaltyLite,
                    OverrideTypeId = null,
                    ParentTransactionId = ClientManager.CurrentSelectedCompTransaction.TransactionID,
                    PlayerId = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId),
                    UserId = ClientManager.LoggedInUserId,
                    TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem
                };

                var result = clientManager.RedeemComp(redeemComp);

                bool groupSuccess = true;
                string groupmessage = string.Empty;

                if (groupTransactioniId > 0)
                {
                    var groupredeem = new CompIssueReversal()
                    {
                        Amount = groupReversalAmount,
                        BucketViewId = ClientManager.CurrentSelectedBucketViewId,
                        DefaultPropertyId = ClientManager.PropertyID,
                        InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.LoyaltyLite,
                        OverrideTypeId = null,
                        ParentTransactionId = groupTransactioniId,
                        PlayerId = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId),
                        UserId = ClientManager.LoggedInUserId,
                        TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem,
                        GroupTranReversal = true
                    };
                    (groupSuccess, groupmessage) = clientManager.RedeemComp(groupredeem);

                }
                if (result.Item1 && groupSuccess)
                {
                    RedeemPanel.Visibility = Visibility.Hidden;
                    OverrideConfirmTextLabel.Text = string.Format("Comp {0} has been redeemed for {1} for Player Id {2}", compItem, string.IsNullOrWhiteSpace(RedeemActualValueTextBox.Text) ? RedeemValueTextBox.Text : RedeemActualValueTextBox.Text, ClientManager.objPlayerSearch.UniversalPlayerId);
                    OverrideConfirmPanel.Visibility = Visibility.Visible;
                }
                else
                {
                    string message = string.IsNullOrEmpty(groupmessage) ? (result.Item2) : (groupmessage);
                    MessageBox.Show(message);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemComp lbRedeemOffer_MouseLeftButtonUp -->" + ex.Message);
            }
        }


        private void lbCancel_MouseLeftButtonUp(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
                UIHelper.LoadComponent(this.Parent, UIHelper.PlayerTransactions);
                //UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemComp CloseButton_Click -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.INFO, "uctlRedeemComp.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemComp UserControl_Unloaded -->" + ex.Message);
            }
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this)) return;
            if (this.Visibility != Visibility.Visible) return;

            RedeemPanel.Visibility = Visibility.Visible;

            var playerTransactionDetail = clientManager.GetPlayerCompTransactionsDetail(ClientManager.CurrentSelectedCompTransaction.TransactionID);
            if (playerTransactionDetail == null) return;
            if (ClientManager.CurrentSelectedCompTransaction == null) return;

            compItem = playerTransactionDetail.CompItem;
            compValue = Decimal.Round(ClientManager.CurrentSelectedPlayerCompAmount, 2);
            RedeemTextLabel.Text = string.Format("Do you want to Redeem {0} for Player Id {1}?", playerTransactionDetail.CompItem, ClientManager.objPlayerSearch.UniversalPlayerId);

            if (compValue> ClientManager.CurrentSelectedCompTransaction.CompAmount)
                RedeemTextLabel.Text += "This aslo includes the comp ammount issued from group shared balance.";
            OfferValueTextBox.Text = ClientManager.CurrentSelectedCompTransaction.CurrencySymbol + compValue;  //"$" + Decimal.Round(compValue, 2).ToString();
            RedeemValueTextBox.Text = ClientManager.CurrentSelectedCompTransaction.CurrencySymbol + compValue;  // "$" + Decimal.Round(compValue, 2).ToString();

            var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName == ClientManager.CurrentSelectedCompTransaction.Bucket).FirstOrDefault();
            if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric
                && ClientManager.CurrentSelectedCompTransaction.FormattedCompValue != "N/A")
            {
                RedeemActualValueTextBox.Visibility = Visibility.Visible;
                OfferValueActualTextBox.Visibility = Visibility.Visible;
                RedeemActualValueTextBox.Text = ClientManager.CurrentSelectedCompTransaction.FormattedCompValue;
                OfferValueActualTextBox.Text = ClientManager.CurrentSelectedCompTransaction.FormattedCompValue;

                OfferValueActualTextBox.Width = 90;
                OfferValueActualTextBox.Margin = new Thickness(-10, 0, 0, 0);
                OfferValueTextBox.Width = 120;
                OfferValueTextBox.Margin = new Thickness(200, 0, 0, 0);

                RedeemActualValueTextBox.Width = 90;
                RedeemActualValueTextBox.Margin = new Thickness(-10, 10, 0, 0);
                RedeemValueTextBox.Width = 120;
                RedeemValueTextBox.Margin = new Thickness(200, 10, 0, 0);

            }
            else
            {
                RedeemActualValueTextBox.Visibility = Visibility.Collapsed;
                OfferValueActualTextBox.Visibility = Visibility.Collapsed;
                OfferValueTextBox.Width = 100;
                OfferValueTextBox.Margin = new Thickness(20, 0, 0, 0);
                RedeemValueTextBox.Width = 100;
                RedeemValueTextBox.Margin = new Thickness(20, 10, 0, 0);
            }


            ClientManager.logEvent(LogLevel.INFO, "uctlRedeemComp.xaml loaded.");
        }

        private DataSet GetCompDetails(long compDetailId)
        {
            DataSet ds = new DataSet();

            ds = clientManager.GetCompDetailsById(compDetailId);

            return ds;
        }

        private void RedeemValueTextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            string curSymbol = ClientManager.CurrentSelectedCompTransaction.CurrencySymbol ?? "";
            string pattern = $"{@"^(["}{curSymbol}{@"]?[\d]*[.]?[\d]{0,"}{App.DecimalScalingLength}{@"})$"}";
            var matches = Regex.Matches((sender as TextBox).Text.Insert((sender as TextBox).SelectionStart, e.Text), pattern);
            e.Handled = !(matches != null && matches.Count == 1 && matches[0].Length > 0);
        }

        private void RedeemValueTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (ClientManager.CurrentSelectedCompTransaction == null) return;
            var curSymbol = ClientManager.CurrentSelectedCompTransaction.CurrencySymbol;
            if (!string.IsNullOrEmpty(curSymbol)
                && !RedeemValueTextBox.Text.Contains(curSymbol))
            {
                RedeemValueTextBox.Text = curSymbol + RedeemValueTextBox.Text;
            }

            var compTransaction = ClientManager.CurrentSelectedCompTransaction;
            var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName.Equals(compTransaction.Bucket, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
            if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric
                 && ClientManager.CurrentSelectedCompTransaction.FormattedCompValue != "N/A")
            {
                bool _isNumericBucket = true;
                decimal _numericBucketCoversionRate = 0;
                string _numericBucketCurrencySymbol = String.Empty;
                var primaryBucketId = (from bucket in bucketViewInfo.BucketInfo
                                       where bucket.IsPrimaryBucket
                                       select bucket.Id)?.FirstOrDefault();
                var bucketInfo = ClientManager.BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                if (bucketInfo != null)
                {
                    _numericBucketCoversionRate = bucketInfo.ConversionRate ?? 1;
                    _numericBucketCurrencySymbol = bucketInfo.ConversionCurrencySymbol;
                }
                if (!string.IsNullOrEmpty(RedeemValueTextBox.Text))
                {
                    decimal amt = Convert.ToDecimal(RedeemValueTextBox.Text);
                    string res = GetFormattedAmount(amt * _numericBucketCoversionRate, compTransaction.DataPrecision, compTransaction.CurrencySymbol);

                    if (compTransaction.TransactionInitiator.Equals(TransactionInitiatorsEnum.CompItem.GetDescription(), StringComparison.InvariantCultureIgnoreCase) && _isNumericBucket)
                    {
                        RedeemActualValueTextBox.Text = $"{_numericBucketCurrencySymbol}{res}";
                    }
                }
            }
        }

        private string GetFormattedAmount(decimal amount, short precision, string currencySymbol)
        {
            string formattedAmount = string.Empty;
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            amount = (Math.Truncate(step * amount)) / step;
            if (amount >= 0)
            {
                formattedAmount = string.Format("{0}{1}", currencySymbol?.ToString() ?? string.Empty, amount.ToString(decimalFormat));
            }
            else
            {
                amount = -amount;
                formattedAmount = string.Format("({0}{1})", currencySymbol?.ToString() ?? string.Empty, amount.ToString(decimalFormat));
            }
            return formattedAmount;
        }
        private bool IsValidRedeemAmount(ref string errorMessage)
        {
            bool isError = false;
            bool isValidDecimalValue = true;

            if (ClientManager.CurrentSelectedCompTransaction == null) return false;
            var curSymbol = ClientManager.CurrentSelectedCompTransaction.CurrencySymbol;
            int dataPrecision = ClientManager.CurrentSelectedCompTransaction.DataPrecision;
            var compValue = ClientManager.CurrentSelectedPlayerCompAmount;
            try
            {

                var setPrecision = new NumberFormatInfo() { NumberDecimalDigits = dataPrecision };
                string lblcompvalueMin = $"{curSymbol}{Convert.ToDecimal(0.ToString("N", setPrecision))}";
                string lblMax = $"{curSymbol}{compValue.ToString("N", setPrecision)}";
                string errorMsg1 = "Must be a value between " + lblcompvalueMin + " and " + lblMax;
                string errorMsg2 = string.Empty;

                var amtToRedeem = RedeemValueTextBox.Text;
                var decimalValues = string.Empty;
                if (!string.IsNullOrEmpty(curSymbol)
                    && RedeemValueTextBox.Text.Contains(curSymbol))
                {
                    amtToRedeem = RedeemValueTextBox.Text.Replace(curSymbol, string.Empty);
                }

                if (amtToRedeem.Contains("."))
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
                else if (compValue < amtToRedeemValue)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(compValue) == 0 && amtToRedeemValue != 0)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(compValue) > 0 && amtToRedeemValue <= 0)
                {
                    isError = true;
                }

                if (!isError && decimal.TryParse(decimalValues, out decimal values) && values > 0)
                {
                    isValidDecimalValue = (decimalValues.Length > dataPrecision) ? false : true;
                    isError = (!isValidDecimalValue) ? true : false;
                    errorMsg2 = (dataPrecision.Equals(0))
                        ? "Decimal is not allowed."
                        : $"{dataPrecision} digits allowed after decimal.";
                }
                if (isError && !isValidDecimalValue)
                {
                    errorMessage = errorMsg2;
                    return false;
                }
                else if (isError)
                {
                    errorMessage = errorMsg1;
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemComp IsValidRedeemAmount()-->" + ex.Message);
                return false;
            }
        }

        private void RedeemActualValueTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (ClientManager.CurrentSelectedCompTransaction == null) return;
            var compTransaction = ClientManager.CurrentSelectedCompTransaction;

            var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName.Equals(compTransaction.Bucket, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();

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
            RedeemActualValueTextBox.Text = RedeemActualValueTextBox.Text.Replace(_numericBucketCurrencySymbol, string.Empty);

            if (_isNumericBucket)
            {
                decimal amt = Convert.ToDecimal(RedeemActualValueTextBox.Text);
                amt = amt / _numericBucketCoversionRate;

                RedeemValueTextBox.Text = GetFormattedAmount(amt, compTransaction.DataPrecision, compTransaction.CurrencySymbol);
                RedeemActualValueTextBox.Text = $"{_numericBucketCurrencySymbol}{RedeemActualValueTextBox.Text}";
            }
        }
    }
}
