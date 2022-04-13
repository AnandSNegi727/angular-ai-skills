using ATI.Loyalty.Doorman.Client.Pinnacle.Properties;

namespace HA.HALo.Lounge.Client.Model
{
    public class CardSwipeConfig
    {
        public static int SwipeMode
        {
            get
            {
                return Settings.Default.SwipeMode;
            }
        }

        public static string ComPort
        {
            get
            {
                return Settings.Default.ComPort;
            }
        }

        public static int TrackNumber
        {
            get
            {
                return Settings.Default.TrackNumber;
            }
        }

        public static int UseLegacyCard
        {
            get
            {
                return Settings.Default.UseLegacyCard;
            }
        }
    }
}
