using ATI.EAPI.Framework.Configuration.Client.Extensions;
using ATI.Loyalty.API.Common;
using ATI.Loyalty.UniMergeService.ServiceHost;
using ATI.Loyalty.UniMergeService.ServiceHost.Helper;
using ATI.Loyalty.UniMergeService.ServiceHost.Service;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using System;
using static ATI.Loyalty.API.Common.Constants;
using ILogger = Serilog.ILogger;

namespace OasisLoyalty.UniMergeService.ServiceHost
{
    public class Program
    {
        static ILogger _logger;
        static IConfiguration _configuration;
        static LoggingLevelSwitch loggingLevelSwitch = new LoggingLevelSwitch();

        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
            .ConfigureServices((hostContext, services) =>
            {
                _configuration = hostContext.Configuration;
                Log.Logger = LoggerHelper.GetLogger(_configuration, loggingLevelSwitch);
                _logger = Log.Logger.ForContext<Program>();
                _logger.Information("Program started... ");                
                services.ConfigureServices(hostContext.Configuration, loggingLevelSwitch, _logger);
                services.BuildServiceProvider().UseConfiguration(hostContext.Configuration, new ServiceSettings().SettingsTobeSeeded, message =>
                {
                    //This gets executed once a Setting is updated on ConfigurationService UI, Refreshing log level here. 
                    if (message.Data != null && message.Data.ContainsKey(EAPICommonSettingKeys.SerilogMinimumLevel) &&
                        string.Equals(message.ServiceName, _configuration.GetSection("ConfigurationSource:ServiceName").Value, StringComparison.InvariantCultureIgnoreCase))
                    {
                        var isValidLogLevel = Enum.TryParse(_configuration.GetSection(EAPICommonSettingKeys.SerilogMinimumLevel).Value, true, out LogEventLevel configLogLevel);
                        loggingLevelSwitch.MinimumLevel = isValidLogLevel ? configLogLevel : LogEventLevel.Error;
                    }
                });
                services.AddGracefulShutdown();
                services.AddHostedService<WorkerService>();
            })
            .ConfigureWebHostDefaults(webBuilder =>
            {

                webBuilder.UseStartup<Startup>();
#if DEBUG
                webBuilder.UseUrls("http://localhost:5003", "https://localhost:5004");
#else
                webBuilder.UseUrls("https://+;http://+");
#endif
            })
            .ConfigureAppConfiguration((hostingContext, config) =>
            {
                config.AddConfiguration(hostingContext, new ServiceSettings().SettingsNeededForStartUp, envtPrefix: LoyaltyStackSettingKeys.LoyaltyEnvtVariablePrefix);                
                Console.WriteLine($"ATI.Loyalty.UnimergeService running in {hostingContext.HostingEnvironment.EnvironmentName}");
            })
            .UseWindowsService()// used for window
            .UseSystemd() // used for Linux
            .UseSerilog();

    }    
}
