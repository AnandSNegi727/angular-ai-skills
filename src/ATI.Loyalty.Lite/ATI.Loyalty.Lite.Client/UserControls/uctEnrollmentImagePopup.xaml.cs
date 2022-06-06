using ATI.Loyalty.Lite.Client.Manager;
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

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Hidden;
            ClientManager.IsIdImageScanEnabled = false;
        }
    }
}
