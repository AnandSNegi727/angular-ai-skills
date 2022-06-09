using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using Infragistics.Controls.Grids;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity;
namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPromotionUnAssignedEvents.xaml
    /// </summary>
    public partial class uctlPromotionUnAssignedEvents : UserControl
    {
        ClientManager clientManager = new ClientManager();

        public uctlPromotionUnAssignedEvents()
        {
            InitializeComponent();

            this.addPlayerAuthPopUp.AuthorizationConfirmed += new uctlAuthorizationBox.authorizationconfirmed(addPlayerAuthPopUp_AuthorizationConfirmed);

            this.addPlayerPromotionPopUp.Ok.MouseLeftButtonUp += new MouseButtonEventHandler(Ok_MouseLeftButtonUp);
            this.addPlayerPromotionPopUp.Cancel.MouseLeftButtonUp += new MouseButtonEventHandler(Cancel_MouseLeftButtonUp);
        }

        void Cancel_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.addPlayerPromotionPopUp.Visibility = Visibility.Hidden;
        }

        void Ok_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                decimal column = 0;
                if (!string.IsNullOrEmpty(this.addPlayerPromotionPopUp.txtHurdleValue.Text))
                {
                    if (!Decimal.TryParse(this.addPlayerPromotionPopUp.txtHurdleValue.Text, out column))
                    {
                        MessageBox.Show("Invalid Hurdle Value.");
                        return;
                    }
                }

                ClientManager.CurrentSelectedPromotionEvent.PrizeCode = this.addPlayerPromotionPopUp.txtPrizeCode.Text;
                ClientManager.CurrentSelectedPromotionEvent.PlayerID = ClientManager.AccountDetails.PlayerId;
                if (this.addPlayerPromotionPopUp.cmbHurdleTypes.SelectedValue != null && Convert.ToInt32(this.addPlayerPromotionPopUp.cmbHurdleTypes.SelectedValue.ToString()) > 0)
                {
                    ClientManager.CurrentSelectedPromotionEvent.HurdleType = Convert.ToInt64(this.addPlayerPromotionPopUp.cmbHurdleTypes.SelectedValue.ToString());
                }

                if (column > 0)
                {
                    ClientManager.CurrentSelectedPromotionEvent.HurdleValue = Convert.ToDecimal(this.addPlayerPromotionPopUp.txtHurdleValue.Text);
                }

                if (!string.IsNullOrEmpty(this.addPlayerPromotionPopUp.txtBarcodeValue.Text))
                {
                    ClientManager.CurrentSelectedPromotionEvent.BarcodeValue = this.addPlayerPromotionPopUp.txtBarcodeValue.Text;
                }

                if (this.addPlayerPromotionPopUp.rdbBlackList.IsChecked.HasValue)
                    ClientManager.CurrentSelectedPromotionEvent.IsBlackListed = this.addPlayerPromotionPopUp.rdbBlackList.IsChecked.Value;
                if (this.addPlayerPromotionPopUp.rdbWhiteList.IsChecked.HasValue)
                    ClientManager.CurrentSelectedPromotionEvent.IsWhiteListed = this.addPlayerPromotionPopUp.rdbWhiteList.IsChecked.Value;

                ClientManager.OverrideType = ClientManager.OverRideType.AddPlayerPromotion;
                this.addPlayerAuthPopUp.Visibility = System.Windows.Visibility.Visible;
                this.addPlayerPromotionPopUp.Visibility = Visibility.Hidden;
                ClientManager.CurrentSelectedPromotionEvent.UniversalPlayerId = ClientManager.AccountDetails.UniversalId;

                this.addPlayerPromotionPopUp.txtBarcodeValue.Text = string.Empty;
                this.addPlayerPromotionPopUp.txtHurdleValue.Text = string.Empty;
                this.addPlayerPromotionPopUp.txtPrizeCode.Text = string.Empty;

            }
            catch (Exception)
            {

            }

        }

        void addPlayerAuthPopUp_AuthorizationConfirmed()
        {

            bool result = clientManager.addPromotionEventToPlayer(ClientManager.CurrentSelectedPromotionEvent);
            string validationMessage = string.Empty;
            if (result)
            {
                validationMessage = "{0} - {1} has been successfully added to {2}";
                BindGrid();
            }
            else
            {
                validationMessage = "{0} - {1} has NOT been successfully added to {2}";
            }

            validationMessage = string.Format(validationMessage, ClientManager.AccountDetails.PlayerName, ClientManager.AccountDetails.UniversalId, ClientManager.CurrentSelectedPromotionEvent.EventName);
            ClientManager.Message = validationMessage;
            ClientManager.PromotionStatusTitle = "Information!";
            this.addPlayerAuthPopUp.PasswordTextBlock.Text = string.Empty;
            this.addPlayerAuthPopUp.ReasonTextBlock.Text = string.Empty;
            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ManagePanels();

                PlayerTitleLabel.Text = ClientManager.AccountDetails.PlayerName;
                PlayerIDTitleLabel.Text = "PLAYERID: " + ClientManager.AccountDetails.UniversalId;

                PromotionName.Text = ClientManager.CurrentSelectedPromotionName;

                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ADDINVITED");

                lbAddPlayerToEventDetails.Visibility = (function != null) ? Visibility.Visible : Visibility.Collapsed;

                BindGrid();

                ClientManager.logEvent(LogLevel.INFO, "uctlPromotionUnAssignedEvents.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionUnAssignedEvents UserControl_Loaded -->" + ex.Message);
            }
        }

        private void BindGrid()
        {
            List<PromotionEvent> promotionEventList = clientManager.GetAvailableUnAssignedPromotionEvents(ClientManager.AccountDetails.PlayerId, ClientManager.CurrentSelectedPromotionId);

            if (promotionEventList.Count == 0)
            {
                NoPlayerPromotions.Content = "No events for promotion";
            }
            else
            {
                promotionEventsXamlGrid.ItemsSource = promotionEventList;
                promotionEventsXamlGrid.Visibility = Visibility.Visible;
                NoPlayerPromotions.Content = string.Empty;
            }

            if (ClientManager.CurrentSelectedPromotionTypeId == 1)
            {
                this.lbAddPlayerToEventDetails.Visibility = System.Windows.Visibility.Hidden;
            }
        }

        private void ManagePanels()
        {
            PromotionHeaderStackPanel.Visibility = Visibility.Visible;
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlPromotionUnAssignedEvents.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionUnAssignedEvents UserControl_Unloaded -->" + ex.Message);
            }

        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionUnAssignedEvents CloseButton_Click -->" + ex.Message);
            }

        }

        private void promotionEventsXamlGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (((XamGrid)sender).ActiveItem != null && ((XamGrid)sender).ActiveItem is PromotionEvent)
            {
                lbAddPlayerToEventDetails.IsEnabled = true;

                ClientManager.CurrentSelectedPromotionEvent = (PromotionEvent)this.promotionEventsXamlGrid.ActiveItem;
                ClientManager.CurrentSelectedPromotionId = ClientManager.CurrentSelectedPlayerPromotion.PromotionID;
                ClientManager.CurrentSelectedPromotionTypeId = ClientManager.CurrentSelectedPlayerPromotion.PromoTypeID;
                ClientManager.CurrentSelectedPromotionName = ClientManager.CurrentSelectedPlayerPromotion.PromotionName;
                ClientManager.CurrentSelectedPlayerPromotion.UniversalPlayerId = ClientManager.AccountDetails.UniversalId;
                ClientManager.CurrentSelectedPlayerPromotion.PlayerID = ClientManager.AccountDetails.PlayerId;
            }

        }

        private void lbAddPlayerToEventDetails_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.addPlayerPromotionPopUp.Visibility = System.Windows.Visibility.Visible;
        }

        private void PromotionName_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ALLPROMOTION);
        }
    }
}
