using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class StatusInfo
    {

        [DataMember]
        public string UnivPlayerID { get; set; }
        [DataMember]
        public long TierID { get; set; }
        [DataMember]
        public DateTime? ExpireDate { get; set; }
        [DataMember]
        public DateTime GiftExpireDate { get; set; }
        [DataMember]
        public DateTime TierGiftDate { get; set; }
        [DataMember]
        public string TierGiftUser { get; set; }
        [DataMember]
        public DateTime GamingDate { get; set; }
        [DataMember]
        public string PropertyCode { get; set; }
        [DataMember]
        public string CreatedBy { get; set; }
        [DataMember]
        public DateTime CreatedDate { get; set; }
        [DataMember]
        public string UpdatedBy { get; set; }
        [DataMember]
        public DateTime UpdatedDate { get; set; }
        [DataMember]
        public long? TierReasonId { get; set; }
        [DataMember]
        public long? TierLockTypeId { get; set; }
        [DataMember]
        public long PlayerId { get; set; }
        [DataMember]
        public string AdjustmentReason { get; set; }
        [DataMember]
        public string LoggedInUser { get; set; }
        [DataMember]
        public long PropertyId { get; set; }
        [DataMember]
        public string Comment { get; set; }
        [DataMember]
        public long? ReasonCodeId { get; set; }
        [DataMember]
        public bool? PasswordEntered { get; set; }
        [DataMember]
        public long OriginalValue { get; set; }
        [DataMember]
        public long NewValue { get; set; }
        [DataMember]
        public string Source { get; set; }       
        [DataMember]
        public string UserID { get; set; }
        [DataMember]
        public string AuthorizerID { get; set; }
        [DataMember]
        public DateTime? TransactionDate { get; set; }
    }

}
