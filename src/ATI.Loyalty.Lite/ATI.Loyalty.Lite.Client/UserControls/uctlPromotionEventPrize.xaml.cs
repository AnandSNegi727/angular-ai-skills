using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using Infragistics.Controls.Grids;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPromotionEventPrize.xaml
    /// </summary>
    public partial class uctlPromotionEventPrize : UserControl
    {
        ClientManager clientManager = new ClientManager();

        public uctlPromotionEventPrize()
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

                PromotionName.Text = ClientManager.CurrentSelectedPromotionName;
                Arrow1.Text = "  >  ";
                PromotionEventName.Text = ClientManager.CurrentSelectedPromotionEventName;
                Arrow2.Text = "  >  ";
                PromotionEventPrizeName.Text = ClientManager.CurrentSelectedPromotionEventPrizeName;

                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_QUALIFYAWARD");
                lbQualifyPlayerForAward.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                List<PromotionEventPrizeCriteria> eventPrizeList = clientManager.GetPromotionEventAchieverPrizeCriteria(ClientManager.CurrentSelectedPromoAchieverEventPrizeId, ClientManager.AccountDetails.PlayerId);

                if (eventPrizeList.Count == 0)
                {
                    NoPlayerPromotions.Content = "No prize criteria for prize";
                }
                else
                {
                    eventPrizeCriteriaXamlGrid.ItemsSource = eventPrizeList;
                    eventPrizeCriteriaXamlGrid.Visibility = Visibility.Visible;
                    NoPlayerPromotions.Content = string.Empty;
                }

                ClientManager.logEvent(LogLevel.INFO, "uctlPromotionEventPrize.xaml loaded.");

                ClientManager.ConfirmUpdateMessage = string.Format("Qualify {0} for Awards", ClientManager.AccountDetails.PlayerName);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionEventPrize UserControl_Loaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.INFO, "uctlPromotionEventPrize.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionEventPrize UserControl_Unloaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionEventPrize CloseButton_Click -->" + ex.Message);
            }
        }

        private void playerOffersXamlGrid_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (((XamGrid)sender).ActiveItem != null && ((XamGrid)sender).ActiveItem is PromotionEventPrizeCriteria)
            {
                lbQualifyPlayerForAward.IsEnabled = true;
            }
        }

        private void LblAddActivePromotion_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ALLPROMOTION);
        }

        private void lbQualifyPlayerForAward_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                ConfirmBox.Visibility = System.Windows.Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionEventPrize UserControl_Loaded -->" + ex.Message);
            }
        }

        private void PromotionName_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PLAYERPROMOTION);
        }

        private void PromotionEventName_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PROMOTION);
        }

        private void PromotionEventPrizeName_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PROMOTIONEVENT);
        }

        private void ConfirmBox_UserConfirmed()
        {
            PromotionEventPrizeCriteria selectedItem = (PromotionEventPrizeCriteria)this.eventPrizeCriteriaXamlGrid.ActiveItem;

            bool returnValue = clientManager.QualifyPlayerForAward(ClientManager.AccountDetails.PlayerId, ClientManager.CurrentSelectedPromoAchieverEventPrizeId, "SideCar");
            string responseMessage = string.Empty;
            if (returnValue)
                responseMessage = "Player Qualified for Award";
            else
                responseMessage = "Player NOT Qualified for Award";

            ClientManager.Message = responseMessage;
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);

        }
    }
}
