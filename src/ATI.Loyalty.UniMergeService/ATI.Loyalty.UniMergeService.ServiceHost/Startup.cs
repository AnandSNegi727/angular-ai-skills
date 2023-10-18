using ATI.Loyalty.UniMergeService.ServiceHost.Helper;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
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
using OasisLoyalty.UniMergeService.ServiceHost;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.UniMergeService.ServiceHost
{
    public partial class Startup
    {
        private const string UNIVERSAL_GATEWAY_SERVICE = @"/universalgateway.svc";
        private const string UNIVERSAL_GATEWAY_EX_SERVICE = @"/universalgatewayex.svc";
        private const string LOCALHOST_URL_HTTP = @"http://localhost/";
        private const string LOCALHOST_URL_HTTPS = @"https://localhost/";
        /// <summary>
        /// The performancemonitoringenable
        /// </summary>
        private const string PERFORMANCEMONITORINGENABLE = "PerformanceMonitoringEnable";
        private const string PERFORMANCEMONITORINGGATEWAY = "PerformanceMonitoringGateway";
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
            ServiceSettings serviceSettings)
        {           
            loggerFactory.AddSerilog(Log.Logger, dispose: true);

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else if (env.IsProduction())
            {
                app.UseHsts();
            }            

            #region Add WCF Services

            var ServiceVirtualDirectoryPath = _configuration.GetSection(SERVICE_VIRTUAL_DIRECTORY_PATH).Value.ToString();

            app.UseServiceModel(serviceBuilder =>
            {
                serviceBuilder.AddService<UniMergeWebService>((serviceOptions) =>
                {
                    serviceOptions.BaseAddresses.Add(new Uri(LOCALHOST_URL_HTTP + ServiceVirtualDirectoryPath + UNIVERSAL_GATEWAY_SERVICE));
                    serviceOptions.BaseAddresses.Add(new Uri(LOCALHOST_URL_HTTPS + ServiceVirtualDirectoryPath + UNIVERSAL_GATEWAY_SERVICE));
                });
                serviceBuilder.AddServiceEndpoint<UniMergeWebService, IUniMergeWebService>(new BasicHttpBinding(BasicHttpSecurityMode.Transport), "");
                serviceBuilder.AddServiceEndpoint<UniMergeWebService, IUniMergeWebService>(new BasicHttpBinding(BasicHttpSecurityMode.None), "");
                

                var serviceMetadataBehavior = app.ApplicationServices.GetRequiredService<ServiceMetadataBehavior>();
                serviceMetadataBehavior.HttpGetEnabled = true;
                serviceMetadataBehavior.HttpsGetEnabled = true;
            });

            #endregion

        }

    }
}
