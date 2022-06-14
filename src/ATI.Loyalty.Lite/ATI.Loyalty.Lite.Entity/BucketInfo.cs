using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class BucketInfo
    {
        [DataMember]
        public DateTime? TransactionDate { get; set; }

        [DataMember]
        public DateTime? GamingDate { get; set; }

        [DataMember]
        public long? PlayerID { get; set; }

        [DataMember]
        public long? EarningRuleID { get; set; }

        [DataMember]
        public long? PropertyID { get; set; }

        [DataMember]
        public long? DefaultPropertyID { get; set; }

        [DataMember]
        public decimal? Amount { get; set; }

        [DataMember]
        public DateTime? CreatedDate { get; set; }

        [DataMember]
        public string CreatedBy { get; set; }

        [DataMember]
        public DateTime? UpdatedDate { get; set; }

        [DataMember]
        public string UpdatedBy { get; set; }

        [DataMember]
        public long? RatingID { get; set; }

        [DataMember]
        public long? TransactionTypeID { get; set; }

        [DataMember]
        public long? BucketID { get; set; }

        [DataMember]
        public string ActionType { get; set; }

        [DataMember]
        public string TransStation { get; set; }

        [DataMember]
        public string AdjustmentReason { get; set; }

        [DataMember]
        public string LoggedInUser { get; set; }

        [DataMember]
        public string ValidateComments { get; set; }

        [DataMember]
        public long? ReasonCodeId { get; set; }

        [DataMember]
        public bool? PasswordEntered { get; set; }

        [DataMember]
        public bool? IsUniverse { get; set; }

        [DataMember]
        public DateTime? ExpirationDate { get; set; }

        [DataMember]
        public long BucketTypeID { get; set; }

        [DataMember]
        public string BucketName { get; set; }
    }

}
