using HALo.SideCar.Client.Properties;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    public class CardSwipeConfig
    {
        public static int TrackNumber
        {
            get
            {
                return Settings.Default.TrackNumber;
            }
        }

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
    }
}
