using System.Windows.Controls;
using HA.HALo.Lounge.Client.ViewModel;

namespace HA.HALo.Lounge.Client
{
    /// <summary>
    /// Interaction logic for ctrlTripInfo.xaml
    /// </summary>
    public partial class ctrlTripInfo : UserControl
    {
        public ctrlTripInfo()
        {
            InitializeComponent();
        }

        public void Show(LoungeAccess loungeData)
        {
            if (loungeData.Trips != null)
            {
                this.Visibility = System.Windows.Visibility.Visible;
                TripInfoGrid.DataContext = loungeData;
            }
            else
            {
                this.Visibility = System.Windows.Visibility.Collapsed;
            }
        }
    }
}
