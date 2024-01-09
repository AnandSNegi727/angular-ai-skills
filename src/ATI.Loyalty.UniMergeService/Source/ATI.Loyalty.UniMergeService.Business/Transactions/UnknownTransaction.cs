using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Shared.Entities;

namespace OasisLoyalty.UniMergeService.Business.Transactions
{
    /// <summary>
    /// Unknown Transaction Class.
    /// </summary>
    /// <seealso cref="ATI.Common.Shared.Interfaces.ITransaction" />
    public class UnknownTransaction : ITransaction
    {
        #region Private Variables
        private MergeTransactionDetail _data = null;
        private ITransactionStatusUpdater _transactionUpdater;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="UnknownTransaction"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        public UnknownTransaction(MergeTransactionDetail data)
        {
            _data = data;
            _transactionUpdater = UnityContainer.Unity.Resolve<ITransactionStatusUpdater>();
        } 
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id
        {
            get
            {
                return _data.MergeActionId;
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Processes this instance.
        /// </summary>
        /// <returns></returns>
        public bool Process()
        {
            //Returning false from here, so that this transaction can be set with Error status.
            return false;
        }

        /// <summary>
        /// Sets the completed.
        /// </summary>
        public void SetCompleted()
        {
            _transactionUpdater.SetCompleted(_data.MergeActionId);
        }

        /// <summary>
        /// Sets the error.
        /// </summary>
        public void SetError()
        {
            _transactionUpdater.SetError(_data.MergeActionId);
        }

        /// <summary>
        /// Sets the in process.
        /// </summary>
        public void SetInProcess()
        {
            _transactionUpdater.SetInProcess(_data.MergeActionId);
        }
        #endregion
    }
}
