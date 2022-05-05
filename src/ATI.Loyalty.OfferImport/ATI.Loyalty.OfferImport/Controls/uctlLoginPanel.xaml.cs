using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Resources;
namespace ATI.Loyalty.OfferImport.Controls
{
    /// <summary>
    /// Interaction logic for uctlLoginPanel.xaml
    /// </summary>
    public partial class uctlLoginPanel : UserControl
    {

        /// <summary>
        /// The host name
        /// </summary>
        string HostName = string.Empty;
        /// <summary>
        /// The ip address
        /// </summary>
        string IpAddress = string.Empty;
        /// <summary>
        /// The failed
        /// </summary>
        private const string FAILED = "Failed";
        /// <summary>
        /// The bulkcardprint
        /// </summary>
        private const string OFFERIMPORT = "Offer Import";
        /// <summary>
        /// The successfull
        /// </summary>
        private const string SUCCESSFULL = "Successful";
        
        /// <summary>
        /// The propertyid
        /// </summary>
        private const string PROPERTYID = "PropertyID";
        /// <summary>
        /// The utclloginpanel
        /// </summary>
        private const string OFFERUPLOADUTILITY = "ATI.Loyalty.OfferImport.uctlLoginPanel";
        /// <summary>
        /// The header
        /// </summary>
        private const string HEADER = "Header";
        /// <summary>
        /// The loggedin successfully
        /// </summary>
        private const string LOGGEDIN_SUCCESSFULLY = "User loggedIn Successfully.";
        /// <summary>
        /// The loggin failed
        /// </summary>
        private const string LOGGIN_FAILED = "User loggedIn Failed.";

        /// <summary>
        /// Initializes a new instance of the <see cref="uctlLoginPanel"/> class.
        /// </summary>
        public uctlLoginPanel()
        {
            InitializeComponent();
            this.Loaded += uctlLoginPanel_Loaded;
        }

        /// <summary>
        /// Handles the Loaded event of the uctlLoginPanel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        void uctlLoginPanel_Loaded(object sender, RoutedEventArgs e)
        {
            string packUri = string.Empty;
            if (App.LogoImage == "Loyalty")
                packUri = "pack://application:,,,/ATI.Loyalty.OfferImport;component/Images/Loyalty_Header.png";
            else
                packUri = "pack://application:,,,/ATI.Loyalty.OfferImport;component/Images/360_Header.png";

            imglogo.Source = new ImageSourceConverter().ConvertFromString(packUri) as ImageSource;

            UsernameTextBox.Text = "";
            UserPasswordBox.Password = "";
            try
            {
                LoadDomains();
                if (Properties.Settings.Default.RememberUser)
                {
                    UsernameTextBox.Text = Properties.Settings.Default.UserID;
                    TxtDomainName.Text = Properties.Settings.Default.Domain;
                    TxtDomainName.Foreground = new SolidColorBrush(Colors.Black);
                    RememberMeCheckBox.IsChecked = true;
                    UserPasswordBox.Focus();                  
                }
                else
                {
                    TxtDomainName.Text = Resource.Domain;
                    UsernameTextBox.Focus();
                }
                DependencyObject myPopupPlacementTarget = this;
                Window w = Window.GetWindow(myPopupPlacementTarget);
                if (null != w)
                {
                    w.LocationChanged += delegate(object senders, EventArgs args)
                    {
                        var offset = pup.HorizontalOffset;
                        pup.HorizontalOffset = offset + 1;
                        pup.HorizontalOffset = offset;
                    };
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("uctlLoginPanel_Loaded", OFFERUPLOADUTILITY, ex.Message);
            }
        }

        /// <summary>
        /// Loads the domains.
        /// </summary>
        private void LoadDomains()
        {
            try
            {
                string connString = ConfigurationManager.ConnectionStrings[Constants.HALoCoreDB].ConnectionString;
                LoggingManager.WriteError(connString+Environment.NewLine);

                var domainFactory = new ATI.Loyalty.Common.Authentication.Factory.DomainListFactory(connString);
                LoggingManager.WriteError("domain Factory created"+Environment.NewLine);
                var domainList = domainFactory.Get();
                LoggingManager.WriteError("retrived the domain list successfully");
                List<Domain> domains = new List<Domain>();
                foreach (var d in domainList)
                {
                    domains.Add(new Domain
                    {
                        ID = d.ID,
                        Name = d.Name,
                        ForColor = "#7B797A",
                        BackColor = "#282828",
                        StarImage = "pack://application:,,,/Images/domaindefault-inactive.png",
                        CheckImage = "pack://application:,,,/Images/unchecked-gray.png"
                    });
                }
                LstDomainName.ItemsSource = domains;
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError("LoadDomains", ex.Message);
                ErrorLoggerDal.ErrorLog("LoadDomains", OFFERUPLOADUTILITY, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the SignInButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void SignInButton_Click(object sender, RoutedEventArgs e)
        {
            string userId = UsernameTextBox.Text;
            string password = UserPasswordBox.Password;
            var domain = TxtDomainName.Text;
            bool loginSuccess = false;
            HostName = Dns.GetHostName();
            IpAddress = Dns.GetHostEntry(HostName).AddressList[0].ToString();

            if (String.IsNullOrWhiteSpace(userId))
            {
                BulkUploadUtlity.ShowMessage(Resource.UserNameMissing);
                UsernameTextBox.Focus();
                return;
            }

            if (String.IsNullOrWhiteSpace(password))
            {
                BulkUploadUtlity.ShowMessage(Resource.PasswordMissing);
                UserPasswordBox.Focus();
                return;
            }

            if (LstDomainName.SelectedValue == null)
            {
                BulkUploadUtlity.ShowMessage(Resource.DomainMissing);
                TxtDomainName.Focus();
                return;
            }
            if (!String.IsNullOrWhiteSpace(userId) && !String.IsNullOrWhiteSpace(password) && !String.IsNullOrWhiteSpace(domain))
            {
                using (new OverrideCursor(Cursors.Wait))
                {
                    string groupList;

                    loginSuccess = AuthenticationDAL.AuthorizeUser(userId, password, domain, out groupList);

                    if (loginSuccess)
                    {
                        //Save Settings
                        Properties.Settings.Default.Domain = TxtDomainName.Text;
                        Properties.Settings.Default.UserID = UsernameTextBox.Text;
                        if (RememberMeCheckBox.IsChecked != null)
                        {
                            Properties.Settings.Default.RememberUser = RememberMeCheckBox.IsChecked.Value;
                        }

                        Properties.Settings.Default.Save();
                        AuthenticationDAL.USP_UC_L_OverrideLog_LoginResult(userId, OFFERIMPORT, SUCCESSFULL, App.UserDefaultPropId, IpAddress);
                        AuthenticationDAL.AddUpdateUserLogin(TxtDomainName.Text, UsernameTextBox.Text);
                        App.CurrentUserId = userId;
                        App.CurrentDomain = domain;
                        Window parentWindow = Application.Current.MainWindow;
                        var ucHeader = (Controls.uctlHeader)parentWindow.FindName(HEADER);
                        string uriString = App.IsRestrictTransaction ? @"/Images/redbadge.png" : @"/Images/greenbadge.png";
                        ucHeader.UserVerificationBadge.Source = new BitmapImage(new Uri(uriString, UriKind.Relative));
                        IConfigurationBLL configBll = new ConfigurationBLL(Constants.HALoCoreDB);
                        UC_X_Property propertyDetail = configBll.GetPropertyByPropID(App.UserDefaultPropId);
                        ucHeader.UserVerificationBadge.ToolTip = propertyDetail?.PropertyName;
                        Logging.LoggingManager.WriteInfo(LOGGEDIN_SUCCESSFULLY);
                        BulkUploadUtlity.Redirect(this, Constants.UcHome);
                    }
                    else if (groupList != "")
                    {
                        AuthenticationDAL.USP_UC_L_OverrideLog_LoginResult(userId, OFFERIMPORT, FAILED, App.UserDefaultPropId, IpAddress);
                        BulkUploadUtlity.ShowMessage(Resource.UserDoesNotHavePermissions);
                        Logging.LoggingManager.WriteInfo(LOGGIN_FAILED);
                        UserPasswordBox.Focus();
                        return;
                    }
                }
            }

            if (!loginSuccess)
            {
                AuthenticationDAL.USP_UC_L_OverrideLog_LoginResult(userId, OFFERIMPORT, FAILED, App.UserDefaultPropId, IpAddress);
                BulkUploadUtlity.ShowMessage(Resource.InvalidLogin);
                Logging.LoggingManager.WriteInfo(LOGGIN_FAILED);
                UserPasswordBox.Focus();
            }
        }

        /// <summary>
        /// Handles the OnSelectionChanged event of the LstDomainName control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void LstDomainName_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                LoggingManager.WriteError("domain list on selection changed"+Environment.NewLine);
                Properties.Settings.Default.Domain = ((Domain)LstDomainName.SelectedValue).Name;

                foreach (Domain domain in LstDomainName.Items)
                {
                    LoggingManager.WriteError(domain.Name+Environment.NewLine);
                    domain.ForColor = "#7B797A";
                    domain.BackColor = "#282828";
                    domain.StarImage = "pack://application:,,,/Images/domaindefault-inactive.png";
                    domain.CheckImage = "pack://application:,,,/Images/unchecked-gray.png";
                }

                LstDomainName.BeginInit();
                Domain selected = (Domain)LstDomainName.SelectedItem;
                selected.CheckImage = "pack://application:,,,/Images/checked-gray.png";
                selected.StarImage = "pack://application:,,,/Images/domaindefault-active.png";
                selected.ForColor = "#FFF";
                selected.BackColor = "#282828";
                LstDomainName.EndInit();

                TxtDomainName.Foreground = new SolidColorBrush(Colors.Black);
                TxtDomainName.Text = Properties.Settings.Default.Domain;
                pup.IsOpen = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("LstDomainName_OnSelectionChanged", OFFERUPLOADUTILITY, ex.Message);
            }

        }

        /// <summary>
        /// Handles the MouseDown event of the TxtDomainName control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void TxtDomainName_MouseDown(object sender, MouseButtonEventArgs e)
        {
            btnToggleUserMenu.IsChecked = !btnToggleUserMenu.IsChecked;
        }

        /// <summary>
        /// Handles the PasswordChanged event of the UserPasswordBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(UserPasswordBox.Password))
            {
                PasswordHintText.Visibility = System.Windows.Visibility.Visible;                
            }
            else
            {
                PasswordHintText.Visibility = System.Windows.Visibility.Collapsed;
            }            
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.IDisposable" />
    public class OverrideCursor : IDisposable
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="OverrideCursor"/> class.
        /// </summary>
        /// <param name="changeToCursor">The change to cursor.</param>
        public OverrideCursor(Cursor changeToCursor)
        {
            Mouse.OverrideCursor = changeToCursor;
        }

        #region IDisposable Members

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Mouse.OverrideCursor = null;
        }

        #endregion
    }

    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.ComponentModel.INotifyPropertyChanged" />
    public class Domain : INotifyPropertyChanged
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long ID { get; set; }
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        #region INotifyPropertyChanged implementation

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Called when [property changed].
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        /// <summary>
        /// For color
        /// </summary>
        private string _forColor;
        /// <summary>
        /// The back color
        /// </summary>
        private string _backColor;
        /// <summary>
        /// The star image
        /// </summary>
        private string _starImage;
        /// <summary>
        /// The check image
        /// </summary>
        private string _checkImage;

        /// <summary>
        /// Gets or sets for color.
        /// </summary>
        /// <value>
        /// For color.
        /// </value>
        public string ForColor
        {
            get { return _forColor; }
            set
            {
                _forColor = value;
                OnPropertyChanged("ForColor");
            }
        }

        /// <summary>
        /// Gets or sets the color of the back.
        /// </summary>
        /// <value>
        /// The color of the back.
        /// </value>
        public string BackColor
        {
            get { return _backColor; }
            set
            {
                _backColor = value;
                OnPropertyChanged("BackColor");
            }
        }
        /// <summary>
        /// Gets or sets the star image.
        /// </summary>
        /// <value>
        /// The star image.
        /// </value>
        public string StarImage
        {
            get { return _starImage; }
            set
            {
                _starImage = value;
                OnPropertyChanged("StarImage");
            }
        }
        /// <summary>
        /// Gets or sets the check image.
        /// </summary>
        /// <value>
        /// The check image.
        /// </value>
        public string CheckImage
        {
            get { return _checkImage; }
            set
            {
                _checkImage = value;
                OnPropertyChanged("CheckImage");
            }
        }
    }
}
