using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HALo.SideCar.ClientSetUpHelper
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string path = System.IO.Path.Combine(Directory.GetParent(Assembly.GetExecutingAssembly().Location).FullName, "ATI.Loyalty.Lite.Client.exe");
                Configuration config = ConfigurationManager.OpenExeConfiguration(path);
                config.AppSettings.Settings["ApplicationMode"].Value = rdbModeDocked.IsChecked == true ? "Docked" : "Floating";

                config.AppSettings.Settings["ColorTheme"].Value = rdbThemeBlue.IsChecked == true ? "#0c2c7d" : "#91191D";
                config.Save();
                this.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Unable to set configuration settings.", ex);
            }
        }
    }
}
