using System;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.Manager;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlOfferRestrictions.xaml
    /// </summary>
    public partial class uctlOfferRestrictions : UserControl
    {
        public uctlOfferRestrictions()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlOfferRestrictions.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOfferRestrictions UserControl_Unloaded -->" + ex.Message);
            }

        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOfferRestrictions CloseButton_Click -->" + ex.Message);
            }
        }
    }
}
