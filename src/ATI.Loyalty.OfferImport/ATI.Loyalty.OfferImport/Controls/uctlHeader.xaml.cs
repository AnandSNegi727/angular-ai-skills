using System;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.OfferImport.DAL;

namespace ATI.Loyalty.OfferImport.Controls
{
    /// <summary>
    /// Interaction logic for uctlHeader.xaml
    /// </summary>
    public partial class uctlHeader : UserControl
    {
        public uctlHeader()
        {
            InitializeComponent();
        }

        private void UserControl_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                Application.Current.MainWindow.DragMove();
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("Window_MouseDown", "ATI.Loyalty.OfferImport.MainWindow", ex.Message);
            }
        }

        private void CrossButton_Click(object sender, RoutedEventArgs e)
        {
            App.Current.Shutdown();
            Environment.Exit(0);
        }
    }
}
