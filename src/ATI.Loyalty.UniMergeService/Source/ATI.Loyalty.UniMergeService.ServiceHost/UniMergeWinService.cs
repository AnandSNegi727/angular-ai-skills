using ATI.EAPI.Framework.GracefulShutdown;
using ATI.Loyalty.API.Common;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Business.Common;
using ATI.Loyalty.UniMergeService.Business.Interfaces;
using ATI.Loyalty.UniMergeService.Business.Publisher;
using ATI.Loyalty.UniMergeService.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using OasisLoyalty.UniMergeService.Business.ConfigProvider;
using OasisLoyalty.UniMergeService.Business.Logger;
using OasisLoyalty.UniMergeService.Business.Threads;
using OasisLoyalty.UniMergeService.Business.TransactionFactory;
using OasisLoyalty.UniMergeService.Business.TransactionSource;
using OasisLoyalty.UniMergeService.Business.TransactionStausUpdater;
using OasisLoyalty.UniMergeService.DAL;
using ILogger = Serilog.ILogger;
using UnityContainer = ATI.Loyalty.Common.Container;

namespace OasisLoyalty.UniMergeService.ServiceHost
{
    /// <summary>
    /// UniMerge Service.
    /// </summary>
    /// <seealso cref = "System.ServiceProcess.ServiceBase"/>
    public partial class UniMergeWinService
    {
#region Private Variables        
        private ILogger _logger;
        private IConfiguration _configuration;
        private ATI.Loyalty.API.Common.Factory.IBusFactory _busFactory;
#endregion        

#region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref = "UniMergeWinService"/> class.
        /// </summary>
        /// <param name = "serviceName">Name of the service.</param>
        public UniMergeWinService(ILogger logger, IConfiguration configuration, ATI.Loyalty.API.Common.Factory.IBusFactory busFactory, IHostApplicationLifetime hostApplicationLifetime, IGracefulShutdownManager gracefulShutdownManager)
        {
            _logger = logger;
            _configuration = configuration;
            _busFactory = busFactory;
            hostApplicationLifetime.UseGracefulShutdown(gracefulShutdownManager, logger);
        }

#endregion

        public void startEngine()
        {
            InitializeDependencies();
            InitializeCache();
        }

        /// <summary>
        /// Initializes the dependencies.
        /// </summary>
        private void InitializeDependencies()
        {
            string connectionString = _configuration.GetConnectionStringWithAppName("ExtendedBucketDB");                        
            if (!UnityContainer.Unity.IsRegistered<ISystemSettingsDal>())
                UnityContainer.Unity.RegisterInstance<ISystemSettingsDal>(new SystemSettingsDal(connectionString));            
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(new UniMergeServiceDAL(_configuration, _logger));
            UnityContainer.Unity.CheckRegistered<IProcessThreadFactory>(new ThreadFactory());
            UnityContainer.Unity.CheckRegistered<ITransactionStatusUpdater>(new MergeTransactionStatusUpdater());
            UnityContainer.Unity.CheckRegistered<IGenericTransactionFactory<MergeTransactionDetail>>(new TransactionFactory(_configuration, _busFactory));
            UnityContainer.Unity.CheckRegistered<ATI.Loyalty.Shared.Interfaces.ILogger>(new UniMergeServiceLogger());
            UnityContainer.Unity.CheckRegistered<IServiceConfigProvider>(new ServiceConfigProvider(_logger));
            UnityContainer.Unity.CheckRegistered<ITransactionSource>(new MergeTransactionSource());
            UnityContainer.Unity.CheckRegistered<IPennUnivDB>(new PennUnivDB(UnityContainer.Unity.Resolve<IRepositoryHelper>()));
            UnityContainer.Unity.CheckRegistered<IBalanceDAL>(new BalanceDAL(connectionString, UnityContainer.Unity.Resolve<IRepositoryHelper>()));           
            UnityContainer.Unity.CheckRegistered<IExclusionManager>(new ExclusionManager(connectionString, GlobalConstants.MERGEDAPACCOUNT_PERMISSION));
            UnityContainer.Unity.CheckRegistered<IPlayerMergeS2SMessage151>(new PlayerMergeS2SMessage151(_logger, UnityContainer.Unity.Resolve<IRepositoryHelper>(), _busFactory));
            UnityContainer.Unity.CheckRegistered<IOutboundMessagePublisher>(new OutboundMessagePublisher(_busFactory));
            UnityContainer.Unity.CheckRegistered<IConfig>(new ConfigDAL(UnityContainer.Unity.Resolve<IRepositoryHelper>()));
        }

        private void InitializeCache()
        {
            IUniMergeServiceDAL uniMergeServiceDAL = new UniMergeServiceDAL(_configuration, _logger);
            ApplicationVariables.PushEnginePlayerModConfig = uniMergeServiceDAL.LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PLAYERMOD);
            ApplicationVariables.PushEnginePropertyModConfig = uniMergeServiceDAL.LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PROPERTYMOD);
        }        
    }
}