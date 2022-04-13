using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ATI.Loyalty.Common.CardReader;
using ATI.Loyalty.Common.CardReader.Factory;
using ATI.Loyalty.Common.CardReader.Interface;
using ATI.Loyalty.Common.CardReader.Parser;
using ATI.Loyalty.Common.CardReader.Serial;
using ATI.Loyalty.Doorman.Client.LoungeClient;
using HA.HALo.Lounge.Client.Model;
using HA.HALo.Lounge.Client.ViewModel;
using HA.HALo.Lounge.Common.Entity;

namespace HA.HALo.Lounge.Client
{

    /// <summary>
    /// Interaction logic for Landing.xaml
    /// </summary>
    /// 
    public partial class Landing : UserControl
    {
        private ICardReader icrReader;
        private delegate void HandleCardSwipeDelegate(CardTrackParsedEventArgs cardId);
        private HandleCardSwipeDelegate _handleCardSwipe;

        public Landing()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(Landing_Loaded);
            _handleCardSwipe = new HandleCardSwipeDelegate(HandleCardSwipe);
        }

        void Landing_Loaded(object sender, RoutedEventArgs e)
        {
            CardReaderFactory crFactory = new CardReaderFactory();

            if (CardSwipeConfig.SwipeMode == 0)
            {
                SerialConnectionProperties serialConnectionProp = new SerialConnectionProperties();
                serialConnectionProp.ComPort = CardSwipeConfig.ComPort;
                icrReader = crFactory.Create(serialConnectionProp);
            }
            else if (CardSwipeConfig.SwipeMode == 1)
            {
                txtCardSwipeInput.IsEnabled = true;
                txtCardSwipeInput.Visibility = Visibility.Visible;
                icrReader = crFactory.Create(txtCardSwipeInput);
            }

            icrReader.CardSwiped += new CardSwipedHandler(this.CardSwipedDelegate);

            try
            {
                if (icrReader != null)
                {
                    icrReader.Connect();
                    icrReader.Enabled = true;
                }
            }
            catch
            {
                icrReader = null;
                dBox.Message = Constants.CARD_INITIALIZATION_ERROR;
                dBox.Visibility = System.Windows.Visibility.Visible;
            }
        }

        private void CardSwipedDelegate(object sender, CardTrackParsedEventArgs e)
        {
            this.Dispatcher.Invoke(_handleCardSwipe, e);
        }

        private void HandleCardSwipe(CardTrackParsedEventArgs e)
        {
            if (CardSwipeConfig.TrackNumber == 1)
            {
                if (e.CardTrack == CardTrack.TrackOne)
                {
                    ACSCCardParser cardParser = new ACSCCardParser();
                    string universalID = cardParser.Parse(e.TrackData);
                    if (!string.IsNullOrEmpty(universalID))
                    {
                        LoadPlayer(universalID);
                    }
                    else
                    {
                        dBox.Message = Constants.SWIPE_ERROR;
                        dBox.Visibility = System.Windows.Visibility.Visible;
                    }
                }
            }
            else if (CardSwipeConfig.TrackNumber == 2)
            {
                if (e.CardTrack == CardTrack.TrackTwo)
                {
                    ATICardParser atiCardParser = new ATICardParser();

                    string universalID = atiCardParser.Parse(e.TrackData);
                    if(string.IsNullOrEmpty(universalID) && CardSwipeConfig.UseLegacyCard == 1)
                    {
                        ATILegacyCardParser atiLegacyCardParser = new ATILegacyCardParser();
                        universalID = atiLegacyCardParser.Parse(e.TrackData);
                    }
                    
                    if (!string.IsNullOrEmpty(universalID))
                    {
                        LoadPlayer(universalID);
                    }
                    else
                    {
                        dBox.Message = Constants.SWIPE_ERROR;
                        dBox.Visibility = System.Windows.Visibility.Visible;
                    }
                }
            }
        }

        private void btnAdmitUncardedGuest_Click(object sender, RoutedEventArgs e)
        {
            bdrAdmitGuest.Visibility = System.Windows.Visibility.Visible;
            brdCard.Visibility = System.Windows.Visibility.Collapsed;
            popCardedUser.Visibility = System.Windows.Visibility.Collapsed;
            LandingVM userInfo = this.DataContext as LandingVM;
            LoungeAccessPanel panel = new LoungeAccessPanel();
            panel.DataContext = new LoungeAccess
            {
                CompedGuest = 1,
                CreditPerGuest = 100,
                IsCompActive = true,
                UserInfo = userInfo,
                IsUnCardedAccess = true
            };
            panel.OnShowMessage += DisplayMessage;
            panel.OnProcesing += new Processing(panel_OnProcesing);
            panel.OnShowHome += new ShowHome(panel_OnShowHome);
            bdrAdmitGuest.Child = panel;
        }

        void DisplayMessage(string strMsg, bool isSuccess)
        {
            dBox.Message = strMsg;
            if (isSuccess) { dBox.OnDialogClose += new CloseDialogBox(dBox_OnDialogClose); }
            dBox.Visibility = System.Windows.Visibility.Visible;
        }

        void dBox_OnDialogClose()
        {
            bdrAdmitGuest.Visibility = System.Windows.Visibility.Collapsed;
            brdCard.Visibility = System.Windows.Visibility.Visible;
            if (icrReader != null) { icrReader.Enabled = true; }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)this.Parent).NavigateTo(new Login());
        }

        void panel_OnShowHome(bool isTrue)
        {
            txtPlayerID.Text = string.Empty;
            brdCard.Visibility = Visibility.Visible;
            if (icrReader != null) { icrReader.Enabled = true; }
        }

        private void btnCard_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text = string.Empty;

            if (popCardedUser.Visibility == Visibility.Visible)
            {
                popCardedUser.Visibility = Visibility.Collapsed;
                if (icrReader != null) icrReader.Enabled = true;
            }
            else
            {
                popCardedUser.Visibility = Visibility.Visible;
                if (icrReader != null) icrReader.Enabled = false;
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            popCardedUser.Visibility = Visibility.Collapsed;
            if (icrReader != null) icrReader.Enabled = true;
        }

        private void btnCardedPlayer_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtPlayerID.Text))
            {
                LoadPlayer(txtPlayerID.Text);
            }
        }

        private void LoadPlayer(string universalID)
        {
            LandingVM landingVM = this.DataContext as LandingVM;

            universalID.Trim();

            if (landingVM != null)
            {
                popCardedUser.Visibility = Visibility.Collapsed;
                ctrlProcessing.Message = "Loading Player...";
                ctrlProcessing.Visibility = System.Windows.Visibility.Visible;

                Dispatcher.BeginInvoke(DispatcherPriority.Background, new ThreadStart(() =>
                {
                    try
                    {
                        Common.Entity.PlayerInfoResponse info = LoungeModel.GetPlayerInfo(universalID, landingVM.LocationID);

                        if (info == null)
                        {
                            dBox.Message = "Player Not Found.";
                            dBox.Visibility = System.Windows.Visibility.Visible;
                        }
                        else if (info.IsExcluded)
                        {
                            if (info.IsAllowOverride)
                            {
                                dBox.Message = info.ExclusionDescription;
                                if (landingVM.HasOverridePermission)
                                {
                                    dBox.IsOverRideVisible = System.Windows.Visibility.Visible;
                                    dBox.OnOverride += () => { AdmitGuest(universalID, info); };
                                }
                                dBox.Visibility = System.Windows.Visibility.Visible;
                            }
                            else
                            {
                                dBox.Message = info.ExclusionDescription;
                                dBox.Visibility = System.Windows.Visibility.Visible;
                            }
                        }
                        else if (!info.Success)
                        {
                            if (!string.IsNullOrEmpty(universalID) && CardSwipeConfig.UseLegacyCard == 1)
                            {
                                universalID = LoungeModel.GetUniversalIdFromLegacy(universalID);
                                LoadPlayer(universalID);
                                return;
                            }
                            dBox.Message = "Player Not Found.";
                            dBox.Visibility = System.Windows.Visibility.Visible;
                        }
                        else // all tests pass, player is valid
                        {
                            AdmitGuest(universalID, info);
                        }

                        ctrlProcessing.Visibility = System.Windows.Visibility.Collapsed;
                    }
                    catch
                    {
                        dBox.Message = "Player Not Found.";
                        dBox.Visibility = System.Windows.Visibility.Visible;
                        ctrlProcessing.Visibility = System.Windows.Visibility.Collapsed;
                    }

                }));
            }

        }

        private void AdmitGuest(string universalID, Common.Entity.PlayerInfoResponse info)
        {

            LandingVM landingVM = this.DataContext as LandingVM;

            if (icrReader != null) { icrReader.Enabled = false; }

            bdrAdmitGuest.Visibility = System.Windows.Visibility.Visible;

            landingVM.EntryPrice = info.EntryPrice;

            LoungeConfiguration config = LoungeConfiguration.Instance();
            NumberFormatterFormatObject numberFormat = config.ConfigData.NumberFormat;

            decimal amount = Convert.ToDecimal(info.BucketBalance);
            amount = NumberFormatterUtil.Format(amount, numberFormat);

            info.BucketBalance = Convert.ToInt64(amount);

            LoungeAccess loungeData = new LoungeAccess
            {
                PlayerFullName = info.PlayerFullName,
                FirstName = info.FirstName,
                LastName = info.LastName,
                PlayerID = info.PlayerID,
                UniversalPlayerID = info.UniversalPlayerID,
                PlayerTierID = info.PlayerTierID,
                IsFreeEntry = info.FreeEntry,
                PlayerTierName = info.PlayerTierName,
                EntriesPerDay = info.EntriesPerDay,
                EntriesRedeemed = info.EntriesRedeemed,
                ChoiceCreditBalance = info.BucketBalance,
                CreditPerGuest = landingVM.EntryPrice,
                IsAllowOverride = info.IsAllowOverride,
                UserInfo = landingVM,
                IsChargeActive = true,
                IsUnCardedAccess = false,
                TierDisplayText = config.ConfigData.TierDisplayText,
                ChoiceDisplayText = config.ConfigData.ChoiceDisplayText
            };

            loungeData.SetDefaults();

            LoungeAccessPanel panel = new LoungeAccessPanel();
            panel.OnProcesing += new Processing(panel_OnProcesing);
            panel.OnShowMessage += DisplayMessage;
            panel.OnShowHome += new ShowHome(panel_OnShowHome);
            panel.DataContext = loungeData;
            brdCard.Visibility = Visibility.Collapsed;
            bdrAdmitGuest.Child = panel;
        }

        void panel_OnProcesing(bool isTrue)
        {
            if (isTrue)
            {
                ctrlProcessing.Message = "Admit Guest...";
                ctrlProcessing.Visibility = System.Windows.Visibility.Visible;
            }
            else
            {
                ctrlProcessing.Visibility = System.Windows.Visibility.Collapsed;
            }
        }
    }
}
