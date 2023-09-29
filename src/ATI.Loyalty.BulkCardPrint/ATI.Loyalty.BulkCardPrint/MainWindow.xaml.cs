using ATI.Loyalty.Common.Authentication.Business;
using ATI.Loyalty.Common.Authentication.Interfaces;
using ATI.Loyalty.Common.Data.ConfigurationServiceHelper;
using ATI.Loyalty.Common.Shared;
using System;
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
            if (SetConnectionStringValues())
            {
                App.IsConnectionStringFetched = true;
                App.mainWindow = this;
                InitializeComponent();
            }
            else
            {
                App.IsConnectionStringFetched = false;
                if (!App.IsClientSecretDecrypted)
                {
                    MessageBox.Show("Error in Decrypting the client secret.");
                }
                else
                {
                    MessageBox.Show(GlobalConstants.CONNECTION_STRING_ERROR);
                }
               
                return;
            }
        }

        private bool SetConnectionStringValues()
        {
            bool areValuesSet = false;
            ConfigurationServiceHelper configurationServiceHelper = new ConfigurationServiceHelper();
            string backendApiUrl = ConfigurationManager.AppSettings[GlobalConstants.BACKEND_API_URL].ToString();
            string identityServerUrl = ConfigurationManager.AppSettings[GlobalConstants.IDENTITY_SERVER_URL].ToString();
            string clientSecret = ConfigurationManager.AppSettings[GlobalConstants.CLIENT_SECRET].ToString();
            string clientId = ConfigurationManager.AppSettings[GlobalConstants.CLIENT_ID].ToString();

            if (!string.IsNullOrEmpty(backendApiUrl) && !string.IsNullOrEmpty(identityServerUrl) && !string.IsNullOrEmpty(clientSecret))
            {
                try
                {
                    string decryptedClientSecret = configurationServiceHelper.DecryptClientSecret(clientSecret);
                    if(string.IsNullOrWhiteSpace(decryptedClientSecret))
                    {
                        App.IsClientSecretDecrypted = false;
                        return false;
                    }
                    App.IsClientSecretDecrypted = true;
                    string connectionString = configurationServiceHelper.GetConnectionStringValues(identityServerUrl, decryptedClientSecret, backendApiUrl, clientId, "Bulk Card Print");
                    var settings = ConfigurationManager.ConnectionStrings;
                    var collection = typeof(ConfigurationElementCollection).GetField("bReadOnly", BindingFlags.Instance | BindingFlags.NonPublic);
                    collection.SetValue(settings, false);
                    settings.Add(new ConnectionStringSettings
                    {
                        ConnectionString = connectionString,
                        Name = GlobalConstants.LOYALTY_DB,
                        ProviderName = GlobalConstants.PROVIDER_NAME
                    });
                    settings.Add(new ConnectionStringSettings
                    {
                        ConnectionString = connectionString,
                        Name = GlobalConstants.PennDB,
                        ProviderName = GlobalConstants.PROVIDER_NAME
                    });
                    settings.Add(new ConnectionStringSettings
                    {
                        ConnectionString = connectionString,
                        Name = GlobalConstants.HaloCoreDB,
                        ProviderName = GlobalConstants.PROVIDER_NAME
                    });

                    collection.SetValue(settings, true);
                    areValuesSet = true;
                }
                catch(Exception ex)
                {
                    LoggingManager.WriteError(ex);
                    areValuesSet = false;
                }
               
            }

            return areValuesSet;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if(App.IsConnectionStringFetched)
            {
                //Load Data
                App.LoadData();
            }
            else
            {
                Close();
            }
        }
    }
}
