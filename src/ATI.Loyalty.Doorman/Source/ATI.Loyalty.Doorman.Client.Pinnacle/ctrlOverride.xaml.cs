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
using HA.HALo.Lounge.Client.ViewModel;
using HA.HALo.Lounge.Client.Model;
using System.ComponentModel;
using HA.HALo.Lounge.Common.Entity;
using System.Windows.Threading;
using HA.HALo.Lounge.Common.Enums;
using HA.HALo.Lounge.Common.Constants;

namespace HA.HALo.Lounge.Client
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
        long LoungeID { get; set; }
        LoungeAccess LoungeData { get; set; }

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
                cboReasonCode.ItemsSource = LoungeConfiguration.Instance().ConfigData.ReasonCodes.Where(x => x.AccountID == 0);
                overrideinfo = LoungeModel.GetOVerrideType(LoungeConstants.LoungeExcludedOverrideTypeID);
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

                LoginResponse response = LoungeModel.Login(UserID, txtPassword.Password, Domain, 0);
                if (response != null && response.Success)
                {
                    OnOverride();
                    this.Visibility = System.Windows.Visibility.Collapsed;
                }
                else
                {
                    lblErrorMessage.Content = Constants.INVALID_PASSWORD;
                    tripInfoOverRideScreen.Show(LoungeData);
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            if (LoungeData.DenialReasonCode == DenialReasonCode.DNQ)
                LoungeModel.DenyLoungeTrip(LoungeID, LoungeData.PlayerID, "DNQ", UserID);
            else if (LoungeData.DenialReasonCode == DenialReasonCode.EXCLUDED)
                LoungeModel.DenyLoungeTrip(LoungeID, LoungeData.PlayerID, "Excluded", UserID);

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

        public void Show(string message, string userId, string domain, LoungeAccess loungeData, long? loungeId, long overrideTypeId)
        {
            this.Visibility = System.Windows.Visibility.Visible;
            BdrDenialMessage.Visibility = Visibility.Collapsed;
            TxtMessage.Text = message.ToUpper();
            UserID = userId;
            Domain = domain;
            LoungeData = loungeData;
            LoungeID = loungeId == (long?)null ? 0 : loungeId.Value;
            gridPlayerInfo.DataContext = LoungeData;
            if (!string.IsNullOrEmpty(LoungeData.DenialReason))
            {
                BdrDenialMessage.Visibility = Visibility.Visible;
                lblDenialMessage.Text = LoungeData.DenialReason;
            }
            tripInfoOverRideScreen.Show(loungeData);
            overrideinfo = LoungeModel.GetOVerrideType(overrideTypeId);

            if (overrideTypeId == LoungeConstants.VoidLoungeTripOverrideTypeID)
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
