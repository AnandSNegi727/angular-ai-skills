using System;
using System.Configuration;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Media.Imaging;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Data.ConfigurationServiceHelper;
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
                    MessageBox.Show("Error Initializing Language, Please Restart !!");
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
                    string connectionString = configurationServiceHelper.GetConnectionStringValues(identityServerUrl, clientSecret, backendApiUrl, clientId, "Mass Importer");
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
            IConfigurationBLL configBll = new ConfigurationBLL(GlobalConstants.LOYALTY_DB);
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
