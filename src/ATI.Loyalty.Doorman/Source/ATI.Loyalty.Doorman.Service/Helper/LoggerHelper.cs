using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Plumbing;
using System;

namespace ATI.Loyalty.Doorman.Service.Helper
{
    public class LoggerHelper
    {
        /// <summary>
        /// Gets the logger.
        /// </summary>
        /// <returns></returns>
        public static ILogger GetLogger(IConfiguration configuration, LoggingLevelSwitch _loggingLevelSwitch)
        {
            var serilogminimumloglevel = "Serilog:MinimumLevel"; //API.Common.Constants.Serilog.MinimumLevel; //TODO:Rajan - Need to check
            var MinimumLevel = Enum.TryParse(configuration[serilogminimumloglevel], true, out LogEventLevel configLogLevel);
            _loggingLevelSwitch.MinimumLevel = MinimumLevel ? configLogLevel : LogEventLevel.Information;
            Log.Logger = CustomLogger.GetLogger(configuration, _loggingLevelSwitch);
            return Log.Logger;
        }

    }
}
