using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    /// Interaction logic for uctlFlagPlayerGroupParticipationType.xaml
    /// </summary>
    public partial class UctlFlagPlayerGroupParticipationType : UserControl
    {
        public UctlFlagPlayerGroupParticipationType()
        {
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
               UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlagPlayerGroupParticipationType CloseButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            PlayerGroupFlagType.ItemsSource = ClientManager.PlayerGroupParticipationFlags;
        }
    }
}
