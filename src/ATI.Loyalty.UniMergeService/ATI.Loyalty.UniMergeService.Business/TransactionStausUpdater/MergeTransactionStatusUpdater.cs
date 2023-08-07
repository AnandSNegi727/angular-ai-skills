using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using OasisLoyalty.UniMergeService.Business.Interfaces;

namespace OasisLoyalty.UniMergeService.Business.TransactionStausUpdater
{
    /// <summary>
    /// Merge Transaction Status Updater Class
    /// </summary>
    /// <seealso cref="ATI.Common.Shared.Interfaces.ITransactionStatusUpdater" />
    public class MergeTransactionStatusUpdater : ITransactionStatusUpdater,IUnmergeTransactionStatusUpdater
    {
        #region Private Constants
        private const string SUCCESS = "Success";
        private const string FAILED = "Failed";
        private const string IN_PROGRESS = "In Progress";

        private const string UNMERGE_SUCCESS = "Unmerge Success";
        private const string UNMERGE_FAILED = "Unmerge Failed";
        private const string UNMERGE_IN_PROGRESS = "Unmerge In Progress";
        #endregion

        #region Private Variables
        private IUniMergeServiceDAL _dal = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeTransactionStatusUpdater"/> class.
        /// </summary>
        public MergeTransactionStatusUpdater()
        {
            _dal = UnityContainer.Unity.Resolve<IUniMergeServiceDAL>();
        }
        #endregion

        #region ITransactionStatusUpdater Methods
        /// <summary>
        /// Sets the completed.
        /// </summary>
        /// <param name="transactionId">The transaction identifier.</param>
        public void SetCompleted(long transactionId)
        {
            _dal.UpdateMergeActionStatus(transactionId, SUCCESS, SUCCESS);
        }

        /// <summary>
        /// Sets the error.
        /// </summary>
        /// <param name="transactionId">The transaction identifier.</param>
        public void SetError(long transactionId)
        {
            _dal.UpdateMergeActionStatus(transactionId, FAILED, FAILED);
        }

        /// <summary>
        /// Sets the in process.
        /// </summary>
        /// <param name="transactionId">The transaction identifier.</param>
        public void SetInProcess(long transactionId)
        {
            _dal.UpdateMergeActionStatus(transactionId, IN_PROGRESS,string.Empty);
        }

        public void SetUnmergeCompleted(long transactionId, string Status)
        {
            _dal.UpdateMergeActionStatus(transactionId, UNMERGE_SUCCESS, UNMERGE_SUCCESS);
        }

        public void SetUnmergeError(long transactionId, string Status)
        {
            _dal.UpdateMergeActionStatus(transactionId, UNMERGE_FAILED, UNMERGE_FAILED);
        }

        public void SetUnmergeInProcess(long transactionId, string Status)
        {
            _dal.UpdateMergeActionStatus(transactionId, UNMERGE_IN_PROGRESS, UNMERGE_IN_PROGRESS);
        }
        #endregion
    }
}
