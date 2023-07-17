using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Data.ConfigurationServiceHelper;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.Entities;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Windows;
using System;

namespace ATI.Loyalty.OfferImport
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
                    if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["DefaultCulture"]))
                    {
                        CultureInfo culture = new CultureInfo(ConfigurationManager.AppSettings["DefaultCulture"]);
                        Thread.CurrentThread.CurrentCulture = culture;
                        Thread.CurrentThread.CurrentUICulture = culture;
                    }
                    else
                    {
                        CultureInfo cul = System.Windows.Input.InputLanguageManager.Current.CurrentInputLanguage;
                        Thread.CurrentThread.CurrentCulture = cul;
                        Thread.CurrentThread.CurrentUICulture = cul;
                    }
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
                    MessageBox.Show(GlobalConstants.CONNECTION_STRING_ERROR);
                    return;
                }
            }
            catch
            {
                App.IsConnectionStringFetched=false;
                MessageBox.Show("Error Initializing Language, Please Restart !!");
                return;
            }
                InitializeComponent();
                App.LstError = new List<ErrorLog>();
                App.UploadErrorList = new List<UploadError>();         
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
                    if (string.IsNullOrEmpty(decryptedClientSecret))
                    {
                        App.IsClientSecretDecrypted = false;
                        return false;
                    }
                    App.IsClientSecretDecrypted = true;
                    string connectionString = configurationServiceHelper.GetConnectionStringValues(identityServerUrl, decryptedClientSecret, backendApiUrl, clientId, "Offer Import");

                    if (!UnityContainer.Unity.IsRegistered<IRepositoryHelper>())
                        UnityContainer.Unity.RegisterInstance<IRepositoryHelper>(new RepositoryHelper(connectionString));

                    var settings = ConfigurationManager.ConnectionStrings;
                    var collection = typeof(ConfigurationElementCollection).GetField("bReadOnly", BindingFlags.Instance | BindingFlags.NonPublic);
                    collection.SetValue(settings, false);
                    settings.Add(new ConnectionStringSettings
                    {
                        ConnectionString = connectionString,
                        Name = Constants.LoyaltyCoreDB,
                        ProviderName = GlobalConstants.PROVIDER_NAME
                    });
                    settings.Add(new ConnectionStringSettings
                    {
                        ConnectionString = connectionString,
                        Name = GlobalConstants.PennDB,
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
            if(!App.IsConnectionStringFetched)
            {
                Close();
            }
        }
    }
}
