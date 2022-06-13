using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class RunningBalance
    {
        [DataMember]
        public long RowId { get; set; }
        [DataMember]
        public DateTime GamingDate { get; set; }
        [DataMember]
        public string StatusPtNetChange { get; set; }
        [DataMember]
        public string StatusPtBalance { get; set; }
        [DataMember]
        public string SolairePtNetChange { get; set; }
        [DataMember]
        public string SolairePtBalance { get; set; }
        [DataMember]
        public List<RunningBalanceTransaction> Transactions { get; set; }
    }

    [DataContract]
    public class RunningBalanceTransaction
    {
        [DataMember]
        public DateTime TransactionDate { get; set; }
        [DataMember]
        public DateTime GamingDate { get; set; }
        [DataMember]
        public string TransactionType { get; set; }
        [DataMember]
        public string Originator { get; set; }
        [DataMember]
        public string StatusPoints { get; set; }
        [DataMember]
        public string StatusPtBalance { get; set; }
        [DataMember]
        public string SolairePoints { get; set; }
        [DataMember]
        public string SolairePtBalance { get; set; }
        [DataMember]
        public long PointDetailId { get; set; }
        [DataMember]
        public string TransCode { get; set; }
    }
}
