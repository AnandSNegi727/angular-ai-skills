using ATI.Loyalty.Common.Shared;
using System;
namespace QuickMerge.Logging
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="QuickMerge.Logging.ILoggingManagerWrapper" />
    public class LoggingManagerWrapper : ILoggingManagerWrapper
    {
        /// <summary>
        /// Writes the error.
        /// </summary>
        /// <param name="logMessage">The log message.</param>
        /// <param name="entityName">Name of the entity.</param>
        /// <param name="entityId">The entity identifier.</param>
        public void WriteError(object logMessage)
        {
            LoggingManager.WriteError(logMessage);
        }        
        /// <summary>
        /// Writes the information.
        /// </summary>
        /// <param name="logMessage">The log message.</param>
        /// <param name="entityName">Name of the entity.</param>
        /// <param name="entityId">The entity identifier.</param>
        public void WriteInfo(object logMessage, string entityName = null, long? entityId = null)
        {
            LoggingManager.WriteInfo(logMessage, entityName);
        }
    }
}
