using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ATI.Loyalty.Doorman.Client.Properties;
using HA.HALo.Lounge.Client.Model;
using HA.HALo.Lounge.Client.ViewModel;
using HA.HALo.Lounge.Common.Entity;

namespace HA.HALo.Lounge.Client
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : UserControl
    {
        Control FocusCtrl;

        public Login()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(Login_Loaded);
        }

        void Login_Loaded(object sender, RoutedEventArgs e)
        {
            cboDomain.ItemsSource = LoungeConfiguration.Instance().ConfigData.ADDomains;
            cboLocations.ItemsSource = LoungeConfiguration.Instance().ConfigData.Locations;
            dBox.OnDialogClose += new CloseDialogBox(dBox_OnDialogClose);
        }

        void dBox_OnDialogClose()
        {
            if (FocusCtrl != null)
            {
                FocusCtrl.Focus();
            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (Validate())
            {
                ctrlProcessing.Message = "Login...";
                ctrlProcessing.Visibility = System.Windows.Visibility.Visible;

                Domain selectedDomain = cboDomain.SelectedItem as Domain;
                LoungeLocation selectedLounge = cboLocations.SelectedItem as LoungeLocation;

                Dispatcher.BeginInvoke(DispatcherPriority.Background, new ThreadStart(() =>
                               {
                                   LoginResponse response = LoungeModel.Login(txtUserID.Text.Trim(), txtPassword.Password.Trim(), selectedDomain.ADDomainName, selectedLounge.ID);
                                   ctrlProcessing.Visibility = System.Windows.Visibility.Collapsed;
                                   if (response != null && response.Success)
                                   {
                                       LandingVM landingVN = new LandingVM
                                       {
                                           UserID = txtUserID.Text.Trim(),
                                           LocationID = selectedLounge.ID,
                                           LocationName = selectedLounge.Name,
                                           IsOverridePermission = response.IsOverridePermission,
                                           EntryPrice = response.EntryPrice,
                                           ACSCID = response.ACSCID,
                                           HasOverridePermission = response.HasOverridePermission,
                                           ChoiceDisplayText = LoungeConfiguration.Instance().ConfigData.ChoiceDisplayText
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
                                       ((MainWindow)this.Parent).NavigateTo(landing);
                                   }
                                   else
                                   {
                                       FocusCtrl = txtUserID;
                                       dBox.Message = Constants.INVALID_USER;
                                       dBox.Visibility = System.Windows.Visibility.Visible;
                                   }
                               }));
            }


        }

        bool Validate()
        {
            if (string.IsNullOrEmpty(txtUserID.Text))
            {
                FocusCtrl = txtUserID;
                dBox.Message = Constants.INVALID_USER;
                dBox.Visibility = System.Windows.Visibility.Visible;
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                FocusCtrl = txtPassword;
                dBox.Message = Constants.INVALID_USER;
                dBox.Visibility = System.Windows.Visibility.Visible;
                return false;
            }

            if (cboDomain.SelectedIndex == -1)
            {
                FocusCtrl = cboDomain;
                dBox.Message = Constants.INVALID_USER;
                dBox.Visibility = System.Windows.Visibility.Visible;
                return false;
            }

            if (cboLocations.SelectedIndex == -1)
            {
                FocusCtrl = cboLocations;
                dBox.Message = Constants.INVALID_USER;
                dBox.Visibility = System.Windows.Visibility.Visible;
                return false;
            }

            FocusCtrl = null;

            return true;
        }
    }
}
