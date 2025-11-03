using ATI.EAPI.Framework.Http.HealthChecks;
using RabbitSdk.Interfaces;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ATI.Loyalty.WebApp.Utility
{
    public static class HealthCheckerHelper
    {
        public static IEnumerable<IHealthChecker> CreateAll(
            ILogger logger,
            bool addSqlHealthChecker = true,
            string sqlConnectionString = null,
            bool addRabbitMQHealthChecker = false,
            bool addMultiApiHealthChecker = false,
            Func<IBus> busFactory = null,
            IEnumerable<string> apiUrls = null)
        {
            var checkers = new List<IHealthChecker>();

            if (logger == null)
                throw new ArgumentNullException(nameof(logger));

            // Add SQL health checker
            if (addSqlHealthChecker && !string.IsNullOrWhiteSpace(sqlConnectionString))
                checkers.Add(new SqlHealthChecker(sqlConnectionString, logger));

            // Add multi-API health checker
            if (addMultiApiHealthChecker && apiUrls != null && apiUrls.Any())
                checkers.Add(new MultiApiHealthChecker(apiUrls, logger));

            return checkers;
        }
    }
}