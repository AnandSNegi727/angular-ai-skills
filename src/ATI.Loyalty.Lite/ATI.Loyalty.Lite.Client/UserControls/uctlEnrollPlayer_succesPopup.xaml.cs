using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for uctlEnrollPlayer_succesPopup.xaml
    /// </summary>
    public partial class uctlEnrollPlayer_succesPopup : UserControl
    {
        public uctlEnrollPlayer_succesPopup()
        {
            InitializeComponent();
        }

        private void UctlEnrollPlayer_succesPopup_OnLoaded(object sender, RoutedEventArgs e)
        {
            String Universalplayerid=ClientManager.EnrollmentnewUniversalPlayerId.Trim();
            lblCardPrintMessage.Text = "Successfully enrolled player for player id " + Universalplayerid;
        }

        private void LblOK_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
          
            this.Visibility = Visibility.Hidden;
        }

        private void CloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Hidden;
        }
    }
}
