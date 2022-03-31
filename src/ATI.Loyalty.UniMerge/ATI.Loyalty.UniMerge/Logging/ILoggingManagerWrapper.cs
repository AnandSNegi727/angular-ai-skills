namespace QuickMerge.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public interface ILoggingManagerWrapper
    {
        /// <summary>
        /// Writes the error.
        /// </summary>
        /// <param name="logMessage">The log message.</param>
        /// <param name="entityName">Name of the entity.</param>
        /// <param name="entityId">The entity identifier.</param>
        void WriteError(object logMessage);
        /// <summary>
        /// Writes the information.
        /// </summary>
        /// <param name="logMessage">The log message.</param>
        /// <param name="entityName">Name of the entity.</param>
        /// <param name="entityId">The entity identifier.</param>
        void WriteInfo(object logMessage, string entityName = null, long? entityId = null);
    }
}
