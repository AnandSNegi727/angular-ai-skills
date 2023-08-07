using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Foreign_Enrollment;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Threading;
using ATI.Loyalty.Common.Prometheus;
using System.Diagnostics;

namespace OasisLoyalty.UniMergeService.Business.Transactions
{
    /// <summary>
    /// Foreign Enrollment Transaction Class.
    /// </summary>
    /// <seealso cref="ATI.Common.Shared.Interfaces.ITransaction" />
    public class ForeignEnrollmentTransaction : ITransaction
    {
        #region Private Constants
        private const string PENDING = "Pending";
        #endregion

        #region Private Variables
        private MergeTransactionDetail _data;
        private ITransactionStatusUpdater _transactionUpdater;
        private ILogger _logger;
        private IUniMergeServiceDAL _uniMergeServiceDAL;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ForeignEnrollmentTransaction"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        public ForeignEnrollmentTransaction(MergeTransactionDetail data)
        {
            _data = data;
            _transactionUpdater = UnityContainer.Unity.Resolve<ITransactionStatusUpdater>();
            _logger = UnityContainer.Unity.Resolve<ILogger>();
            _uniMergeServiceDAL = UnityContainer.Unity.Resolve<IUniMergeServiceDAL>();
        }
        #endregion

        #region Properties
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
                if (_data != null)
                {
                    return _data.MergeActionId;
                }

                return 0;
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
            //start timer here to get execution time. 
            Stopwatch timer = new Stopwatch();
            timer.Start();

            bool success = true;

            try
            {
                //collect incoming Counter
                if (PrometheusStats.Instance.Incoming != null)
                    PrometheusStats.Instance.Incoming.Labels(labelValues: new[] { _data.Action }).Inc();

                string universalPlayerID = _uniMergeServiceDAL.GetUniversalPlayerID(_data.SurvivorPlayerId);
                ForeignEnrollment foreignEnrollment = new ForeignEnrollment(_data.SurvivorPlayerId, universalPlayerID, _data.PropertyId, true, true, true, true, false, true, true, _data.CreatedBy);
                foreignEnrollment.EnrollForeignPlayer(_data);
               
                //stop timer
                timer.Stop();

                //collect Histogram
                if (PrometheusStats.Instance.Hist != null)
                    PrometheusStats.Instance.Hist.Labels(labelValues: new[] { _data.Action }).Observe(timer.Elapsed.Milliseconds);
            }
            catch (Exception ex)
            {
                //log faliure...
                if (PrometheusStats.Instance.Failures != null)
                    PrometheusStats.Instance.Failures.Labels(labelValues: new[] { _data.Action }).Inc();

                success = false;
                _logger.Error(ex.ToString());
            }
            finally
            {
                //stop timer if running 
                if (timer.IsRunning)
                    timer.Stop();
            }

            return success;
        }

        /// <summary>
        /// Sets the completed.
        /// </summary>
        public void SetCompleted()
        {
          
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
