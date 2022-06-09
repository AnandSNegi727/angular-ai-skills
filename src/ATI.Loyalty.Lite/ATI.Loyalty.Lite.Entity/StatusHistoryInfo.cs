using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class StatusHistoryInfo
    {
        [DataMember]
        public long  PlayerId { get; set; }
        [DataMember]
        public string UniversalPlayerId { get; set; }
        [DataMember]
        public String FromTier { get; set; }
        [DataMember]
        public String ToTier { get; set; }
        [DataMember]
        public String Reason { get; set; }
        [DataMember]
        public String Authorizer { get; set; }
        [DataMember]
        public String LockUntil { get; set; }
        [DataMember]
        public String LockType { get; set; }
        [DataMember]
        public String Date { get; set; }
        [DataMember]
        public String TransactionType { get; set; }
        [DataMember]
        public long PlayerTierHistID { get; set; }
        [DataMember]
        public string Comment { get; set; }



    }
}
