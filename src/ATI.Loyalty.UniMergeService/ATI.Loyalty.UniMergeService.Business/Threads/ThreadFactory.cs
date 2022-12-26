using ATI.Loyalty.Shared.Entities;
using ATI.Loyalty.Shared.Interfaces;

namespace OasisLoyalty.UniMergeService.Business.Threads
{
    /// <summary>
    /// Thread Factory.
    /// </summary>
    /// <seealso cref="ATI.Common.Shared.Interfaces.IProcessThreadFactory" />
    public class ThreadFactory : IProcessThreadFactory
    {
        #region Public Methods
        /// <summary>
        /// Gets the instance.
        /// </summary>
        /// <param name="threadId">The thread identifier.</param>
        /// <param name="config">The configuration.</param>
        /// <returns></returns>
        public IProcessThread GetInstance(int threadId, ServiceConfig config)
        {
            return new MergeProcessThread(threadId, config);
        } 
        #endregion
    }
}
