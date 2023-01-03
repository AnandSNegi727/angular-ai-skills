using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class OveflowEarning
    {    
        [DataMember]
        public DateTime TransactionDate { get; set; }
        [DataMember]
        public string OverflowEarning { get; set; }
        [DataMember]
        public List<Ati.Buckets.Models.BO.Earnings.PlayerEarningTransactions> Transactions { get; set; }
        [DataMember]
        public short DataPrecision { get; set; }
        [DataMember]
        public string CurrencySymbol { get; set; }

    }
    [DataContract]
    public class OveflowEarningTransaction
    {

        [DataMember]
        public DateTime TransDate { get; set; }
        [DataMember]
        public string TransactionDate { get; set; }
        [DataMember]
        public string TransactionTypeName { get; set; }
        [DataMember]
        public Decimal Earned { get; set; }
        [DataMember]
        public string PropertyName { get; set; }
        [DataMember]
        public long BucketTypeID { get; set; }
        [DataMember]
        public string BucketTypeName { get; set; }
        [DataMember]
        public long DetailId { get; set; }
        [DataMember]
        public long RatingId { get; set; }
        [DataMember]
        public long PropertyId { get; set; }
        [DataMember]
        public long RatingTypeId { get; set; }
    }
}
