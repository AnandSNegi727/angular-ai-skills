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

using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Client.Utilities;
using Infragistics.Controls.Grids;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlBucketAwardBlackout.xaml
    /// </summary>
    public partial class uctlBucketAwardBlackout : UserControl
    {
        ClientManager clientManager = new ClientManager();
        
        public uctlBucketAwardBlackout()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            List<BucketAwardBlackoutDetail> objBucketAwardBlackoutDetail = clientManager.GetBucketAwardBlackoutByTypeID(ClientManager.CurrentlySelectedBlackoutId, ClientManager.AccountDetails.PlayerId);
            
            if (objBucketAwardBlackoutDetail != null && objBucketAwardBlackoutDetail.Count > 0)
            {
                blackoutXamlGrid.ItemsSource = objBucketAwardBlackoutDetail;
                blackoutXamlGrid.Visibility = Visibility.Visible;
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlBucketAwardBlackout.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwardBlackout UserControl_Unloaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwardsDetails CloseButton_Click -->" + ex.Message);
            }
        }

    }
}
