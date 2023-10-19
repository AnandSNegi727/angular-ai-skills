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
        private const string LOCALHOST_URL_HTTP = @"http://localhost/";
        private const string LOCALHOST_URL_HTTPS = @"https://localhost/";       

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

            app.UseServiceModel(serviceBuilder =>
            {
                serviceBuilder.AddService<UniMergeWebService>((serviceOptions) =>
                {
                    serviceOptions.BaseAddresses.Add(new Uri(LOCALHOST_URL_HTTP));
                    serviceOptions.BaseAddresses.Add(new Uri(LOCALHOST_URL_HTTPS));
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
