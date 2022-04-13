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
using HA.HALo.Lounge.Client.Model;
using HA.HALo.Lounge.Client.ViewModel;
using HA.HALo.Lounge.Common.Entity;
using System.Windows.Threading;
using System.Threading;

namespace HA.HALo.Lounge.Client
{
    public delegate void ShowMessage(string strMessage, bool isSuccess);
    public delegate void ShowHome(bool isTrue);
    public delegate void Processing(bool isTrue);

    /// <summary>
    /// Interaction logic for LoungeAccessPanel.xaml
    /// </summary>
    public partial class LoungeAccessPanel : UserControl
    {
        //public ShowMessage RaiseMsg;

        public event ShowMessage OnShowMessage;
        public event Processing OnProcesing;
        public event ShowHome OnShowHome;

        public LoungeAccessPanel()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(LoungeAccessPanel_Loaded);

        }

        void LoungeAccessPanel_Loaded(object sender, RoutedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null)
            {
                if (loungeAccess.IsUnCardedAccess)
                {
                    cboReasonCode.ItemsSource = LoungeConfiguration.Instance().ConfigData.ReasonCodes.Where(x => x.AccountID > 0);
                }
                else
                {
                    cboReasonCode.ItemsSource = LoungeConfiguration.Instance().ConfigData.ReasonCodes.Where(x => x.AccountID == 0);
                }
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            if (OnShowHome != null)
            {
                this.Visibility = Visibility.Collapsed;
                OnShowHome(true);
            }
        }

        private void btnNumber_Click(object sender, RoutedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            Button clickedButton = sender as Button;
            if (loungeAccess != null && clickedButton != null)
            {
                if (loungeAccess.IsChargeActive)
                {
                    if (loungeAccess.IsChargeActiveStart)
                    {
                        loungeAccess.ChargedGuest = Convert.ToInt32(clickedButton.Tag);
                        loungeAccess.IsChargeActiveStart = false;
                    }
                    else
                    {
                        if (loungeAccess.ChargedGuest < 10)
                        {
                            string strAppend = string.Format("{0}{1}", loungeAccess.ChargedGuest, clickedButton.Tag);
                            loungeAccess.ChargedGuest = Convert.ToInt32(strAppend);
                        }
                    }
                }
                else
                {
                    if (loungeAccess.IsCompActiveStart)
                    {
                        loungeAccess.CompedGuest = Convert.ToInt32(clickedButton.Tag);
                        loungeAccess.IsCompActiveStart = false;
                    }
                    else
                    {
                        if (loungeAccess.CompedGuest < 10)
                        {
                            string strAppend = string.Format("{0}{1}", loungeAccess.CompedGuest, clickedButton.Tag);
                            loungeAccess.CompedGuest = Convert.ToInt32(strAppend);
                        }
                    }
                }

            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null)
            {
                loungeAccess.ChargedGuest = 0;
                loungeAccess.CompedGuest = 0;
                loungeAccess.SetDefaults();
            }
        }

        private void btnAdmitGuests_Click(object sender, RoutedEventArgs e)
        {
            if (OnProcesing != null) OnProcesing(true);

            Dispatcher.BeginInvoke(DispatcherPriority.Background, new ThreadStart(() =>
            {

                LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
                if (loungeAccess != null)
                {
                    RedeemRequest request = new RedeemRequest
                    {
                        UserId = loungeAccess.UserInfo.UserID,
                        LoungeId = loungeAccess.UserInfo.LocationID,
                        LoungeName = loungeAccess.UserInfo.LocationName,
                        EntryAmount = loungeAccess.UserInfo.EntryPrice,

                        PlayerId = loungeAccess.PlayerID,
                        UniversalPlayerId = loungeAccess.UniversalPlayerID,
                        ChargedGuest = loungeAccess.ChargedGuest,
                        CompedGuest = loungeAccess.CompedGuest,
                        IsOverride = loungeAccess.IsAllowOverride,

                        GamingComped = loungeAccess.GamingComp,
                        NonGamingComped = loungeAccess.NonGamingComp,


                        IsUnCardedPlayer = loungeAccess.IsUnCardedAccess,
                        IsNonGamingComped = loungeAccess.IsNonGamingComped,
                        IsFreeEntry = loungeAccess.IsFreeEntry,

                        ReasonCodeId = cboReasonCode.SelectedIndex != -1 ? loungeAccess.SelectedReasonCode.ID : null,
                        ReasonCode = cboReasonCode.SelectedIndex != -1 ? loungeAccess.SelectedReasonCode.Code : null,
                        AccountNumber = cboReasonCode.SelectedIndex != -1 ? loungeAccess.SelectedReasonCode.AccountNumber : null,
                        CompororId = loungeAccess.CompororID,
                        PrimaryGuestName = loungeAccess.PrimaryGuestName,
                        ACSCID = loungeAccess.UserInfo.ACSCID,
                        ClientHostName = LoungeConfiguration.Instance().HostName

                    };

                    RedeemResponse response = LoungeModel.RedeemLoungeEntry(request);
                    if (OnProcesing != null) OnProcesing(false);

                    if (response != null && response.Success)
                    {
                        if (OnShowMessage != null) OnShowMessage(Constants.ACCESS_GRANTED, true);
                    }
                    else
                    {
                        if (OnShowMessage != null) OnShowMessage(response.ErrorDescription, false);
                    }
                }
            }));
        }

        private void txtComporID_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null)
            {
                loungeAccess.CompororID = txtComporID.Text;
            }
        }


        private void txtPrimaryGuestName_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null)
            {
                loungeAccess.PrimaryGuestName = txtPrimaryGuestName.Text;
            }
        }

        private void txtChargedGuest_GotFocus(object sender, RoutedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null)
            {
                loungeAccess.IsChargeActive = true;
            }
        }

        private void txtCompedGuest_GotFocus(object sender, RoutedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null)
            {
                loungeAccess.IsCompActive = true;
            }
        }

        private void PreviewInputText(object sender, TextCompositionEventArgs e)
        {
            int input;
            if (!int.TryParse(e.Text, out input))
            {
                e.Handled = true;
            }
        }

        private void txtChargedGuest_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null)
            {
                if (!string.IsNullOrEmpty(txtChargedGuest.Text))
                {
                    loungeAccess.ChargedGuest = Convert.ToInt32(txtChargedGuest.Text);
                    txtChargedGuest.CaretIndex = Int16.MaxValue;
                }
                else
                {
                    loungeAccess.ChargedGuest = 0;
                }
            }
        }

        private void txtCompedGuest_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null)
            {
                if (!string.IsNullOrWhiteSpace(txtCompedGuest.Text))
                {
                    loungeAccess.CompedGuest = Convert.ToInt32(txtCompedGuest.Text);
                    txtCompedGuest.CaretIndex = Int16.MaxValue;
                }
                else
                {
                    loungeAccess.CompedGuest = 0;
                }
            }
        }


    }
}
