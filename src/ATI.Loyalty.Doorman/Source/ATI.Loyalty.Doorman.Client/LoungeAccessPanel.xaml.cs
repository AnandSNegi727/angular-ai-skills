using ATI.Loyalty.Common.CardReader;
using ATI.Loyalty.Common.CardReader.Factory;
using ATI.Loyalty.Common.CardReader.Interface;
using ATI.Loyalty.Common.CardReader.Parser;
using ATI.Loyalty.Common.CardReader.Serial;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Helpers;
using HA.HALo.Lounge.Client.Model;
using HA.HALo.Lounge.Client.ViewModel;
using HA.HALo.Lounge.Common.Constants;
using HA.HALo.Lounge.Common.Entity;
using System;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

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
        public LoungeAccessPanel()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(LoungeAccessPanel_Loaded);
            _handleCardSwipe = new LoungeAccessPanel.HandleCardSwipeDelegate(HandleCardSwipe);
            AddHandler(Keyboard.KeyDownEvent, (KeyEventHandler)HandleKeyDownEvent);

            ChannelFactory<ICardService> factory = new ChannelFactory<ICardService>(CARDREADERSERVICE_CONFIGURATION_NAME);
            _cardServiceClient = factory.CreateChannel();
        }

        void LoungeAccessPanel_Loaded(object sender, RoutedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null)
            {
                loungeAccess.SelectedPropCode = LoungeConfiguration.Instance().ConfigData.PropCodes.FirstOrDefault();
                ctrlTripInfo.Show(loungeAccess);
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
                        ATILegacyCardParser atiLegacyCardParser = new ATILegacyCardParser();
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
            grLounge.IsEnabled = true;
        }

        #region NumberPad Related Events
        private void btnNumber_Click(object sender, RoutedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            Button clickedButton = sender as Button;
            if (loungeAccess != null && clickedButton != null)
            {
                if (loungeAccess.KeyPlayerID == "000000000")
                {
                    loungeAccess.InputPlayerID = Convert.ToInt32(clickedButton.Tag);
                }
                else if (loungeAccess.InputPlayerID <= 99999999)
                {
                    loungeAccess.InputPlayerID = (loungeAccess.InputPlayerID * 10) + Convert.ToInt32(clickedButton.Tag);
                }
                ctrlTripInfo.Show(loungeAccess);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null)
            {
                loungeAccess.InputPlayerID = 0;
                ctrlTripInfo.Show(loungeAccess);
            }
        }

        private void btnDown_Click(object sender, RoutedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null && loungeAccess.SelectedPropCode != null)
            {
                var propcodes = LoungeConfiguration.Instance().ConfigData.PropCodes;
                int index = propcodes.FindLastIndex(x => x == loungeAccess.SelectedPropCode);
                if (index > 0)
                {
                    loungeAccess.SelectedPropCode = propcodes[index - 1];
                }
                else
                {
                    loungeAccess.SelectedPropCode = propcodes[propcodes.Count - 1];
                }
                ctrlTripInfo.Show(loungeAccess);
            }
        }

        private void btnUp_Click(object sender, RoutedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null && loungeAccess.SelectedPropCode != null)
            {
                var propcodes = LoungeConfiguration.Instance().ConfigData.PropCodes;
                int index = propcodes.FindLastIndex(x => x == loungeAccess.SelectedPropCode);
                if (index < (propcodes.Count - 1))
                {
                    loungeAccess.SelectedPropCode = propcodes[index + 1];
                }
                else
                {
                    loungeAccess.SelectedPropCode = propcodes[0];
                }
                ctrlTripInfo.Show(loungeAccess);
            }
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
            FindGuest(loungeAccess.GuestInputUniversalPlayerID);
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
            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;

            if (loungeAccess != null)
            {
                if (GuestUPlayerID == loungeAccess.UniversalPlayerID)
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

                            PlayerInfoResponse info = LoungeModel.GetGuestInfo(loungeAccess.UniversalPlayerID, GuestUPlayerID, loungeAccess.UserInfo.LocationID);
                            string errorMessage = loungeAccess.AdmitGuest(info);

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
                ctrlTripInfo.Show(loungeAccess);
            }
        }
        #endregion

        private void btnAdmitGuests_Click(object sender, RoutedEventArgs e)
        {
            if (_icrReader != null) _icrReader.Enabled = false;
            var loungeAccess = this.DataContext as LoungeAccess;
            if (loungeAccess != null && loungeAccess.CompedGuest > 0)
            {
                if (loungeAccess.UserInfo.HasOverridePermission)
                {
                    _cardSwipeEnabled.Cancel();
                    CtrlOverride.Show("Override Required", loungeAccess.UserInfo.UserID, loungeAccess.UserInfo.Domain, loungeAccess, null, LoungeConstants.LoungeGuestExceedOverrideTypeID);
                    grLounge.IsEnabled = false;
                }
                else
                {
                    if (OnShowMessage != null) OnShowMessage("You don't have permission to override", false);
                }
                ctrlTripInfo.Show(loungeAccess);
            }
            else
            {
                AdmitGuest();
            }
        }

        public void AdmitGuest(bool addOverrideLog = false)
        {
            btnAdmitGuests.IsEnabled = false;
            grLounge.IsEnabled = true;
            if (OnProcesing != null) OnProcesing(true);

            Dispatcher.BeginInvoke(DispatcherPriority.Background, new ThreadStart(() =>
            {
                LoungeAccess loungeAccess = this.DataContext as LoungeAccess;

                #region Generate Override Log Entry to Save
                if (addOverrideLog)
                {
                    Int64 reasonId = Convert.ToInt64(((LoungeReasonCode)CtrlOverride.cboReasonCode.SelectedItem).ID);

                    if (loungeAccess != null)
                    {
                        var overrideLogInfo = new OverrideLogInfo
                        {
                            IpAddress = string.Empty,
                            Comments = CtrlOverride.txtComment.Text,
                            SupervisorLogin = loungeAccess.UserInfo.UserID,
                            LoginUserName = loungeAccess.UserInfo.UserID,
                            NewValue = string.Empty,
                            OriginalValue = string.Empty,
                            PlayerId = loungeAccess.PlayerID,
                            PropertyId = 0,
                            CreatedBy = "LOUNGEAPP",
                            TransactionId = 0,
                            ReasonId = reasonId,
                            PasswordUsed = 1,
                            OverrideTypeId = LoungeConstants.LoungeGuestExceedOverrideTypeID
                        };
                        loungeAccess.OverrideLogInfos.Add(overrideLogInfo);
                    }
                }
                #endregion

                if (loungeAccess != null)
                {
                    RedeemRequest request = new RedeemRequest
                    {
                        UserId = loungeAccess.UserInfo.UserID,
                        LoungeId = loungeAccess.UserInfo.LocationID,
                        LoungeName = loungeAccess.UserInfo.LocationName,
                        PlayerId = loungeAccess.PlayerID,
                        UniversalPlayerId = loungeAccess.UniversalPlayerID,
                        ChargedGuest = loungeAccess.ChargedGuest + 1, //Charge primary guest
                        CompedGuest = loungeAccess.CompedGuest,
                        IsOverride = loungeAccess.IsAllowOverride,
                        IsFreeEntry = loungeAccess.EntryPrice > 0 ? false : loungeAccess.IsFreeEntry,
                        CompororId = loungeAccess.UserPassword,
                        ACSCID = loungeAccess.UserInfo.ACSCID,
                        ClientHostName = LoungeConfiguration.Instance().HostName,
                        GuestUniversalPlayerIdCSV = String.Join(",", loungeAccess.GuestList),
                        EntryAmount = loungeAccess.EntryPrice
                    };

                    AdjustmentRequests adjustmentRequest = new AdjustmentRequests()
                    {
                        PlayerId = loungeAccess.PlayerID,
                        BucketId = loungeAccess.BucketId,
                        BucketViewId = loungeAccess.BucketViewId,
                        UserId = loungeAccess.UserInfo.UserID,
                        Password = loungeAccess.UserInfo.Password,
                        Domain = loungeAccess.UserInfo.Domain
                    };
                    RedeemResponse response = LoungeModel.RedeemLoungeEntry(request, adjustmentRequest);

                    if (OnProcesing != null) OnProcesing(false);

                    if (response != null && response.Success)
                    {
                        foreach (OverrideLogInfo data in loungeAccess.OverrideLogInfos)
                        {
                            LoungeModel.InsertOverridingLog(data.IpAddress, data.Comments,
                                data.SupervisorLogin, data.LoginUserName, data.NewValue, data.OriginalValue,
                                data.PlayerId, data.PropertyId, data.CreatedBy, response.redemptionId, data.ReasonId,
                                data.PasswordUsed, data.OverrideTypeId);
                        }

                        Landing landingPage = new Landing();
                        loungeAccess.UserInfo.IsLastLoungEntryAllowed = true;
                        loungeAccess.UserInfo.LastLoungEntryAllowed = string.Format("{0} {1}",
                            loungeAccess.PlayerFullName, loungeAccess.UniversalPlayerID);
                        landingPage.DataContext = loungeAccess.UserInfo;                        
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
                    ctrlTripInfo.Show(loungeAccess);
                }
            }));
            grLounge.IsEnabled = true;
        }

        private void CtrlOverride_OnOverride()
        {
            AdmitGuest(true);
        }

        private void CtrlOverride_OnOnClose()
        {            
            grLounge.IsEnabled = true;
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
                            LoungeAccess loungeAccess = this.DataContext as LoungeAccess;
                            loungeAccess.SelectedPropCode.PropCode = propcode;
                            loungeAccess.InputPlayerID = playeridInt;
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
