using ATI.Loyalty.Common.CardReader;
using ATI.Loyalty.Common.CardReader.Parser;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Doorman.Client.CardReaderService.Factory;
using ATI.Loyalty.Doorman.Client.CardReaderService.Interface;
using ATI.Loyalty.Doorman.Client.CardReaderService.Serial;
using ATI.Loyalty.Doorman.Client.Model;
using ATI.Loyalty.Doorman.Client.ViewModel;
using ATI.Loyalty.Doorman.Common.Constants;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Enums;
using System;
using System.ServiceModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using CardReaderHelper = ATI.Loyalty.Common.Business.Utilities.CardReaderHelper;

namespace ATI.Loyalty.Doorman.Client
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
        private PlayerInfoResponse playerInfo = null;
        private bool CloseDoormanAccess = false;
        private const string DECEASED = "DECEASED";
        private System.Windows.Threading.DispatcherTimer tmr = null;
        private const string CARDREADERSERVICE_CONFIGURATION_NAME = "BasicHttpBinding_ICardService";
        private ICardService _cardServiceClient;
        private CancellationTokenSource _cardSwipeEnabled;
        /// <summary>
		/// The doorman
		/// </summary>
		private const string DOORMAN = "Doorman";
        /// <summary>
        /// The successfull
        /// </summary>
        private const string SUCCESSFULL = "Successful";
        public Landing()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(Landing_Loaded);
            _handleCardSwipe = new HandleCardSwipeDelegate(HandleCardSwipe);
            AddHandler(Keyboard.KeyDownEvent, (KeyEventHandler)HandleKeyDownEvent);
            tmr = new System.Windows.Threading.DispatcherTimer();
            tmr.Tick += new EventHandler(Tmr_Tick);
            tmr.Interval = new TimeSpan(0, 0, 5);
            tmr.Start();
            ChannelFactory<ICardService> factory = new ChannelFactory<ICardService>(CARDREADERSERVICE_CONFIGURATION_NAME);
            _cardServiceClient = factory.CreateChannel();
        }

        ~Landing()
        {
            tmr.Tick -= new EventHandler(Tmr_Tick);
        }

        private void Tmr_Tick(object sender, EventArgs e)
        {
            tmr.Stop();
            LandingVM landingVM = this.DataContext as LandingVM;
            landingVM.IsLastDoormanEntryAllowed = false;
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

            LandingVM landingVM = this.DataContext as LandingVM;
            if (landingVM.HasVoidNonPlayTripPermission)
                TglBtnVoidDoorman.Visibility = Visibility.Visible;
            else
                TglBtnVoidDoorman.Visibility = Visibility.Collapsed;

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

            HandleCardSwipeForScanner();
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
                        txtPlayerID.Text = string.Empty;
                        dBox.Message = GlobalConstants.Invalid_CardSwipe_Error_Msg;
                        dBox.Visibility = System.Windows.Visibility.Visible;
                    }
                }
            }
            else if (CardSwipeConfig.TrackNumber == 2)
            {
                if (e.CardTrack == CardTrack.TrackTwo)
                {

                    CardReaderHelper cardReaderHelper = new CardReaderHelper(GlobalConstants.OasisLoyaltyDB);

                    UC_PL_Player player = cardReaderHelper.GetUniversalIdFromMagneticCardSwipeNumber(e.TrackData);

                    if (!string.IsNullOrEmpty(player.UniversalPlayerID))
                    {
                        LoadPlayer(player.UniversalPlayerID);
                    }
                    else
                    {
                        txtPlayerID.Text = string.Empty;

                        if (player.IsCardSwipe)
                            dBox.Message = GlobalConstants.Invalid_CardSwipe_Error_Msg;
                        else
                            dBox.Message = GlobalConstants.PlayerNotFound + '.';

                        dBox.Visibility = System.Windows.Visibility.Visible;
                    }
                }
            }
        }

        void DisplayMessage(string strMsg, bool isSuccess)
        {
            dBox.Message = strMsg;
            if (isSuccess)
            {
                CloseDoormanAccess = true;
                playerInfo = null;
            }
            dBox.Visibility = System.Windows.Visibility.Visible;
        }

        void dBox_OnDialogClose()
        {
            if (CloseDoormanAccess)
            {
                bdrAdmitGuest.Visibility = System.Windows.Visibility.Collapsed;
                CloseDoormanAccess = false;
                brdCard.Visibility = System.Windows.Visibility.Visible;

                if (icrReader != null)
                {
                    icrReader.Enabled = true;
                }

            }
            popCardedUser.Visibility = Visibility.Collapsed;
            if (icrReader != null) icrReader.Enabled = true;
            txtCardSwipeInput.Focus();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(App.UserName))
            {
                DoormanConfiguration config = DoormanConfiguration.Instance();
                config.LogUserLogin(App.UserName, DOORMAN, SUCCESSFULL, App.UserDefaultPropertyID, App.IpAddress, true);
                App.UserName = null;
            }
            Utility.Utility.NavigateTo(new Login());
        }

        void panel_OnShowHome(bool isTrue)
        {
            txtPlayerID.Text = string.Empty;
            brdCard.Visibility = Visibility.Visible;
            if (icrReader != null) { icrReader.Enabled = true; }
            HandleCardSwipeForScanner();
        }

        private void btnCard_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text = string.Empty;
            _cardSwipeEnabled.Cancel();
            if (popCardedUser.Visibility == Visibility.Visible)
            {
                popCardedUser.Visibility = Visibility.Collapsed;
                if (icrReader != null) icrReader.Enabled = true;
                txtCardSwipeInput.Focus();
            }
            else
            {
                popCardedUser.Visibility = Visibility.Visible;
                if (icrReader != null) icrReader.Enabled = false;
                txtPlayerID.Focus();
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            popCardedUser.Visibility = Visibility.Collapsed;
            if (icrReader != null) icrReader.Enabled = true;
        }

        private void btnCardedPlayer_Click(object sender, RoutedEventArgs e)
        {
            string UnivID = txtPlayerID.Text.Trim();
            if (!string.IsNullOrWhiteSpace(UnivID))
            {
                LoadPlayer(UnivID);
            }
        }

        private void LoadPlayer(string universalID)
        {
            LandingVM landingVM = this.DataContext as LandingVM;

            if (landingVM != null)
            {
                popCardedUser.Visibility = Visibility.Collapsed;
                ctrlProcessing.Message = "Loading Player...";
                ctrlProcessing.Visibility = System.Windows.Visibility.Visible;

                Dispatcher.BeginInvoke(DispatcherPriority.Background, new ThreadStart(() =>
                {
                    try
                    {
                        //string UnivID = Utility.StringModifier.AdjustUniversalPlayerIdLength(universalID);
                        playerInfo = DoormanModel.GetPlayerInfo(universalID, landingVM.LocationID, landingVM.UserID);

                        if (playerInfo == null || string.IsNullOrEmpty(universalID))
                        {
                            txtPlayerID.Text = string.Empty;
                            dBox.Message = "Player Not Found.";
                            dBox.Visibility = System.Windows.Visibility.Visible;
                        }
                        else if (!playerInfo.Success)
                        {
                            if (!string.IsNullOrEmpty(universalID) && CardSwipeConfig.UseLegacyCard == 1)
                            {
                                universalID = DoormanModel.GetUniversalIdFromLegacy(universalID);
                                LoadPlayer(universalID);
                                return;
                            }
                            txtPlayerID.Text = string.Empty;
                            dBox.Message = "Player Not Found.";
                            dBox.Visibility = System.Windows.Visibility.Visible;
                        }
                        else
                        {
                            if (TglBtnVoidDoorman.IsChecked == true)
                            {
                                DoormanAccess doormanAccessOnject = GetDoormanAccessVM(playerInfo);
                                CtrlVoidDoorman.Show(playerInfo, doormanAccessOnject, landingVM.UserID, landingVM.Domain);
                                txtPlayerID.Text = string.Empty;
                            }
                            else
                            {
                                #region Proceed to DoormanAccessPanel Screen
                                DoormanAccess doormanAccessOnject = GetDoormanAccessVM(playerInfo);

                                if (playerInfo != null && playerInfo.IsPlayerArchive)
                                {
                                    txtPlayerID.Text = string.Empty;
                                    dBox.Visibility = System.Windows.Visibility.Visible;
                                    ctrlProcessing.Visibility = System.Windows.Visibility.Collapsed;
                                    dBox.Message = "Entry not allowed as the player is Archived.";
                                    return;
                                }


                                if (playerInfo != null && playerInfo.IsExcluded)
                                {
                                    if (playerInfo.IsAllowOverride)
                                    {
                                        if (landingVM.HasOverridePermission)
                                        {
                                            if (icrReader != null)
                                            {
                                                icrReader.Connect();
                                                icrReader.Enabled = false;
                                            }

                                            if (doormanAccessOnject.DenialReasonCode == DenialReasonCode.DNQ)

                                                CtrlOverride.Show(playerInfo.ExclusionDescription, landingVM.UserID,
                                                    landingVM.Domain, doormanAccessOnject, landingVM.LocationID, DoormanConstants.DoormanDNQOverrideTypeID);
                                            else
                                                CtrlOverride.Show(playerInfo.ExclusionDescription, landingVM.UserID,
                                                    landingVM.Domain, doormanAccessOnject, landingVM.LocationID, DoormanConstants.DoormanExcludedOverrideTypeID);
                                        }
                                        else
                                        {
                                            txtPlayerID.Text = string.Empty;
                                            dBox.ShowTripInfo(doormanAccessOnject, playerInfo.ExclusionDescription);
                                            dBox.Visibility = System.Windows.Visibility.Visible;
                                        }
                                    }
                                    else
                                    {
                                        if (playerInfo.ExclusionDescription.Equals(DECEASED))
                                        {
                                            txtPlayerID.Text = string.Empty;
                                            dBox.Message = $"Player is {DECEASED}.";
                                            dBox.Visibility = System.Windows.Visibility.Visible;
                                        }
                                        else
                                        {
                                            txtPlayerID.Text = string.Empty;
                                            dBox.Message = playerInfo.ExclusionDescription;
                                            dBox.Visibility = System.Windows.Visibility.Visible;
                                        }
                                    }
                                }
                                else // all tests pass, player is valid
                                {
                                    AdmitGuest(playerInfo, false);
                                }

                                #endregion
                            }
                        }
                        ctrlProcessing.Visibility = System.Windows.Visibility.Collapsed;
                    }
                    catch
                    {
                        txtPlayerID.Text = string.Empty;
                        dBox.Message = "Player Not Found.";
                        dBox.Visibility = System.Windows.Visibility.Visible;
                        ctrlProcessing.Visibility = System.Windows.Visibility.Collapsed;
                    }

                }));
            }
        }

        private DoormanAccess GetDoormanAccessVM(PlayerInfoResponse info)
        {
            if (playerInfo != null)
            {
                LandingVM landingVM = this.DataContext as LandingVM;

                DoormanConfiguration config = DoormanConfiguration.Instance();

                decimal amount = Convert.ToDecimal(info.BucketBalance);
                amount = decimal.Round(amount, 2);

                info.BucketBalance = Convert.ToInt64(amount);

                var doormanData = new DoormanAccess
                {
                    PlayerFullName = info.PlayerFullName,
                    PlayerID = info.PlayerID,
                    UniversalPlayerID = info.UniversalPlayerID,
                    IsFreeEntry = info.FreeEntry,
                    TodaysTierPoint = info.TodaysPoints,
                    PlayerTierName = info.PlayerTierName,
                    EntriesPerDay = info.EntriesPerDay,
                    EntriesRedeemed = info.EntriesRedeemed,
                    IsAllowOverride = info.IsAllowOverride,
                    NTrips = info.NTrips,
                    PointsEarnedInLastNTrips = info.PointsEarnedInLastNTrips,
                    LastTripDate = info.LastTripDate,
                    TotalTripsWithoutPlay = info.TotalTripsWithoutPlay,
                    UserInfo = landingVM,
                    TierDisplayText = config.ConfigData.TierDisplayText,
                    BirthDate = info.BirthDate.ToString("MM/dd/yyyy"),
                    Trips = info.Trips,
                    NonPlayTrips = info.NonPlayTrips,
                    EarnMessage = info.EarnMessage,
                    LossMessage = info.LossMessage,
                    DenialReason = info.DenialReason,
                    WarningMessage = info.WarningMessage,
                    DenialReasonCode = info.DenialReasonCode,
                    EntryPrice = info.EntryPrice,
                    BucketId = info.BucketId,
                    BucketViewId = info.BucketViewId,
                    BucketName = info.BucketViewDisplayName,
                    GroupMasterID= info.GroupMasterID
                };
                doormanData.SetDefaults();

                return doormanData;
            }

            return null;
        }

        private void AdmitGuest(PlayerInfoResponse info, bool addOverrideLog = false)
        {
            DoormanAccess doormanData = GetDoormanAccessVM(info);

            if (doormanData != null)
            {
                bdrAdmitGuest.Visibility = System.Windows.Visibility.Visible;

                if (icrReader != null) { icrReader.Enabled = false; }

                if (addOverrideLog)
                {
                    Int64 reasonId = Convert.ToInt64(((DoormanReasonCode)CtrlOverride.cboReasonCode.SelectedItem).ID);
                    LandingVM landingVM = this.DataContext as LandingVM;

                    long overrideTypeId = DoormanConstants.DoormanExcludedOverrideTypeID;
                    if (info.DenialReasonCode == DenialReasonCode.DNQ)
                        overrideTypeId = DoormanConstants.DoormanDNQOverrideTypeID;

                    if (landingVM != null)
                    {
                        var overrideLogInfo = new OverrideLogInfo
                        {
                            IpAddress = string.Empty,
                            Comments = CtrlOverride.txtComment.Text,
                            SupervisorLogin = landingVM.UserID,
                            LoginUserName = landingVM.UserID,
                            NewValue = string.Empty,
                            OriginalValue = string.Empty,
                            PlayerId = info.PlayerID,
                            PropertyId = 0,
                            CreatedBy = "DOORMANAPP",
                            TransactionId = 0,
                            ReasonId = reasonId,
                            PasswordUsed = 1,
                            OverrideTypeId = overrideTypeId
                        };
                        doormanData.OverrideLogInfos.Add(overrideLogInfo);
                        txtPlayerID.Text = string.Empty;
                    }
                }

                DoormanAccessPanel panel = new DoormanAccessPanel();
                panel.OnProcesing += new Processing(panel_OnProcesing);
                panel.OnShowMessage += DisplayMessage;
                panel.OnShowHome += new ShowHome(panel_OnShowHome);
                panel.DataContext = doormanData;
                brdCard.Visibility = Visibility.Collapsed;
                bdrAdmitGuest.Child = panel;
                _cardSwipeEnabled.Cancel();
            }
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

        private void CtrlOverride_OnOverride()
        {
            AdmitGuest(playerInfo, true);
            TglBtnVoidDoorman.IsChecked = false;
            txtPlayerID.Text = string.Empty;
        }

        private void CtrlOverride_OnClose()
        {
            popCardedUser.Visibility = Visibility.Collapsed;
            if (icrReader != null) icrReader.Enabled = true;
            TglBtnVoidDoorman.IsChecked = false;
            txtPlayerID.Text = string.Empty;
            HandleCardSwipeForScanner();
        }

        private void CtrlVoidDoorman_OnClose()
        {
            popCardedUser.Visibility = Visibility.Collapsed;
            if (icrReader != null) icrReader.Enabled = true;
            TglBtnVoidDoorman.IsChecked = false;
            txtPlayerID.Text = string.Empty;
            HandleCardSwipeForScanner();
        }

        private void HandleKeyDownEvent(object sender, KeyEventArgs e)
        {
            TextBox source = e.OriginalSource as TextBox;
            if (e.Key == Key.Enter && (source != null && source.Name == "txtCardSwipeInput" && source.Text.Length > 11))
            {
                e.Handled = false;
            }
            else
            {
                if (e.Key == Key.F12)
                {
                    tmr.Stop();
                    btnCard_Click(sender, new RoutedEventArgs());
                }
                else if (e.Key == Key.Enter && txtPlayerID.Text == string.Empty)
                {
                    btnCard_Click(sender, new RoutedEventArgs());
                }
            }
        }

        #region Card service Reading

        private void StartReadingFromCardService()
        {
            try
            {
                ATI.Loyalty.Common.Shared.LoggingManager.WriteInfo("Reading data from card reader service start.");

                //Removing existing value from config of card reader service
                _cardServiceClient.RemoveCardSwipe();
                while (!_cardSwipeEnabled.IsCancellationRequested)
                {
                    string xmlString = _cardServiceClient.GetCardSwipe();

                    if (!String.IsNullOrWhiteSpace(xmlString))
                    {
                        _cardServiceClient.RemoveCardSwipe();

                        ATI.Loyalty.Common.Shared.LoggingManager.WriteInfo($"Removed the data from config file of card reader service.");

                        this.Dispatcher.Invoke(() =>
                        {
                            CardReaderHelper cardReaderHelper = new CardReaderHelper(GlobalConstants.OasisLoyaltyDB);

                            UC_PL_Player player = cardReaderHelper.GetUniversalIdFromMagneticCardSwipeNumber(xmlString);
                            if (string.IsNullOrWhiteSpace(player.UniversalPlayerID))
                            {
                                txtPlayerID.Text = string.Empty;
                                if (player.IsCardSwipe)
                                    dBox.Message = GlobalConstants.Invalid_CardSwipe_Error_Msg;
                                else
                                    dBox.Message = GlobalConstants.PlayerNotFound + '.';


                                dBox.Visibility = System.Windows.Visibility.Visible;
                            }
                            else
                            {
                                LoadPlayer(player.UniversalPlayerID);
                            }
                        });
                    }

                }
            }
            catch (Exception ex)
            {
                ATI.Loyalty.Common.Shared.LoggingManager.WriteError($"Error in StartReadingFromCardService when getting the card reader configuration  --> {ex.ToString()}");
            }
            finally
            {
                _cardSwipeEnabled.Cancel();
                ATI.Loyalty.Common.Shared.LoggingManager.WriteInfo("Reading data from card reader service end.");
            }

        }
        /// <summary>
        /// Handle card swipe for 
        /// M500,M280 and M260 scanner
        /// </summary>
        private void HandleCardSwipeForScanner()
        {
            ATI.Loyalty.Common.Shared.LoggingManager.AddCorrelationContext(Guid.NewGuid().ToString());
            _cardSwipeEnabled = new CancellationTokenSource();
            CancellationToken cancelToken = _cardSwipeEnabled.Token;
            Task.Factory.StartNew(() => StartReadingFromCardService(), cancelToken);
        }

        #endregion
    }
}
