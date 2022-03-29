using System.Collections.ObjectModel;
using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.DAL;
using GiftPointsRedemptionClient.Entities;
using System;
using System.Windows;
using GiftPointsRedemptionClient.Logging;

namespace GiftPointsRedemptionClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Main window initialization
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            App.ObjAwardPurchasesDetail = new Entities.AwardPurchasesDetail();
            DataContext = App.ObjAwardPurchasesDetail;
            App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.MsgPlayerLogOn;
            App.ObjAwardPurchasesDetail.PlayerInformation.IsPlayerLoaded = false;
        }
        /// <summary>
        /// Logout button ecent
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLogOut_OnClick(object sender, RoutedEventArgs e)
        {
            if (App.ObjAwardPurchasesDetail.ShoppingCart.Count > 0 && !App.ObjAwardPurchasesDetail.IsShoppingCartRedeemed)
            {
                App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgItemInShoppingCart;
                App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.LogOut;
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgReadyToCheckOut;
                ControlUtility.Redirect(ControlConstants.UcCartMessage);
            }
            else
            {                
                LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrPlayerLogout, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId));
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.MsgPlayerLogOn;
                App.ObjAwardPurchasesDetail.PlayerInformation.IsPlayerLoaded = false;
                App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;

                btnLogOut.Visibility = App.ObjAwardPurchasesDetail.PlayerInformation.IsPlayerLoaded ? Visibility.Visible : Visibility.Collapsed;                
                App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();
                App.ObjAwardPurchasesDetail.ActiveShippingAddress = new ShippingAddress();
                App.ObjAwardPurchasesDetail.ShoppingCart = new ObservableCollection<PrizeInfo>();
                App.ObjAwardPurchasesDetail.IsShoppingCartRedeemed = false;
                ControlUtility.Redirect(ControlConstants.UcHome);
            }
        }
        /// <summary>
        /// MainWindow onLoaded event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MainWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(App.EncryptionKey))
                {
                    App.EncryptionKey = ConfigDal.Get("PIN_ENCRYPTION_KEY").ConfigValue1;
                }                    
                App.BadPinLimit = Convert.ToInt32(ConfigDal.Get("BadPinValidateLimit").ConfigValue1);            
            }
            catch (Exception)
            {
                App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgException;
                App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.Exceptions;
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgException;
                ControlUtility.Redirect(ControlConstants.UcCartMessage);
            }
        }
    }
}
