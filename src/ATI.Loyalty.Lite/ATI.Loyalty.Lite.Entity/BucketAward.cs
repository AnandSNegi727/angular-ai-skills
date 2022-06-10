using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
using System.Globalization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class BucketAward
    {
        [DataMember]
        public long? ID { get; set; }
        [DataMember]
        public string NAME { get; set; }
        [DataMember]
        public DateTime? StartDate { get; set; }
        [DataMember]
        public DateTime? EndDate { get; set; }
        [DataMember]
        public string STATUS { get; set; }
        [DataMember]
        public decimal Amount { get; set; }
        [DataMember]
        public decimal Remaining { get; set; }
        [DataMember]
        public string AmountDisplay { get; set; }
        [DataMember]
        public string RemainingDisplay { get; set; }
        [DataMember]
        public string PropertyName { get; set; }
        [DataMember]
        public string BucketType { get; set; }
        [DataMember]
        public string Restricted { get; set; }
        [DataMember]
        public long BucketAwardTypeID { get; set; }
        [DataMember]
        public string IsKiosk { get; set; }
        [DataMember]
        public string BucketView { get; set; }
        [DataMember]
        public long SourceTransactionId { get; set; }     

        [DataMember]
        public List<BucketAwardTransactions> BucketAwardTransactions { get; set; }

        [DataMember]
        public short BucketViewID { get; set; }
        [DataMember]
        public string PrivateAward { get; set; }
    }

    [DataContract]
    public class BucketAwardDetail
    {
        [DataMember]
        public string AwardName { get; set; }
        [DataMember]
        public DateTime? StartDate { get; set; }
        [DataMember]
        public DateTime? EndDate { get; set; }
        [DataMember]
        public decimal? IssuedAmount { get; set; }
        [DataMember]
        public string UserID { get; set; }
        [DataMember]
        public decimal? RedeemedAmount { get; set; }
        [DataMember]
        public DateTimeOffset? RedeemedDated { get; set; }
        [DataMember]
        public string RedeemedProperty { get; set; }
        [DataMember]
        public string RedeemedLocation { get; set; }
        [DataMember]
        public decimal? AvailableAmount { get; set; }
        [DataMember]
        public DateTimeOffset? VoidedDate { get; set; }
        [DataMember]
        public string Properties { get; set; }
        [DataMember]
        public string Memo { get; set; }
        [DataMember]
        public string Status { get; set; }
       
    }

    [DataContract]
    public class BucketAwardTransactions
    {
        public long ID { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public string PropertyName { get; set; }
        public string Amount { get; set; }
        public DateTime GamingDate { get; set; }
        public string Location { get; set; }
        public bool EGM { get; set; }
        public string CurrencySymbol { get; set; }
    }

    [DataContract]
    public class BucketAwardBlackoutDetail
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public DateTime? StartDate { get; set; }
        [DataMember]
        public DateTime? EndDate { get; set; }
        [DataMember]
        public string DateRange { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Description { get; set; }
    }
}
