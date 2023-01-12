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
            try
            {
                if (SetConnectionStringValues())
                {
                    App.IsConnectionStringFetched = true;
                    App.mainWindow = this;
                    InitializeComponent();
                }
                else
                {
                    App.IsConnectionStringFetched = false;
                    MessageBox.Show("Error Initialising the app");
                    return;
                }
            }
            catch
            {
                App.IsConnectionStringFetched = false;
                MessageBox.Show("Error Initialising the app");
                return;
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
                    string connectionString = configurationServiceHelper.GetConnectionStringValues(identityServerUrl, clientSecret, backendApiUrl, clientId, "Bulk Card Print");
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
                catch
                {
                    AreValuesSet = false;
                }
               
            }

            return AreValuesSet;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if(App.IsConnectionStringFetched)
            {
                //Load Data
                App.LoadData();
            }
        }
    }
}
