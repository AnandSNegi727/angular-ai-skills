using System.Windows;
using System.Windows.Controls;

namespace BatchEnrollCardPrint.Controls
{
    /// <summary>
    /// Interaction logic for uctlContactAdmin.xaml
    /// </summary>
    public partial class uctlContactAdmin : UserControl
    {

        public uctlContactAdmin()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            App.Current.Shutdown();
        }


        private void UctlContactAdmin_OnLoaded(object sender, RoutedEventArgs e)
        {
          
        }
    }
}
