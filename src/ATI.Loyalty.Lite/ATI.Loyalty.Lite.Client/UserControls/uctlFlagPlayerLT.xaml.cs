using HALo.SideCar.Client.Manager;
using HALo.SideCar.Client.Utilities;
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

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlFlagPlayerLT.xaml
    /// </summary>
    public partial class uctlFlagPlayerLT : UserControl
    {
        public uctlFlagPlayerLT()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

            try
            {
                long PlayerID = ClientManager.AccountDetails.PlayerId;
                // bool result = ClientManager.CheckDeceasedFlag(PlayerID);
                if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCMSCREDITACCOUNT") != null)
                {
                    lblLT.Visibility = Visibility.Collapsed;
                    lblLT2.Visibility = Visibility.Collapsed;
                    lblLT3.Visibility = Visibility.Visible;
                    txtBlockOpenContactInfo.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in UserControl_Loaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlagPlayerLT btnCancel_Click -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlagPlayerLT CloseButton_Click -->" + ex.Message);
            }
        }
    }
}
