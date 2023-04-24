using ATI.Loyalty.Common.Prometheus;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.System.Configuration.UniMerge;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.S2S;
using ATI.Loyalty.Common.Shared.BusinessObjects.Transaction;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Bus.Publisher;
using ATI.Loyalty.UniMergeService.Shared;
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
    public class StopCodeUpdateTransaction : ITransaction
    {
        #region Private Constants
        private const string STOP_CODE_UPDATE_TRANSACTION_NOT_VALID = "Stop code update transaction not valid.";
        private const string RESTRICTED = "Restricted";
        private const string UNIMERGE_SERVICE = "UniMerge Service";
        private const string STOP_ID = "Restricted";
        private const string STOP_ACTION = "Warning";
        private const string STOP_ACTIVE = "true";
        private const string TTL = "30000";

        #endregion

        #region Private Variables
        private MergeTransactionDetail _data;
        private ITransactionStatusUpdater _transactionUpdater;
        private IUniMergeServiceDAL _uniMergeServiceDAL = null;
        private IPennUnivDBDB _objPennUnivDBDB;
        private ILogger _logger = null;
        private readonly IOutboundMessagePublisher _publisher;
        private int _deliveryTotalPlayerMOD;
        private int _deliveryTotalPropertyMOD;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="StopCodeUpdateTransaction"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        public StopCodeUpdateTransaction(MergeTransactionDetail data)
        {
            _data = data;            
            _transactionUpdater = UnityContainer.Unity.Resolve<ITransactionStatusUpdater>();
            _uniMergeServiceDAL = UnityContainer.Unity.Resolve<IUniMergeServiceDAL>();
            _logger = UnityContainer.Unity.Resolve<ILogger>();
            _objPennUnivDBDB = UnityContainer.Unity.Resolve<IPennUnivDBDB>();
            _publisher = new OutboundMessagePublisher();
            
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
            long messageID;
            long outBoundTransactionID;
            int playerModValue;

            if (_data != null && _data.MergeEnquirySessionId != 0)
            {
                try
                {
                    //collect incoming Counter
                    if (PrometheusStats.Instance.Incoming != null)
                        PrometheusStats.Instance.Incoming.Labels(labelValues: new[] { _data.Action }).Inc();

                    UC_X_Config deliveryPlayerModConfig = ApplicationVariables.PushEnginePlayerModConfig;
                    UC_X_Config deliveryPropertyModConfig = ApplicationVariables.PushEnginePropertyModConfig;

                    _deliveryTotalPlayerMOD = SafeDataUtil.SafeInt(deliveryPlayerModConfig.ConfigValue1);                   
                    _deliveryTotalPropertyMOD = SafeDataUtil.SafeInt(deliveryPropertyModConfig.ConfigValue1);

                    playerModValue = SafeDataUtil.SafeInt(_data.VictimPlayerId % _deliveryTotalPlayerMOD);

                    _logger.Info($"Preparing PatronStop message for playerId:{_data.VictimPlayerId}");
                    var updatePatronStop = ToUpdatePatronStopS2SMessage126(_data, out messageID);
                    string outBoundMessagePatronStop = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIUpdatePatronSTOPRequest.s2sMessage>(updatePatronStop, S2SVersion.S2S126);

                    _logger.Info($"Sending PatronStop message to Service Bus for propertyId:{_data.PropertyId}");
                    outBoundTransactionID = _publisher.PublishMessage(messageID, _data.PropertyId, _data.VictimPlayerId, playerModValue,
                        TransactionType.RestrictedStopCode.ToInteger(), DateTime.Now, outBoundMessagePatronStop,
                        string.Empty, null, DateTime.Now, "UniMerge Service", DateTime.Now, "UniMerge Service", "N",
                        PUSHPropertyMODValue(_data.PropertyId));

                    _logger.Info($"Created outBoundTransactionID is: {outBoundTransactionID}");

                    if (outBoundTransactionID > 0)
                    {                        
                        _data.OutboundTransactionId = outBoundTransactionID;
                        _data.Status = "In Progress";
                        _uniMergeServiceDAL.InsertUpdateMergeAction(_data, _data.PropertyId);                        
                    }      
                    else
                    {
                        _logger.Error($"Created OutBoundTransactionID is invalid");
                    }
                    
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
            _logger.Info($"StopCodeUpdateTransaction with MergeActionId {_data.MergeActionId} updated to Complete for playerId:{_data.VictimPlayerId} and propertyId {_data.PropertyId}");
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
            _logger.Info($"StopCodeUpdateTransaction with MergeActionId {_data.MergeActionId} updated to In Progress for playerId:{_data.VictimPlayerId} and propertyId {_data.PropertyId}");
        }
        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIUpdatePatronSTOPRequest.s2sMessage ToUpdatePatronStopS2SMessage126(MergeTransactionDetail mergeTransactionDetail, out long messageID)
        {
            ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIUpdatePatronSTOPRequest.s2sMessage result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIUpdatePatronSTOPRequest.s2sMessage();
            result.s2sHeader = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIUpdatePatronSTOPRequest.s2sMessageS2sHeader();
            result.s2sBody = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIUpdatePatronSTOPRequest.s2sMessageS2sBody();

            string propcode = PropertyUtils.PropertyCodeFromId(mergeTransactionDetail.PropertyId);

            result.s2sHeader.fromSystem = SafeDataUtil.SafeString(PropertyUtils.UniversalPropertyOutboundHost(mergeTransactionDetail.PropertyId));
            result.s2sHeader.toSystem = SafeDataUtil.SafeString(PropertyUtils.PropertyInboundHost(mergeTransactionDetail.PropertyId));            
            result.s2sHeader.messageId = SafeDataUtil.SafeLong(_objPennUnivDBDB.usp_UC_X_GetNewSequenceNumber());
            messageID = result.s2sHeader.messageId;                                                                                                                                     //Matching DateTime format with Push Service    
            result.s2sHeader.dateTimeSent = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(mergeTransactionDetail.PropertyId.ToString()).ToString("yyyy-MM-ddTHH:mm:ss.fffffffzzz");

            result.s2sBody.patron = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIUpdatePatronSTOPRequest.s2sMessageS2sBodyPatron();
            result.s2sBody.patron.propertyId = propcode;
            result.s2sBody.patron.dateTime = result.s2sHeader.dateTimeSent;
            result.s2sBody.patron.commandId = messageID;
            result.s2sBody.patron.timeToLive = TTL;
            result.s2sBody.patron.gameDate = result.s2sHeader.dateTimeSent;

            result.s2sBody.patron.updatePatron = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIUpdatePatronSTOPRequest.s2sMessageS2sBodyPatronUpdatePatron();
            result.s2sBody.patron.updatePatron.patronInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIUpdatePatronSTOPRequest.s2sMessageS2sBodyPatronUpdatePatronPatronInfo();
            result.s2sBody.patron.updatePatron.patronInfo.patronId = _uniMergeServiceDAL.GetUniversalPlayerID(mergeTransactionDetail.VictimPlayerId).Trim();
            result.s2sBody.patron.updatePatron.patronInfo.patronStop = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIUpdatePatronSTOPRequest.s2sMessageS2sBodyPatronUpdatePatronPatronInfoPatronStop();
            result.s2sBody.patron.updatePatron.patronInfo.patronStop.stopId =STOP_ID;
            result.s2sBody.patron.updatePatron.patronInfo.patronStop.stopAction = STOP_ACTION;
            result.s2sBody.patron.updatePatron.patronInfo.patronStop.stopActive =STOP_ACTIVE;                  
           
            return result;
        }

        private int PUSHPropertyMODValue(long propertyID)
        {
            return (int)propertyID % _deliveryTotalPropertyMOD;
        }
        #endregion
    }
}
