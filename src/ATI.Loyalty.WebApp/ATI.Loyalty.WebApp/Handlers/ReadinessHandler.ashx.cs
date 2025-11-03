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

namespace ATI.Loyalty.WebApp.Handlers
{
    /// <summary>
    /// Handler for ReadinessHandler check endpoint.
    /// </summary>
    public class ReadinessHandler : IHttpHandler
    {
        private ILogger _logger;
        private HealthCheckState _state;

        public bool IsReusable => false;

        public ReadinessHandler()
        {
            _logger = Log.ForContext<ReadinessHandler>();
            _state = new HealthCheckState { IsEnabled = true };
        }

        public void ProcessRequest(HttpContext context)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;

                ApiClientConfiguration apiClientConfiguration = new ApiClientConfiguration(_logger, connectionString);
                var backendAPI = apiClientConfiguration.GetBackendApiAddress();
                var managementAPI = apiClientConfiguration.GetBucketManagementApiAddress();

                var healthCheckers = HealthCheckerHelper.CreateAll(
                    _logger,
                    addSqlHealthChecker: true,
                    sqlConnectionString: connectionString,
                    addMultiApiHealthChecker: true,
                    apiUrls: new[] { backendAPI, managementAPI }
                );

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

                var manager = new HealthCheckManager(healthCheckers.ToList(), _logger);
                var result = Task.Run(async () => await manager.Execute()).GetAwaiter().GetResult();
                _state.Result = result;

                if (_state.Result.IsHealthy)
                {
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