using System;
using System.Collections.Generic;

namespace Entity
{
    /// <summary>
    /// Player Transaction Logs Entity
    /// </summary>
    public class PlayerTransactionLogs
    {
        public long UserTransactionLogId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Transaction { get; set; }
        public string UserId { get; set; }
        public string CorpPropCode { get; set; }

        public string PropertyName { get; set; }
        public bool HasChild { get; set; }
        public List<PlayerTransactionLogDetails> Transactions { get; set; }
    }

    /// <summary>
    /// Player Transaction Log Details Entity
    /// </summary>
    public class PlayerTransactionLogDetails
    {
        public string From { get; set; }
        public string To { get; set; }
        public string ApprovedBy { get; set; }
        public long UserTransactionLogId { get; set; }
    }
}
