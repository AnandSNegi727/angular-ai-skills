using ATI.EAPI.Framework.Http.Extensions;
using ATI.Loyalty.API.Common.Extensions;
using ATI.Loyalty.Doorman.Common.ServiceContract;
using ATI.Loyalty.Doorman.Service.Helper;
using CoreWCF;
using CoreWCF.Channels;
using CoreWCF.Configuration;
using CoreWCF.Description;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using ATI.EAPI.Framework.GracefulShutdown;

namespace ATI.Loyalty.Doorman.Service
{
    public partial class Startup
    {
        private const string LOCALHOST_URL_HTTP = @"http://localhost/";
        private const string LOCALHOST_URL_HTTPS = @"https://localhost/"; 
        private const string SERVICE_VIRTUAL_DIRECTORY_PATH = "ServiceVirtualDirectoryPath";

        private readonly IConfiguration _configuration;
        private Serilog.ILogger Logger { get; set; }

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void Configure(IApplicationBuilder app,
            IWebHostEnvironment env,
            ILoggerFactory loggerFactory,
            ServiceSettings serviceSettings, IHostApplicationLifetime hostApplicationLifetime, IGracefulShutdownManager gracefulShutdownManager)
        {
            app.ConfigureForwardedHeaders();
            loggerFactory.AddSerilog(Log.Logger, dispose: true);

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else if (env.IsProduction())
            {
                app.UseHsts();
            }
            app.UseRouting();
            app.UseHealthCheckEndpoints();
            hostApplicationLifetime.UseGracefulShutdown(gracefulShutdownManager, Logger);
            #region Add WCF Services           
            var ServiceVirtualDirectoryPath = _configuration.GetSection(SERVICE_VIRTUAL_DIRECTORY_PATH).Value.ToString();

            app.UseServiceModel(serviceBuilder =>
            {
                string ServiceUrl = $"{LOCALHOST_URL_HTTPS}{ServiceVirtualDirectoryPath}/";
                serviceBuilder.AddService<DoormanService>((serviceOptions) =>
                {
                    serviceOptions.BaseAddresses.Add(new Uri(ServiceUrl));
                });
                serviceBuilder.AddServiceEndpoint<DoormanService, IDoormanService>(new BasicHttpBinding(BasicHttpSecurityMode.Transport), "");

                var serviceMetadataBehavior = app.ApplicationServices.GetRequiredService<ServiceMetadataBehavior>();
                serviceMetadataBehavior.HttpGetEnabled = true;
                serviceMetadataBehavior.HttpsGetEnabled = true;
            });

            #endregion

        }

    }
}
