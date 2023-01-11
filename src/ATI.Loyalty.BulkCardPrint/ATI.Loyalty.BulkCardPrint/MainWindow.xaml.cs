using ATI.Loyalty.Common.Data.ConfigurationServiceHelper;
using ATI.Loyalty.Common.Shared;
using System.Configuration;
using System.Reflection;
using System.Windows;

namespace BulkCardPrint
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
                App.mainWindow = this;
                InitializeComponent();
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
                string connectionString = configurationServiceHelper.GetConnectionStringValues(identityServerUrl, clientSecret, backendApiUrl,clientId, "Bulk Card Print");
                var settings = ConfigurationManager.ConnectionStrings;
                var collection = typeof(ConfigurationElementCollection).GetField("bReadOnly", BindingFlags.Instance | BindingFlags.NonPublic);
                collection.SetValue(settings, false);
                settings.Add(new ConnectionStringSettings
                {
                    ConnectionString = connectionString,
                    Name = GlobalConstants.LOYALTY_DB,
                    ProviderName = "System.Data.SqlClient"
                });
                settings.Add(new ConnectionStringSettings
                {
                    ConnectionString = connectionString,
                    Name = GlobalConstants.PennDB,
                    ProviderName = "System.Data.SqlClient"
                });

                collection.SetValue(settings, true);
                AreValuesSet = true;
            }

            return AreValuesSet;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //Load Data
            App.LoadData();
        }
    }
}
