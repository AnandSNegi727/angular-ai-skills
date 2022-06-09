using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerPromotion.xaml
    /// </summary>
    public partial class uctlPlayerPromotion : UserControl
    {
        ClientManager clientManager = new ClientManager();
        static bool _Deceased = false;
        static bool _IsTempPlayer = false;

        public uctlPlayerPromotion()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ManagePanels();

                PlayerTitleLabel.Text = ClientManager.AccountDetails.PlayerName;
                PlayerIDTitleLabel.Text = "PLAYERID: " + ClientManager.AccountDetails.UniversalId;

                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VIEWINVITED");
                LblAddActiveOffer.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;
                LblAddActiveOfferPlus.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                List<PlayerPromotion> playerPromotionList = clientManager.GetPlayerPromotions(ClientManager.AccountDetails.UniversalId);

                if (playerPromotionList.Count == 0)
                {
                    NoPlayerPromotions.Content = "No promotions for player";
                }
                else
                {
                    playerPromotionsXamlGrid.ItemsSource = playerPromotionList;
                    playerPromotionsXamlGrid.Visibility = Visibility.Visible;
                    NoPlayerPromotions.Content = string.Empty;
                }

                _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
                _IsTempPlayer = ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId);
                
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerPromotion.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPromotion UserControl_Loaded -->" + ex.Message);
            }

        }

        private void ManagePanels()
        {
            AddActivePromotionStackPanel.Visibility = Visibility.Visible;
           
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

        private void playerOffersXamlGrid_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            

        }

        private void LblAddActivePromotion_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_Deceased || _IsTempPlayer)
            {
                App.getMessage("DAPPlDeny");
                ClientManager.Message = string.Format("Function not allowed due to account status");
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return;
            }

            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ALLPROMOTION);
        }

        private void lbViewPromotionDetails_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                PlayerPromotion selectedPromotion = (PlayerPromotion)this.playerPromotionsXamlGrid.ActiveItem;
                ClientManager.CurrentSelectedPlayerPromotion = selectedPromotion;
                ClientManager.CurrentSelectedPromotionId = selectedPromotion.PromotionID;
                ClientManager.CurrentSelectedPromotionTypeId = selectedPromotion.PromoTypeID;
                ClientManager.CurrentSelectedPromotionName = selectedPromotion.PromotionName;
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PROMOTION);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPromotion UserControl_Loaded -->" + ex.Message);
            }
        }

        private void playerOffersXamlGrid_CellClicked(object sender, CellClickedEventArgs e)
        {
            if (e.Cell.Column.HeaderText.Equals("Restricted"))
            {
                
            }
        }
    }
}
