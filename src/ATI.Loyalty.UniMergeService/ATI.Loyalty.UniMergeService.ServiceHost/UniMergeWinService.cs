using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.ServiceProcess;
using ATI.Loyalty.Common.Prometheus;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Engine;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using ATI.Loyalty.Common.Bus.Core;
using ATI.Loyalty.Common.Bus.Interface;
using OasisLoyalty.UniMergeService.Business.ConfigProvider;
using OasisLoyalty.UniMergeService.Business.Logger;
using OasisLoyalty.UniMergeService.Business.Threads;
using OasisLoyalty.UniMergeService.Business.TransactionFactory;
using OasisLoyalty.UniMergeService.Business.TransactionSource;
using OasisLoyalty.UniMergeService.Business.TransactionStausUpdater;
using OasisLoyalty.UniMergeService.DAL;
using ATI.Loyalty.UniMergeService.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using Prometheus;
using ATI.Loyalty.UniMergeService.Business.Interfaces;
using ATI.Loyalty.UniMergeService.Business.Common;
using ATI.Loyalty.Common.Data2.Helper;

namespace OasisLoyalty.UniMergeService.ServiceHost
{
    /// <summary>
    /// UniMerge Service.
    /// </summary>
    /// <seealso cref="System.ServiceProcess.ServiceBase" />
    public partial class UniMergeWinService : ServiceBase
    {
        #region Private Variables
        private IServiceEngine _engine = null;
        private System.ServiceModel.ServiceHost _host = null;
        #endregion

        /// <summary>
        /// The performancemonitoringenable
        /// </summary>
        private const string PERFORMANCEMONITORINGENABLE = "PerformanceMonitoringEnable";

        /// <summary>
        /// The port
        /// </summary>
        private const string PORT = "Port";

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="UniMergeWinService"/> class.
        /// </summary>
        /// <param name="serviceName">Name of the service.</param>
        public UniMergeWinService(string serviceName = null)
        {
            InitializeComponent();

            InitializeDependencies();

            ServiceName = string.IsNullOrWhiteSpace(serviceName) ? this.ServiceName : serviceName;
            _engine = new StandardEngine(this.ServiceName);
            _host = new System.ServiceModel.ServiceHost(typeof(UniMergeWebService));
            InitializeCache();
        }
        #endregion

        #region Protected Methods
        /// <summary>
        /// When implemented in a derived class, executes when a Start command is sent to the service by the Service Control Manager (SCM) or when the operating system starts (for a service that starts automatically). Specifies actions to take when the service starts.
        /// </summary>
        /// <param name="args">Data passed by the start command.</param>
        protected override void OnStart(string[] args)
        {
            //Call StandardEngine to start the threads.
            _engine.Start();

            _host.Open();

            //start Prometheus Stats here..
            EnablePerformanceMonitoring();
        }

        /// <summary>
        /// When implemented in a derived class, executes when a Stop command is sent to the service by the Service Control Manager (SCM). Specifies actions to take when a service stops running.
        /// </summary>
        protected override void OnStop()
        {
            _engine.Stop();

            if (_host != null)
            {
                _host.Close();
                _host = null;
            }
        }
        static MetricServer metricServer = null;
        /// <summary>
        /// Enables the performance monitoring.
        /// </summary>
        public static void EnablePerformanceMonitoring()
        {
            bool IsPerformanceMonitoringEnable = false;
            if (ConfigurationManager.AppSettings[PERFORMANCEMONITORINGENABLE] != null
                && bool.TryParse(ConfigurationManager.AppSettings[PERFORMANCEMONITORINGENABLE].ToString(), out IsPerformanceMonitoringEnable)
                && IsPerformanceMonitoringEnable)
            {
                //create Histogram
                PrometheusStats.Instance.Hist = Metrics.CreateHistogram("unimergeservice_messages_avg_time", "Duration of messages.", labelNames: new[] { "type" });

                //create CreateCounter
                PrometheusStats.Instance.Incoming = Metrics.CreateCounter("unimergeservice_messages_count", "Number of Incoming Messages.", new[] { "type" });

                //create CreateCounter
                PrometheusStats.Instance.Failures = Metrics.CreateCounter("unimergeservice_failed_messages_count", "Number of Failed Incoming Messages.", new[] { "type" });

                //start server -- check if 3020 port already in use..  if used then do not host MetricServer service again..
                if (!PortInUse(Convert.ToUInt16(ConfigurationManager.AppSettings[PORT].ToString())))
                {
                    metricServer = new MetricServer(Convert.ToUInt16(ConfigurationManager.AppSettings[PORT].ToString()));
                    metricServer.Start();
                }
            }
        }

        /// <summary>
        /// Ports the in use.
        /// </summary>
        /// <param name="servicePort">The service port.</param>
        /// <returns></returns>
        public static bool PortInUse(ushort servicePort)
        {
            IPGlobalProperties ipProperties = IPGlobalProperties.GetIPGlobalProperties();
            IPEndPoint[] ipEndPoints = ipProperties.GetActiveTcpListeners();

            return ipEndPoints.Any(endpoint => endpoint.Port == servicePort);
        }
        #endregion

        /// <summary>
        /// Initializes the dependencies.
        /// </summary>
        private void InitializeDependencies()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LoyaltyDB"].ConnectionString;

            if (!UnityContainer.Unity.IsRegistered<IRepositoryHelper>())
                UnityContainer.Unity.RegisterInstance<IRepositoryHelper>(new RepositoryHelper(connectionString));
            UnityContainer.Unity.CheckRegistered<ATI.Loyalty.Common.Data2.DAL.Abstractions.ISystemSettingsDal>(new ATI.Loyalty.Common.Data2.DAL.Repositories.SystemSettingsDal(connectionString));

            if (!UnityContainer.Unity.IsRegistered<IBusServiceCollection>())
                UnityContainer.Unity.RegisterInstance<IBusServiceCollection>(new BusServiceCollection());
            if (!UnityContainer.Unity.IsRegistered<ISystemSettingsDal>())
                UnityContainer.Unity.RegisterInstance<ISystemSettingsDal>(new SystemSettingsDal(connectionString));
            if (!UnityContainer.Unity.IsRegistered<IBusConfigurator>())
                UnityContainer.Unity.RegisterType<IBusConfigurator, BusConfigurator>();

            UnityContainer.Unity.CheckRegistered<IBusServiceCollection>(new BusServiceCollection());

            IBusServiceCollection busServiceCollection = UnityContainer.Unity.Resolve<IBusServiceCollection>();
            IBusConfigurator busConfigurator = UnityContainer.Unity.Resolve<IBusConfigurator>();

            if (!UnityContainer.Unity.IsRegistered<IBusFactory>())
                UnityContainer.Unity.CheckRegistered<IBusFactory>(new BusFactory(busServiceCollection, busConfigurator));

            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(new UniMergeServiceDAL());
            UnityContainer.Unity.CheckRegistered<IProcessThreadFactory>(new ThreadFactory());
            UnityContainer.Unity.CheckRegistered<ITransactionStatusUpdater>(new MergeTransactionStatusUpdater());
            UnityContainer.Unity.CheckRegistered<IGenericTransactionFactory<MergeTransactionDetail>>(new TransactionFactory());
            UnityContainer.Unity.CheckRegistered<ILogger>(new UniMergeServiceLogger());
            UnityContainer.Unity.CheckRegistered<IServiceConfigProvider>(new ServiceConfigProvider());
            UnityContainer.Unity.CheckRegistered<ITransactionSource>(new MergeTransactionSource());
            UnityContainer.Unity.CheckRegistered<IPennUnivDBDB>(new PennUnivDBDB());
            UnityContainer.Unity.CheckRegistered<IBalanceDAL>(new BalanceDAL(GlobalConstants.LOYALTY_DB));
            UnityContainer.Unity.CheckRegistered<IExclusionManager>(new ExclusionManager(GlobalConstants.LOYALTY_DB, GlobalConstants.MERGEDAPACCOUNT_PERMISSION));
            UnityContainer.Unity.CheckRegistered<IPlayerMergeS2SMessage151>(new PlayerMergeS2SMessage151());
        }
        private void InitializeCache()
        {
            IUniMergeServiceDAL uniMergeServiceDAL = new UniMergeServiceDAL();
            ApplicationVariables.PushEnginePlayerModConfig = uniMergeServiceDAL.LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PLAYERMOD);
            ApplicationVariables.PushEnginePropertyModConfig = uniMergeServiceDAL.LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PROPERTYMOD);
        }
    }
}
