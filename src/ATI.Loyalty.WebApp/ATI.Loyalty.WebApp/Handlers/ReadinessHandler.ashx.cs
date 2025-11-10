using ATI.EAPI.Framework.Http.HealthChecks;
using ATI.Loyalty.Common.Data2.BucketsApiHelper;
using ATI.Loyalty.Common.Data2.Models;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Utility;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;

namespace ATI.Loyalty.WebApp.Handlers
{
    /// <summary>
    /// Handler for ReadinessHandler check endpoint.
    /// </summary>
    public class ReadinessHandler : IHttpHandler
    {
        private readonly ILogger _logger;
        private readonly HealthCheckState _state;
        private readonly IEnumerable<IHealthChecker> _healthCheckers;

        public bool IsReusable => false;

        public ReadinessHandler()
        {
            _logger = ContainerUnity.Resolve<ILogger>();
            _healthCheckers = new List<IHealthChecker>
            {
                ContainerUnity.Resolve<IHealthChecker>("SqlHealthChecker"),
                ContainerUnity.Resolve<IHealthChecker>("MultiApiHealthChecker")
            };
            _state = ContainerUnity.Resolve<HealthCheckState>();
        }

        public void ProcessRequest(HttpContext context)
        
        {
            try
            {
                context.Response.ContentType = "application/json";

                if (!_state.IsEnabled)
                {
                    _logger.Information("Health check is disabled.");
                    _state.Result = new HealthCheckResult { IsHealthy = false };

                    context.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                    context.Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(
                        new ApiResponseModel<HealthCheckResult>(_state.Result)
                    ));
                    return;
                }

                var manager = new HealthCheckManager(_healthCheckers.ToList(),_logger);
                var result = Task.Run(async () => await manager.Execute()).GetAwaiter().GetResult();
                _state.Result = result;

                if (_state.Result.IsHealthy)
                {
                    _logger.Information("Health checks passed!");
                    context.Response.StatusCode = (int)HttpStatusCode.OK;
                }
                else
                {
                    _logger.Warning("Readiness check failed: {@HealthResult}", _state.Result);
                    context.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                }
                
                context.Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(
                        new ApiResponseModel<HealthCheckResult>(_state.Result)
                ));
             
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Exception in readiness handler");
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.Write("{\"success\":false,\"error\":\"Internal Server Error\"}");
            }
        }
    }

}