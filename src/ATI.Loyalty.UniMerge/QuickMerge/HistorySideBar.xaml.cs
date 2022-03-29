using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using QuickMerge.DAL;
using OasisLoyalty.UniMergeService.Shared.Interfaces;
using System.ServiceModel;

namespace QuickMerge
{
    /// <summary>
    /// Interaction logic for HistorySideBar.xaml
    /// </summary>
    public partial class HistorySideBar : Window
    {
        readonly DispatcherTimer _timer = new DispatcherTimer();        
        double _finalPoint = 0;
        private IUniMergeWebService _serviceClient = null;
        public HistorySideBar()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>("IUniMergeService");
            _serviceClient = factory.CreateChannel();

            LbMergeHistory.ItemsSource = _serviceClient.MergeHistory();
            
            _timer.Interval = TimeSpan.FromMilliseconds(1);
            _timer.Tick += timer_Tick;
        }

        void timer_Tick(object sender, EventArgs e)
        {
            if (this.Left > _finalPoint)
            {
                this.Left = this.Left - 10;
            }
            else
            {
                _timer.Stop();
                this.Hide();
            }
        }

        private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        {
            this.Topmost = false;
            Window mainWindow = Application.Current.MainWindow;
            _finalPoint = (mainWindow.Left + mainWindow.Width) - this.Width;
            _timer.Start();
        }
    }
}
