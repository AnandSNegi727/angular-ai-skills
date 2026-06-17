using Ati.Loyalty.Cache;
using ATI.DistributedCache.Common;
using ATI.DistributedCache.NoCache;
using ATI.EAPI.Framework.Auth.Client.Extensions;
using ATI.EAPI.Framework.Configuration.Abstractions.Messages;
using ATI.EAPI.Framework.Configuration.Abstractions.Models;
using ATI.EAPI.Framework.Configuration.Client.Extensions;
using ATI.EAPI.Framework.Http;
using ATI.EAPI.Framework.Http.Extensions;
using ATI.EAPI.Framework.Messaging.MT.Core.Extensions;
using ATI.EAPI.Framework.Messaging.MT.RabbitMQTransport.Extensions;
using ATI.Loyalty.API.Common;
using ATI.Loyalty.API.Common.Settings;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.UniMergeService.ServiceHost.Helper;
using CoreWCF.Configuration;
using CoreWCF.Description;
using Dapper.Plumbing.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using OasisLoyalty.UniMergeService.ServiceHost;
using Serilog;
using Serilog.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using ILogger = Serilog.ILogger;
using Middleware = ATI.Loyalty.API.Common.Middleware;

namespace ATI.Loyalty.UniMergeService.ServiceHost
{
    [ExcludeFromCodeCoverage]
    public static class ServiceRegistration
    {
        // This method gets called by the runtime. Use this method to add services to the container.
        public static IServiceCollection ConfigureServices(this IServiceCollection services,
            IConfiguration configuration,
            LoggingLevelSwitch loggingLevelSwitch,
            ILogger logger)
        {            
            logger.Information("Service Registration started..");
            services.AddSingleton<Middleware.XForwardedPrefixMiddleware>();

            string conString = configuration.GetConnectionStringWithAppName("ExtendedBucketDB");
            services
            .AddHttpContextAccessor()
            .AddHttpClient();

            services.AddTransient<ServiceSettings>();
            services.LoadServiceLevelDefaultSettings(configuration, ServiceProviderServiceExtensions.GetService<ServiceSettings>(GetServiceProvider(services)).RawSettingsTobeSeeded);
            var loggerFactory = new LoggerFactory().AddSerilog(Log.Logger);
            services.AddSingleton(loggerFactory.CreateLogger(string.Empty));
            loggerFactory.AddSerilog(Log.Logger, dispose: true);
            var applicationName = configuration.GetSection("ApplicationName").Value;                       
            ServiceAttributes serviceAttributes = new() { ServiceInstanceName = $"{applicationName}.{Dns.GetHostName().ToLower()}" };            
            services.AddSingleton<IServiceAttributes>(serviceAttributes);            
            services.AddHealthChecks();
            services.AddSingleton(Log.Logger);
            services.Configure<IISOptions>(options =>
            {
                options.AutomaticAuthentication = false;
            });

            #region Add WSDL support
            
            services.AddSingleton<UniMergeWebService>();            
            services.AddServiceModelServices();
            services.AddServiceModelMetadata();
            services.AddSingleton<IServiceBehavior, UseRequestHeadersForMetadataAddressBehavior>();
            services.Add(ServiceDescriptor.Singleton<IATIDistributedCache, ATINoCache>());
            #endregion

            services
                  .AddHttpClient()
                  .AddEAPIMessagingMTRabbitMQTransport(configuration)
                  .AddEAPIMessagingMT()
                  .AddConfiguration(configuration)
                  .AddAuthClient(configuration)
                  .AddCachingServices()
                  .AddLocalization(opt => { opt.ResourcesPath = "Resources"; })
                  .AddDapperPlumbingServices(conString, Log.Logger)
                  .AddSingleton(loggingLevelSwitch)                  
                  .AddSystemSettingsRepository()
                  .AddBusFactory()
                  .AddEncryption();

            IRepositoryHelper repository = new RepositoryHelper(conString);
            services.AddSingleton<IRepositoryHelper>(repository);                        

            // As of now, we had to register IRepositoryHelper in another dependency container (ATI.Loyalty.Common.Container.Unity) too
            // because in constructor of ConfigurationBLL, we are resolving same by this 2nd container.
            ATI.Loyalty.Common.Container.Unity.CheckRegistered<IRepositoryHelper>(repository);
            services.AddHealthCheckers(addSqlHealthChecker: true, sqlConnectionString: conString, addRabbitMQHealthChecker: true);

            return services;
        }

        private static ServiceProvider GetServiceProvider(IServiceCollection services)
        {
            return services.BuildServiceProvider();
        }

        public static IServiceProvider UseConfiguration(this IServiceProvider applicationServices,
            IConfiguration configuration,
            IEnumerable<ConfigurationSetting> managedKeys,
            Action<ConfigurationUpdatedMessage> onConfigurationUpdated = null)
        {
            if (applicationServices == null)
            {
                throw new ArgumentNullException("applicationServices");
            }
            applicationServices.UseConfiguration(configuration, managedKeys, null, onConfigurationUpdated);
            return applicationServices;
        }

    }
}
