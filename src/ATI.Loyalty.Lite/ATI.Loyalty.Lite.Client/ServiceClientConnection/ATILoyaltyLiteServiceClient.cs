using System.ServiceModel;
using ATI.Loyalty.Lite.Entity.ServiceInterface;

namespace ATI.Loyalty.Lite.Client.Connection
{
    public sealed class ServiceClientConnection
    {
        #region Private Fields
        private static ServiceClientConnection _instance;
        private static IATILoyaltyLiteService _haloSideCarService;
        private static object _lock = new object();
        #endregion
        
        public static ServiceClientConnection Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new ServiceClientConnection();
                    }

                    return _instance;
                }
            }
            set => _instance = value;
        }
        
        public static IATILoyaltyLiteService Connection
        {
            get
            {
                lock (_lock)
                {
                    if (_haloSideCarService == null)
                    {
                        var myChannelFactory =
                            new ChannelFactory<IATILoyaltyLiteService>("BasicHttpBinding_IATILoyaltyLiteService");
                        _haloSideCarService = myChannelFactory.CreateChannel();
                    }

                    return _haloSideCarService;
                }
            }
            set => _haloSideCarService = value;
        }
    }
}