using System.Collections.ObjectModel;
using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.DAL;
using GiftPointsRedemptionClient.Entities;
using System;
using System.Windows;
using GiftPointsRedemptionClient.Logging;
using ATI.Loyalty.Common.Data.ConfigurationServiceHelper;
using System.Configuration;
using System.Reflection;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Business.System.Configuration;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Data2.Helper;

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
            if (SetConnectionStringValues())
            {
                App.IsConnectionStringFetched = true;
                ConfigurationBLL configurationBLL = new ConfigurationBLL();

                App.PropertyId = configurationBLL.GetPropertyIdFromCode(CardSwipeConfig.CorpProp);
                InitializeComponent();
                App.ObjAwardPurchasesDetail = new Entities.AwardPurchasesDetail();
                DataContext = App.ObjAwardPurchasesDetail;
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.MsgPlayerLogOn;
                App.ObjAwardPurchasesDetail.PlayerInformation.IsPlayerLoaded = false;
            }
            else
            {
                App.IsConnectionStringFetched = false;
                if (!App.IsClientSecretDecrypted)
                {
                    MessageBox.Show("Error in Decrypting the client secret.");
                }
                else
                {
                    MessageBox.Show(GlobalConstants.CONNECTION_STRING_ERROR);
                }
                return;
            }
        }

        private bool SetConnectionStringValues()
        {
            bool areValuesSet = false;
            ConfigurationServiceHelper  configurationServiceHelper = new ConfigurationServiceHelper();
            string backendApiUrl = ConfigurationManager.AppSettings[GlobalConstants.BACKEND_API_URL].ToString();
            string identityServerUrl = ConfigurationManager.AppSettings[GlobalConstants.IDENTITY_SERVER_URL].ToString();
            string clientSecret = ConfigurationManager.AppSettings[GlobalConstants.CLIENT_SECRET].ToString();
            string clientId = ConfigurationManager.AppSettings[GlobalConstants.CLIENT_ID].ToString();

            if (!string.IsNullOrEmpty(backendApiUrl) && !string.IsNullOrEmpty(identityServerUrl) && !string.IsNullOrEmpty(clientSecret))
            {
                try
                {
                    string decryptedClientSecret = configurationServiceHelper.DecryptClientSecret(clientSecret);
                    if (string.IsNullOrWhiteSpace(decryptedClientSecret))
                    {
                        App.IsClientSecretDecrypted = false;
                        return false;
                    }
                    App.IsClientSecretDecrypted = true;
                    string connectionString = configurationServiceHelper.GetConnectionStringValues(identityServerUrl, decryptedClientSecret, backendApiUrl, clientId, "Inventory Cash Checkout");
                    var settings = ConfigurationManager.ConnectionStrings;
                    var collection = typeof(ConfigurationElementCollection).GetField("bReadOnly", BindingFlags.Instance | BindingFlags.NonPublic);
                    collection.SetValue(settings, false);
                    settings.Add(new ConnectionStringSettings
                    {
                        ConnectionString = connectionString,
                        Name = GlobalConstants.OasisLoyaltyDB,
                        ProviderName = GlobalConstants.PROVIDER_NAME
                    });

                    collection.SetValue(settings, true);
                    areValuesSet = true;

                    if (!UnityContainer.Unity.IsRegistered<IRepositoryHelper>())
                        UnityContainer.Unity.RegisterInstance<IRepositoryHelper>(new RepositoryHelper(connectionString));

                }
                catch
                {
                    areValuesSet = false;
                }
            }

            return areValuesSet;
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
                GiftPointsRedemptionClient.Logging.LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrPlayerLogout, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId));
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
                if (App.IsConnectionStringFetched)
                {
                    if (string.IsNullOrEmpty(App.EncryptionKey))
                    {
                        App.EncryptionKey = ConfigDal.Get("PIN_ENCRYPTION_KEY").ConfigValue1;
                    }
                    App.BadPinLimit = Convert.ToInt32(ConfigDal.Get("BadPinValidateLimit").ConfigValue1);
                }
                else
                {
                    Close();
                }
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
