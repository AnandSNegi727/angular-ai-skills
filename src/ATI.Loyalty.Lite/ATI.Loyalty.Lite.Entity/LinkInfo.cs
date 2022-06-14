using System;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class LinkInfo
    {
        [DataMember]
        public long PlayerId { get; set; }
        [DataMember]
        public string CreatedBy { get; set; }
        [DataMember]
        public long LinkedPlayerID { get; set; }
        [DataMember]
        public long? ReasonCodeId { get; set; }
        [DataMember]
        public string Comment { get; set; }
        [DataMember]
        public string LoggedInUser { get; set; }
        [DataMember]
        public long PropertyID { get; set; }
        [DataMember]
        public long LinkTypeID { get; set; }
        [DataMember]
        public bool? PasswordEntered { get; set; }
        [DataMember]
        public string Source { get; set; }
        [DataMember]
        public string AuthorizerID { get; set; }
        [DataMember]
        public DateTime TransactionDate { get; set; }
        [DataMember]
        public bool Active { get; set; }
    }
}
