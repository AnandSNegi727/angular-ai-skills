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
using OasisLoyalty.UniMergeService.ServiceHost;
using ATI.Loyalty.UniMergeService.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Configuration;
using ATI.Loyalty.UniMergeService.Business.Interfaces;
using ATI.Loyalty.UniMergeService.Business.Common;
using ATI.Loyalty.Common.Data2.Helper;

namespace OasisLoyalty.UniMergeService.ConsoleHost
{
    public class Program
    {
        private static IServiceEngine _engine = null;

        /// <summary>
        /// Mains the specified arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        static void Main(string[] args)
        {
            InitializeDependencies();
            InitializeCache();
            using (System.ServiceModel.ServiceHost host = new System.ServiceModel.ServiceHost(typeof(UniMergeWebService)))
            {
                _engine = new StandardEngine("UniMerge_Service_Instance");
                _engine.Start();

                // Open the ServiceHost to start listening for messages. Since
                // no endpoints are explicitly configured, the runtime will create
                // one endpoint per base address for each service contract implemented
                // by the service.
                host.Open();
                //start Prometheus Stats here..
                UniMergeWinService.EnablePerformanceMonitoring();               
                
                Console.WriteLine("The service is ready.");
                Console.WriteLine("Press <Enter> to stop the service.");
                Console.ReadLine();

                // Close the ServiceHost.
                host.Close();
                _engine.Stop();
            }

            Console.ReadKey();
        }

        /// <summary>
        /// Initializes the dependencies.
        /// </summary>
        private static void InitializeDependencies()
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

            if (!UnityContainer.Unity.IsRegistered<IBusFactory>())
                UnityContainer.Unity.RegisterType<IBusFactory, BusFactory>();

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
            if (!UnityContainer.Unity.IsRegistered<IPlayerMergeS2SMessage151>())
                UnityContainer.Unity.RegisterType<IPlayerMergeS2SMessage151, PlayerMergeS2SMessage151>();
        }

        private static void InitializeCache()
        {
            IUniMergeServiceDAL uniMergeServiceDAL = new UniMergeServiceDAL();
            ApplicationVariables.PushEnginePlayerModConfig = uniMergeServiceDAL.LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PLAYERMOD);
            ApplicationVariables.PushEnginePropertyModConfig = uniMergeServiceDAL.LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PROPERTYMOD);
        }
    }
}
