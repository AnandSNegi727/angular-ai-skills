using System;
using System.Linq;
using System.Windows.Threading;
using BulkCardPrintCardPrint.Common;
using System.Windows;
using System.Windows.Controls;
using BulkCardPrintCardPrint.DAL;

namespace BulkCardPrintCardPrint.Controls
{
    /// <summary>
    /// Interaction logic for uctlHeader.xaml
    /// </summary>
    public partial class uctlHeader : UserControl
    {
        //readonly HistorySideBar _hSideBar = new HistorySideBar();
        //readonly DispatcherTimer _timer = new DispatcherTimer();
        //double _originPoint = 0;
        //double _finalPoint = 0;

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
                ErrorLoggerDAL.ErrorLog("Window_MouseDown", "BulkCardPrintCardPrint.MainWindow", ex.Message);
            }
        }      
    }
}
