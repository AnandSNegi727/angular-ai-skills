using ATI.Loyalty.Lite.Client.Manager;
using System.Configuration;
using System.Windows;
using System.Windows.Controls;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctEnrollmentImagePopup.xaml
    /// </summary>
    public partial class uctEnrollmentImagePopup : UserControl
    {
        public uctEnrollmentImagePopup()
        {
            InitializeComponent();          
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility= Visibility.Hidden;
            ClientManager.IsIdImageScanEnabled = false;
            Remove();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Hidden;
            ClientManager.IsIdImageScanEnabled = false;
            Remove();
        }

        private void Remove()
        {
            using(var client = new ATI.Loyalty.Lite.Client.CardService.CardServiceClient(ConfigurationManager.AppSettings["CardServiceEndpoint"]))
            {
                client.RemoveCardSwipe();
            }
        }

    }
}
