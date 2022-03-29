using System.Windows;
using System.Windows.Controls;

namespace QuickMerge.Controls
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
            Window parentWindow = Application.Current.MainWindow;
            var ucHeader = (Controls.uctlHeader) parentWindow.FindName("Header");
            if (ucHeader != null) ucHeader.WillHideMenu();
        }
    }
}
