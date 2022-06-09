using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PendingEarning
    {
        [DataMember]
        public DateTime EarningDate { get; set; }
        [DataMember]
        public string PointEarning { get; set; }
        [DataMember]
        public List<Ati.Buckets.Models.BO.Earnings.PlayerEarningTransactions> Transaction { get; set; }
        [DataMember]
        public short DataPrecision { get; set; }
        [DataMember]
        public string CurrencySymbol { get; set; }
    }
    [DataContract]
    public class PendingEarningTransaction
    {
        [DataMember]
        public long RowID { get; set; }
        [DataMember]
        public long ID { get; set; }
        [DataMember]
        public DateTime TransactionDate { get; set; }
        [DataMember]
        public string Property { get; set; }
        [DataMember]
        public DateTime EarnedOn { get; set; }
        [DataMember]
        public string TransactionType { get; set; }
        [DataMember]
        public Decimal Value { get; set; }
        [DataMember]
        public string Status { get; set; }
        [DataMember]
        public DateTime GamingDate { get; set; }
        [DataMember]
        public long BucketTypeID { get; set; }
        [DataMember]
        public long RatingTypeID { get; set; }
    }
}
