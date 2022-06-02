using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class STTransaction
    {
        public long TransactionID { set; get; }
        public long MessageID { set; get; }
        public string UniversalPlayerID { set; get; }
        public string PropertyCode { set; get; }
        public long PropertyID { set; get; }
        public long PlayerID { set; get; }
        public long PlayerMod { set; get; }
        public DateTime TransactionDateTime { set; get; }
        public string MessageVersion { set; get; }
        public string TransactionType { set; get; }
        public string TransactionXML { set; get; }
        public string GatewayHost { set; get; }
        public int Priority { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
    }

    public class STTransactionControl
    {
        public long TransactionID { set; get; }
        public char RowStatus { set; get; }
        public DateTime? TransactionDateTime { set; get; }
        public DateTime? StartedDateTime { set; get; }
    }

    public class TierResetStatus
    {
        public long PropertyID { set; get; }
        public string PropertyName { set; get; }
        public DateTime? LastTierReset { set; get; }
        public DateTime? StartTime { set; get; }
        public DateTime? LastPollTime { set; get; }
        public int Status { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime? UpdatedDate { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string StatusName { set; get; }
    }
}
