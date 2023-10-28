using ATI.Loyalty.API.Common.Factory;
using ATI.Loyalty.Common.Bus.Model;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.Transaction;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.Models.Constants.Bus;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RabbitSdk.Interfaces;
using RabbitSdk.Models;
using System.Xml;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;

namespace ATI.Loyalty.UniMergeService.Business.Publisher
{
    public class OutboundMessagePublisher : IOutboundMessagePublisher
    {
        private IPublisher _publisher;
        private static IConfigurationDal _configurationDal;
        private readonly IConfiguration _configuration;
        private static IRepositoryHelper _helper
        {
            get
            {
                return ContainerUnity.Resolve<IRepositoryHelper>();
            }
        }

        public OutboundMessagePublisher(IBusFactory bus, IConfiguration configuration)
        {
            _publisher = bus.GetBus().GetPublisher();
            _configuration = configuration;
        }

        private IPublisher Publisher
        {
            get
            {
                return _publisher;
            }
        }

        private MessageEx GetMessage(string payload, string routingKey, byte priority)
        {
            MessageEx message = new MessageEx
            {
                Payload = payload,
                CorrelationId = ContextCorrelator.CurrentCorrelationId ?? Guid.NewGuid().ToString(),
                RoutingKey = routingKey,
                AppId = BusConstant.PATRONLOGIX_APP_ID,
                DeliveryMode = 2,
                MessageType = "OutBoundMessage",
                MessageId = ContextCorrelator.CurrentMessageId?.ToString(),
                RetryCount = 0,
                Priority = priority,
            };

            return message;
        }

        private IConfigurationDal ConfigurationDal
        {
            get
            {
                if (_configurationDal == null)
                {
                    _configurationDal = new ConfigurationDal(_helper.DbConnectionString, _helper);
                }
                return _configurationDal;
            }
        }

        public long PublishMessage(long? messageId = null, long? propertyId = null,
                    long? playerId = null, int? playerMod = null, long? outboundTransactionTypeId = null,
                    DateTime? transactionDateTime = null, string transactionXml = null, string outboundQueue = null,
                    long? parentTransactionId = null, DateTime? createdDate = null, string createdBy = null,
                    DateTime? updatedDate = null, string updatedBy = null, string syncCall = null, int? propertyMod = null,
                    long? runId = null, long? updateType = null, long? massUpdateId = null, long? massUpdateTransactionId = null, string massUpdateType = null, bool isExclusionMessage = false, Dictionary<string, object> Params = null)
        {
            UC_ST_OutboundTransaction outboundTransaction = new UC_ST_OutboundTransaction()
            {
                MessageID = messageId,
                PropertyID = propertyId,
                PlayerID = playerId,
                PlayerMod = playerMod,
                OutboundTransactionTypeID = outboundTransactionTypeId,
                TransactionDateTime = transactionDateTime,
                TransactionXML = transactionXml,
                OutboundQueue = outboundQueue,
                ParentTransactionID = parentTransactionId,
                CreatedDate = createdDate,
                CreatedBy = createdBy,
                UpdatedDate = updatedDate,
                UpdatedBy = updatedBy,
                PropertyMod = propertyMod,
                MassUpdateTransactionId = massUpdateTransactionId,
                MassUpdateType = massUpdateType,
                Params = Params
            };
            return PublishMessage(outboundTransaction, isExclusionMessage);
        }

        public long PublishMessage(UC_ST_OutboundTransaction transaction, bool isExclusionMessage = false)
        {
            try
            {
                string propertytype;
                string propertyUrl;
                string propertyTimeZone;
                int timeToLive;
                string syncCall = "false";
                string transactionTypeTag;

                long transactionId = IdGenerator.Next();
                transaction.OutboundTransactionID = transactionId;

                if (IsPlayerMergeVictim(transaction.PlayerID, transaction.PropertyID, transaction.OutboundTransactionTypeID))
                {
                    return 0;
                }

                transactionTypeTag = GetTransactionTypeTag(transaction.OutboundTransactionTypeID, transaction.UpdatedBy);
                (propertytype, propertyUrl, propertyTimeZone, timeToLive) = ConfigurationDal.GetPropertyConfigurationsForOutboundMessageHeader(transaction.PropertyID, transaction.OutboundTransactionTypeID);

                if (!transaction.TransactionXML.Contains("<pushHeader>"))
                {
                    string pushHeader = $"<pushHeader><outboundTransactionID>{transactionId}</outboundTransactionID>" +
                    $"<propertyID>{transaction.PropertyID}</propertyID>" +
                    $"<propertyType>{propertytype}</propertyType>" +
                    $"<propertyURL>{propertyUrl}</propertyURL>" +
                    $"<propertyTimeZone>{propertyTimeZone}</propertyTimeZone>" +
                    $"<timeToLive>{timeToLive}</timeToLive>" +
                    $"<SyncCall>{syncCall}</SyncCall>{transactionTypeTag}</pushHeader>| ";


                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(transaction.TransactionXML);

                    foreach (XmlNode node in doc)
                    {
                        if (node.NodeType == XmlNodeType.XmlDeclaration)
                        {
                            doc.RemoveChild(node);
                            break;
                        }
                    }

                    transaction.TransactionXML = pushHeader + doc.InnerXml;
                }
                bool isMassUpdate = (transaction.OutboundTransactionTypeID == (int)TransactionType.MassUpdate);
                bool isMassArchive = (transaction.OutboundTransactionTypeID == (int)TransactionType.PlayerArchiveBulk || transaction.OutboundTransactionTypeID == (int)TransactionType.PlayerUnArchiveBulk);
                byte Priority = 1;
                string routingKey = string.Empty;
                if (isMassUpdate)
                {
                    if (isExclusionMessage)
                    {
                        routingKey = BusConstant.RoutingKey.ExclusionOutboundMessage + ".property" + transaction.PropertyID.ToString();
                    }
                    else
                    {
                        routingKey = BusConstant.RoutingKey.MassOutboundMessage + ".property" + transaction.PropertyID.ToString();
                    }
                    Priority = 0;
                }
                else if (isMassArchive)
                {
                    routingKey = BusConstant.RoutingKey.MassPlayerArchivalOutBoundMessage + ".property" + transaction.PropertyID.ToString();
                }
                else if (isExclusionMessage && (transaction.OutboundTransactionTypeID.Value.IsIn<long>((long)TransactionType.ForceEnrollment, (long)TransactionType.PlayerUpdate)))
                {
                    //In case of exclusion message flow,we are sending forceenrollment and playerupdate message in exclusion queue
                    //because of which dap message will be picked after enrollment message in rabbit
                    LoggingManager.WriteDebug($"Setting routing key of exclusion queue for ForceEnrollment/PlayerUpdate message of TransactionId {transaction.OutboundTransactionID}");
                    routingKey = BusConstant.RoutingKey.ExclusionOutboundMessage + ".property" + transaction.PropertyID.ToString();
                    Priority = 0;
                }
                else
                {
                    routingKey = BusConstant.RoutingKey.OutboundMessage + ".property" + transaction.PropertyID.ToString();
                }
                MessageEx message = GetMessage(JsonConvert.SerializeObject(transaction), routingKey, Priority);
                Publisher.Publish(BusConstant.Exchanges.Topic.PushService, message, false, true);

                LoggingManager.WriteInfo($"Outbound message published successfully, TransactionId {transaction.OutboundTransactionID} PlayerId : {transaction.PlayerID}, PropertyId {transaction.PropertyID}, messageId: {transaction.MessageID}, Message: {transaction.TransactionXML}");
                return transactionId;
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Outbound message failed to publish, TransactionId {transaction.OutboundTransactionID} PlayerId : {transaction.PlayerID}, PropertyId {transaction.PropertyID}, messageId: {transaction.MessageID}, error : {ex}");
                throw;
            }

            bool IsPlayerMergeVictim(long? playerId, long? propertyId, long? outboundTransactionTypeId)
            {
                bool ismergeVictim = false;
                //todo call SET @isMergeVictim = dbo.isPlayerMerged(@PlayerID);
                if (ismergeVictim && outboundTransactionTypeId == (int)TransactionType.PlayerUpdate)
                {
                    // todo EXEC dbo.usp_UC_PL_ProcessPriorMergeVictimRequests @PlayerID, @PropertyID;
                }

                //do not send player updates, player enrollments, pin updates or creates if hte player is merge victim
                if ((outboundTransactionTypeId == (int)TransactionType.PinCreate
                    || outboundTransactionTypeId == (int)TransactionType.PinUpdate
                    || outboundTransactionTypeId == (int)TransactionType.PlayerEnrollment
                    || outboundTransactionTypeId == (int)TransactionType.PlayerUpdate)
                    && ismergeVictim)
                {
                    LoggingManager.WriteInfo($"Outbound transaction not created.  Player is a merge victim. PlayerId : {playerId}, PropertyId {propertyId}");
                    return true;
                }
                return false;
            }

            string GetTransactionTypeTag(long? type, string updateType)
            {
                string transactionTypeTag = string.Empty;
                if (type == (int)TransactionType.LOOKBACK)
                {
                    transactionTypeTag = "<transactionType>LOOKBACK</transactionType>";
                }
                else if (type == (int)TransactionType.PlayerMerge)
                {
                    transactionTypeTag = "<transactionType>PlayerMerge</transactionType>";
                }
                else if (type == (int)TransactionType.RestrictedStopCode)
                {
                    transactionTypeTag = "<transactionType>RestrictedStopCode</transactionType>";
                }
                else if (updateType == "UniMerge Service")
                {
                    transactionTypeTag = "<transactionType>EnrollForeignPlayer</transactionType>";
                }
                return transactionTypeTag;
            }
        }

        public Task<Message> RequestAsync(string exchangeName, Message requestMessage, CancellationToken cancellationToken, int timeoutMs = 10000)
        {
            return Publisher.RequestAsync(exchangeName, requestMessage, cancellationToken, timeoutMs);
        }
    }
}
