using System.Runtime.CompilerServices;
using HA.HALo.Lounge.Common.Entity;

namespace HA.HALo.Lounge.Common.Interfaces
{
    public interface ILogger
    {
        /// <summary>
        /// Logs the message.
        /// </summary>
        /// <param name="logLevel"></param>
        /// <param name="message"></param>
        /// <param name="playerID"></param>
        /// <param name="loungeID"></param>
        /// <param name="callerMethodName"></param>
        /// <param name="FiilePath"></param>
        /// <param name="lineNumber"></param>
        void LogMessage(LogLevel logLevel, string message, long playerID = 0, long loungeID = 0, [CallerMemberName] string callerMethodName = "",
            [CallerFilePath] string FiilePath = "",
            [CallerLineNumber] int lineNumber = 0);

        /// <summary>
        /// Logs the user login.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        void LogUserLogin(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogoff = false);
    }

}
