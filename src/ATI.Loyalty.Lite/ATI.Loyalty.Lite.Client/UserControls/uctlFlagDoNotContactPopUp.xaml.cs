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
    /// Interaction logic for uctlDoNotContactPopUpt.xaml
    /// </summary>
    public partial class uctlFlagDoNotContactPopUp : UserControl
    {
        public uctlFlagDoNotContactPopUp()
        {
            InitializeComponent();
        }


        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

            try
            {
                long PlayerID = ClientManager.AccountDetails.PlayerId;
                bool result = ClientManager.CheckDoNotContactFlag(PlayerID);
                if (result == false)
                    lblDNC.Visibility = Visibility.Collapsed;
            }


            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in UserControl_Loaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlafIncompleteProfilePopUp CloseButton_Click -->" + ex.Message);
            }
        }
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlagDoNotContactPopUp btnCancel_Click -->" + ex.Message);
            }
        }
    }
}
