using System.Windows;
using System.Windows.Controls;
using HA.HALo.Lounge.Client.Model;
using System.Threading;
using System.Windows.Threading;

namespace HA.HALo.Lounge.Client
{
    /// <summary>
    /// Interaction logic for SplashScreen.xaml
    /// </summary>
    public partial class SplashScreen : UserControl
    {
        public SplashScreen()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(SplashScreen_Loaded);

        }

        void SplashScreen_Loaded(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Background, new ThreadStart(() =>
            {
                if (LoungeConfiguration.Instance().IsSuccess)
                {
                    Utility.Utility.NavigateTo(new Login());                    
                }
                else
                {
                    dBox.Visibility = Visibility.Visible;
                }
            }));
        }

        private void dBox_OnDialogClose()
        {
            App.Current.MainWindow.Close();            
        }
    }
}
