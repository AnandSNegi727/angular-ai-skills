using ATI.Loyalty.Common.Data.ConfigurationServiceHelper;
using ATI.Loyalty.Common.Data2.Helper;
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
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;

namespace ATI.Loyalty.Doorman.Client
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


        void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if(App.IsConnectionStringFetched)
            {
                vbContent.Child = new SplashScreen();
            }
            else
            {
                Close();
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
            App.CorpProp = ConfigurationManager.AppSettings[GlobalConstants.CORPPROP].ToString();

            if (!string.IsNullOrEmpty(backendApiUrl) && !string.IsNullOrEmpty(identityServerUrl) && !string.IsNullOrEmpty(clientSecret))
            {
                try
                {
                    string decryptedClientSecret = configurationServiceHelper.DecryptClientSecret(clientSecret);
                    if (string.IsNullOrEmpty(decryptedClientSecret))
                    {
                        App.IsClientSecretDecrypted = false;
                        return false;
                    }
                    App.IsClientSecretDecrypted = true;
                    string connectionString = configurationServiceHelper.GetConnectionStringValues(identityServerUrl, decryptedClientSecret, backendApiUrl, clientId, "Offer Import");
                    var settings = ConfigurationManager.ConnectionStrings;
                    var collection = typeof(ConfigurationElementCollection).GetField("bReadOnly", BindingFlags.Instance | BindingFlags.NonPublic);
                    collection.SetValue(settings, false);
                    settings.Add(new ConnectionStringSettings
                    {
                        ConnectionString = connectionString,
                        Name = GlobalConstants.OasisLoyaltyDB,
                        ProviderName = GlobalConstants.PROVIDER_NAME
                    });
                    collection.SetValue(settings, true);
                    areValuesSet = true;

                    if (!ContainerUnity.IsRegistered<IRepositoryHelper>())
                        ContainerUnity.RegisterInstance<IRepositoryHelper>(new RepositoryHelper(connectionString));

                }
                catch
                {
                    areValuesSet = false;
                }
              
            }

            return areValuesSet;
        }
    }
}
