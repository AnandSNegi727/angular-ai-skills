using ATI.Loyalty.Lite.Client.BusinessLogics;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlChoiceCompTransactions.xaml
    /// </summary>
    public partial class uctlChoiceCompTransactions : UserControl
    {
        #region constraint Declaration
        private const string ISSUE = "ISSUE";
        private const string REDEEM = "REDEEM";
        private const string VOID = "VOID";
        /// <summary>
        /// The dap player deny
        /// </summary>
        private const string DAP_PLAYER_DENY = "DAPPlDeny";
        #endregion
        ClientManager clientmanger = new ClientManager();
        CommonBusiness _common = new CommonBusiness();
        public uctlChoiceCompTransactions()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlChoiceCompTransactions CloseButton_Click -->" + ex.Message);
            }

        }
        /// <summary>
        /// Handles the Loaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                DialogTitleLabel.Text = string.Format("{0} TRANSACTIONS", App.DisplayComp.BucketName.ToUpper());
                List<ChoiceCompTransactions> compTransactions = new List<ChoiceCompTransactions>();
                if (compTransactions.Count == 0)
                {
                    App.getMessage("NoChCmTr");//This message has to be changed
                    ChoiceCompTransactionsxamGrid.Visibility = Visibility.Hidden;
                    ClientManager.Message = string.Format(ClientManager.Message, App.DisplayComp.BucketName);
                    NoChoiceCompTransactions.Content = ClientManager.Message;
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                else
                {
                    ChoiceCompTransactionsxamGrid.ItemsSource = compTransactions.Select(u => new ChoiceCompTransactions()
                    {
                        CompAmount = u.CompAmount,
                        CompCostDisplay = u.CompCost != 0 ? ((u.CompAmount < 0) ? "(" + _common.CurrencySymbol() + (u.CompCost * (-1)).ToString(System.Globalization.CultureInfo.GetCultureInfo("en-us")) + ")" : _common.CurrencySymbol() + u.CompCost.ToString(System.Globalization.CultureInfo.GetCultureInfo("en-us"))) : _common.CurrencySymbol() + u.CompCost,
                        CompDescription = u.CompDescription,
                        CompDetailId = u.CompDetailId,
                        CompReasonCode = u.CompReasonCode,
                        CompStatus = u.CompStatus,
                        CostToPlayerDisplay = u.CostToPlayer != 0 ? ((u.CostToPlayer < 0) ? "(" + _common.CurrencySymbol() + (u.CostToPlayer * (-1)).ToString(System.Globalization.CultureInfo.GetCultureInfo("en-us")) + ")" : _common.CurrencySymbol() + u.CostToPlayer.ToString(System.Globalization.CultureInfo.GetCultureInfo("en-us"))) : _common.CurrencySymbol() + u.CostToPlayer,
                        OutletDescription = u.OutletDescription,
                        PropertyDescription = u.PropertyDescription,
                        TransactionDate = u.TransactionDate,
                        Type = u.Type,
                        Voidable = u.Voidable,
                        VoidableVisible = u.VoidableVisible,
                        TransDate = u.TransDate
                    });

                    ChoiceCompTransactionsxamGrid.Visibility = Visibility.Visible;
                    NoChoiceCompTransactions.Content = "";
                }
                ClientManager.logEvent(LogLevel.INFO, "uctlChoiceCompTransactions.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlChoiceCompTransactions UserControl_Loaded -->" + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlChoiceCompTransactions.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlChoiceCompTransactions UserControl_Unloaded -->" + ex.Message);
            }

        }

        /// <summary>
        /// Handles the OnClick event of the BtnCompRedeem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnCompRedeem_OnClick(object sender, RoutedEventArgs e)
        {
            if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.objPlayerSearch.IsPlayerMerged)
            {
                App.getMessage(DAP_PLAYER_DENY);
                ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }
            else if (UIHelper.ValidatePlayerRestriction(Restrictions.RedeemComp, this.Parent))
            {
                return;
            }
            else
            {
                RedeemComp.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Handles the Click event of the VoidableButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void VoidableButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.objPlayerSearch.IsPlayerMerged)
            {
                App.getMessage(DAP_PLAYER_DENY);
                ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }
            else if (UIHelper.ValidatePlayerRestriction(Restrictions.VoidBucketTransaction, this.Parent))
            {
                return;
            }
            else
            {
                ChoiceCompTransactions Comp = (ChoiceCompTransactions)this.ChoiceCompTransactionsxamGrid.ActiveItem;
                ClientManager.Comps = Comp;
                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_REDEEMCOMP");
                function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VOIDCOMP");
                if (function != null)
                {
                    if (Comp.Voidable)
                    {
                        try
                        {
                            ConfirmBox.DialogTitleLabel.Text = "Void Comp";

                            ClientManager.VoidCompAmount = string.Format("for {0}", Decimal.Round(Comp.CompAmount, 2));
                            ClientManager.VoidOutletDesc = string.Format("at {0}", Comp.OutletDescription);
                            ClientManager.VoidTransactionDate = string.Format("on {0}", Comp.TransactionDate.ToShortDateString());
                            ClientManager.VoidCompDesc = string.Format("{0}", Comp.CompDescription);
                            ClientManager.ConfirmVoidUpdateMessage = string.Format("Click Void button below to void the following comp transaction, or Cancel to close this window and return to your previous screen.");
                            ConfirmBox.Visibility = Visibility.Visible;
                        }
                        catch (Exception ex)
                        {
                            ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlChoiceCompTransactions VoidableButton_Click -->" + ex.ToString());
                        }
                    }
                }
            }
        }

        private void Comps_Clicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            ChoiceCompTransactions Comp = (ChoiceCompTransactions)this.ChoiceCompTransactionsxamGrid.ActiveItem;
            ClientManager.Comps = Comp;
            ClientManager.IsCompViewDetails = true;
            ADGroupFunctions function = new ADGroupFunctions();
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VOIDCOMP");
            if (function != null)
            {
                if (e.Cell.Column.HeaderText.Equals("Voidable"))
                {
                    if (Comp.Voidable)
                    {
                        try
                        {
                            ConfirmBox.DialogTitleLabel.Text = "Void Comp";

                            ClientManager.VoidCompAmount = string.Format("for {0}", Decimal.Round(Comp.CompAmount, 2));
                            ClientManager.VoidOutletDesc = string.Format("at {0}", Comp.OutletDescription);
                            ClientManager.VoidTransactionDate = string.Format("on {0}", Comp.TransactionDate.ToShortDateString());
                            ClientManager.VoidCompDesc = string.Format("{0}", Comp.CompDescription);
                            ConfirmBox.Visibility = Visibility.Visible;
                        }
                        catch (Exception ex)
                        {
                            ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlChoiceCompTransactions Comps_Clicked -->" + ex.Message);
                        }
                    }
                }
            }

            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_REDEEMCOMP");
            if (function != null)
            {
                if ((Comp.CompStatus == "ISSUE") && Comp.CompAmount >= 0 && Comp.TransDate <= DateTime.Now)
                {
                    btnCompRedeem.IsEnabled = true;
                    btnCompRedeem.Background = System.Windows.Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
                    btnCompRedeem.Foreground = Brushes.White;
                }
                else
                {
                    btnCompRedeem.IsEnabled = false;
                    btnCompRedeem.Background = Brushes.Silver;
                    btnCompRedeem.Foreground = Brushes.Black;

                }
            }
            else
            {
                btnCompRedeem.IsEnabled = false;
                btnCompRedeem.Background = Brushes.Silver;
                btnCompRedeem.Foreground = Brushes.Black;
            }
            if (btnViewCompDetail.IsEnabled == false)
            {
                btnViewCompDetail.IsEnabled = true;
                btnViewCompDetail.Background = System.Windows.Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
                btnViewCompDetail.Foreground = Brushes.White;
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            ClientManager.OverrideType = ClientManager.OverRideType.VoidBucketBalance;
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (ConfirmBox.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = false;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlChoiceCompTransactions ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }
        private void AuthorizationBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

            try
            {
                if (AuthorizationBox.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = true;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlChoiceCompTransactions AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        private void ConfirmBoxRemove_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

            if (ConfirmBoxRemove.Visibility == Visibility.Hidden)
            {
                UIHelper.LoadComponent(this.Parent, UIHelper.CHOICECOMPTRANSACTIONS);
            }
            else
            {
                ConfirmBoxRemove.DialogTitleLabel.Text = "Information";
                ConfirmBoxRemove.MessageTextBlock.Text = string.Format("Comp voided for player {0}", ClientManager.AccountDetails.PlayerName);
            }
        }

        /// <summary>
        /// AuthorizationBox Authorization Confirmed
        /// </summary>
        private void AuthorizationBox_AuthorizationConfirmed()
        {
            ChoiceCompTransactions Comp = (ChoiceCompTransactions)this.ChoiceCompTransactionsxamGrid.ActiveItem;

            if (Comp != null)
            {
                if (Comp.CompStatus.ToUpper() == ISSUE || Comp.CompStatus.ToUpper() == REDEEM)
                {
                    clientmanger.VoidComp(Comp.CompDetailId, VOID, ClientManager.LogedInUser, Comp.Type, ClientManager.AccountDetails.PlayerId, ClientManager.PropertyID, ClientManager.ValidateComments, ClientManager.ConfirmReasonCodeId);
                }
                ConfirmBoxRemove.Visibility = Visibility.Visible;
            }
        }

        private void btnViewCompDetail_Click(object sender, RoutedEventArgs e)
        {
            ViewCompDetails.Visibility = Visibility.Visible;
        }
    }
}
