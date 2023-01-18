using System;
using System.ServiceModel;
using System.ServiceProcess;
using ATI.Loyalty.Common.Container;
using ATI.Loyalty.Doorman.Business.LoginManager;
using ATI.Loyalty.Doorman.Business.PlayerInfoManager;
using ATI.Loyalty.Doorman.Business.RedemptionManager;
using ATI.Loyalty.Doorman.Common.Constants;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Enums;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Data;

namespace ATI.Loyalty.Doorman.Service
{
    public partial class DoormanAppService : ServiceBase
    {
        private ServiceHost _host = null;
        private IConfig _config = null;
        private ILogger _logger = null;

        void InitComponents()
        {
            if (!Unity.IsRegistered<ILogger>())
                Unity.RegisterInstance<ILogger>(new Logger());
            if (!Unity.IsRegistered<IConfig>())
                Unity.RegisterInstance<IConfig>(new Config());

            _config = Unity.Resolve<IConfig>();
            _logger = Unity.Resolve<ILogger>();

            ILoginManager loginManager = null;
            IPlayerInfoManager playerInfoManager = null;
            IRedemptionManager redemptionManager = null;
            if (_config.HostMode == HostMode.MOHEGUNSUN)
            {
                loginManager = new MSLoginManager();
                playerInfoManager = new MSPlayerInfoManager();
                redemptionManager = new MSRedemptionManager();
            }
            else
            {
                loginManager = new LoyaltyCoreLoginManager();
                playerInfoManager = new LoyaltyCorePlayerInfoManager();
                redemptionManager = new LoyaltyCoreRedemptionManager();
            }

            if (!Unity.IsRegistered<ILoginManager>())
                Unity.RegisterInstance<ILoginManager>(loginManager);
            if (!Unity.IsRegistered<IPlayerInfoManager>())
                Unity.RegisterInstance<IPlayerInfoManager>(playerInfoManager);
            if (!Unity.IsRegistered<IRedemptionManager>())
                Unity.RegisterInstance<IRedemptionManager>(redemptionManager);
        }

        public DoormanAppService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            StartEngine();
        }

        public bool StartEngine()
        {
            try
            {
                InitComponents();

                //string hostURL = _config.GetConfigValue(DoormanConstants.DoormanServiceURIConfigName);
                string hostURL = _config.GetConfigPropDetailValue(DoormanConstants.DoormanServiceURIConfigName);
                hostURL = "http://localhost:9917/DoormanService";
                if (!string.IsNullOrWhiteSpace(hostURL))
                {
                    if (!Uri.IsWellFormedUriString(hostURL, UriKind.Absolute))
                    {
                        _logger.LogMessage(LogLevel.Error, "Unable to start service.  Configured URL is malformed: [" + hostURL + "]");
                        return false;
                    }

                    //Create a URI to serve as the base address
                    Uri httpUrl = new Uri(hostURL);
                    //Create ServiceHost
                    _host = new ServiceHost(typeof(DoormanService), httpUrl);
                    //Start the Service
                    _host.Open();

                    _logger.LogMessage(LogLevel.Info, "Service started at " + hostURL);

                    return true;
                }
                else
                {
                    _logger.LogMessage(LogLevel.Error, "Unable to start service.  Configured URL is empty");
                }
            }
            catch (Exception ex)
            {
                _logger.LogMessage(LogLevel.Error, "Unable to start service.  Exception: " + ex.Message);
            }

            return false;
        }

        protected override void OnStop()
        {
            try
            {
                if (_host != null)
                {
                    _host.Close();
                    _host = null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogMessage(LogLevel.Error, "Unable to stop service.  Exception: " + ex.Message);
            }
        }
    }
}
