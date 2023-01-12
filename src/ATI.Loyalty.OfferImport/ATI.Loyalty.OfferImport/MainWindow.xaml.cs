using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Windows;
using ATI.Loyalty.Common.Data.ConfigurationServiceHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.OfferImport.Entities;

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
                    MessageBox.Show("Error Initializing Language, Please Restart !!");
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

    }
}
