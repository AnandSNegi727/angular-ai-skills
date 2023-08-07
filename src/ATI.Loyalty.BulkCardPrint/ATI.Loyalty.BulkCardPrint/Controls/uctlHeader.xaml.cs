using System;
using System.Windows;
using System.Windows.Controls;
using BulkCardPrint.DAL;
using System.Reflection;

namespace BulkCardPrint.Controls
{
    /// <summary>
    /// Interaction logic for uctlHeader.xaml
    /// </summary>
    public partial class uctlHeader : UserControl
    {
        public uctlHeader()
        {
            InitializeComponent();
            Loaded += uctlHeader_Loaded;
        }

        void uctlHeader_Loaded(object sender, RoutedEventArgs e)
        {          
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            App.Current.Shutdown();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            App.Current.MainWindow.WindowState = WindowState.Minimized;
        }

        private void UserControl_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                Application.Current.MainWindow.DragMove();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }      
    }
}
