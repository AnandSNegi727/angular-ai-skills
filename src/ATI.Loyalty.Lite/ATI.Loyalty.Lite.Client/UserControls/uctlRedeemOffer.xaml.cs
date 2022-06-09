using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using static ATI.Loyalty.Lite.Client.Resources.Resource;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlAdjustMomentumDollars.xaml
    /// </summary>
    public partial class uctlRedeemOffer : UserControl
    {
        private const string OFFERCRITERIA_1 = "Offer redeem needs to meet following criteria:\n";
        private const string OFFERCRITERIA_2 = "1. Non-zero number in range from -9999999.99 to 9999999.99\n";
        private const string OFFERCRITERIA_3 = "2. Up to 2 digits after decimal point";
        private const string SC_OVERRIDEREDEEMPLAYER = "SC_OVERRIDEREDEEMPLAYERVALUE";
        private const string REASON = "Reason";
        private const string REASONCODEID = "ReasonCodeId";
        private const string UNAUTHORIZED_REDEEM_HIGHERVALUE = "You are not authorized to redeem higher value than offer value.";
        private const string DAPPROPOVERRIDE = "DAPPROPOVERRIDE";
        private const string OFFER_REDEEMED = "Offer {0} has been redeemed for {1} for account {2}";
        private const string PLAYER_PROP_DAPPED = "Player is Property Dapped at this property. Offer Redemption Failed";
        private const string SOMETHIG_WENT_WRONG = "Something went wrong when redeeming offer.";
        private const string ERROR_IN_REDEEM_OFFER = "Error in  uctlRedeemOffer lbRedeemOffer_MouseLeftButtonUp";
        private const string LOGIN_NAME_REQUIRED = "Login name required.";
        private const string LOGIN_NAME_MUSTBE_DIFFERENT = "Login name must be different from current user.";
        private const string PASSWORD_REQUIRED = "Password required.";
        private const string REASON_REQUIRED = "Reason required.";
        private const string INVALID_PASSWORD = "Invalid password.";
        private const string ERROR_LBOVERRIDE_MOUSELEFTUP = "Error in  uctlRedeemOffer lbOverride_MouseLeftButtonUp";
        private const string AMOUNT_TO_REDEEM_TEXT = "Amount to Redeem{0}:";
        ClientManager clientManager = new ClientManager();
        private decimal offerValue;
        string offerName;
        Offer objOfferDetails = null;

        public uctlRedeemOffer()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemOffer CloseButton_Click");
            }
        }

        private void lbRedeemOffer_MouseLeftButtonUp(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ClientManager.IsTextNumeric(RedeemValueTextBox.Text))
                {
                    RedeemValueTextBox.Background = Brushes.Blue;
                    RedeemValueTextBox.Foreground = Brushes.White;

                    //message also shown for uctlAdjustChoiceCredits and uctlAdjustStatusPoints
                    string message = OFFERCRITERIA_1;
                    message += OFFERCRITERIA_2;
                    message += OFFERCRITERIA_3;
                    MessageBox.Show(message);
                    return;
                }
                if (offerValue < Convert.ToDecimal(RedeemValueTextBox.Text))
                {
                    ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_OVERRIDEREDEEMPLAYER);
                    if (function != null)
                    {
                        RedeemPanel.Visibility = Visibility.Collapsed;
                        OverridePanel.Visibility = Visibility.Visible;

                        Reason.ItemsSource = clientManager.getOfferReasonCodes();
                        Reason.DisplayMemberPath = REASON;
                        Reason.SelectedValuePath = REASONCODEID;
                    }
                    else
                        MessageText.Text = UNAUTHORIZED_REDEEM_HIGHERVALUE;

                    return;
                }
                ADGroupFunctions function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == DAPPROPOVERRIDE);
                bool IsDapOverride = function1 != null ? true : false;
                long result = clientManager.RedeemOffer(Convert.ToInt64(ClientManager.CurrentSelectedPlayerOfferId), Convert.ToDecimal(RedeemValueTextBox.Text),
                     ClientManager.LogedInUser, null, ClientManager.PropertyID, null, null, null, null, ClientManager.Source, ClientManager.PropertyID, ClientManager.LogedInUser, IsDapOverride);
                if (result > 0)
                {
                    RedeemPanel.Visibility = Visibility.Hidden;
                    OverrideConfirmTextLabel.Text = string.Format(OFFER_REDEEMED, offerName, clientManager.GetFormatedOfferBalance(objOfferDetails.OfferType, Convert.ToDecimal(RedeemValueTextBox.Text)), ClientManager.objPlayerSearch.UniversalPlayerId);
                    OverridePanel.Visibility = Visibility.Collapsed;
                    OverrideConfirmPanel.Visibility = Visibility.Visible;
                    //UIHelper.LoadComponent(this.Parent, UIHelper.PLAYEROFFERS);
                }
                else if (result == -1)
                {
                    ClientManager.Message = string.Format(PLAYER_PROP_DAPPED);
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    
                }
                else
                {
                    ClientManager.Message = ERROR_MESSAGE;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, ERROR_IN_REDEEM_OFFER);
            }
        }

        private void lbOverride_MouseLeftButtonUp(object sender, RoutedEventArgs e)
        {

            try
            {
                if (UserName.Text.Trim() == string.Empty)
                {
                    OverrideMessageText.Text = LOGIN_NAME_REQUIRED;
                    return;
                }
                if (UserName.Text.Trim() == App.UserName)
                {
                    OverrideMessageText.Text = LOGIN_NAME_MUSTBE_DIFFERENT;
                    return;
                }
                if (Password.Password.Trim() == string.Empty)
                {
                    OverrideMessageText.Text = PASSWORD_REQUIRED;
                    return;
                }
                if (Reason.SelectedIndex == -1)
                {
                    OverrideMessageText.Text = REASON_REQUIRED;
                    return;
                }
                bool validated = clientManager.validateUser(UserName.Text, Password.Password.Trim(), App.DomainName);

                if (!validated)
                {
                    MessageBox.Show(INVALID_PASSWORD);
                    return;
                }
                else
                {
                    ClientManager.ValidatePasswordEntered = true;
                }
                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == DAPPROPOVERRIDE);
                bool IsDapOverride = function != null ? true : false;
                long result = clientManager.RedeemOffer(Convert.ToInt64(ClientManager.CurrentSelectedPlayerOfferId), Convert.ToDecimal(RedeemValueTextBox.Text), ClientManager.LogedInUser, null, ClientManager.PropertyID, UserName.Text, Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), ClientManager.PropertyID, Convert.ToInt64(Reason.SelectedValue),
                     ClientManager.Source, ClientManager.PropertyID, ClientManager.LogedInUser, IsDapOverride);
                if (result > 0)
                {
                    RedeemPanel.Visibility = Visibility.Hidden;
                    OverrideConfirmTextLabel.Text = string.Format(OFFER_REDEEMED, offerName, clientManager.GetFormatedOfferBalance(objOfferDetails.OfferType, Convert.ToDecimal(RedeemValueTextBox.Text)), ClientManager.objPlayerSearch.UniversalPlayerId);
                    OverridePanel.Visibility = Visibility.Collapsed;
                    OverrideConfirmPanel.Visibility = Visibility.Visible;
                    //UIHelper.LoadComponent(this.Parent, UIHelper.PLAYEROFFERS);
                }
                else if (result == -1)
                {
                    ClientManager.Message = string.Format(PLAYER_PROP_DAPPED);
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return;
                }
                else
                {
                    ClientManager.Message = ERROR_MESSAGE;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, ERROR_LBOVERRIDE_MOUSELEFTUP);
            }
        }

        private void lbCancelOverride_MouseLeftButtonUp(object sender, RoutedEventArgs e)
        {
            try
            {
                RedeemPanel.Visibility = Visibility.Visible;
                OverridePanel.Visibility = Visibility.Collapsed;
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemOffer lbCancelOverride_MouseLeftButtonUp");
            }
        }

        private void lbCancel_MouseLeftButtonUp(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
                UIHelper.LoadComponent(this.Parent, UIHelper.PLAYEROFFERS);
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemOffer CloseButton_Click");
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
                ClientManager.logEvent(LogLevel.INFO, "uctlRedeemOffer.xaml unloaded.");
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemOffer UserControl_Unloaded");
            }
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }

            if (this.Visibility != Visibility.Visible)
                return;

            RedeemPanel.Visibility = Visibility.Visible;
            OverridePanel.Visibility = Visibility.Collapsed;

            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITREDEEMPLAYEROFFERVALUE");
            if (function != null)
                RedeemValueTextBox.IsReadOnly = false;
            else
                RedeemValueTextBox.IsReadOnly = true;

            objOfferDetails = clientManager.GetOfferDetails(ClientManager.CurrentSelectedOfferMasterId, ClientManager.CurrentSelectedPlayerOfferId);
            var availableAmount = clientManager.GetFormatedOfferBalanceDetails(objOfferDetails.OfferType, objOfferDetails.AvailableAmount.GetValueOrDefault());
            offerValue = objOfferDetails.AvailableAmount.GetValueOrDefault();
            offerName = string.IsNullOrEmpty(objOfferDetails.OfferName) ? string.Empty : objOfferDetails.OfferName;
            RedeemTextLabel.Text = string.Format("Click Redeem to redeem {0} for {1} or Cancel to return to the previous screen.", offerName, ClientManager.objPlayerSearch.UniversalPlayerId);

            OfferValueTextBox.Text = availableAmount.Item1;
            RedeemValueTextBox.Text = availableAmount.Item3;
            AmountToRedeemLabel.Text = string.Format(AMOUNT_TO_REDEEM_TEXT, string.IsNullOrWhiteSpace(availableAmount.Item2) ? string.Empty : $" ({availableAmount.Item2})");
            ClientManager.logEvent(LogLevel.INFO, "uctlOfferDetails.xaml loaded.");
        }
    }
}
