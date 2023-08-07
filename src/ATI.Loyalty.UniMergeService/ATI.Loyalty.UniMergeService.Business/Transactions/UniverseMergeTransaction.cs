using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Business.Common;
using ATI.Loyalty.UniMergeService.Business.Interfaces;
using ATI.Loyalty.UniMergeService.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OasisLoyalty.UniMergeService.Business.Transactions
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="ATI.Common.Shared.Interfaces.ITransaction" />
    public class UniverseMergeTransaction : ITransaction
    {
        #region Private Constants
        private const string UNIMERGE_SERVICE = "Unimerge Service";
        private const string STOP_CODE_FOR_UNIMERGE = "SendStopCodeFromUniMerge";
        private const string YES = "Y";
        private const string NO = "N";
        private const string SUCCESS = "Success";
        private const string SEND_STOP_CODE = "S";
        private const string PENDING = "Pending";
        private const string FAILED = "Failed";
        private const string TXT_M = "M";

        #endregion

        #region Private Variables
        private MergeTransactionDetail _data;
        private ITransactionStatusUpdater _transactionUpdater;
        private ILogger _logger;
        private IUniMergeServiceDAL _unimergeServiceDAL = null;
        private IPlayerMergeS2SMessage151 _playerMergeS2SMessage151 = null;

        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeInquiryTransaction" /> class.
        /// </summary>
        /// <param name="data">The data.</param>
        public UniverseMergeTransaction(MergeTransactionDetail data)
        {
            _data = data;
            _transactionUpdater = UnityContainer.Unity.Resolve<ITransactionStatusUpdater>();
            _logger = UnityContainer.Unity.Resolve<ILogger>();
            _unimergeServiceDAL = UnityContainer.Unity.Resolve<IUniMergeServiceDAL>();
            _playerMergeS2SMessage151 = UnityContainer.Unity.Resolve<IPlayerMergeS2SMessage151>();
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
            bool success, resultMergeStopCode, resultMergePlayerInfo, resultMergePlayerEBBuckets, resultMergeTierPoints, resultMergePlayerHosts,
                resultMergeEventBlock, resultMergeTransportationManagement, resultMergeStatus, survivorResultRebuildTrips = false, victimResultRebuildTrips = false,
                resultMergeRunningBalancesProperty=false, resultMergeRunningBalancesAwardsOffers = false;

            var propertyId = (ApplicationVariables.UserDefaultProperty > 0) ? ApplicationVariables.UserDefaultProperty : _data.PropertyId;

            try
            {
                string survivorUniversalid = _unimergeServiceDAL.GetUniversalPlayerID(_data.SurvivorPlayerId)?.Trim();
                string victimUniversalid = _unimergeServiceDAL.GetUniversalPlayerID(_data.VictimPlayerId)?.Trim();

                resultMergeStopCode = _unimergeServiceDAL.MergeStopCode(_data.MergeActionId, _data.MergeEnquirySessionId, _data.SurvivorPlayerId, _data.VictimPlayerId, propertyId, 0, 0);
                resultMergePlayerInfo = _unimergeServiceDAL.MergePlayerInfo(_data.MergeActionId, _data.MergeEnquirySessionId, _data.SurvivorPlayerId, _data.VictimPlayerId, propertyId, 0, 0);
                resultMergePlayerEBBuckets = _unimergeServiceDAL.MergePlayerEBBuckets(_data.MergeActionId, _data.MergeEnquirySessionId, _data.SurvivorPlayerId, _data.VictimPlayerId, propertyId, 0, UNIMERGE_SERVICE, 0);
                resultMergeRunningBalancesProperty = _unimergeServiceDAL.ReprocessPlayerRunningBalances(_data.MergeActionId, survivorUniversalid, victimUniversalid, _data.MergeDetailID);
                resultMergeRunningBalancesAwardsOffers = _unimergeServiceDAL.ReprocessPlayerRunningBalancesAwardOffers(_data.MergeActionId, survivorUniversalid, victimUniversalid, _data.MergeDetailID);
                resultMergeTierPoints = _unimergeServiceDAL.MergeTierPoints(_data.MergeActionId, _data.SurvivorPlayerId, propertyId, 0);
                resultMergePlayerHosts = _unimergeServiceDAL.MergePlayerHosts(_data.MergeActionId, _data.MergeEnquirySessionId, _data.SurvivorPlayerId, _data.VictimPlayerId, propertyId, 0, 0);
                resultMergeEventBlock = _unimergeServiceDAL.MergeEventBlock(_data.MergeActionId, _data.MergeEnquirySessionId, _data.SurvivorPlayerId, _data.VictimPlayerId, propertyId, 0);
                resultMergeTransportationManagement = _unimergeServiceDAL.MergeTransportationManagement(_data.MergeActionId, _data.MergeEnquirySessionId, _data.SurvivorPlayerId, _data.VictimPlayerId, propertyId, 0);
                resultMergeStatus = _unimergeServiceDAL.MergeStatus(_data.MergeActionId, _data.MergeEnquirySessionId, _data.SurvivorPlayerId, _data.VictimPlayerId, propertyId, 0, _data.MergeDetailID)
                    && _playerMergeS2SMessage151.SendMergeToServiceBus(survivorUniversalid, victimUniversalid, propertyId, TXT_M, _data.SurvivorPlayerId);

                bool resultMergePlay = _unimergeServiceDAL.MergePlay(_data.MergeActionId, _data.MergeEnquirySessionId, _data.SurvivorPlayerId, _data.VictimPlayerId, propertyId, 0, 0);
                if (resultMergePlay)
                {
                    survivorResultRebuildTrips = _unimergeServiceDAL.RebuildTrips(_data.MergeActionId, _data.MergeDetailID, _data.SurvivorPlayerId, GlobalConstants.UniMerge);
                    victimResultRebuildTrips = _unimergeServiceDAL.RebuildTrips(_data.MergeActionId, _data.MergeDetailID, _data.VictimPlayerId, GlobalConstants.UniMerge);
                }

                success = resultMergeStopCode && resultMergePlayerInfo && resultMergePlayerEBBuckets && resultMergeTierPoints 
                    && resultMergePlayerHosts && resultMergeEventBlock && resultMergeTransportationManagement && resultMergeStatus 
                    && survivorResultRebuildTrips && victimResultRebuildTrips && resultMergePlay && resultMergeRunningBalancesProperty
                    && resultMergeRunningBalancesAwardsOffers;

                string sendStopCode = _unimergeServiceDAL.GetConfigDetailsByConfigCode(STOP_CODE_FOR_UNIMERGE);
                bool stopCodeSent = false;

                if (sendStopCode.Equals(YES, StringComparison.InvariantCultureIgnoreCase))
                {
                    _logger.Info($"SendStopCode is enabled, creating SendStopCode transactions for properties. MergeEnquirySessionId {_data.MergeEnquirySessionId}, MergeActionId {_data.MergeActionId}, victimPlayerId {_data.VictimPlayerId}, survivorPlayerId {_data.SurvivorPlayerId} ");
                    List<long> properties = _unimergeServiceDAL.GetStopCodePropertyList(_data.MergeEnquirySessionId);

                    if (properties != null && properties.Any())
                    {
                        long mergeActionId = _data.MergeActionId;
                        _data.MergeActionId = 0;
                        _data.Action = SEND_STOP_CODE;
                        _data.Status = PENDING;

                        properties.ForEach(prop =>
                        {
                            _unimergeServiceDAL.InsertUpdateMergeAction(_data, prop);
                            _logger.Info($"SendStopCode tansaction created for property with Id: {prop}");
                        });

                        _data.MergeActionId = mergeActionId;
                        stopCodeSent = true;
                    }
                }

                if (sendStopCode.Equals(NO, StringComparison.InvariantCultureIgnoreCase) || !stopCodeSent)
                {

                    _unimergeServiceDAL.InsertMergeSessionValues((success) ? SUCCESS : FAILED,
                                                                _data.VictimPlayerId,
                                                                _data.SurvivorPlayerId,
                                                                _data.CreatedBy,
                                                                _data.PropertyId,
                                                                DateTimeOffset.Now,
                                                                _data.MassMergeId,
                                                                (int)CoreCommonEnums.ApplicationType.UniMerge,
                                                                _data.MergeEnquirySessionId);
                    _unimergeServiceDAL.MergeErrorFlag_Mrg(_data.VictimPlayerId, success, _data.CreatedBy);
                    _unimergeServiceDAL.MergeErrorFlag_Mrg(_data.SurvivorPlayerId, success, _data.CreatedBy);
                }
            }
            catch (Exception ex)
            {
                success = false;
                _logger.Log(ex.ToString());
            }

            return success;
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
