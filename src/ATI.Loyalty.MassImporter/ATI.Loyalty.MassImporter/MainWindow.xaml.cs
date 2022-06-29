using System;
using System.Configuration;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Media.Imaging;
using ATI.Loyalty.Common.Business.System.Configuration;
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
            catch
            {
                MessageBox.Show("Error Initializing Language, Please Restart !!");
                return;
            }
            InitializeComponent();
            App.MainWindow = this;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoginPanel.WillShow();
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
