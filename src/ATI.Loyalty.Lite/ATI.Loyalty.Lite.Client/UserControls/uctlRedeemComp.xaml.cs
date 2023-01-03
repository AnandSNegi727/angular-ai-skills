using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Ati.Buckets.Models.BO.Comp;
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

                var totalCompValue = ClientManager.CurrentSelectedCompTransaction.CompAmount;
                var curSymbol = ClientManager.CurrentSelectedCompTransaction.CurrencySymbol;


                decimal amountToRedeem = 0;
                if (!string.IsNullOrEmpty(curSymbol)
                    && RedeemValueTextBox.Text.Contains(curSymbol))
                {
                    decimal.TryParse(RedeemValueTextBox.Text.Replace(curSymbol, string.Empty), out amountToRedeem);
                }
                else
                {
                    decimal.TryParse(RedeemValueTextBox.Text, out amountToRedeem);
                }

                var remainingCompValue = (totalCompValue - amountToRedeem);
                var redeemComp = new CompIssueReversal()
                {
                    Amount = remainingCompValue,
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
                if (result.Item1)
                {
                    RedeemPanel.Visibility = Visibility.Hidden;
                    OverrideConfirmTextLabel.Text = string.Format("Comp {0} has been redeemed for {1} for Player Id {2}", compItem, RedeemValueTextBox.Text, ClientManager.objPlayerSearch.UniversalPlayerId);
                    OverrideConfirmPanel.Visibility = Visibility.Visible;
                }
                else
                {
                    MessageBox.Show(result.Item2);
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
            OfferValueTextBox.Text = ClientManager.CurrentSelectedCompTransaction.FormattedCompAmount;  //"$" + Decimal.Round(compValue, 2).ToString();
            RedeemValueTextBox.Text = ClientManager.CurrentSelectedCompTransaction.FormattedCompAmount;  // "$" + Decimal.Round(compValue, 2).ToString();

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
            string curSymbol = ClientManager.CurrentSelectedCompTransaction.CurrencySymbol??"";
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
        }

        private bool IsValidRedeemAmount(ref string errorMessage)
        {
            bool isError = false;
            bool isValidDecimalValue = true;

            if (ClientManager.CurrentSelectedCompTransaction == null) return false;
            var curSymbol = ClientManager.CurrentSelectedCompTransaction.CurrencySymbol;
            int dataPrecision = ClientManager.CurrentSelectedCompTransaction.DataPrecision;
            var compValue = ClientManager.CurrentSelectedCompTransaction.CompAmount;
            try
            {

                var setPrecision = new NumberFormatInfo() { NumberDecimalDigits = dataPrecision };
                string lblcompvalueMin = $"{curSymbol}{ Convert.ToDecimal(0.ToString("N", setPrecision)) }";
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

    }
}
