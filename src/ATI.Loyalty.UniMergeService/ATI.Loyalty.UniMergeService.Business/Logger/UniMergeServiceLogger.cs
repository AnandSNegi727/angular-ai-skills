using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using static ATI.Loyalty.UniMergeService.Shared.Enums.Enums;

namespace OasisLoyalty.UniMergeService.Business.Logger
{
    /// <summary>
    /// Logger for UniMerge Service
    /// </summary>
    /// <seealso cref="ATI.Common.Shared.Interfaces.ILogger" />
    public class UniMergeServiceLogger : ILogger
    {
        private IUniMergeServiceDAL _dal;

        /// <summary>
        /// Initializes a new instance of the <see cref="UniMergeServiceLogger"/> class.
        /// </summary>
        public UniMergeServiceLogger()
        {
            _dal = UnityContainer.Unity.Resolve<IUniMergeServiceDAL>();
        }

        /// <summary>
        /// Errors the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        public void Error(string message, long? transactionId = default(long?))
        {
            _dal.LogToDatabase(message, MessageType.Error, transactionId);
        }

        /// <summary>
        /// Informations the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        public void Info(string message, long? transactionId = default(long?))
        {
            _dal.LogToDatabase(message, MessageType.Info, transactionId);
        }

        /// <summary>
        /// Logs the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        public void Log(string message, long? transactionId = default(long?))
        {
            _dal.LogToDatabase(message, MessageType.Log, transactionId);
        }
    }
}
