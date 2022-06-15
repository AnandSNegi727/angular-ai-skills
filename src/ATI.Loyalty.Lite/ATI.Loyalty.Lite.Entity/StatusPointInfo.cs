using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class StatusPoint
    {
        [DataMember]
        public long RowId { get; set; }
        [DataMember]
        public string TransactionDate { get; set; }
        [DataMember]
        public decimal Earnings { get; set; }
        [DataMember]
        public long BucketTypeId { get; set; }
        [DataMember]
        public List<StatusPointInfo> Transactions { get; set; }
    }

    [DataContract]
    public class TierPointEarning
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
    public class StatusPointInfo
    {
        [DataMember]
        public long TierPointDetailId { get; set; }
        [DataMember]
        public long BucketTypeId { get; set; }
        [DataMember]
        public long PlayerID { get; set; }
        [DataMember]
        public DateTime TransDate { get; set; }
        [DataMember]
        public string TransactionDate { get; set; }
        [DataMember]
        public decimal? TierPoint { get; set; }
        [DataMember]
        public long? EarningRuleID { get; set; }
        [DataMember]
        public bool? ExpireFlag { get; set; }
        [DataMember]
        public DateTime? expirationDate { get; set; }
        [DataMember]
        public string CreatedBy { get; set; }
        [DataMember]
        public DateTime? CreatedDate { get; set; }
        [DataMember]
        public string UpdatedBy { get; set; }
        [DataMember]
        public DateTime? UpdatedDate { get; set; }
        [DataMember]
        public long? TransactionTypeID { get; set; }
        [DataMember]
        public long? RatingID { get; set; }
        [DataMember]
        public DateTime? GamingDate { get; set; }
        [DataMember]
        public long? PropertyID { get; set; }
        [DataMember]
        public string Rating { get; set; }
        [DataMember]
        public string UniversalPlayerId { get; set; }
        [DataMember]
        public string AdjustmentReason { get; set; }
        [DataMember]
        public string LoggedInUser { get; set; }
        [DataMember]
        public string PropertyName { get; set; }
        [DataMember]
        public string TransactionTypeName { get; set; }
        [DataMember]
        public string ValidateComments { get; set; }
        [DataMember]
        public long? ReasonCodeId { get; set; }
        [DataMember]
        public bool? PasswordEntered { get; set; }
        [DataMember]
        public string FlexRuleName { get; set; }
        [DataMember]
        public string Source { get; set; }
        [DataMember]
        public long PropertyId { get; set; }
        [DataMember]
        public string UserID { get; set; }
        [DataMember]
        public string AuthorizerID { get; set; }
        [DataMember]
        public DateTime LogTransactionDate { get; set; }
        

    }

}
