using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.Common.Business.System.Configuration.UniMerge;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.S2S;
using ATI.Loyalty.Common.Shared.BusinessObjects.Transaction;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.UniMergeService.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ATI.Loyalty.Common.Data2.Helper;
using RabbitSdk.Interfaces;
using ATI.Loyalty.UniMergeService.Business.Publisher;
using Microsoft.Extensions.Configuration;
using ATI.Loyalty.API.Common.Factory;

namespace OasisLoyalty.UniMergeService.Business.Transactions
{
    /// <summary>
    /// Property Merge Transaction Class
    /// </summary>
    /// <seealso cref="ATI.Common.Shared.Interfaces.ITransaction" />
    public class PropertyMergeTransaction : ITransaction
    {
        #region Private constants 
        private const string PROPERTY_MERGE_TRANSACTION_NOT_VALID = "Property merge transaction not valid.";
        private const char TXT_M = 'M';
        private IOutboundMessagePublisher _publisher;
        private int _deliveryTotalPlayerMOD;
        private int _deliveryTotalPropertyMOD;
        private readonly IConfig _objConfig;
        private const string REQUEST = "request";
        private const string IN_PROGRESS = "In Progress";
        #endregion

        #region Private Variables
        private MergeTransactionDetail _data;
        private ITransactionStatusUpdater _transactionUpdater;
        private IUniMergeServiceDAL _uniMergeServiceDAL = null;
        private ILogger _logger = null;
        private readonly IConfiguration _configuration;
        private readonly IBusFactory _bus;

        private static IRepositoryHelper _helper
        {
            get
            {
                return ATI.Loyalty.Common.Container.Unity.Resolve<IRepositoryHelper>();
            }
        }

        public IOutboundMessagePublisher OutboundMessagePublisher
        {
            get
            {
                if (_publisher == null)
                {
                    _publisher = new OutboundMessagePublisher(_bus, _configuration);
                }
                return _publisher;
            }
        }

        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyMergeTransaction"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        public PropertyMergeTransaction(MergeTransactionDetail data, IConfiguration configuration, IBusFactory busFactory)
        {
            _data = data;
            _configuration = configuration;
            _bus = busFactory;
            _transactionUpdater = UnityContainer.Unity.Resolve<ITransactionStatusUpdater>();
            _uniMergeServiceDAL = UnityContainer.Unity.Resolve<IUniMergeServiceDAL>();
            _logger = UnityContainer.Unity.Resolve<ILogger>();            
            this._objConfig = new ConfigDAL(_helper);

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
            long outBoundTransactionID = 0;         
            long messageID = 0;
            int playerModValue;
            string outBoundMessage = string.Empty;

            if (_data != null && _data.MergeEnquirySessionId != 0)
            {
                try
                {
                    UC_X_Config deliveryPlayerModConfig = ApplicationVariables.PushEnginePlayerModConfig;
                    UC_X_Config deliveryPropertyModConfig = ApplicationVariables.PushEnginePropertyModConfig;

                    if (deliveryPlayerModConfig != null && deliveryPropertyModConfig != null)
                    {
                        _deliveryTotalPlayerMOD = SafeDataUtil.SafeInt(deliveryPlayerModConfig.ConfigValue1);
                        _deliveryTotalPropertyMOD = SafeDataUtil.SafeInt(deliveryPropertyModConfig.ConfigValue1);
                         playerModValue = SafeDataUtil.SafeInt(_data.VictimPlayerId % _deliveryTotalPlayerMOD);                        

                        var s2smessage151PlayerMergeInquiryRequest = ToMergePlayerS2SMessage151
                            (_uniMergeServiceDAL.GetUniversalPlayerID(_data.SurvivorPlayerId).Trim(), _uniMergeServiceDAL.GetUniversalPlayerID(_data.VictimPlayerId).Trim(), out messageID, _data.PropertyId);
                        string outBoundMessagePlayerMergeInquiry = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.s2sMessage>(s2smessage151PlayerMergeInquiryRequest, S2SVersion.S2S151);

                        _logger.Info($"PropertyMerge : Message to be sent to Delivery Service : {outBoundMessagePlayerMergeInquiry}");

                        outBoundTransactionID = OutboundMessagePublisher.PublishMessage(messageID, _data.PropertyId, _data.SurvivorPlayerId, playerModValue, TransactionType.PlayerMerge.ToInteger(), DateTime.Now, outBoundMessagePlayerMergeInquiry, string.Empty, null, DateTime.Now, "UniMerge Service", null, null, "N", PUSHPropertyMODValue(_data.PropertyId));
                        _data.OutboundTransactionId = outBoundTransactionID;
                        _uniMergeServiceDAL.InsertUpdateMergeAction(_data, _data.PropertyId);
                        
                        //stop timer
                        timer.Stop();                        
                    }
                }

                catch (Exception ex)
                {                   
                    _logger.Error($"Property Merge tranasction failed: {ex.ToString()}");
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
                _logger.Error(PROPERTY_MERGE_TRANSACTION_NOT_VALID);
                result = false;
            }
            return result;
        }

        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.s2sMessage ToMergePlayerS2SMessage151(string survivorId, string victimPlayerId, out long messageID, long propId)
        {
            ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.s2sMessage result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.s2sMessage();
            result.s2sBody = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.s2sMessageS2sBody();
            result.s2sHeader = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.s2sMessageS2sHeader();

            string propcode = PropertyUtils.PropertyCodeFromId(propId);
            // Setting header info          
            result.s2sHeader.fromSystem = SafeDataUtil.SafeString(PropertyUtils.UniversalPropertyOutboundHost(propId));
            result.s2sHeader.toSystem = SafeDataUtil.SafeString(PropertyUtils.PropertyInboundHost(propId));// get to System 
            result.s2sHeader.messageId = SafeDataUtil.SafeLong(_objConfig.usp_UC_X_GetNewSequenceNumber());          
            result.s2sHeader.dateTimeSent = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(propId.ToString());
            messageID = result.s2sHeader.messageId;

            // Setting S2S body
            result.s2sBody.playerInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.playerInfo();
            result.s2sBody.playerInfo.transAction = "update";
            result.s2sBody.playerInfo.transDateTime = DateTime.Now;
            result.s2sBody.playerInfo.timeToLive = 65000;
            result.s2sBody.playerInfo.sessionType = REQUEST;
            result.s2sBody.playerInfo.sessionRetry = 0;
            result.s2sBody.playerInfo.propertyId = propcode;
            result.s2sBody.playerInfo.gameDate = DateTime.UtcNow; 
            result.s2sBody.playerInfo.commandId = messageID;
            result.s2sBody.playerInfo.commandIdSpecified = true;
            result.s2sBody.playerInfo.clientType =GlobalConstants.S2S_SYSTEM;
            result.s2sBody.playerInfo.clientId = GlobalConstants.UNIVERSE;
            

            // Player merge setting 
            result.s2sBody.playerInfo.mergePlayer = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.playerInfoMergePlayer();
            result.s2sBody.playerInfo.mergePlayer.playerMergeReason = GlobalConstants.DUPLICATE_PLAYER;
            result.s2sBody.playerInfo.mergePlayer.playerMergeAction = TXT_M.ToString();
            result.s2sBody.playerInfo.mergePlayer.playerIdVictim = victimPlayerId;
            result.s2sBody.playerInfo.mergePlayer.playerId = survivorId.Trim();
            return result;
        }

        public int PUSHPropertyMODValue(long propertyID)
        {
            return (int)propertyID % _deliveryTotalPropertyMOD;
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
            _data.Status = IN_PROGRESS;
        }
        #endregion
    }
}
