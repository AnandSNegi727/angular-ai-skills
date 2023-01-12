using ATI.Loyalty.Common.Data.ConfigurationServiceHelper;
using ATI.Loyalty.Common.Shared;
using System;
using System.Collections.Generic;
using System.Configuration;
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

namespace HA.HALo.Lounge.Client
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            if(SetConnectionStringValues())
            {
                App.IsConnectionStringFetched = true;
                InitializeComponent();
                this.Loaded += new RoutedEventHandler(MainWindow_Loaded);
            }
            else
            {
                App.IsConnectionStringFetched = false;
                MessageBox.Show("Error in inii");
                return;
            }
        }


        void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if(App.IsConnectionStringFetched)
            {
                vbContent.Child = new SplashScreen();
            }      
        }

        private bool SetConnectionStringValues()
        {
            bool AreValuesSet = false;
            ConfigurationServiceHelper configurationServiceHelper = new ConfigurationServiceHelper();
            string backendApiUrl = ConfigurationManager.AppSettings["BackendApiUrl"].ToString();
            string identityServerUrl = ConfigurationManager.AppSettings["IdentityServerUrl"].ToString();
            string clientSecret = ConfigurationManager.AppSettings["ClientSecret"].ToString();
            string clientId = ConfigurationManager.AppSettings["ClientId"].ToString();

            if (!string.IsNullOrEmpty(backendApiUrl) && !string.IsNullOrEmpty(identityServerUrl) && !string.IsNullOrEmpty(clientSecret))
            {
                try
                {
                    string connectionString = configurationServiceHelper.GetConnectionStringValues(identityServerUrl, clientSecret, backendApiUrl, clientId, "Offer Import");
                    var settings = ConfigurationManager.ConnectionStrings;
                    var collection = typeof(ConfigurationElementCollection).GetField("bReadOnly", BindingFlags.Instance | BindingFlags.NonPublic);
                    collection.SetValue(settings, false);
                    settings.Add(new ConnectionStringSettings
                    {
                        ConnectionString = connectionString,
                        Name = GlobalConstants.OasisLoyaltyDB,
                        ProviderName = "System.Data.SqlClient"
                    });
                    collection.SetValue(settings, true);
                    AreValuesSet = true;
                }
                catch
                {
                    AreValuesSet = false;
                }
              
            }

            return AreValuesSet;
        }
    }
}
