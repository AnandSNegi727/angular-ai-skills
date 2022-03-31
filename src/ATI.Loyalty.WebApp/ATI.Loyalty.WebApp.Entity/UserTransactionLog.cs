using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    [Serializable]
    public class UserTransactionLogs
    {
        public long UserTransactionLogId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string PlayerID { get; set; }
        public string Transaction { get; set; }
        public string UserId { get; set; }
        public string CorpPropCode { get; set; }
        public string PropertyName { get; set; }
        public bool HasChild { get; set; }
        public List<UserTransactionLogDetails> Transactions { get; set; }
    }

    [Serializable]
    public class UserTransactionLogDetails
    {       
        public string From { get; set; }
        public string To { get; set; }
        public string ApprovedBy { get; set; }
    }
}
