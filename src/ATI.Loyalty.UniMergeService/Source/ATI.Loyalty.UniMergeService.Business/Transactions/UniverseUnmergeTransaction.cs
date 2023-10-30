using ATI.Loyalty.Common.Authentication;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.UniMergeService.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.UniMergeService.Business.Common;
using ATI.Loyalty.UniMergeService.Business.Interfaces;

namespace OasisLoyalty.UniMergeService.Business.Transactions
{
    public class UniverseUnmergeTransaction : ITransaction
    {
        #region Private Constants
        private const string UNIMERGE_SERVICE = "Unimerge Service";
        private const string SUCCESS = "Unmerge Success";
        private const string FAILED = "Unmerge Failed";
        #endregion

        #region Private Variables
        private MergeTransactionDetail _data;
        private ITransactionStatusUpdater _transactionUpdater;
        private ILogger _logger;
        private IUniMergeServiceDAL _unimergeServiceDAL = null;
        private IPlayerMergeS2SMessage151 _playerMergeS2SMessage151 = null;
        private const string TXT_D = "D";
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeInquiryTransaction" /> class.
        /// </summary>
        /// <param name="data">The data.</param>
        public UniverseUnmergeTransaction(MergeTransactionDetail data)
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
            bool success, resultUnMergePersonalInfo, resultUnMergePlayerEBBuckets, resultUnMergeTierPointsSurvivor, resultUnMergeTierPointsVictim
                , resultRebuildTripsSurvivor, resultRebuildTripsVictim = false, resultUnMergeRunningBalancesProperty = false, resultUnMergeRunningBalancesAwardsOffers = false;

            try
            {
                string survivorUniversalid = _unimergeServiceDAL.GetUniversalPlayerID(_data.SurvivorPlayerId);
                string victimUniversalid = _unimergeServiceDAL.GetUniversalPlayerID(_data.VictimPlayerId);

                long mergeActionID = 0,
                    propertyId = (ApplicationVariables.UserDefaultProperty > 0) ? ApplicationVariables.UserDefaultProperty : _data.PropertyId;

                //Get MergeAction for universalMerge because for unmerge transactions we send merge action id for universe merge
                IDataReader dataReader = _unimergeServiceDAL.GetAllActiveTransactions(1, null, 'U', _data.MergeEnquirySessionId, null, "Success");
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        mergeActionID = DataParser.GetSafeLong(dataReader, "MergeActionID", 0);
                    }
                    dataReader.Close();
                }
                resultUnMergePersonalInfo = _unimergeServiceDAL.UnMergePersonalInfo(mergeActionID, _data.MergeActionId, _data.SurvivorPlayerId, _data.VictimPlayerId, propertyId, 0, 0)
                    && _playerMergeS2SMessage151.SendMergeToServiceBus(survivorUniversalid, victimUniversalid, propertyId, TXT_D, _data.SurvivorPlayerId);
                resultUnMergePlayerEBBuckets = _unimergeServiceDAL.UnMergePlayerEBBuckets(mergeActionID, _data.MergeActionId, _data.SurvivorPlayerId, _data.VictimPlayerId, propertyId, 0, UNIMERGE_SERVICE, 0);
                resultUnMergeRunningBalancesProperty = _unimergeServiceDAL.ReprocessPlayerRunningBalances(_data.MergeActionId, survivorUniversalid, victimUniversalid, _data.MergeDetailID);
                resultUnMergeRunningBalancesAwardsOffers = _unimergeServiceDAL.ReprocessPlayerRunningBalancesAwardOffers(_data.MergeActionId, survivorUniversalid, victimUniversalid, _data.MergeDetailID);
                resultUnMergeTierPointsVictim = _unimergeServiceDAL.MergeTierPoints(_data.MergeActionId, _data.VictimPlayerId, propertyId, 0);
                resultUnMergeTierPointsSurvivor = _unimergeServiceDAL.MergeTierPoints(_data.MergeActionId, _data.SurvivorPlayerId, propertyId, 0, true);
                resultRebuildTripsSurvivor = _unimergeServiceDAL.RebuildTrips(_data.MergeActionId, _data.MergeDetailID, _data.SurvivorPlayerId, GlobalConstants.UniMerge);
                resultRebuildTripsVictim = _unimergeServiceDAL.RebuildTrips(_data.MergeActionId, _data.MergeDetailID, _data.VictimPlayerId, GlobalConstants.UniMerge);

                success = resultUnMergePersonalInfo && resultUnMergePlayerEBBuckets && resultUnMergeTierPointsVictim && resultUnMergeTierPointsSurvivor
                    && resultRebuildTripsSurvivor && resultRebuildTripsVictim && resultUnMergeRunningBalancesProperty && resultUnMergeRunningBalancesAwardsOffers;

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
