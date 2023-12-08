using System.Windows.Controls;
using ATI.Loyalty.Doorman.Client.ViewModel;

namespace ATI.Loyalty.Doorman.Client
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

        public void Show(DoormanAccess doormanData)
        {
            if (doormanData.Trips != null)
            {
                this.Visibility = System.Windows.Visibility.Visible;
                TripInfoGrid.DataContext = doormanData;
            }
            else
            {
                this.Visibility = System.Windows.Visibility.Collapsed;
            }
        }
    }
}
