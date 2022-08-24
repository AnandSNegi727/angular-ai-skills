using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Transactions;
using ATI.Loyalty.Common.CardReader;
using ATI.Loyalty.Common.CardReader.Factory;
using ATI.Loyalty.Common.CardReader.Interface;
using ATI.Loyalty.Common.CardReader.Parser;
using ATI.Loyalty.Common.CardReader.Serial;
using ATI.Loyalty.Common.Shared.Helpers;
using ATI.Loyalty.PlayerPin;
using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.DAL;
using GiftPointsRedemptionClient.Entities;
using GiftPointsRedemptionClient.Logging;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using CardTrack = GiftPointsRedemptionClient.Common.CardTrack;

namespace GiftPointsRedemptionClient.Controls
{
    /// <summary>
    /// Interaction logic for uctlHome.xaml
    /// </summary>
    /// <seealso cref="System.Windows.Controls.UserControl" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public partial class UctlHome
    {
        #region const
        private const string INVENTORY_CASH = "Inventory Cash";
        private const string ENTER_MANUAL_TEXT = "Enter Manually";
        private const string CARDREADERSERVICE_CONFIGURATION_NAME = "BasicHttpBinding_ICardService";
        #endregion

        #region Card Reader
        /// <summary>
        /// The icr reader
        /// </summary>
        private ICardReader _icrReader;

        private ICardService _cardServiceClient;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cardId">The <see cref="CardTrackParsedEventArgs"/> instance containing the event data.</param>
        private delegate void HandleCardSwipeDelegate(CardTrackParsedEventArgs cardId);
        /// <summary>
        /// The handle card swipe
        /// </summary>
        private readonly HandleCardSwipeDelegate _handleCardSwipe;
        /// <summary>
        /// The error flash timer
        /// </summary>
        readonly DispatcherTimer _errFlashTimer = new DispatcherTimer();
        /// <summary>
        /// The error flash timer counter
        /// </summary>
        private int _errFlashTimerCounter;

        private bool CardButtonSwipeEnabled = false;

        #endregion

        #region Control Event
        /// <summary>
        /// Initialize Component
        /// </summary>
        public UctlHome()
        {
            InitializeComponent();
            Loaded += uctlHome_Loaded;
            _handleCardSwipe = HandleCardSwipe;
            ChannelFactory<ICardService> factory = new ChannelFactory<ICardService>(CARDREADERSERVICE_CONFIGURATION_NAME);
            _cardServiceClient = factory.CreateChannel();
        }

        /// <summary>
        /// Reset all controls and set datacontext to be used
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        void uctlHome_Loaded(object sender, RoutedEventArgs e)
        {

            #region Card Reader
            CardReaderFactory crFactory = new CardReaderFactory();

            if (CardSwipeConfig.SwipeMode == 0)
            {
                SerialConnectionProperties serialConnectionProp = new SerialConnectionProperties
                {
                    ComPort = CardSwipeConfig.ComPort
                };
                _icrReader = crFactory.Create(serialConnectionProp);
            }
            else if (CardSwipeConfig.SwipeMode == 1)
            {
                txtHiddnPlayerId.IsEnabled = true;
                txtHiddnPlayerId.Visibility = Visibility.Visible;
                _icrReader = crFactory.Create(txtHiddnPlayerId);
            }

            _icrReader.CardSwiped += CardSwipedDelegate;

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
            }
            #endregion       

            _errFlashTimer.Tick += errFlashTimer_Tick;
            _errFlashTimer.Interval = new TimeSpan(0, 0, 0, 0, 500);

            #region M500 Scanner Card Reader

            CardButtonSwipeEnabled = btnEnterManually.Content.ToString().Equals(ENTER_MANUAL_TEXT, StringComparison.InvariantCultureIgnoreCase);

            ReadDataFromM500Scanner();

            #endregion
        }


        #endregion

        #region Error Flasher
        /// <summary>
        /// Error flashing timer
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void errFlashTimer_Tick(object sender, EventArgs e)
        {
            if (_errFlashTimerCounter < 5)
            {
                _errFlashTimerCounter++;
            }
            else
            {
                DisableErrFlashTimer();
            }
        }

        /// <summary>
        /// Disable Error Flash Timer
        /// </summary>
        private void DisableErrFlashTimer()
        {
            _errFlashTimerCounter = 0;
            //App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgUseKeyBoard;
            _errFlashTimer.Stop();
            lblPlayerMsg.Visibility = Visibility.Visible;
        }
        #endregion

        #region Card Reader Event
        /// <summary>
        /// Card Swipe Event
        /// </summary>
        /// <param name="e">The <see cref="CardTrackParsedEventArgs"/> instance containing the event data.</param>
        private void HandleCardSwipe(CardTrackParsedEventArgs e)
        {
            DisableErrFlashTimer();
            CardButtonSwipeEnabled = false;
            if (CardSwipeConfig.TrackNumber == 1)
            {
                if (e.CardTrack == ATI.Loyalty.Common.CardReader.CardTrack.TrackOne)
                {
                    ACSCCardParser cardParser = new ACSCCardParser();
                    string universalId = cardParser.Parse(e.TrackData);
                    if (!string.IsNullOrEmpty(universalId))
                    {
                        bool isParsed;
                        universalId = CardReader.GetUniversalPlayerID(universalId, CardTrack.Track1, out isParsed);
                        if (isParsed)
                        {
                            txtUniversalPlayerId.Text = universalId;
                            txtPlayerPIN.Password = string.Empty;
                            App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
                        }
                        else
                        {
                            txtUniversalPlayerId.Text = string.Empty;
                            txtPlayerPIN.Password = String.Empty;
                            App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgReSwipeCard;
                        }
                    }
                    else
                    {
                        txtUniversalPlayerId.Text = string.Empty;
                        txtPlayerPIN.Password = String.Empty;
                        App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgReSwipeCard;
                    }
                }
            }
            else if (CardSwipeConfig.TrackNumber == 2)
            {
                if (e.CardTrack == ATI.Loyalty.Common.CardReader.CardTrack.TrackTwo)
                {
                    ATICardParser atiCardParser = new ATICardParser();

                    string universalId = atiCardParser.Parse(e.TrackData);
                    if (string.IsNullOrEmpty(universalId) && CardSwipeConfig.UseLegacyCard == 1)
                    {
                        ATILegacyCardParser atiLegacyCardParser = new ATILegacyCardParser();
                        universalId = atiLegacyCardParser.Parse(e.TrackData);
                    }
                    if (!string.IsNullOrEmpty(universalId))
                    {
                        bool isParsed;
                        universalId = CardReader.GetUniversalPlayerID(universalId, CardTrack.Track1, out isParsed);
                        if (isParsed)
                        {
                            txtUniversalPlayerId.Text = universalId;
                            txtPlayerPIN.Password = string.Empty;
                            App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
                        }
                        else
                        {
                            txtUniversalPlayerId.Text = string.Empty;
                            txtPlayerPIN.Password = String.Empty;
                            App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgReSwipeCard;
                        }
                    }
                    else
                    {
                        txtUniversalPlayerId.Text = string.Empty;
                        txtPlayerPIN.Password = String.Empty;
                        App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgReSwipeCard;
                    }
                }
            }
            else
            {
                txtUniversalPlayerId.Text = string.Empty;
                txtPlayerPIN.Password = String.Empty;
                App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgReSwipeCard;
            }
        }

        /// <summary>
        /// Evnet to add HandleCardSwipe delegate to dispatcher
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="CardTrackParsedEventArgs"/> instance containing the event data.</param>
        private void CardSwipedDelegate(object sender, CardTrackParsedEventArgs e)
        {
            Dispatcher.Invoke(_handleCardSwipe, e);
        }
        #endregion

        #region Button Events
        #region Number Pad
        /// <summary>
        /// Enter the PIN
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnNumber_Click(object sender, RoutedEventArgs e)
        {
            var clickedButton = sender as Button;
            if (clickedButton != null)
            {
                if (txtPlayerPIN.Password.Length < 4)
                    txtPlayerPIN.Password += clickedButton.Tag;
            }
        }
        #endregion

        /// <summary>
        /// Validate User
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnEnter_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                DataContext = App.ObjAwardPurchasesDetail;
                List<TypeInfo> lstUniverseProp = PlayerPinDAL.GetUniversePropCode(true);
                if (string.IsNullOrEmpty(txtUniversalPlayerId.Text))
                {
                    App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgSwipeCard;
                }
                else if (string.IsNullOrEmpty(txtPlayerPIN.Password))
                {
                    App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgInputPin;
                    if (txtPlayerPIN.IsEnabled)
                        txtPlayerPIN.Focus();
                }
                else
                {
                    PlayerInfo objPlayerInfo = PlayerDal.FindPlayer(txtUniversalPlayerId.Text);
                    if (objPlayerInfo != null && objPlayerInfo.PlayerId != 0)
                    {
                        var objPlayerPin = new PlayerPin
                        {
                            connectionString = ConfigurationManager.ConnectionStrings[Constants.HaLoCoreDb].ToString(),
                            EncryptionKey = App.EncryptionKey,
                            PlayerID = objPlayerInfo.PlayerId
                        };
                        objPlayerPin.GetPin();
                        if (objPlayerPin.Pin == txtPlayerPIN.Password && objPlayerPin.LastLockedDateTime == null)
                        {
                            if (objPlayerPin.BadPinCount > 0)
                            {
                                PlayerPinDAL.UpdateBadPinCount(objPlayerPin.PinID, objPlayerInfo.UniversalPlayerId, INVENTORY_CASH, 0, lstUniverseProp[0].ln_Value, INVENTORY_CASH, INVENTORY_CASH);
                            }
                            App.ObjAwardPurchasesDetail.PlayerInformation = new PlayerInfo { GiftPointBalance = objPlayerInfo.GiftPointBalance, IsPlayerExclued = objPlayerInfo.IsPlayerExclued, PlayerId = objPlayerInfo.PlayerId, PlayerName = objPlayerInfo.PlayerName, UniversalPlayerId = objPlayerInfo.UniversalPlayerId, IsPlayerLoaded = objPlayerInfo.IsPlayerLoaded, PropertyID = objPlayerInfo.PropertyID };

                            string exclusionPlanError = string.Empty;
                            if (PlayerDal.IsPlayerRestricted(objPlayerInfo.PlayerId, out exclusionPlanError))
                            {
                                LoggingManager.LogEvent(LogLevel.Error, exclusionPlanError);
                                App.ObjAwardPurchasesDetail.ErrorMessage = exclusionPlanError;
                                _errFlashTimer.Start();
                            }
                            else if (PlayerDal.IsPlayerDeceased(objPlayerInfo.PlayerId) || PlayerDal.IsPlayerMergeVictim(objPlayerInfo.PlayerId))
                            {
                                LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrPlayerExcluded, txtUniversalPlayerId.Text));
                                App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgYouAreExcluded;
                                _errFlashTimer.Start();
                            }
                            else if (objPlayerInfo.IsPlayerLoaded && objPlayerInfo.IsPlayerQualified)
                            {
                                LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrPlayerLogin, objPlayerInfo.UniversalPlayerId));
                                Window parentWindow = Application.Current.MainWindow;
                                var btnLogOut = parentWindow.FindName("btnLogOut") as Button;
                                if (btnLogOut != null)
                                    btnLogOut.Visibility = objPlayerInfo.IsPlayerLoaded
                                        ? Visibility.Visible
                                        : Visibility.Collapsed;
                                App.ObjAwardPurchasesDetail.ShippingAddressList = AddressDal.Get(App.ObjAwardPurchasesDetail.PlayerInformation.PlayerId);
                                App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
                                App.objBucketBalances = BindBucketViewBalances(objPlayerInfo.PlayerId);
                                App.objBucketViews = BindEBBuckets();
                                CardButtonSwipeEnabled = false;
                                ControlUtility.Redirect(ControlConstants.UcScanItem);
                            }
                            else
                            {
                                LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrPlayerWithInActiveItem, txtUniversalPlayerId.Text));
                                App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgPlayerNotQualified;
                            }
                        }
                        else if (objPlayerPin.LastLockedDateTime != null)
                        {
                            LoggingManager.LogEvent(LogLevel.Info, MessageConstants.MsgErrPlayerPinLocked);
                            App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgErrPlayerPinLocked;
                        }
                        else
                        {
                            objPlayerPin.BadPinCount++;
                            List<TypeInfo> lstTransType = PlayerPinDAL.GetType("UNIVERSEPINUPDATE");

                            PlayerPinDAL.UpdateBadPinCount(objPlayerPin.PinID, objPlayerInfo.UniversalPlayerId, INVENTORY_CASH, objPlayerPin.BadPinCount, lstUniverseProp[0].ln_Value, INVENTORY_CASH, INVENTORY_CASH);
                            if (objPlayerPin.BadPinCount >= App.BadPinLimit)
                            {
                                DataSet dsTransaction = null;
                                int playerMod = (int)objPlayerInfo.PlayerId % Convert.ToInt32(ConfigDal.Get("LAWS_ENGINE_TOTAL_PLAYERMOD").ConfigValue1);


                                if (lstTransType.Count > 0 && lstUniverseProp.Count > 0)
                                {
                                    DataSet ds = PlayerPinDAL.GetPropertyByPropID(lstUniverseProp[0].ln_Value);
                                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                                    {
                                        dsTransaction = PlayerPinDAL.TransactionInsert(DateTime.Now.Ticks, lstUniverseProp[0].ln_Value, objPlayerInfo.PlayerId, playerMod, "1.0.0", "UNIVERSEPINUPDATE", "Universe", objPlayerInfo.UniversalPlayerId, Convert.ToString(ds.Tables[0].Rows[0]["CorpProp"]), lstTransType[0].Value);

                                    }
                                }
                                LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrPinNotMatch, txtUniversalPlayerId.Text));
                            }
                            App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgPinNotVerified;
                        }
                    }
                    else
                    {
                        LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrPlayerNotFound, txtUniversalPlayerId.Text));
                        App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgYouAreExcluded;
                        _errFlashTimer.Start();
                    }
                    txtUniversalPlayerId.Text = txtPlayerPIN.Password = string.Empty;
                    txtHiddnPlayerId.Focus();
                }
            }
            catch (Exception ex)
            {
                ATI.Loyalty.Common.Shared.LoggingManager.WriteError($"Error in BtnEnter_OnClick  --> {ex.ToString()}");
            }

        }

        /// <summary>
        /// Clear PIN
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnClearPIN_OnClick(object sender, RoutedEventArgs e)
        {
            txtPlayerPIN.Password = string.Empty;
            if (txtPlayerPIN.IsEnabled)
                txtPlayerPIN.Focus();
        }
        #endregion

        /// <summary>
        /// Enable Keyboard Input
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnEnterManually_Click(object sender, RoutedEventArgs e)
        {
            txtUniversalPlayerId.Text = string.Empty;
            txtPlayerPIN.Password = string.Empty;
            DisableErrFlashTimer();
            if (_icrReader != null && _icrReader.Enabled)
            {
                txtUniversalPlayerId.IsTabStop = true;
                txtPlayerPIN.IsTabStop = true;
                _icrReader.Enabled = false;
                txtUniversalPlayerId.IsEnabled = true;
                txtPlayerPIN.IsEnabled = true;
                if (txtUniversalPlayerId.Text.Length == 11)
                {
                    txtPlayerPIN.Focus();
                }
                else
                {
                    txtUniversalPlayerId.Focus();
                }
                App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgEnterPlayerId;
                btnEnterManually.Content = "Swipe Card";
                CardButtonSwipeEnabled = false;
            }
            else
            {
                if (_icrReader != null)
                {
                    _icrReader.Enabled = true;
                }
                txtUniversalPlayerId.IsEnabled = false;
                txtPlayerPIN.IsEnabled = false;
                txtUniversalPlayerId.IsTabStop = false;
                txtPlayerPIN.IsTabStop = false;
                txtHiddnPlayerId.Focus();
                App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
                btnEnterManually.Content = ENTER_MANUAL_TEXT;
                CardButtonSwipeEnabled = true;
                ReadDataFromM500Scanner();
            }
        }

        /// <summary>
        /// Universal PlayerId Alphanumeric Validation
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="KeyEventArgs"/> instance containing the event data.</param>
        private void TxtUniversalPlayerId_OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if ((e.Key == Key.Enter || e.Key == Key.Tab) && (txtUniversalPlayerId.Text.Length == 11))
            {
                if (txtUniversalPlayerId.Text.Contains("%") || txtUniversalPlayerId.Text.Contains("?") || txtUniversalPlayerId.Text.Contains(";"))
                {
                    txtPlayerPIN.IsTabStop = false;
                    txtUniversalPlayerId.Text = string.Empty;
                    App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgReEnterPlayerId;
                }
                else
                {
                    txtPlayerPIN.IsTabStop = true;
                    txtPlayerPIN.Focus();
                }
            }
            else if (((e.Key >= Key.A && e.Key <= Key.Z) || (e.Key >= Key.D0 && e.Key <= Key.D9 && Keyboard.Modifiers != ModifierKeys.Shift) ||
                      (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)))
            {
                e.Handled = false;

            }
            else if (e.Key != Key.Delete && e.Key != Key.Back && e.Key != Key.Left && e.Key != Key.Right)
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Player PIN Numeric Validation
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="KeyEventArgs"/> instance containing the event data.</param>
        private void TxtPlayerPIN_OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if ((e.Key == Key.Enter) && (txtPlayerPIN.Password.Length == 4))
            {
                BtnEnter_OnClick(sender, new RoutedEventArgs());
            }
            else if (((e.Key >= Key.D0 && e.Key <= Key.D9 && Keyboard.Modifiers != ModifierKeys.Shift) ||
                       (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)))
            {
                e.Handled = false;

            }
            else if (e.Key != Key.Delete && e.Key != Key.Back && e.Key != Key.Left && e.Key != Key.Right)
            {
                e.Handled = true;
            }
        }

        private List<BucketViewPropertyBucketBalance> BindBucketViewBalances(long playerId)
        {
            APIHelper aPIHelper = new APIHelper();
            return aPIHelper.BindBucketBalance(playerId);
        }

        private List<BucketViewInfo> BindEBBuckets()
        {
            APIHelper aPIHelper = new APIHelper();
            return aPIHelper.ValidateBucketViewsWithActiveBucketsOnly();
        }

        private void ReadDataFromM500Scanner()
        {
            Task.Factory.StartNew(() => StartReadingFromCardService());
        }

        private void StartReadingFromCardService()
        {
            ATI.Loyalty.Common.Shared.LoggingManager.WriteInfo("Reading data from card reader service start.");
            try
            {
                //Removing existing value from config of card reader service
                _cardServiceClient.RemoveCardSwipe();

                while (CardButtonSwipeEnabled)
                {
                    try
                    {
                        string xmlString = _cardServiceClient.GetCardSwipe();

                        if (!String.IsNullOrWhiteSpace(xmlString))
                        {
                            _cardServiceClient.RemoveCardSwipe();

                            ATI.Loyalty.Common.Shared.LoggingManager.WriteInfo($"Removed the data from config file of card reader service.");

                            this.Dispatcher.Invoke(() =>
                            {
                                string univeId = CardReaderHelper.GetUniversalIdFromMagneticCardSwipeNumber(xmlString);

                                if (string.IsNullOrWhiteSpace(univeId))
                                {
                                    txtUniversalPlayerId.Text = string.Empty;
                                    txtPlayerPIN.Password = String.Empty;
                                    App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgReSwipeCard;
                                }
                                else
                                {
                                    txtUniversalPlayerId.Text = univeId;
                                    txtPlayerPIN.Password = string.Empty;
                                    App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
                                }
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        ATI.Loyalty.Common.Shared.LoggingManager.WriteError($"Error in StartReadingFromCardService --> {ex.ToString()}");
                    }

                }
            }
            catch (Exception ex)
            {
                ATI.Loyalty.Common.Shared.LoggingManager.WriteError($"Error in StartReadingFromCardService when getting the card reader configuration  --> {ex.ToString()}");
            }
            finally
            {
                CardButtonSwipeEnabled = false;
                ATI.Loyalty.Common.Shared.LoggingManager.WriteInfo("Reading data from card reader service end.");
            }

        }

    }
}

