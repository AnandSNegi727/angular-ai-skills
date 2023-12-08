using ATI.Loyalty.Common.CardReader;
using ATI.Loyalty.Common.CardReader.Parser;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Helpers;
using ATI.Loyalty.Doorman.Client.CardReaderService.Factory;
using ATI.Loyalty.Doorman.Client.CardReaderService.Interface;
using ATI.Loyalty.Doorman.Client.CardReaderService.Serial;
using ATI.Loyalty.Doorman.Client.Model;
using ATI.Loyalty.Doorman.Client.ViewModel;
using ATI.Loyalty.Doorman.Common.Constants;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Common.Data2.Helper;
using System;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;

namespace ATI.Loyalty.Doorman.Client
{
    public delegate void ShowMessage(string strMessage, bool isSuccess);
    public delegate void ShowHome(bool isTrue);
    public delegate void Processing(bool isTrue);

    /// <summary>
    /// Interaction logic for DoormanAccessPanel.xaml
    /// </summary>
    public partial class DoormanAccessPanel : UserControl
    {
        #region Card Related Methods/Events/Delegates
        private ICardReader _icrReader;
        private delegate void HandleCardSwipeDelegate(CardTrackParsedEventArgs cardId);
        private readonly HandleCardSwipeDelegate _handleCardSwipe;
        #endregion

        private const string CARDREADERSERVICE_CONFIGURATION_NAME = "BasicHttpBinding_ICardService";
        private ICardService _cardServiceClient;

        //public ShowMessage RaiseMsg;
        public event ShowMessage OnShowMessage;
        public event Processing OnProcesing;
        public event ShowHome OnShowHome;        
        private CancellationTokenSource _cardSwipeEnabled;
        public DoormanAccessPanel()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(DoormanAccessPanel_Loaded);
            _handleCardSwipe = new DoormanAccessPanel.HandleCardSwipeDelegate(HandleCardSwipe);
            AddHandler(Keyboard.KeyDownEvent, (KeyEventHandler)HandleKeyDownEvent);

            ChannelFactory<ICardService> factory = new ChannelFactory<ICardService>(CARDREADERSERVICE_CONFIGURATION_NAME);
            _cardServiceClient = factory.CreateChannel();
        }

        void DoormanAccessPanel_Loaded(object sender, RoutedEventArgs e)
        {
            DoormanAccess doormanAccess = this.DataContext as DoormanAccess;
            if (doormanAccess != null)
            {
                doormanAccess.SelectedPropCode = DoormanConfiguration.Instance().ConfigData.PropCodes.FirstOrDefault();
                ctrlTripInfo.Show(doormanAccess);
            }

            CardReaderFactory crFactory = new CardReaderFactory();

            if (CardSwipeConfig.SwipeMode == 0)
            {
                SerialConnectionProperties serialConnectionProp = new SerialConnectionProperties();
                serialConnectionProp.ComPort = CardSwipeConfig.ComPort;
                _icrReader = crFactory.Create(serialConnectionProp);
            }
            else if (CardSwipeConfig.SwipeMode == 1)
            {
                txtCardSwipeInput.IsEnabled = true;
                txtCardSwipeInput.Visibility = Visibility.Visible;
                _icrReader = crFactory.Create(txtCardSwipeInput);
            }

            _icrReader.CardSwiped += new CardSwipedHandler(this.CardSwipedDelegate);

            try
            {
                if (_icrReader != null)
                {
                    _icrReader.Connect();
                    _icrReader.Enabled = true;
                }
            }
            catch
            {
                _icrReader = null;
                if (OnShowMessage != null) OnShowMessage(Constants.CARD_INITIALIZATION_ERROR, false);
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
                    string universalId = cardParser.Parse(e.TrackData);
                    if (!string.IsNullOrEmpty(universalId))
                    {
                        FindGuest(universalId);
                    }
                    else
                    {
                        if (OnShowMessage != null) OnShowMessage(GlobalConstants.Invalid_CardSwipe_Error_Msg, false);
                    }
                }
            }
            else if (CardSwipeConfig.TrackNumber == 2)
            {
                if (e.CardTrack == CardTrack.TrackTwo)
                {
                    ATICardParser atiCardParser = new ATICardParser();

                    string universalID = atiCardParser.Parse(e.TrackData);
                    if (string.IsNullOrEmpty(universalID) && CardSwipeConfig.UseLegacyCard == 1)
                    {
                        ATILegacyCardParser atiLegacyCardParser = new ATILegacyCardParser(ContainerUnity.Resolve<IRepositoryHelper>());
                        universalID = atiLegacyCardParser.Parse(e.TrackData);
                    }

                    if (!string.IsNullOrEmpty(universalID))
                    {
                        FindGuest(universalID);
                    }
                    else
                    {
                        if (OnShowMessage != null) OnShowMessage(GlobalConstants.Invalid_CardSwipe_Error_Msg, false);
                    }
                }
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            if (OnShowHome != null)
            {
                this.Visibility = Visibility.Collapsed;                
                _cardSwipeEnabled.Cancel();
                OnShowHome(true);
            }
            grDoorman.IsEnabled = true;
        }

        #region NumberPad Related Events
        private void btnNumber_Click(object sender, RoutedEventArgs e)
        {
            DoormanAccess doormanAccess = this.DataContext as DoormanAccess;
            Button clickedButton = sender as Button;
            if (doormanAccess != null && clickedButton != null)
            {
                if (doormanAccess.KeyPlayerID == "000000000")
                {
                    doormanAccess.InputPlayerID = Convert.ToInt32(clickedButton.Tag);
                }
                else if (doormanAccess.InputPlayerID <= 99999999)
                {
                    doormanAccess.InputPlayerID = (doormanAccess.InputPlayerID * 10) + Convert.ToInt32(clickedButton.Tag);
                }
                ctrlTripInfo.Show(doormanAccess);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            DoormanAccess doormanAccess = this.DataContext as DoormanAccess;
            if (doormanAccess != null)
            {
                doormanAccess.InputPlayerID = 0;
                ctrlTripInfo.Show(doormanAccess);
            }
        }

        private void btnDown_Click(object sender, RoutedEventArgs e)
        {
            DoormanAccess doormanAccess = this.DataContext as DoormanAccess;
            if (doormanAccess != null && doormanAccess.SelectedPropCode != null)
            {
                var propcodes = DoormanConfiguration.Instance().ConfigData.PropCodes;
                int index = propcodes.FindLastIndex(x => x == doormanAccess.SelectedPropCode);
                if (index > 0)
                {
                    doormanAccess.SelectedPropCode = propcodes[index - 1];
                }
                else
                {
                    doormanAccess.SelectedPropCode = propcodes[propcodes.Count - 1];
                }
                ctrlTripInfo.Show(doormanAccess);
            }
        }

        private void btnUp_Click(object sender, RoutedEventArgs e)
        {
            DoormanAccess doormanAccess = this.DataContext as DoormanAccess;
            if (doormanAccess != null && doormanAccess.SelectedPropCode != null)
            {
                var propcodes = DoormanConfiguration.Instance().ConfigData.PropCodes;
                int index = propcodes.FindLastIndex(x => x == doormanAccess.SelectedPropCode);
                if (index < (propcodes.Count - 1))
                {
                    doormanAccess.SelectedPropCode = propcodes[index + 1];
                }
                else
                {
                    doormanAccess.SelectedPropCode = propcodes[0];
                }
                ctrlTripInfo.Show(doormanAccess);
            }
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            DoormanAccess doormanAccess = this.DataContext as DoormanAccess;
            FindGuest(doormanAccess.GuestInputUniversalPlayerID);
        }

        private void btnCardedPlayer_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGuestPlayerID.Text))
            {
                FindGuest(txtGuestPlayerID.Text);
                ShowHideManualEntry();
            }

        }

        private void FindGuest(string GuestUPlayerID)
        {            
            DoormanAccess doormanAccess = this.DataContext as DoormanAccess;

            if (doormanAccess != null)
            {
                if (GuestUPlayerID == doormanAccess.UniversalPlayerID)
                {
                    if (OnShowMessage != null) OnShowMessage(Constants.PLAYER_ALREADY_ADDED, false);
                }
                else
                {
                    Dispatcher.BeginInvoke(DispatcherPriority.Background, new ThreadStart(() =>
                    {
                        try
                        {
                            if (OnProcesing != null) OnProcesing(true);

                            PlayerInfoResponse info = DoormanModel.GetGuestInfo(doormanAccess.UniversalPlayerID, GuestUPlayerID, doormanAccess.UserInfo.LocationID);
                            string errorMessage = doormanAccess.AdmitGuest(info);

                            if (!string.IsNullOrEmpty(errorMessage))
                            {
                                if (OnShowMessage != null) OnShowMessage(errorMessage, false);
                            }
                            if (OnProcesing != null) OnProcesing(false);
                        }
                        catch
                        {
                            if (OnShowMessage != null) OnShowMessage(Constants.PLAYER_NOT_FOUND, false);
                            if (OnProcesing != null) OnProcesing(false);
                        }
                    }));
                }
                ctrlTripInfo.Show(doormanAccess);
            }
        }
        #endregion

        private void btnAdmitGuests_Click(object sender, RoutedEventArgs e)
        {
            if (_icrReader != null) _icrReader.Enabled = false;
            var doormanAccess = this.DataContext as DoormanAccess;
            if (doormanAccess != null && doormanAccess.CompedGuest > 0)
            {
                if (doormanAccess.UserInfo.HasOverridePermission)
                {
                    _cardSwipeEnabled.Cancel();
                    CtrlOverride.Show("Override Required", doormanAccess.UserInfo.UserID, doormanAccess.UserInfo.Domain, doormanAccess, null, DoormanConstants.DoormanGuestExceedOverrideTypeID);
                    grDoorman.IsEnabled = false;
                }
                else
                {
                    if (OnShowMessage != null) OnShowMessage("You don't have permission to override", false);
                }
                ctrlTripInfo.Show(doormanAccess);
            }
            else
            {
                AdmitGuest();
            }
        }

        public void AdmitGuest(bool addOverrideLog = false)
        {
            btnAdmitGuests.IsEnabled = false;
            grDoorman.IsEnabled = true;
            if (OnProcesing != null) OnProcesing(true);

            Dispatcher.BeginInvoke(DispatcherPriority.Background, new ThreadStart(() =>
            {
                DoormanAccess doormanAccess = this.DataContext as DoormanAccess;

                #region Generate Override Log Entry to Save
                if (addOverrideLog)
                {
                    Int64 reasonId = Convert.ToInt64(((DoormanReasonCode)CtrlOverride.cboReasonCode.SelectedItem).ID);

                    if (doormanAccess != null)
                    {
                        var overrideLogInfo = new OverrideLogInfo
                        {
                            IpAddress = string.Empty,
                            Comments = CtrlOverride.txtComment.Text,
                            SupervisorLogin = doormanAccess.UserInfo.UserID,
                            LoginUserName = doormanAccess.UserInfo.UserID,
                            NewValue = string.Empty,
                            OriginalValue = string.Empty,
                            PlayerId = doormanAccess.PlayerID,
                            PropertyId = 0,
                            CreatedBy = "DOORMANAPP",
                            TransactionId = 0,
                            ReasonId = reasonId,
                            PasswordUsed = 1,
                            OverrideTypeId = DoormanConstants.DoormanGuestExceedOverrideTypeID
                        };
                        doormanAccess.OverrideLogInfos.Add(overrideLogInfo);
                    }
                }
                #endregion

                if (doormanAccess != null)
                {
                    RedeemRequest request = new RedeemRequest
                    {
                        UserId = doormanAccess.UserInfo.UserID,
                        DoormanId = doormanAccess.UserInfo.LocationID,
                        DoormanName = doormanAccess.UserInfo.LocationName,
                        PlayerId = doormanAccess.PlayerID,
                        UniversalPlayerId = doormanAccess.UniversalPlayerID,
                        ChargedGuest = doormanAccess.ChargedGuest + 1, //Charge primary guest
                        CompedGuest = doormanAccess.CompedGuest,
                        IsOverride = doormanAccess.IsAllowOverride,
                        IsFreeEntry = doormanAccess.EntryPrice > 0 ? false : doormanAccess.IsFreeEntry,
                        CompororId = doormanAccess.UserPassword,
                        ACSCID = doormanAccess.UserInfo.ACSCID,
                        ClientHostName = DoormanConfiguration.Instance().HostName,
                        GuestUniversalPlayerIdCSV = String.Join(",", doormanAccess.GuestList),
                        EntryAmount = doormanAccess.EntryPrice
                    };

                    AdjustmentRequests adjustmentRequest = new AdjustmentRequests()
                    {
                        PlayerId = doormanAccess.PlayerID,
                        BucketId = doormanAccess.BucketId,
                        BucketViewId = doormanAccess.BucketViewId,
                        UserId = doormanAccess.UserInfo.UserID,
                        Password = doormanAccess.UserInfo.Password,
                        Domain = doormanAccess.UserInfo.Domain,
                        GroupMasterID= doormanAccess.GroupMasterID
                    };
                    RedeemResponse response = DoormanModel.RedeemDoormanEntry(request, adjustmentRequest);

                    if (OnProcesing != null) OnProcesing(false);

                    if (response != null && response.Success)
                    {
                        foreach (OverrideLogInfo data in doormanAccess.OverrideLogInfos)
                        {
                            DoormanModel.InsertOverridingLog(data.IpAddress, data.Comments,
                                data.SupervisorLogin, data.LoginUserName, data.NewValue, data.OriginalValue,
                                data.PlayerId, data.PropertyId, data.CreatedBy, response.redemptionId, data.ReasonId,
                                data.PasswordUsed, data.OverrideTypeId);
                        }

                        Landing landingPage = new Landing();
                        doormanAccess.UserInfo.IsLastDoormanEntryAllowed = true;
                        doormanAccess.UserInfo.LastDoormanEntryAllowed = string.Format("{0} {1}",
                            doormanAccess.PlayerFullName, doormanAccess.UniversalPlayerID);
                        landingPage.DataContext = doormanAccess.UserInfo;                        
                        _cardSwipeEnabled.Cancel();
                        Utility.Utility.NavigateTo(landingPage);
                    }
                    else
                    {
                        if (response == null)
                        {
                            response = new RedeemResponse();
                        }
                        if (OnShowMessage != null) OnShowMessage(response.ErrorDescription, false);
                        HandleCardSwipeForScanner();
                    }

                    if (_icrReader != null) _icrReader.Enabled = true;
                    ctrlTripInfo.Show(doormanAccess);
                }
            }));
            grDoorman.IsEnabled = true;
        }

        private void CtrlOverride_OnOverride()
        {
            AdmitGuest(true);
        }

        private void CtrlOverride_OnOnClose()
        {            
            grDoorman.IsEnabled = true;
            if (_icrReader != null) _icrReader.Enabled = true;
            txtCardSwipeInput.Focus();            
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
                    ShowHideManualEntry();
                    e.Handled = true;
                }
                else if (e.Key == Key.Enter)
                {
                    if (txtGuestPlayerID.Text == string.Empty)
                    {
                        btnAdmitGuests_Click(sender, new RoutedEventArgs());
                    }
                    else if (txtGuestPlayerID.Text.Length > 2)
                    {
                        string propcode = txtGuestPlayerID.Text.Substring(0, 2);
                        string playerid = txtGuestPlayerID.Text.Substring(2, txtGuestPlayerID.Text.Length - 2);
                        int playeridInt = 0;
                        if (int.TryParse(playerid, out playeridInt))
                        {
                            DoormanAccess doormanAccess = this.DataContext as DoormanAccess;
                            doormanAccess.SelectedPropCode.PropCode = propcode;
                            doormanAccess.InputPlayerID = playeridInt;
                            btnEnter_Click(sender, null);
                            ShowHideManualEntry();
                        }
                    }
                    e.Handled = true;
                }
            }

        }

        private void ShowHideManualEntry()
        {
            txtGuestPlayerID.Text = string.Empty;            
            _cardSwipeEnabled.Cancel();
            if (popCardedUser.Visibility == Visibility.Visible)
            {
                popCardedUser.Visibility = Visibility.Collapsed;
                txtMessage.Visibility = Visibility.Visible;
                if (_icrReader != null) _icrReader.Enabled = true;
                txtCardSwipeInput.Focus();
            }
            else
            {
                popCardedUser.Visibility = Visibility.Visible;
                txtMessage.Visibility = Visibility.Collapsed;
                if (_icrReader != null) _icrReader.Enabled = false;
                txtGuestPlayerID.Focus();
            }
        }

        #region Card service Reading        

        /// <summary>
        /// Handle card swipe for 
        /// M500,M280 and M260 scanner
        /// </summary>
        private void HandleCardSwipeForScanner()
        {
            ATI.Loyalty.Common.Shared.LoggingManager.AddCorrelationContext(Guid.NewGuid().ToString());
            _cardSwipeEnabled = new CancellationTokenSource();
            CancellationToken cancelToken = _cardSwipeEnabled.Token;
            Task.Factory.StartNew(() => StartReadingFromCardService(),cancelToken);
        }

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
                            string universalID = CardReaderHelper.GetUniversalIdFromMagneticCardSwipeNumber(xmlString);

                            if (string.IsNullOrWhiteSpace(universalID))
                            {
                                if (OnShowMessage != null) OnShowMessage(GlobalConstants.Invalid_CardSwipe_Error_Msg, false);
                            }
                            else
                            {
                                FindGuest(universalID);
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
        #endregion
    }
}
