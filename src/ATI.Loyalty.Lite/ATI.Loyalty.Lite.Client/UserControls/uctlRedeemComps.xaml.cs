using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlRedeemComp.xaml
    /// </summary>
    public partial class uctlRedeemComps : UserControl
    {
        ClientManager clientManager = new ClientManager();
        private decimal compValue;
        public uctlRedeemComps()
        {
            InitializeComponent();
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.GoBackToRefreshedParent();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemComp CloseButton_Click -->" + ex.ToString());
            }
        }

        private void lbRedeemOffer_MouseLeftButtonUp(object sender, RoutedEventArgs e)
        {
            try
            {
                string errorMessage = string.Empty;
                string currencySymbol = ClientManager.playerEBTransaction.CurrencySymbol;
                short dataPrecision = ClientManager.playerEBTransaction.DataPrecision;
                string decimalFormat = $"F{ClientManager.playerEBTransaction.DataPrecision}";
                string amtToRedeem = RedeemValueTextBox.Text;
                amtToRedeem = (!string.IsNullOrEmpty(currencySymbol) ? amtToRedeem.Replace(currencySymbol, "") : amtToRedeem).Replace("(", string.Empty).Replace(")", string.Empty);
                int bucketViewId = GetBucketViewId(ClientManager.playerEBTransaction.Bucket);
                long playerId = ClientManager.AccountDetails.PlayerId;
                decimal amt;
                Decimal.TryParse(amtToRedeem, out amt);
                decimal remainingAmount = ClientManager.playerEBTransaction.CompAmount - amt;
                List<Ati.Buckets.Models.BO.PlayerCompTransactionDetail> cd = ClientManager.PlayerTransactionDetail(ClientManager.playerEBTransaction.TransactionID);
                PlayerCompTransactionDetail playerCompTransactionDetail = new PlayerCompTransactionDetail();

                foreach (PlayerCompTransactionDetail transaction in cd)
                {
                    playerCompTransactionDetail = transaction;
                }

                if (ClientManager.CheckDeceasedFlag(playerId)
                || ClientManager.IsTempPlayer(playerId)
                || ClientManager.objPlayerSearch.IsPlayerMerged
                || ClientManager.IsArchivedPlayer(playerId))
                {
                    App.getMessage("DAPPlDeny");
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }

                if (!this.IsRedeemableAmountValid(dataPrecision, currencySymbol, amtToRedeem, amt))
                {
                    return;
                }

                bool result = clientManager.RedeemComp1(bucketViewId, playerId, ClientManager.playerEBTransaction.TransactionID, remainingAmount, ClientManager.PropertyID, ref errorMessage);

                if (result && string.IsNullOrEmpty(errorMessage))
                {
                    RedeemPanel.Visibility = Visibility.Hidden;
                    OverrideConfirmTextLabel.Text = string.Format("Comp {0} has been redeemed for {1}{2} for account {3}", playerCompTransactionDetail.CompItem, currencySymbol, string.IsNullOrWhiteSpace(RedeemActualValueTextBox.Text) ? amt.ToString(decimalFormat) : RedeemActualValueTextBox.Text, ClientManager.objPlayerSearch.UniversalPlayerId);
                    OverrideConfirmPanel.Visibility = Visibility.Visible;
                }
                else
                {
                    MessageBox.Show(errorMessage);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemComp lbRedeemOffer_MouseLeftButtonUp -->" + ex.Message);
            }
        }

        private bool IsRedeemableAmountValid(short dataPrecision, string currencySymbol, string amtToRedeem, decimal amt)
        {
            bool isError = false;
            bool isValidDecimalValue = true;
            string errorMsg2 = string.Empty;
            string finalErrorMessage = string.Empty;
            var decimalValues = string.Empty;
            string lowestAmount = FormatUtility.GetFormattedAmount(0, dataPrecision, currencySymbol);
            string errorMsg1 = $"Must be a value between {lowestAmount} and {ClientManager.playerEBTransaction.FormattedCompAmount}";
            if (amtToRedeem.Contains('.'))
            {
                var startIndex = (amtToRedeem.IndexOf('.') + 1);
                var length = amtToRedeem.Length - startIndex;
                decimalValues = amtToRedeem.Substring(startIndex, length);
            }

            if (amt < 0)
            {
                isError = true;
            }
            else if (ClientManager.playerEBTransaction.CompAmount < amt)
            {
                isError = true;
                RedeemValueTextBox.Background = Brushes.Blue;
                RedeemValueTextBox.Foreground = Brushes.White;
            }
            else if (ClientManager.playerEBTransaction.CompAmount == 0 && amt != 0)
            {
                isError = true;
            }
            else if (ClientManager.playerEBTransaction.CompAmount > 0 && amt <= 0)
            {
                isError = true;
                RedeemValueTextBox.Background = Brushes.Blue;
                RedeemValueTextBox.Foreground = Brushes.White;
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
                finalErrorMessage = errorMsg2;
            }
            else if (isError)
            {
                finalErrorMessage = errorMsg1;
            }

            isError = !string.IsNullOrWhiteSpace(finalErrorMessage);
            if (isError)
            {
                RedeemPanel.Visibility = Visibility.Collapsed;
                OverrideConfirmTextLabelforHeader.Text = string.Format("Amount to Redeem needs to meet the following criteria:");
                OverrideConfirmTextLabel.Text = finalErrorMessage;
                OverrideConfirmPanel.Visibility = Visibility.Visible;
            }

            return !isError;
        }

        private void lbCancel_MouseLeftButtonUp(object sender, RoutedEventArgs e)
        {
            try
            {
                this.GoBackToRefreshedParent();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemComp CloseButton_Click -->" + ex.ToString());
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
            if (this.Visibility != Visibility.Visible)
                return;
            RedeemPanel.Visibility = Visibility.Visible;
            OverrideConfirmTextLabel.Text = string.Empty;
            OverrideConfirmTextLabelforHeader.Text = string.Empty;
            OverrideConfirmPanel.Visibility = Visibility.Collapsed;
            RedeemValueTextBox.Background = Brushes.White;
            RedeemValueTextBox.Foreground = Brushes.Black;
            PlayerCompTransactionDetail transaction = ClientManager.PlayerTransactionDetail(ClientManager.playerEBTransaction.TransactionID).FirstOrDefault();

            var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName == ClientManager.playerEBTransaction.Bucket).FirstOrDefault();

            if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric
                && ClientManager.playerEBTransaction.FormattedCompValue != "N/A")
            {
                RedeemActualValueTextBox.Visibility = Visibility.Visible;
                OfferValueActualTextBox.Visibility = Visibility.Visible;
                RedeemActualValueTextBox.Text = ClientManager.playerEBTransaction.FormattedCompValue;
                OfferValueActualTextBox.Text = ClientManager.playerEBTransaction.FormattedCompValue;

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

            if (transaction != null)
            {
                compValue = Convert.ToDecimal(transaction.CompValue);
                RedeemTextLabel.Text = string.Format("Click OK to redeem {0} for {1} or Cancel to return to the previous screen.", transaction.CompItem, ClientManager.objPlayerSearch.UniversalPlayerId);
                OfferValueTextBox.Text = ClientManager.playerEBTransaction.FormattedCompAmount;
                RedeemValueTextBox.Text = ClientManager.playerEBTransaction.FormattedCompAmount;
                RedeemValueTextBox.IsEnabled = compValue == 0 ? false : true;
            }

            ClientManager.logEvent(LogLevel.INFO, "uctlRedeemComp.xaml loaded.");
        }

        private DataSet GetCompDetails(long compDetailId)
        {
            DataSet ds = new DataSet();

            ds = clientManager.GetCompDetailsById(compDetailId);

            return ds;
        }

        private void DecimalOnly(System.Object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = IsTextDecimal(e.Text, sender);
        }

        private static bool IsTextDecimal(string decInput, Object e)
        {
            bool firstmatch;
            decimal decValue;
            bool result = false;
            firstmatch = decimal.TryParse(decInput, out decValue);
            if (firstmatch)
            {
                result = false;
            }
            else
            {
                if (decInput.EndsWith("."))
                {
                    if (((System.Windows.Controls.TextBox)(e)).Text.Contains("."))
                        result = true;
                    else
                        result = false;
                }
                else
                {
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Get bucket view id by bucket name
        /// </summary>
        /// <param name="bucketName"></param>
        /// <returns></returns>
        private int GetBucketViewId(string bucketName)
        {
            return ClientManager.BucketViewInfoCollection.Where(x => x.Name.Equals(bucketName, StringComparison.InvariantCultureIgnoreCase)).Select(y => y.Id).FirstOrDefault();

        }

        private void GoBackToRefreshedParent()
        {
            var parentControl = ((this.Parent as FrameworkElement).Parent as FrameworkElement).Parent;
            UIHelper.RemoveComponent(parentControl);
            this.Visibility = Visibility.Collapsed;
            UIHelper.LoadComponent(parentControl, UIHelper.DISCRETIONARYCOMPTRANSACTIONS);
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
                decimal amt = Convert.ToDecimal(RedeemValueTextBox.Text);
                string res = FormatUtility.GetFormattedAmount(amt * _numericBucketCoversionRate, compTransaction.DataPrecision, compTransaction.CurrencySymbol);



                if (compTransaction.TransactionInitiator.Equals(TransactionInitiatorsEnum.CompItem.GetDescription(), StringComparison.InvariantCultureIgnoreCase) && _isNumericBucket)
                {
                    RedeemActualValueTextBox.Text = $"{_numericBucketCurrencySymbol}{res}";
                }
            }
        }
    }
}
