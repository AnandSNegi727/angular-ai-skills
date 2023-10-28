using ATI.Loyalty.Common.Shared;
using RabbitSdk.Models;

namespace ATI.Loyalty.UniMergeService.Business.Publisher
{
    public interface IOutboundMessagePublisher
    {
        long PublishMessage(long? messageId = null, long? propertyId = null,
            long? playerId = null, int? playerMod = null, long? outboundTransactionTypeId = null,
            DateTime? transactionDateTime = null, string transactionXml = null, string outboundQueue = null,
            long? parentTransactionId = null, DateTime? createdDate = null, string createdBy = null,
            DateTime? updatedDate = null, string updatedBy = null, string syncCall = null, int? propertyMod = null,
            long? runId = null, long? updateType = null, long? massUpdateId = null, long? massUpdateTransactionId = null, string massUpdateType = null, bool isExclusionMessage = false, Dictionary<string, object> Params = null);
        long PublishMessage(UC_ST_OutboundTransaction transaction, bool isExclusionMessage = false);

        Task<Message> RequestAsync(string exchangeName, Message requestMessage, CancellationToken cancellationToken, int timeoutMs = 10000);

    }
}
