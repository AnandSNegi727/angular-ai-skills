using System;
using System.ServiceModel;
using System.ServiceProcess;
using ATI.Loyalty.Common.Container;
using HA.HALo.Lounge.Business.LoginManager;
using HA.HALo.Lounge.Business.PlayerInfoManager;
using HA.HALo.Lounge.Business.RedemptionManager;
using HA.HALo.Lounge.Common.Constants;
using HA.HALo.Lounge.Common.Entity;
using HA.HALo.Lounge.Common.Enums;
using HA.HALo.Lounge.Common.Interfaces;
using HA.HALo.Lounge.Data;

namespace HA.HALo.Lounge.Service
{
    public partial class LoungeAppService : ServiceBase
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
                loginManager = new HALoCoreLoginManager();
                playerInfoManager = new HALoCorePlayerInfoManager();
                redemptionManager = new HALoCoreRedemptionManager();
            }

            if (!Unity.IsRegistered<ILoginManager>())
                Unity.RegisterInstance<ILoginManager>(loginManager);
            if (!Unity.IsRegistered<IPlayerInfoManager>())
                Unity.RegisterInstance<IPlayerInfoManager>(playerInfoManager);
            if (!Unity.IsRegistered<IRedemptionManager>())
                Unity.RegisterInstance<IRedemptionManager>(redemptionManager);
        }

        public LoungeAppService()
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

                //string hostURL = _config.GetConfigValue(LoungeConstants.LoungeServiceURIConfigName);
                string hostURL = _config.GetConfigPropDetailValue(LoungeConstants.LoungeServiceURIConfigName);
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
                    _host = new ServiceHost(typeof(LoungeService), httpUrl);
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
