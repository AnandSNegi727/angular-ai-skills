using System;
using System.Configuration;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Media.Imaging;
using ATI.Loyalty.Common.Business.System.Configuration;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Data.ConfigurationServiceHelper;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.BulkUpdateUtility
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
                if(SetConnectionStringValues())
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
                App.IsConnectionStringFetched = false;
                MessageBox.Show("Error Initializing Language, Please Restart !!");
                return;
            }
            InitializeComponent();
            App.MainWindow = this;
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

                    string connectionString = configurationServiceHelper.GetConnectionStringValues(identityServerUrl, decryptedClientSecret, backendApiUrl, clientId, "Mass Importer");

                    if (!UnityContainer.Unity.IsRegistered<IRepositoryHelper>())
                        UnityContainer.Unity.RegisterInstance<IRepositoryHelper>(new RepositoryHelper(connectionString));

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

                    collection.SetValue(settings, true);
                    areValuesSet = true;
                }
                catch
                {
                    areValuesSet = false;
                }
               
            }

            return areValuesSet;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if(App.IsConnectionStringFetched)
            {
                LoginPanel.WillShow();
            } 
            else
            {
                CloseButton_Click(null, null);
            }
        }

        private void LoginPanel_LoginSuccessful(object sender, EventArgs e)
        {
            LoginPanel.WillHide();
            LoginPanel.Visibility = Visibility.Collapsed;

            BulkUpdatePanel.WillShow();
            this.ShowUserPropertyBadge();
            BulkUpdatePanel.Visibility = Visibility.Visible;
        }

        private void ShowUserPropertyBadge()
        {
            string uriString = App.IsRestrictTransaction ? @"/Images/redbadge.png" : @"/Images/greenbadge.png";
            UserVerificationBadge.Visibility = Visibility.Visible;
            UserVerificationBadge.Source = new BitmapImage(new Uri(uriString, UriKind.Relative));
            IConfigurationBLL configBll = new ConfigurationBLL();
            UC_X_Property propertyDetail = configBll.GetPropertyByPropID(App.UserDefaultPropId);
            App.UniverseProperty = configBll.GetPropertyByPropID(21);
            UserVerificationBadge.ToolTip = propertyDetail.PropertyName;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
