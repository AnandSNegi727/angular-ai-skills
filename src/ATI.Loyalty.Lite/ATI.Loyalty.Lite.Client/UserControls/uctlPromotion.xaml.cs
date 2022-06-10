using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using Infragistics.Controls.Grids;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPromotion.xaml
    /// </summary>
    public partial class uctlPromotion : UserControl
    {
        ClientManager clientManager = new ClientManager();

        public uctlPromotion()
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

                List<PromotionEvent> promotionEventList = clientManager.GetPromotionEvent(ClientManager.CurrentSelectedPromotionId, ClientManager.CurrentSelectedPromotionTypeId, ClientManager.AccountDetails.UniversalId);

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

                ClientManager.logEvent(LogLevel.INFO, "uctlPromotion.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotion UserControl_Loaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.INFO, "uctlPromotion.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotion UserControl_Unloaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotion CloseButton_Click -->" + ex.Message);
            }
        }

        private void playerOffersXamlGrid_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {


        }

        private void LblAddActivePromotion_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ALLPROMOTION);
        }

        private void lbViewPromotionEventDetails_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                PromotionEvent selectedPromotionEvent = (PromotionEvent)this.promotionEventsXamlGrid.ActiveItem;
                string eventType = selectedPromotionEvent.EventType.ToUpper();
                if (eventType == "ACHIEVER")
                {
                    ClientManager.CurrentSelectedPromoAchieverEventId = selectedPromotionEvent.PEIDAchiever;
                    ClientManager.CurrentSelectedPromotionEventName = selectedPromotionEvent.EventName;
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PROMOTIONEVENT);
                }
                else if (eventType == "PICKX")
                {
                    if (selectedPromotionEvent.IsNextEvent)
                    {
                        ClientManager.CurrentSelectedPromoPickXEventId = selectedPromotionEvent.PEIDPickX;
                        ClientManager.CurrentSelectedPromotionEventName = selectedPromotionEvent.EventName;
                        UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PROMOTIONEVENTPICKX);
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotion UserControl_Loaded -->" + ex.Message);
            }
        }

        private void playerOffersXamlGrid_CellClicked(object sender, CellClickedEventArgs e)
        {
            if (e.Cell.Column.HeaderText.Equals("Restricted"))
            {

            }
        }

        private void PromotionName_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PLAYERPROMOTION);
        }
    }
}
