using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Container;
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
            if (!Unity.IsRegistered<IBusServiceCollection>())
                Unity.RegisterInstance<IBusServiceCollection>(new BusServiceCollection());
            if (!Unity.IsRegistered<ISystemSettingsDal>())
                Unity.RegisterInstance<ISystemSettingsDal>(new SystemSettingsDal(connectionString));
            if (!Unity.IsRegistered<IBusConfigurator>())
                Unity.RegisterType<IBusConfigurator, BusConfigurator>();

            if (!Unity.IsRegistered<IBusFactory>())
                Unity.RegisterType<IBusFactory, BusFactory>();            

            Unity.CheckRegistered<IUniMergeServiceDAL>(new UniMergeServiceDAL());
            Unity.CheckRegistered<IProcessThreadFactory>(new ThreadFactory());
            Unity.CheckRegistered<ITransactionStatusUpdater>(new MergeTransactionStatusUpdater());
            Unity.CheckRegistered<IGenericTransactionFactory<MergeTransactionDetail>>(new TransactionFactory());
            Unity.CheckRegistered<ILogger>(new UniMergeServiceLogger());
            Unity.CheckRegistered<IServiceConfigProvider>(new ServiceConfigProvider());
            Unity.CheckRegistered<ITransactionSource>(new MergeTransactionSource());
            Unity.CheckRegistered<IPennUnivDBDB>(new PennUnivDBDB());
            Unity.CheckRegistered<IBalanceDAL>(new BalanceDAL(GlobalConstants.LOYALTY_DB));
            Unity.CheckRegistered<IExclusionManager>(new ExclusionManager(GlobalConstants.LOYALTY_DB, GlobalConstants.MERGEDAPACCOUNT_PERMISSION));
            if (!Unity.IsRegistered<IPlayerMergeS2SMessage151>())
                Unity.RegisterType<IPlayerMergeS2SMessage151, PlayerMergeS2SMessage151>();
        }

        private static void InitializeCache()
        {
            IUniMergeServiceDAL uniMergeServiceDAL = new UniMergeServiceDAL();
            ApplicationVariables.PushEnginePlayerModConfig = uniMergeServiceDAL.LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PLAYERMOD);
            ApplicationVariables.PushEnginePropertyModConfig = uniMergeServiceDAL.LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PROPERTYMOD);
        }
    }
}
