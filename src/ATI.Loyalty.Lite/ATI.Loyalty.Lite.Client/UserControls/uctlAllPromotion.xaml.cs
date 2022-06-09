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
    /// Interaction logic for uctlAllPromotion.xaml
    /// </summary>
    public partial class uctlAllPromotion : UserControl
    {
        ClientManager clientManager = new ClientManager();
        public uctlAllPromotion()
        {
            InitializeComponent();

            this.addPlayerPromotionPopUp.Ok.MouseLeftButtonUp += new MouseButtonEventHandler(Ok_MouseLeftButtonUp);
            this.addPlayerPromotionPopUp.Cancel.MouseLeftButtonUp += new MouseButtonEventHandler(Cancel_MouseLeftButtonUp);

            this.addPlayerAuthPopUp.AuthorizationConfirmed += new uctlAuthorizationBox.authorizationconfirmed(addPlayerAuthPopUp_AuthorizationConfirmed);
        }

        void addPlayerAuthPopUp_AuthorizationConfirmed()
        {
            bool result = clientManager.addPromotionToPlayer(ClientManager.CurrentSelectedPlayerPromotion);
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

            addPlayerAuthPopUp.PasswordTextBox.Clear();
            addPlayerAuthPopUp.ReasonTextBlock.Text = string.Empty;

            validationMessage = string.Format(validationMessage, ClientManager.AccountDetails.PlayerName, ClientManager.AccountDetails.UniversalId, ClientManager.CurrentSelectedPlayerPromotion.PromotionName);
            ClientManager.Message = validationMessage;
            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
        }

        void Cancel_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.addPlayerPromotionPopUp.Visibility = Visibility.Hidden;
        }

        void Ok_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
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

            ClientManager.CurrentSelectedPlayerPromotion.PrizeCode = this.addPlayerPromotionPopUp.txtPrizeCode.Text;
            if (this.addPlayerPromotionPopUp.cmbHurdleTypes.SelectedValue != null && Convert.ToInt64(this.addPlayerPromotionPopUp.cmbHurdleTypes.SelectedValue.ToString()) > 0)
            {
                ClientManager.CurrentSelectedPlayerPromotion.HurdleType = Convert.ToInt64(this.addPlayerPromotionPopUp.cmbHurdleTypes.SelectedValue.ToString());
            }
            
            if(column > 0)
            {
                ClientManager.CurrentSelectedPlayerPromotion.HurdleValue = Convert.ToDecimal(this.addPlayerPromotionPopUp.txtHurdleValue.Text);
            }

            if (!string.IsNullOrEmpty(this.addPlayerPromotionPopUp.txtBarcodeValue.Text))
            {
                ClientManager.CurrentSelectedPlayerPromotion.BarcodeValue = this.addPlayerPromotionPopUp.txtBarcodeValue.Text;
            }

            if (this.addPlayerPromotionPopUp.rdbBlackList.IsChecked.Value)
                ClientManager.CurrentSelectedPlayerPromotion.IsBlackListed = true;
            if (this.addPlayerPromotionPopUp.rdbWhiteList.IsChecked.Value)
                ClientManager.CurrentSelectedPlayerPromotion.IsBlackListed = false;


            ClientManager.CurrentSelectedPlayerPromotion.UniversalPlayerId = ClientManager.AccountDetails.UniversalId;

            ClientManager.OverrideType = ClientManager.OverRideType.AddPlayerPromotion;
            this.addPlayerAuthPopUp.Visibility = System.Windows.Visibility.Visible;
            this.addPlayerPromotionPopUp.Visibility = Visibility.Hidden;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ManagePanels();

                PlayerTitleLabel.Text = ClientManager.AccountDetails.PlayerName;
                PlayerIDTitleLabel.Text = "PLAYERID: " + ClientManager.AccountDetails.UniversalId;

                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ADDINVITED");

                lbAddPlayerToActivePromotion.Visibility = (function != null) ? Visibility.Visible : Visibility.Collapsed;

                BindGrid();

                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerPromotion.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPromotion UserControl_Loaded -->" + ex.Message);
            }

        }

        private void ManagePanels()
        {
            AllPromotionHeaderStackPanel.Visibility = Visibility.Visible;
        }

        private void BindGrid()
        {

            List<PlayerPromotion> promotionList = clientManager.GetAvailableUnAssignedPromotions((int)ClientManager.AccountDetails.PlayerId);
            if (promotionList != null && promotionList.Count > 0)
            {
                playerOffersXamlGrid.ItemsSource = clientManager.GetAvailableUnAssignedPromotions((int)ClientManager.AccountDetails.PlayerId);
            }
            else
            {
                lbAddPlayerToActivePromotion.IsEnabled = false;
                lbViewPromotionDetails.Visibility = System.Windows.Visibility.Hidden;
                NoPlayerPromotions.Content = "No promotions found for the player";
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerPromotion.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPromotion UserControl_Unloaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPromotion CloseButton_Click -->" + ex.Message);
            }
        }

        private void lbAddPlayerToActivePromotion_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.addPlayerPromotionPopUp.Visibility = System.Windows.Visibility.Visible;
        }

        private void lbViewPromotionDetails_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.UNASSIGNEDPROMOTIONEVENTS);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllPromotions lbViewPromotionDetails_MouseLeftButtonUp -->" + ex.Message);
            }
        }

        private void playerOffersXamlGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (((XamGrid)sender).ActiveItem != null && ((XamGrid)sender).ActiveItem is PlayerPromotion)
            {
                lbAddPlayerToActivePromotion.IsEnabled = true;
                lbViewPromotionDetails.Visibility = System.Windows.Visibility.Hidden;
                ClientManager.CurrentSelectedPlayerPromotion =  (PlayerPromotion)this.playerOffersXamlGrid.ActiveItem;
                ClientManager.CurrentSelectedPromotionId = ClientManager.CurrentSelectedPlayerPromotion.PromotionID;
                ClientManager.CurrentSelectedPromotionTypeId = ClientManager.CurrentSelectedPlayerPromotion.PromoTypeID;
                ClientManager.CurrentSelectedPromotionName = ClientManager.CurrentSelectedPlayerPromotion.PromotionName;
                ClientManager.CurrentSelectedPlayerPromotion.UniversalPlayerId = ClientManager.AccountDetails.UniversalId;
                ClientManager.CurrentSelectedPlayerPromotion.PlayerID = ClientManager.AccountDetails.PlayerId;

                if (ClientManager.CurrentSelectedPlayerPromotion.PromoTypeID == 5)
                {
                    lbViewPromotionDetails.Visibility = System.Windows.Visibility.Visible;
                }
            }
        }
    }
}
