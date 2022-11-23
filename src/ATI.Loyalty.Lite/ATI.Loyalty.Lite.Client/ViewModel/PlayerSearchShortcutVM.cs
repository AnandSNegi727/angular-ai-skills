using ATI.Loyalty.Lite.Client.CardService;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    public class PlayerSearchShortcutVM : INotifyPropertyChanged
    {
        #region Events
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Private Variables
        private string _universalPlayerId = string.Empty;
        private string _cardSwipeMessage = string.Empty;
        private string _cardSwipeHeader = string.Empty;
        #endregion

        #region Properties
        /// <summary>
        /// Gets or sets the card identifier.
        /// </summary>
        /// <value>
        /// The card identifier.
        /// </value>
        public string CardId
        {
            get { return _universalPlayerId; }
            set
            {
                _universalPlayerId = value;
                OnPropertyChanged(nameof(CardId));
            }
        }

        /// <summary>
        /// Gets or sets the card swipe message.
        /// </summary>
        /// <value>
        /// The card swipe message.
        /// </value>
        public string CardSwipeMessage
        {
            get { return _cardSwipeMessage; }
            set
            {
                _cardSwipeMessage = value;
                OnPropertyChanged(nameof(CardSwipeMessage));
            }
        }

        /// <summary>
        /// Gets or sets the card swipe header.
        /// </summary>
        /// <value>
        /// The card swipe header.
        /// </value>
        public string CardSwipeHeader
        {
            get { return _cardSwipeHeader; }
            set
            {
                _cardSwipeHeader = value;
                OnPropertyChanged(nameof(CardSwipeHeader));
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether [read complete].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [read complete]; otherwise, <c>false</c>.
        /// </value>
        public bool ReadComplete { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether [player read].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [player read]; otherwise, <c>false</c>.
        /// </value>
        public bool PlayerFound { get; set; } = false;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="PlayerSearchShortcutVM"/> class.
        /// </summary>
        public PlayerSearchShortcutVM()
        {
            try
            {
                if (!ClientManager.IsIdImageScanEnabled)
                {
                    Task.Factory.StartNew(() => StartReadingFromCardService());
                    if (App.CardSwipeMode == ATI.Loyalty.Lite.Client.Resources.Resource.EVENT_MANAGEMENT)
                    {
                        CardSwipeMessage = ATI.Loyalty.Lite.Client.Resources.Resource.TICKET_PICKUP_MESSAGE;
                        CardSwipeHeader = ATI.Loyalty.Lite.Client.Resources.Resource.EVENT_MANAGEMENT;
                    }
                    else
                    {
                        CardSwipeMessage = ATI.Loyalty.Lite.Client.Resources.Resource.PLAYER_ACCOUNT_MESSAGE;
                        CardSwipeHeader = ATI.Loyalty.Lite.Client.Resources.Resource.PLAYER_ACCOUNT_HEADER;
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  PlayersearchShortcutVM Constructor -->" + ex.ToString());
            }
        }

        public string GetImageData(string scannerOptionValue)
        {
            string base64Value = string.Empty;
            CardServiceClient client = null;

            try
            {
                client = new ATI.Loyalty.Lite.Client.CardService.CardServiceClient(ConfigurationManager.AppSettings["CardServiceEndpoint"]);

                base64Value = client.GetCardImageSwipe(scannerOptionValue);

                if (!string.IsNullOrWhiteSpace(base64Value))
                {
                    client.RemoveCardSwipe();
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in GetImageData -->" + ex.ToString());
            }



            return base64Value;
        }       

        #endregion

        #region Private Methods
        /// <summary>
        /// Starts the reading from card service.
        /// </summary>
        private void StartReadingFromCardService()
        {
            CardServiceClient client = null;
            try
            {
                string cardReaderServiceUrl = string.Empty;
                ClientManager manager = new ATI.Loyalty.Lite.Client.Manager.ClientManager();
                List<LoyaltyConfiguration> configuration = manager.SearchConfiguration(new LoyaltyConfiguration() { Code = "TokenworksCardReaderServiceUrl" });

                if (configuration.Any())
                {
                    cardReaderServiceUrl = configuration.FirstOrDefault().ConfigValue1;
                }
                client = new ATI.Loyalty.Lite.Client.CardService.CardServiceClient(ConfigurationManager.AppSettings["CardServiceEndpoint"]);

                //Need to listen to the port until a successfull card swipe is regietered either from MagTek Or TokenWorks.
                while (!PlayerFound)
                {
                    try
                    {
                        string cardId = client.GetCardSwipe();

                        if (!String.IsNullOrWhiteSpace(cardId))
                        {
                            ReadComplete = true;
                            CardId = cardId;
                            client.RemoveCardSwipe();
                        }
                    }
                    catch (Exception ex)
                    {
                        ClientManager.logEvent(LogLevel.ERROR, "Error in PlayersearchShortcutVM StartReadingFromCardService -->" + ex.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in PlayersearchShortcutVM StartReadingFromCardService when getting the card reader configuration -->" + ex.ToString());
            }
            finally
            {
                if(client != null)
                {
                    client.Abort();
                    client = null;
                }               
            }
        }        

        /// <summary>
        /// Called when [property changed].
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
