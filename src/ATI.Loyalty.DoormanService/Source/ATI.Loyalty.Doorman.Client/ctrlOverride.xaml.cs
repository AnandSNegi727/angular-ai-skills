using System;
using System.Collections.Generic;
using System.Linq;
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
using ATI.Loyalty.Doorman.Client.ViewModel;
using ATI.Loyalty.Doorman.Client.Model;
using System.ComponentModel;
using ATI.Loyalty.Doorman.Common.Entity;
using System.Windows.Threading;
using ATI.Loyalty.Doorman.Common.Enums;
using ATI.Loyalty.Doorman.Common.Constants;

namespace ATI.Loyalty.Doorman.Client
{
    public delegate void CloseOverrideBox();
    /// <summary>
    /// Interaction logic for ctrlOverride.xaml
    /// </summary>
    public partial class ctrlOverride : UserControl
    {
        public event CloseOverrideBox OnOverride;
        public event CloseOverrideBox OnClose;
        OverrideInfo overrideinfo = null;

        string UserID { get; set; }
        string Domain { get; set; }
        long DoormanID { get; set; }
        DoormanAccess DoormanData { get; set; }

        public ctrlOverride()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(ctrlOverride_Loaded);

            Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(delegate()
            {
                txtPassword.Focus();
            }));
        }

        void ctrlOverride_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue == true)
            {
                Reset();
            }
        }

        void ctrlOverride_Loaded(object sender, RoutedEventArgs e)
        {
            if (!DesignerProperties.GetIsInDesignMode(this))
            {
                this.IsVisibleChanged += new DependencyPropertyChangedEventHandler(ctrlOverride_IsVisibleChanged);
                cboReasonCode.ItemsSource = DoormanConfiguration.Instance().ConfigData.ReasonCodes.Where(x => x.AccountID == 0);
                overrideinfo = DoormanModel.GetOVerrideType(DoormanConstants.DoormanExcludedOverrideTypeID);
                Reset();
            }
        }

        public string Message
        {
            set
            {
                Close.Focus();
                TxtMessage.Text = (value ?? string.Empty).ToUpper();
            }
        }

        private void Override_Click(object sender, RoutedEventArgs e)
        {
            if (OnOverride != null)
            {
                if (overrideinfo.RequirePassword == true && txtPassword.Password == "")
                {
                    lblErrorMessage.Content = Constants.REQUIRED_PASSWORD;
                    return;
                }
                if (overrideinfo.RequireReasonCode == true && cboReasonCode.SelectedItem == null)
                {
                    lblErrorMessage.Content = Constants.Reason_Code;
                    return;
                }
                if (overrideinfo.RequireComment == true && txtComment.Text == "")
                {
                    lblErrorMessage.Content = Constants.Comment;
                    return;
                }

                LoginResponse response = DoormanModel.Login(UserID, txtPassword.Password, Domain, 0);
                if (response != null && response.Success)
                {
                    OnOverride();
                    this.Visibility = System.Windows.Visibility.Collapsed;
                }
                else
                {
                    lblErrorMessage.Content = Constants.INVALID_PASSWORD;
                    tripInfoOverRideScreen.Show(DoormanData);
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            if (DoormanData.DenialReasonCode == DenialReasonCode.DNQ)
                DoormanModel.DenyDoormanTrip(DoormanID, DoormanData.PlayerID, "DNQ", UserID);
            else if (DoormanData.DenialReasonCode == DenialReasonCode.EXCLUDED)
                DoormanModel.DenyDoormanTrip(DoormanID, DoormanData.PlayerID, "Excluded", UserID);

            this.Visibility = System.Windows.Visibility.Collapsed;

            if (OnClose != null)
            {
                OnClose();
            }
        }

        private void Reset()
        {
            txtPassword.Password = string.Empty;
            UserID = string.Empty;
            Domain = string.Empty;
            this.DataContext = null;
            this.DataContext = new OverrideVM
            {
                ShowPassword = overrideinfo.ShowPassword,
                ShowComment = overrideinfo.ShowComment,
                ShowReasonCode = overrideinfo.ShowReasonCode,
                RequirePassword = overrideinfo.RequirePassword,
                RequireComment = overrideinfo.RequireComment,
                RequireReasonCode = overrideinfo.RequireReasonCode
            };

            //Set Default Control Selected
            var vm = this.DataContext as OverrideVM;
            if (vm.ShowPassword)
            {
                Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(delegate() { txtPassword.Focus(); }));
                lblErrorMessage.Content = Constants.REQUIRED_PASSWORD;
            }
            else if (vm.ShowReasonCode)
            {
                Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(delegate() { cboReasonCode.Focus(); }));
                lblErrorMessage.Content = Constants.Reason_Code;
            }
            else if (vm.ShowComment)
            {
                Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(delegate() { txtComment.Focus(); }));
                lblErrorMessage.Content = Constants.Comment;
            }
        }

        public void Show(string message, string userId, string domain, DoormanAccess doormanData, long? doormanId, long overrideTypeId)
        {
            this.Visibility = System.Windows.Visibility.Visible;
            BdrDenialMessage.Visibility = Visibility.Collapsed;
            TxtMessage.Text = message.ToUpper();
            UserID = userId;
            Domain = domain;
            DoormanData = doormanData;
            DoormanID = doormanId == (long?)null ? 0 : doormanId.Value;
            gridPlayerInfo.DataContext = DoormanData;
            if (!string.IsNullOrEmpty(DoormanData.DenialReason))
            {
                BdrDenialMessage.Visibility = Visibility.Visible;
                lblDenialMessage.Text = DoormanData.DenialReason;
            }
            tripInfoOverRideScreen.Show(doormanData);
            overrideinfo = DoormanModel.GetOVerrideType(overrideTypeId);

            if (overrideTypeId == DoormanConstants.VoidDoormanTripOverrideTypeID)
                Override.Style = (Style)Application.Current.Resources["stlBtnVoid"];
            else
                Override.Style = (Style)Application.Current.Resources["stlBtnOverride"];
        }

        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            OverrideVM vm = this.DataContext as OverrideVM;
            vm.PasswordValue = txtPassword.Password;
        }

        private void Override_OnGotFocus(object sender, RoutedEventArgs e)
        {

        }
    }
}
