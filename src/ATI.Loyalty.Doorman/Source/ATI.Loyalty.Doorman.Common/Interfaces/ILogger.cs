using System.Runtime.CompilerServices;
using ATI.Loyalty.Doorman.Common.Entity;

namespace ATI.Loyalty.Doorman.Common.Interfaces
{
    public interface ILogger
    {
        /// <summary>
        /// Logs the message.
        /// </summary>
        /// <param name="logLevel"></param>
        /// <param name="message"></param>
        /// <param name="playerID"></param>
        /// <param name="doormanID"></param>
        /// <param name="callerMethodName"></param>
        /// <param name="FiilePath"></param>
        /// <param name="lineNumber"></param>
        void LogMessage(LogLevel logLevel, string message, long playerID = 0, long doormanID = 0, [CallerMemberName] string callerMethodName = "",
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
