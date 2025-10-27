using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.ServiceModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Authentication.Interfaces;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Common;

namespace UniMerge.Controls
{
    /// <summary>
    /// Interaction logic for uctlLoginPanel.xaml
    /// </summary>
    /// <seealso cref="System.Windows.Controls.UserControl" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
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
        /// The filter
        /// </summary>
        private const string FILTER = "DefaultFlag = 1";
        /// <summary>
        /// The propertyid
        /// </summary>
        private const string PROPERTYID = "PropertyID";
        /// <summary>
        /// The signin button click
        /// </summary>
        private const string SIGNIN_BUTTON_CLICK = "SignInButton_Click";
        /// <summary>
        /// The utclloginpanel
        /// </summary>
        private const string UTCLLOGINPANEL = "UniMerge.uctlLoginPanel";
        /// <summary>
        /// The header
        /// </summary>
        private const string HEADER = "Header";
        /// <summary>
        /// The domain lower
        /// </summary>
        private const string DOMAIN_LOWER = "Domain";

        /// <summary>
        /// The mergedapaccount
        /// </summary>
        private const string MERGEDAPACCOUNT = "MERGEDAPACCOUNT";

        /// <summary>
        /// The mergecmscreditaccount
        /// </summary>
        private const string MERGECMSCREDITACCOUNT = "MERGECMSCREDITACCOUNT";

        /// <summary>
        /// The mergemassoperation
        /// </summary>
        private const string MERGEMASSOPERATION = "MERGEMASSOPERATION";

        /// <summary>
        /// The mergeviewalloperations
        /// </summary>
        private const string MERGEVIEWALLOPERATIONS = "MERGEVIEWALLOPERATIONS";

        /// <summary>
        /// The mergeinquiry
        /// </summary>
        private const string MERGEINQUIRY = "MERGEINQUIRY";

        /// <summary>
        /// The unmergeoperation
        /// </summary>
        private const string UNMERGEOPERATION = "UNMERGEOPERATION";

        /// <summary>
        /// The unimerge
        /// </summary>
        private const string UNIMERGE = "UniMerge";
        /// <summary>
        /// The successful
        /// </summary>
        private const string SUCCESSFUL = "Successful";
        /// <summary>
        /// The walletmerge
        /// </summary>
        private const string WALLETMERGE = "WALLETMERGE";

        /// <summary>
        /// The service client
        /// </summary>
        private IUniMergeWebService _serviceClient = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="uctlLoginPanel"/> class.
        /// </summary>
        public uctlLoginPanel()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>("IUniMergeService");
            _serviceClient = factory.CreateChannel();
            this.Loaded += uctlLoginPanel_Loaded;
        }

        /// <summary>
        /// Handles the Loaded event of the uctlLoginPanel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        void uctlLoginPanel_Loaded(object sender, RoutedEventArgs e)
        {
            UsernameTextBox.Text = string.Empty;
            UserPasswordBox.Password = string.Empty;
            try
            {
                List<DomainInfo> domainList = null;
                try
                {
                    domainList = _serviceClient.LoadDomains();
                }
                catch(Exception ex)
                {
                    LoggingManager.WriteInfo(ex.ToString());
                    domainList = new List<DomainInfo>();
                }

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
                if (ATI.Loyalty.UniMerge.Properties.Settings.Default.RememberMe)
                {
                    UsernameTextBox.Text = ATI.Loyalty.UniMerge.Properties.Settings.Default.UserID;
                    TxtDomainName.Text = ATI.Loyalty.UniMerge.Properties.Settings.Default.Domain;
                    RememberMeCheckBox.IsChecked = true;
                    UserPasswordBox.Focus();
                }
                else
                {
                    TxtDomainName.Text = DOMAIN_LOWER;
                    UsernameTextBox.Focus();
                }
                DependencyObject myPopupPlacementTarget = this;
                Window w = Window.GetWindow(myPopupPlacementTarget);
                if (null != w)
                {
                    w.LocationChanged += delegate (object senders, EventArgs args)
                    {
                        var offset = pup.HorizontalOffset;
                        pup.HorizontalOffset = offset + 1;
                        pup.HorizontalOffset = offset;
                    };
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError("uctlLoginPanel_Loaded", "UniMerge.uctlLoginPanel", ex.ToString());
                _serviceClient.ErrorLog("uctlLoginPanel_Loaded", "UniMerge.uctlLoginPanel", ex.ToString());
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
            App.IpAddress = IpAddress = Dns.GetHostEntry(HostName).AddressList[0].ToString();

            if (!String.IsNullOrWhiteSpace(userId) && !String.IsNullOrWhiteSpace(password) && !String.IsNullOrWhiteSpace(domain))
            {
                using (new OverrideCursor(Cursors.Wait))
                {
                    string groupList = string.Empty;
                    List<string> permissions = new List<string>();
                    bool isRestrictTransaction = false;
                    long defaultProperty = 0;
                    List<ActiveDirectoryGroupInfo> activeDirectoryGroupInfos;

                    try
                    {

                        GetAdGroups(userId, domain, password, ref groupList, out activeDirectoryGroupInfos);

                        if (activeDirectoryGroupInfos != null && activeDirectoryGroupInfos.Count > 0)
                        {

                            loginSuccess = _serviceClient.AuthorizeUser(userId, password, domain, out permissions, out defaultProperty, out isRestrictTransaction, activeDirectoryGroupInfos);

                            if (loginSuccess)
                            {
                                //Save Settings
                                ATI.Loyalty.UniMerge.Properties.Settings.Default.Domain = TxtDomainName.Text;
                                ATI.Loyalty.UniMerge.Properties.Settings.Default.UserID = UsernameTextBox.Text;
                                if (RememberMeCheckBox.IsChecked != null)
                                    ATI.Loyalty.UniMerge.Properties.Settings.Default.RememberMe = RememberMeCheckBox.IsChecked.Value;

                                ATI.Loyalty.UniMerge.Properties.Settings.Default.Save();

                                //get user default property id from ad group list
                                try
                                {
                                    App.AdGroupList = groupList;
                                    App.UserDefaultPropId = defaultProperty;
                                    App.IsRestrictTransaction = isRestrictTransaction;

                                    App.CanMergeDAPPlayer = permissions.Contains(MERGEDAPACCOUNT);
                                    App.CanMergeCreditLimitedPlayer = permissions.Contains(MERGECMSCREDITACCOUNT);
                                    App.CanMergeMassOperation = permissions.Contains(MERGEMASSOPERATION);
                                    App.CanMergeViewAllOperations = permissions.Contains(MERGEVIEWALLOPERATIONS);
                                    App.CanMergeInquiry = permissions.Contains(MERGEINQUIRY);
                                    App.CanUnmerge = permissions.Contains(UNMERGEOPERATION);
                                    App.IsWalletMergeAllowed = permissions.Contains(WALLETMERGE);
                                }
                                catch (Exception ex)
                                {
                                    loginSuccess = true;
                                    _serviceClient.ErrorLog(SIGNIN_BUTTON_CLICK, UTCLLOGINPANEL, ex.ToString());
                                    _serviceClient.OverrideLogLoginResult(userId, UNIMERGE, FAILED, App.UserDefaultPropId, IpAddress);
                                }

                                App.CurrentUserId = userId;
                                App.CurrentDomain = domain;
                                Window parentWindow = Application.Current.MainWindow;
                                var ucHeader = (Controls.uctlHeader)parentWindow.FindName(HEADER);
                                if (ucHeader != null) ucHeader.WillShowMenu();
                                _serviceClient.OverrideLogLoginResult(userId, UNIMERGE, SUCCESSFUL, App.UserDefaultPropId, IpAddress);
                                _serviceClient.AddUpdateUserLogin(TxtDomainName.Text, UsernameTextBox.Text);

                                MergeUtlity.Redirect(this, Constants.UcHome);

                            }
                        }
                        else
                        {                            
                            _serviceClient.ErrorLog(SIGNIN_BUTTON_CLICK, UTCLLOGINPANEL, "No ADGroups found.");                                                        
                        }

                    }
                    catch (Exception ex)
                    {                        
                        _serviceClient.ErrorLog(SIGNIN_BUTTON_CLICK, UTCLLOGINPANEL, ex.ToString());                     
                    }
                }

                if (!loginSuccess)
                {
                    _serviceClient.OverrideLogLoginResult(userId, UNIMERGE, FAILED, App.UserDefaultPropId, IpAddress);
                    MergeUtlity.ShowMessage(Constants.InvalidLogin);
                }
            }
        }

        private void GetAdGroups(string userId, string domain, string password, ref string groupList, out List<ActiveDirectoryGroupInfo> activeDirectoryGroupInfos)
        {
            activeDirectoryGroupInfos = null;
            var adsHelper = _serviceClient.GetActiveDirectorySearcher(domain);
            if (adsHelper != null)
            {
                activeDirectoryGroupInfos = GetUserGroups(adsHelper, userId, password);
            }
            else
            {
                _serviceClient.ErrorLog(SIGNIN_BUTTON_CLICK, UTCLLOGINPANEL, "Couldn't retrieve ADDomain info from database for domain: " + domain);
                MergeUtlity.ShowMessage(Constants.InvalidLogin);
                return;
            }

            if (activeDirectoryGroupInfos != null && activeDirectoryGroupInfos.Count > 0)
            {
                for (int i = 0; i < activeDirectoryGroupInfos.Count; i++)
                {
                    groupList += activeDirectoryGroupInfos[i].GroupName;
                    groupList += ",";
                }
            }
            else
            {
                _serviceClient.ErrorLog(SIGNIN_BUTTON_CLICK, UTCLLOGINPANEL, "No ADGroups found");
            }
        }

        private List<ActiveDirectoryGroupInfo> GetUserGroups(IADSHelper adsHelper, string userId, string password)
        {
            List<ActiveDirectoryGroupInfo> activeDirectoryGroupInfos = new List<ActiveDirectoryGroupInfo>();
            activeDirectoryGroupInfos = adsHelper.GetADUserGroup(userId, password);
            return activeDirectoryGroupInfos;           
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
                ATI.Loyalty.UniMerge.Properties.Settings.Default.Domain = ((Domain)LstDomainName.SelectedValue).Name;

                foreach (Domain domain in LstDomainName.Items)
                {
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


                TxtDomainName.Text = ATI.Loyalty.UniMerge.Properties.Settings.Default.Domain;
                pup.IsOpen = false;
            }
            catch (Exception ex)
            {
                _serviceClient.ErrorLog("LstDomainName_OnSelectionChanged", "UniMerge.uctlLoginPanel", ex.ToString());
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
