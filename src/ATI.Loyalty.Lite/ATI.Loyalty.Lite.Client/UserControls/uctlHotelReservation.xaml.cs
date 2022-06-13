using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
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
using System.Windows.Shapes;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlHotelReservation.xaml
    /// </summary>
    public partial class uctlHotelReservation : UserControl
    {

        #region Private Variables
        private ClientManager clientManager = null;
        #endregion

        public uctlHotelReservation()
        {
            InitializeComponent();
            clientManager = new ClientManager();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
                ClientManager.ConfirmStatus = true;
                ClientManager.confirm();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlHotelReservation CloseButton_Click :: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = System.Windows.Visibility.Hidden;
        }

        private void UctlHotelReservation_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                HotelReservationGrid.ItemsSource = App.HotelStayCollection.Count > 0 ? App.HotelStayCollection : new List<HotelStay>();
                this.Height = 450;
                this.Width = 550;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerHosts UctlPlayerHosts_OnLoaded :: " + ex.Message);
            }

        }


    }
}
