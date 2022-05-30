using ATI.Loyalty.InventoryCashCheckout.Properties;

namespace GiftPointsRedemptionClient.Entities
{
    /// <summary>
    /// Card Swipe Configuration
    /// </summary>
    public class CardSwipeConfig
    {
        /// <summary>
        /// Swipe Mode of card
        /// </summary>
        /// <value>
        /// The swipe mode.
        /// </value>
        public static int SwipeMode
        {
            get
            {
                return Settings.Default.SwipeMode;
            }
        }

        /// <summary>
        /// Card com port
        /// </summary>
        /// <value>
        /// The COM port.
        /// </value>
        public static string ComPort
        {
            get
            {
                return Settings.Default.ComPort;
            }
        }

        /// <summary>
        /// Card Track Number
        /// </summary>
        /// <value>
        /// The track number.
        /// </value>
        public static int TrackNumber
        {
            get
            {
                return Settings.Default.TrackNumber;
            }
        }

        /// <summary>
        /// Legacy Card
        /// </summary>
        /// <value>
        /// The use legacy card.
        /// </value>
        public static int UseLegacyCard
        {
            get
            {
                return Settings.Default.UseLegacyCard;
            }
        }

        /// <summary>
        /// Gets the corp property.
        /// </summary>
        /// <value>
        /// The corp property.
        /// </value>
        public static string CorpProp
        {
            get
            {
                return Settings.Default.CorpProp;
            }
        }
    }
}
