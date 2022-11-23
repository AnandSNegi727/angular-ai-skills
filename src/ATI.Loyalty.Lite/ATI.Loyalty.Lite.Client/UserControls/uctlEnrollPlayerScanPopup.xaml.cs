using ATI.Loyalty.Lite.Client.Manager;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlEnrollPlayerScanPopup.xaml
    /// </summary>
    public partial class uctlEnrollPlayerScanPopup : UserControl
    {
        public uctlEnrollPlayerScanPopup()
        {
            InitializeComponent();
        }

        private void LblOK_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {

            this.Visibility = Visibility.Hidden;
            ClientManager.IsScanningEnabled = false;
            Remove();
        }

        private void CloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Hidden;
            ClientManager.IsScanningEnabled = false;
            Remove();
        }

        private void Remove()
        {
            using (var client = new ATI.Loyalty.Lite.Client.CardService.CardServiceClient(ConfigurationManager.AppSettings["CardServiceEndpoint"]))
            {
                client.RemoveCardSwipe();
            }
        }
    }
}
