using ATI.EAPI.Framework.GracefulShutdown;
using ATI.Loyalty.API.Common.Factory;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Engine;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using OasisLoyalty.UniMergeService.ServiceHost;
using RabbitSdk.Interfaces;
using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ATI.Loyalty.UniMergeService.ServiceHost.Service
{
    /// <summary>
    /// Outbox Service BackgroundService
    /// </summary>
    public partial class WorkerService : BackgroundService
    {
        private readonly ILogger _logger;        
        private IConfiguration _configuration;
        private readonly IBus _bus;
        private readonly IHostApplicationLifetime _hostApplicationLifetime;      
        private readonly IRepositoryHelper _repositoryHelper;
        private UniMergeWinService uniMergeWinService;
        private ATI.Loyalty.Shared.Interfaces.IServiceEngine _engine = null;

        private const string ServiceName = "UniMerge_Service_Instance";

        /// <summary>
        /// constructor taking service name
        /// </summary>
        /// <param name="serviceName"></param>
        public WorkerService(IBusFactory busFactory
            , IConfiguration configiration
            , ILogger logger,
            IServiceProvider serviceProvider
            , IHostApplicationLifetime hostApplicationLifetime            
            , IRepositoryHelper repositoryHelper
            , IGracefulShutdownManager gracefulShutdownManager)
        {
            _logger = logger.ForContext<WorkerService>();
            _configuration = configiration;
            _hostApplicationLifetime = hostApplicationLifetime;           
            _bus = busFactory.GetBus();
            _repositoryHelper = repositoryHelper;
            uniMergeWinService = new UniMergeWinService(logger, configiration, busFactory, hostApplicationLifetime, gracefulShutdownManager);
        }

        /// <summary>
        /// This is an overridden method that will be called during service stop
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.Information("Stopping:" + ServiceName + "Service");
            _engine.Stop();
            _bus?.Dispose();
            _logger.Information("Worker stopped at: {time}", DateTimeOffset.Now);
            await base.StopAsync(cancellationToken).ConfigureAwait(false);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                _logger.Information("Worker running at: {time}", DateTimeOffset.Now);
                uniMergeWinService.startEngine();
                _engine = new StandardEngine(ServiceName);
                _engine.Start();
                _logger.Information("UniMergeService Engine started successfully ");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message);
                _hostApplicationLifetime.StopApplication();
            }
        }
    }
}
