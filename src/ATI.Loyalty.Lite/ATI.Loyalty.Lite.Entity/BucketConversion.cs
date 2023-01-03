using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class BucketConversion
    {
        public long ID { get; set; }
        public string BucketViewName { get; set; }
        public decimal Ratio { get; set; }
        public int BucketViewID { get; set; }
    }
    public class OveflowEarningsDet
    {

        [DataMember]
        public DateTime TransDate { get; set; }
        [DataMember]
        public string TransactionDate { get; set; }
        [DataMember]
        public string TransactionType { get; set; }
        [DataMember]
        public Decimal Earning { get; set; }
        [DataMember]
        public string PropertyName { get; set; }
        [DataMember]
        public long BucketTypeID { get; set; }
        [DataMember]
        public string BucketTypeName { get; set; }
        [DataMember]
        public long EarningOverFlowID { get; set; }
        [DataMember]
        public long RatingID { get; set; }

    }
}
