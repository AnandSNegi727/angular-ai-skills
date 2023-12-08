using System.Runtime.CompilerServices;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Data.DAL;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;

namespace ATI.Loyalty.Doorman.Data
{
    public class Logger : ILogger
    {
        IDoormanDAL db = null;
        public Logger()
        {
            db = ContainerUnity.Resolve<IDoormanDAL>();
        }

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
        public void LogMessage(Common.Entity.LogLevel logLevel, string message, long playerID = 0, long doormanID = 0, [CallerMemberName] string callerMethodName = "",
            [CallerFilePath] string FiilePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            string playerDetail = playerID > 0 ? $"PlayerId: {playerID} | " : string.Empty;
            string doormanDetail = doormanID > 0 ? $"DoormanID: {doormanID} | " : string.Empty;
            string messageTolog = $"{doormanDetail}{playerDetail}{message}";
            switch (logLevel)
            {
                case Common.Entity.LogLevel.Error:
                    {
                        LoggingManager.WriteError(messageTolog, callerMethodName, FiilePath, lineNumber);
                    }
                    break;
                case Common.Entity.LogLevel.Info:
                    {
                        LoggingManager.WriteInfo(messageTolog, callerMethodName, FiilePath, lineNumber);
                    }
                    break;
                case Common.Entity.LogLevel.Warning:
                    {
                        LoggingManager.WriteWarning(messageTolog, callerMethodName, FiilePath, lineNumber);
                    }
                    break;
                default:
                    { 
                        LoggingManager.WriteDebug(messageTolog, callerMethodName, FiilePath, lineNumber); 
                    }
                    break;
            }
        }
        /// <summary>
        /// Logs the user login.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="isLogoff"></param>
        public void LogUserLogin(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogoff = false)
        {
            db.USP_UC_L_OverrideLog_LoginResult(userId, applicationName, result, propertyId, ipAddress, isLogoff);
        }
    }
}
