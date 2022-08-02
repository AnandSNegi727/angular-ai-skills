using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.Exclusion;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Lite.Client.Resources;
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
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlFlagPlayerFO.xaml
    /// </summary>
    public partial class uctlFlagPlayerFO : UserControl
    {
        public uctlFlagPlayerFO()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                long playerID = ClientManager.AccountDetails.PlayerId;
                lblPC.Visibility = Visibility.Visible;
                txtBlockOpenContactInfo.Visibility = Visibility.Visible;
                var lstPropertyPlayerFlagInfo = ClientManager.GetAllPlayerRelatedProperties(playerID,
                                                                           PlayerFlagType.Frozen.GetDescription());
                PropertiesxamGrid.ItemsSource = lstPropertyPlayerFlagInfo;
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlagDeceasedPlayerPopUp btnCancel_Click -->" + ex.Message);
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

        private void Editbutton_Click(object sender, RoutedEventArgs e)
        {
            ClientManager.EnrollmentMode = "edit";
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.EnrollPlayer);
        }
    }
}
