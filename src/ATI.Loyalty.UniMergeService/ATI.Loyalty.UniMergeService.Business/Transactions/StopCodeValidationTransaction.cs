using ATI.Loyalty.Common.Prometheus;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.Common.Shared;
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
    public class StopCodeValidationTransaction : ITransaction
    {
        #region Private Constants
        private const string STOP_CODE_UPDATE_TRANSACTION_NOT_VALID = "Stop code validation transaction not valid.";
        private const string UNIMERGE_SERVICE = "Unimerge Service";
        private const string SUCCESS = "Success";
        #endregion

        #region Private Variables
        private MergeTransactionDetail _data;
        private ITransactionStatusUpdater _transactionUpdater;
        private IUniMergeServiceDAL _uniMergeServiceDAL = null;
        private ILogger _logger = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="StopCodeValidationTransaction"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        public StopCodeValidationTransaction(MergeTransactionDetail data)
        {
            _data = data;
            _transactionUpdater = UnityContainer.Unity.Resolve<ITransactionStatusUpdater>();
            _uniMergeServiceDAL = UnityContainer.Unity.Resolve<IUniMergeServiceDAL>();
            _logger = UnityContainer.Unity.Resolve<ILogger>();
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

            bool result = true;
            if (_data != null && _data.MergeEnquirySessionId != 0)
            {
                try
                {
                    //collect incoming Counter
                    if (PrometheusStats.Instance.Incoming != null)
                        PrometheusStats.Instance.Incoming.Labels(labelValues: new[] { _data.Action }).Inc();

                    _uniMergeServiceDAL.InsertMergeSessionValues(SUCCESS,
                                                                _data.VictimPlayerId,
                                                                _data.SurvivorPlayerId,
                                                                _data.CreatedBy,
                                                                _data.PropertyId,
                                                                DateTimeOffset.Now,
                                                                _data.MassMergeId,
                                                                (int)CoreCommonEnums.ApplicationType.UniMerge,
                                                                _data.MergeEnquirySessionId);                    
                    _uniMergeServiceDAL.MergeErrorFlag_Mrg(_data.VictimPlayerId, true, _data.CreatedBy);
                    _uniMergeServiceDAL.MergeErrorFlag_Mrg(_data.SurvivorPlayerId, true, _data.CreatedBy);

                    _logger.Info($"StopCodeValidationTransaction with MergeActionId {_data.MergeActionId} is In process for playerId {_data.VictimPlayerId} and propertyId {_data.PropertyId}");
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

                    _logger.Error(ex.ToString());
                    result = false;
                }
                finally
                {
                    //stop timer if running 
                    if (timer.IsRunning)
                        timer.Stop();
                }
            }
            else
            {
                _logger.Error(STOP_CODE_UPDATE_TRANSACTION_NOT_VALID);
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Sets the completed.
        /// </summary>
        public void SetCompleted()
        {            
            _transactionUpdater.SetCompleted(_data.MergeActionId);
            _logger.Info($"StopCodeValidationTransaction with MergeActionId {_data.MergeActionId} updated to Completed for playerId {_data.VictimPlayerId} and propertyId {_data.PropertyId}");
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
            _logger.Info($"StopCodeValidationTransaction with MergeActionId {_data.MergeActionId} updated to In Progress for playerId {_data.VictimPlayerId} and propertyId {_data.PropertyId}");
        }
        #endregion
    }
}
