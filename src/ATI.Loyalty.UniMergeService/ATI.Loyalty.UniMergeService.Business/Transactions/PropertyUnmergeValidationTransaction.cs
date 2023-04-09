using ATI.Loyalty.Common.Prometheus;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.Business.Transactions
{
    public class PropertyUnmergeValidationTransaction: ITransaction
    {
        #region Private Constants
        private const string UNIVERSAL_MERGE = "U";
        private const string PENDING = "Pending";
        #endregion

        #region Private Variables
        private MergeTransactionDetail _data;
        private ILogger _logger;
        private IUniMergeServiceDAL _uniMergeServiceDAL;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyMergeValidationTransaction"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        public PropertyUnmergeValidationTransaction(MergeTransactionDetail data)
        {
            _data = data;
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

                _data.Action = "!"; //Universal Unmerge
                _data.Status = PENDING;
                _uniMergeServiceDAL.InsertUpdateMergeAction(_data, _uniMergeServiceDAL.GetUniversalPropertyId());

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
            _logger.Error($"Error in adding Property Unmerge Transaction for Survivor Player Id : {_data.SurvivorPlayerId} and Victim Player Id : {_data.VictimPlayerId}");
        }

        /// <summary>
        /// Sets the in process.
        /// </summary>
        public void SetInProcess()
        {
        }
        #endregion
    }
}
