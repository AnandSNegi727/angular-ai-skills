using System;
using System.Linq;
using System.Windows;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System.ServiceModel;
using ATI.Loyalty.Common.Shared;

namespace QuickMerge
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private IUniMergeWebService _serviceClient = null;
        public MainWindow()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>("IUniMergeService");
            _serviceClient = factory.CreateChannel();
            LocationChanged += new EventHandler(Window_OnLocationChanged);            
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {         
                try
                {
                    App.ConfigValues = _serviceClient.GetConfigInfo(string.Empty);
                }
                catch(Exception ex)
                {
                LoggingManager.WriteInfo(ex.ToString(), "Window_Loaded - Main Window");
                App.ConfigValues = null;
                }          
        }

        private void Window_OnLocationChanged(object sender, EventArgs e)
        {
            var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.Name == "HistorySidebarWindow");
            if (window == null) return;
            window.Left = this.Left + this.Width;
            window.Top = this.Top + 20;
        }
    }
}
