using Ati.Buckets.Models.BO;
using ATI.Loyalty.Common.Bus;
using ATI.Loyalty.Common.Bus.Interface;
using ATI.Loyalty.Common.Bus.Model;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Business.Interfaces;
using Newtonsoft.Json;
using RabbitSdk.Interfaces;
using System;

namespace ATI.Loyalty.UniMergeService.Business.Common
{
    public class PlayerMergeS2SMessage151 : IPlayerMergeS2SMessage151
    {
        private readonly IPennUnivDBDB _objPennUnivDBDB;
        private IBus _bus;
        private IPublisher _publisher;
        private IBusFactory _factory;
        private const string REQUEST = "request";
        private int _retryCount = 5;
        private ILogger _logger;
        private const string TXT_M = "M";
        private string _unmergeAction = "UnMerge";
        private string _mergeAction = "Merge";
        public PlayerMergeS2SMessage151()
        {
            _objPennUnivDBDB = new PennUnivDBDB();
            _factory = Unity.Resolve<IBusFactory>();
            _factory.AssignPublisherConfirmCallbackToPublisher(_retryCount, BusConstant.Exchanges.Fanout.ServiceBus);
            _bus = _factory.GetBus();
            _publisher = _bus.GetPublisher();
            _logger = Unity.Resolve<ILogger>();
        }

        public PlayerMergeS2SMessage151(IPennUnivDBDB pennUnivDBDB, IBusFactory busFactory, ILogger logger)
        {
            _objPennUnivDBDB = pennUnivDBDB;
            _factory = busFactory;
            _factory.AssignPublisherConfirmCallbackToPublisher(_retryCount, BusConstant.Exchanges.Fanout.ServiceBus);
            _bus = _factory.GetBus();
            _publisher = _bus.GetPublisher();
            _logger = logger;

        }
        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.s2sMessage GetMergePlayerS2SMessage151(string survivorId, string victimPlayerId, out long messageID, long propId,string mergeAction)
        {
            ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.s2sMessage result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.s2sMessage();
            result.s2sBody = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.s2sMessageS2sBody();
            result.s2sHeader = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.s2sMessageS2sHeader();

            string propcode = PropertyUtils.PropertyCodeFromId(propId);
            // Setting header info          
            result.s2sHeader.fromSystem = string.Empty;
            result.s2sHeader.toSystem = string.Empty;
            result.s2sHeader.messageId = SafeDataUtil.SafeLong(_objPennUnivDBDB.usp_UC_X_GetNewSequenceNumber());
            result.s2sHeader.dateTimeSent = TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(propId.ToString());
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
            result.s2sBody.playerInfo.clientType = GlobalConstants.S2S_SYSTEM;
            result.s2sBody.playerInfo.clientId = GlobalConstants.UNIVERSE;

            // Player merge setting 
            result.s2sBody.playerInfo.mergePlayer = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.playerInfoMergePlayer();
            result.s2sBody.playerInfo.mergePlayer.playerMergeReason = mergeAction.Equals(TXT_M) ? GlobalConstants.DUPLICATE_PLAYER : GlobalConstants.UNMERGE;
            result.s2sBody.playerInfo.mergePlayer.playerMergeAction = mergeAction.Equals(TXT_M) ? _mergeAction : _unmergeAction;
            result.s2sBody.playerInfo.mergePlayer.playerIdVictim = victimPlayerId;
            result.s2sBody.playerInfo.mergePlayer.playerId = survivorId;
            return result;
        }

        public bool SendMergeToServiceBus(string survivorId, string victimPlayerId, long propId,string mergeAction, long survivorPlayerId)
        {
            try
            {

                _logger.Info("Message publish to service bus started.");
                long messageId;
                var payload = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPlayerMergeInquiryRequest.s2sMessage>(GetMergePlayerS2SMessage151(survivorId, victimPlayerId, out messageId, propId, mergeAction), Loyalty.Common.Shared.BusinessObjects.S2S.S2SVersion.S2S151);
                KioskTransactions transaction = new KioskTransactions();
                transaction.TransactionXML = payload;
                transaction.TransactionType = "PLAYERMERGE";
                transaction.UniversalPlayerID = survivorId;
                transaction.PropertyID = propId;
                transaction.PlayerId = survivorPlayerId;
                
                MessageEx message = new MessageEx
                {
                    Payload = JsonConvert.SerializeObject(transaction),
                    CorrelationId = ContextCorrelator.CurrentCorrelationId,
                    RoutingKey = BusConstant.RoutingKey.ServiceBus,
                    AppId = "unimerge.service",
                    DeliveryMode = 1,
                    MessageType = "PLAYERMERGE",
                    MessageId = messageId.ToString(),
                    RetryCount = 0,
                    ReplyTo = _factory.ResponseRoutingKey
                };

                _logger.Info($"Message to be published to service bus: {payload}");
                _publisher.Publish(BusConstant.Exchanges.Fanout.UniMergeService, message, true, true);

                _logger.Info("Message published to service bus.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
                return false;
            }
            return true;
        }

    }
}
