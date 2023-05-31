using System.Net;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ATI.Loyalty.Doorman.Client.Properties;
using ATI.Loyalty.Doorman.Client.Model;
using ATI.Loyalty.Doorman.Client.ViewModel;
using ATI.Loyalty.Doorman.Common.Entity;

namespace ATI.Loyalty.Doorman.Client
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : UserControl
    {
        /// <summary>
        /// The login
        /// </summary>
        private const string LOGIN = "Login...";
        /// <summary>
        /// The focus control
        /// </summary>
        Control FocusCtrl;
        /// <summary>
        /// The host name
        /// </summary>
        string HostName = string.Empty;
        /// <summary>
        /// The ip address
        /// </summary>
        string IpAddress = string.Empty;
        public Login()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(Login_Loaded);

        }

        /// <summary>
        /// Handles the Loaded event of the Login control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        void Login_Loaded(object sender, RoutedEventArgs e)
        {
            HostName = Dns.GetHostName();
            IpAddress = Dns.GetHostEntry(HostName).AddressList[0].ToString();
            cboDomain.ItemsSource = DoormanConfiguration.Instance().ConfigData.ADDomains;
            cboLocations.ItemsSource = DoormanConfiguration.Instance().ConfigData.Locations;
            dBox.OnDialogClose += new CloseDialogBox(dBox_OnDialogClose);

            txtUserID.Focus();
        }

        /// <summary>
        /// ds the box on dialog close.
        /// </summary>
        void dBox_OnDialogClose()
        {
            if (FocusCtrl != null)
            {
                FocusCtrl.Focus();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnLogin control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (Validate())
            {
                ctrlProcessing.Message = LOGIN;
                ctrlProcessing.Visibility = System.Windows.Visibility.Visible;

                Domain selectedDomain = cboDomain.SelectedItem as Domain;
                DoormanLocation selectedDoorman = cboLocations.SelectedItem as DoormanLocation;
                
                Dispatcher.BeginInvoke(DispatcherPriority.Background, new ThreadStart(() =>
                               {
                                   LoginResponse response = DoormanModel.Login(txtUserID.Text.Trim(), txtPassword.Password.Trim(), selectedDomain.ADDomainName, selectedDoorman.ID,IpAddress);
                                   ctrlProcessing.Visibility = System.Windows.Visibility.Collapsed;
                                   if (response != null && response.Success)
                                   {
                                       LandingVM landingVN = new LandingVM
                                       {
                                           UserID = txtUserID.Text.Trim(),
                                           Domain = selectedDomain.ADDomainName,
                                           LocationID = selectedDoorman.ID,
                                           LocationName = selectedDoorman.Name,
                                           IsOverridePermission = response.IsOverridePermission,
                                           ACSCID = response.ACSCID,
                                           HasOverridePermission = response.HasOverridePermission,
                                           HasVoidNonPlayTripPermission = response.HasVoidNonPlayTripPermission,
                                           Password = txtPassword.Password.Trim()

                                       };
                                       Landing landing = new Landing();
                                       landing.DataContext = landingVN;
                                       if (chkSave.IsChecked == true)
                                       {
                                           Settings.Default.Save();
                                       }
                                       else
                                       {
                                           Settings.Default.Reset();
                                       }
                                       Utility.Utility.NavigateTo(landing);
                                       App.IpAddress = IpAddress;
                                       App.UserDefaultPropertyID = DoormanConfiguration.Instance().ConfigData.PropertyId;
                                       App.UserName = txtUserID.Text.Trim();
                                   }
                                   else
                                   {
                                       FocusCtrl = txtUserID;
                                       if (response != null && response.failreason == 1)
                                           dBox.Message = Constants.INVALID_DOMAIN;
                                       else
                                           dBox.Message = Constants.INVALID_USERIDPWD;

                                       dBox.Visibility = System.Windows.Visibility.Visible;
                                   }
                               }));
            }


        }

        /// <summary>
        /// Validates this instance.
        /// </summary>
        /// <returns></returns>
        bool Validate()
        {
            if (string.IsNullOrEmpty(txtUserID.Text))
            {
                FocusCtrl = txtUserID;
                dBox.Message = Constants.INVALID_USERIDPWD;
                dBox.Visibility = System.Windows.Visibility.Visible;
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                FocusCtrl = txtPassword;
                dBox.Message = Constants.INVALID_USERIDPWD;
                dBox.Visibility = System.Windows.Visibility.Visible;
                return false;
            }

            if (cboDomain.SelectedIndex == -1)
            {
                FocusCtrl = cboDomain;
                dBox.Message = Constants.INVALID_DOMAIN;
                dBox.Visibility = System.Windows.Visibility.Visible;
                return false;
            }

            if (cboLocations.SelectedIndex == -1)
            {
                FocusCtrl = cboLocations;
                dBox.Message = Constants.INVALID_LOCATION;
                dBox.Visibility = System.Windows.Visibility.Visible;
                return false;
            }

            FocusCtrl = null;

            return true;
        }
    }
}
