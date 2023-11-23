using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Plumbing;
using System;
using System.Diagnostics.CodeAnalysis;

namespace ATI.Loyalty.UniMergeService.ServiceHost.Helper
{
    [ExcludeFromCodeCoverage]
    public class LoggerHelper
    {
        /// <summary>
        /// Gets the logger.
        /// </summary>
        /// <returns></returns>
        public static ILogger GetLogger(IConfiguration configuration, LoggingLevelSwitch _loggingLevelSwitch)
        {
            var serilogminimumloglevel = API.Common.Constants.Serilog.MinimumLevel;
            var MinimumLevel = Enum.TryParse(configuration[serilogminimumloglevel], true, out LogEventLevel configLogLevel);
            _loggingLevelSwitch.MinimumLevel = MinimumLevel ? configLogLevel : LogEventLevel.Information;
            Log.Logger = CustomLogger.GetLogger(configuration, _loggingLevelSwitch);
            return Log.Logger;
        }

    }
}
