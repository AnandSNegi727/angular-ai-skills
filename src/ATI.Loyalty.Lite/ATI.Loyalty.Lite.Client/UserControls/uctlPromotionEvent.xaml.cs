using System;
using System.Collections.Generic;
using System.Windows;
using System.Data;
using System.Windows.Controls;
using System.Windows.Input;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using Infragistics.Controls.Grids;
using ATI.Loyalty.Lite.Entity;
using System.Text;


namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPromotionEvent.xaml
    /// </summary>
    public partial class uctlPromotionEvent : UserControl
    {
        ClientManager clientManager = new ClientManager();

        public uctlPromotionEvent()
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
                Arrow.Text = "  >  ";
                PromotionEventName.Text = ClientManager.CurrentSelectedPromotionEventName;

                List<PromotionEventPrize> eventPrizeList = clientManager.GetPromotionEventAchieverPrize(ClientManager.CurrentSelectedPromoAchieverEventId, ClientManager.AccountDetails.PlayerId);

                if (eventPrizeList.Count == 0)
                {
                    NoPlayerPromotions.Content = "No prizes for event";
                }
                else
                {
                    eventPrizesXamlGrid.ItemsSource = eventPrizeList;
                    eventPrizesXamlGrid.Visibility = Visibility.Visible;
                    NoPlayerPromotions.Content = string.Empty;
                }

                ClientManager.logEvent(LogLevel.INFO, "uctlPromotionEvent.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionEvent UserControl_Loaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.INFO, "uctlPromotionEvent.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionEvent UserControl_Unloaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionEvent CloseButton_Click -->" + ex.Message);
            }
        }

        private void playerOffersXamlGrid_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {


        }

        private void LblAddActivePromotion_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ALLPROMOTION);
        }

        private void lbViewPromotionEventPrizeDetails_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                PromotionEventPrize selectedPromotion = (PromotionEventPrize)this.eventPrizesXamlGrid.ActiveItem;
                ClientManager.CurrentSelectedPromotionEventPrizeName = selectedPromotion.PrizeName;
                ClientManager.CurrentSelectedPromoAchieverEventPrizeId = selectedPromotion.PromotionEventPrizeID;
                DataSet returnValue = clientManager.acv_VerifyPlayerForAwardRedeem(ClientManager.AccountDetails.UniversalId, ClientManager.CurrentSelectedPromoAchieverEventPrizeId);
                string responseMessage = string.Empty;
                if (returnValue.Tables[0].Rows.Count>0)
                {
                    foreach (DataRow item in returnValue.Tables[0].Rows)
                    {
                        responseMessage = responseMessage + "\n" + (string)item["VioletingRules"];
                    }
                    ClientManager.Message = responseMessage;
                 
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                else
                {
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PROMOTIONEVENTPRIZE);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionEvent UserControl_Loaded -->" + ex.Message);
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

        private void PromotionEventName_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PROMOTION);
        }
    }
}
