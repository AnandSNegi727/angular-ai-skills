using System.Windows;
using System.Windows.Controls;

namespace AwardPurchases.Controls
{
    /// <summary>
    /// Interaction logic for UctlContactAdmin.xaml
    /// </summary>
    public partial class UctlContactAdmin : UserControl
    {

        public UctlContactAdmin()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }


        private void UctlContactAdmin_OnLoaded(object sender, RoutedEventArgs e)
        {
            var parentWindow = Application.Current.MainWindow;                    
        }
    }
}
