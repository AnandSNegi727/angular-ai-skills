using System;
using System.Threading;
using System.Threading.Tasks;
using ATI.Loyalty.API.Common;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Doorman.Business.LoginManager;
using ATI.Loyalty.Doorman.Business.PlayerInfoManager;
using ATI.Loyalty.Doorman.Business.RedemptionManager;
using ATI.Loyalty.Doorman.Common.Enums;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Data;
using ATI.Loyalty.Doorman.Data.DAL;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;
using Data2Config = ATI.Loyalty.Common.Data2.DAL.Abstractions;
using IConfig = ATI.Loyalty.Doorman.Common.Interfaces.IConfig;
using ILogger = Serilog.ILogger;

namespace ATI.Loyalty.Doorman.Service
{
    public partial class DoormanAppService : BackgroundService
    {
        private readonly ILogger _logger;
        private IConfiguration _configuration;
        private readonly IHostApplicationLifetime _hostApplicationLifetime;
        private readonly IRepositoryHelper _repositoryHelper;
        private ATI.Loyalty.Shared.Interfaces.IServiceEngine _engine = null;

       // private ServiceHost _host = null;
        private IConfig _config = null;

        private const string ServiceName = "DoormanService";

        /// <summary>
        /// constructor taking service name
        /// </summary>
        /// <param name="serviceName"></param>
        public DoormanAppService(IConfiguration configiration
            , ILogger logger,
            IServiceProvider serviceProvider
            , IHostApplicationLifetime hostApplicationLifetime
            , IRepositoryHelper repositoryHelper)
        {
            _logger = logger.ForContext<DoormanAppService>();
            _configuration = configiration;
            _hostApplicationLifetime = hostApplicationLifetime;
            _repositoryHelper = repositoryHelper;
        }

        /// <summary>
        /// This is an overridden method that will be called during service stop
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.Information("Stopping:" + ServiceName + "Service");
            _engine?.Stop();
            _logger.Information("Worker stopped at: {time}", DateTimeOffset.Now);
            await base.StopAsync(cancellationToken).ConfigureAwait(false);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                _logger.Information("Doorman Service running at: {time}", DateTimeOffset.Now);
                InitializeDependencies();
                //_engine = new StandardEngine(ServiceName);
                //_engine.Start();
                _logger.Information("Doorman Service Engine started successfully ");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message);
                _hostApplicationLifetime.StopApplication();
            }
        }


        private void InitializeDependencies()
        {

            string connectionString = _configuration.GetConnectionStringWithAppName("ExtendedBucketDB");
            if (!ContainerUnity.IsRegistered<ISystemSettingsDal>())
                ContainerUnity.RegisterInstance<ISystemSettingsDal>(new SystemSettingsDal(connectionString));

            if (!ContainerUnity.IsRegistered<IRepositoryHelper>())
                ContainerUnity.RegisterInstance<IRepositoryHelper>(new RepositoryHelper(connectionString));
            if (!ContainerUnity.IsRegistered<Data2Config.IConfig>())
                ContainerUnity.RegisterInstance<Data2Config.IConfig>(new ConfigDAL(ContainerUnity.Resolve<IRepositoryHelper>()));
            if (!ContainerUnity.IsRegistered<IDoormanDAL>())
                ContainerUnity.RegisterInstance<IDoormanDAL>(new DoormanDAL());

            if (!ContainerUnity.IsRegistered<ATI.Loyalty.Doorman.Common.Interfaces.ILogger>())
                ContainerUnity.RegisterInstance<ATI.Loyalty.Doorman.Common.Interfaces.ILogger>(new Logger());

            if (!ContainerUnity.IsRegistered<IConfig>())
                ContainerUnity.RegisterInstance<IConfig>(new Config());

            _config = ContainerUnity.Resolve<IConfig>();

            ILoginManager loginManager = null;
            IPlayerInfoManager playerInfoManager = null;
            IRedemptionManager redemptionManager = null;
            if (_config.HostMode == HostMode.MOHEGUNSUN)
            {
                loginManager = new MSLoginManager(_logger);
                playerInfoManager = new MSPlayerInfoManager();
                redemptionManager = new MSRedemptionManager(_logger);
            }
            else
            {
                loginManager = new LoyaltyCoreLoginManager(_logger);
                playerInfoManager = new LoyaltyCorePlayerInfoManager();
                redemptionManager = new LoyaltyCoreRedemptionManager(_logger);
            }
            
            if (!ContainerUnity.IsRegistered<ILoginManager>())
                ContainerUnity.RegisterInstance<ILoginManager>(loginManager);
            if (!ContainerUnity.IsRegistered<IPlayerInfoManager>())
                ContainerUnity.RegisterInstance<IPlayerInfoManager>(playerInfoManager);
            if (!ContainerUnity.IsRegistered<IRedemptionManager>())
                ContainerUnity.RegisterInstance<IRedemptionManager>(redemptionManager);
            
        }

    }
}
